// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Microsoft.AspNetCore.Components.Forms.ClientValidation;

public sealed class ClientValidationRule
{
    public ClientValidationRule(
        string name,
        string errorMessage,
        IReadOnlyDictionary<string, string>? parameters = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        ArgumentNullException.ThrowIfNull(errorMessage);
        Name = name;
        ErrorMessage = errorMessage;
        Parameters = parameters;
    }

    /// <summary>The rule name. Matches the name registered with the JS validator.</summary>
    public string Name { get; }

    /// <summary>The formatted error message for this rule.</summary>
    public string ErrorMessage { get; }

    /// <summary>
    /// Parameters passed to the JS validator at runtime. <see langword="null"/> when no parameters apply.
    /// </summary>
    public IReadOnlyDictionary<string, string>? Parameters { get; }
}
