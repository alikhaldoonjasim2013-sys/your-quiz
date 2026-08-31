using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RetroQuizGame
{
    public class LoginController : MonoBehaviour
    {
        [Header("Screens")]
        public GameObject splashScreen;
        public GameObject methodSelectRoot;
        public GameObject methodSelectPanel;
        public GameObject createAccountPanel;

        [Header("Method select")]
        public TMP_Text statusText;

        [Header("Create account form")]
        public TMP_InputField emailInput;
        public TMP_InputField passwordInput;
        public TMP_Text formTitleText;

        const string DefaultStatus = "PLEASE SELECT YOUR LOGIN";

        void Awake()
        {
            if (formTitleText != null) formTitleText.text = "CREATE ACCOUNT";
        }

        public void OnTapStart()
        {
            if (splashScreen != null) splashScreen.SetActive(false);
            if (methodSelectRoot != null) methodSelectRoot.SetActive(true);
            if (methodSelectPanel != null) methodSelectPanel.SetActive(true);
            if (createAccountPanel != null) createAccountPanel.SetActive(false);
            if (statusText != null) statusText.text = DefaultStatus;
        }

        public void OnSelectApple() => BeginMockLogin("Apple", null);
        public void OnSelectGoogle() => BeginMockLogin("Google", null);
        public void OnSelectGuest() => BeginMockLogin("Guest", "Guest" + Random.Range(1000, 9999));

        public void OnOpenCreateAccount()
        {
            if (methodSelectPanel != null) methodSelectPanel.SetActive(false);
            if (createAccountPanel != null) createAccountPanel.SetActive(true);
        }

        public void OnBackFromForm()
        {
            if (createAccountPanel != null) createAccountPanel.SetActive(false);
            if (methodSelectPanel != null) methodSelectPanel.SetActive(true);
        }

        public void OnBackFromMethodSelect()
        {
            if (methodSelectRoot != null) methodSelectRoot.SetActive(false);
            if (splashScreen != null) splashScreen.SetActive(true);
        }

        public void OnSubmitAccountForm()
        {
            string email = emailInput != null ? emailInput.text : null;
            if (string.IsNullOrWhiteSpace(email)) email = "Player";
            BeginMockLogin("Account", email);
        }

        void BeginMockLogin(string provider, string displayName)
        {
            StartCoroutine(MockLoginRoutine(provider, displayName));
        }

        IEnumerator MockLoginRoutine(string provider, string displayName)
        {
            if (statusText != null) statusText.text = "SIGNING IN...";
            yield return new WaitForSeconds(0.6f);

            GameSession.GetOrCreate().SetLogin(provider, displayName ?? (provider + " Player"));
            SceneManager.LoadScene(SceneRoutes.Lobby);
        }
    }
}
