using System;

namespace Dz9
{
    
        interface ICipher    
        {
            string Encrypt(string text);
            string Decrypt(string text);
        }
        class ACipher : ICipher
        {
            
            private int shift;

            public ACipher(int shift)
            {
                this.shift = shift;
            }

            public string Encrypt(string text)
            {
                char[] buffer = text.ToCharArray();
                for (int i = 0; i < buffer.Length; i++)
                {
                    char letter = buffer[i];
                    letter = (char)(letter + shift);
                    buffer[i] = letter;
                }
                return new string(buffer);
            }

            public string Decrypt(string text)
            {
                char[] buffer = text.ToCharArray();
                for (int i = 0; i < buffer.Length; i++)
                {
                    char letter = buffer[i];
                    letter = (char)(letter - shift);
                    buffer[i] = letter;
                }
                return new string(buffer);
            }
        }
        class BCipher : ICipher
        {
            private int shift;

            public BCipher(int shift)
            {
                this.shift = shift;
            }

            public string Encrypt(string text)
            {
                char[] buffer = text.ToCharArray();
                for (int i = 0; i < buffer.Length; i++)
                {
                    char letter = buffer[i];
                    letter = (char)(letter + shift);
                    buffer[i] = letter;
                }
                return new string(buffer);
            }

            public string Decrypt(string text)
            {
                char[] buffer = text.ToCharArray();
                for (int i = 0; i < buffer.Length; i++)
                {
                    char letter = buffer[i];
                    letter = (char)(letter - shift);
                    buffer[i] = letter;
                }
                return new string(buffer);
            }
        }
        class Program{
        static void Main(string[] args)
        {
            ICipher cipher = new ACipher(3);
            string encrypted = cipher.Encrypt("Hello, World!");
            string decrypted = cipher.Decrypt(encrypted);
            Console.WriteLine($"Original: Hello, World!");
            Console.WriteLine($"Encrypted: {encrypted}");
            Console.WriteLine($"Decrypted: {decrypted}");
        }
        }
    }
