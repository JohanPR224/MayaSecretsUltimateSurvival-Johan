using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class LevelAudioManager : MonoBehaviour
{
    public static LevelAudioManager Instance { get; private set; }

    [Header("Mensaje Inicial")]
    [Tooltip("Arrastra aquí el objeto DarkBanner o IntroNoticeText del Canvas")]
    [SerializeField] private GameObject panelMensajeInicial;
    [SerializeField] private AudioClip musicaMensajeInicial;

    [Header("Música del Nivel (después del mensaje)")]
    [SerializeField] private AudioClip musicaCombateNivel;

    [Header("Efectos de Sonido de Combate")]
    [SerializeField] private AudioClip clipGolpeEnemigo;
    [SerializeField] private AudioClip clipEnemigoAtacando;
    [SerializeField] private AudioClip clipDanoJugador;

    private AudioSource musicSource;
    private AudioSource sfxSource;
    private float cooldownAtaqueEnemigo = 0f;
    private bool mensajeInicialTerminado = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // 1. Canal de música en 2D
        musicSource = GetComponent<AudioSource>();
        musicSource.spatialBlend = 0f;
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = PlayerPrefs.GetFloat("MusicVolume", 0.8f);

        // 2. Canal dedicado para Efectos (SFX) en 2D
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.loop = false;
        sfxSource.spatialBlend = 0f;
        sfxSource.volume = PlayerPrefs.GetFloat("SFXVolume", 0.8f);
    }

    void Start()
    {
        // Si no se asignó en el Inspector, lo busca por su nombre en la escena
        if (panelMensajeInicial == null)
        {
            panelMensajeInicial = GameObject.Find("DarkBanner");
            if (panelMensajeInicial == null)
                panelMensajeInicial = GameObject.Find("IntroNoticeText");
        }

        // Arranca la música del mensaje inicial SOLO si el cartel está visible
        if (panelMensajeInicial != null && panelMensajeInicial.activeInHierarchy && musicaMensajeInicial != null)
        {
            musicSource.clip = musicaMensajeInicial;
            musicSource.Play();
        }
        else
        {
            mensajeInicialTerminado = true;
            IniciarMusicaCombate();
        }
    }

    void Update()
    {
        if (cooldownAtaqueEnemigo > 0f)
        {
            cooldownAtaqueEnemigo -= Time.deltaTime;
        }

        // Vigila el cartel inicial: en el instante en que se oculta, corta FondoParaMensajeInicial
        if (!mensajeInicialTerminado)
        {
            if (panelMensajeInicial == null || !panelMensajeInicial.activeInHierarchy)
            {
                mensajeInicialTerminado = true;
                musicSource.Stop(); // Detiene inmediatamente FondoParaMensajeInicial
                IniciarMusicaCombate(); // Si musicaCombateNivel está vacía, se queda en silencio
            }
        }
    }

    public void IniciarMusicaCombate()
    {
        if (musicSource != null && musicaCombateNivel != null)
        {
            musicSource.clip = musicaCombateNivel;
            musicSource.Play();
        }
    }

    public void ReproducirGolpeEnemigo()
    {
        ReproducirSFX(clipGolpeEnemigo);
    }

    public void ReproducirAtaqueEnemigo()
    {
        if (cooldownAtaqueEnemigo > 0f) return;
        cooldownAtaqueEnemigo = 0.55f;
        ReproducirSFX(clipEnemigoAtacando);
    }

    public void ReproducirDanoJugador()
    {
        ReproducirSFX(clipDanoJugador);
    }

    private void ReproducirSFX(AudioClip clip)
    {
        if (sfxSource == null || clip == null) return;

        float vol = PlayerPrefs.GetFloat("SFXVolume", 0.8f);
        sfxSource.volume = vol > 0.01f ? vol : 0.8f;
        sfxSource.PlayOneShot(clip);
    }
}