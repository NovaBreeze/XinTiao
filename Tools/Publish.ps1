# Build the portable Windows x64 release without reading or copying user saves.
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$fx = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$project = Join-Path $root 'XinTiao.csproj'
$refs = Join-Path $root 'obj\Net48ReferencePack\build'
$flags = @('/nologo', '/verbosity:minimal', '/tv:4.0', '/t:Rebuild', '/p:Configuration=Release', '/p:PlatformTarget=x64')
if (Test-Path -LiteralPath "$refs\.NETFramework\v4.8\mscorlib.dll") {
    $flags += "/p:TargetFrameworkRootPath=$refs/"
} elseif (!(Test-Path -LiteralPath ([IO.Path]::Combine([Environment]::GetFolderPath('ProgramFilesX86'),
        'Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8\mscorlib.dll')))) {
    throw 'Install the .NET Framework 4.8 Developer Pack before publishing.'
}

Push-Location -LiteralPath $root
try {
    foreach ($kind in 'Raw','Packed') {
        # Legacy WPF derives the embedded stream name by splitting on backslashes.
        $folder = "obj\Publish\$kind"
        $pack = ($kind -eq 'Packed').ToString()
        & "$fx\MSBuild.exe" $project @flags "/p:IntermediateOutputPath=$folder\" "/p:OutputPath=$folder\bin\" "/p:PackLossless=$pack"
        if ($LASTEXITCODE) { throw "Failed to build $kind." }
    }
    $raw = 'obj\Publish\Raw\bin\XinTiao.exe'
    $packed = 'obj\Publish\Packed\bin\XinTiao.exe'
    & "$fx\csc.exe" /nologo /platform:x64 "/lib:$fx\WPF" /r:System.Xaml.dll /r:WindowsBase.dll /r:PresentationCore.dll /r:PresentationFramework.dll /out:obj\Publish\PackageChecks.exe Tests\PackageChecks.cs
    if ($LASTEXITCODE) { throw 'Failed to build the package verifier.' }
    & .\obj\Publish\PackageChecks.exe $raw $packed
    if ($LASTEXITCODE) { throw 'Embedded resources failed verification.' }

    $version = (Get-Item -LiteralPath $packed).VersionInfo.ProductVersion
    if ($version -notmatch '^\d+\.\d+\.\d+$') { throw "Invalid product version $version" }
    $dest = Join-Path $root "output\XinTiao-$version-win-x64"
    [void][IO.Directory]::CreateDirectory($dest)
    if (Get-ChildItem -Force -LiteralPath $dest | Where-Object { $_.Name -ne 'XinTiao.exe' }) {
        throw "Output folder is not clean. Move the existing files to a safe location first: $dest"
    }
    $file = Join-Path $dest 'XinTiao.exe'
    Copy-Item -LiteralPath $packed -Destination $file
    if ((Get-FileHash -LiteralPath $file).Hash -ne (Get-FileHash -LiteralPath $packed).Hash) {
        throw 'Published EXE failed the checksum check.'
    }
    Write-Output ("{0:N2} MiB -> {1:N2} MiB" -f ((Get-Item $raw).Length/1MB), ((Get-Item $file).Length/1MB))
    Write-Output $file
}
finally { Pop-Location }
