using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace vreme_sortirovki_19._03
{
    internal class zad1
    {
        static int BubbleSort(int[] numbers)
        {
            int bubbleRazmqna = 0;
            int stupwaneElBubble = 0;
            for (int i = 0; i < numbers.Length - 1; i++)
            {
                for (int j = 0; j < numbers.Length - 1 - i; j++)
                {
                    stupwaneElBubble += 2;
                    if(numbers[j] > numbers[j+1])
                    {
                        var a = numbers[j];             stupwaneElBubble++;
                        numbers[j] = numbers[j+1];      stupwaneElBubble++;
                        numbers[j+1] = a;               stupwaneElBubble++;
                        bubbleRazmqna++;
                    }
                }
            }
            Console.WriteLine($"Stupki wurhy element -> {stupwaneElBubble}");
            return bubbleRazmqna;
        }

        static int SelectionSort(int[] numbers)
        {
            int razmqnaSel = 0;
            int stupwaneElSelection = 0;
            for(int i = 0;i < numbers.Length - 1; i++)
            {
                int index = i;
                for(int j = i + 1; j < numbers.Length; j++)
                {
                    stupwaneElSelection += 2;
                    if (numbers[j] < numbers[index])
                    {
                        index = j;
                    }
                }
                if (index != i)
                {
                    var a = numbers[i];             stupwaneElSelection++;
                    numbers[i] = numbers[index];    stupwaneElSelection++;
                    numbers[index] = a;             stupwaneElSelection++;
                    razmqnaSel++;
                }
            }
            Console.WriteLine($"Stupki wurhy element -> {stupwaneElSelection}");
            return razmqnaSel;
        }

        static int InsertionSort(int[] numbers)
        {
            int razmqnaInsertion = 0; 
            int stupwaneElInsertion = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                int promenliva = numbers[i];        stupwaneElInsertion++;
                int index = i; 
                while (index > 0 && numbers[index - 1] >= promenliva)
                {
                    stupwaneElInsertion++;
                    numbers[index] = numbers[index - 1];        stupwaneElInsertion++; 
                    index--;
                    razmqnaInsertion++;
                }
                numbers[index] = promenliva;        stupwaneElInsertion++;
            }
            Console.WriteLine($"Stupki wurhy element -> {stupwaneElInsertion}");
            return razmqnaInsertion;
        }

        static void stringBubbleSort(string[] words)
        {
            for (int i = 0; i < words.Length - 1; i++)
            {
                for (int j = 0; j < words.Length - 1 - i; j++)
                {
                    if (String.Compare(words[j], words[j + 1]) > 0)
                    {
                        string prom = words[j];
                        words[j] = words[j + 1];
                        words[j + 1] = prom;
                    }
                }
            }
        }
        static void Main(string[] args) 
        {
            Console.Write("How many numbers will you generate: ");
            int n = int.Parse(Console.ReadLine());
            int[] numbers = new int[n];
            Random rnd = new Random();
            for (int i = 0; i < n; i++)
            {
                numbers[i] = rnd.Next(0, 10000);
            }
            int[] bubbleArr = new int[n];
            int[] selectionArr = new int[n];
            int[] insertionArr = new int[n];

            for (int i = 0; i < n; i++)
            {
                bubbleArr[i] = numbers[i];
                selectionArr[i] = numbers[i];
                insertionArr[i] = numbers[i];
            }
            Console.WriteLine();

            Stopwatch watch = new Stopwatch();

            Console.BackgroundColor = ConsoleColor.Red;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("---Bubble Sort---");
            Console.ResetColor();
            watch.Start();
            int bubbleRazmqna = BubbleSort(bubbleArr);
            watch.Stop();
            Console.WriteLine($"Vreme -> {watch.ElapsedMilliseconds} ms");
            Console.WriteLine($"Broi razmqna -> {bubbleRazmqna}");
            
            Console.WriteLine();

            Console.BackgroundColor = ConsoleColor.Blue;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("---Selection Sort---");
            Console.ResetColor();
            watch.Restart();
            int selectionRazmqna = SelectionSort(selectionArr);
            watch.Stop();
            Console.WriteLine($"Vreme -> {watch.ElapsedMilliseconds} ms");
            Console.WriteLine($"Broi razmqna -> {selectionRazmqna}");

            Console.WriteLine();
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("---Insertion Sort---");
            Console.ResetColor();
            watch.Restart();
            int insertionRazmqna = InsertionSort(insertionArr);
            watch.Stop();
            Console.WriteLine($"Vreme -> {watch.ElapsedMilliseconds} ms");
            Console.WriteLine($"Broi razmqna -> {insertionRazmqna}");

            Console.WriteLine();

            Console.Write("How many words will you enter -> ");
            int w = int.Parse(Console.ReadLine());
            string[] words = new string[w];
            for(int i =0; i < w; i++)
            {
                Console.Write($"Word {i+1} -> ");
                words[i] = Console.ReadLine();
            }
            Console.BackgroundColor = ConsoleColor.Magenta;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("---Sorted words---");
            Console.ResetColor();
            stringBubbleSort(words);
            Console.WriteLine(string.Join(" / ", words));


           
        }
    }
}
