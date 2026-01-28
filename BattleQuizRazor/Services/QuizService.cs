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
    
    // Håller koll på om ett svar har valts
    public Answer? SelectedAnswer { get; private set; }
    
    public string CorrectAnswerInfo { get; private set; } = "";
    
    public List<Question> WrongQuestions { get ; private set; } = new();
    // public List<Question> PracticeWrongQuestions { get; private set; } = new();

    // Konstruktorn körs AUTOMATISKT när servicen skapas
    public QuizService()
    {
        LoadQuestion();
        ShuffleQuestions();
    }
    
    // Laddar alla frågor från en datakälla
    private void LoadQuestion()
    {
        Questions = new List<Question>
        {
            new Question
            {
                Text = "?) OOP – Komposition framför arv: Vilka påståenden stämmer?",
                CorrectAnswerInfo = "Komposition gör att klasser bygger upp funktionalitet genom att använda andra objekt, istället för att ärva från en bas-klass. Det ger lösare koppling, gör det lättare att byta ut delar och minskar risken att en ändring i en bas-klass bryter allt (fragile base class)..",
                Answers = new List<Answer>
                {
                    new Answer { Text = "a. Ger lösare koppling", IsCorrect = true },
                    new Answer { Text = "b. Ökar utbytbarhet", IsCorrect = true },
                    new Answer { Text = "c. Minskar “fragile base class”-risk", IsCorrect = true },
                    new Answer { Text = "d. Garanterar bättre CPU-prestanda", IsCorrect = false },
                }
                
            },
            new Question
            {
                Text = "?) Git – Varför feature-branch + PR?",
                CorrectAnswerInfo = "Feature-branch + PR gör att kod kan granskas innan den går in i huvudkoden. Det skapar också en tydlig historik, bättre samarbete och minskar risken för buggar.",
                Answers = new List<Answer>
                {
                    new Answer { Text = "a. Möjliggör granskning och tydlig historik", IsCorrect = true },
                    new Answer { Text = "b. Krävs av Visual Studio", IsCorrect = false },
                    new Answer { Text = "c. Minskar repo-storlek", IsCorrect = false },
                    new Answer { Text = "d. Eliminerar alla konflikter", IsCorrect = false }
                }
            },
            new Question
            {
                Text = "?) async/await – Vad gör await i en endpoint?",
                CorrectAnswerInfo = "await frigör tråden så att den kan användas till annat medan en uppgift körs klart. Det blockerar inte tråden, utan gör att metoden “pausar” och återupptas när tasken är klar.",
                Answers = new List<Answer>
                {
                    new Answer { Text = "a. Frisläpper kontrollen tills Task är klar", IsCorrect = true },
                    new Answer { Text = "b. Startar alltid en ny tråd", IsCorrect = false },
                    new Answer { Text = "c. Blockerar tråden", IsCorrect = false },
                    new Answer { Text = "d. Kör allt parallellt", IsCorrect = false }
                }
            },
            new Question
            {
                Text = "?) REST – Skapad resurs vid POST: Vilken statuskod används normalt?",
                CorrectAnswerInfo = "När en POST skapar en ny resurs ska API:et normalt svara med 201 Created och en Location-header som pekar på den nya resursens URL. Det gör det tydligt för klienten var resursen finns.",
                Answers = new List<Answer>
                {
                    new Answer { Text = "a. 201 Created", IsCorrect = true },
                    new Answer { Text = "b. 200 OK", IsCorrect = false },
                    new Answer { Text = "c. 204 No Content", IsCorrect = false },
                    new Answer { Text = "d. 409 Conflict", IsCorrect = false }
                }
            },
            new Question
            {
                Text = "?) Minimal API & Arkitektur: Vilka beskrivningar stämmer?",
                CorrectAnswerInfo = "Minimal API har väldigt lite boilerplate och endpoints definieras som lambdas. Det kan dokumenteras med Swagger. Men själva affärslogiken bör ligga i ett service-lager (Application), inte direkt i endpointen.",
                Answers = new List<Answer>
                {
                    new Answer { Text = "a. Låg boilerplate", IsCorrect = true },
                    new Answer { Text = "b. Endpoints definieras som lambdas", IsCorrect = true },
                    new Answer { Text = "c. Kan dokumenteras i Swagger", IsCorrect = true },
                    new Answer { Text = "d. Ska innehålla affärslogik och validering", IsCorrect = false }
                }
            },

            // Del B - kortsvar (omgjorda till flervalsfrågor)
            new Question
            {
                Text = "?) Domänlogik – “Fail fast”: Vad innebär det?",
                CorrectAnswerInfo = "Fail fast betyder att systemet upptäcker fel tidigt och stoppar processen direkt. Det gör det enklare att hitta buggar och förhindrar att fel sprids vidare i systemet.",
                Answers = new List<Answer>
                {
                    new Answer { Text = "Fel upptäcks direkt och stoppas tidigt", IsCorrect = true },
                    new Answer { Text = "Fel ignoreras och loggas senare", IsCorrect = false },
                    new Answer { Text = "Systemet kör vidare tills användaren klagar", IsCorrect = false }
                }
            },
            new Question
            {
                Text = "?) HttpClient – Avbrytbarhet: När använder du CancellationToken?",
                CorrectAnswerInfo = "CancellationToken används när en HTTP-begäran kan ta lång tid eller när användaren kan avbryta en operation. Det gör att du kan avbryta requesten istället för att vänta onödigt länge.",
                Answers = new List<Answer>
                {
                    new Answer
                    {
                        Text = "När en HTTP-begäran kan ta lång tid eller användaren kan avbryta", IsCorrect = true
                    },
                    new Answer { Text = "Aldrig, det behövs inte", IsCorrect = false },
                    new Answer { Text = "Endast när du vill logga fel", IsCorrect = false }
                }
            },
            new Question
            {
                
                Text = "?) Arkitektur – Domän vs HTTP: Varför ska domän inte känna till HTTP?",
                CorrectAnswerInfo = "Domänlogik ska vara oberoende av hur data transporteras. Därför ska domänlager inte känna till HTTP-statuskoder eller andra webbspecifika koncept, för att hålla logiken återanvändbar och testbar.",
                Answers = new List<Answer>
                {
                    new Answer { Text = "För att domän ska vara oberoende av transport/protokoll", IsCorrect = true },
                    new Answer { Text = "För att HTTP är för gammalt", IsCorrect = false },
                    new Answer { Text = "För att statuskoder är irrelevant i backend", IsCorrect = false }
                }
            },

            // Del C - kodanalys
            new Question
            {
                Text = "?) Minimal API – Kontraktsproblem vid POST: Vad är fel?",
                CorrectAnswerInfo = "Om en POST skapar en resurs ska API:et svara med 201 Created och en Location-header som pekar på resursens URL. 200 OK är fel eftersom det inte visar att något nytt skapades och saknar Location.",
                Answers = new List<Answer>
                {
                    new Answer { Text = "Returnerar 200 OK istället för 201 Created + Location", IsCorrect = true },
                    new Answer { Text = "Saknar try/catch", IsCorrect = false },
                    new Answer { Text = "Returnerar fel typ av objekt", IsCorrect = false }
                }
            },
            new Question
            {
                Text = "?) Projektion: Vad gör lösningen korrekt?",
                CorrectAnswerInfo = "Först filtrerar vi bort ogiltiga produkter (tomt namn eller pris <= 0). Sedan filtrerar vi på minPrice, sorterar på pris och namn, och slutligen mappar vi till ProductDto. Detta gör att vi bara returnerar korrekt och ordnad data.",
                Answers = new List<Answer>
                {
                    new Answer
                    {
                        Text = "Filtrerar, sorterar och projekterar till ProductDto enligt krav", IsCorrect = true
                    },
                    new Answer { Text = "Returnerar alla produkter utan filter", IsCorrect = false },
                    new Answer { Text = "Sorterar bara på namn", IsCorrect = false }
                }
            }
        };
    }
    

    public void RestartQuiz()
    {
        CurrentQuestionIndex = 0;
        Score = 0;
        SelectedAnswer = null;
        CorrectAnswerInfo = "";
        WrongQuestions.Clear();
        LoadQuestion();
        ShuffleQuestions();
    }
    
    public void StartPracticeWrongQuestions()
    {
        Questions = new List<Question>(WrongQuestions);
        CurrentQuestionIndex = 0;
        Score = 0;
        SelectedAnswer = null;
        CorrectAnswerInfo = "";
        WrongQuestions.Clear();
        ShuffleQuestions();
    }
    
    // går vidare till nästa fråga
    public void NextQuestion()
    {
        CurrentQuestionIndex++;
        SelectedAnswer = null; // reset för nästa fråga
    }
    
    // Denna method anropas när användaren klickar på ett svar
    public void SubmitAnswer(Answer answer)
    {
        // Sätt förklaring om det är rätt eller fel
        CorrectAnswerInfo = Questions[CurrentQuestionIndex].CorrectAnswerInfo;
        
        // spara vilket svar användaren valde
        SelectedAnswer = answer;
        
        // Om svart är korrekt - ökas pöängen med 1
        if (answer.IsCorrect)
        {
            Score++;
        }
        else
        {
            WrongQuestions.Add(Questions[CurrentQuestionIndex]);
        }

        // CurrentQuestionIndex++; // flytta till nästa fråga - nu i NextQuestion istället
    }
    // True när vi gått igenom alla frågor
    // Används av UI:et för att visa resultatsidan
    public bool IsFinished =>
        CurrentQuestionIndex >= Questions.Count;

    public void ShuffleQuestions()
    {
        var rnd = new Random();
        Questions = Questions.OrderBy(x => rnd.Next()).ToList();
    }

    public void ShuffleAllAnswers()
    {
        foreach (var question in Questions)
        {
            question.ShuffleAnswers();
        }
    }
    
}