/*
* CS2 – Lab 6.1
* Author: Brogen Campbell
* Date: 02/24/2026
* Description: This class takes the input of the user and computer to determine the winner and return it.
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CS2_Lab_6._1
{

    /// <summary>
    /// Takes the input of the user and computer to determine the winner and return it.
    /// </summary>
    /// <param name="player">The player's choice.</param>
    /// <param name="computer">The computer's random choice.</param>
    class GameLogic(string player, string computer)
    {

        /// <summary>
        /// Takes the input and compares to find the winnner.
        /// </summary>
        /// <remarks>
        /// The method only works in lowercase. Make sure the input ues .ToLower
        /// </remarks>
        /// 
        string outcome;
        public string DetermineWinner(string player, string computer)
        {
            if (player == "paper" && computer == "scissors")
            {
                outcome = "You lose!";
                return outcome;
            }

            else if (player == "paper" && computer == "rock")
            {
                outcome = "You win!";
                return outcome;
            }

            else if (player == "scissors" && computer == "rock")
            {
                outcome = "You lose!";
                return outcome;
            }

            else if (player == "scissors" && computer == "paper")
            {
                outcome = "You win!";
                return outcome;
            }

            else if (player == "rock" && computer == "paper")
            {
                outcome = "You lose!";
                return outcome;
            }

            else if (player == "rock" && computer == "scissors")
            {
                outcome = "You win!";
                return outcome;
            }

            else if (player == computer)
            {
                outcome = "Tie! Try again";
                return outcome;
            }





            return outcome;



        }

    }




}





