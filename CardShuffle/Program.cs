
class Program
{
    static void Main()
    {
        Queue<string> firstDeck = new Queue<string>(GenerateDeck());

        foreach (var card in firstDeck)
        {
            Console.WriteLine($"Card: {card}");
        }
        LinkedList<string> secondDeck = new LinkedList<string>();
        bool placeOnTop = true;

        while (firstDeck.Count > 0)
        {
            // Take the top card from the first deck
            string card = firstDeck.Dequeue();

            if (placeOnTop)
            {
                secondDeck.AddFirst(card);
            }
            else
            {
                secondDeck.AddLast(card);
            }
            // Alternate the placement for the next card
            placeOnTop = !placeOnTop;
        }

        Console.WriteLine("\nSecond Deck after shuffling:\n");

        foreach ( var card in secondDeck)
        {
            Console.WriteLine($"Card: {card}");
        }

        static List<string> GenerateDeck()
        {
            List<string> deck = new List<string>();

            var suits = new[] { "Hearts", "Diamonds", "Clubs", "Spades" };

            var ranks = new[] { "Ace", "2", "3", "4", "5", "6", "7", "8", "9", "10", "Jack", "Queen", "King" };

            foreach (var suit in suits)
            {
                foreach (var rank in ranks)
                {
                    deck.Add($"{rank} of {suit}");
                }
            }
            return deck;
        }
    }
}