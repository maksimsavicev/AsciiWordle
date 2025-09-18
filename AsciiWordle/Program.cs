using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AsciiWordle
{
    internal class Program
    {
        static void PrintTitle()
        {
            Console.Clear();
            Console.WriteLine("\u001b[3mAsciiWordle\u001b[0m\n");
        }

        static Dictionary<char, int> BuildRemainingLetters(string word)
        {
            var remaining = new Dictionary<char, int>();
            foreach (char c in word)
            {
                if (!remaining.ContainsKey(c))
                    remaining[c] = 0;
                remaining[c]++;
            }
            return remaining;
        }

        static ConsoleColor[] GetGuessColors(string neededWord, string guess)
        {
            ConsoleColor[] colors = new ConsoleColor[neededWord.Length];
            var remaining = BuildRemainingLetters(neededWord);

            // mark greens
            for (int i = 0; i < neededWord.Length; i++)
            {
                if (guess[i] == neededWord[i])
                {
                    colors[i] = ConsoleColor.Green;
                    remaining[guess[i]]--;
                }
            }

            // mark yellows and grays
            for (int i = 0; i < neededWord.Length; i++)
            {
                if (colors[i] == ConsoleColor.Green) continue;

                char ch = guess[i];
                if (remaining.ContainsKey(ch) && remaining[ch] > 0)
                {
                    colors[i] = ConsoleColor.Yellow;
                    remaining[ch]--;
                }
                else
                {
                    colors[i] = ConsoleColor.Gray;
                }
            }

            return colors;
        }

        static void PrintGuess(string guess, ConsoleColor[] colors)
        {
            for (int i = 0; i < guess.Length; i++)
            {
                Console.ForegroundColor = colors[i];
                Console.Write(guess[i]);
            }
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }

        static void PrintAllGuesses(string neededWord, string[] userInput, int count)
        {
            PrintTitle();

            for (int row = 0; row <= count; row++)
            {
                string guess = userInput[row];
                var colors = GetGuessColors(neededWord, guess);
                PrintGuess(guess, colors);
            }
        }

        static string GetRandomWord(string[] words)
        {
            Random rand = new Random();
            return words[rand.Next(words.Length)].ToLower();
        }

        static void Main(string[] args)
        {
            while (true)
            {
                string[] userInput = new string[5];
                string[] words = File.ReadAllLines("words.txt");
                string neededWord = GetRandomWord(words);
                bool guessed = false;

                PrintTitle();

                for (int i = 0; i < 5; i++)
                {
                    userInput[i] = Console.ReadLine().ToLower();

                    // validate input length
                    if (userInput[i].Length != neededWord.Length)
                    {
                        Console.WriteLine("\u001b[3mThe word must be exactly " + neededWord.Length + " letters long.\u001b[0m");
                        i--;
                        continue;
                    }
                    // check if it is word
                    else if (!words.Contains(userInput[i]))
                    {
                        Console.WriteLine("\u001b[3mThe input must be exactly a word.\u001b[0m");
                        i--;
                        continue;
                    }

                    PrintAllGuesses(neededWord, userInput, i);

                    if (userInput[i] == neededWord)
                    {
                        
                        guessed = true;
                        break;
                    }
                }

                if (guessed)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\nYou guessed it!");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\nYou lost! The word was: {neededWord}");
                }

                Console.ResetColor();
                Task.Delay(5000).Wait();
            }
        }
    }
}