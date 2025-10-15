// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.CommandPalette.Extensions;
using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace AwakeCommander;

[Guid("02da5d38-ff76-4cfa-b36f-62b433cf84d3")]
public sealed partial class AwakeCommander(ManualResetEvent extensionDisposedEvent) : IExtension, IDisposable {
    private readonly ManualResetEvent _extensionDisposedEvent = extensionDisposedEvent;

    private readonly AwakeCommanderCommandsProvider _provider = new();

    public object? GetProvider(ProviderType providerType) {
        return providerType switch {
            ProviderType.Commands => _provider,
            _ => null,
        };
    }

    public void Dispose() => _extensionDisposedEvent.Set();
}
