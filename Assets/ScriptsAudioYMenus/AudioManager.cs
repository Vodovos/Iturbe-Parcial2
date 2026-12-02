using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("--- Audio Mixer ---")]
    [SerializeField] private AudioMixer mainMixer;
    [SerializeField] private string masterParam = "MasterVolume";
    [SerializeField] private string musicParam = "MusicVolume";
    [SerializeField] private string sfxParam = "SFXVolume";

    [Header("--- Audio Sources ---")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource engineLoopSource;

    [Header("--- Clips Generales / Roguelike ---")]
    [SerializeField] private AudioClip gameplayMusic;
    [SerializeField] private AudioClip shootClip;
    [SerializeField] private AudioClip playerHitClip;
    [SerializeField] private AudioClip playerDieClip;
    [SerializeField] private AudioClip roundStartClip;
    [SerializeField] private AudioClip victoryClip;
    [SerializeField] private AudioClip uiClickClip;

    [Header("--- Clips Combate por Turnos ---")]
    [SerializeField] private AudioClip enemyHitClip;
    [SerializeField] private AudioClip shieldClip;
    [SerializeField] private AudioClip slashAttackClip;
    [SerializeField] private AudioClip bluntAttackClip;
    [SerializeField] private AudioClip pierceAttackClip;

    [Header("--- Clips Carreras ---")]
    [SerializeField] private AudioClip engineLoopClip;
    [SerializeField] private AudioClip countdownBeepClip;
    [SerializeField] private AudioClip raceGoClip;
    [SerializeField] private AudioClip crashClip;

    private const string MASTER_KEY = "Vol_Master";
    private const string MUSIC_KEY = "Vol_Music";
    private const string SFX_KEY = "Vol_SFX";

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        LoadSavedVolumes();
        PlayMusic(gameplayMusic);
    }

    void OnEnable()
    {
        PlayerController.OnPlayerShot += HandlePlayerShot;
        PlayerController.OnPlayerDamaged += HandlePlayerDamaged;
        PlayerController.OnPlayerDied += HandlePlayerDied;
        GameRoundManager.OnRoundStarted += HandleRoundStarted;
        GameRoundManager.OnGameWon += HandleGameWon;
    }

    void OnDisable()
    {
        PlayerController.OnPlayerShot -= HandlePlayerShot;
        PlayerController.OnPlayerDamaged -= HandlePlayerDamaged;
        PlayerController.OnPlayerDied -= HandlePlayerDied;
        GameRoundManager.OnRoundStarted -= HandleRoundStarted;
        GameRoundManager.OnGameWon -= HandleGameWon;
    }

    public void SetMasterVolume(float value)
    {
        SetMixerVolume(masterParam, value);
        PlayerPrefs.SetFloat(MASTER_KEY, value);
    }

    public void SetMusicVolume(float value)
    {
        SetMixerVolume(musicParam, value);
        PlayerPrefs.SetFloat(MUSIC_KEY, value);
    }

    public void SetSFXVolume(float value)
    {
        SetMixerVolume(sfxParam, value);
        PlayerPrefs.SetFloat(SFX_KEY, value);
    }

    private void SetMixerVolume(string exposedParam, float sliderValue)
    {
        if (mainMixer == null) return;
        float clamped = Mathf.Clamp(sliderValue, 0.0001f, 1f);
        mainMixer.SetFloat(exposedParam, Mathf.Log10(clamped) * 20f);
    }

    public void LoadSavedVolumes()
    {
        float master = PlayerPrefs.GetFloat(MASTER_KEY, 0.8f);
        float music = PlayerPrefs.GetFloat(MUSIC_KEY, 0.7f);
        float sfx = PlayerPrefs.GetFloat(SFX_KEY, 0.8f);

        SetMixerVolume(masterParam, master);
        SetMixerVolume(musicParam, music);
        SetMixerVolume(sfxParam, sfx);
    }

    public void PlayMusic(AudioClip clip)
    {
        if (musicSource == null || clip == null || musicSource.clip == clip) return;
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlaySFX(AudioClip clip, float pitchVariation = 0.05f)
    {
        if (sfxSource == null || clip == null) return;
        sfxSource.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
        sfxSource.PlayOneShot(clip);
    }

    public void PlayUIClick() => PlaySFX(uiClickClip, 0.02f);
    public void PlayPlayerDamaged() => PlaySFX(playerHitClip, 0.05f);
    public void PlayPlayerDied() => PlaySFX(playerDieClip, 0f);
    public void PlayVictory() => PlaySFX(victoryClip, 0f);

    public void PlayEnemyDamaged() => PlaySFX(enemyHitClip, 0.06f);
    public void PlayShield() => PlaySFX(shieldClip, 0.03f);
    public void PlaySlashAttack() => PlaySFX(slashAttackClip, 0.05f);
    public void PlayBluntAttack() => PlaySFX(bluntAttackClip, 0.05f);
    public void PlayPierceAttack() => PlaySFX(pierceAttackClip, 0.05f);

    public void PlayCountdownBeep() => PlaySFX(countdownBeepClip, 0f);
    public void PlayRaceGo() => PlaySFX(raceGoClip, 0f);
    public void PlayCrash() => PlaySFX(crashClip, 0.08f);

    public void StartEngineLoop()
    {
        if (engineLoopSource == null || engineLoopClip == null) return;
        engineLoopSource.clip = engineLoopClip;
        engineLoopSource.loop = true;
        if (!engineLoopSource.isPlaying) engineLoopSource.Play();
    }

    public void UpdateEnginePitch(float normalizedSpeed)
    {
        if (engineLoopSource == null || !engineLoopSource.isPlaying) return;
        engineLoopSource.pitch = Mathf.Lerp(0.8f, 2.0f, Mathf.Clamp01(normalizedSpeed));
    }

    public void StopEngineLoop()
    {
        if (engineLoopSource != null) engineLoopSource.Stop();
    }

    private void HandlePlayerShot() => PlaySFX(shootClip, 0.08f);
    private void HandlePlayerDamaged() => PlaySFX(playerHitClip, 0.05f);
    private void HandlePlayerDied() => PlaySFX(playerDieClip, 0f);
    private void HandleRoundStarted(int round, float dur) => PlaySFX(roundStartClip, 0f);
    private void HandleGameWon() => PlaySFX(victoryClip, 0f);
}