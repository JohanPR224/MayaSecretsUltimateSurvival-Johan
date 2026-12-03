using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class WaveManager : MonoBehaviour
{
    [Header("Configuración de Oleadas")]
    [SerializeField] private int currentWave = 1;
    [Tooltip("Cantidad exacta de enemigos por oleada: Oleada 1 = 25, Oleada 2 = 35, Oleada 3 = 50")]
    [SerializeField] private int[] enemiesPerWave = new int[] { 25, 35, 50 };
    [SerializeField] private float countdownBetweenWaves = 3.5f;

    [Header("Efecto de Parpadeo de Oleada")]
    [SerializeField] private float blinkInterval = 0.25f;

    [Header("Referencias UI - Anuncio de Oleada")]
    [Tooltip("Arrastra aquí el panel contenedor completo con el marco de piedra (WaveAnnouncementPanel)")]
    [SerializeField] private GameObject waveAnnouncementPanel;
    [SerializeField] private TextMeshProUGUI waveAnnouncementText;

    [Header("Referencias UI - Contador del HUD")]
    [Tooltip("Arrastra aquí el panel contenedor del contador (WaveCounterPanel)")]
    [SerializeField] private GameObject waveCounterPanel;
    [SerializeField] private TextMeshProUGUI waveCounterHUDText;

    [Header("Fin de Nivel / Pantalla Final")]
    [Tooltip("Déjalo marcado en Nivel2 para mostrar la Pantalla Final al terminar todas las oleadas")]
    [SerializeField] private bool esNivelFinal = true;
    [SerializeField] private PantallaFinalManager pantallaFinalManager;
    [Tooltip("Opcional: déjalo vacío o desactivado si pasas directo al siguiente nivel")]
    [SerializeField] private GameObject nivelCompletadoPanel;
    [SerializeField] private bool pasarDirectoAlSiguienteNivel = true;
    [SerializeField] private float retrasoCambioNivel = 1.5f;
    [SerializeField] private string nombreSiguienteEscena = "Nivel2";
    [SerializeField] private string nombreMenuPrincipal = "PantallaInicio";

    private int totalEnemiesThisWave;
    private int defeatedEnemies = 0;
    private bool waveActive = false;
    private bool transicionandoNivel = false;
    private EnemySpawner spawner;

    public int CurrentWave => currentWave;

    void Start()
    {
        Time.timeScale = 1f;
        spawner = FindFirstObjectByType<EnemySpawner>();

        if (pantallaFinalManager == null)
        {
            pantallaFinalManager = FindFirstObjectByType<PantallaFinalManager>(FindObjectsInactive.Include);
        }

        if (waveAnnouncementPanel != null) waveAnnouncementPanel.SetActive(false);
        if (waveCounterPanel != null) waveCounterPanel.SetActive(false);
        if (nivelCompletadoPanel != null) nivelCompletadoPanel.SetActive(false);

        BlinkText cartelBienvenida = FindFirstObjectByType<BlinkText>();
        if (cartelBienvenida == null)
        {
            ComenzarPrimeraOleada();
        }
    }

    public void ComenzarPrimeraOleada()
    {
        StartCoroutine(RutinaIniciarOleada());
    }

    private IEnumerator RutinaIniciarOleada()
    {
        waveActive = false;

        if (waveCounterPanel != null) waveCounterPanel.SetActive(false);
        if (spawner != null) spawner.DetenerGeneracion();

        if (waveAnnouncementText != null && waveAnnouncementPanel != null)
        {
            waveAnnouncementText.text = $"OLEADA {currentWave}";
            waveAnnouncementPanel.SetActive(true);

            float tiempoTranscurrido = 0f;
            while (tiempoTranscurrido < countdownBetweenWaves)
            {
                waveAnnouncementPanel.SetActive(!waveAnnouncementPanel.activeSelf);
                yield return new WaitForSeconds(blinkInterval);
                tiempoTranscurrido += blinkInterval;
            }

            waveAnnouncementPanel.SetActive(false);
        }
        else
        {
            yield return new WaitForSeconds(countdownBetweenWaves);
        }

        int index = currentWave - 1;
        if (index < enemiesPerWave.Length)
        {
            totalEnemiesThisWave = enemiesPerWave[index];
        }

        defeatedEnemies = 0;
        waveActive = true;

        if (waveCounterPanel != null)
        {
            waveCounterPanel.SetActive(true);
            ActualizarHUDContador();
        }

        if (spawner != null)
        {
            spawner.IniciarOleadaDeEnemigos(totalEnemiesThisWave, currentWave);
        }
    }

    public void OnEnemyKilled()
    {
        if (PersistenciaProgresoNivel.Instancia != null)
        {
            PersistenciaProgresoNivel.Instancia.RegistrarEnemigoDerrotado();
        }

        if (!waveActive) return;

        defeatedEnemies++;
        ActualizarHUDContador();

        if (defeatedEnemies >= totalEnemiesThisWave)
        {
            waveActive = false;

            if (currentWave >= enemiesPerWave.Length)
            {
                MostrarVentanaVictoria();
            }
            else
            {
                currentWave++;
                StartCoroutine(RutinaIniciarOleada());
            }
        }
    }
    private void MostrarVentanaVictoria()
    {
        if (transicionandoNivel) return;
        transicionandoNivel = true;

        Debug.Log("¡Nivel Completado!");

        if (spawner != null) spawner.DetenerGeneracion();
        if (waveCounterPanel != null) waveCounterPanel.SetActive(false);

        if (PersistenciaProgresoNivel.Instancia != null)
        {
            PersistenciaProgresoNivel.Instancia.GuardarEstadoActual();
        }

        string escenaActual = SceneManager.GetActiveScene().name;
        bool esUltimaEscena = esNivelFinal
            || escenaActual.Contains("Nivel2")
            || string.IsNullOrEmpty(nombreSiguienteEscena)
            || escenaActual == nombreSiguienteEscena
            || !Application.CanStreamedLevelBeLoaded(nombreSiguienteEscena);

        if (esUltimaEscena)
        {
            if (pantallaFinalManager == null)
            {
                pantallaFinalManager = FindFirstObjectByType<PantallaFinalManager>(FindObjectsInactive.Include);
            }

            if (pantallaFinalManager != null)
            {
                pantallaFinalManager.gameObject.SetActive(true);
                pantallaFinalManager.MostrarPantallaFinal();
                return;
            }
            else
            {
                Debug.LogWarning("[WaveManager] Es nivel final, pero no se encontró PantallaFinalManager en la escena.");
            }
        }

        if (pasarDirectoAlSiguienteNivel)
        {
            StartCoroutine(CargarSiguienteEscenaDirecto());
            return;
        }

        if (nivelCompletadoPanel != null)
        {
            nivelCompletadoPanel.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    private IEnumerator CargarSiguienteEscenaDirecto()
    {
        if (retrasoCambioNivel > 0f)
        {
            yield return new WaitForSeconds(retrasoCambioNivel);
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreSiguienteEscena);
    }

    public void BotonSiguienteNivel()
    {
        if (PersistenciaProgresoNivel.Instancia != null)
        {
            PersistenciaProgresoNivel.Instancia.GuardarEstadoActual();
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreSiguienteEscena);
    }

    public void BotonRegresarMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreMenuPrincipal);
    }

    private void ActualizarHUDContador()
    {
        if (waveCounterHUDText != null)
        {
            int restantes = totalEnemiesThisWave - defeatedEnemies;
            waveCounterHUDText.text = $"OLEADA {currentWave}  |  RESTANTES: {restantes}";
        }
    }
}