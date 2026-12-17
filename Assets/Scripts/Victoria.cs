
using UnityEngine;
using UnityEngine.SceneManagement;

public class Victoria : MonoBehaviour
{
    public string SceneWin = "WIN";
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        {
            DatosPartida.tiempoFinal = Time.timeSinceLevelLoad;
            SceneManager.LoadScene("WIN");
        }
    }
}

