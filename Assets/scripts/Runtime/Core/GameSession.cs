using UnityEngine;

namespace RetroQuizGame
{
    /// <summary>Survives scene loads; carries login identity, currency and the current run's score/lives.</summary>
    public class GameSession : MonoBehaviour
    {
        public static GameSession Instance { get; private set; }

        public string PlayerName { get; private set; } = "Guest";
        public string LoginProvider { get; private set; } = "Guest";

        public int Coins { get; private set; }
        public int Gems { get; private set; }
        public int BestScore { get; private set; }

        public int RunScore { get; private set; }
        public int RunLives { get; private set; }

        public int SelectedStage { get; private set; } = 1;

        const string PrefCoins = "rq_coins";
        const string PrefGems = "rq_gems";
        const string PrefBest = "rq_best";
        const string PrefName = "rq_name";
        const string PrefStage = "rq_stage";

        public static GameSession GetOrCreate()
        {
            if (Instance != null) return Instance;

            var existing = FindFirstObjectByType<GameSession>();
            if (existing != null)
            {
                Instance = existing;
                return Instance;
            }

            var go = new GameObject("GameSession");
            Instance = go.AddComponent<GameSession>();
            DontDestroyOnLoad(go);
            Instance.Load();
            return Instance;
        }

        void Load()
        {
            Coins = PlayerPrefs.GetInt(PrefCoins, 250);
            Gems = PlayerPrefs.GetInt(PrefGems, 5);
            BestScore = PlayerPrefs.GetInt(PrefBest, 0);
            PlayerName = PlayerPrefs.GetString(PrefName, "Guest");
            SelectedStage = PlayerPrefs.GetInt(PrefStage, 1);
        }

        public void SetStage(int stage, int stageCount)
        {
            SelectedStage = ((stage - 1 + stageCount) % stageCount) + 1;
            PlayerPrefs.SetInt(PrefStage, SelectedStage);
        }

        public void SetLogin(string provider, string playerName)
        {
            LoginProvider = provider;
            PlayerName = string.IsNullOrEmpty(playerName) ? provider : playerName;
            PlayerPrefs.SetString(PrefName, PlayerName);
            PlayerPrefs.Save();
        }

        public void BeginRun(int startingLives)
        {
            RunScore = 0;
            RunLives = startingLives;
        }

        public void AddScore(int amount)
        {
            RunScore += amount;
            if (RunScore > BestScore)
            {
                BestScore = RunScore;
                PlayerPrefs.SetInt(PrefBest, BestScore);
            }
        }

        public void AddCoins(int amount)
        {
            Coins += amount;
            PlayerPrefs.SetInt(PrefCoins, Coins);
        }

        public void AddGems(int amount)
        {
            Gems = Mathf.Max(0, Gems + amount);
            PlayerPrefs.SetInt(PrefGems, Gems);
        }

        public int LoseLife()
        {
            RunLives = Mathf.Max(0, RunLives - 1);
            return RunLives;
        }

        void OnDisable()
        {
            PlayerPrefs.Save();
        }
    }
}
