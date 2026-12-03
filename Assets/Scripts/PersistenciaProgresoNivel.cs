using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PersistenciaProgresoNivel : MonoBehaviour
{
    private static PersistenciaProgresoNivel _instancia;
    public static PersistenciaProgresoNivel Instancia
    {
        get
        {
            if (_instancia == null)
            {
                _instancia = FindFirstObjectByType<PersistenciaProgresoNivel>(FindObjectsInactive.Include);
                if (_instancia == null && Application.isPlaying)
                {
                    GameObject go = new GameObject("PersistenciaProgresoNivel");
                    _instancia = go.AddComponent<PersistenciaProgresoNivel>();
                    DontDestroyOnLoad(go);
                }
            }
            return _instancia;
        }
        private set { _instancia = value; }
    }

    [Header("Datos guardados del jugador")]
    public bool tieneDatosGuardados = false;

    public float vidaActualGuardada = -1f;
    public float vidaMaximaGuardada = -1f;

    public int nivelGuardado = -1;
    public int xpActualGuardada = -1;
    public int xpSiguienteNivelGuardada = -1;

    [Header("Estadísticas de la partida")]
    public int enemigosDerrotadosTotal = 0;
    public float tiempoTranscurridoTotal = 0f;
    public int puntuacionFinal = 0;

    [Header("Habilidades desbloqueadas")]
    public bool dashDesbloqueado = false;
    public bool auraDesbloqueada = false;
    public bool rotacionDesbloqueada = false;
    public bool lanzaCeibaDesbloqueada = false;
    public List<string> idsHabilidadesDesbloqueadas = new List<string>();

    private void Awake()
    {
        if (_instancia != null && _instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        _instancia = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnEscenaCargada;
    }

    private void OnDestroy()
    {
        if (_instancia == this)
        {
            SceneManager.sceneLoaded -= OnEscenaCargada;
        }
    }

    private void Update()
    {
        string escenaActual = SceneManager.GetActiveScene().name;
        if (Time.timeScale > 0f && escenaActual != "MainMenu" && escenaActual != "Logo_Averix")
        {
            tiempoTranscurridoTotal += Time.unscaledDeltaTime;
        }
    }

    public void RegistrarEnemigoDerrotado()
    {
        enemigosDerrotadosTotal++;
    }

    public int CalcularPuntuacion()
    {
        float vidaActual = vidaActualGuardada >= 0f ? vidaActualGuardada : 0f;
        int nivel = nivelGuardado >= 1 ? nivelGuardado : 1;

        var playerHealth = FindFirstObjectByType<PlayerHealth>();
        var playerController = FindFirstObjectByType<PlayerController>();
        if (playerHealth != null) vidaActual = playerHealth.GetCurrentHealth();
        else if (playerController != null) vidaActual = playerController.GetCurrentHealth();

        var expManager = FindFirstObjectByType<ExperienceManager>();
        var expSystem = FindFirstObjectByType<ExperienceSystem>();
        if (expManager != null) nivel = expManager.GetNivelActual();
        else if (expSystem != null) nivel = expSystem.currentLevel;

        int puntosEnemigos = enemigosDerrotadosTotal * 100;
        int puntosNivel = nivel * 250;
        int puntosVida = Mathf.RoundToInt(vidaActual * 10f);
        int bonoTiempo = Mathf.Max(0, Mathf.RoundToInt(3000f - (tiempoTranscurridoTotal * 5f)));

        puntuacionFinal = puntosEnemigos + puntosNivel + puntosVida + bonoTiempo;
        return puntuacionFinal;
    }

    public void ReiniciarEstadisticasPartida()
    {
        tieneDatosGuardados = false;
        vidaActualGuardada = -1f;
        vidaMaximaGuardada = -1f;
        nivelGuardado = -1;
        xpActualGuardada = -1;
        xpSiguienteNivelGuardada = -1;

        enemigosDerrotadosTotal = 0;
        tiempoTranscurridoTotal = 0f;
        puntuacionFinal = 0;

        dashDesbloqueado = false;
        auraDesbloqueada = false;
        rotacionDesbloqueada = false;
        lanzaCeibaDesbloqueada = false;
        idsHabilidadesDesbloqueadas.Clear();
    }

    public void GuardarEstadoActual()
    {
        idsHabilidadesDesbloqueadas.Clear();
        dashDesbloqueado = false;
        auraDesbloqueada = false;
        rotacionDesbloqueada = false;
        lanzaCeibaDesbloqueada = false;

        var playerHealth = FindFirstObjectByType<PlayerHealth>();
        var playerController = FindFirstObjectByType<PlayerController>();

        if (playerHealth != null)
        {
            vidaActualGuardada = playerHealth.GetCurrentHealth();
            vidaMaximaGuardada = playerHealth.GetMaxHealth();
        }
        else if (playerController != null)
        {
            vidaActualGuardada = playerController.GetCurrentHealth();
            vidaMaximaGuardada = playerController.GetMaxHealth();
        }

        var expManager = FindFirstObjectByType<ExperienceManager>();
        var expSystem = FindFirstObjectByType<ExperienceSystem>();

        if (expManager != null)
        {
            nivelGuardado = expManager.GetNivelActual();
            xpActualGuardada = expManager.GetExpActual();
            xpSiguienteNivelGuardada = expManager.GetExpParaSubirNivel();
        }
        else if (expSystem != null)
        {
            nivelGuardado = expSystem.currentLevel;
            xpActualGuardada = expSystem.currentExp;
            xpSiguienteNivelGuardada = expSystem.expToNextLevel;
        }

        var habTransf = FindFirstObjectByType<HabilidadTransformacion2D>();
        if (habTransf != null)
        {
            if (habTransf.EstaDashDesbloqueado())
            {
                dashDesbloqueado = true;
                idsHabilidadesDesbloqueadas.Add("Dash");
            }

            var aura = habTransf.GetComponent<AuraMagnetica>();
            if (aura != null && aura.enabled)
            {
                auraDesbloqueada = true;
                idsHabilidadesDesbloqueadas.Add("Aura");
            }

            var rotacion = habTransf.GetComponent<HabilidadRotacion>();
            if (rotacion != null && rotacion.enabled)
            {
                rotacionDesbloqueada = true;
                idsHabilidadesDesbloqueadas.Add("Rotacion");
            }
        }

        var lanzaCeiba = FindFirstObjectByType<LanzaDeCeibaHabilidad>();
        if (lanzaCeiba != null && lanzaCeiba.EstaDesbloqueada())
        {
            lanzaCeibaDesbloqueada = true;
            idsHabilidadesDesbloqueadas.Add("Transformacion");
        }

        CalcularPuntuacion();
        tieneDatosGuardados = true;
    }

    private void OnEscenaCargada(Scene escena, LoadSceneMode modo)
    {
        if (!tieneDatosGuardados) return;
        StartCoroutine(ReaplicarEnSiguienteFrame());
    }

    private IEnumerator ReaplicarEnSiguienteFrame()
    {
        yield return null;

        var playerHealth = FindFirstObjectByType<PlayerHealth>();
        var playerController = FindFirstObjectByType<PlayerController>();

        if (vidaActualGuardada >= 0f && vidaMaximaGuardada > 0f)
        {
            if (playerHealth != null)
            {
                playerHealth.SetEstadoVida(vidaActualGuardada, vidaMaximaGuardada);
            }
            if (playerController != null)
            {
                playerController.SetEstadoVida(vidaActualGuardada, vidaMaximaGuardada);
            }
        }

        var expManager = FindFirstObjectByType<ExperienceManager>();
        var expSystem = FindFirstObjectByType<ExperienceSystem>();

        if (nivelGuardado >= 1 && xpActualGuardada >= 0 && xpSiguienteNivelGuardada > 0)
        {
            if (expManager != null)
            {
                expManager.SetEstadoExperiencia(nivelGuardado, xpActualGuardada, xpSiguienteNivelGuardada);
            }
            if (expSystem != null)
            {
                expSystem.currentLevel = nivelGuardado;
                expSystem.currentExp = xpActualGuardada;
                expSystem.expToNextLevel = xpSiguienteNivelGuardada;
                expSystem.RefrescarUI();
            }
        }

        var habTransf = FindFirstObjectByType<HabilidadTransformacion2D>();
        if (habTransf != null)
        {
            if (dashDesbloqueado) habTransf.DesbloquearDash();

            var aura = habTransf.GetComponent<AuraMagnetica>();
            if (aura != null && auraDesbloqueada) aura.enabled = true;

            var rotacion = habTransf.GetComponent<HabilidadRotacion>();
            if (rotacion != null && rotacionDesbloqueada) rotacion.enabled = true;
        }

        var lanzaCeiba = FindFirstObjectByType<LanzaDeCeibaHabilidad>();
        if (lanzaCeiba != null && lanzaCeibaDesbloqueada)
        {
            lanzaCeiba.Desbloquear();
        }

        var levelUpManager = FindFirstObjectByType<LevelUpManager>();
        if (levelUpManager != null && idsHabilidadesDesbloqueadas.Count > 0)
        {
            levelUpManager.AplicarHabilidadesGuardadas(idsHabilidadesDesbloqueadas);
        }
    }
}