namespace SGOS_G3
{
    internal sealed class StringTooLongException : Exception
    {
        internal int Length { get; }

        internal StringTooLongException(string value) : this($"The string '{value}' is too long to be used.", value)
        {
        }

        internal StringTooLongException(string message, string value) : base(message + $" Actual length: {value.Length}")
        {
            HResult = unchecked((int)0xF000_0001);
            Length = value.Length;
        }
    }
}
