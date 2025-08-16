using System;

namespace RPSGame
{
    class Program
    {
        static void Main(string[] args)
        {
            Random rand = new Random();
            bool playAgain = true;
            String player, computer, answer;
            int playerpoints = 0; 
            int cpupoints = 0;
            int rounds = 0;

            while (playAgain)
            {
                player = "";
                computer = "";
                answer = "";

                while (player != "ROCK" && player != "PAPER" && player != "SCISSORS")
                {
                    Console.WriteLine("Rock, Paper, or Scissors....");
                    player = Console.ReadLine();
                    player = player.ToUpper();
                }


                switch (rand.Next(1,4))
                {
                    case 1:
                        computer = "ROCK";
                        break;
                    case 2:
                        computer = "PAPER";
                        break;
                    case 3:
                        computer = "SCISSORS";
                        break;
                }

                Console.WriteLine("Player: " + player);
                Console.WriteLine("CPU: " + computer);

                switch (player)
                {
                    case "ROCK":
                        if (computer == "ROCK")
                        {
                            Console.WriteLine("It's a draw.");
                        }
                        else if (computer == "PAPER")
                        {
                            Console.WriteLine("You lose...");
                            cpupoints++;
                        }
                        else if (computer == "SCISSORS")
                        {
                            Console.WriteLine("You win!");
                            playerpoints++;
                        }
                        break;
                    case "PAPER":
                        if (computer == "ROCK")
                        {
                            Console.WriteLine("You win!");
                            playerpoints++;
                        }
                        else if (computer == "PAPER")
                        {
                            Console.WriteLine("It's a draw.");
                        }
                        else if (computer == "SCISSORS")
                        {
                            Console.WriteLine("You lose...");
                            cpupoints++;
                        }
                        break;
                    case "SCISSORS":
                        if (computer == "ROCK")
                        {
                            Console.WriteLine("You lose...");
                            cpupoints++;
                        }
                        else if (computer == "PAPER")
                        {
                            Console.WriteLine("You win!");
                            playerpoints++;
                        }
                        else if (computer == "SCISSORS")
                        {
                            Console.WriteLine("It's a draw.");
                        }
                        break;
                }

                Console.WriteLine("Would you like to play again? (Y/N): ");
                answer = Console.ReadLine();
                answer = answer.ToUpper();

                if(answer == "Y")
                {
                    playAgain = true;
                    rounds++;
                }
                else if(answer == "N")
                {
                    playAgain = false;
                    rounds++;
                    Console.WriteLine("Here are the results.");
                    Console.WriteLine("Rounds played: " + rounds);
                    Console.WriteLine("Player rounds won: " + playerpoints);
                    Console.WriteLine("CPU rounds won: " + cpupoints);
                }

            }

            Console.WriteLine("Thanks for playing!");
        }
    }
}