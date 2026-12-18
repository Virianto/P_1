using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class CreditosScroll : MonoBehaviour
{
    [SerializeField] private float velocidad = 40f;
    [SerializeField] private float alturaFinal = 2600f;
    [SerializeField] private string escenaSiguiente = "";

    private RectTransform rect;

    void Start()
    {
        rect = GetComponent<RectTransform>();
    }

    void Update()
    {
        // Mover el texto hacia arriba
        rect.anchoredPosition += Vector2.up * velocidad * Time.deltaTime;

        // Saltar la intro con cualquier tecla o clic
        if (SePulsoAlgo())
            Terminar();

        // Al llegar al final, terminar
        if (rect.anchoredPosition.y >= alturaFinal)
            Terminar();
    }

    bool SePulsoAlgo()
    {
#if ENABLE_INPUT_SYSTEM
        return (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
            || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);
#else
        return Input.anyKeyDown;
#endif
    }

    void Terminar()
    {
        if (!string.IsNullOrEmpty(escenaSiguiente))
            SceneManager.LoadScene(escenaSiguiente);
        else
            enabled = false; // sin escena configurada, solo se detiene
    }
}