using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Botones : MonoBehaviour
{


    public void MOLA()
    {
        SceneManager.LoadScene("SampleScene");
    }



    public void ExitGame()
    {
        Application.Quit();
    }

    public void Menu()
    {
        SceneManager.LoadScene("pantalla principal");
    }
}
