// Файл: Assets/Scripts/QuizData.cs
using UnityEngine;
using System.Collections.Generic;

public static class QuizData
{
    public static List<Question> questions = new List<Question>();
    public static int currentQuestionIndex = 0;
    public static int score = 0;
    public static bool isQuizActive = false;

    private const string HighScoreKey = "VideoGameQuiz_HighScore";

    public static void InitQuestions()
    {
        questions.Clear();

        questions.Add(new Question("Как зовут главного героя серии игр The Legend of Zelda?", new string[] { "Зельда", "Линк", "Ганондорф", "Марио" }, 1));
        questions.Add(new Question("Какая компания создала консоль PlayStation?", new string[] { "Nintendo", "Sega", "Sony", "Microsoft" }, 2));
        questions.Add(new Question("В каком году вышла первая версия Minecraft (Alpha)?", new string[] { "2009", "2011", "2013", "2005" }, 0));
        questions.Add(new Question("Что нужно собирать в играх про Соника?", new string[] { "Яблоки", "Бананы", "Кольца", "Вишни" }, 2));
        questions.Add(new Question("Какая компания разработала Steam?", new string[] { "Valve", "Blizzard", "EA Games", "Ubisoft" }, 0));
        questions.Add(new Question("Как называется город Бэтмена?", new string[] { "Метрополис", "Готэм", "Стар-Сити", "Центральный город" }, 1));
        questions.Add(new Question("Первый полноценный 3D-платформер?", new string[] { "Super Mario 64", "Sonic Adventure", "Crash Bandicoot", "Tomb Raider" }, 0));
        questions.Add(new Question("Что означает аббревиатура RPG?", new string[] { "Real Player Game", "Role Playing Game", "Rapid Action Game", "Robot Prog. Game" }, 1));
        questions.Add(new Question("Из какой игры фраза 'Warriors, come out and play!'?", new string[] { "Doom", "The Warriors", "GTA", "Saints Row" }, 1));
        questions.Add(new Question("Цвет призрака Блинки в Pac-Man?", new string[] { "Синий", "Розовый", "Красный", "Оранжевый" }, 2));
    }

    public static void StartQuiz()
    {
        InitQuestions();
        currentQuestionIndex = 0;
        score = 0;
        isQuizActive = true;
    }

    public static bool CheckAnswer(int selectedIndex)
    {
        if (!isQuizActive || currentQuestionIndex >= questions.Count) return false;

        if (selectedIndex == questions[currentQuestionIndex].correctAnswerIndex)
        {
            score++;
        }

        currentQuestionIndex++;
        return currentQuestionIndex < questions.Count;
    }

    public static void SaveHighScore()
    {
        int currentHigh = PlayerPrefs.GetInt(HighScoreKey, 0);
        if (score > currentHigh)
        {
            PlayerPrefs.SetInt(HighScoreKey, score);
            PlayerPrefs.Save();
        }
    }

    public static int GetHighScore()
    {
        return PlayerPrefs.GetInt(HighScoreKey, 0);
    }

    public static void EndQuiz()
    {
        isQuizActive = false;
        SaveHighScore();
    }
}