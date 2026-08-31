using RetroQuizGame;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RetroQuizGame.EditorTools
{
    public static partial class QuizSceneSetup
    {
        static T Req<T>(T obj, string label) where T : Object
        {
            if (obj == null) Debug.LogError($"[QuizSceneSetup] Could not find: {label}");
            return obj;
        }

        public static void SetupLoginScene()
        {
            var scene = OpenScene(LoginScenePath);
            FixEventSystemInputModule(scene);
            FixCanvasScalers(scene);

            var canvas1 = Req(FindRoot(scene, "Canvas1"), "Canvas1");
            var canvas2 = Req(FindRoot(scene, "Canvas2"), "Canvas2");
            if (canvas1 == null || canvas2 == null) return;

            var board1 = Req(FindRecursive(canvas2.transform, "board1"), "board1 (create account form)");
            var board2 = Req(FindRecursive(canvas2.transform, "board2"), "board2 (choose method)");
            if (board1 == null || board2 == null) return;

            var backFromMethod = Req(FindRecursiveContains(board2, "Butt_back"), "board2 back button");
            var buttApple = Req(FindRecursive(board2, "butt1"), "butt1 (Apple)");
            var buttGoogle = Req(FindRecursive(board2, "butt2"), "butt2 (Google)");
            var buttGuest = Req(FindRecursive(board2, "butt3"), "butt3 (Guest)");
            var buttCreate = Req(FindRecursive(board2, "butt4"), "butt4 (Create Account)");
            var statusTmp = FindRecursive(board2, "Please select")?.GetComponent<TMP_Text>();

            var backFromForm = Req(FindRecursiveContains(board1, "Butt_back"), "board1 back button");
            var inputMail = Req(FindRecursive(board1, "input_mailbox"), "input_mailbox");
            var inputPass = Req(FindRecursive(board1, "input_pass"), "input_pass");
            var submitBtn = Req(FindRecursive(board1, "Btn"), "Btn (submit)");
            var formTitleTmp = FindRecursive(board1, "txt_login")?.GetComponent<TMP_Text>();

            var font = LoadFont(FontBodyPath);

            var flowGo = FindRoot(scene, "LoginController") ?? new GameObject("LoginController");
            var login = flowGo.GetComponent<LoginController>() ?? flowGo.AddComponent<LoginController>();

            login.splashScreen = canvas1;
            login.methodSelectRoot = canvas2;
            login.methodSelectPanel = board2.gameObject;
            login.createAccountPanel = board1.gameObject;
            login.statusText = statusTmp;
            login.formTitleText = formTitleTmp;

            if (inputMail != null)
            {
                var placeholder = FindRecursive(inputMail, "txt_user")?.GetComponent<TMP_Text>();
                login.emailInput = ConvertToInputField(inputMail.gameObject, placeholder, font, false);
            }
            if (inputPass != null)
            {
                var placeholder = FindRecursive(inputPass, "txt_user")?.GetComponent<TMP_Text>();
                login.passwordInput = ConvertToInputField(inputPass.gameObject, placeholder, font, true);
            }

            // cover1's art renders on top of Canvas1/bg and would otherwise swallow the tap,
            // so use a dedicated invisible catcher drawn above everything else instead.
            var tapCatcher = FindRecursive(canvas1.transform, "TapCatcher")?.gameObject;
            if (tapCatcher == null)
            {
                tapCatcher = new GameObject("TapCatcher", typeof(RectTransform));
                tapCatcher.transform.SetParent(canvas1.transform, false);
                var tapRect = (RectTransform)tapCatcher.transform;
                tapRect.anchorMin = Vector2.zero;
                tapRect.anchorMax = Vector2.one;
                tapRect.offsetMin = Vector2.zero;
                tapRect.offsetMax = Vector2.zero;
                var tapImg = tapCatcher.AddComponent<Image>();
                tapImg.color = new Color(0f, 0f, 0f, 0f);
            }
            tapCatcher.transform.SetAsLastSibling();
            WireClick(EnsureButton(tapCatcher), login.OnTapStart);

            if (statusTmp != null) statusTmp.raycastTarget = false;

            WireClick(EnsureButton(buttApple?.gameObject), login.OnSelectApple);
            WireClick(EnsureButton(buttGoogle?.gameObject), login.OnSelectGoogle);
            WireClick(EnsureButton(buttGuest?.gameObject), login.OnSelectGuest);
            WireClick(EnsureButton(buttCreate?.gameObject), login.OnOpenCreateAccount);
            WireClick(EnsureButton(backFromMethod?.gameObject), login.OnBackFromMethodSelect);
            WireClick(EnsureButton(submitBtn?.gameObject), login.OnSubmitAccountForm);
            WireClick(EnsureButton(backFromForm?.gameObject), login.OnBackFromForm);

            board2.gameObject.SetActive(true);
            board1.gameObject.SetActive(false);

            SaveScene(scene);
            Debug.Log("[QuizSceneSetup] Login scene wired.");
        }

        static TMP_InputField ConvertToInputField(GameObject fieldGo, TMP_Text existingLabelAsPlaceholder, TMP_FontAsset font, bool isPassword)
        {
            var inputField = fieldGo.GetComponent<TMP_InputField>();
            if (inputField == null) inputField = fieldGo.AddComponent<TMP_InputField>();

            var areaGo = new GameObject("Text Area", typeof(RectTransform));
            areaGo.transform.SetParent(fieldGo.transform, false);
            var areaRect = (RectTransform)areaGo.transform;
            areaRect.anchorMin = Vector2.zero;
            areaRect.anchorMax = Vector2.one;
            areaRect.offsetMin = new Vector2(28, 6);
            areaRect.offsetMax = new Vector2(-28, -6);
            areaGo.AddComponent<RectMask2D>();

            TextMeshProUGUI textTmp;
            if (existingLabelAsPlaceholder != null)
            {
                existingLabelAsPlaceholder.transform.SetParent(areaRect, false);
                var placeholderRect = existingLabelAsPlaceholder.rectTransform;
                placeholderRect.anchorMin = Vector2.zero;
                placeholderRect.anchorMax = Vector2.one;
                placeholderRect.offsetMin = Vector2.zero;
                placeholderRect.offsetMax = Vector2.zero;
                existingLabelAsPlaceholder.fontStyle = FontStyles.Italic;
                var c = existingLabelAsPlaceholder.color; c.a = 0.55f; existingLabelAsPlaceholder.color = c;
                existingLabelAsPlaceholder.raycastTarget = false;
            }

            var textGo = new GameObject("Text", typeof(RectTransform));
            textGo.transform.SetParent(areaRect, false);
            var textRect = (RectTransform)textGo.transform;
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            textTmp = textGo.AddComponent<TextMeshProUGUI>();
            textTmp.fontSize = existingLabelAsPlaceholder != null ? existingLabelAsPlaceholder.fontSize : 32;
            textTmp.color = new Color(0.12f, 0.1f, 0.3f);
            if (font != null) textTmp.font = font;
            textTmp.raycastTarget = false;

            inputField.textViewport = areaRect;
            inputField.textComponent = textTmp;
            inputField.placeholder = existingLabelAsPlaceholder;
            if (font != null) inputField.fontAsset = font;
            inputField.pointSize = textTmp.fontSize;
            inputField.contentType = isPassword ? TMP_InputField.ContentType.Password : TMP_InputField.ContentType.Standard;
            inputField.lineType = TMP_InputField.LineType.SingleLine;
            inputField.text = "";

            return inputField;
        }
    }
}
