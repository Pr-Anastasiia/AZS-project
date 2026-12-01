using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SafetyWizardController : MonoBehaviour
{
    public enum WizardState
    {
        Step1_SafetyBriefing,
        Step2_EquipmentRules,
        Step3_SafetyQuiz,
        Step4_Completed
    }

    [Header("Панелі планшета")]
    public GameObject wizardPanel;
    public GameObject terminalPanel;

    [Header("Текстові поля візарду")]
    public TMP_Text stepTitleText;
    public TMP_Text contentText;
    public TMP_Text feedbackText;

    [Header("Блок тестування (Крок 3)")]
    public GameObject quizOptionsRow;
    public Button optionAButton;
    public Button optionBButton;
    public Button optionCButton;

    [Header("Навігація")]
    public Button backButton;
    public Button nextButton;
    public TMP_Text nextButtonLabel;

    private WizardState currentState = WizardState.Step1_SafetyBriefing;
    private bool quizPassed;

    void Start()
    {
        if (backButton != null) backButton.onClick.AddListener(PreviousStep);
        if (nextButton != null) nextButton.onClick.AddListener(NextStep);

        if (optionAButton != null) optionAButton.onClick.AddListener(() => SelectQuizAnswer(0));
        if (optionBButton != null) optionBButton.onClick.AddListener(() => SelectQuizAnswer(1));
        if (optionCButton != null) optionCButton.onClick.AddListener(() => SelectQuizAnswer(2));

        SetOptionLabel(optionAButton, "До 1 метра");
        SetOptionLabel(optionBButton, "До 3 метрів");
        SetOptionLabel(optionCButton, "Без обмежень");

        OpenWizard();
    }

    public void OpenWizard()
    {
        quizPassed = false;
        currentState = WizardState.Step1_SafetyBriefing;

        if (wizardPanel != null) wizardPanel.SetActive(true);
        if (terminalPanel != null) terminalPanel.SetActive(false);

        RefreshUI();
    }

    private void RefreshUI()
    {
        if (feedbackText != null) feedbackText.text = string.Empty;

        switch (currentState)
        {
            case WizardState.Step1_SafetyBriefing:
                SetTexts(
                    "Крок 1/4 — Інструктаж з безпеки АЗС",
                    "Перед початком роботи переконайтеся, що двигун авто вимкнено, поруч немає джерел відкритого вогню, а заправний пістолет зафіксовано в тримачі."
                );
                SetControls(showQuiz: false, canBack: false, canNext: true, nextText: "Далі");
                break;

            case WizardState.Step2_EquipmentRules:
                SetTexts(
                    "Крок 2/4 — Правила роботи з обладнанням",
                    "Заправний пістолет підключений до шланга обмеженої довжини (макс. 3 м). У разі перевищення дистанції спрацьовує автоматичне повернення у тримач колонки."
                );
                SetControls(showQuiz: false, canBack: true, canNext: true, nextText: "До тесту");
                break;

            case WizardState.Step3_SafetyQuiz:
                SetTexts(
                    "Крок 3/4 — Контрольний тест",
                    "Яка максимальна допустима довжина витягування заправного шланга перед автоповерненням пістолета?"
                );
                SetControls(showQuiz: true, canBack: true, canNext: quizPassed, nextText: "Завершити");
                if (quizPassed && feedbackText != null)
                {
                    feedbackText.color = new Color(0.45f, 1f, 0.55f);
                    feedbackText.text = "Правильно! Можна переходити до наступного кроку.";
                }
                break;

            case WizardState.Step4_Completed:
                SetTexts(
                    "Крок 4/4 — Інструктаж пройдено",
                    "Тестування успішно завершено. Доступ до робочого термінала керування колонкою №1 відкрито."
                );
                SetControls(showQuiz: false, canBack: true, canNext: true, nextText: "До термінала");
                break;
        }
    }

    private void SelectQuizAnswer(int optionIndex)
    {
        if (currentState != WizardState.Step3_SafetyQuiz) return;

        if (optionIndex == 1)
        {
            quizPassed = true;
            if (feedbackText != null)
            {
                feedbackText.color = new Color(0.45f, 1f, 0.55f);
                feedbackText.text = "Правильно! Макс. довжина шланга — 3 метри.";
            }
            if (nextButton != null) nextButton.interactable = true;
            Debug.Log("[Wizard] Тест безпеки пройдено успішно.");
        }
        else
        {
            quizPassed = false;
            if (feedbackText != null)
            {
                feedbackText.color = new Color(1f, 0.45f, 0.45f);
                feedbackText.text = "Неправильно. Повторіть Крок 2 або оберіть інший варіант.";
            }
            if (nextButton != null) nextButton.interactable = false;
            Debug.Log("[Wizard] Обрано неправильну відповідь у тесті.");
        }
    }

    private void NextStep()
    {
        switch (currentState)
        {
            case WizardState.Step1_SafetyBriefing:
                currentState = WizardState.Step2_EquipmentRules;
                RefreshUI();
                break;

            case WizardState.Step2_EquipmentRules:
                currentState = WizardState.Step3_SafetyQuiz;
                RefreshUI();
                break;

            case WizardState.Step3_SafetyQuiz:
                if (!quizPassed) return;
                currentState = WizardState.Step4_Completed;
                RefreshUI();
                break;

            case WizardState.Step4_Completed:
                if (wizardPanel != null) wizardPanel.SetActive(false);
                if (terminalPanel != null) terminalPanel.SetActive(true);
                Debug.Log("[Wizard] Перехід до робочого термінала АЗС.");
                break;
        }
    }

    private void PreviousStep()
    {
        if (currentState == WizardState.Step2_EquipmentRules)
            currentState = WizardState.Step1_SafetyBriefing;
        else if (currentState == WizardState.Step3_SafetyQuiz)
            currentState = WizardState.Step2_EquipmentRules;
        else if (currentState == WizardState.Step4_Completed)
            currentState = WizardState.Step3_SafetyQuiz;

        RefreshUI();
    }

    private void SetTexts(string title, string body)
    {
        if (stepTitleText != null) stepTitleText.text = title;
        if (contentText != null) contentText.text = body;
    }

    private void SetControls(bool showQuiz, bool canBack, bool canNext, string nextText)
    {
        if (quizOptionsRow != null) quizOptionsRow.SetActive(showQuiz);
        if (backButton != null) backButton.interactable = canBack;
        if (nextButton != null) nextButton.interactable = canNext;
        if (nextButtonLabel != null) nextButtonLabel.text = nextText;
    }

    private void SetOptionLabel(Button button, string text)
    {
        if (button == null) return;
        TMP_Text label = button.GetComponentInChildren<TMP_Text>();
        if (label != null) label.text = text;
    }
}