using UnityEngine;
using UnityEngine.SceneManagement;

public class Music : MonoBehaviour
{
    public static Music instance;
    public AudioSource player;
    public AudioClip[] songs;
    public int[] songIndex = new int[6]{0, 0, 0, 1, 2, 3};
    public int current;
    public Transform mainCam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(instance == null)
        {
            instance = this;
        }

        Restart();
        SceneManager.sceneLoaded += Restart;
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        transform.position = mainCam.position;
    }

    void Awake()
    {
        if(instance != this && instance != null)
        {
            Destroy(gameObject);
        }
    }

    void Restart(Scene scene, LoadSceneMode mode)
    {
        Restart();
    }

    void Restart()
    {
        if(songIndex[SceneManager.GetActiveScene().buildIndex] != current)
        {
            if(player == null)
            {
                player = transform.GetComponent<AudioSource>();
            }
            player.clip = songs[songIndex[SceneManager.GetActiveScene().buildIndex]];
            player.time = 0;
            current = songIndex[SceneManager.GetActiveScene().buildIndex];
            player.Play();
        }

        mainCam = Camera.main.transform;
    }
}
