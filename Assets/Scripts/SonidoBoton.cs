using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class SonidoBoton : MonoBehaviour
{
    public AudioClip clip;

    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() =>

        {
            Debug.Log("Botón pulsado");
            if (Audioboton.Instancia == null)
            {
                Debug.LogError("No hay ManagerSonido en la escena");
                return;
            }
            if (clip == null)
            {
                Debug.LogError("Falta el clip en el botón");
                return;
            }

            Audioboton.Instancia.Reproducir(clip);

        });


    }
}
