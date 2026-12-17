
using UnityEngine;

public class Audioboton : MonoBehaviour
{
    public static Audioboton Instancia;
    AudioSource click;
    private void Awake()
    {
        if (Instancia != null)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;
        click = GetComponent<AudioSource>();
        DontDestroyOnLoad(gameObject);
    }

    public void Reproducir(AudioClip clip)
    {
        click.PlayOneShot(clip);
    }

}
