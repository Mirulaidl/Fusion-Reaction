
using UnityEngine;
using UnityEngine.Playables;

public class DecayTimelineController : MonoBehaviour
{
    [Header("Timeline")]
    [SerializeField] PlayableDirector director;

    [Header("UI")]
    [SerializeField] GameObject startButton;
    [SerializeField] GameObject restartButton;
    [SerializeField] GameObject equationPanel;
    [SerializeField] GameObject explanationPanel;

    [Header("Navigation Buttons")]
    [SerializeField] GameObject betaButton;
    [SerializeField] GameObject gammaButton;
    [SerializeField] GameObject backButton;

    [Header("Decay Selection Manager")]
    [SerializeField] DecaySelectionManager selectionManager;

    [Header("Disable Grabbing During Animation")]
    [SerializeField] Behaviour[] interactionsToDisable;

    bool isPlaying;
    bool isComplete;

    void OnEnable()
    {
        if (director != null)
            director.extrapolationMode = DirectorWrapMode.Hold;

        ResetDemo();
    }

    void Update()
    {
        if (!isPlaying || isComplete || director == null)
            return;

        // Detect when the Timeline reaches the end.
        if (director.duration > 0 &&
            director.time >= director.duration - 0.03)
        {
            CompleteAnimation();
        }
    }

    public void StartAnimation()
    {
        if (director == null)
        {
            Debug.LogWarning("Playable Director missing!");
            return;
        }

        isPlaying = true;
        isComplete = false;

        HideResults();
        HideNavigation();

        if (startButton != null)
            startButton.SetActive(false);

        if (restartButton != null)
            restartButton.SetActive(false);

        SetInteractionsEnabled(false);

        director.time = 0;
        director.Play();
    }

    void CompleteAnimation()
    {
        if (isComplete)
            return;

        isPlaying = false;
        isComplete = true;

        SetInteractionsEnabled(true);

        ShowResults();
        ShowNavigation();

        if (restartButton != null)
            restartButton.SetActive(true);

        Debug.Log("Decay animation completed!");
    }

    public void RestartAnimation()
    {
        ResetDemo();
        StartAnimation();
    }

    public void ResetDemo()
    {
        isPlaying = false;
        isComplete = false;

        if (director != null)
        {
            director.Stop();
            director.time = 0;
            director.Evaluate();
        }

        HideResults();
        HideNavigation();

        if (startButton != null)
            startButton.SetActive(true);

        if (restartButton != null)
            restartButton.SetActive(false);

        SetInteractionsEnabled(true);
    }

    void HideResults()
    {
        if (equationPanel != null)
            equationPanel.SetActive(false);

        if (explanationPanel != null)
            explanationPanel.SetActive(false);
    }

    void ShowResults()
    {
        if (equationPanel != null)
            equationPanel.SetActive(true);

        if (explanationPanel != null)
            explanationPanel.SetActive(true);
    }

    void HideNavigation()
    {
        if (betaButton != null)
            betaButton.SetActive(false);

        if (gammaButton != null)
            gammaButton.SetActive(false);

        if (backButton != null)
            backButton.SetActive(false);
    }

    void ShowNavigation()
    {
        if (betaButton != null)
            betaButton.SetActive(true);

        if (gammaButton != null)
            gammaButton.SetActive(true);

        if (backButton != null)
            backButton.SetActive(true);
    }

    void SetInteractionsEnabled(bool enabled)
    {
        if (interactionsToDisable == null)
            return;

        foreach (Behaviour interaction in interactionsToDisable)
        {
            if (interaction != null)
                interaction.enabled = enabled;
        }
    }

    public void GoToBeta()
    {
        if (selectionManager != null)
            selectionManager.SelectBeta();
    }

    public void GoToGamma()
    {
        if (selectionManager != null)
            selectionManager.SelectGamma();
    }

    public void BackToMenu()
    {
        if (selectionManager != null)
            selectionManager.ShowSelection();
    }

    void OnDisable()
    {
        isPlaying = false;
        isComplete = false;

        if (director != null)
            director.Stop();

        SetInteractionsEnabled(true);
    }
}
