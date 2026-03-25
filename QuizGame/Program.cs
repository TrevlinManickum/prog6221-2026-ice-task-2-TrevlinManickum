using System;
using System.Collections.Generic;
using System.Media;

namespace QuizGame
{
    class Program
    {
        static void Main(string[] args)
        {
            //dictionary to store questions and their one word answers
            Dictionary<string, string> quiz = new Dictionary<string, string>()
            {
                {"What is the capital of france?", "paris" },
                {"What planet is known as the red planet", "mars" },
                {"What is 5+5", "10" },
                {"What is the largest ocean?", "pacific" },
                {"What color is the sky", "blue" }
            };

            //keeps track of the score
            int score = 0;

            Console.WriteLine("===== General Knowledge Quiz Game =====");
            Console.WriteLine("Type your answers below:\n");

            //loop through each question
            foreach (var item in quiz)
            {
                Console.WriteLine(item.Key); //display question
                Console.Write("Your answer: ");
                string userAnswer = Console.ReadLine().ToLower(); //convert to lowercase

                //check if answer is correct
                if (userAnswer == item.Value)
                {
                    Console.WriteLine("Correct!\n");
                    score++;

                    //play correct sound
                    PlaySound("correct.wav");
                }
                else
                {
                    Console.WriteLine("Incorrect!");
                    Console.WriteLine("Correct answer: " + item.Value + "\n");

                    //play wrong sound
                    PlaySound("wrong.wav");
                }

                //show current score
                Console.WriteLine("Current score: " + score + "/" + quiz.Count);
                Console.WriteLine("----------------------------");

            }

            //method to play sound
            static void PlaySound(string fileName)
            {
                try
                {
                    SoundPlayer player = new SoundPlayer(fileName);
                    player.Play(); //play sound
                }
                catch
                {
                    Console.WriteLine("(Sound file missing)");
                }
            }
        }
    }

}

