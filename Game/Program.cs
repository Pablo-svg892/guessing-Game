using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Number Guessing Game ===");

            bool playAgain = true;

            while (playAgain)
            {
                // --- everything that used to be inside PlayRound() is now here ---
                Random random = new Random();
                int lowerBound = 1;
                int upperBound = 100;
                int secretNumber = random.Next(lowerBound, upperBound + 1);

                int attempts = 0;
                bool hasWon = false;

                Console.WriteLine($"\nI'm thinking of a number between {lowerBound} and {upperBound}.");

                while (!hasWon)
                {
                    Console.Write("Your guess: ");
                    string input = Console.ReadLine();

                    if (!int.TryParse(input, out int guess))
                    {
                        Console.WriteLine("That's not a valid number. Try again.");
                        continue;
                    }

                    attempts++;

                    if (guess < lowerBound || guess > upperBound)
                    {
                        Console.WriteLine($"Please guess a number between {lowerBound} and {upperBound}.");
                    }
                    else if (guess < secretNumber)
                    {
                        Console.WriteLine("Too low!");
                    }
                    else if (guess > secretNumber)
                    {
                        Console.WriteLine("Too high!");
                    }
                    else
                    {
                        hasWon = true;
                        Console.WriteLine($"\nCorrect! The number was {secretNumber}.");
                        Console.WriteLine($"You got it in {attempts} attempt(s).");
                    }
                }
                // --- end of what used to be PlayRound() ---

                Console.Write("\nPlay again? (y/n): ");
                string answer = Console.ReadLine();
                playAgain = answer != null && answer.Trim().ToLower() == "y";
            }

            Console.WriteLine("\nThanks for playing");

        }
    }
}
