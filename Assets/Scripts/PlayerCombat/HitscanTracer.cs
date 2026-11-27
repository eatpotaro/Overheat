using System.Diagnostics;
using NUnit.Framework.Constraints;
using UnityEngine;

public class HitscanTracer : MonoBehaviour
{
    public float speed = 6f;
    public bool hitSomething;
    public Vector3 target;

    void Start()
    {
        Invoke(nameof(Expire), 3f);
        transform.position = transform.position - transform.forward * speed;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(Vector3.Distance(target, transform.position) < speed && hitSomething)
        {
            transform.position = target;
            speed = 0;
        }
        else
        {
            transform.position += transform.forward * speed;
        }
    }

    void Expire()
    {
        Destroy(gameObject);
    }
}
