using UnityEngine;
using UnityEngine.Events;

public class ClickActionHandler : MonoBehaviour, IInteractable
{
    public UnityEvent OnClickEvent;

    public void OnInteract()
    {
        OnClickEvent?.Invoke();
    }

}