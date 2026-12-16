namespace wucli;

using System.CommandLine;

public static class CommandExtensions
{
    public static RootCommand AddInstallCommand(this RootCommand rootCommand)
    {
        var criteriaOption = new Option<string>("--criteria", "-c")
        {
            Description = "The criteria for updates (Default: \"IsInstalled=0 AND IsHidden=0\")",
        };

        var rebootOption = new Option<bool>("--reboot", "-r")
        {
            Description = "Reboot the machine if any updates require a reboot.",
        };

        var installCommand = new Command("install", "Install all available updates on this machine.");
        installCommand.Options.Add(criteriaOption);
        installCommand.Options.Add(rebootOption);
        rootCommand.Subcommands.Add(installCommand);
        installCommand.SetAction((parseResult, _) => WindowsUpdates.Install(new WuOptions
        {
            Criteria = parseResult.GetValue(criteriaOption),
            Reboot = parseResult.GetValue(rebootOption),
        }));

        return rootCommand;
    }

    public static RootCommand AddListInstalledCommand(this RootCommand rootCommand)
    {
        var listCommand = new Command("list-installed", "Get the updates that are installed on this machine.");
        rootCommand.Subcommands.Add(listCommand);
        listCommand.SetAction((_, _) => WindowsUpdates.ListInstalled());

        return rootCommand;
    }

    public static RootCommand AddListAvailableCommand(this RootCommand rootCommand)
    {
        var criteriaOption = new Option<string>("--criteria", "-c")
        {
            Description = "The criteria for updates (Default: \"IsInstalled=0 AND IsHidden=0\")",
        };

        var listCommand = new Command("list-available", "Get the updates that are available for this machine.");
        listCommand.Options.Add(criteriaOption);
        rootCommand.Subcommands.Add(listCommand);
        listCommand.SetAction((parseResult, _) => WindowsUpdates.ListAvailable(new WuOptions
        {
            Criteria = parseResult.GetValue(criteriaOption),
        }));

        return rootCommand;
    }
}