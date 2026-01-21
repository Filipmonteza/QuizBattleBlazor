using System.Diagnostics.Contracts;
using BattleQuizRazor.Models;

namespace BattleQuizRazor.Services;

// QuizService är SPELETS HJÄRNA
// Den vet:
// - vilka frågor som finns
// - vilken fråga vi är på
// - hur många poäng användaren har
public class QuizService
{
    // Hämtar alla frågor i Quizet
    public List<Question> Questions { get; private set; } = new();
    
    //  vilken fråga man befinner sig på just nu
    public int CurrentQuestionIndex { get; private set; } = 0;
    
    // Användarens poäng
    public int Score { get; private set; } = 0;

    // Konstruktorn körs AUTOMATISKT när servicen skapas
    public QuizService()
    {
        LoadQuestion();
    }
    
    // Laddar alla frågor från en datakälla
    private void LoadQuestion()
    {
        Questions = new List<Question>
        {
            new Question
            {
                Text = "Vilken är Sveriges huvudstad?",
                Answers = new List<Answer>
                {
                    new Answer
                    {
                        Text = "Göteborg",
                        IsCorrect = false
                    },
                    new Answer
                    {
                        Text = "Stockholm",
                        IsCorrect = true
                    },
                    new Answer
                    {
                        Text = "Malmö",
                        IsCorrect = false
                    }
                }
            },
            new Question
            {
                Text = "Vilket år började andra världskriget?",
                Answers = new List<Answer>
                {
                    new Answer
                    {
                        Text = "1939",
                        IsCorrect = true
                    },
                    new Answer
                    {
                        Text = "1914",
                        IsCorrect = false
                    },
                    new Answer
                    {
                        Text = "1945",
                        IsCorrect = false
                    }
                }
            },
            new Question
            {
                Text = "Vilken Språk används för webbutveckling?",
                Answers = new List<Answer>
                {
                    new Answer
                    {
                        Text = "Python",
                        IsCorrect = false
                    },
                    new Answer
                    {
                        Text = "C#",
                        IsCorrect = false
                    },
                    new Answer
                    {
                        Text = "JavaScript",
                        IsCorrect = true
                    }
                }
            }
        };



    }
    // Denna method anropas när användaren klickar på ett svar
    public void SubmitAnswer(Answer answer)
    {
        // Om svart är korrekt - ökas pöängen med 1
        if (answer.IsCorrect)
        {
            Score++;
        }

        CurrentQuestionIndex++;
    }
    // True när vi gått igenom alla frågor
    // Används av UI:et för att visa resultatsidan
    public bool IsFinished =>
        CurrentQuestionIndex >= Questions.Count;
    
}