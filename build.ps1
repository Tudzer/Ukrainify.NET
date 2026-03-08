$msbuild = & "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -requires Microsoft.Component.MSBuild -find MSBuild\**\Bin\MSBuild.exe

# Build .NET Framework installers
& $msbuild Ukrainify.sln -p:Configuration=Release -p:Platform=x64

# Publish .NET 8 tools
dotnet publish Tools/Packer/Packer.csproj -c Release
dotnet publish Tools/PatchCreator/PatchCreator.csproj -c Release
dotnet publish Tools/InstallerCreator/InstallerCreator.csproj -c Release
