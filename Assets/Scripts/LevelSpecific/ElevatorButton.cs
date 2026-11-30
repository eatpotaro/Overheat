using UnityEngine;

public class ElevatorButton : Interactable
{
   public  ElevatorController ec;
public MeshRenderer rend;
    public Color target;
    public Color pressedColour;
    public Color normalColour;



    void Start()
    {
        isMultipress = true;
        rend = transform.GetComponent<MeshRenderer>();
    }
    protected override void Action()
    {
        ec.StartOrIncreaseSpeed();
        target = pressedColour;
        Invoke(nameof(ResetLight), 0.4f);
    } 
    void FixedUpdate()
    {
        rend.material.color = Color.Lerp(rend.material.color, target, 0.1f);
    }
    void ResetLight()
    {
        target = normalColour;
    }
}
