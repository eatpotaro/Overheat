using UnityEngine;

public class SlimeEnemy : Enemy
{
    private bool attacking;
    public bool awake;
    public float attackrate;
    public float jumpForce;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = 100;
    
        base.Start();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //calculate direction and target position
        Vector3 target = enemyManager.player.transform.position;
        Vector3 direction = Vector3.Scale((target - transform.position).normalized, new Vector3(1f, 0f, 1f));

        //if not looking at the player then return;
        if(Vector3.Angle(Vector3.Scale(-transform.up, new Vector3(1f, 0f, 1f)).normalized, direction.normalized) > 60f)
        {
            return;
        }

        //send a ray from enemy to player. if not the player, then just chose random directoin;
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

    void Wakup()
    {
        awake = true;

        Invoke(nameof(Attack), attackrate * Random.Range(1f, 2f));
    }

    void OnCollisionEnter(Collision collision)
    {
        if(attacking && collision.gameObject == enemyManager.player.gameObject)
        {
            //deal damage
            enemyManager.playerHeat.Damage(damage);
        }  

        CancelInvoke(nameof(Attack));
        Invoke(nameof(Attack), attackrate * Random.Range(1f, 2f));
        
        attacking = false;
    }

    void Attack()
    {
        if(!awake)
        {
            return;
        }

        attacking = true;

        //calculate direction and target position
        Vector3 target = enemyManager.player.transform.position;
        Vector3 direction = Vector3.Scale((target - transform.position).normalized, new Vector3(1f, 0f, 1f));

        //send a ray from enemy to player. if not the player, then just chose random directoin;
        RaycastHit hit;
        if(Physics.Raycast(transform.position, direction, out hit))
        {
            if(hit.transform.gameObject != enemyManager.player.gameObject)
            {
                direction = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.right;
            }
        }
        
        //add force up and forward;
        rb.transform.Rotate(0f, 0f, Vector3.Angle(Vector3.Scale(-transform.up, new Vector3(1f, 0f, 1f)).normalized, direction.normalized));
        rb.AddForce(direction * jumpForce + Vector3.up * Random.Range(jumpForce / 2, jumpForce), ForceMode.Impulse);
    }
}
