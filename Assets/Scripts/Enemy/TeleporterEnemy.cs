using UnityEngine;
using System.Collections.Generic;
using System.Diagnostics;

public class TeleporterEnemy : Enemy
{
    public bool awake;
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
        if(awake)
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
        if(!awake)
        {
            Wakup();
        }
    }

    void Movement()
    {        
        //send a ray from enemy to player. if not the player, then dont move
        RaycastHit hit;
        if(Physics.Raycast(transform.position, direction, out hit, 1000f, notEnemy))
        {
            if(hit.transform.gameObject != enemyManager.player.gameObject)
            {
                rb.linearVelocity = Vector3.zero;
                return;
            }
        }

        //if far away, move to player
        if(Vector3.Distance(target, transform.position) > 20f)
        {
            rb.linearVelocity = direction * speed;
        }
        else if(canTeleport)
        {
            Teleport();
        }

        //look at player
        transform.right = direction;
    }
    void Teleport()
    {
        //spawn teleport vfx
        Instantiate(teleportVFX, transform.position, Quaternion.identity);

        //telport if too close
        Vector3 newpos = transform.position + new Vector3(Random.Range(-10f, 10f), Random.Range(-10f, 10f), Random.Range(-10f, 10f));
        Vector3 newDirec = (target - newpos).normalized;

        RaycastHit hit;
        RaycastHit hit2;

        //if looking at player
        if(Physics.Raycast(transform.position, direction, out hit2, 1000f, notEnemy))
        {
            //prevent teleporting into the floor
            //send ray from hit point to self
            if(Physics.Raycast(newpos, newDirec, out hit , 1000f, notEnemy))
            {
                //if doesnt hit player dont teleport
                if(hit.transform.gameObject != enemyManager.player.gameObject)
                {
                    rb.linearVelocity = Vector3.zero;
                    newpos = transform.position;
                    return;
                }
            }            
            if(Physics.Raycast(hit.point, -newDirec, out hit , 1000f))
            {
                //if doesnt hit self dont teleport
                if(hit.transform.gameObject != gameObject)
                {
                    rb.linearVelocity = Vector3.zero;
                    newpos = transform.position;
                    return;
                }
            }

            if(hit2.transform.gameObject != enemyManager.player.gameObject)
            {
                rb.linearVelocity = Vector3.zero;
                newpos = transform.position;
            }
            else
            {
                transform.position = newpos;
                canTeleport = false;
                Invoke(nameof(ResetTeleport), 2f);
            }
        }
    }
    void Wakup()
    {
        awake = true;

        Invoke(nameof(Attack), attackrate * Random.Range(1f, 2f));
    }

    void Attack()
    {
        if(!awake)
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
