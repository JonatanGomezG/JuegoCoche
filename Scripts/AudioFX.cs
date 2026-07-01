using UnityEngine;

public class AudioFX : MonoBehaviour
{
    public AudioClip[] fxs;
    AudioSource audioS;
    //0 choque     1 music game
        void Start()
    {
        audioS = GetComponent<AudioSource>();
    }
    public void FXSonidoChoque()
    {
        audioS.clip = fxs[0];
        audioS.Play();
    }
    public void FXMusic()
    {
        audioS.clip = fxs[1];
        audioS.Play();
    }
}
