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
    List<Interactable> interacted = new List<Interactable>();
    public Transform explosionPoint;
    public Transform deflectionPoint;

    void Start()
    {
        //assign punch action
        punchAction = InputSystem.actions.FindAction("Punch");
        punchAction.performed += CallPunch;
    }

    void OnDisable()
    {
        punchAction.performed -= CallPunch;        
    }

    new void Update()
    {        
        if(Time.timeScale == 0)
        {
            return;
        }

        transform.forward = playerCam.forward;
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, Time.deltaTime * currentSpeed);

        if(isDeflectActive)
        {
            Collider[] colliders = Physics.OverlapBox(deflectionPoint.position, Vector3.one * range, playerCam.rotation);
            foreach(Collider c in colliders)
            {
                Projectile p;
                if(c.TryGetComponent<Projectile>(out p))
                {
                    if(hitProjectiles.Contains(p))
                    {
                        continue;
                    }

                    hitProjectiles.Add(p);
                    p.Deflect();
                }

                Interactable i;
                if(c.TryGetComponent<Interactable>(out i))
                {
                    if(interacted.Contains(i))
                    {
                        continue;
                    }

                    interacted.Add(i);
                    i.Interact();
                }
            }
        }
    }

    public override void Recoil(float force, float cooldown)
    {
        //move back a lil bit
        targetPosition = activePosition + (pivotPoint.localRotation * Vector3.forward * recoilForce);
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

        ExplosionToEnemy(explosionPoint.position, range, primaryDamage * 2, force);
        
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
        interacted = new List<Interactable>();
    }
}
