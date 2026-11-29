using UnityEngine;
using System.Collections.Generic;

public class Weapon : MonoBehaviour
{
    [Header("Aim")]
    public Transform pivotPoint;
    public Vector3 lookAt;
    public Transform playerCam;

    [Header("Position")]
    protected Vector3 targetPosition;
    public Vector3 activePosition;
    public Vector3 inactivePosition;
    public float returnSpeed = 6f;
    public float recoilSpeed = 15f;
    protected float currentSpeed = 6f;

    [Header("Shooting")]
    public float primaryCooldown;
    public float secondaryCooldown;
    protected bool isReadyPrimary = true;
    protected bool isReadySecondary = true;
    public float recoilForce = 0.6f;
    public bool equipped;
    public Transform shotPoint;
    public LayerMask whatIsNotPlayer;
    public LayerMask whatIsEnemy;

    [Header("Damage")]
    public EnemyManager enemyManager;
    public int primaryDamage;
    public int secondaryDamage;

    [Header("Heat")]
    public PlayerHeat heat;

    protected void Start()
    {
        targetPosition = inactivePosition;        
    }

    // Update is called once per frame
    protected void Update()
    {
        if(Time.timeScale == 0)
        {
            return;
        }

        if(!equipped)
        {
            lookAt = transform.position + Vector3.down;    
        }

        transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.LookRotation((lookAt - transform.position).normalized, playerCam.up), Time.deltaTime * 9f);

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

        heat.Damage(10f);

        isReadyPrimary = false;
        isReadySecondary = false;
        Invoke(nameof(ResetReadyShoot), secondaryCooldown);
    }

    public virtual void Recoil(float force, float cooldown)
    {
        //move back a lil bit
        targetPosition = activePosition - (pivotPoint.localRotation * Vector3.forward * recoilForce);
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
    public void ExplosionToPlayer(Vector3 position, float range, int damage, float force, bool friendly)
    {
        Rigidbody rb = enemyManager.player;
        rb.AddExplosionForce(force, position, range, 1f);
    }

    public void ExplosionToEnemy(Vector3 position, float range, int damage, float force)
    {
        if(!Physics.CheckSphere(position, range, whatIsEnemy))
        {
            return;
        }

        List<Enemy> enemiesInBlastList = new List<Enemy>(); 
        List<float> distancesList = new List<float>();
        
        for(int i = 0; i < enemyManager.EnemyObjects.Count; i++)
        {
            float dist = Vector3.Distance(enemyManager.EnemyValues[i].transform.position, position);
            if(dist < range)
            {
                enemiesInBlastList.Add(enemyManager.EnemyValues[i]);
                distancesList.Add(dist);
            }
        }

        Enemy[] enemiesInBlast = enemiesInBlastList.ToArray();
        float[] distances = distancesList.ToArray();

        for(int i = 0; i < enemiesInBlast.Length; i++)
        {
            enemiesInBlast[i].rb.AddExplosionForce(force, position, range, 0.5f);
            enemiesInBlast[i].Damage( (int) (Mathf.Max( (float)damage / Mathf.Max(distances[i], 1f), 0f ) ) );
        }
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
