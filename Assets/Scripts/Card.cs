using UnityEngine;
using UnityEngine.Events;

public class Card : MonoBehaviour
{
    [SerializeField] private UnityEvent onPressed;
    [SerializeField] private bool canDrag = true;
    public void Pressed()
    {
        onPressed.Invoke();
    }
    
    public bool CanDrag() => canDrag;
}
