using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class MainMenuManager : MonoBehaviour
{
    [Header("Pantallas del Menú")]
    [SerializeField] private GameObject pressStartScreen;
    [SerializeField] private GameObject menuOptionsScreen;
    [SerializeField] private GameObject panelAudio;     // Tu Panel_Opciones (SFX y Música)
    [SerializeField] private GameObject panelControles; // Tu Panel_Controles
    [SerializeField] private GameObject panelCreditos;  // Opcional: tu Panel_Creditos

    [Header("Botones Principales")]
    [SerializeField] private Button btnJugar;
    [SerializeField] private Button btnControles;
    [SerializeField] private Button btnAudio;
    [SerializeField] private Button btnCreditos;
    [SerializeField] private Button btnSalir;

    [Header("Navegación y Puntero")]
    [SerializeField] private RectTransform daggerPointer;
    [SerializeField] private Vector2 pointerOffset = new Vector2(-150f, 0f);

    [Header("Configuración de Escena")]
    [SerializeField] private string gameSceneName = "Nivel1";

    [Header("Ajustes de Audio")]
    [SerializeField] private Slider sliderMusica;
    [SerializeField] private Slider sliderSFX;
    [SerializeField] private AudioSource musicAudioSource;
    [SerializeField] private AudioSource sfxAudioSource;

    private Button[] menuButtons;
    private int currentSelectedIndex = 0;
    private bool isInMenuButtons = false;
    private bool isInSubPanel = false;

    void Awake()
    {
        menuButtons = new Button[] { btnJugar, btnControles, btnAudio, btnCreditos, btnSalir };
    }

    void Start()
    {
        if (pressStartScreen != null) pressStartScreen.SetActive(true);
        if (menuOptionsScreen != null) menuOptionsScreen.SetActive(false);
        if (panelAudio != null) panelAudio.SetActive(false);
        if (panelControles != null) panelControles.SetActive(false);
        if (panelCreditos != null) panelCreditos.SetActive(false);

        if (daggerPointer != null)
        {
            daggerPointer.gameObject.SetActive(false);
        }

        CargarPreferenciasAudio();
    }

    void Update()
    {
        // 1. Pantalla de inicio
        if (!isInMenuButtons && !isInSubPanel)
        {
            if (Input.anyKeyDown || Input.GetMouseButtonDown(0))
            {
                EntrarAMenuPrincipal();
            }
            return;
        }

        // 2. Navegación en el menú principal
        if (isInMenuButtons && !isInSubPanel)
        {
            if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
            {
                CambiarSeleccion(1);
            }
            else if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
            {
                CambiarSeleccion(-1);
            }
            else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space))
            {
                EjecutarBotonSeleccionado();
            }

            if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject != null)
            {
                for (int i = 0; i < menuButtons.Length; i++)
                {
                    if (menuButtons[i] != null && EventSystem.current.currentSelectedGameObject == menuButtons[i].gameObject)
                    {
                        if (currentSelectedIndex != i)
                        {
                            currentSelectedIndex = i;
                            ColocarDagaEnBoton(menuButtons[i]);
                        }
                        break;
                    }
                }
            }
        }

        // 3. Regresar con Escape desde cualquier subpanel
        if (isInSubPanel && Input.GetKeyDown(KeyCode.Escape))
        {
            VolverAlMenu();
        }
    }

    public void EntrarAMenuPrincipal()
    {
        isInMenuButtons = true;
        isInSubPanel = false;

        OcultarSubPaneles();
        if (pressStartScreen != null) pressStartScreen.SetActive(false);
        if (menuOptionsScreen != null) menuOptionsScreen.SetActive(true);

        currentSelectedIndex = 0;
        SeleccionarBoton(0);
    }

    public void AbrirControles()
    {
        isInMenuButtons = false;
        isInSubPanel = true;

        OcultarSubPaneles();
        if (menuOptionsScreen != null) menuOptionsScreen.SetActive(false);
        if (panelControles != null) panelControles.SetActive(true);

        if (ControlManager.Instance != null)
        {
            ControlManager.Instance.ActualizarTextosUI();
        }

        if (daggerPointer != null)
        {
            daggerPointer.gameObject.SetActive(false);
        }
    }

    public void AbrirAudio()
    {
        isInMenuButtons = false;
        isInSubPanel = true;

        OcultarSubPaneles();
        if (menuOptionsScreen != null) menuOptionsScreen.SetActive(false);
        if (panelAudio != null) panelAudio.SetActive(true);

        if (daggerPointer != null)
        {
            daggerPointer.gameObject.SetActive(false);
        }
    }

    public void AbrirCreditos()
    {
        isInMenuButtons = false;
        isInSubPanel = true;

        OcultarSubPaneles();
        if (menuOptionsScreen != null) menuOptionsScreen.SetActive(false);
        if (panelCreditos != null) panelCreditos.SetActive(true);

        if (daggerPointer != null)
        {
            daggerPointer.gameObject.SetActive(false);
        }

        Debug.Log("Créditos seleccionados");
    }

    public void VolverAlMenu()
    {
        isInMenuButtons = true;
        isInSubPanel = false;

        OcultarSubPaneles();
        if (menuOptionsScreen != null) menuOptionsScreen.SetActive(true);

        PlayerPrefs.Save();
        SeleccionarBoton(1);
    }

    private void OcultarSubPaneles()
    {
        if (panelAudio != null) panelAudio.SetActive(false);
        if (panelControles != null) panelControles.SetActive(false);
        if (panelCreditos != null) panelCreditos.SetActive(false);
    }

    public void Jugar()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void SalirDelJuego()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }

    private void CambiarSeleccion(int direccion)
    {
        if (menuButtons == null || menuButtons.Length == 0) return;

        currentSelectedIndex += direccion;

        if (currentSelectedIndex >= menuButtons.Length) currentSelectedIndex = 0;
        else if (currentSelectedIndex < 0) currentSelectedIndex = menuButtons.Length - 1;

        SeleccionarBoton(currentSelectedIndex);
    }

    private void SeleccionarBoton(int index)
    {
        if (menuButtons == null || index < 0 || index >= menuButtons.Length) return;

        Button boton = menuButtons[index];
        if (boton != null)
        {
            boton.Select();
            ColocarDagaEnBoton(boton);
        }
    }

    private void ColocarDagaEnBoton(Button boton)
    {
        if (daggerPointer != null && boton != null)
        {
            daggerPointer.gameObject.SetActive(true);
            RectTransform targetRect = boton.GetComponent<RectTransform>();
            if (targetRect != null)
            {
                daggerPointer.position = targetRect.position + (Vector3)pointerOffset;
            }
        }
    }

    private void EjecutarBotonSeleccionado()
    {
        if (menuButtons != null && currentSelectedIndex >= 0 && currentSelectedIndex < menuButtons.Length)
        {
            if (menuButtons[currentSelectedIndex] != null)
            {
                menuButtons[currentSelectedIndex].onClick.Invoke();
            }
        }
    }

    private void CargarPreferenciasAudio()
    {
        float volMusica = PlayerPrefs.GetFloat("MusicVolume", 0.8f);
        float volSFX = PlayerPrefs.GetFloat("SFXVolume", 0.8f);

        if (sliderMusica != null)
        {
            sliderMusica.value = volMusica;
            sliderMusica.onValueChanged.AddListener(SetMusicVolume);
        }

        if (sliderSFX != null)
        {
            sliderSFX.value = volSFX;
            sliderSFX.onValueChanged.AddListener(SetSFXVolume);
        }

        AplicarVolumen(volMusica, volSFX);
    }

    public void SetMusicVolume(float volume)
    {
        PlayerPrefs.SetFloat("MusicVolume", volume);
        if (musicAudioSource != null) musicAudioSource.volume = volume;
    }

    public void SetSFXVolume(float volume)
    {
        PlayerPrefs.SetFloat("SFXVolume", volume);
        if (sfxAudioSource != null) sfxAudioSource.volume = volume;
    }

    private void AplicarVolumen(float musica, float sfx)
    {
        if (musicAudioSource != null) musicAudioSource.volume = musica;
        if (sfxAudioSource != null) sfxAudioSource.volume = sfx;
    }
}