using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        while (true)
        {
            Console.WriteLine("\nГлавное меню");
            Console.WriteLine("1. Пройти тест");
            Console.WriteLine("2. Все результаты и статистика");
            Console.WriteLine("3. Статистика и лучший результат игрока");
            Console.WriteLine("4. Управление вопросами");
            Console.WriteLine("0. Выход");

            int choice = ReadChoice(4);
            if (choice == 0)
                return;

            try
            {
                if (choice == 1)
                    Play();
                else if (choice == 2)
                    ShowResults("");
                else if (choice == 3)
                {
                    string name = ReadText("Введите ФИО игрока: ");
                    ShowResults(name);
                }
                else if (choice == 4)
                    ManageQuestions();
            }
            catch (IOException)
            {
                Console.WriteLine("Не удалось прочитать или сохранить файл.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Нет доступа к файлу.");
            }
        }
    }

    static void Play()
    {
        string[] questions = ReadFile("questions.txt");
        if (questions.Length == 0)
        {
            Console.WriteLine("Вопросов пока нет. Добавьте их в пункте 4.");
            return;
        }

        string name = ReadText("Введите ФИО: ");
        string repeat;
        do
        {
            Random.Shared.Shuffle(questions);
            int right = 0;

            for (int i = 0; i < questions.Length; i++)
            {
                string[] parts = questions[i].Split(';');
                string question = parts[0];
                int correctAnswer = 0;
                bool hasAnswer = false;
                if (parts.Length == 2)
                    hasAnswer = int.TryParse(parts[1], out correctAnswer);

                if (question.Trim() == "" || !hasAnswer)
                {
                    Console.WriteLine("Исправьте вопрос в пункте 4: " + questions[i]);
                    return;
                }

                Console.WriteLine((i + 1) + ". " + question);
                int answer = ReadNumber("Ваш ответ: ");
                if (answer == correctAnswer)
                {
                    right++;
                    Console.WriteLine("Верно!");
                }
                else
                    Console.WriteLine("Неверно. Правильный ответ: " + correctAnswer);
            }

            double percent = right * 100.0 / questions.Length;
            string diagnosis = GetDiagnosis(percent);
            Console.WriteLine(name + ", ваш диагноз: " + diagnosis);

            string result = name + ";" + right + ";" + questions.Length;
            File.AppendAllText("results.txt", result + Environment.NewLine);
            ShowResults("");

            do
            {
                repeat = ReadLine("Хотите пройти тест ещё раз? (да/нет): ");
                repeat = repeat.ToLower();
            }
            while (repeat != "да" && repeat != "нет");
        }
        while (repeat == "да");
    }

    static string GetDiagnosis(double percent)
    {
        if (percent == 100) return "Гений! 🧠";
        if (percent >= 75) return "Талант! 🌟";
        if (percent >= 50) return "Нормальный. 👍";
        if (percent >= 30) return "Дурак. 🤔";
        if (percent > 0) return "Кретин. 😅";
        return "Идиот. 🙃";
    }

    static void ManageQuestions()
    {
        string[] lines = ReadFile("questions.txt");
        List<string> questions = new List<string>(lines);

        while (true)
        {
            Console.WriteLine("\nВопросы и ответы:");
            for (int i = 0; i < questions.Count; i++)
            {
                string line = questions[i].Replace(";", " Ответ: ");
                Console.WriteLine((i + 1) + ". " + line);
            }

            Console.WriteLine("1. Добавить вопрос");
            Console.WriteLine("2. Изменить вопрос");
            Console.WriteLine("3. Удалить вопрос");
            Console.WriteLine("0. В главное меню");

            int choice = ReadChoice(3);
            if (choice == 0)
                return;

            int index = 0;
            if (choice == 2 || choice == 3)
            {
                if (questions.Count == 0)
                {
                    Console.WriteLine("Список вопросов пуст.");
                    continue;
                }

                int number = ReadNumber("Номер вопроса: ");
                if (number < 1 || number > questions.Count)
                {
                    Console.WriteLine("Такого номера нет.");
                    continue;
                }

                index = number - 1;
            }

            if (choice == 3)
            {
                questions.RemoveAt(index);
            }
            else
            {
                string text = ReadText("Введите вопрос: ");
                int answer = ReadNumber("Правильный ответ: ");
                string question = text + ";" + answer;

                if (choice == 1)
                    questions.Add(question);
                else
                    questions[index] = question;
            }

            File.WriteAllLines("questions.txt", questions);
            Console.WriteLine("Изменения сохранены.");
        }
    }

    static void ShowResults(string player)
    {
        string[] results = ReadFile("results.txt");
        if (results.Length == 0)
        {
            Console.WriteLine("Результатов пока нет.");
            return;
        }

        string format = "{0,-32} {1,-16} {2}";
        int attempts = 0;
        double sumPercent = 0;
        double bestPercent = 0;
        string bestResult = "";

        player = player.ToLower();
        foreach (string line in results)
        {
            string[] parts = SplitResult(line);
            if (parts.Length != 3)
                continue;

            string name = parts[0];
            if (player != "" && name.ToLower() != player)
                continue;

            int right, total;
            if (!int.TryParse(parts[1], out right))
                continue;
            if (!int.TryParse(parts[2], out total))
                continue;
            if (total <= 0 || right < 0 || right > total)
                continue;

            string score = right + " из " + total;
            double percent = right * 100.0 / total;
            string diagnosis = GetDiagnosis(percent);
            attempts++;
            sumPercent += percent;

            if (attempts == 1)
                Console.WriteLine(format, "ФИО", "Верно", "Диагноз");
            Console.WriteLine(format, name, score, diagnosis);

            if (attempts == 1 || percent > bestPercent)
            {
                bestPercent = percent;
                bestResult = name + " — " + score;
            }
        }

        if (attempts == 0)
        {
            Console.WriteLine("Попыток не найдено.");
            return;
        }

        double average = sumPercent / attempts;
        average = Math.Round(average, 1);
        bestPercent = Math.Round(bestPercent, 1);

        Console.WriteLine("Всего попыток: " + attempts);
        Console.WriteLine("Средний результат: " + average + "%");
        Console.WriteLine("Лучший результат: " + bestResult + " (" + bestPercent + "%)");
    }

    static string[] SplitResult(string line)
    {
        if (line.Contains(';')) return line.Split(';');

        string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int index = Array.LastIndexOf(words, "из");
        if (index < 2 || index >= words.Length - 1) return new string[0];

        string name = string.Join(" ", words, 0, index - 1);
        return new string[] { name, words[index - 1], words[index + 1] };
    }

    static string[] ReadFile(string path)
    {
        if (File.Exists(path)) return File.ReadAllLines(path);
        return new string[0];
    }

    static int ReadChoice(int last)
    {
        while (true)
        {
            int choice = ReadNumber("Ваш выбор: ");
            if (choice >= 0 && choice <= last) return choice;
            Console.WriteLine("Выберите пункт от 0 до " + last + ".");
        }
    }

    static int ReadNumber(string prompt)
    {
        while (true)
        {
            string text = ReadLine(prompt);
            int number;
            if (int.TryParse(text, out number))
                return number;
            Console.WriteLine("Пожалуйста, введите целое число!");
        }
    }

    static string ReadText(string prompt)
    {
        while (true)
        {
            string text = ReadLine(prompt);
            if (text != "" && !text.Contains(';')) return text;
            Console.WriteLine("Введите непустой текст без точки с запятой.");
        }
    }

    static string ReadLine(string prompt)
    {
        Console.Write(prompt);
        string text = Console.ReadLine();
        if (text == null) Environment.Exit(0);
        return text.Trim();
    }
}
