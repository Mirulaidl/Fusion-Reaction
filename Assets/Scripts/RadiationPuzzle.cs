
using UnityEngine;

using TMPro;

public class RadiationPuzzle : MonoBehaviour
{
    [Header("Shield Slots - Left to Right")]
    [SerializeField] UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor[] slots =
        new UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor[3];

    [Header("Radiation Line Renderers")]
    [SerializeField] LineRenderer alphaBeam;
    [SerializeField] LineRenderer betaBeam;
    [SerializeField] LineRenderer gammaBeam;

    [Header("Radiation Start Points")]
    [SerializeField] Transform alphaStart;
    [SerializeField] Transform betaStart;
    [SerializeField] Transform gammaStart;

    [Header("Radiation End Points")]
    [SerializeField] Transform alphaEnd;
    [SerializeField] Transform betaEnd;
    [SerializeField] Transform gammaEnd;

    [Header("Radiation Appearance")]
    [SerializeField] float stopOffset = 0.05f;
    [SerializeField] float gammaWaveHeight = 0.03f;
    [SerializeField] int gammaWaveCycles = 12;

    [Header("Feedback UI")]
    [SerializeField] GameObject feedbackPanel;
    [SerializeField] TMP_Text feedbackText;
    [SerializeField] NuclearLearningManager learningManager;

    ShieldBlock[] currentBlocks = new ShieldBlock[3];

    void Start()
    {
        if (feedbackPanel != null)
            feedbackPanel.SetActive(false);

        RefreshPuzzle();
    }

    void Update()
    {
        // Detect changes to XR socket contents.
        bool changed = false;

        for (int i = 0; i < 3; i++)
        {
            ShieldBlock block = GetBlockInSlot(i);

            if (currentBlocks[i] != block)
            {
                currentBlocks[i] = block;
                changed = true;
            }
        }

        if (changed)
            RefreshPuzzle();
    }

    ShieldBlock GetBlockInSlot(int index)
    {
        if (slots[index] == null ||
            !slots[index].hasSelection)
            return null;

        var selected =
            slots[index].interactablesSelected;

        if (selected.Count == 0)
            return null;

        return selected[0].transform
            .GetComponentInParent<ShieldBlock>();
    }

    void RefreshPuzzle()
    {
        UpdateRadiation();
        CheckArrangement();
    }

    bool BlocksRadiation(
        ShieldType shield,
        int radiation)
    {
        // 0 = Alpha
        // 1 = Beta
        // 2 = Gamma

        if (radiation == 0)
            return true;

        if (radiation == 1)
        {
            return shield == ShieldType.Aluminium ||
                   shield == ShieldType.Lead;
        }

        return shield == ShieldType.Lead;
    }

    int GetFirstBlockingSlot(int radiation)
    {
        for (int i = 0; i < 3; i++)
        {
            ShieldBlock block = currentBlocks[i];

            if (block != null &&
                BlocksRadiation(
                    block.shieldType, radiation))
            {
                return i;
            }
        }

        return -1;
    }

    void UpdateRadiation()
    {
        DrawBeam(
            alphaBeam,
            alphaStart,
            alphaEnd,
            GetFirstBlockingSlot(0),
            false
        );

        DrawBeam(
            betaBeam,
            betaStart,
            betaEnd,
            GetFirstBlockingSlot(1),
            false
        );

        DrawBeam(
            gammaBeam,
            gammaStart,
            gammaEnd,
            GetFirstBlockingSlot(2),
            true
        );
    }

    void DrawBeam(
        LineRenderer line,
        Transform start,
        Transform end,
        int blockingSlot,
        bool wavy)
    {
        if (line == null ||
            start == null ||
            end == null)
            return;

        Vector3 startPos = start.position;
        Vector3 endPos = end.position;

        Vector3 direction = endPos - startPos;
        float totalDistance = direction.magnitude;

        if (totalDistance < 0.001f)
            return;

        Vector3 forward = direction.normalized;

        if (blockingSlot >= 0 &&
            slots[blockingSlot] != null)
        {
            // Project the shielding slot onto the beam.
            Vector3 slotPosition =
                slots[blockingSlot].transform.position;

            float distance = Vector3.Dot(
                slotPosition - startPos,
                forward
            );

            distance = Mathf.Clamp(
                distance - stopOffset,
                0f,
                totalDistance
            );

            endPos = startPos + forward * distance;
        }

        line.useWorldSpace = true;

        if (!wavy)
        {
            line.positionCount = 2;
            line.SetPosition(0, startPos);
            line.SetPosition(1, endPos);
            return;
        }

        // Represent gamma as a wave.
        int points = 80;
        line.positionCount = points;

        Vector3 beamVector = endPos - startPos;

        Vector3 sideways = Vector3.Cross(
            forward,
            Vector3.up
        );

        if (sideways.sqrMagnitude < 0.001f)
        {
            sideways = Vector3.Cross(
                forward,
                Vector3.right
            );
        }

        sideways.Normalize();

        for (int i = 0; i < points; i++)
        {
            float t = (float)i / (points - 1);

            float wave = Mathf.Sin(
                t * Mathf.PI * 2f * gammaWaveCycles
            );

            // Fade amplitude at beam endpoints.
            float envelope = Mathf.Sin(Mathf.PI * t);

            Vector3 position =
                startPos +
                beamVector * t +
                sideways * wave *
                gammaWaveHeight * envelope;

            line.SetPosition(i, position);
        }
    }

    void CheckArrangement()
    {
        bool anyPlaced = false;
        bool allPlaced = true;
        bool incorrect = false;

        ShieldType[] correctOrder =
        {
            ShieldType.Paper,
            ShieldType.Aluminium,
            ShieldType.Lead
        };

        for (int i = 0; i < 3; i++)
        {
            ShieldBlock block = currentBlocks[i];

            if (block == null)
            {
                allPlaced = false;
                continue;
            }

            anyPlaced = true;

            if (block.shieldType != correctOrder[i])
                incorrect = true;
        }

        if (!anyPlaced)
        {
            ShowFeedback("", Color.white, false);
            return;
        }

        if (incorrect)
        {
            ShowFeedback(
                "INCORRECT ARRANGEMENT!\n" +
                "Try placing the shields again.",
                Color.red,
                true
            );
            return;
        }

        if (allPlaced)
        {
            if (learningManager != null)
                learningManager.CompleteCurrentStage();
                
            ShowFeedback(
                "EXPERIMENT COMPLETE!\n" +
                "All three radiation types are shielded.",
                Color.green,
                true
            );
            return;
        }

        ShowFeedback(
            "GOOD! Keep placing the shields.",
            Color.cyan,
            true
        );
    }

    void ShowFeedback(
        string message,
        Color color,
        bool visible)
    {
        if (feedbackPanel != null)
            feedbackPanel.SetActive(visible);

        if (feedbackText != null)
        {
            feedbackText.text = message;
            feedbackText.color = color;
        }
    }
}
