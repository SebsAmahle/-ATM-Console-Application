using System;

namespace FA2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Ask user to enter their name
            Console.Write("OLA, Whats your name? ");

            // Store the name entered by the user
            string name = Console.ReadLine();

            // Welcome message
            Console.WriteLine("\nWELCOME TO SEBS SYSTEM " + name.ToUpper() + "!");

            // Variable to store account balance
            double balance;

            // Loop until valid balance is entered
            while (true)
            {
                // Ask user for account balance
                Console.Write("Enter account balance: ");

                // Store input as text first
                string input = Console.ReadLine();

                // Check if input is numeric and positive
                if (double.TryParse(input, out balance) && balance >= 0)
                {
                    // Exit loop if valid
                    break;
                }
                else
                {
                    // Error message
                    Console.WriteLine("Invalid input! Enter a valid positive number.");
                }
            }

            // Variable to store withdrawal amount
            double withdrawal;

            // Loop until valid withdrawal amount is entered
            while (true)
            {
                // Ask user for withdrawal amount
                Console.Write("Enter withdrawal amount: ");

                // Store user input
                string input = Console.ReadLine();

                // Check if input is numeric
                if (double.TryParse(input, out withdrawal))
                {
                    // Check if amount is valid
                    if (withdrawal > 0 && withdrawal <= balance)

                        // Exit loop
                        break;
                    else

                        // Error if amount is too high or less than 0
                        Console.WriteLine("Amount must be greater than 0 and not exceed balance.");
                }
                else
                {
                    // Error if input is not numeric
                    Console.WriteLine("Invalid input! Enter a numeric value.");
                }
            }

            // Subtract withdrawal amount from balance
            balance -= withdrawal;

            // Display successful transaction message
            Console.WriteLine("\nWithdrawal successful!");

            // Display remaining balance with 2 decimal places
            Console.WriteLine("Updated Balance: " + balance.ToString("N2"));

            // Display transaction date and time
            Console.WriteLine("Transaction Time: " +
                DateTime.Now.ToString("dd MMM yyyy HH:mm:ss"));

            // Exit message
            Console.WriteLine("Press any key to exit....");

            // Keeps console open
            Console.ReadLine();
        }
    }
}