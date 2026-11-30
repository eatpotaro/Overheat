using TMPro;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    public bool isTutorial = false;
    public TMP_Text text;
    public int currentText;
    public string[] texts;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(!isTutorial)
        {
            text.alpha = 0f;
        }        
    }

    void OnCollisionEnter(Collision collision)
    {
        int res;

        if(int.TryParse(collision.gameObject.name, out res))
        {
            text.text = texts[res];
        }       
    }
}
