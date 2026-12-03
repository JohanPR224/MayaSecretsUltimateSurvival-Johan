using System;
using UnityEngine;
using TMPro;

public class ControlManager : MonoBehaviour
{
    public static ControlManager Instance { get; private set; }

    // Acciones y sus teclas asignadas
    public KeyCode Arriba { get; private set; }
    public KeyCode Abajo { get; private set; }
    public KeyCode Izquierda { get; private set; }
    public KeyCode Derecha { get; private set; }
    public KeyCode Atacar { get; private set; }
    public KeyCode Interactuar { get; private set; }
    public KeyCode Dash { get; private set; }

    [Header("Textos de los Botones en la UI")]
    public TMP_Text txtArriba;
    public TMP_Text txtAbajo;
    public TMP_Text txtIzquierda;
    public TMP_Text txtDerecha;
    public TMP_Text txtAtacar;
    public TMP_Text txtInteractuar;
    public TMP_Text txtDash;

    private bool esperandoTecla = false;
    private string accionActual = "";
    private int frameInicioEspera = -1;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            CargarControles();
        }
        else if (Instance != this)
        {
            // Si la nueva escena trae referencias de UI asignadas, actualizamos las del Singleton activo
            Instance.AsignarReferenciasUI(
                txtArriba, txtAbajo, txtIzquierda, txtDerecha,
                txtAtacar, txtInteractuar, txtDash
            );
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        ActualizarTextosUI();
    }

    public void AsignarReferenciasUI(
        TMP_Text arriba, TMP_Text abajo, TMP_Text izquierda, TMP_Text derecha,
        TMP_Text atacar, TMP_Text interactuar, TMP_Text dash)
    {
        if (arriba != null) txtArriba = arriba;
        if (abajo != null) txtAbajo = abajo;
        if (izquierda != null) txtIzquierda = izquierda;
        if (derecha != null) txtDerecha = derecha;
        if (atacar != null) txtAtacar = atacar;
        if (interactuar != null) txtInteractuar = interactuar;
        if (dash != null) txtDash = dash;

        ActualizarTextosUI();
    }

    private void CargarControles()
    {
        Arriba = (KeyCode)Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("Key_Arriba", "W"));
        Abajo = (KeyCode)Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("Key_Abajo", "S"));
        Izquierda = (KeyCode)Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("Key_Izquierda", "A"));
        Derecha = (KeyCode)Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("Key_Derecha", "D"));
        Atacar = (KeyCode)Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("Key_Atacar", "Space"));
        Interactuar = (KeyCode)Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("Key_Interactuar", "E"));
        Dash = (KeyCode)Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("Key_Dash", "LeftShift"));
    }

    public void IniciarReasignacion(string nombreAccion)
    {
        if (!esperandoTecla)
        {
            accionActual = nombreAccion;
            esperandoTecla = true;
            frameInicioEspera = Time.frameCount;
            MostrarTextoEsperando(nombreAccion);
        }
    }

    private void Update()
    {
        if (!esperandoTecla) return;

        // Evita capturar la misma pulsación del frame en que se abrió la reasignación
        if (Time.frameCount <= frameInicioEspera) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            esperandoTecla = false;
            accionActual = "";
            ActualizarTextosUI();
            return;
        }

        foreach (KeyCode kcode in Enum.GetValues(typeof(KeyCode)))
        {
            if (Input.GetKeyDown(kcode))
            {
                string nombreKey = kcode.ToString();
                if (nombreKey.Contains("Mouse") || nombreKey.Contains("Joystick")) continue;

                AsignarNuevaTecla(accionActual, kcode);
                esperandoTecla = false;
                accionActual = "";
                ActualizarTextosUI();
                break;
            }
        }
    }

    private void AsignarNuevaTecla(string accion, KeyCode nuevaTecla)
    {
        switch (accion)
        {
            case "Arriba": Arriba = nuevaTecla; PlayerPrefs.SetString("Key_Arriba", nuevaTecla.ToString()); break;
            case "Abajo": Abajo = nuevaTecla; PlayerPrefs.SetString("Key_Abajo", nuevaTecla.ToString()); break;
            case "Izquierda": Izquierda = nuevaTecla; PlayerPrefs.SetString("Key_Izquierda", nuevaTecla.ToString()); break;
            case "Derecha": Derecha = nuevaTecla; PlayerPrefs.SetString("Key_Derecha", nuevaTecla.ToString()); break;
            case "Atacar": Atacar = nuevaTecla; PlayerPrefs.SetString("Key_Atacar", nuevaTecla.ToString()); break;
            case "Interactuar": Interactuar = nuevaTecla; PlayerPrefs.SetString("Key_Interactuar", nuevaTecla.ToString()); break;
            case "Dash": Dash = nuevaTecla; PlayerPrefs.SetString("Key_Dash", nuevaTecla.ToString()); break;
        }
        PlayerPrefs.Save();
    }

    private void MostrarTextoEsperando(string accion)
    {
        string msg = "...";
        switch (accion)
        {
            case "Arriba": if (txtArriba) txtArriba.text = msg; break;
            case "Abajo": if (txtAbajo) txtAbajo.text = msg; break;
            case "Izquierda": if (txtIzquierda) txtIzquierda.text = msg; break;
            case "Derecha": if (txtDerecha) txtDerecha.text = msg; break;
            case "Atacar": if (txtAtacar) txtAtacar.text = msg; break;
            case "Interactuar": if (txtInteractuar) txtInteractuar.text = msg; break;
            case "Dash": if (txtDash) txtDash.text = msg; break;
        }
    }

    public void ActualizarTextosUI()
    {
        if (txtArriba) txtArriba.text = Arriba.ToString();
        if (txtAbajo) txtAbajo.text = Abajo.ToString();
        if (txtIzquierda) txtIzquierda.text = Izquierda.ToString();
        if (txtDerecha) txtDerecha.text = Derecha.ToString();
        if (txtAtacar) txtAtacar.text = Atacar.ToString();
        if (txtInteractuar) txtInteractuar.text = Interactuar.ToString();
        if (txtDash) txtDash.text = Dash.ToString();
    }

    public void RestablecerPorDefecto()
    {
        PlayerPrefs.DeleteKey("Key_Arriba");
        PlayerPrefs.DeleteKey("Key_Abajo");
        PlayerPrefs.DeleteKey("Key_Izquierda");
        PlayerPrefs.DeleteKey("Key_Derecha");
        PlayerPrefs.DeleteKey("Key_Atacar");
        PlayerPrefs.DeleteKey("Key_Interactuar");
        PlayerPrefs.DeleteKey("Key_Dash");
        PlayerPrefs.Save();
        CargarControles();
        ActualizarTextosUI();
    }
}