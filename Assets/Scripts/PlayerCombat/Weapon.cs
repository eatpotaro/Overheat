using System.Net;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [Header("Aim")]
    public Transform pivotPoint;
    public Vector3 lookAt;

    [Header("Position")]
    private Vector3 targetPosition;
    public Vector3 activePosition;
    private float returnSpeed = 6f;
    private float recoilSpeed = 15f;
    private float currentSpeed = 6f;

    [Header("Shooting")]
    public float cooldown;
    private bool isReadyShoot = true;
    public float recoilForce;

    void Start()
    {
        targetPosition = activePosition;        
    }

    // Update is called once per frame
    void Update()
    {
        transform.forward = Vector3.Lerp(transform.forward, (lookAt - transform.position).normalized, Time.deltaTime * 9f);
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, Time.deltaTime * currentSpeed);
    }

    public virtual void Primary()
    {
        if(!isReadyShoot)
        {
            return;
        }

        isReadyShoot = false;
        Invoke(nameof(ResetReadyShoot), cooldown);

        Recoil();
    }

    public virtual void Secondary()
    {
        Recoil();
    }

    public virtual void Recoil()
    {
        //move back a lil bit
        targetPosition = activePosition - (Vector3.forward * Random.Range(0.3f, 0.6f) * recoilForce);
        currentSpeed = recoilSpeed;

        //reset position after half cooldown time
        Invoke(nameof(ResetTargetPosition), cooldown / 3f);
    }

    public void ResetTargetPosition()
    {
        targetPosition = activePosition;
        currentSpeed = returnSpeed;
    }

    public void ResetReadyShoot()
    {
        isReadyShoot = true;
    }
    public virtual void Equip()
    {
        targetPosition = activePosition;
    }
}
