using Unity.Mathematics;
using UnityEngine;

public class StickyBomb : Projectile
{
    public float speed = 3f;
    private bool isStuck = false;
    private Transform stuckTransform;
    private Vector3 offsetPos;
    private Vector3 offsetRot;
    public Transform parent;

    void FixedUpdate()
    {
        if(stuckTransform == null)
        {
            if(isStuck)
            {
                Unstick();
            }
        }

        if(!isStuck)
        {
            //check if hit something
            RaycastHit hit;
            if(Physics.Raycast(transform.position, transform.forward, out hit, speed * 2, whatIsNotPlayer))
            {
                //set stuck to true, stop emiiting trails
                isStuck = true;

                //calculate offsets so bomb sticks to hit object
                stuckTransform = hit.transform;
                offsetPos = hit.point - stuckTransform.position; 
                offsetRot = transform.eulerAngles-stuckTransform.eulerAngles;
                transform.localEulerAngles = offsetRot;
                transform.localPosition = offsetPos;

                //move in the same frame so no jank
                parent.position = stuckTransform.position;
                parent.rotation = stuckTransform.rotation;
            }
            else
            {
                //move forward
                transform.position += transform.forward * speed;
            }

            return;
        }       

        parent.position = stuckTransform.position;
        parent.rotation = stuckTransform.rotation;
    }
    
    void Unstick()
    {
        transform.forward = Vector3.down;   
        isStuck = false;
    }
}
