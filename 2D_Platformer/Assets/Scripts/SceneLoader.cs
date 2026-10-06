using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public string m_SceneToLoad;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //Loads the new scene
    //If a player clicks the play button, the game will load the Level scene.
    public void LoadScene()
    {
            SceneManager.LoadScene(m_SceneToLoad);
    }
}
