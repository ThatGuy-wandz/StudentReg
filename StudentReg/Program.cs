// See https://aka.ms/new-console-template for more information
using System;
namespace StudentReg
{
    class Program
    {
        static void Main(string[] args) 
            {
                Console.Write("Enter Student Name: ");
                string studentName = Console.ReadLine();

                Console.Write("Enter Preferred Programming Language: ");
                string languageInput = Console.ReadLine();

                string formattedName = studentName.ToUpper();

                var message = $"Welcome {formattedName}! Your Preferred Language is {languageInput}.";

                Console.Write(message);

                Console.ReadLine();
            }
        }
    }

