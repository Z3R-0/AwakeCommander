// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using AwakeCommander.Commands;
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
        return [
            new ListItem(new AwakeHoursCommand(time: 2))
            {
                Title = "Keep PC awake for the next 2 hours"
            },
            new ListItem(new AwakeHoursCommand(input: "eod"))
            {
                Title = "Keep PC awake until 17:00 (5 PM)"
            }
        ];
    }
}
