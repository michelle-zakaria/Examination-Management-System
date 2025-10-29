namespace Examination_Management_System
{
    internal class Program
    {
        // Use the QuestionList with pre-defined questions
        static QuestionList questionList = new QuestionList();

        static void Main(string[] args)
        {
            Console.WriteLine("=== Examination Management System ===");

            while (true)
            {
                Console.WriteLine("\nChoose from mode:");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(" 1. Teacher Mode");
                Console.WriteLine(" 2. Student Mode");
                Console.WriteLine(" 3. Exit");
                Console.ResetColor();
                Console.Write("\nEnter your choice (1-2-3): ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        TeacherMode();
                        break;
                    case "2":
                        StudentMode();
                        break;
                    case "3":
                        Console.WriteLine("Closing Application ...");
                        return;
                    default:
                        Console.WriteLine("Invalid choice! Choose correct mode");
                        break;
                }
            }
        }

        static void TeacherMode()
        {
            Console.WriteLine("\n=== TEACHER MODE ===");

            // Show current number of questions (pre-defined + any previously added)
            Console.WriteLine($"Current number of questions in system: {questionList.Questions.Count}");

            Console.Write("How many additional questions you want to create? ");
            int count = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"\nQuestion {i + 1} ... Type of Question:");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(" 1. True or False Question");
                Console.WriteLine(" 2. Choose One Question");
                Console.WriteLine(" 3. MultipleChoice Question");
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

                if (question != null)
                {
                    questionList.AddQuestion(question);
                    Console.WriteLine("Question added successfully!");
                }
            }
            Console.WriteLine($"\nAll {count} questions created successfully!");
            Console.WriteLine($"Total questions in system now: {questionList.Questions.Count}");
        }

        static void StudentMode()
        {
            Console.WriteLine("\n=== STUDENT MODE ===");

            if (questionList.Questions.Count == 0)
            {
                Console.WriteLine("No questions available!");
                return;
            }

            Console.WriteLine($"Available questions: {questionList.Questions.Count}");
            Console.Write($"How many questions you want in the exam? (Max {questionList.Questions.Count}): ");
            int count = Convert.ToInt32(Console.ReadLine());

            // Ensure count doesn't exceed available questions
            count = Math.Min(count, questionList.Questions.Count);

            Console.WriteLine("\n===== Starting Exam =====");
            Exam exam = new PracticeExam(DateTime.Now, count);
            exam.ShowExam(questionList);
            Console.WriteLine($"\nExam Completed");
            Console.WriteLine($"Your grade is: {exam.Grade} out of {exam.MarkOfExam}");
        }
    }
}