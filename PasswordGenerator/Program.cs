using System;

namespace PasswordGenerator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Password Generator!");

            Console.Write("Enter the desired password length: ");
            int length = int.Parse(Console.ReadLine());

            Console.Write("Include special characters? (yes/no): ");
            bool includeSpecialCharacters = Console.ReadLine().ToLower() == "yes";

            PasswordService passwordService = new PasswordService();
            string password = passwordService.GeneratePassword(length, includeSpecialCharacters);

            Console.WriteLine($"Generated Password: {password}");
        }
    }
}