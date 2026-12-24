param([switch]$MenuOnly,[switch]$InteractionOnly,[switch]$GardenOnly,[switch]$BondOnly,[switch]$CampusOnly,[switch]$AlbumOnly)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$fx = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$compiler = Join-Path $fx 'csc.exe'
$testDir = Join-Path $root ('obj\WindowTest-' + [guid]::NewGuid().ToString('N'))
[IO.Directory]::CreateDirectory($testDir) | Out-Null
$binary = Join-Path $root 'bin\Release\XinTiao.exe'
Copy-Item -LiteralPath $binary -Destination $testDir
New-Item -ItemType File -Path (Join-Path $testDir 'isolated-tests.flag') | Out-Null
& $compiler /nologo /platform:x64 "/lib:$fx\WPF" /r:System.Xaml.dll /r:WindowsBase.dll /r:PresentationCore.dll /r:PresentationFramework.dll /r:System.Windows.Forms.dll /r:Microsoft.CSharp.dll /r:System.Drawing.dll "/r:$testDir\XinTiao.exe" "/out:$testDir\WindowChecks.exe" "$root\Tests\WindowChecks.cs"
if ($LASTEXITCODE) { throw 'Cannot compile WindowChecks.' }
if ($BondOnly -or !($MenuOnly -or $InteractionOnly -or $GardenOnly -or $AlbumOnly)) {
    & $compiler /nologo "/out:$testDir\BondChecks.exe" "$root\Services\BondProgress.cs" "$root\Services\BondIdleSchedule.cs" "$root\Tests\BondChecks.cs"
    if ($LASTEXITCODE) { throw 'Cannot compile BondChecks.' }
    & "$testDir\BondChecks.exe"
    if ($LASTEXITCODE) { throw 'BondChecks failed.' }
}
if ($MenuOnly -or $InteractionOnly -or $GardenOnly -or $BondOnly -or $CampusOnly -or $AlbumOnly) {
    Push-Location -LiteralPath $testDir
    try {
        $option = if ($AlbumOnly) { '--album' } elseif ($CampusOnly) { '--campus' } elseif ($BondOnly) { '--bond' } elseif ($GardenOnly) { '--garden' } elseif ($InteractionOnly) { '--interaction' } else { '--menu' }
        & .\WindowChecks.exe $option
        if ($LASTEXITCODE) { throw "Window checks failed ($option)." }
        Write-Output "Window snapshots in $testDir"
    }
    finally { Pop-Location }
    return
}
Push-Location -LiteralPath $root
try {
    & $compiler /nologo /platform:x64 "/lib:$fx\WPF" /r:System.Xaml.dll /r:WindowsBase.dll /r:PresentationCore.dll /r:PresentationFramework.dll "/out:$testDir\MotionChecks.exe" Views\LayeredPose.cs Views\WavingArm.cs Views\PageTurn.cs Tests\MotionChecks.cs
    if ($LASTEXITCODE) { throw 'Cannot compile MotionChecks.' }
    & "$testDir\MotionChecks.exe"
    if ($LASTEXITCODE) { throw 'MotionChecks failed.' }
    & $compiler /nologo /platform:x64 "/lib:$fx\WPF" /r:System.Xaml.dll /r:WindowsBase.dll /r:PresentationCore.dll /r:PresentationFramework.dll "/out:$testDir\JointChecks.exe" Views\LayeredPose.cs Views\WavingArm.cs Views\PageTurn.cs Views\PetFigure.cs Views\PoseArt.cs Views\TapAct.cs Views\TapHair.cs Views\TapEffects.cs Views\CampusArt.cs Views\CampusBackpack.cs Views\CampusAct.cs Views\CampusRecess.cs Views\CampusRecessEffects.cs Views\CampusDaily.cs Views\CampusIdle.cs Views\CampusBracelet.cs Views\CampusEffects.cs Views\CompanionAct.cs Views\CompanionEffects.cs Services\CompanionSchedule.cs Tests\JointChecks.cs
    if ($LASTEXITCODE) { throw 'Cannot compile JointChecks.' }
    & "$testDir\JointChecks.exe"
    if ($LASTEXITCODE) { throw 'JointChecks failed.' }
    & $compiler /nologo "/out:$testDir\ScheduleChecks.exe" Services\CompanionSchedule.cs Tests\ScheduleChecks.cs
    if ($LASTEXITCODE) { throw 'Cannot compile ScheduleChecks.' }
    & "$testDir\ScheduleChecks.exe"
    if ($LASTEXITCODE) { throw 'ScheduleChecks failed.' }
    & $compiler /nologo /platform:x64 "/lib:$fx\WPF" /r:System.Xaml.dll /r:WindowsBase.dll /r:PresentationCore.dll /r:PresentationFramework.dll /main:RewardChecks "/out:$testDir\RewardChecks.exe" Views\LayeredPose.cs Views\WavingArm.cs Views\PageTurn.cs Views\PetFigure.cs Views\RewardIcon.cs Views\RewardFood.cs Views\RewardKeepsakes.cs Views\RewardAct.cs Views\RewardMotion.cs Views\GiftMotion.cs Views\PoseArt.cs Views\TapAct.cs Views\TapHair.cs Views\TapEffects.cs Services\SalarySession.cs Services\RewardSchedule.cs Services\GiftBook.cs Tools\AnimationPreview.cs Tests\RewardChecks.cs
    if ($LASTEXITCODE) { throw 'Cannot compile RewardChecks.' }
    & "$testDir\RewardChecks.exe"
    if ($LASTEXITCODE) { throw 'RewardChecks failed.' }
}
finally { Pop-Location }
Push-Location -LiteralPath $testDir
try {
    & $compiler /nologo /out:SalaryChecks.exe "$root\Tests\SalaryChecks.cs" "$root\Services\SalarySession.cs" "$root\Services\RewardSchedule.cs" "$root\Services\GiftBook.cs"
    if ($LASTEXITCODE) { throw 'Cannot compile SalaryChecks.' }
    & .\SalaryChecks.exe
    if ($LASTEXITCODE) { throw 'SalaryChecks failed.' }
    & .\WindowChecks.exe
    if ($LASTEXITCODE) { throw 'WindowChecks failed.' }
    Write-Output "Rendering snapshots in $testDir"
}
finally { Pop-Location }
