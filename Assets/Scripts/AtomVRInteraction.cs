
using UnityEngine;
using TMPro;

public class AtomVRInteraction : MonoBehaviour
{
    [Header("Atom Information")]
    [SerializeField] string atomName = "Atomic Structure";

    [TextArea(3, 6)]
    [SerializeField] string atomDescription =
        "An atom is the basic unit of matter. " +
        "It contains protons, neutrons and electrons.";

    [Header("Information UI")]
    [SerializeField] GameObject infoPanel;
    [SerializeField] TMP_Text titleText;
    [SerializeField] TMP_Text descriptionText;

    [Header("VR Camera")]
    [SerializeField] Transform vrCamera;
    [SerializeField] bool facePlayer = true;

    private bool isHeld;

    void Start()
    {
        isHeld = false;

        if (infoPanel != null)
            infoPanel.SetActive(false);

        UpdateInformation();
    }

    void LateUpdate()
    {
        // Keep the information facing the player.
        if (!isHeld || !facePlayer ||
            infoPanel == null || vrCamera == null)
            return;

        Transform panelTransform = infoPanel.transform;

        Vector3 direction =
            panelTransform.position - vrCamera.position;

        if (direction.sqrMagnitude > 0.001f)
        {
            panelTransform.rotation =
                Quaternion.LookRotation(direction, Vector3.up);
        }
    }

    // Called when the VR player grabs the atom.
    public void OnGrab()
    {
        isHeld = true;

        UpdateInformation();

        if (infoPanel != null)
            infoPanel.SetActive(true);

        Debug.Log("Atom grabbed.");
    }

    // Called when the VR player releases the atom.
    public void OnRelease()
    {
        isHeld = false;

        if (infoPanel != null)
            infoPanel.SetActive(false);

        Debug.Log("Atom released.");
    }

    void UpdateInformation()
    {
        if (titleText != null)
            titleText.text = atomName;

        if (descriptionText != null)
            descriptionText.text = atomDescription;
    }
}
