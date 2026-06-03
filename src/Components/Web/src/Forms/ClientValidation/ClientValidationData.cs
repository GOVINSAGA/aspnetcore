// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Microsoft.AspNetCore.Components.Forms.ClientValidation;

internal sealed class ClientValidationData : IComponent
{
    private RenderHandle _handle;
    private bool _hasRendered;

    [Inject] private ClientValidationProvider Provider { get; set; }

    [CascadingParameter] private EditContext? EditContext { get; set; }

    public void Attach(RenderHandle renderHandle) => _handle = renderHandle;

    public Task SetParametersAsync(ParameterView parameters)
    {
        parameters.SetParameterProperties(this);

        if (_hasRendered)
        {
            return Task.CompletedTask;
        }

        _hasRendered = true;

        if (EditContext is null || !EditContext.Properties.TryGetValue(typeof(ClientValidationMarker), out _))
        {
            return Task.CompletedTask;
        }
    }
}
