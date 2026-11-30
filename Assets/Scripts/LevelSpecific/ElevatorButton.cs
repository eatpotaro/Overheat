using UnityEngine;

public class ElevatorButton : Interactable
{
   public  ElevatorController ec;

    void Start()
    {
        isMultipress = true;
    }
    protected override void Action()
    {
        ec.StartOrIncreaseSpeed();
    } 
}
