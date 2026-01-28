namespace BattleQuizRazor.Models;

public class Question
{
    public string Text { get; set; }
    public List<Answer> Answers { get; set; }
    
   public string CorrectAnswerInfo { get; set; } ="";
   
   // byter ordningen på svarsalternativen
   public void ShuffleAnswers()
   {
       var rnd = new Random();
       Answers = Answers.OrderBy(x => rnd.Next()).ToList();
   }
}