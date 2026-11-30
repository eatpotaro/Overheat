using System.Diagnostics;
using NUnit.Framework.Constraints;
using Unity.VisualScripting;
using UnityEngine;

public class HitscanTracer : MonoBehaviour
{
    public float speed = 6f;
    public bool hitSomething;
    public Vector3 target;

    public static HitscanTracer isSound;

    void Start()
    {
        if(isSound == null)
        {
            isSound = this;
        }
        if(isSound == this)
        {
            AudioSource a;
            if(transform.TryGetComponent<AudioSource>(out a))
            {
                a.Play();
                Invoke(nameof(AllowSound), 0.2f);
            }
        }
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

    void AllowSound()
    {
        isSound = null;        
    }

    void Expire()
    {
        Destroy(gameObject);
    }
}
