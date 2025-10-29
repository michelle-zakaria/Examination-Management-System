namespace Examination_Management_System
{
    public abstract class Exam
    {
        public DateTime ExamTime { get; set; }
        public int NumberOfQuestions { get; set; }
        public double Grade { get; set; }
        public int MarkOfExam { get; set; }

        public Exam(DateTime time, int number)
        {
            ExamTime = time;
            NumberOfQuestions = number;
        }

        public abstract void ShowExam(QuestionList questionList);
    }

    public class PracticeExam : Exam
    {
        public PracticeExam(DateTime time, int number) 
            : base(time, number) { }

        public override void ShowExam(QuestionList questionList)
        {
            int totalMarks = 0;
            int earnedMarks = 0;

            for (int i = 0; i < NumberOfQuestions && i < questionList.Questions.Count; i++)
            {
                var question = questionList.Questions[i];
                question.Display();
                Console.Write("Your answer: ");
                string? answer = Console.ReadLine();

                if (question.CheckAnswer(answer))
                    earnedMarks += question.Mark;

                totalMarks += question.Mark;
                Console.WriteLine();
            }

            Grade = earnedMarks;
            MarkOfExam = totalMarks;
        }
    }
}