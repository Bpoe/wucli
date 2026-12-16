# Windows Update Command Line Interface
**wucli** is a command line interface for using Windows Update. 

**wucli.exe --help**
```
Description:
  Command line interface for working with Windows Updates.

Usage:
  wucli [command] [options]

Options:
  -?, -h, --help  Show help and usage information
  --version       Show version information

Commands:
  install         Install all available updates on this machine.
  list-available  Get the updates that are available for this machine.
  list-installed  Get the updates that are installed on this machine.
```

**wucli.exe install --help**
```
Description:
  Install all available updates on this machine.

Usage:
  wucli install [options]

Options:
  -c, --criteria <criteria>  The criteria for updates (Default: "IsInstalled=0 AND IsHidden=0")
  -r, --reboot               Reboot the machine if any updates require a reboot.
  -?, -h, --help             Show help and usage information
  ```

## Build and publish

The project targets .NET 10 LTS on Windows x64. To publish, use a Visual Studio Developer Command Prompt with the .NET 10 SDK (or a newer SDK that supports targeting .NET 10). The Windows Update COM reference requires Visual Studio's MSBuild.

From the repository root:

```cmd
MSBuild.exe src\wucli\wucli.csproj /restore /t:Publish /p:Configuration=Release
```

The self-contained `wucli.exe` is written to `src\wucli\bin\Release\net10.0-windows\win-x64\publish`.

## Create a release

Tag a commit that includes the release workflow and push the tag to GitHub. Use `vMAJOR.MINOR.PATCH`, for example:

```shell
git tag v0.0.1
git push origin v0.0.1
```

GitHub Actions uses the tag without the `v` prefix as the executable version (`wucli.exe --version` prints `0.0.1`). It creates a GitHub Release with generated notes and attaches the self-contained Windows x64 executable.