@echo off
echo ====================================================
echo   Building PvZ Fusion Mods (.NET 6)
echo ====================================================

powershell -Command "$refs = Get-ChildItem 'C:\Program Files\dotnet\shared\Microsoft.NETCore.App\6.0.36\System*.dll' | Where-Object { $_.Name -notmatch 'Native' } | ForEach-Object { '/r:\"\"' + $_.FullName + '\"\"' }; $extra = @('/r:\"\"C:\Program Files\dotnet\shared\Microsoft.NETCore.App\6.0.36\netstandard.dll\"\"', '/r:\"\"C:\Program Files\dotnet\shared\Microsoft.NETCore.App\6.0.36\mscorlib.dll\"\"'); $lib = Get-ChildItem 'lib\*.dll' -Recurse | ForEach-Object { '/r:\"\"' + $_.FullName + '\"\"' }; New-Item -ItemType Directory -Path 'src\CharmatronAutoFeed\bin\Release' -Force | Out-Null; $args = @('/noconfig', '/target:library', '/out:src\CharmatronAutoFeed\bin\Release\CharmatronAutoFeedMetalObject.dll') + $refs + $extra + $lib + @('src\CharmatronAutoFeed\CharmatronAutoFeed.cs'); & 'dotnet' 'C:\Program Files\dotnet\sdk\9.0.309\Roslyn\bincore\csc.dll' $args"

if exist "src\CharmatronAutoFeed\bin\Release\CharmatronAutoFeedMetalObject.dll" (
    echo.
    echo [BUILD SUCCESSFUL] File built: src\CharmatronAutoFeed\bin\Release\CharmatronAutoFeedMetalObject.dll
) else (
    echo.
    echo [BUILD FAILED] Could not build CharmatronAutoFeedMetalObject.dll
)

powershell -Command "$refs = Get-ChildItem 'C:\Program Files\dotnet\shared\Microsoft.NETCore.App\6.0.36\System*.dll' | Where-Object { $_.Name -notmatch 'Native' } | ForEach-Object { '/r:\"\"' + $_.FullName + '\"\"' }; $extra = @('/r:\"\"C:\Program Files\dotnet\shared\Microsoft.NETCore.App\6.0.36\netstandard.dll\"\"', '/r:\"\"C:\Program Files\dotnet\shared\Microsoft.NETCore.App\6.0.36\mscorlib.dll\"\"'); $lib = Get-ChildItem 'lib\*.dll' -Recurse | ForEach-Object { '/r:\"\"' + $_.FullName + '\"\"' }; New-Item -ItemType Directory -Path 'src\UltimateBigChomperFix\bin\Release' -Force | Out-Null; $args = @('/noconfig', '/target:library', '/out:src\UltimateBigChomperFix\bin\Release\UltimateBigChomperFix.dll') + $refs + $extra + $lib + @('src\UltimateBigChomperFix\UltimateBigChomperFix.cs'); & 'dotnet' 'C:\Program Files\dotnet\sdk\9.0.309\Roslyn\bincore\csc.dll' $args"

if exist "src\UltimateBigChomperFix\bin\Release\UltimateBigChomperFix.dll" (
    echo.
    echo [BUILD SUCCESSFUL] File built: src\UltimateBigChomperFix\bin\Release\UltimateBigChomperFix.dll
) else (
    echo.
    echo [BUILD FAILED] Could not build UltimateBigChomperFix.dll
)

powershell -Command "$refs = Get-ChildItem 'C:\Program Files\dotnet\shared\Microsoft.NETCore.App\6.0.36\System*.dll' | Where-Object { $_.Name -notmatch 'Native' } | ForEach-Object { '/r:\"\"' + $_.FullName + '\"\"' }; $extra = @('/r:\"\"C:\Program Files\dotnet\shared\Microsoft.NETCore.App\6.0.36\netstandard.dll\"\"', '/r:\"\"C:\Program Files\dotnet\shared\Microsoft.NETCore.App\6.0.36\mscorlib.dll\"\"'); $lib = Get-ChildItem 'lib\*.dll' -Recurse | ForEach-Object { '/r:\"\"' + $_.FullName + '\"\"' }; New-Item -ItemType Directory -Path 'src\SynergyIconPreview\bin\Release' -Force | Out-Null; $args = @('/noconfig', '/target:library', '/out:src\SynergyIconPreview\bin\Release\SynergyIconPreview.dll') + $refs + $extra + $lib + @('src\SynergyIconPreview\SynergyIconPreview.cs'); & 'dotnet' 'C:\Program Files\dotnet\sdk\9.0.309\Roslyn\bincore\csc.dll' $args"

if exist "src\SynergyIconPreview\bin\Release\SynergyIconPreview.dll" (
    echo.
    echo [BUILD SUCCESSFUL] File built: src\SynergyIconPreview\bin\Release\SynergyIconPreview.dll
) else (
    echo.
    echo [BUILD FAILED] Could not build SynergyIconPreview.dll
)

powershell -Command "$refs = Get-ChildItem 'C:\Program Files\dotnet\shared\Microsoft.NETCore.App\6.0.36\System*.dll' | Where-Object { $_.Name -notmatch 'Native' } | ForEach-Object { '/r:\"\"' + $_.FullName + '\"\"' }; $extra = @('/r:\"\"C:\Program Files\dotnet\shared\Microsoft.NETCore.App\6.0.36\netstandard.dll\"\"', '/r:\"\"C:\Program Files\dotnet\shared\Microsoft.NETCore.App\6.0.36\mscorlib.dll\"\"'); $lib = Get-ChildItem 'lib\*.dll' -Recurse | ForEach-Object { '/r:\"\"' + $_.FullName + '\"\"' }; New-Item -ItemType Directory -Path 'src\LaserPumpkinOmniInherit\bin\Release' -Force | Out-Null; $args = @('/noconfig', '/target:library', '/out:src\LaserPumpkinOmniInherit\bin\Release\LaserPumpkinOmniInherit.dll') + $refs + $extra + $lib + @('src\LaserPumpkinOmniInherit\LaserPumpkinOmniInherit.cs'); & 'dotnet' 'C:\Program Files\dotnet\sdk\9.0.309\Roslyn\bincore\csc.dll' $args"

if exist "src\LaserPumpkinOmniInherit\bin\Release\LaserPumpkinOmniInherit.dll" (
    echo.
    echo [BUILD SUCCESSFUL] File built: src\LaserPumpkinOmniInherit\bin\Release\LaserPumpkinOmniInherit.dll
) else (
    echo.
    echo [BUILD FAILED] Could not build LaserPumpkinOmniInherit.dll
)

powershell -Command "$refs = Get-ChildItem 'C:\Program Files\dotnet\shared\Microsoft.NETCore.App\6.0.36\System*.dll' | Where-Object { $_.Name -notmatch 'Native' } | ForEach-Object { '/r:\"\"' + $_.FullName + '\"\"' }; $extra = @('/r:\"\"C:\Program Files\dotnet\shared\Microsoft.NETCore.App\6.0.36\netstandard.dll\"\"', '/r:\"\"C:\Program Files\dotnet\shared\Microsoft.NETCore.App\6.0.36\mscorlib.dll\"\"'); $lib = Get-ChildItem 'lib\*.dll' -Recurse | ForEach-Object { '/r:\"\"' + $_.FullName + '\"\"' }; $srcs = Get-ChildItem 'src\AffinityHudTFT\*.cs' | ForEach-Object { $_.FullName }; New-Item -ItemType Directory -Path 'src\AffinityHudTFT\bin\Release' -Force | Out-Null; $args = @('/noconfig', '/target:library', '/resource:src\AffinityHudTFT\Resources\affinity-icons.bin,AffinityHudTFT.Resources.affinity-icons.bin', '/out:src\AffinityHudTFT\bin\Release\AffinityHudTFT.dll') + $refs + $extra + $lib + $srcs; & 'dotnet' 'C:\Program Files\dotnet\sdk\9.0.309\Roslyn\bincore\csc.dll' $args"

if exist "src\AffinityHudTFT\bin\Release\AffinityHudTFT.dll" (
    echo.
    echo [BUILD SUCCESSFUL] File built: src\AffinityHudTFT\bin\Release\AffinityHudTFT.dll
) else (
    echo.
    echo [BUILD FAILED] Could not build AffinityHudTFT.dll
)

powershell -Command "$refs = Get-ChildItem 'C:\Program Files\dotnet\shared\Microsoft.NETCore.App\6.0.36\System*.dll' | Where-Object { $_.Name -notmatch 'Native' } | ForEach-Object { '/r:\"\"' + $_.FullName + '\"\"' }; $extra = @('/r:\"\"C:\Program Files\dotnet\shared\Microsoft.NETCore.App\6.0.36\netstandard.dll\"\"', '/r:\"\"C:\Program Files\dotnet\shared\Microsoft.NETCore.App\6.0.36\mscorlib.dll\"\"'); $lib = Get-ChildItem 'lib\*.dll' -Recurse | ForEach-Object { '/r:\"\"' + $_.FullName + '\"\"' }; $srcs = Get-ChildItem 'src\InvestmentAffinityExpanded\*.cs' | ForEach-Object { $_.FullName }; New-Item -ItemType Directory -Path 'src\InvestmentAffinityExpanded\bin\Release' -Force | Out-Null; $args = @('/noconfig', '/target:library', '/out:src\InvestmentAffinityExpanded\bin\Release\InvestmentAffinityExpanded.dll') + $refs + $extra + $lib + $srcs; & 'dotnet' 'C:\Program Files\dotnet\sdk\9.0.309\Roslyn\bincore\csc.dll' $args"

if exist "src\InvestmentAffinityExpanded\bin\Release\InvestmentAffinityExpanded.dll" (
    echo.
    echo [BUILD SUCCESSFUL] File built: src\InvestmentAffinityExpanded\bin\Release\InvestmentAffinityExpanded.dll
) else (
    echo.
    echo [BUILD FAILED] Could not build InvestmentAffinityExpanded.dll
)

powershell -Command "$refs = Get-ChildItem 'C:\Program Files\dotnet\shared\Microsoft.NETCore.App\6.0.36\System*.dll' | Where-Object { $_.Name -notmatch 'Native' } | ForEach-Object { '/r:\"\"' + $_.FullName + '\"\"' }; $extra = @('/r:\"\"C:\Program Files\dotnet\shared\Microsoft.NETCore.App\6.0.36\netstandard.dll\"\"', '/r:\"\"C:\Program Files\dotnet\shared\Microsoft.NETCore.App\6.0.36\mscorlib.dll\"\"'); $lib = Get-ChildItem 'lib\*.dll' -Recurse | ForEach-Object { '/r:\"\"' + $_.FullName + '\"\"' }; New-Item -ItemType Directory -Path 'src\UltimatePortalSniperFix\bin\Release' -Force | Out-Null; $args = @('/noconfig', '/target:library', '/out:src\UltimatePortalSniperFix\bin\Release\UltimatePortalSniperFix.dll') + $refs + $extra + $lib + @('src\UltimatePortalSniperFix\UltimatePortalSniperFix.cs'); & 'dotnet' 'C:\Program Files\dotnet\sdk\9.0.309\Roslyn\bincore\csc.dll' $args"

if exist "src\UltimatePortalSniperFix\bin\Release\UltimatePortalSniperFix.dll" (
    echo.
    echo [BUILD SUCCESSFUL] File built: src\UltimatePortalSniperFix\bin\Release\UltimatePortalSniperFix.dll
) else (
    echo.
    echo [BUILD FAILED] Could not build UltimatePortalSniperFix.dll
)
pause
