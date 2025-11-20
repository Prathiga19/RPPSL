using System;

// Jeg bruger et enum til at give de fem mulige valg et navn.
// Det gør koden lettere at læse end hvis jeg bare brugte tal.
enum Shape
{
    Rock,
    Paper,
    Scissors,
    Lizard,
    Spock
}

class Program
{
    // Spillet slutter, når en spiller har nået denne score.
    const int WinningScore = 3;

    static void Main(string[] args)
    {
        // Her holder jeg styr på score til p1 (mennesket) og p2 (computeren).
        int humanScore = 0;   // p1
        int agentScore = 0;   // p2

        Console.WriteLine("Velkommen til RPSSL");
        Console.WriteLine("First to " + WinningScore + " points wins.");
        Console.WriteLine();

        // Random bruges til at vælge p2's form tilfældigt.
        Random random = new Random();

        // loop: vi spiller runder, indtil enten p1 eller p2 har WinningScore point.
        while (humanScore < WinningScore && agentScore < WinningScore)
        {
            Console.Write("Choose shape (rock, paper, scissors, lizard, spock): ");
            string input = Console.ReadLine();

            // p1Shape er formen som p1 (spilleren) har valgt.
            Shape p1Shape;

            // Jeg prøver at lave tekst-input om til en Shape-værdi.
            // Hvis TryParseShape returnerer false, var input ikke en gyldig form.
            if (!TryParseShape(input, out p1Shape))
            {
                Console.WriteLine("Unknown shape, please try again.");
                Console.WriteLine();
                // continue hopper videre til næste iteration af while-loop (ny runde).
                continue;
            }

            // p2Shape er formen som p2 (computeren) vælger.
            Shape p2Shape = GetRandomShape(random);

            Console.WriteLine("You chose:      " + p1Shape);
            Console.WriteLine("Computer chose: " + p2Shape);

            // ResolveRound afgør vinderen af runden.
            // 0  = uafgjort
            // 1  = p1 vinder
            // -1 = p2 vinder
            int result = ResolveRound(p1Shape, p2Shape);

            if (result == 0)
            {
                Console.WriteLine("Tie.");
            }
            else if (result == 1)
            {
                Console.WriteLine("You win this round.");
                // Her får p1 (mennesket) ét point.
                humanScore++;
            }
            else
            {
                Console.WriteLine("You lose this round.");
                // Her får p2 (computeren) ét point.
                agentScore++;
            }

            // Efter hver runde skriver jeg den aktuelle score for p1 og p2.
            Console.WriteLine("Score: You " + humanScore + " : " + agentScore + " Agent");
            Console.WriteLine();
        }

        // Når loop stopper, har enten p1 eller p2 nået WinningScore.
        if (humanScore == WinningScore)
        {
            Console.WriteLine("You win!");
        }
        else
        {
            Console.WriteLine("You lose!");
        }
    }

    // Denne metode forsøger at lave tekst (string) om til en Shape.
    // Jeg bruger en out-parameter til at sende den fundne Shape-værdi tilbage.
    // Den returnerer true hvis input matcher en af formerne, ellers false.
    static bool TryParseShape(string input, out Shape shape)
    {
        // Jeg laver input om til små bogstaver, så "Rock" og "rock" behandles ens.
        input = input.ToLower();

        switch (input)
        {
            case "rock":
                shape = Shape.Rock;
                return true;
            case "paper":
                shape = Shape.Paper;
                return true;
            case "scissors":
                shape = Shape.Scissors;
                return true;
            case "lizard":
                shape = Shape.Lizard;
                return true;
            case "spock":
                shape = Shape.Spock;
                return true;
            default:
                // Hvis input ikke er en gyldig form, giver jeg shape en vilkårlig værdi
                // (det er nødvendigt pga. out-parameteren), og returnerer false.
                shape = Shape.Rock;
                return false;
        }
    }

    // Denne metode vælger en tilfældig Shape til p2 (computeren).
    static Shape GetRandomShape(Random random)
    {
        // Jeg trækker et heltal mellem 0 og 4 (begge inklusive).
        int index = random.Next(0, 5); // der er 5 former
        // Her laver jeg tallet om til en Shape ved at caste.
        return (Shape)index;
    }

    // ResolveRound afgør hvem der vinder runden.
    // p1 er spillerens form, p2 er computerens form.
    static int ResolveRound(Shape p1, Shape p2)
    {
        // Hvis p1 og p2 har valgt den samme form, er det uafgjort.
        if (p1 == p2)
        {
            return 0; // uafgjort
        }

        // Her bruger jeg den regel fra RPSSL-noterne:
        // Jeg regner diff = p2 - p1 (dvs. agentens form minus spillerens form).
        int diff = (int)p2 - (int)p1;

        // I teori-arket står:
        // p2 - p1 = -4, -2, 1 eller 3  => p1 vinder runden.
        switch (diff)
        {
            case -4:
            case -2:
            case 1:
            case 3:
                // Her vinder p1 (spilleren).
                return 1;
            default:
                // I alle andre tilfælde vinder p2 (computeren).
                return -1;
        }
    }
}
