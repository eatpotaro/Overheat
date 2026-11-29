using UnityEngine;
using System.Collections.Generic;

public class DoorButton : Interactable
{
    public List<Transform> doors;
    public List<Vector3> endPositions;
    public float speed;
    private bool isOpen;


    void Start()
    {
        isMultipress = false;
    }
    void FixedUpdate()
    {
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
    }
}
