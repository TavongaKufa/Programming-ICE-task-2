using System;

namespace StudentIntroductionApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Welcome Message
            Console.WriteLine("Welcome to the Student Introduction App!");
            Console.WriteLine();

            // 2. Collect User Information
            Console.Write("Please enter your full name: ");
            string fullName = Console.ReadLine();

            Console.Write("Please enter your age: ");
            string age = Console.ReadLine();

            Console.Write("Please enter your favourite programming language: ");
            string programmingLanguage = Console.ReadLine();

            // 3. Display Personalised Paragraph
            Console.WriteLine();
            Console.WriteLine("My name is " + fullName + ". I am " + age + " years old and my favourite programming language is " + programmingLanguage + ". I am excited to start my programming journey.");
        }
    }
}
