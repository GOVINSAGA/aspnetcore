// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;

namespace Microsoft.AspNetCore.Components.Forms;

[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class ClientValidationMarker
{
    public static readonly object Key = typeof(ClientValidationMarker);

    public static readonly ClientValidationMarker Instance = new();

    private ClientValidationMarker() { }
}
