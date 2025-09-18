using System;
using System.Collections.Generic;
using Cards2;

public class Dice
{
    private int sides;
    private int topSide;
    private static Random rand = new Random();

    public int TopSide { get { return topSide; } }
    public int Sides { get { return sides; } }

    public Dice() { sides = 6; }
    public Dice(int sides)
    {
        if (sides < 4) throw new ArgumentOutOfRangeException("sides", "Dice must have at least 4 sides.");
        this.sides = sides;
    }

    public void Roll() { topSide = rand.Next(1, sides + 1); }
}

public class Game
{
    public static void Main(string[] args)
    {
        // Use List<Card> for each player
        List<Card>[] players = new List<Card>[4];
        for (int i = 0; i < 4; i++)
        {
            players[i] = new List<Card>();
        }

        Dice dice = new Dice();
        int[] rolls = new int[4];
        int dealer = 0;
        bool dealerFound = false;

        Console.WriteLine("Rolling dice to select the dealer...\n");

        while (!dealerFound)
        {
            for (int i = 0; i < players.Length; i++)
            {
                if (rolls[i] == 0)
                {
                    dice.Roll();
                    rolls[i] = dice.TopSide;
                    Console.WriteLine($"Player {i + 1} rolled a {dice.TopSide}!");
                }
            }

            int maxRoll = -1;
            for (int i = 0; i < rolls.Length; i++)
                if (rolls[i] > maxRoll) maxRoll = rolls[i];

            int tieCount = 0;
            for (int i = 0; i < rolls.Length; i++)
                if (rolls[i] == maxRoll) tieCount++;

            if (tieCount == 1)
            {
                for (int i = 0; i < rolls.Length; i++)
                    if (rolls[i] == maxRoll) dealer = i;

                Console.WriteLine($"\nHooray! Player {dealer + 1} has been chosen as the dealer.\n");
                dealerFound = true;
            }
            else
            {
                Console.WriteLine("\nOops, a tie occurred. Re-rolling only for those tied.\n");
                for (int i = 0; i < rolls.Length; i++)
                    if (rolls[i] == maxRoll) rolls[i] = 0;
            }
        }

        // Create and shuffle deck
        Deck deck = new Deck();
        deck.Shuffle();

        // Deal all 52 cards starting from dealer
        while (!deck.Empty)
        {
            Card card = deck.TakeTopCard();
            players[dealer].Add(card);
            Console.WriteLine($"Dealt {card.Rank} of {card.Suit} to Player {dealer + 1}");
            dealer = (dealer + 1) % 4;
        }

        Console.WriteLine("\n--- Final Hands ---\n");

        // Print each player's hand
        for (int i = 0; i < players.Length; i++)
        {
            Console.WriteLine($"Player {i + 1}'s cards:");
            foreach (Card card in players[i])
            {
                Console.WriteLine($"  {card.Rank} of {card.Suit}");
            }
            Console.WriteLine();
        }
    }
}
