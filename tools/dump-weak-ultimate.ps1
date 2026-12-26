param(
    [Parameter(ValueFromRemainingArguments = $true)]
    [string[]]$ToolArgs
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot
$srcFile  = Join-Path $PSScriptRoot "DumpWeakUltimatePlants.cs"
$binDir   = Join-Path $PSScriptRoot "bin"
$outDll   = Join-Path $binDir "DumpWeakUltimatePlants.dll"
$cfgFile  = Join-Path $binDir "DumpWeakUltimatePlants.runtimeconfig.json"

# Find latest installed .NET SDK + matching shared runtime
$sdkRoot = "C:\Program Files\dotnet\sdk"
$netRoot = "C:\Program Files\dotnet\shared\Microsoft.NETCore.App"
$sdkDir  = (Get-ChildItem $sdkRoot | Sort-Object Name -Descending | Select-Object -First 1).FullName
$netDir  = (Get-ChildItem $netRoot | Sort-Object Name -Descending | Select-Object -First 1)
$major   = $netDir.Name.Split('.')[0]
$cscDll  = Join-Path $sdkDir "Roslyn\bincore\csc.dll"

# Recompile only if binary is missing or source is newer
$needsBuild = (-not (Test-Path $outDll)) -or ((Get-Item $srcFile).LastWriteTimeUtc -gt (Get-Item $outDll).LastWriteTimeUtc)
if ($needsBuild) {
    New-Item -ItemType Directory -Force -Path $binDir | Out-Null
    & dotnet $cscDll -nologo -target:exe -out:$outDll `
        -r:"$($netDir.FullName)\System.Private.CoreLib.dll" `
        -r:"$($netDir.FullName)\System.Runtime.dll" `
        -r:"$($netDir.FullName)\System.Console.dll" `
        -r:"$($netDir.FullName)\System.Linq.dll" `
        -r:"$($netDir.FullName)\System.Collections.dll" `
        -r:"$($netDir.FullName)\System.Reflection.Metadata.dll" `
        -r:"$($netDir.FullName)\System.Collections.Immutable.dll" `
        -r:"$($netDir.FullName)\System.IO.FileSystem.dll" `
        $srcFile

    if ($LASTEXITCODE -ne 0) {
        exit $LASTEXITCODE
    }

    "{`"runtimeOptions`":{`"tfm`":`"net$major.0`",`"framework`":{`"name`":`"Microsoft.NETCore.App`",`"version`":`"$major.0.0`"}}}" | Set-Content -Encoding UTF8 $cfgFile
}

Push-Location $repoRoot
try {
    & dotnet $outDll @ToolArgs
    exit $LASTEXITCODE
} finally {
    Pop-Location
}
