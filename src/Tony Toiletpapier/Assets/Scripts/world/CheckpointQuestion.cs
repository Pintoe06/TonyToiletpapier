using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CheckpointQuestion : MonoBehaviour
{

    CheckPoint checkPoint;

    [SerializeField] private GameObject QuestionScreen;
    [SerializeField] private TMPro.TextMeshProUGUI questionText;
    [SerializeField] private UnityEngine.UI.Button answerButton1;
    [SerializeField] private UnityEngine.UI.Button answerButton2;
    [SerializeField] private TMPro.TextMeshProUGUI answerText1;
    [SerializeField] private TMPro.TextMeshProUGUI answerText2;

    private QuestionList questionList;
    private Question currentQuestion;
    private static bool QuestionDisplayed = false;
    void Start()
    {
        QuestionScreen.SetActive(false);
        LoadJSONQuestions();
    }


    void Update()
    {
        GiveQuestion();
    }

    private void GiveQuestion()
    {
        if (CheckPoint.GiveQuestion == true && !QuestionDisplayed)
        {
            QuestionScreen.SetActive(true);
            ShowRandomQuestion();
            QuestionDisplayed = true;
        }
    }

    private void LoadJSONQuestions()
    {
        TextAsset jsonfile = Resources.Load<TextAsset>("quizQuestions/Questions");
        string json = jsonfile.text;
        questionList = JsonUtility.FromJson<QuestionList>(json);
    }

    private void ShowRandomQuestion()
    {
        int randomQuestion = Random.Range(0, questionList.questions.Count);
        currentQuestion = questionList.questions[randomQuestion];

        questionText.text = currentQuestion.question;

        //make sure the correct answer isnt always first
        List<Option> shuffledAnswers = new List<Option>(currentQuestion.answers);
        for (int i = 0; i < shuffledAnswers.Count; i++)
        {
            Option temp = shuffledAnswers[i];
            int rand = Random.Range(i, shuffledAnswers.Count);
            shuffledAnswers[i] = shuffledAnswers[rand];
            shuffledAnswers[rand] = temp;
        }

        //set text for the answer buttons
        answerText1.text = shuffledAnswers[0].text;
        answerText2.text = shuffledAnswers[1].text;

        //Remove existing listeners
        answerButton1.onClick.RemoveAllListeners();
        answerButton2.onClick.RemoveAllListeners();

        //add correct listeners
        answerButton1.onClick.AddListener(() => HandleAnswer(shuffledAnswers[0].isCorrect));
        answerButton2.onClick.AddListener(() => HandleAnswer(shuffledAnswers[1].isCorrect));
    }

        private void HandleAnswer(bool isCorrect)
        {
            if (isCorrect)
            {
                Debug.Log("Correct!");
                CheckPoint.pointActive = true;
                QuestionScreen.SetActive(false);
            }
            else
            {
                Debug.Log("Incorrect.");
                QuestionScreen.SetActive(false);
            }

            CheckPoint.GiveQuestion = false;
        }


    [System.Serializable]
    public class Option
    {
        public string text;
        public bool isCorrect;
    }

    [System.Serializable]
    public class Question
    {
        public int id;
        public string question;
        public List<Option> answers;
    }

    [System.Serializable]
    public class QuestionList
    {
        public List<Question> questions;
    }
}