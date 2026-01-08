namespace ClassLibrary
{
    public static class Extensions
    {
        public static T ThrowIfNull<T>(this T? value, string? paramName = null)
        {
            if (value is null)
                throw new ArgumentNullException(paramName ?? nameof(value));

            return value;
        }
    }
}
