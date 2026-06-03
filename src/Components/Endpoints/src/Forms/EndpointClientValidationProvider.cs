// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Collections.Concurrent;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Forms.ClientValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Validation;

namespace Microsoft.AspNetCore.Components.Endpoints.Forms;

internal class EndpointClientValidationProvider : ClientValidationProvider
{
    // Stores only culture-independent reflection results. Display name and error message text
    // are resolved per call so the output respects CultureInfo.CurrentUICulture.
    private readonly ConcurrentDictionary<(Type ModelType, string FieldName), FieldMetadata> _metadataCache = new();

    private readonly IValidationLocalizer? _validationLocalizer;

    [UnconditionalSuppressMessage("Trimming", "IL2066",
        Justification = "Preserves ValidationOptions's parameterless constructor used by Microsoft.Extensions.Options to materialize IOptions<ValidationOptions>.")]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor, typeof(ValidationOptions))]
    public EndpointClientValidationProvider(IServiceProvider serviceProvider)
    {
        _validationLocalizer = serviceProvider.GetService<IOptions<ValidationOptions>>()?.Value?.Localizer;
    }

    public override ClientValidationFormDescriptor? GetFormDescriptor(EditContext editContext)
    {
        throw new NotImplementedException();
    }

    // All fields are culture-independent; localized text is resolved per call. At most one of
    // ResourceDisplayAttribute and LiteralDisplayName is non-null; both null means the property
    // has no display attribute.
    private readonly struct FieldMetadata(
        ValidationAttribute[] validationAttributes,
        Type? declaringType,
        DisplayAttribute? resourceDisplayAttribute,
        string? literalDisplayName)
    {
        // FieldMetadata.Empty is the sentinel for "no validatable property by this name".
        public static readonly FieldMetadata Empty = new(
            validationAttributes: [],
            declaringType: null,
            resourceDisplayAttribute: null,
            literalDisplayName: null);

        public ValidationAttribute[] ValidationAttributes { get; } = validationAttributes;

        public Type? DeclaringType { get; } = declaringType;

        // [Display(Name=..., ResourceType=...)]
        public DisplayAttribute? ResourceDisplayAttribute { get; } = resourceDisplayAttribute;

        // [Display(Name="X")] (no ResourceType) or [DisplayName("X")].
        public string? LiteralDisplayName { get; } = literalDisplayName;
    }

    [UnconditionalSuppressMessage("Trimming", "IL2070", Justification = "Model types are application code and are preserved by default.")]
    private static FieldMetadata BuildMetadata(Type modelType, string fieldName)
    {
        var property = modelType.GetProperty(fieldName, BindingFlags.Public | BindingFlags.Instance);
        if (property is null)
        {
            return FieldMetadata.Empty;
        }

        var validationAttributes = property.GetCustomAttributes<ValidationAttribute>(inherit: true).ToArray();

        var displayAttribute = property.GetCustomAttribute<DisplayAttribute>(inherit: true);
        DisplayAttribute? resourceDisplayAttribute = null;
        string? literalDisplayName = null;

        if (displayAttribute is { ResourceType: not null, Name: not null })
        {
            resourceDisplayAttribute = displayAttribute;
        }
        else
        {
            literalDisplayName = displayAttribute?.Name
                ?? property.GetCustomAttribute<DisplayNameAttribute>(inherit: true)?.DisplayName;
        }

        return new FieldMetadata(validationAttributes, property.DeclaringType, resourceDisplayAttribute, literalDisplayName);
    }
}
