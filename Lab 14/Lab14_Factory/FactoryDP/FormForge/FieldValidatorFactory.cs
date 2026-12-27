namespace FactoryDP.FormForge
{
    // Factory: picks the validator from the field type
    internal static class FieldValidatorFactory
    {
        public static IFieldValidator Create(string fieldType)
        {
            return fieldType.ToLowerInvariant() switch
            {
                "text" => new TextValidator(),
                "email" => new EmailValidator(),
                "number" => new NumberValidator(),
                _ => throw new ArgumentException($"Unsupported field: {fieldType}")
            };
        }
    }
}
