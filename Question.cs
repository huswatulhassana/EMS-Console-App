using System;

namespace ConsoleApp1;

public class Question
{
    public string questionText { get; set; }
    public List<string> choice { get; set; }
    public string correctAnswer { get; set; }
    public Question(string questionText, List<string> choices, string correctAnswer)
    {
        this.questionText = questionText;
        this.choice = choices;
        this.correctAnswer = correctAnswer;
    }

}
