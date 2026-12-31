using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance { get; private set; }

    [Header("Fonte de Efeitos Sonoros")]
    [SerializeField] private AudioSource _fonteSFX;

    [Header("Clipes de SFX")]
    [SerializeField] private AudioClip _sfxColeta;
    [SerializeField] private AudioClip _sfxMinerar;
    [SerializeField] private AudioClip _sfxInimigoHit;
    [SerializeField] private AudioClip _sfxCura;
    [SerializeField] private AudioClip _sfxCraftPonte;
    [SerializeField] private AudioClip _sfxCaldeirao;
    [SerializeField] private AudioClip _sfxBotao;
    [SerializeField] private AudioClip _sfxVitoria;
    [SerializeField] private AudioClip _sfxDerrota;
    [SerializeField] private AudioClip _sfxDash;
    [SerializeField] private AudioClip _sfxBombaExplosao;
    [SerializeField] private AudioClip _sfxEscudoAtivar;
    [SerializeField] private AudioClip _sfxEscudoQuebrar;
    [SerializeField] private AudioClip _sfxBossRugido;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        GarantirFonteSFX();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void GarantirFonteSFX()
    {
        if (_fonteSFX == null)
        {
            _fonteSFX = GetComponent<AudioSource>();
        }
        if (_fonteSFX == null)
        {
            _fonteSFX = gameObject.AddComponent<AudioSource>();
        }

        _fonteSFX.playOnAwake = false;
        _fonteSFX.loop = false;
        _fonteSFX.spatialBlend = 0f;
        _fonteSFX.ignoreListenerPause = true;
        if (_fonteSFX.volume <= 0.01f)
        {
            _fonteSFX.volume = 0.72f;
        }
    }

    public void TocarSFX(AudioClip clip, float variacaoPitch = 0.08f, float volumeScale = 1f)
    {
        if (clip == null) return;
        GarantirFonteSFX();
        if (_fonteSFX == null) return;

        float offset = variacaoPitch > 0f ? Random.Range(-variacaoPitch, variacaoPitch) : 0f;
        _fonteSFX.pitch = Mathf.Clamp(1f + offset, 0.75f, 1.30f);
        _fonteSFX.PlayOneShot(clip, Mathf.Clamp01(volumeScale));
    }

    public void TocarColeta() => TocarSFX(_sfxColeta, 0.10f, 0.78f);
    public void TocarMinerar() => TocarSFX(_sfxMinerar, 0.10f, 0.82f);
    public void TocarInimigoHit() => TocarSFX(_sfxInimigoHit, 0.08f, 0.85f);
    public void TocarCura() => TocarSFX(_sfxCura, 0.04f, 0.85f);
    public void TocarCraft() => TocarSFX(_sfxCraftPonte, 0.05f, 0.88f);
    public void TocarCaldeirao() => TocarSFX(_sfxCaldeirao, 0.06f, 0.88f);
    public void TocarBotao() => TocarSFX(_sfxBotao, 0.04f, 0.65f);
    public void TocarVitoria() => TocarSFX(_sfxVitoria, 0f, 0.95f);
    public void TocarDerrota() => TocarSFX(_sfxDerrota, 0f, 0.90f);
    public void TocarDash() => TocarSFX(_sfxDash, 0.08f, 0.80f);
    public void TocarExplosaoBomba() => TocarSFX(_sfxBombaExplosao, 0.06f, 0.95f);
    public void TocarEscudoAtivar() => TocarSFX(_sfxEscudoAtivar, 0.04f, 0.84f);
    public void TocarEscudoAbsorver() => TocarSFX(_sfxEscudoAtivar, 0.12f, 0.92f);
    public void TocarEscudoQuebrar() => TocarSFX(_sfxEscudoQuebrar, 0.06f, 0.90f);
    public void TocarBossRugido() => TocarSFX(_sfxBossRugido, 0.04f, 0.96f);
}
