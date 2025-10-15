// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace AwakeCommander;

internal sealed partial class AwakeCommanderPage : ListPage {
    public AwakeCommanderPage() {
        Icon = IconHelpers.FromRelativePath("Assets\\StoreLogo.png");
        Title = "Awake Commander";
        Name = "Open";
    }

    public override IListItem[] GetItems() {
        var command = new OpenUrlCommand("https://learn.microsoft.com/windows/powertoys/command-palette/adding-commands");
        return [
            new ListItem(command)
        {
            Title = "Open the Command Palette documentation",
        }
        ];
    }
}
