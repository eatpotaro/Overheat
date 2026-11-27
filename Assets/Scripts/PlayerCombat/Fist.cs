using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Fist : Weapon
{
    [Header("Deflection")]
    private InputAction punchAction;
    bool isDeflectActive = false;
    public float range;
    public float force;
    List<Projectile> hitProjectiles = new List<Projectile>();
    public Transform explosionPoint;

    void Start()
    {
        //assign punch action
        punchAction = InputSystem.actions.FindAction("Punch");
        punchAction.performed += CallPunch;

        base.Start();
    }

    new void Update()
    {        
        transform.forward = playerCam.forward;
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, Time.deltaTime * currentSpeed);

        
    }

    public override void Recoil(float force, float cooldown)
    {
        //move back a lil bit
        targetPosition = activePosition + (Vector3.forward * recoilForce);
        currentSpeed = recoilSpeed;

        //reset position after half cooldown time
        Invoke(nameof(ResetTargetPosition), cooldown / 3f);
    }

    public override void Primary()
    {
        //if cannot shoot, return
        if(!isReadyPrimary)
        {
            return;
        }
        
        isDeflectActive = true;
        
        Recoil(recoilForce, primaryCooldown);
        Invoke(nameof(EndDeflect), primaryCooldown / 3f);

        ExplosionToEnemy(explosionPoint.position, range, primaryDamage, force);
        
        //for timing and such
        base.Primary();
    }

    void CallPunch(InputAction.CallbackContext ctx)
    {
        Primary();
    }

    void EndDeflect()
    {
        isDeflectActive = false;
        hitProjectiles = new List<Projectile>();
    }
}
