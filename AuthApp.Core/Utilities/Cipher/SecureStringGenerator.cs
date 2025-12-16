using System;
using System.Security.Cryptography;
public static class SecureStringGenerator
{
    private const int MIN_LENGTH = 12;

    private const string UPPERCASE = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string LOWERCASE = "abcdefghijklmnopqrstuvwxyz";
    private const string DIGITS = "0123456789";
    private const string SPECIAL = "!@#$%^&*()_+{}";

    private static readonly char[] ALL_CHARS = (UPPERCASE + LOWERCASE + DIGITS + SPECIAL).ToCharArray();

    public static string Generate(int length)
    {
        if (length < MIN_LENGTH)
            throw new ArgumentException($"Length must be at least {MIN_LENGTH} characters.", nameof(length));

        char[] result = new char[length];

        // Ensure at least one character from each category
        result[0] = GetRandomChar(UPPERCASE);
        result[1] = GetRandomChar(LOWERCASE);
        result[2] = GetRandomChar(DIGITS);
        result[3] = GetRandomChar(SPECIAL);

        // Fill the rest with random characters
        for (int i = 4; i < length; i++)
            result[i] = GetRandomChar(ALL_CHARS);

        // Shuffle the array to mix the guaranteed characters
        Shuffle(result);

        return new string(result);
    }

    private static char GetRandomChar(string source)
    {
        return source[RandomNumberGenerator.GetInt32(source.Length)];
    }

    private static char GetRandomChar(char[] source)
    {
        return source[RandomNumberGenerator.GetInt32(source.Length)];
    }

    private static void Shuffle(char[] array)
    {
        for (int i = array.Length - 1; i > 0; i--)
        {
            int j = RandomNumberGenerator.GetInt32(i + 1);
            (array[i], array[j]) = (array[j], array[i]);
        }
    }
}
