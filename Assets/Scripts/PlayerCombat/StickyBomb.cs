using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class StickyBomb : Projectile
{
    [Header("Movement")]
    public float speed = 3f;
    [Header("Sticking")]
    private bool isStuck = false;
    private Transform stuckTransform;
    private Vector3 offsetPos;
    private Vector3 offsetRot;
    public Transform parent;
    [Header("Explode")]
    public float fuseLength = 1.5f;
    public float range = 4f;
    public float explodeForce = 800f;
    public Transform explosionVFX;

    void Start()
    {
        //expire after fuze runs out
        Invoke(nameof(Expire), fuseLength);
    }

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

    public void EarlyDetonate()
    {
        Expire();
    }

    protected override void Expire()
    {
        ExplosionToEnemy(transform.position, range, damage, explodeForce);
        ExplosionToPlayer(transform.position, range * 1.5f, damage, explodeForce * 1.5f, true);

        Instantiate(explosionVFX, transform.position, Quaternion.identity);

        Destroy(parent.gameObject);
    }
}
