using UnityEngine;
using UnityEngine.UI;

public class ExperienceManager : MonoBehaviour
{
    [Header("Referencias UI")]
    [Tooltip("Imagen verde (EXP_Fill) configurada con Image Type: Filled")]
    [SerializeField] private Image expFillImage;
    [Tooltip("Opcional: Si conservas un Slider para la experiencia")]
    [SerializeField] private Slider expSlider;

    [Header("Nivel y Experiencia")]
    [SerializeField] private int nivelActual = 1;
    [SerializeField] private int expActual = 0;
    [SerializeField] private int expParaSubirNivel = 50;
    [SerializeField] private float multiplicadorExpPorNivel = 1.35f;

    void Start()
    {
        if (expFillImage == null)
        {
            GameObject barraEXP = GameObject.Find("EXP_Fill");
            if (barraEXP != null)
            {
                expFillImage = barraEXP.GetComponent<Image>();
            }
        }

        ActualizarInterfaz();
    }

    public void AgregarExperiencia(int cantidad)
    {
        expActual += cantidad;

        while (expActual >= expParaSubirNivel)
        {
            expActual -= expParaSubirNivel;
            SubirDeNivel();
        }

        ActualizarInterfaz();
    }

    private void SubirDeNivel()
    {
        nivelActual++;
        expParaSubirNivel = Mathf.RoundToInt(expParaSubirNivel * multiplicadorExpPorNivel);

        Debug.Log($"¡Nivel Subido! Nivel actual: {nivelActual}");

        LevelUpManager levelUpUI = FindFirstObjectByType<LevelUpManager>();
        if (levelUpUI != null)
        {
            levelUpUI.MostrarPantallaSeleccion();
        }
        else
        {
            Debug.LogWarning("No se encontró el 'LevelUpManager' en la escena.");
        }
    }

    public void SetEstadoExperiencia(int nivel, int exp, int expNecesaria)
    {
        nivelActual = nivel;
        expActual = exp;
        expParaSubirNivel = expNecesaria;
        ActualizarInterfaz();
    }

    private void ActualizarInterfaz()
    {
        if (expFillImage == null)
        {
            GameObject barraEXP = GameObject.Find("EXP_Fill");
            if (barraEXP != null)
            {
                expFillImage = barraEXP.GetComponent<Image>();
            }
        }

        if (expFillImage != null)
        {
            expFillImage.fillAmount = expParaSubirNivel > 0 ? Mathf.Clamp01((float)expActual / expParaSubirNivel) : 0f;
        }

        if (expSlider != null)
        {
            expSlider.maxValue = expParaSubirNivel;
            expSlider.value = expActual;
        }
    }

    public int GetNivelActual() => nivelActual;
    public int GetExpActual() => expActual;
    public int GetExpParaSubirNivel() => expParaSubirNivel;
}