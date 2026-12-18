using UnityEngine;
using UnityEngine.SceneManagement;

public class BOTON : MonoBehaviour
{
    // Escribe aquí el nombre exacto de la escena de tu juego
    [SerializeField] private string nombreEscenaJuego = "Juego";

    public void Jugar()
    {
        SceneManager.LoadScene(nombreEscenaJuego);
    }
}