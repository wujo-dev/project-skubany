using UnityEngine;

public class UIController : MonoBehaviour
{
    [SerializeField] private PartsBankUI partsBankUI;
    [SerializeField] private FiltersControllerUI filtersUI;
    
    public void OnStateChanged(IState state)
    {
        if (state is AddObjectState)
            partsBankUI.ShowUI();
        else
        {
            filtersUI.ToggleVisibility(false);
            partsBankUI.HideUI();
        }
    }
}
