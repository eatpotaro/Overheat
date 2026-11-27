using UnityEngine;

public class ScrollMaterial : MonoBehaviour
{
    float offset = 0;
    public MeshRenderer rend;

    // Update is called once per frame
    void FixedUpdate()
    {
        offset += 0.2f;
        rend.material.SetTextureOffset("_MainTex", Vector2.one * offset);
    }
}
