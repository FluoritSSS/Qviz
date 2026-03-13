using System;

[Serializable]
public class Question
{
    public string questionText;
    public string[] answers = new string[4];
    public int correctAnswerIndex;

    public Question(string text, string[] opts, int correctIdx)
    {
        questionText = text;
        answers = opts;
        correctAnswerIndex = correctIdx;
    }
}