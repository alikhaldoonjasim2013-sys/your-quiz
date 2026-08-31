using RetroQuizGame;
using TMPro;
using UnityEngine;

namespace RetroQuizGame.EditorTools
{
    public static partial class QuizSceneSetup
    {
        public static void SetupLobbyScene()
        {
            var scene = OpenScene(LobbyScenePath);
            FixEventSystemInputModule(scene);
            FixCanvasScalers(scene);

            var home = Req(FindRoot(scene, "CanvasHome"), "CanvasHome");
            var market = Req(FindRoot(scene, "CanvasMarket"), "CanvasMarket");
            var profile = Req(FindRoot(scene, "CanvasProfile"), "CanvasProfile");
            var rank = Req(FindRoot(scene, "CanvasRank"), "CanvasRank");
            var setting = Req(FindRoot(scene, "CanvasSetting"), "CanvasSetting");
            if (home == null) return;

            var buttMarket = Req(FindRecursive(home.transform, "butt_bot1"), "butt_bot1 (Market tab)");
            var buttProfile = Req(FindRecursive(home.transform, "butt_bot2"), "butt_bot2 (Profile tab)");
            var buttRank = Req(FindRecursive(home.transform, "butt_bot3"), "butt_bot3 (Rank tab)");
            var buttSetting = Req(FindRecursive(home.transform, "butt_bot4"), "butt_bot4 (Setting tab)");
            var boardQuiz = Req(FindRecursive(home.transform, "board_quiz"), "board_quiz (Play)");

            var flowGo = FindRoot(scene, "LobbyController") ?? new GameObject("LobbyController");
            var lobby = flowGo.GetComponent<LobbyController>() ?? flowGo.AddComponent<LobbyController>();

            lobby.marketPanel = market;
            lobby.profilePanel = profile;
            lobby.rankPanel = rank;
            lobby.settingPanel = setting;
            lobby.stageLabelText = FindRecursive(boardQuiz, "Text (TMP)")?.GetComponent<TMP_Text>();

            var arrowPrev = Req(FindRecursive(home.transform, "Arrow_left"), "Arrow_left (previous stage)");
            var arrowNext = Req(FindRecursive(home.transform, "Arrow_left (1)"), "Arrow_left (1) (next stage)");
            WireClick(EnsureButton(arrowPrev?.gameObject), lobby.PreviousStage);
            WireClick(EnsureButton(arrowNext?.gameObject), lobby.NextStage);

            WireClick(EnsureButton(buttMarket?.gameObject), lobby.OpenMarket);
            WireClick(EnsureButton(buttProfile?.gameObject), lobby.OpenProfile);
            WireClick(EnsureButton(buttRank?.gameObject), lobby.OpenRank);
            WireClick(EnsureButton(buttSetting?.gameObject), lobby.OpenSetting);
            WireClick(EnsureButton(boardQuiz?.gameObject), lobby.PlayQuiz);

            if (market != null)
            {
                var back = FindRecursive(market.transform, "icon_back");
                WireClick(EnsureButton(back?.gameObject), lobby.CloseMarket);
            }
            if (profile != null)
            {
                var back = FindRecursive(profile.transform, "icon_back");
                WireClick(EnsureButton(back?.gameObject), lobby.CloseProfile);

                var nameTmp = FindRecursive(profile.transform, "Text (TMP)")?.GetComponent<TMP_Text>();
                lobby.profileNameText = nameTmp;
            }
            if (rank != null)
            {
                var back = FindRecursive(rank.transform, "icon_back");
                WireClick(EnsureButton(back?.gameObject), lobby.CloseRank);
            }
            if (setting != null)
            {
                var back = FindRecursiveContains(setting.transform, "icon_back");
                WireClick(EnsureButton(back?.gameObject), lobby.CloseSetting);

                var cancelBtn = FindRecursive(setting.transform, "button_cancel");
                var saveBtn = FindRecursive(setting.transform, "button_cancel (1)");
                WireClick(EnsureButton(cancelBtn?.gameObject), lobby.CloseSetting);
                WireClick(EnsureButton(saveBtn?.gameObject), lobby.CloseSetting);
            }

            if (market != null) market.SetActive(false);
            if (profile != null) profile.SetActive(false);
            if (rank != null) rank.SetActive(false);
            if (setting != null) setting.SetActive(false);
            home.SetActive(true);

            SaveScene(scene);
            Debug.Log("[QuizSceneSetup] Lobby scene wired.");
        }
    }
}
