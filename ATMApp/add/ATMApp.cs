using System;
using System.Threading.Channels;

namespace ATMApp.add
{
    class ATMApp
    {
        static void Main(string[] args)
        {
            // clear the console screen
             Console.Clear();
            // set the console title window 
            Console.Title ="My ATM App!";
            // set the console background color to blue and the foreground color to white
            Console.ForegroundColor = ConsoleColor.White;
            //set the welcome message
            Console.WriteLine("\n\n -----Welcome to My ATM App-----\n\n");
            // promot the user insert the atm card
            Console.WriteLine("Please insert your ATM card");
            Console.WriteLine("note: actual atm meching will accept and validate" +
                "A phycial ATM card, read the card number validate it  ");
            Console.WriteLine("\n\n Press Enter to continue...\n");
            Console.ReadLine();
        }
    }
}
