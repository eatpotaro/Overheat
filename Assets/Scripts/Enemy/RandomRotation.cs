using UnityEngine;

public class RandomRotation : MonoBehaviour
{
    public Vector3 rotationSpeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rotationSpeed = new Vector3(Random.Range(0.25f, 4f), Random.Range(0.25f, 4f), Random.Range(0.25f, 4f));
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.Rotate(rotationSpeed);
    }
}
