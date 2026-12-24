param([string]$Binary = "$PSScriptRoot\..\bin\Release\XinTiao.exe")
$ErrorActionPreference = 'Stop'
if (Get-Process -Name XinTiao -ErrorAction SilentlyContinue) {
    throw 'Exit the running pet before testing the session-wide instance lock.'
}
$root = Split-Path -Parent $PSScriptRoot
$stage = Join-Path $root ("obj\LaunchTest-" + [guid]::NewGuid().ToString('N'))
$other = Join-Path $stage 'other'
$profileDir = Join-Path $stage '模拟用户 Profile'
$dataDir = Join-Path $profileDir '.XinTiao'
[void][IO.Directory]::CreateDirectory($other)
[void][IO.Directory]::CreateDirectory($profileDir)
$exe = Join-Path $stage 'XinTiao.exe'
$copy = Join-Path $other 'XinTiao.exe'
Copy-Item -LiteralPath $Binary -Destination $copy
Copy-Item -LiteralPath $Binary -Destination $exe
$utf8 = [Text.UTF8Encoding]::new($false)
$salary = Join-Path $dataDir 'XinTiao.Salary.ini'
$book = Join-Path $dataDir 'XinTiao.Journal.log'
$prefs = Join-Path $dataDir 'XinTiao.ini'
$bond = Join-Path $dataDir 'XinTiao.Bond.ini'
$sentinel = Join-Path $stage 'XinTiao.Salary.ini'
[IO.File]::WriteAllText($sentinel, 'salary=777', $utf8)

function Start-IsolatedPet([string]$path) {
    $info = [Diagnostics.ProcessStartInfo]::new($path)
    $info.UseShellExecute = $false
    $info.WindowStyle = 'Hidden'
    $info.WorkingDirectory = Split-Path -Parent $path
    $info.EnvironmentVariables['USERPROFILE'] = $profileDir
    return [Diagnostics.Process]::Start($info)
}

Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;
using System.Text;
public static class TestPetWindow {
    public delegate bool WindowVisitor(IntPtr hwnd,IntPtr state);
    [DllImport("user32.dll")] public static extern bool EnumThreadWindows(uint thread,WindowVisitor visitor,IntPtr param);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] public static extern int GetWindowText(IntPtr h,StringBuilder title,int count);
    [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h,uint m,IntPtr wp,IntPtr lp);
    [DllImport("user32.dll",EntryPoint="GetWindowLongW")] public static extern int GetWindowLong(IntPtr h,int i);
    public static IntPtr Find(int thread) {
        var w=IntPtr.Zero;
        EnumThreadWindows((uint)thread,delegate(IntPtr h,IntPtr s){
            var title=new StringBuilder(256);
            GetWindowText(h,title,256);
            if(title.ToString()=="XinTiao"){w=h;return false;}
            return true;
        },IntPtr.Zero);
        return w;
    }
}
'@

foreach ($i in 'fresh','saved','moved') {
    $target = if ($i -eq 'moved') { $copy } else { $exe }
    $p = Start-IsolatedPet $target
    $h=[IntPtr]::Zero
    try {
        [void]$p.WaitForInputIdle(12000)
        for ($n=0; $n -lt 40 -and !$p.HasExited -and $h -eq [IntPtr]::Zero; $n++) {
            Start-Sleep -Milliseconds 200
            $p.Refresh()
            foreach ($t in $p.Threads) {
                $h=[TestPetWindow]::Find($t.Id)
                if ($h -ne [IntPtr]::Zero) {break}
            }
        }
        if ($h -eq [IntPtr]::Zero) {throw 'No pet window'}
        Start-Sleep -Milliseconds 1500
        $style = [TestPetWindow]::GetWindowLong($h,-20)
        if ($p.HasExited -or !($style -band 0x80) -or ($style -band 0x40000)) {throw 'Startup or Alt+Tab failed'}
        "Run $i startup OK. HWND=$h ToolWindow=True AppWindow=False"
        if ($i -eq 'saved') {
            foreach ($second in $exe, $copy) {
                $duplicate = Start-IsolatedPet $second
                if (!$duplicate.WaitForExit(8000)) {
                    [void]$duplicate.CloseMainWindow()
                    throw "Duplicate process survived: $($duplicate.Id)"
                }
                if ($duplicate.ExitCode -ne 0 -or $p.HasExited) { throw 'Incorrect instance exited' }
            }
            if (@(Get-ChildItem -LiteralPath $other -Force).Count -ne 1) { throw 'Duplicate wrote data' }
            Write-Output 'PASS repeated launch from the same and another folder'
        }
    } finally {
        if (!$p.HasExited) {
            if ($h -ne [IntPtr]::Zero){[void][TestPetWindow]::PostMessage($h,0x10,[IntPtr]::Zero,[IntPtr]::Zero)}
            else {[void]$p.CloseMainWindow()}
            if (!$p.WaitForExit(8000)){throw "Test window did not exit, test PID $($p.Id)"}
        }
    }
    "Run $i exit = "+$p.ExitCode
    if ($p.ExitCode -ne 0) {throw "Startup failed"}
    if ([IO.File]::ReadAllText($sentinel) -ne 'salary=777' -or
        @(Get-ChildItem -LiteralPath $stage -File).Count -ne 2 -or
        @(Get-ChildItem -LiteralPath $other -File).Count -ne 1) { throw 'Data written beside an EXE' }
    if ($i -eq 'fresh') {
        if (!(Test-Path $bond) -or !(Test-Path $prefs) -or
            [IO.File]::ReadAllLines($salary) -contains 'salary=777') { throw 'Profile isolation failed' }
        Write-Output 'PASS new profile, no automatic migration'
        [IO.File]::WriteAllLines($salary, @('salary=12000','total=3456','today=12','working=0','claimed_milestones=3'), $utf8)
        [IO.File]::WriteAllLines($prefs, @('outfit=JK','topmost=0','typingCompanion=0','headPat=0'), $utf8)
        [IO.File]::WriteAllLines($book, @('d0:0','s2@2','d0:0@2'), $utf8)
        [IO.File]::WriteAllText($bond, ("1|" + (Get-Date -Format yyyyMMdd) + "|42|0|0|0|0|0"), $utf8)
        $bookHash = (Get-FileHash $book).Hash
        continue
    }
    $state = [IO.File]::ReadAllLines($salary)
    $options = [IO.File]::ReadAllLines($prefs)
    if ($state -notcontains 'salary=12000' -or $state -notcontains 'total=3456' -or
        $state -notcontains 'today=12' -or $state -notcontains 'claimed_milestones=3' -or
        $options -notcontains 'outfit=JK' -or $options -notcontains 'headPat=0' -or
        [IO.File]::ReadAllText($bond).Split('|')[2] -ne '42' -or
        (Get-FileHash $book).Hash -ne $bookHash) { throw "Save mismatch after $i" }
    Write-Output "PASS $i preserves salary, reward milestones, journal, outfit, preferences and bond"
}
