using UnityEngine;
using System.Collections.Generic;

public class TeleporterEnemy : Enemy
{
    public float attackrate;
    public float speed;
    public ProjectileParent projectile;
    private Vector3 target;
    private Vector3 direction;
    private bool canTeleport;
    public Transform teleportVFX;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = 150;
        canTeleport = true;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //if awake, do movement
        if(isAwake)
        {
            Movement();
        }

        //calculate direction and target position
        target = enemyManager.player.transform.position;

        //get direction to player
        direction = (target - transform.position).normalized;

        //if not looking at the player then return;
        if(Vector3.Angle(Vector3.Scale(transform.right, new Vector3(1f, 1f, 1f)).normalized, direction.normalized) > 60f)
        {
            return;
        }

        //send a ray from enemy to player. if not the player, then return
        RaycastHit hit;
        if(Physics.Raycast(transform.position, direction, out hit, 1000f, notEnemy))
        {
            if(hit.transform.gameObject != enemyManager.player.gameObject)
            {
                return;
            }
        }

        //in line of sight and looking at, so start attacking
        if(!isAwake)
        {
            Wakup();
        }
    }

    void Movement()
    {     
        //if far away, move to player
        if(Vector3.Distance(target, transform.position) < 10f)
        {
            rb.AddForce(direction * speed);
        }
        else if(canTeleport)
        {
            //calculate direction and target position
            target = enemyManager.player.transform.position;
            Teleport();
        }

        //look at player
        transform.right = direction;
    }
    void Teleport()
    {

        //telport if too close
        Vector3 newpos = target + new Vector3(Random.Range(-10f, 10f), Random.Range(-10f, 10f), Random.Range(-10f, 10f));
        Vector3 newDirec = (target - newpos).normalized;
        Debug.DrawLine(newpos, newpos + Vector3.up, Color.red, 0.0001f);
        Debug.DrawLine(newpos, newpos + newDirec, Color.blue, 0.0001f);

        RaycastHit hit;
        //prevent teleporting into the floor
        //send ray from new point to target
        if(Physics.Raycast(newpos, newDirec, out hit, 1000f))
        {
            if(hit.transform.gameObject != enemyManager.player.gameObject)
            {
                return;
            }
        }
        else
        {
            return;
        }

        RaycastHit hit2;
        //prevent teleporting into the floor
        //send ray from new point to target
        if(Physics.Raycast(hit.point, -newDirec, out hit2, hit.distance))
        {
            return;
        }

        for(float i = 0; i <= 10; i++)
        {
            //spawn teleport vfx
            Instantiate(teleportVFX, Vector3.Lerp(transform.position, newpos, i/10), Quaternion.identity);            
        }
            
        transform.position = newpos;
        canTeleport = false;
        Invoke(nameof(ResetTeleport), 2f);
    }
    protected override void Wakup(bool angry = false)
    {
        base.Wakup();

        Invoke(nameof(Attack), attackrate * (angry ? 0 : Random.Range(1f, 2f)));
    }

    void Attack()
    {
        if(!isAwake)
        {
            return;
        }

        //look at player
        transform.right = direction;    

        Projectile p = CreateProjectile(projectile, transform.position + transform.right, direction.normalized);
        p.Create(damage, new List<string>());
        p.transform.forward = transform.right;


        Invoke(nameof(Attack), attackrate * Random.Range(1f, 2f));
    }

    void ResetTeleport()
    {
        canTeleport = true;
    }
}
