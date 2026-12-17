using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class EnemigoSonido : MonoBehaviour
{
    public AudioClip sonidoAlerta;
    AudioSource audioSource;
    bool jugadorDetectado = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void AlDetectarJugador()
    {
        if (jugadorDetectado) return;
        jugadorDetectado = true;
        audioSource.PlayOneShot(sonidoAlerta);
    }

    public void AlPerderJugador()
    {
        jugadorDetectado = false;
    }
}
