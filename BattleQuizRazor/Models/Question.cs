namespace BattleQuizRazor.Models;

public class Question
{
    public string Text { get; set; }
    public List<Answer> Answers { get; set; }
    
   public string CorrectAnswerInfo { get; set; } ="";
}