using UnityEngine;

public class Splatter : MonoBehaviour
{
    
    public static Splatter isSound;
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
