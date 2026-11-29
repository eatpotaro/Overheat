using UnityEngine;

public class EndingButton : Interactable
{
    protected override void Action()
    {
        GameMan.instance.FinishMap();
    } 
}
