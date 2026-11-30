namespace TextAnalyzer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("TextAnalyzer");
                Console.WriteLine("1. Подсчитать символы");
                Console.WriteLine("2. Подсчитать слова");
                Console.WriteLine("3. Перевести в верхний регистр");
                Console.WriteLine("4. Перевести в нижний регистр");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                    switch (choice)
                {
                    case "1":
                        {
                            Console.Write("Введите текст: ");
                            string input = Console.ReadLine();
                            int count = CountCharacters(input);
                            Console.WriteLine($"Количество символов: {count}");
                            break;
                        }
                    case "2":
                        {
                            Console.Write("Введите текст: ");
                            string input = Console.ReadLine();
                            int words = CountWords(input);
                            Console.WriteLine($"Количество слов: {words}");
                            break;
                        }
                    case "3":
                        {
                            Console.Write("Введите текст: ");
                            string input = Console.ReadLine();
                            string result = ToUpperCase(input);
                            Console.WriteLine($"Верхний регистр: {result}");
                            break;
                        }
                    case "4":
                        {
                            Console.Write("Введите текст: ");
                            string input = Console.ReadLine();
                            string result = ToLowerCase(input);
                            Console.WriteLine($"Нижний регистр: {result}");
                            break;
                        }
                    case "0":
                        {
                            running = false;
                            Console.WriteLine("До свидания!");
                            break;
                        }
                    default:
                        {
                            Console.WriteLine("Неизвестный пункт меню. Попробуйте снова.");
                            break;
                        }
                }

                Console.WriteLine();
            }
            static int CountCharacters(string text)
            {
                return text.Length;
            }
            static int CountWords(string text)
            {
                string[] words = text.Split(new char[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                return words.Length;
            }
            static string ToUpperCase(string text)
            {
                return text.ToUpper();
            }
            static string ToLowerCase(string text)
            {
                return text.ToLower();
            }

        }
    }
}