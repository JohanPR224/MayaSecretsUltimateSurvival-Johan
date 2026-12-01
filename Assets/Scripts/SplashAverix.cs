using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SplashAverix : MonoBehaviour
{
    [Header("Escena y tiempos")]
    [SerializeField] private string siguienteEscena = "MainMenu";
    [SerializeField] private float tiempoFadeIn = 0.7f;
    [SerializeField] private float tiempoVisible = 2.0f;
    [SerializeField] private float tiempoFadeOut = 0.7f;

    [Header("Componentes")]
    [SerializeField] private CanvasGroup grupoLogo;
    [SerializeField] private bool permitirSaltar = true;

    private bool transicionando = false;

    private void Awake()
    {
        if (grupoLogo == null)
            grupoLogo = GetComponentInChildren<CanvasGroup>();

        if (grupoLogo != null)
            grupoLogo.alpha = 0f;
    }

    private void Start()
    {
        StartCoroutine(SecuenciaSplash());
    }

    private void Update()
    {
        if (permitirSaltar && !transicionando &&
            (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(0)))
        {
            StopAllCoroutines();
            StartCoroutine(SalidaRapida());
        }
    }

    private IEnumerator SecuenciaSplash()
    {
        yield return Fade(0f, 1f, tiempoFadeIn);
        yield return new WaitForSeconds(tiempoVisible);
        yield return Fade(1f, 0f, tiempoFadeOut);
        CargarSiguienteEscena();
    }

    private IEnumerator SalidaRapida()
    {
        transicionando = true;
        float alphaActual = grupoLogo != null ? grupoLogo.alpha : 1f;
        yield return Fade(alphaActual, 0f, 0.25f);
        CargarSiguienteEscena();
    }

    private IEnumerator Fade(float desde, float hasta, float duracion)
    {
        if (grupoLogo == null || duracion <= 0f)
        {
            if (grupoLogo != null) grupoLogo.alpha = hasta;
            yield break;
        }

        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            grupoLogo.alpha = Mathf.Lerp(desde, hasta, Mathf.Clamp01(t / duracion));
            yield return null;
        }

        grupoLogo.alpha = hasta;
    }

    private void CargarSiguienteEscena()
    {
        transicionando = true;
        SceneManager.LoadScene(siguienteEscena);
    }
}