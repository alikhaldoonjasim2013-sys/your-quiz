using UnityEngine;
using UnityEngine.SceneManagement;

namespace RetroQuizGame
{
    public class LobbyController : MonoBehaviour
    {
        [Header("Overlay panels")]
        public GameObject marketPanel;
        public GameObject profilePanel;
        public GameObject rankPanel;
        public GameObject settingPanel;

        [Header("Profile")]
        public TMPro.TMP_Text profileNameText;

        [Header("Stage select")]
        public TMPro.TMP_Text stageLabelText;
        public static readonly string[] StageLabels = { "LEVEL 1", "LEVEL 2", "LEVEL 3" };

        void Start()
        {
            var session = GameSession.GetOrCreate();
            if (profileNameText != null) profileNameText.text = session.PlayerName;
            RefreshStageLabel();
            CloseAllPanels();
        }

        void RefreshStageLabel()
        {
            if (stageLabelText == null) return;
            int stage = GameSession.GetOrCreate().SelectedStage;
            stageLabelText.text = StageLabels[Mathf.Clamp(stage - 1, 0, StageLabels.Length - 1)];
        }

        public void PreviousStage()
        {
            var session = GameSession.GetOrCreate();
            session.SetStage(session.SelectedStage - 1, StageLabels.Length);
            RefreshStageLabel();
        }

        public void NextStage()
        {
            var session = GameSession.GetOrCreate();
            session.SetStage(session.SelectedStage + 1, StageLabels.Length);
            RefreshStageLabel();
        }

        void CloseAllPanels()
        {
            if (marketPanel != null) marketPanel.SetActive(false);
            if (profilePanel != null) profilePanel.SetActive(false);
            if (rankPanel != null) rankPanel.SetActive(false);
            if (settingPanel != null) settingPanel.SetActive(false);
        }

        public void OpenMarket() { CloseAllPanels(); if (marketPanel != null) marketPanel.SetActive(true); }
        public void OpenProfile() { CloseAllPanels(); if (profilePanel != null) profilePanel.SetActive(true); }
        public void OpenRank() { CloseAllPanels(); if (rankPanel != null) rankPanel.SetActive(true); }
        public void OpenSetting() { CloseAllPanels(); if (settingPanel != null) settingPanel.SetActive(true); }

        public void CloseMarket() { if (marketPanel != null) marketPanel.SetActive(false); }
        public void CloseProfile() { if (profilePanel != null) profilePanel.SetActive(false); }
        public void CloseRank() { if (rankPanel != null) rankPanel.SetActive(false); }
        public void CloseSetting() { if (settingPanel != null) settingPanel.SetActive(false); }

        public void PlayQuiz()
        {
            SceneManager.LoadScene(SceneRoutes.Gameplay);
        }
    }
}
