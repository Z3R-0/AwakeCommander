// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace AwakeCommander;

public partial class AwakeCommanderCommandsProvider : CommandProvider
{
    private readonly ICommandItem[] _commands;

    public AwakeCommanderCommandsProvider()
    {
        DisplayName = "Awake Commander";
        Icon = IconHelpers.FromRelativePath("Assets\\StoreLogo.png");
        _commands = [
            new CommandItem(new AwakeCommanderPage()) { Title = DisplayName },
        ];
    }

    public override ICommandItem[] TopLevelCommands()
    {
        return _commands;
    }

}
