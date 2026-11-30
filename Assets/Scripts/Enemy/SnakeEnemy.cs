using UnityEngine;

public class SnakeEnemy : Enemy
{
    public SnakeEnemy head;
    public SnakeEnemy tail;
    public bool isHead = false;
    public float speed;
    private bool attacking = false;
    public float attackrate;
    public float attackForce;
    public float dist = 1f;

    void Start()
    {
        if(head == null)
        {
            isHead = true;
        }
    }

    void FixedUpdate()
    {
        if(head == null && !isHead)
        {
            isHead = true;
        }

        if(head == null && tail == null)
        {
            Kill();
        }

        if(!isHead)
        {
            attacking = true;

            Vector3 headTarget = head.transform.position;
            Vector3 headDirection = (headTarget - transform.position).normalized;

            transform.position = headTarget - headDirection * dist;
            return;
        }

        Vector3 target = enemyManager.player.transform.position;
        Vector3 direction = (target - transform.position).normalized;

        transform.forward = direction;

        //move to player
        rb.AddForce(direction * speed);

        //if not looking at the player then return;
        if(Vector3.Angle(Vector3.Scale(transform.forward, new Vector3(1f, 0f, 1f)).normalized, direction.normalized) > 60f && !isAwake)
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
        if(!isAwake)
        {
            Wakup();
        }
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

        attacking = true;

        //calculate direction and target position
        Vector3 target = enemyManager.player.transform.position;
        Vector3 direction = (target - transform.position).normalized;

        //send a ray from enemy to player. if not the player, then return;
        RaycastHit hit;
        if(Physics.Raycast(transform.position, direction, out hit, 1000f, notEnemy))
        {
            if(hit.transform.gameObject != enemyManager.player.gameObject)
            {
                return;
            }
        }
        
        //add force forward;
        rb.AddForce(direction * attackForce, ForceMode.Impulse);

        Invoke(nameof(Attack), attackrate * Random.Range(1f,2f));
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
}
