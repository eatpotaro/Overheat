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

                offsetRot = parent.eulerAngles - stuckTransform.eulerAngles;
                parent.rotation = Quaternion.Euler(stuckTransform.rotation.eulerAngles + offsetRot);

                offsetPos = hit.point - stuckTransform.position; 
                parent.position = stuckTransform.position;
                transform.localPosition = offsetPos;
            }
            else
            {
                //move forward
                transform.position += transform.forward * speed;
            }

            return;
        }       

        parent.position = stuckTransform.position;
        parent.rotation = Quaternion.Euler(stuckTransform.rotation.eulerAngles + offsetRot);
    }
    
    void Unstick()
    {
        transform.forward = Vector3.down;   
        isStuck = false;
    }
}
