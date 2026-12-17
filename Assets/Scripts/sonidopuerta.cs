using UnityEngine;
using UnityEngine.Audio;

[RequireComponent(typeof(AudioSource))]
public class sonidopuerta : MonoBehaviour
{
    public AudioClip sonidoAbrir;
    AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlaySonido()
    {
        audioSource.PlayOneShot(sonidoAbrir);
    }
}
