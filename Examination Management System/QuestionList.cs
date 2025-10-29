namespace Examination_Management_System
{
    public class QuestionList
    {
        public List<Question> Questions { get; set; }

        public QuestionList()
        {
            Questions = new List<Question>();

            //// True/False Questions (5)
            //Questions.Add(new TrueFalseQuestion("C# is an object-oriented programming language?", 1, "easy", true));
            //Questions.Add(new TrueFalseQuestion("Python is compiled language?", 1, "easy", false));
            //Questions.Add(new TrueFalseQuestion("HTML is a programming language?", 1, "medium", false));
            //Questions.Add(new TrueFalseQuestion("JavaScript can run in browsers?", 1, "easy", true));
            //Questions.Add(new TrueFalseQuestion("SQL is used for database management?", 1, "medium", true));

            //// Choose One Questions (2)
            //Questions.Add(new ChooseOneQuestion("Which is not a programming language?", 2, "medium",
            //    new string[] { "Java", "Python", "HTML", "C++" }, 3));
           
            //Questions.Add(new ChooseOneQuestion("Which data type stores true/false values?", 2, "easy",
            //    new string[] { "int", "string", "bool", "double" }, 3));

            //// Multiple Choice Questions 
            //Questions.Add(new MultipleChoiceQuestion("Which are programming languages? (Select all)", 3, "medium",
            //    new string[] { "Java", "Python", "HTML", "CSS", "C#" },
            //    new int[] { 1, 2, 5 }));

            //Questions.Add(new MultipleChoiceQuestion("Which are web browsers? (Select all)", 3, "easy",
            //    new string[] { "Chrome", "Word", "Firefox", "Excel", "Safari" },
            //    new int[] { 1, 3, 5 }));

            //Questions.Add(new MultipleChoiceQuestion("What are OOP principles? (Select all)", 4, "hard",
            //    new string[] { "Inheritance", "Compilation", "Encapsulation", "Debugging", "Polymorphism", "Abstraction" },
            //    new int[] { 1, 3, 5, 6 }));

            //Questions.Add(new MultipleChoiceQuestion("Which are database systems? (Select all)", 3, "medium",
            //    new string[] { "MySQL", "Photoshop", "MongoDB", "Excel", "SQL Server" },
            //    new int[] { 1, 3, 5 }));

            //Questions.Add(new MultipleChoiceQuestion("What are JavaScript frameworks? (Select all)", 3, "hard",
            //    new string[] { "React", "Spring", "Angular", "Django", "Vue.js" },
            //    new int[] { 1, 3, 5 }));
        }

        public void AddQuestion(Question question)
        {
            Questions.Add(question);
        }
    }
}
