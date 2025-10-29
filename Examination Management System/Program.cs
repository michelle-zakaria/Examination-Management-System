namespace Examination_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Examination Management System ===");
            Console.WriteLine("\nChoose from mode:");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(" 1. Teacher Mode");
            Console.WriteLine("  2. Student Mode");
            Console.ResetColor();
            Console.Write("\nEnter your choice (1-2): ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    TeacherMode();
                    break;
                case "2":
                    StudentMode();
                    break;
                default:
                    Console.WriteLine("Invalid choice! Choose correct mode");
                    break;
            }
        }

        static void TeacherMode()
        {
            QuestionList questionList = new QuestionList();

            Console.Write("How many questions you want? ");
            int count = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"\nQuestion {i+1} ... Type of Question:");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(" 1. True or False Question");
                Console.WriteLine("  2. Choose One Question");
                Console.WriteLine("   3. MultipleChoice Question");
                Console.ResetColor();
                Console.Write("Choose between numbers (1-2-3): ");
                string? type = Console.ReadLine();

                Console.Write("Enter Question level (easy-medium-hard): ");
                string? level = Console.ReadLine();

                Console.Write("Enter Question: ");
                string? body = Console.ReadLine();

                Console.Write("Question Mark? ");
                int mark = Convert.ToInt32(Console.ReadLine());

                Question? question = null;

                switch (type)
                {
                    case "1":
                        Console.Write("Enter correct answer (true/false): ");
                        bool answer = Convert.ToBoolean(Console.ReadLine());
                        question = new TrueFalseQuestion(body, mark, level, answer);
                        break;

                    case "2":
                        string[] choices = new string[3];
                        for (int j = 0; j < 3; j++)
                        {
                            Console.Write($"Enter choice {j + 1}: ");
                            choices[j] = Console.ReadLine();
                        }
                        Console.Write("Enter correct choice number: ");
                        int correct = int.Parse(Console.ReadLine());
                        question = new ChooseOneQuestion(body, mark, level, choices, correct);
                        break;

                    case "3":
                        string[] multiChoices = new string[4];
                        for (int j = 0; j < 4; j++)
                        {
                            Console.Write($"Enter choice {j + 1}: ");
                            multiChoices[j] = Console.ReadLine();
                        }
                        Console.Write("Enter correct choices (separate with ',' like: 1,3): ");

                        string[] corrects = Console.ReadLine().Split(',');
                        int[] correctChoices = Array.ConvertAll(corrects, int.Parse);
                        question = new MultipleChoiceQuestion(body, mark, level, multiChoices, correctChoices);
                        break;
                }

                questionList.AddQuestion(question);
            }
            Console.WriteLine("\nAll questions created successfully!\n");
        }

        static void StudentMode()
        {
            QuestionList questionList = new QuestionList();

            Console.Write("How many questions you want? (Max 15) ");
            int count = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("===== start exam ====");
            Exam exam = new PracticeExam(DateTime.Now, count);
            exam.ShowExam(questionList);
            Console.WriteLine($"Your grade is: {exam.Grade} form {exam.MarkOfExam}");
        }
    }
}
