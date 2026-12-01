using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuButtonSelect : MonoBehaviour, IPointerEnterHandler, ISelectHandler, IPointerClickHandler, ISubmitHandler
{
    public static RectTransform Dagger;

    [Header("Configuración de Puntero")]
    [SerializeField] private bool usarDaga = true; // Desmarcar en submenús (Opciones, Controles, Créditos)
    [SerializeField] private float offsetX = -60f; // Margen extra a la izquierda del borde

    [Header("Sonidos de UI")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip clipSeleccion;
    [SerializeField] private AudioClip clipClic;

    // Respaldo compartido para no tener que asignarlos en cada botón si ya están en uno
    private static AudioSource sharedSource;
    private static AudioClip sharedSeleccion;
    private static AudioClip sharedClic;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();

        if (sfxSource != null) sharedSource = sfxSource;
        if (clipSeleccion != null) sharedSeleccion = clipSeleccion;
        if (clipClic != null) sharedClic = clipClic;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (button != null && !button.interactable) return;

        // Evita sonar doble si el botón ya estaba seleccionado
        if (EventSystem.current.currentSelectedGameObject != gameObject)
        {
            EventSystem.current.SetSelectedGameObject(gameObject);
        }
        else
        {
            UpdateDaggerPosition();
            ReproducirSonido(sfxSource != null ? sfxSource : sharedSource, clipSeleccion != null ? clipSeleccion : sharedSeleccion);
        }
    }

    public void OnSelect(BaseEventData eventData)
    {
        UpdateDaggerPosition();
        ReproducirSonido(sfxSource != null ? sfxSource : sharedSource, clipSeleccion != null ? clipSeleccion : sharedSeleccion);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (button != null && !button.interactable) return;
        ReproducirSonido(sfxSource != null ? sfxSource : sharedSource, clipClic != null ? clipClic : sharedClic);
    }

    public void OnSubmit(BaseEventData eventData)
    {
        if (button != null && !button.interactable) return;
        ReproducirSonido(sfxSource != null ? sfxSource : sharedSource, clipClic != null ? clipClic : sharedClic);
    }

    private void ReproducirSonido(AudioSource source, AudioClip clip)
    {
        if (source != null && clip != null)
        {
            source.PlayOneShot(clip);
        }
    }

    private void UpdateDaggerPosition()
    {
        if (!usarDaga || Dagger == null) return;

        RectTransform btnRect = GetComponent<RectTransform>();
        float halfWidth = btnRect != null ? (btnRect.rect.width * 0.5f) : 210f;

        // Calcula la posición exacta justo a la izquierda del borde del botón
        Vector3 pos = transform.position;
        pos.x -= (halfWidth - offsetX) * transform.lossyScale.x;
        Dagger.position = pos;
        Dagger.gameObject.SetActive(true);
    }
}