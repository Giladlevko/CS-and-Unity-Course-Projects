using System;
using ConsoleCards;

namespace ProgrammingAssignment3
{
    // IMPORTANT: Only add code in the section
    // indicated below. The code I've provided
    // makes your solution work with the 
    // automated grader on Coursera

    /// <summary>
    /// Programming Assignment 3
    /// </summary>
    class Program
    {
        /// <summary>
        /// Programming Assignment 3
        /// </summary>
        /// <param name="args">command-line args</param>
        static void Main(string[] args)
        {
            // loop while there's more input
            string input = Console.ReadLine();
            while (input[0] != 'q')
            {
                // Add your code between this comment
                // and the comment below. You can of
                // course add more space between the
                // comments as needed

                // declare a deck variables and create a deck object
                // DON'T SHUFFLE THE DECK
                Deck deck = new Deck();

                // deal 2 cards each to 4 players (deal properly, dealing
                // the first card to each player before dealing the
                // second card to each player)
                Card p1c1 = deck.TakeTopCard();
                Card p2c1 = deck.TakeTopCard();
                Card p3c1 = deck.TakeTopCard();
                Card p4c1 = deck.TakeTopCard();

                Card p1c2 = deck.TakeTopCard();
                Card p2c2 = deck.TakeTopCard();
                Card p3c2 = deck.TakeTopCard();
                Card p4c2 = deck.TakeTopCard();

                // deal 1 more card to players 2 and 3
                Card p2c3 = deck.TakeTopCard();
                Card p3c3 = deck.TakeTopCard();

                // flip all the cards over
                p1c1.FlipOver();
                p1c2.FlipOver();

                p2c1.FlipOver();
                p2c2.FlipOver();
                p2c3.FlipOver();

                p3c1.FlipOver();
                p3c2.FlipOver();
                p3c3.FlipOver();

                p4c1.FlipOver();
                p4c2.FlipOver();

                // print the cards for player 1
                print_card(p1c1);
                print_card(p1c2);

                // print the cards for player 2
                print_card(p2c1);
                print_card(p2c2);
                print_card(p2c3);

                // print the cards for player 3
                print_card(p3c1);
                print_card(p3c2);
                print_card(p3c3);

                // print the cards for player 4
                print_card(p4c1);
                print_card(p4c2);

                // Don't add or modify any code below
                // this comment
                input = Console.ReadLine();
            }
        }

        static void print_card(Card card)
        {
            Console.WriteLine(card.Rank + "," + card.Suit);
        }
    }
}
