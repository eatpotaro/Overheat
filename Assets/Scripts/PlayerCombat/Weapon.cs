using UnityEngine;

public class Weapon : MonoBehaviour
{
    [Header("Aim")]
    public Transform pivotPoint;
    public Vector3 lookAt;
    public Transform playerCam;

    [Header("Position")]
    private Vector3 targetPosition;
    public Vector3 activePosition;
    public Vector3 inactivePosition;
    private float returnSpeed = 6f;
    private float recoilSpeed = 15f;
    private float currentSpeed = 6f;

    [Header("Shooting")]
    public float primaryCooldown;
    public float secondaryCooldown;
    protected bool isReadyPrimary = true;
    protected bool isReadySecondary = true;
    public float recoilForce = 0.6f;
    public bool equipped;
    public Transform shotPoint;
    public LayerMask whatIsNotPlayer;

    [Header("Damage")]
    public EnemyManager enemyManager;
    public int primaryDamage;
    public int secondaryDamage;

    protected void Start()
    {
        targetPosition = inactivePosition;        
    }

    // Update is called once per frame
    protected void Update()
    {
        if(!equipped)
        {
            lookAt = transform.position + Vector3.down;    
        }

        transform.forward = Vector3.Lerp(transform.forward, (lookAt - transform.position).normalized, Time.deltaTime * 9f);
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, Time.deltaTime * currentSpeed);
    }

    public virtual void Primary()
    {
        if(!isReadyPrimary)
        {
            return;
        }

        isReadyPrimary = false;
        isReadySecondary = false;
        Invoke(nameof(ResetReadyShoot), primaryCooldown);
    }

    public virtual void Secondary()
    {
        if(!isReadyPrimary)
        {
            return;
        }

        isReadyPrimary = false;
        isReadySecondary = false;
        Invoke(nameof(ResetReadyShoot), secondaryCooldown);
    }

    public virtual void Recoil(float force, float cooldown)
    {
        //move back a lil bit
        targetPosition = activePosition - (Vector3.forward * Random.Range(0.8f, 1f) * recoilForce);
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
        isReadyPrimary = true;
        isReadySecondary = true;
    }
    public virtual void Equip()
    {
        equipped = true;
        targetPosition = activePosition;
    }

    public virtual void UnEquip()
    {
        equipped = false;
        targetPosition = inactivePosition;
    }
    public void CreateTracer(HitscanTracer tracer, RaycastHit hit, bool didHit)
    {
        //draw line between gun shoot point and hit
        HitscanTracer hitscanTracer = Instantiate(tracer, shotPoint.position, Quaternion.LookRotation(hit.point - shotPoint.position));
        hitscanTracer.target = hit.point;
        hitscanTracer.hitSomething = didHit;
    }
    public Projectile CreateProjectile(ProjectileParent p, Vector3 pos, Vector3 forward)
    {
        Projectile projectile = Instantiate(p, pos, Quaternion.identity).projectile;

        projectile.enemyManager = enemyManager;
        projectile.transform.rotation = Quaternion.LookRotation(forward, Vector3.up);

        return projectile;
    }
}
