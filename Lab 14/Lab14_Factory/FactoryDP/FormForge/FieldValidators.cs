namespace FactoryDP.FormForge
{
    // Product: every form field type has its own validation rule
    internal interface IFieldValidator
    {
        bool IsValid(string value);
    }

    internal class TextValidator : IFieldValidator
    {
        public bool IsValid(string value)
        {
            return !string.IsNullOrWhiteSpace(value);
        }
    }

    internal class EmailValidator : IFieldValidator
    {
        public bool IsValid(string value)
        {
            int at = value.IndexOf('@');
            return at > 0 && value.IndexOf('.', at) > at + 1 && !value.EndsWith('.');
        }
    }

    internal class NumberValidator : IFieldValidator
    {
        public bool IsValid(string value)
        {
            return int.TryParse(value, out _);
        }
    }
}
