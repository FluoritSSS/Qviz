using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuView : MonoBehaviour
{
    public void OnStartClick()
    {
        QuizData.StartQuiz();
        SceneManager.LoadScene("QuizScene");
    }

    public void OnRecordsClick()
    {
        int record = QuizData.GetHighScore();
        Debug.Log($"Лучший результат: {record} из {QuizData.questions.Count}");
        // Можно вывести в UI текст, если есть поле Text
        // recordText.text = "Рекорд: " + record;
        UnityEngine.UI.Text txtRecord = FindObjectOfType<UnityEngine.UI.Text>(); // Пример поиска, лучше назначить явно
        if (txtRecord != null && txtRecord.name == "RecordText")
            txtRecord.text = "Рекорд: " + record;
    }

    public void OnExitClick()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}