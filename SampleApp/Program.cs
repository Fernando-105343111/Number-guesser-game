using System;
using Figgle.Fonts;
using Newtonsoft.Json;
using System.IO;

namespace SampleApp
{
    class GameData
    {
        public int BestAttempts { get; set; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();

            bool playAgain = true;
            string saveFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SampleApp");

            Directory.CreateDirectory(saveFolder);

            string savePath = Path.Combine(saveFolder, "score.json");

            GameData gameData = new GameData();

            if (File.Exists(savePath))
            {
                string json = File.ReadAllText(savePath);
                gameData = JsonConvert.DeserializeObject<GameData>(json);
            }

            while (playAgain)
            {
                Console.Clear();
                Console.WriteLine(FiggleFonts.Standard.Render("NUMBER GUESSER"));

                int targetNumber = random.Next(1, 101);
                int attempts = 0;
                bool guessedCorrectly = false;

                Console.WriteLine("Guess the number between 1 and 100");
                Console.WriteLine();

                while (!guessedCorrectly)
                {
                    Console.Write("Enter guess: ");

                    int guess;

                    if (!int.TryParse(Console.ReadLine(), out guess))
                    {
                        Console.WriteLine("Not a number");
                        Console.WriteLine();
                        continue;
                    }

                    if (guess < 1 || guess > 100)
                    {
                        Console.WriteLine("Its between 1 and 100");
                        Console.WriteLine();
                        continue;
                    }

                    attempts++;

                    if (guess < targetNumber)
                    {
                        Console.WriteLine("Too low");
                    }
                    else if (guess > targetNumber)
                    {
                        Console.WriteLine("Too high");
                    }
                    else
                    {
                        guessedCorrectly = true;

                        Console.WriteLine();
                        Console.WriteLine("Correct");
                        Console.WriteLine("You got the number in " + attempts + " attempts.");

                        if (gameData.BestAttempts == 0 || attempts < gameData.BestAttempts)
                        {
                            gameData.BestAttempts = attempts;
                            string json = JsonConvert.SerializeObject(gameData, Formatting.Indented);

                            File.WriteAllText(savePath, json);
                            Console.WriteLine("New best score!");
                        }

                        Console.WriteLine("Best score: " + gameData.BestAttempts + " attempts.");
                    }

                    Console.WriteLine();
                }

                Console.Write("Play again? (Y/N): ");
                string response = Console.ReadLine();

                if (response == null || response.ToUpper() != "Y")
                {
                    playAgain = false;
                }
            }

            Console.WriteLine("Deployment Activity 1.2: Credit Task Completed!");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
