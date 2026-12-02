using System;

namespace Exercise9
{
    /// <summary>
    /// Exercise 9 solution 
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Demonstrates using custom classes
        /// </summary>
        /// <param name="args">command-line args</param>
        static void Main(string[] args)
        {
            // create a new deck and tell the deck to print itself
            Deck deck = new Deck();

            // tell the deck to shuffle and print itself
            deck.Shuffle();
            // take the top card from the deck and print the card rank and suit
            Card card1 = deck.TakeTopCard();
            Console.WriteLine("Rank: " + card1.Rank + " Suit: " + card1.Suit);
            // take the top card from the deck and print the card rank and suit
            Card card2 = deck.TakeTopCard();
            Console.WriteLine("Rank: " + card2.Rank + " Suit: " + card2.Suit);
        }
    }
}
