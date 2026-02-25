using CS2_Lab6._1_Computerbranch;
using System;


namespace CS2_Lab_6._1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Get player name and input
            Player player = new Player("John", "Rock");
            player.getName();
            string playerChoice = player.MakeChoice();

            // Logic for computer choice.
            ComputerPlayer computer = new ComputerPlayer();
            string computerChoice = computer.GenerateChoice();
            Console.WriteLine($"Computer chose: {computerChoice}");

            // Logic for determining the winner of rock paper scissors.
            GameLogic determine = new GameLogic(playerChoice, computerChoice);
            string outcome = determine.DetermineWinner(playerChoice, computerChoice);
            Console.WriteLine(outcome);



        }
    }

}


