using TMPro;
using UnityEngine;

public class ElevatorController : MonoBehaviour
{
    private Vector3 targetPosition;
    public Vector3 endPosition;
    bool moving = true;
    public float speed;
    public float speedIncrease;
    public float baseSpeed;
    public float maxSpeed;
    public Rigidbody rb;
    void Start()
    {
        moving = false;
        targetPosition = endPosition;
    }

    void Update()
    {
        if(Time.timeScale == 0)
        {
            return;
        }

        if(!moving)
        {
            return;
        }

        if(rb.position.y < endPosition.y)
        {
            moving = false;
            transform.position = targetPosition;
            return;
        }

        rb.MovePosition(rb.position + (Vector3.down * speed * Time.deltaTime));
        speed = Mathf.Lerp(speed, baseSpeed, 0.4f * Time.deltaTime);
    }

    public void StartOrIncreaseSpeed()
    {
        if(speed >= maxSpeed)
        {   
            return;       
        }
        
        if(!moving)
        {
            speed = baseSpeed;  
        }
        else
        {
            speed += speedIncrease;
        }

        moving = true;

    }
}
