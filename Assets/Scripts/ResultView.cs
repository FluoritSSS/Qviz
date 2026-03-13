using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class ResultView : MonoBehaviour
{
    [Header("UI Elements - Legacy Text")]
    [SerializeField] private Text scoreText;
    [SerializeField] private Text messageText;
    [SerializeField] private Text recordText;

    [Header("UI Elements - TextMeshPro")]
    [SerializeField] private TextMeshProUGUI scoreTextTMP;
    [SerializeField] private TextMeshProUGUI messageTextTMP;
    [SerializeField] private TextMeshProUGUI recordTextTMP;

    void OnEnable()
    {
        Debug.Log("ResultView.OnEnable вызван");

        int score = QuizData.score;
        int total = QuizData.questions.Count;
        int highScore = QuizData.GetHighScore();

        Debug.Log($"Счет: {score}, Всего: {total}, Рекорд: {highScore}");

        string scoreMessage = $"Вы набрали: {score} из {total}";
        string recordMessage = $"Лучший результат: {highScore}";

        // Определяем сообщение в зависимости от результата
        float percentage = total > 0 ? (float)score / total : 0;
        string resultMessage = "";

        if (percentage == 1.0f)
            resultMessage = "Невероятно! Вы настоящая Легенда!";
        else if (percentage >= 0.7f)
            resultMessage = "Отличный результат!";
        else if (percentage >= 0.4f)
            resultMessage = "Неплохо, но можно лучше.";
        else
            resultMessage = "Стоит почитать историю игр еще раз!";

        Debug.Log($"Сообщение: {resultMessage}");

        // Обновляем Legacy Text
        if (scoreText != null)
        {
            scoreText.text = scoreMessage;
            Debug.Log("scoreText обновлен");
        }
        if (messageText != null)
        {
            messageText.text = resultMessage;
            Debug.Log("messageText обновлен");
        }
        if (recordText != null)
        {
            recordText.text = recordMessage;
            Debug.Log("recordText обновлен");
        }

        // Обновляем TextMeshPro
        if (scoreTextTMP != null)
        {
            scoreTextTMP.text = scoreMessage;
            Debug.Log("scoreTextTMP обновлен");
        }
        if (messageTextTMP != null)
        {
            messageTextTMP.text = resultMessage;
            Debug.Log("messageTextTMP обновлен");
        }
        if (recordTextTMP != null)
        {
            recordTextTMP.text = recordMessage;
            Debug.Log("recordTextTMP обновлен");
        }
    }

    public void OnRetryClick()
    {
        Debug.Log("OnRetryClick нажат");
        QuizData.StartQuiz();
        SceneManager.LoadScene("QuizScene");
    }

    public void OnMenuClick()
    {
        Debug.Log("OnMenuClick нажат");
        SceneManager.LoadScene("MainMenu");
    }
}