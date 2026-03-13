using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class QuizView : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Text questionText;
    [SerializeField] private TextMeshProUGUI questionTextTMP;
    [SerializeField] private Text progressText;
    [SerializeField] private TextMeshProUGUI progressTextTMP;
    [SerializeField] private Button[] answerButtons;
    [SerializeField] private TextMeshProUGUI[] answerTextsTMP;

    void OnEnable()
    {
        UpdateUI();
    }

    void UpdateUI()
    {
        if (!QuizData.isQuizActive || QuizData.currentQuestionIndex >= QuizData.questions.Count)
        {
            SceneManager.LoadScene("ResultScene");
            return;
        }

        Question q = QuizData.questions[QuizData.currentQuestionIndex];

        // Обновляем вопрос (поддержка обоих типов текста)
        if (questionText != null)
            questionText.text = q.questionText;
        if (questionTextTMP != null)
            questionTextTMP.text = q.questionText;

        // Обновляем прогресс
        string progress = $"Вопрос {QuizData.currentQuestionIndex + 1} из {QuizData.questions.Count}";
        if (progressText != null)
            progressText.text = progress;
        if (progressTextTMP != null)
            progressTextTMP.text = progress;

        // Обновляем кнопки ответов
        for (int i = 0; i < 4; i++)
        {
            if (i < answerButtons.Length && answerButtons[i] != null)
            {
                // Пробуем найти TextMeshProUGUI
                TextMeshProUGUI tmpText = answerButtons[i].GetComponentInChildren<TextMeshProUGUI>();
                if (tmpText != null)
                {
                    tmpText.text = q.answers[i];
                    Debug.Log($"Кнопка {i}: {q.answers[i]}");
                }

                // Пробуем найти обычный Text
                Text uiText = answerButtons[i].GetComponentInChildren<Text>();
                if (uiText != null)
                {
                    uiText.text = q.answers[i];
                    Debug.Log($"Кнопка {i}: {q.answers[i]}");
                }

                // Настраиваем клик
                var btn = answerButtons[i];
                int index = i;
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() => OnAnswerSelected(index));
            }
        }
    }

    void OnAnswerSelected(int index)
    {
        Debug.Log($"Выбран ответ {index}");
        bool hasMore = QuizData.CheckAnswer(index);
        if (hasMore)
        {
            UpdateUI();
        }
        else
        {
            QuizData.EndQuiz();
            SceneManager.LoadScene("ResultScene");
        }
    }
}