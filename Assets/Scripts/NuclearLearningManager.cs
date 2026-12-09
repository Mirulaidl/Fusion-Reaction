
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NuclearLearningManager : MonoBehaviour
{
    [System.Serializable]
    public class LearningStage
    {
        public string topicName;

        [TextArea(3, 6)]
        public string description;

        public GameObject stageObject;
        public AudioClip introAudio;
        public bool requireCompletion;
    }

    [Header("Learning Stages")]
    [SerializeField]
    LearningStage[] stages;

    [Header("Shared UI")]
    [SerializeField] TMP_Text topicText;
    [SerializeField] TMP_Text descriptionText;
    [SerializeField] Button nextButton;

    [Header("Narration")]
    [SerializeField] AudioSource narrationSource;

    [Header("Progress")]
    [SerializeField] int startingStage = 0;

    int currentStage;
    bool stageCompleted;

    void Start()
    {
        if (stages == null || stages.Length == 0)
        {
            Debug.LogError("No learning stages assigned.");
            return;
        }

        if (nextButton != null)
            nextButton.onClick.AddListener(NextStage);

        ShowStage(Mathf.Clamp(
            startingStage, 0, stages.Length - 1
        ));
    }

    public void ShowStage(int index)
    {
        if (stages == null ||
            index < 0 || index >= stages.Length)
            return;

        if (narrationSource != null)
            narrationSource.Stop();

        for (int i = 0; i < stages.Length; i++)
        {
            if (stages[i].stageObject != null)
                stages[i].stageObject.SetActive(i == index);
        }

        currentStage = index;
        stageCompleted = false;

        LearningStage stage = stages[index];

        if (topicText != null)
            topicText.text = stage.topicName;

        if (descriptionText != null)
            descriptionText.text = stage.description;

        UpdateNextButton();

        if (narrationSource != null &&
            stage.introAudio != null)
        {
            narrationSource.clip = stage.introAudio;
            narrationSource.Play();
        }
    }

    public void CompleteCurrentStage()
    {
        stageCompleted = true;
        UpdateNextButton();
    }

    void UpdateNextButton()
    {
        if (nextButton == null)
            return;

        bool isLastStage =
            currentStage >= stages.Length - 1;

        bool canAdvance =
            !stages[currentStage].requireCompletion ||
            stageCompleted;

        nextButton.gameObject.SetActive(
            !isLastStage && canAdvance
        );
    }

    public void NextStage()
    {
        if (stages == null ||
            currentStage >= stages.Length - 1)
            return;

        if (stages[currentStage].requireCompletion &&
            !stageCompleted)
            return;

        ShowStage(currentStage + 1);
    }

    void OnDestroy()
    {
        if (nextButton != null)
            nextButton.onClick.RemoveListener(NextStage);
    }
}
