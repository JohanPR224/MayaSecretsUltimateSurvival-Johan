using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialController : MonoBehaviour
{
    [Header("UI del Tutorial")]
    [SerializeField] private TMP_Text instructionText;
    [SerializeField] private GameObject bannerContainer;

    [Header("Mensajes")]
    [SerializeField] private string moveMessage = "MUEVETE CON W - A - S - D";
    [SerializeField] private string attackMessage = "ATACA PRESIONANDO CON CLIC IZQUIERDO";
    [SerializeField] private string startLevelMessage = "¡PREPARATE! EL NIVEL COMIENZA AHORA";

    [Header("Tiempos (en segundos)")]
    [SerializeField] private float moveNoticeDuration = 3f;
    [SerializeField] private float movePracticeTime = 5f;
    [SerializeField] private float attackNoticeDuration = 3f;
    [SerializeField] private float attackPracticeTime = 5f;
    [SerializeField] private float finalNoticeDuration = 3f;

    [Header("Escena Siguiente")]
    [SerializeField] private string nextSceneName = "Nivel1";

    private bool isLoading = false;

    void Start()
    {
        Time.timeScale = 1f;
        StartCoroutine(RunTutorialSequence());
    }

    private IEnumerator RunTutorialSequence()
    {
        // 1. Mensaje de moverse -> se oculta -> tiempo para moverse
        ShowMessage(moveMessage);
        yield return new WaitForSeconds(moveNoticeDuration);

        HideMessage();
        yield return new WaitForSeconds(movePracticeTime);

        // 2. Mensaje de atacar -> se oculta -> tiempo para atacar
        ShowMessage(attackMessage);
        yield return new WaitForSeconds(attackNoticeDuration);

        HideMessage();
        yield return new WaitForSeconds(attackPracticeTime);

        // 3. Último mensaje para iniciar el nivel
        ShowMessage(startLevelMessage);
        yield return new WaitForSeconds(finalNoticeDuration);

        LoadNextScene();
    }

    private void ShowMessage(string message)
    {
        if (bannerContainer != null)
            bannerContainer.SetActive(true);

        if (instructionText != null)
        {
            instructionText.text = message;
            instructionText.gameObject.SetActive(true);
        }
    }

    private void HideMessage()
    {
        if (bannerContainer != null)
            bannerContainer.SetActive(false);

        if (instructionText != null)
            instructionText.gameObject.SetActive(false);
    }

    public void OmitirTutorial()
    {
        Debug.Log("Botón Omitir presionado -> Cargando: " + nextSceneName);
        LoadNextScene();
    }

    private void LoadNextScene()
    {
        if (isLoading) return;
        isLoading = true;

        StopAllCoroutines();
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextSceneName);
    }
}