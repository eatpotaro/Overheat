using NUnit.Framework;
using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    protected bool isMultipress;
    protected bool isPressed;
    public void Interact()
    {
        if(!isPressed || isMultipress)
        {
            Action();
        }
    }

    protected abstract void Action();
}
