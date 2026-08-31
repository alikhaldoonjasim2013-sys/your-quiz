using System;

namespace RetroQuizGame
{
    [Serializable]
    public class QuizQuestion
    {
        public string question;
        public string[] choices = new string[4];
        public int correctIndex;
    }
}
