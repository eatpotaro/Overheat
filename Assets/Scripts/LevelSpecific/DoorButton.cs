using UnityEngine;
using System.Collections.Generic;

public class DoorButton : Interactable
{
    public List<Transform> doors;
    public List<Vector3> endPositions;
    public float speed;
    private bool isOpen;
    public MeshRenderer rend;
    public Color target;
    public Color pressedColour;
    public Color normalColour;

    void Start()
    {
        isMultipress = false;
        rend = transform.GetComponent<MeshRenderer>();
    }
    void FixedUpdate()
    {
        rend.material.color = Color.Lerp(rend.material.color, target, 0.1f);

        if(!isOpen)
        {
            return;
        }

        for(int i = 0; i < doors.Count; i++)
        {
            doors[i].position = Vector3.Lerp(doors[i].position, endPositions[i], speed);
        }
    }
    protected override void Action()
    {
        isOpen = true;
        target = pressedColour;
    }
}
