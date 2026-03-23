using System.Diagnostics;
using ConsoleApp1;

bool run = true;
QuestionManager _questionManager = new QuestionManager();
Student student = new Student();


Console.WriteLine("------------------------------------------------------------------------");
Console.WriteLine("================  WELCOME TO  EXAM MANAGEMENT SYSTEM  ==================");
Console.WriteLine("===================== Developed by: Huswathassanah =======================");
Console.WriteLine("------------------------------------------------------------------------");


while (run)
{
    Console.WriteLine("Choose an Option Below: \n1.Take Exam \n2.View Student \n3.Exit");
     int option;

    while (!(int.TryParse(Console.ReadLine(), out option) && option >= 1 && option<= 3))
    {
        Console.WriteLine("Invalid input. Please enter a number between 1 and 3.");
    }

    switch(option){
       case 1:

    Console.Write("Please Enter Your Name: ");
     string name = Console.ReadLine()!.ToUpper();
 
    Console.WriteLine("Choose a Course/Subject Below: \n 1.Software Engineering\n 2.Web Design\n 3.Programming Language C#\n 4.English");
    int choice;

    while (!(int.TryParse(Console.ReadLine(), out choice) && choice >= 1 && choice <= 4))
    {
        Console.WriteLine("Invalid input. Please enter a number between 1 and 4.");
    }
    switch (choice)
    {
        case 1:
            _questionManager.Software(name);
            break;
        case 2:
            _questionManager.WebDesign(name);       
            break;
            case 3:
            _questionManager.ProgramingLanguage(name);
                break;
        case 4:
            _questionManager.English(name);
                break;

    }
    break;
        case 2:
            _questionManager.ViewAllStudents();
            break;
        case 3:
            run = false;
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("Exiting the program. Goodbye!!!");
             Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("System Developed by Huswathassanah ");
            break;
    }
 Console.ResetColor();

}