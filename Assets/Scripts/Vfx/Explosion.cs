using UnityEngine;

public class Explosion : MonoBehaviour
{
    public static Explosion isSound;
    void AllowSound()
    {
        isSound = null;        
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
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
        
    }
}
