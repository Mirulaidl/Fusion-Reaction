
using UnityEngine;

public class DecaySelectionManager : MonoBehaviour
{
    [SerializeField] GameObject selectionMenu;

    [SerializeField] GameObject alphaDemo;
    [SerializeField] GameObject betaDemo;
    [SerializeField] GameObject gammaDemo;

    void OnEnable()
    {
        ShowSelection();
    }

    public void ShowSelection()
    {
        SetActiveDemo(null);

        if (selectionMenu != null)
            selectionMenu.SetActive(true);
    }

    public void SelectAlpha()
    {
        SetActiveDemo(alphaDemo);
    }

    public void SelectBeta()
    {
        SetActiveDemo(betaDemo);
    }

    public void SelectGamma()
    {
        SetActiveDemo(gammaDemo);
    }

    void SetActiveDemo(GameObject selected)
    {
        if (alphaDemo != null)
            alphaDemo.SetActive(alphaDemo == selected);

        if (betaDemo != null)
            betaDemo.SetActive(betaDemo == selected);

        if (gammaDemo != null)
            gammaDemo.SetActive(gammaDemo == selected);

        if (selectionMenu != null)
            selectionMenu.SetActive(selected == null);
    }
}
