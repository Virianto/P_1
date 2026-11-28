using System.Collections;
using UnityEngine;


/// <summary>
/// Generar enemigos en tiempo y lugar aleatorios
/// Gestionar el ciclo de vida de los enemigos
/// </summary>
public class M_FlyingEnemies : MonoBehaviour
{
    #region ATTRIBUTES

    [SerializeField]
    GameObject flyingEnemyPrefab;

    [SerializeField]
    [Range(1, 100)]
    int maxEnemiesInScene = 50;

    [SerializeField]
    [Range(10, 1000)]
    float horizontalXRange = 500;

    [SerializeField]
    [Range(10, 500)]
    float verticalYRange = 250;

    [SerializeField]
    [Range(10, 1000)]
    float horizontalZRange = 500;

    public float minCreationFrequency = 1;
    public float maxCreationFrequency = 10;

    int currentEnemiesInScene = 0;

    B_FlyingEnemy enemy;

    #endregion





    #region METHODS

    /// <summary>
    /// Comenzar la corrutina al empezar el juego
    /// </summary>
    private void Start()
    {
        StartCoroutine(CreateFlyingEnemy());
    }

    /// <summary>
    /// Generar enemigos de manera continuada en el tiempo
    /// </summary>
    IEnumerator CreateFlyingEnemy()
    {
        Vector3 newRandomPosition = new Vector3(Random.Range(-horizontalXRange, horizontalXRange), Random.Range(-verticalYRange, verticalYRange), Random.Range(-horizontalZRange, horizontalZRange));

        if (currentEnemiesInScene < maxCreationFrequency)
        {
            GenerateNewFlyingEnemyPrefab(newRandomPosition);
        }

        yield return new WaitForSeconds(Random.Range(minCreationFrequency, maxCreationFrequency));

        StartCoroutine(CreateFlyingEnemy());
    }

    /// <summary>
    /// Crea un enemigo nuevo y lo inicializa
    /// </summary>
    /// <param name="newPosition"> Ubicación de origen para el nuevo enemigo </param>
    void GenerateNewFlyingEnemyPrefab(Vector3 newPosition)
    {
        // Generamos una instancia del prefab
        B_FlyingEnemy newFlyingEnemy = Instantiate(flyingEnemyPrefab).GetComponent<B_FlyingEnemy>();

        // Inicializamos el script del enemigo
        newFlyingEnemy.InitializeFlyingEnemy(this, newPosition);

        // Aumentamos el contador de enemigos
        currentEnemiesInScene += 1;
    }

    /// <summary>
    /// Ejecuta las funciones necesarias para "finiquitar" un enemigo
    /// </summary>
    /// <param name="endFlyingEnemy"> Enemigo que ha solicitado su fin </param>
    public void FinishFlyingEnemyLifeCycle(B_FlyingEnemy endFlyingEnemy)
    {
        // Destruimos el objeto
        Destroy(endFlyingEnemy.gameObject);

        // Reducimos el contador de enemigos
        currentEnemiesInScene -= 1;
    }

    #endregion
}