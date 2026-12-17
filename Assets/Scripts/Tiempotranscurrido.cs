using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Tiempotranscurrido : MonoBehaviour
{
    public TMP_Text textoBoton;

    void Update()
    {
        float tiempo = DatosPartida.tiempoFinal;

        int minutos = Mathf.FloorToInt(tiempo / 60f);
        int segundos = Mathf.FloorToInt(tiempo % 60f);

        textoBoton.text = string.Format("{0:00}:{1:00}", minutos, segundos);
    }
}
