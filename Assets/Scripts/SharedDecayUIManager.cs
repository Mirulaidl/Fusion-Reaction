
using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Playables;
using UnityEngine.Events;
using TMPro;

public class SharedDecayUIManager : MonoBehaviour
{
    public enum DecayType
    {
        Alpha = 0,
        Beta = 1,
        Gamma = 2
    }

    [Serializable]
    public class DecayDemo
    {
        public string title;
        public GameObject demoRoot;
        public PlayableDirector director;

        [TextArea(2, 5)]
        public string explanation;

        public AudioClip selectionAudio;
        public AudioClip animationAudio;

        [Header("Optional reset actions")]
        public UnityEvent onReset;

        [Header("Equation")]
        public string equation;
    }

    [Header("Decay Demonstrations")]
    [SerializeField] DecayDemo[] demos =
        new DecayDemo[3];

    [Header("Selection Buttons")]
    [SerializeField] Button alphaButton;
    [SerializeField] Button betaButton;
    [SerializeField] Button gammaButton;

    [Header("Shared Control Buttons")]
    [SerializeField] Button startButton;
    [SerializeField] Button restartButton;
    [SerializeField] Button backButton;

    [Header("UI Groups")]
    [SerializeField] GameObject selectionPanel;
    [SerializeField] GameObject sharedControls;
    [SerializeField] GameObject equationPanel;

    [Header("UI Text")]
    [SerializeField] TMP_Text topicText;
    [SerializeField] TMP_Text explanationText;
    [SerializeField] TMP_Text equationText;

    [Header("Audio")]
    [SerializeField] AudioSource audioSource;

    [Header("Settings")]
    [SerializeField] bool hideSelectionDuringDemo = true;

    int selectedIndex = -1;
    bool isPlaying;
    bool isComplete;

    void Start()
    {
        // Automatically connect all UI buttons.
        if (alphaButton != null)
            alphaButton.onClick.AddListener(SelectAlpha);

        if (betaButton != null)
            betaButton.onClick.AddListener(SelectBeta);

        if (gammaButton != null)
            gammaButton.onClick.AddListener(SelectGamma);

        if (startButton != null)
            startButton.onClick.AddListener(StartAnimation);

        if (restartButton != null)
            restartButton.onClick.AddListener(RestartAnimation);

        if (backButton != null)
            backButton.onClick.AddListener(BackToMenu);

        BackToMenu();
    }

    void Update()
    {
        if (!isPlaying || isComplete ||
            selectedIndex < 0)
            return;

        PlayableDirector director =
            demos[selectedIndex].director;

        if (director == null)
            return;

        // Works with Timeline Wrap Mode = Hold.
        if (director.duration > 0 &&
            !double.IsInfinity(director.duration) &&
            director.time >= director.duration - 0.03)
        {
            CompleteAnimation();
        }
    }

    public void SelectAlpha()
    {
        SelectDecay((int)DecayType.Alpha);
    }

    public void SelectBeta()
    {
        SelectDecay((int)DecayType.Beta);
    }

    public void SelectGamma()
    {
        SelectDecay((int)DecayType.Gamma);
    }

    void SelectDecay(int index)
    {
        if (index < 0 || index >= demos.Length)
            return;

        if (demos[index].demoRoot == null ||
            demos[index].director == null)
        {
            Debug.LogError(
                "Decay demo references missing at index " +
                index
            );
            return;
        }

        // Stop and reset the previous demo.
        StopCurrentDemo();

        selectedIndex = index;
        isPlaying = false;
        isComplete = false;

        // Activate only the selected demo.
        for (int i = 0; i < demos.Length; i++)
        {
            if (demos[i].demoRoot != null)
            {
                demos[i].demoRoot.SetActive(i == index);
            }
        }

        ResetSelectedTimeline();

        if (selectionPanel != null)
        {
            selectionPanel.SetActive(
                !hideSelectionDuringDemo
            );
        }

        if (sharedControls != null)
            sharedControls.SetActive(true);

        if (topicText != null)
            topicText.text = demos[index].title;

        if (equationPanel != null)
            equationPanel.SetActive(false);

        if (explanationText != null)
            explanationText.text = "";

        UpdateButtons();

        PlayAudio(demos[index].selectionAudio);

        Debug.Log(
            "Selected decay: " + demos[index].title
        );
    }

    public void StartAnimation()
    {
        if (selectedIndex < 0 || isPlaying)
            return;

        DecayDemo demo = demos[selectedIndex];

        if (demo.director == null)
            return;

        isPlaying = true;
        isComplete = false;

        if (equationPanel != null)
            equationPanel.SetActive(false);

        if (explanationText != null)
            explanationText.text = "";

        // Reset the sequence before playback.
        ResetSelectedTimeline();

        demo.director.extrapolationMode =
            DirectorWrapMode.Hold;

        demo.director.time = 0;
        demo.director.Play();

        PlayAudio(demo.animationAudio);

        UpdateButtons();
    }

    void CompleteAnimation()
    {
        if (isComplete || selectedIndex < 0)
            return;

        isPlaying = false;
        isComplete = true;

        DecayDemo demo = demos[selectedIndex];

        if (equationText != null)
        equationText.text = demo.equation;

        if (equationPanel != null)
            equationPanel.SetActive(true);

        if (explanationText != null)
            explanationText.text = demo.explanation;

        UpdateButtons();

        Debug.Log(
            demo.title + " Timeline Complete!"
        );
    }

    public void RestartAnimation()
    {
        if (selectedIndex < 0)
            return;

        StopCurrentDemo();

        isPlaying = false;
        isComplete = false;

        ResetSelectedTimeline();

        if (equationPanel != null)
            equationPanel.SetActive(false);

        if (explanationText != null)
            explanationText.text = "";

        UpdateButtons();

        // Restart immediately.
        StartAnimation();
    }

    public void BackToMenu()
    {
        StopCurrentDemo();

        selectedIndex = -1;
        isPlaying = false;
        isComplete = false;

        for (int i = 0; i < demos.Length; i++)
        {
            if (demos[i].demoRoot != null)
                demos[i].demoRoot.SetActive(false);
        }

        if (selectionPanel != null)
            selectionPanel.SetActive(true);

        if (sharedControls != null)
            sharedControls.SetActive(false);

        if (equationPanel != null)
            equationPanel.SetActive(false);

        if (topicText != null)
            topicText.text = "Radioactive Decay";

        if (explanationText != null)
            explanationText.text =
                "Select Alpha, Beta or Gamma.";

        UpdateButtons();
    }

    void StopCurrentDemo()
    {
        if (audioSource != null)
            audioSource.Stop();

        if (selectedIndex < 0 ||
            selectedIndex >= demos.Length)
            return;

        PlayableDirector director =
            demos[selectedIndex].director;

        if (director != null)
            director.Stop();
    }

    void ResetSelectedTimeline()
    {
        if (selectedIndex < 0 ||
            selectedIndex >= demos.Length)
            return;

        DecayDemo demo = demos[selectedIndex];

        if (demo.director != null)
        {
            demo.director.Stop();
            demo.director.time = 0;
            demo.director.Evaluate();
        }

        // Optional resets for scripts, trails, waves, etc.
        if (demo.onReset != null)
            demo.onReset.Invoke();
    }

    void UpdateButtons()
    {
        if (startButton != null)
        {
            startButton.gameObject.SetActive(
                selectedIndex >= 0 &&
                !isPlaying &&
                !isComplete
            );
        }

        if (restartButton != null)
        {
            restartButton.gameObject.SetActive(
                selectedIndex >= 0 &&
                (isPlaying || isComplete)
            );
        }

        if (backButton != null)
        {
            backButton.gameObject.SetActive(
                selectedIndex >= 0
            );
        }
    }

    void PlayAudio(AudioClip clip)
    {
        if (audioSource == null)
            return;

        audioSource.Stop();

        if (clip == null)
            return;

        audioSource.clip = clip;
        audioSource.Play();
    }

    void OnDestroy()
    {
        if (alphaButton != null)
            alphaButton.onClick.RemoveListener(SelectAlpha);

        if (betaButton != null)
            betaButton.onClick.RemoveListener(SelectBeta);

        if (gammaButton != null)
            gammaButton.onClick.RemoveListener(SelectGamma);

        if (startButton != null)
            startButton.onClick.RemoveListener(StartAnimation);

        if (restartButton != null)
            restartButton.onClick.RemoveListener(RestartAnimation);

        if (backButton != null)
            backButton.onClick.RemoveListener(BackToMenu);
    }
}
