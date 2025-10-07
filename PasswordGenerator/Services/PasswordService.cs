using System;
using System.Text;

namespace PasswordGenerator.Services
{
    public class PasswordService
    {
        private static readonly char[] DefaultSpecialCharacters = { '!', '@', '#', '$', '%', '^', '&', '*', '(', ')' };

        public string GeneratePassword(int length, bool includeSpecialCharacters)
        {
            if (length <= 0)
            {
                throw new ArgumentException("Password length must be greater than zero.", nameof(length));
            }

            const string lowercase = "abcdefghijklmnopqrstuvwxyz";
            const string uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string digits = "0123456789";

            StringBuilder characterPool = new StringBuilder(lowercase + uppercase + digits);

            if (includeSpecialCharacters)
            {
                characterPool.Append(DefaultSpecialCharacters);
            }

            char[] password = new char[length];
            Random random = new Random();

            for (int i = 0; i < length; i++)
            {
                password[i] = characterPool[random.Next(characterPool.Length)];
            }

            return new string(password);
        }
    }
}