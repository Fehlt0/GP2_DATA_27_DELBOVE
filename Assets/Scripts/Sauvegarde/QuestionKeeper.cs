using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class QuestionKeeper : MonoBehaviour
{
    private QuizManager _quizManagerRef;
    
    private string _FileName = "Questions.txt";
    private string _Path;

    private QuestionsSave _Save;

    private void Start()
    {
        _quizManagerRef = GetComponent<QuizManager>();
    }

    private void SaveQuestionTest()
    {
        if (_Save != null)
        {
            _Save.version++;
        }
        else
        {
            _Save = new QuestionsSave();

            _Save.version = 1;
            for (int i = 0; i < _quizManagerRef.listQuestion.Count; i++)
            {
                _Save.questionStats.Add(new QuestionStat());
                _Save.questionStats[i].questionData = _quizManagerRef.listQuestion[i];
            }
        }
    }

    private void SaveToJson()
    {
        string lJson = JsonUtility.ToJson(_Save, true);
        File.WriteAllText(_Path,lJson);
        Debug.Log("Save");
    }

    private QuestionsSave LoadSave()
    {
        if (!File.Exists(_Path))
        {
            SaveQuestionTest();
            return _Save;
        }

        try
        {
            string lJson = File.ReadAllText(_Path);
            QuestionsSave lSave = JsonUtility.FromJson<QuestionsSave>(lJson);

            return lSave;
        }
        catch (Exception e)
        {
            Debug.LogWarning("Save illisible, reset Save : " + e.Message);
            SaveQuestionTest();
            return _Save;
        }
    }
}

[Serializable]
public class QuestionStat
{
    public QuestionData questionData;
    public int nbSucces = 0;
    public int nbFailed = 0;
}


[Serializable]
public class QuestionsSave
{
    public int version;
    public List<QuestionStat> questionStats = new List<QuestionStat>();
}

