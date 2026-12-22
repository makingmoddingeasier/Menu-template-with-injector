param(
    [string]$GamePath = 'C:\Program Files (x86)\Steam\steamapps\common\Gorilla Tag',
    [string]$OutputDirectory = (Join-Path $PSScriptRoot '..\artifacts')
)
$ErrorActionPreference='Stop'
$env:DOTNET_CLI_TELEMETRY_OPTOUT='1'
$env:DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1'
$env:DOTNET_GENERATE_ASPNET_CERTIFICATE='false'
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH='false'
$env:DOTNET_CLI_HOME=Join-Path $PSScriptRoot '..\obj\dotnet-home'
$bundle=Join-Path $OutputDirectory 'F-Injector'
& dotnet publish (Join-Path $PSScriptRoot 'App\App.csproj') -c Release --nologo --disable-build-servers --self-contained false -o $bundle
if($LASTEXITCODE -ne 0){throw 'External injector publish failed'}
New-Item -ItemType Directory -Path (Join-Path $bundle 'Payload') -Force | Out-Null
Copy-Item -LiteralPath (Join-Path $OutputDirectory 'F.dll') -Destination (Join-Path $bundle 'Payload\F.dll') -Force
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'README.md') -Destination (Join-Path $bundle 'README.md') -Force
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'ThirdParty\SharpMonoInjector\LICENSE') -Destination (Join-Path $bundle 'SharpMonoInjector-LICENSE.txt') -Force
$entries=Get-ChildItem -LiteralPath $bundle -Force
Compress-Archive -LiteralPath $entries.FullName -DestinationPath (Join-Path $OutputDirectory 'F-Injector.zip') -Force
Write-Output "Exported F.Injector.exe and F-Injector.zip to $OutputDirectory"