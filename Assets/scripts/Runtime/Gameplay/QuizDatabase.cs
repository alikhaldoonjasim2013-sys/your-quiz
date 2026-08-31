using System.Collections.Generic;
using UnityEngine;

namespace RetroQuizGame
{
    [CreateAssetMenu(fileName = "QuizDatabase", menuName = "Retro Quiz/Quiz Database")]
    public class QuizDatabase : ScriptableObject
    {
        public List<QuizQuestion> questions = new List<QuizQuestion>();

        /// <summary>Returns up to <paramref name="count"/> questions in random order, non-repeating.</summary>
        public List<QuizQuestion> GetShuffledSet(int count)
        {
            var pool = new List<QuizQuestion>(questions);
            for (int i = pool.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (pool[i], pool[j]) = (pool[j], pool[i]);
            }
            if (count < pool.Count) pool.RemoveRange(count, pool.Count - count);
            return pool;
        }
    }
}
