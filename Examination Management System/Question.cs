namespace Examination_Management_System
{
    public abstract class Question
    {
        public string Body { get; set; }
        public int Mark { get; set; }
        public string Level { get; set; }

        public Question(string body, int mark, string level)
        {
            Body = body;
            Mark = mark;
            Level = level;
        }

        public abstract void Display();
        public abstract bool CheckAnswer(string answer);
    }

    public class TrueFalseQuestion : Question
    {
        public bool CorrectAnswer { get; set; }

        public TrueFalseQuestion(string body, int mark, string level, bool correct)
            : base(body, mark, level)
        {
            CorrectAnswer = correct;
        }

        public override void Display()
        {
            Console.WriteLine($"[{Level}] {Body} (Mark: {Mark})");
            Console.WriteLine("1. True\n2. False");
        }

        public override bool CheckAnswer(string answer)
        {
            return bool.Parse(answer) == CorrectAnswer;
        }
    }

    public class ChooseOneQuestion : Question
    {
        public string[] Choices { get; set; }
        public int CorrectChoice { get; set; }

        public ChooseOneQuestion(string body, int mark, string level, string[] choices, int correct)
            : base(body, mark, level)
        {
            Choices = choices;
            CorrectChoice = correct;
        }

        public override void Display()
        {
            Console.WriteLine($"[{Level}] {Body} (Mark: {Mark})");
            for (int i = 0; i < Choices.Length; i++)
                Console.WriteLine($"{i + 1}. {Choices[i]}");
        }

        public override bool CheckAnswer(string answer)
        {
            return Convert.ToInt32(answer) == CorrectChoice;
        }
    }

    public class MultipleChoiceQuestion : Question
    {
        public string[] Choices { get; set; }
        public int[] CorrectChoices { get; set; }

        public MultipleChoiceQuestion(string body, int mark, string level, string[] choices, int[] correct)
            : base(body, mark, level)
        {
            Choices = choices;
            CorrectChoices = correct;
        }

        public override void Display()
        {
            Console.WriteLine($"[{Level}] {Body} (Mark: {Mark})");
            for (int i = 0; i < Choices.Length; i++)
                Console.WriteLine($"{i + 1}. {Choices[i]}");
        }

        public override bool CheckAnswer(string answer)
        {
            string[] answers = answer.Split(',');
            int[] userAnswers = Array.ConvertAll(answers, int.Parse);
            return userAnswers.Length == CorrectChoices.Length;
        }
    }
}