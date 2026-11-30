using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public Transform[] parents;

    public void EnableMenu(int index)
    {
        for(int i = 0; i < parents.Length; i++)
        {
            if(i == index)
            {
                parents[i].gameObject.SetActive(true);
            }
            else
            {
                parents[i].gameObject.SetActive(false);
            }
        }
    }

    void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    void Update()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void LoadScene(int index)
    {
        SceneManager.LoadScene(index);
    }

    public void ExitApp()
    {
        Application.Quit();
    }
}
