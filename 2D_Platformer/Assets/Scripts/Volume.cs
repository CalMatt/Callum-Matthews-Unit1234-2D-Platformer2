using UnityEngine;

public class Volume : MonoBehaviour
{
    static float volume = 1.0f;

    public AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(audioSource != null)
        {
            audioSource.volume = volume;
        }
    }

    public void SetVolume(float NewVolume)
    {
        //changes volume
        volume = NewVolume;
        Debug.Log(volume);
    }
}
