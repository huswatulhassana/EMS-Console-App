using System;
using System.Diagnostics;

namespace ConsoleApp1{

public class QuestionManager
{
    public List<Student> students = new List<Student>();
    public Stopwatch stopwatch = new Stopwatch();
    public int timePerQuestion = 7; 
    public int totalTimeLimit = 0;

    public void StartTimer(int numQuestions)
    {
        totalTimeLimit = numQuestions * timePerQuestion;
        stopwatch.Restart();
        stopwatch.Start();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"Quiz Timer: {totalTimeLimit} seconds total ({timePerQuestion} sec per question)");
        Console.ResetColor();
    }

    public void DisplayTimeRemaining(int questionNumber)
    {
        long elapsedSeconds = stopwatch.ElapsedMilliseconds / 1000;
        long remainingSeconds = totalTimeLimit - elapsedSeconds;
        
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"Time Remaining: {remainingSeconds} seconds");
        Console.ResetColor();
        
        if (remainingSeconds <= 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(" TIME'S UP! Quiz ended.");
            Console.ResetColor();
            return;
        }
        Console.WriteLine();
    }

    public bool IsTimeUp()
    {
        long elapsedSeconds = stopwatch.ElapsedMilliseconds / 1000;
        return elapsedSeconds >= totalTimeLimit;
    }

    public void Software(string studentName)
    {
        int Score=0;
        int totalQuestion= 0;
        double percentage=0;
        Console.WriteLine($"Loading Software Engineering Questions...\n");
         List<Question> questions = new List<Question>()
         {
             new Question("what is software engineering?", new List<string>
             {
                 "A. A field of engineering that focuses on the design, development, and maintenance of software systems.",
                 "B. A type of hardware used in computers.",
                 "C. A programming language used for web development.",
                 "D. A software application for managing databases."
             }, "A"),
             new Question("C# in mainly use for? ", new List<string>
             {
                 "A. Building House",
                 "B. Writing Computer Program",
                 "C. Repairing",
                 "D. Installing Network"
             }, "B"),
             new Question("Why is software testing important before releasing an application to users?", new List<string>
                {
                 "A. To increase the file size of the application",
                 "B. To make the program run slower",
                 "C. To identify bugs, ensure reliability, and prevent serious real-world consequences",
                 "D. To impress other programmers"
            }, "C"),
            new Question("Which phase of software development often consumes the most time and cost in real projects?", new List<string>
{
    "A. Coding",
    "B. Maintenance and updates",
    "C. Installation",
    "D. Designing the logo"
}, "B"),

new Question("What is the main purpose of requirement analysis in software engineering?", new List<string>
{
    "A. To write program code immediately",
    "B. To identify and document user needs and system requirements",
    "C. To design the hardware components",
    "D. To test the software before development"
}, "B"),
         };
        
        StartTimer(questions.Count);
    
        for (int i = 0; i < questions.Count; i++)
        {
            Console.WriteLine($"Question {i + 1}: {questions[i].questionText}");
            foreach (string choice in questions[i].choice)
            {
                Console.WriteLine( choice);
            }
   


        string userAnswer;
while (true)
{
    Console.Write($"Enter Answer for Question {i + 1} (A/B/C/D): ");
    userAnswer = Console.ReadLine()!.ToUpper();

    if (userAnswer == "A" || userAnswer == "B" ||
        userAnswer == "C" || userAnswer == "D")
    {
        break;
    }
    else
    {
        Console.WriteLine("Invalid input! Please enter only A, B, C or D.");
    }
}

if (userAnswer == questions[i].correctAnswer)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Correct Answer!!!!");
    Score++;
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Incorrect!!!");
         Console.WriteLine($"Correct answer is: {questions[i].correctAnswer}");

}

Console.ResetColor();
DisplayTimeRemaining(i + 1);

if (IsTimeUp())
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine(" TIME'S UP! Remaining questions skipped.");
    Console.ResetColor();
    break;
}

        }

        stopwatch.Start();
Console.WriteLine($"Total Time Taken: {stopwatch.Elapsed.Minutes} minutes {stopwatch.Elapsed.Seconds} seconds");

     totalQuestion = questions.Count;
     percentage = ((double) Score)/ totalQuestion* 100;
         
        
        Console.WriteLine("===============================");
Console.WriteLine("Exam Finished");
Console.WriteLine($"Total Questions: {totalQuestion}");
Console.WriteLine($"Correct Answers: {Score}");
Console.WriteLine($"Wrong Answers: {totalQuestion - Score}");
Console.WriteLine($"Percentage: {percentage}%");

         if (percentage < 50 )
         {
          Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("You can do Better!!");
         }
          else if (percentage >= 50 && percentage <= 75)
         {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Keep it up, You are doing Great!!!");
         }
         else
         {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Congratulation You Pass");
         }
         Console.ResetColor();
    Console.WriteLine();
    
    
    Student student = new Student()
     { Name = studentName,
      Score = Score,
       Percentage = percentage };
    students.Add(student);
    } 

    public void WebDesign(string studentName)
    {
        int Score=0;
        int totalQuestion= 0;
        double percentage=0;
        Console.WriteLine($"Loading Web Design Questions...\n");
         List<Question> questions = new List<Question>()
         {
             new Question("What is the primary purpose of HTML in web design?", new List<string>
             {
                 "A. To style the webpage",
                 "B. To structure the content of the webpage",
                 "C. To add interactivity to the webpage",
                 "D. To optimize the webpage for search engines"
             }, "B"),
             new Question("Which CSS property is used to change the background color of an element?", new List<string>
             {
                 "A. color",
                 "B. background-color",
                 "C. font-size",
                 "D. border"
             }, "B"),
             new Question("What does responsive web design aim to achieve?", new List<string>
                {
                 "A. To make websites load faster",
                 "B. To create websites that adapt to different screen sizes and devices",
                 "C. To improve website security",
                 "D. To enhance website aesthetics"
            }, "B"),
new Question("What does HTML stand for?", new List<string>
{
    "A. Hyper Text Markup Language",
    "B. High Transfer Machine Language",
    "C. Hyper Tool Multi Language",
    "D. Home Tool Markup Language"
}, "A"),
 new Question("Which language adds interactivity to a website?", new List<string>
{
    "A. Java",
    "B. JavaScript",
    "C. Python",
    "D. PHP"
}, "B"),
         }  ;  

        StartTimer(questions.Count);
        
        for (int i = 0; i < questions.Count; i++)
            {
            Console.WriteLine($"Question {i + 1}: {questions[i].questionText}");
            foreach (string choice in questions[i].choice)
                {
                Console.WriteLine( choice);     
                }    

        string userAnswer;  
while (true)
                {
    Console.Write($"Enter Answer for Question {i + 1} (A/B/C/D): ");
    userAnswer = Console.ReadLine()!.ToUpper();
    if (userAnswer == "A" || userAnswer == "B" || userAnswer == "C" || userAnswer == "D")
                    {   
        break;
                    }
                    else
                    {
        Console.WriteLine("Invalid input! Please enter only A, B, C or D.");
                    }
                }   
                if (userAnswer == questions[i].correctAnswer)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Correct Answer!!!!");
    Score++;
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Incorrect!!!");
         Console.WriteLine($"Correct answer is: {questions[i].correctAnswer}");

}

Console.ResetColor();
DisplayTimeRemaining(i + 1);

if (IsTimeUp())
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine(" TIME'S UP! Remaining questions skipped.");
    Console.ResetColor();
    break;
}


        }
        
        stopwatch.Start();
Console.WriteLine($"Total Time Taken: {stopwatch.Elapsed.Minutes} minutes {stopwatch.Elapsed.Seconds} seconds");

        
     totalQuestion = questions.Count;
     percentage = ((double) Score)/ totalQuestion* 100;
         
        
        Console.WriteLine("===============================");
Console.WriteLine("Exam Finished");
Console.WriteLine($"Total Questions: {totalQuestion}");
Console.WriteLine($"Correct Answers: {Score}");
Console.WriteLine($"Wrong Answers: {totalQuestion - Score}");
Console.WriteLine($"Percentage: {percentage}%");

         if (percentage < 50 )
         {
          Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("You can do Better!!");
         }
          else if (percentage >= 50 && percentage <= 75)
         {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Keep it up, You are doing Great!!!");
         }
         else
         {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Congratulation You Pass");
         }
         Console.ResetColor();
    Console.WriteLine();
    
   
    Student student = new Student() { Name = studentName,
     Score = Score, 
     Percentage = percentage };
    students.Add(student);
    } 

  public void ProgramingLanguage(string studentName)
    {
        int Score=0;
        int totalQuestion= 0;
        double percentage=0;
        Console.WriteLine($"Loading Programming Language Questions...\n");
         List<Question> questions = new List<Question>()
         {
             new Question("C# is mainly used for?", new List<string>
             {
                 "A. Cooking",
    "B. Building applications",
    "C. Farming",
    "D. Driving"
}, "B"),


   new Question("Which keyword is used to define a class in C#?", new List<string>
{
    "A. define",
    "B. object",
    "C. class",
    "D. structer"
}, "C"),

   new Question("Which symbol is used to end a statement in C#?", new List<string>
{
    "A. :",
    "B. .",
    "C. ;",
    "D. ,"
}, "C"),
 new Question("Which data type is used to store whole numbers?", new List<string>
{
    "A. string",
    "B. int",
    "C. bool",
    "D. double"
}, "B"),
 
    new Question("What is the correct way to declare a variable in C#?", new List<string>
    {
        "A. var myVariable;",
        "B. int myVariable;",
        "C. variable myVariable;",
        "D. declare myVariable;"
}, "B"),
         }  ;  

        StartTimer(questions.Count);
        for (int i = 0; i < questions.Count; i++)
            {
            Console.WriteLine($"Question {i + 1}: {questions[i].questionText}");
            foreach (string choice in questions[i].choice)
                {
                Console.WriteLine( choice);     
                }    

        string userAnswer;  
while (true)
                {
    Console.Write($"Enter Answer for Question {i + 1} (A/B/C/D): ");
    userAnswer = Console.ReadLine()!.ToUpper();
    if (userAnswer == "A" || userAnswer == "B" || userAnswer == "C" || userAnswer == "D")
                    {   
        break;
                    }
                    else
                    {
        Console.WriteLine("Invalid input! Please enter only A, B, C or D.");
                    }
                }   
                if (userAnswer == questions[i].correctAnswer)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Correct Answer!!!!");
    Score++;
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Incorrect!!!");
         Console.WriteLine($"Correct answer is: {questions[i].correctAnswer}");

}

Console.ResetColor();
DisplayTimeRemaining(i + 1);

if (IsTimeUp())
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine(" TIME'S UP! Remaining questions skipped.");
    Console.ResetColor();
    break;
}

        }
        
        stopwatch.Start();
Console.WriteLine($"Total Time Taken: {stopwatch.Elapsed.Minutes} minutes {stopwatch.Elapsed.Seconds} seconds");

    
         
     totalQuestion = questions.Count;
     percentage = ((double) Score)/ totalQuestion* 100;
         
        
        Console.WriteLine("===============================");
Console.WriteLine("Exam Finished");
Console.WriteLine($"Total Questions: {totalQuestion}");
Console.WriteLine($"Correct Answers: {Score}");
Console.WriteLine($"Wrong Answers: {totalQuestion - Score}");
Console.WriteLine($"Percentage: {percentage}%");

         if (percentage < 50 )
         {
          Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("You can do Better!!");
         }
          else if (percentage >= 50 && percentage <= 75)
         {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Keep it up, You are doing Great!!!");
         }
         else
         {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Congratulation You Pass");
         }
         Console.ResetColor();
    Console.WriteLine();
    
    
    Student student = new Student() { Name = studentName, Score = Score, Percentage = percentage };
    students.Add(student);
}

public void English(string studentName)
    {
        int Score=0;
        int totalQuestion= 0;
        double percentage=0;
        Console.WriteLine($"Loading English Questions...\n");
         List<Question> questions = new List<Question>()
         {
 new Question("What is a noun?", new List<string>
{
    "A. A naming word",
    "B. An action word",
    "C. A describing word",
    "D. A joining word"
}, "A"),


 new Question("Which of the following is a verb?", new List<string>
{
    "A. Beautiful",
    "B. Quickly",
    "C. Run",
    "D. Blue"
}, "C"),

new Question("Choose the correct sentence.", new List<string>
{
    "A. She go to school.",
    "B. She goes to school.",
    "C. She going to school.",
    "D. She gone to school."
}, "B"),

 new Question("What is an adjective?", new List<string>
{
    "A. A word that shows action",
    "B. A word that describes a noun",
    "C. A word that joins sentences",
    "D. A word that replaces a noun"
}, "B"),
 
new Question("Which word is a pronoun?", new List<string>
{
    "A. Table",
    "B. Quickly",
    "C. They",
    "D. Happy"
}, "C"),
         }  ;  

        StartTimer(questions.Count);
        for (int i = 0; i < questions.Count; i++)
            {
            Console.WriteLine($"Question {i + 1}: {questions[i].questionText}");
            foreach (string choice in questions[i].choice)
                {
                Console.WriteLine( choice);     
                }    

        string userAnswer;  
while (true)
                {
    Console.Write($"Enter Answer for Question {i + 1} (A/B/C/D): ");
    userAnswer = Console.ReadLine()!.ToUpper();
    if (userAnswer == "A" || userAnswer == "B" || userAnswer == "C" || userAnswer == "D")
                    {   
        break;
                    }
                    else
                    {
        Console.WriteLine("Invalid input! Please enter only A, B, C or D.");
                    }
                }   
                if (userAnswer == questions[i].correctAnswer)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Correct Answer!!!!");
    Score++;
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Incorrect!!!");
         Console.WriteLine($"Correct answer is: {questions[i].correctAnswer}");

}

 Console.ResetColor();
DisplayTimeRemaining(i + 1);

if (IsTimeUp())
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine(" TIME'S UP! Remaining questions skipped.");
    Console.ResetColor();
    break;
}

        }
            
        stopwatch.Start();
Console.WriteLine($"Total Time Taken: {stopwatch.Elapsed.Minutes} minutes {stopwatch.Elapsed.Seconds} seconds");

     totalQuestion = questions.Count;
     percentage = ((double) Score)/ totalQuestion* 100;
         
        
        Console.WriteLine("===============================");
Console.WriteLine("Exam Finished");
Console.WriteLine($"Total Questions: {totalQuestion}");
Console.WriteLine($"Correct Answers: {Score}");
Console.WriteLine($"Wrong Answers: {totalQuestion - Score}");
Console.WriteLine($"Percentage: {percentage}%");

         if (percentage < 50 )
         {
          Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("You can do Better!!");
         }
          else if (percentage >= 50 && percentage <= 75)
         {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Keep it up, You are doing Great!!!");
         }
         else
         {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Congratulation You Pass");
         }
         Console.ResetColor();
    Console.WriteLine();
    
    
    Student student = new Student() { Name = studentName,
     Score = Score,
     Percentage = percentage };
    students.Add(student);
}

       
public void ViewAllStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students have taken any exams yet.");
                return;
            }
            
            Console.WriteLine("===============================");
            Console.WriteLine("ALL STUDENTS");                  
            Console.WriteLine("===============================");
            
            foreach (Student s in students)
            {
                s.Display();
            }
        }

           }
}


