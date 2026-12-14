using UnityEngine;

/// <summary>
/// ¡ES NECESARIO TENER UNA CÁMARA EN ESCENA O NO SE MODIFICA NADA!
/// </summary>
public class UI_Watermark : MonoBehaviour
{
    #region ATTRIBUTES

    [Header("Editable values")]

    [SerializeField]
    [Range(0, 1)]
    float _minPanelsAlpha = 0.05f;

    [SerializeField]
    [Range(0, 1)]
    float _maxPanelsAlpha = 0.2f;

    [Space(5)]

    [SerializeField]
    [Range(0.5f, 20)]
    float _transitionTime = 1;

    CanvasGroup[] _allCanvasPanels;

    float _currentPanelsAlpha;

    #endregion

    #region METHODS

    /// <summary>
    /// Buscamos todos los paneles que contenga el canvas para mantener una referencia sin
    /// necesidad de arrastrar en la escena de Unity    
    /// </summary>
    void OnEnable()
    {
        _allCanvasPanels = GetComponentsInChildren<CanvasGroup>();
    }

    /// <summary>
    /// Modificamos de forma constante el valor de transparencia de todos los paneles y sus hijos
    /// a través del CanvasGroup
    /// </summary>
    void Update()
    {
        _currentPanelsAlpha = Mathf.Clamp(Mathf.PingPong(Time.time * (1/_transitionTime), _maxPanelsAlpha), _minPanelsAlpha, _maxPanelsAlpha);

        for(int a = 0; a < _allCanvasPanels.Length; ++a)
        {
            _allCanvasPanels[a].alpha = _currentPanelsAlpha;
        }
    }

    #endregion
}
