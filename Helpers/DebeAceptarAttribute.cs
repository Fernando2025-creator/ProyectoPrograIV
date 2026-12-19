using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CafeteriaMVC.Helpers
{
    /// <summary>
    /// Valida que el usuario haya marcado una casilla de aceptacion.
    /// Se usa en el registro para exigir los terminos y condiciones.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public sealed class DebeAceptarAttribute : ValidationAttribute, IClientModelValidator
    {
        private const string RuleName = "debeaceptar";

        public DebeAceptarAttribute()
            : base("Debes aceptar los términos y condiciones.")
        {
        }

        public override bool IsValid(object? value) => value is true;

        public void AddValidation(ClientModelValidationContext context)
        {
            ArgumentNullException.ThrowIfNull(context);

            MergeAttribute(context.Attributes, "data-val", "true");
            MergeAttribute(context.Attributes, $"data-val-{RuleName}", FormatErrorMessage(context.ModelMetadata.GetDisplayName()));
        }

        private static void MergeAttribute(IDictionary<string, string> attributes, string key, string value)
        {
            if (!attributes.ContainsKey(key))
            {
                attributes.Add(key, value);
            }
        }
    }
}
