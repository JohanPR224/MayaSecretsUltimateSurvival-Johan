using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class PauseManager : MonoBehaviour
{
    [Header("Paneles de Pausa")]
    [SerializeField] private GameObject panelPausaPrincipal;
    [SerializeField] private GameObject panelControlesPausa;
    [SerializeField] private GameObject panelAudioPausa;

    [Header("Botones Principales de Pausa")]
    [SerializeField] private Button botonReanudar;
    [SerializeField] private Button botonReintentar;
    [SerializeField] private Button botonMenuPrincipal;
    [SerializeField] private Button botonAbrirControles;
    [SerializeField] private Button botonAbrirAudio;

    [Header("Botones Volver de Subpaneles")]
    [SerializeField] private Button botonVolverDesdeControles;
    [SerializeField] private Button botonVolverDesdeAudio;

    [Header("Textos de Teclas en Panel de Pausa")]
    [SerializeField] private TMP_Text txtArribaPausa;
    [SerializeField] private TMP_Text txtAbajoPausa;
    [SerializeField] private TMP_Text txtIzquierdaPausa;
    [SerializeField] private TMP_Text txtDerechaPausa;
    [SerializeField] private TMP_Text txtAtacarPausa;
    [SerializeField] private TMP_Text txtInteractuarPausa;
    [SerializeField] private TMP_Text txtDashPausa;

    [Header("Configuración de Escenas")]
    [SerializeField] private string escenaReintentar = "Nivel1";
    [SerializeField] private string escenaMenuPrincipal = "MainMenu";

    [Header("Bloqueo Opcional si Hay Otra Ventana Abierta")]
    [SerializeField] private GameObject pantallaFinalPanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject levelUpPanel;

    private bool estaPausado = false;
    private bool enSubpanel = false;

    private void Awake()
    {
        OcultarTodo();

        if (botonReanudar != null)
        {
            botonReanudar.onClick.RemoveAllListeners();
            botonReanudar.onClick.AddListener(ReanudarJuego);
        }

        if (botonReintentar != null)
        {
            botonReintentar.onClick.RemoveAllListeners();
            botonReintentar.onClick.AddListener(ReintentarNivel);
        }

        if (botonMenuPrincipal != null)
        {
            botonMenuPrincipal.onClick.RemoveAllListeners();
            botonMenuPrincipal.onClick.AddListener(IrAlMenuPrincipal);
        }

        if (botonAbrirControles != null)
        {
            botonAbrirControles.onClick.RemoveAllListeners();
            botonAbrirControles.onClick.AddListener(AbrirControlesPausa);
        }

        if (botonAbrirAudio != null)
        {
            botonAbrirAudio.onClick.RemoveAllListeners();
            botonAbrirAudio.onClick.AddListener(AbrirAudioPausa);
        }

        if (botonVolverDesdeControles != null)
        {
            botonVolverDesdeControles.onClick.RemoveAllListeners();
            botonVolverDesdeControles.onClick.AddListener(VolverAPausaPrincipal);
        }

        if (botonVolverDesdeAudio != null)
        {
            botonVolverDesdeAudio.onClick.RemoveAllListeners();
            botonVolverDesdeAudio.onClick.AddListener(VolverAPausaPrincipal);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!estaPausado)
            {
                if (!HayOtraVentanaActiva())
                {
                    PausarJuego();
                }
            }
            else if (enSubpanel)
            {
                VolverAPausaPrincipal();
            }
            else
            {
                ReanudarJuego();
            }
        }
    }

    private bool HayOtraVentanaActiva()
    {
        if (pantallaFinalPanel != null && pantallaFinalPanel.activeInHierarchy) return true;
        if (gameOverPanel != null && gameOverPanel.activeInHierarchy) return true;
        if (levelUpPanel != null && levelUpPanel.activeInHierarchy) return true;
        return false;
    }

    public void PausarJuego()
    {
        estaPausado = true;
        enSubpanel = false;

        if (panelControlesPausa != null) panelControlesPausa.SetActive(false);
        if (panelAudioPausa != null) panelAudioPausa.SetActive(false);
        if (panelPausaPrincipal != null) panelPausaPrincipal.SetActive(true);

        Time.timeScale = 0f;
    }

    public void ReanudarJuego()
    {
        estaPausado = false;
        enSubpanel = false;
        OcultarTodo();
        Time.timeScale = 1f;
    }

    public void AbrirControlesPausa()
    {
        if (!estaPausado) return;
        enSubpanel = true;

        if (panelPausaPrincipal != null) panelPausaPrincipal.SetActive(false);
        if (panelAudioPausa != null) panelAudioPausa.SetActive(false);
        if (panelControlesPausa != null) panelControlesPausa.SetActive(true);

        SincronizarControlManagerConPausa();
    }

    public void ReasignarAccion(string nombreAccion)
    {
        SincronizarControlManagerConPausa();
        if (ControlManager.Instance != null)
        {
            ControlManager.Instance.IniciarReasignacion(nombreAccion);
        }
    }

    private void SincronizarControlManagerConPausa()
    {
        ControlManager cm = ControlManager.Instance;
        if (cm == null)
        {
            GameObject go = new GameObject("ControlManager");
            cm = go.AddComponent<ControlManager>();
        }

        cm.AsignarReferenciasUI(
            txtArribaPausa,
            txtAbajoPausa,
            txtIzquierdaPausa,
            txtDerechaPausa,
            txtAtacarPausa,
            txtInteractuarPausa,
            txtDashPausa
        );
        cm.ActualizarTextosUI();
    }

    public void AbrirAudioPausa()
    {
        if (!estaPausado) return;
        enSubpanel = true;

        if (panelPausaPrincipal != null) panelPausaPrincipal.SetActive(false);
        if (panelControlesPausa != null) panelControlesPausa.SetActive(false);
        if (panelAudioPausa != null) panelAudioPausa.SetActive(true);
    }

    public void VolverAPausaPrincipal()
    {
        if (!estaPausado) return;
        enSubpanel = false;

        if (panelControlesPausa != null) panelControlesPausa.SetActive(false);
        if (panelAudioPausa != null) panelAudioPausa.SetActive(false);
        if (panelPausaPrincipal != null) panelPausaPrincipal.SetActive(true);

        PlayerPrefs.Save();
    }

    public void ReintentarNivel()
    {
        Time.timeScale = 1f;
        estaPausado = false;
        enSubpanel = false;
        OcultarTodo();

        if (PersistenciaProgresoNivel.Instancia != null)
        {
            PersistenciaProgresoNivel.Instancia.ReiniciarEstadisticasPartida();
        }

        string escenaDestino = string.IsNullOrEmpty(escenaReintentar)
            ? SceneManager.GetActiveScene().name
            : escenaReintentar;

        SceneManager.LoadScene(escenaDestino);
    }

    public void IrAlMenuPrincipal()
    {
        Time.timeScale = 1f;
        estaPausado = false;
        enSubpanel = false;
        OcultarTodo();

        if (PersistenciaProgresoNivel.Instancia != null)
        {
            PersistenciaProgresoNivel.Instancia.ReiniciarEstadisticasPartida();
        }

        if (!string.IsNullOrEmpty(escenaMenuPrincipal))
        {
            SceneManager.LoadScene(escenaMenuPrincipal);
        }
    }

    private void OcultarTodo()
    {
        if (panelPausaPrincipal != null) panelPausaPrincipal.SetActive(false);
        if (panelControlesPausa != null) panelControlesPausa.SetActive(false);
        if (panelAudioPausa != null) panelAudioPausa.SetActive(false);
    }
}