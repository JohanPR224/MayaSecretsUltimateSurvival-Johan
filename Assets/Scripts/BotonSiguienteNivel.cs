using UnityEngine;
using UnityEngine.SceneManagement;

public class BotonSiguienteNivel : MonoBehaviour
{
    [SerializeField] private string nombreEscenaDestino = "Nivel2";

    public void IrANivel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreEscenaDestino);
    }
}