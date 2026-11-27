using System;

interface ICipher
{
    string encode(string text);
    string decode(string text);
}

class ACipher : ICipher
{
    private const string RuLow = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
    private const string RuUp = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
    private const string EnLow = "abcdefghijklmnopqrstuvwxyz";
    private const string EnUp = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

    public string encode(string text)
    {
        return Shift(text, 1);
    }

    public string decode(string text)
    {
        return Shift(text, -1);
    }

    private string Shift(string text, int k)
    {
        char[] buffer = text.ToCharArray();
        for (int i = 0; i < buffer.Length; i++)
        {
            char c = buffer[i];

            if (RuLow.IndexOf(c) >= 0)
                buffer[i] = Move(RuLow, c, k);
            else if (RuUp.IndexOf(c) >= 0)
                buffer[i] = Move(RuUp, c, k);
            else if (EnLow.IndexOf(c) >= 0)
                buffer[i] = Move(EnLow, c, k);
            else if (EnUp.IndexOf(c) >= 0)
                buffer[i] = Move(EnUp, c, k);
        }
        return new string(buffer);
    }

    private char Move(string alphabet, char c, int k)
    {
        int n = alphabet.Length;
        int index = (alphabet.IndexOf(c) + k) % n;
        if (index < 0)
            index += n;
        return alphabet[index];
    }
}

class BCipher : ICipher
{
    private const string RuLow = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
    private const string RuUp = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
    private const string EnLow = "abcdefghijklmnopqrstuvwxyz";
    private const string EnUp = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

    public string encode(string text)
    {
        return Mirror(text);
    }

    public string decode(string text)
    {
        return Mirror(text);
    }

    private string Mirror(string text)
    {
        char[] buffer = text.ToCharArray();
        for (int i = 0; i < buffer.Length; i++)
        {
            char c = buffer[i];

            if (RuLow.IndexOf(c) >= 0)
                buffer[i] = Flip(RuLow, c);
            else if (RuUp.IndexOf(c) >= 0)
                buffer[i] = Flip(RuUp, c);
            else if (EnLow.IndexOf(c) >= 0)
                buffer[i] = Flip(EnLow, c);
            else if (EnUp.IndexOf(c) >= 0)
                buffer[i] = Flip(EnUp, c);
        }
        return new string(buffer);
    }

    private char Flip(string alphabet, char c)
    {
        int index = alphabet.IndexOf(c);
        return alphabet[alphabet.Length - 1 - index];
    }
}

class Program
{
    static void Main()
    {
        string text = "Привет, World!";

        Console.WriteLine("Исходная строка: " + text);
        Console.WriteLine();

        ICipher a = new ACipher();
        string aEncoded = a.encode(text);
        string aDecoded = a.decode(aEncoded);
        Console.WriteLine("ACipher:");
        Console.WriteLine("  encode: " + aEncoded);
        Console.WriteLine("  decode: " + aDecoded);
        Console.WriteLine();

        ICipher b = new BCipher();
        string bEncoded = b.encode(text);
        string bDecoded = b.decode(bEncoded);
        Console.WriteLine("BCipher:");
        Console.WriteLine("  encode: " + bEncoded);
        Console.WriteLine("  decode: " + bDecoded);
    }
}