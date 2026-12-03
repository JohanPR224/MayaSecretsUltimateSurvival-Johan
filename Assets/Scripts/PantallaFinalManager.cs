using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class PantallaFinalManager : MonoBehaviour
{
    [Header("Panel y Fondo")]
    [SerializeField] private GameObject panelFinal;
    [SerializeField] private Image imagenFondo;

    [Header("Textos de Estadísticas (Izquierda)")]
    [SerializeField] private TextMeshProUGUI textoTitulo;
    [SerializeField] private TextMeshProUGUI textoEnemigos;
    [SerializeField] private TextMeshProUGUI textoNivel;
    [SerializeField] private TextMeshProUGUI textoVida;
    [SerializeField] private TextMeshProUGUI textoTiempo;
    [SerializeField] private TextMeshProUGUI textoEtiquetaTotal;

    [Header("Textos de Puntajes (Derecha)")]
    [SerializeField] private TextMeshProUGUI textoPuntaje1; // Enemigos
    [SerializeField] private TextMeshProUGUI textoPuntaje2; // Nivel
    [SerializeField] private TextMeshProUGUI textoPuntaje3; // Vida
    [SerializeField] private TextMeshProUGUI textoPuntaje4; // Tiempo
    [SerializeField] private TextMeshProUGUI textoPuntajeTotal;

    [Header("Botones de Acción")]
    [SerializeField] private Button botonReintentar;
    [SerializeField] private Button botonSalir;

    [Header("Configuración de Escenas")]
    [SerializeField] private string escenaReintentar = "Nivel1";
    [SerializeField] private string escenaMenuPrincipal = "MainMenu";
    [SerializeField] private bool cerrarAplicacionEnSalir = false;

    private void Awake()
    {
        if (panelFinal != null)
        {
            panelFinal.SetActive(false);
        }

        if (botonReintentar != null)
        {
            botonReintentar.onClick.RemoveAllListeners();
            botonReintentar.onClick.AddListener(ReintentarPartida);
        }

        if (botonSalir != null)
        {
            botonSalir.onClick.RemoveAllListeners();
            botonSalir.onClick.AddListener(SalirDelJuego);
        }
    }

    public void MostrarPantallaFinal()
    {
        int enemigos = 0;
        float tiempoSegundos = 0f;
        float vidaActual = 0f;
        int nivel = 1;

        if (PersistenciaProgresoNivel.Instancia != null)
        {
            PersistenciaProgresoNivel.Instancia.GuardarEstadoActual();
            enemigos = PersistenciaProgresoNivel.Instancia.enemigosDerrotadosTotal;
            tiempoSegundos = PersistenciaProgresoNivel.Instancia.tiempoTranscurridoTotal;
            vidaActual = Mathf.Max(0f, PersistenciaProgresoNivel.Instancia.vidaActualGuardada);
            nivel = Mathf.Max(1, PersistenciaProgresoNivel.Instancia.nivelGuardado);
        }
        else
        {
            var ph = FindFirstObjectByType<PlayerHealth>();
            var pc = FindFirstObjectByType<PlayerController>();
            if (ph != null) vidaActual = ph.GetCurrentHealth();
            else if (pc != null) vidaActual = pc.GetCurrentHealth();

            var expMgr = FindFirstObjectByType<ExperienceManager>();
            var expSys = FindFirstObjectByType<ExperienceSystem>();
            if (expMgr != null) nivel = expMgr.GetNivelActual();
            else if (expSys != null) nivel = expSys.currentLevel;
        }

        int puntosEnemigos = enemigos * 100;
        int puntosNivel = nivel * 250;
        int puntosVida = Mathf.RoundToInt(vidaActual * 10f);
        int bonoTiempo = Mathf.Max(0, Mathf.RoundToInt(3000f - (tiempoSegundos * 5f)));
        int totalPuntos = puntosEnemigos + puntosNivel + puntosVida + bonoTiempo;

        if (PersistenciaProgresoNivel.Instancia != null)
        {
            PersistenciaProgresoNivel.Instancia.puntuacionFinal = totalPuntos;
        }

        int minutos = Mathf.FloorToInt(tiempoSegundos / 60f);
        int segundos = Mathf.FloorToInt(tiempoSegundos % 60f);
        string tiempoFormateado = $"{minutos:00}:{segundos:00}";

        if (textoTitulo != null)
            textoTitulo.text = "¡MISIÓN CUMPLIDA!";

        if (textoEnemigos != null)
            textoEnemigos.text = $"ENEMIGOS DERROTADOS ({enemigos})";

        if (textoNivel != null)
            textoNivel.text = $"NIVEL ALCANZADO ({nivel})";

        if (textoVida != null)
            textoVida.text = $"VIDA RESTANTE ({Mathf.RoundToInt(vidaActual)})";

        if (textoTiempo != null)
            textoTiempo.text = $"TIEMPO TOTAL ({tiempoFormateado})";

        if (textoEtiquetaTotal != null)
            textoEtiquetaTotal.text = "PUNTUACIÓN TOTAL";

        if (textoPuntaje1 != null)
            textoPuntaje1.text = $"+{puntosEnemigos:N0}";

        if (textoPuntaje2 != null)
            textoPuntaje2.text = $"+{puntosNivel:N0}";

        if (textoPuntaje3 != null)
            textoPuntaje3.text = $"+{puntosVida:N0}";

        if (textoPuntaje4 != null)
            textoPuntaje4.text = $"+{bonoTiempo:N0}";

        if (textoPuntajeTotal != null)
            textoPuntajeTotal.text = $"{totalPuntos:N0}";

        if (panelFinal != null)
        {
            panelFinal.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    public void ReintentarPartida()
    {
        Time.timeScale = 1f;

        if (PersistenciaProgresoNivel.Instancia != null)
        {
            PersistenciaProgresoNivel.Instancia.ReiniciarEstadisticasPartida();
        }

        SceneManager.LoadScene(escenaReintentar);
    }

    public void SalirDelJuego()
    {
        Time.timeScale = 1f;

        if (PersistenciaProgresoNivel.Instancia != null)
        {
            PersistenciaProgresoNivel.Instancia.ReiniciarEstadisticasPartida();
        }

        if (cerrarAplicacionEnSalir)
        {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }
        else if (!string.IsNullOrEmpty(escenaMenuPrincipal))
        {
            SceneManager.LoadScene(escenaMenuPrincipal);
        }
    }
}