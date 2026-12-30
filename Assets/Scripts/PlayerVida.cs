using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PlayerVida : MonoBehaviour
{
    public static PlayerVida Instance { get; private set; }

    public static event Action<int, int> OnVidaAlterada;
    public static event Action OnPlayerMorreu;
    public static event Action<int> OnEscudoAlterado;

    [SerializeField] private int _vidaMaxima = 5;
    [SerializeField] private float _tempoInvencivel = 1.0f;

    [Header("Escudo Elemental")]
    [SerializeField] private Transform _auraEscudo;
    [SerializeField] private Sprite _spriteAuraEscudo;

    private int _vidaMaximaBase;
    private int _vidaAtual;
    private int _cargasEscudo;
    private bool _invencivel;
    private float _ultimoAvisoEsquiva = -10f;
    private SpriteRenderer _spriteRenderer;
    private SpriteRenderer _srAuraEscudo;
    private PlayerAudio _playerAudio;
    private PlayerMovement _playerMovement;
    private Color _corOriginal;
    private Coroutine _rotinaInvencibilidade;

    public int VidaAtual => _vidaAtual;
    public int VidaMaxima => _vidaMaxima;
    public int CargasEscudo => _cargasEscudo;
    public bool EscudoAtivo => _cargasEscudo > 0;
    public bool EstaMorto => _vidaAtual <= 0;
    public bool EstaVidaCheia => _vidaAtual >= _vidaMaxima;
    public bool EstaInvencivel => _invencivel;
    public bool EstaEmDash => _playerMovement != null && _playerMovement.EstaEmDash;

    private void Awake()
    {
        Instance = this;
        _vidaMaximaBase = Mathf.Max(1, _vidaMaxima);
        _vidaMaxima = _vidaMaximaBase + SaveManager.BonusVidaMaxima;
        _vidaAtual = _vidaMaxima;
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _playerMovement = GetComponent<PlayerMovement>();
        _playerAudio = PlayerAudio.ObterOuAdicionar(gameObject);
        if (_spriteRenderer != null)
        {
            _corOriginal = _spriteRenderer.color;
        }

        GarantirAuraEscudo();
        AtualizarVisualEscudo();
    }

    private void OnEnable()
    {
        SaveManager.OnUpgradeComprado += AoComprarUpgrade;
    }

    private void OnDisable()
    {
        SaveManager.OnUpgradeComprado -= AoComprarUpgrade;
    }

    private void Start()
    {
        int novaMax = _vidaMaximaBase + SaveManager.BonusVidaMaxima;
        if (novaMax != _vidaMaxima)
        {
            _vidaMaxima = novaMax;
            _vidaAtual = _vidaMaxima;
        }
        OnVidaAlterada?.Invoke(_vidaAtual, _vidaMaxima);
        OnEscudoAlterado?.Invoke(_cargasEscudo);
    }

    private void AoComprarUpgrade(TipoUpgrade tipo, int _)
    {
        if (tipo != TipoUpgrade.Vigor || EstaMorto) return;

        int antigaMax = _vidaMaxima;
        _vidaMaxima = _vidaMaximaBase + SaveManager.BonusVidaMaxima;
        int ganho = Mathf.Max(0, _vidaMaxima - antigaMax);
        if (ganho > 0)
        {
            _vidaAtual = Mathf.Min(_vidaMaxima, _vidaAtual + ganho);
            OnVidaAlterada?.Invoke(_vidaAtual, _vidaMaxima);
        }
    }

    private void Update()
    {
        if (_cargasEscudo <= 0 || _auraEscudo == null || !_auraEscudo.gameObject.activeSelf) return;

        float pulso = 1.08f + Mathf.Sin(Time.time * 5.2f) * 0.06f;
        _auraEscudo.localScale = new Vector3(pulso, pulso, 1f);
        _auraEscudo.Rotate(0f, 0f, 38f * Time.deltaTime);

        if (_srAuraEscudo != null && _spriteRenderer != null)
        {
            _srAuraEscudo.sortingOrder = _spriteRenderer.sortingOrder + 1;
            float alpha = _cargasEscudo >= 2
                ? 0.72f + Mathf.Sin(Time.time * 6f) * 0.10f
                : 0.48f + Mathf.Sin(Time.time * 10f) * 0.14f;
            _srAuraEscudo.color = _cargasEscudo >= 2
                ? new Color(0.55f, 0.96f, 1f, alpha)
                : new Color(0.95f, 0.88f, 0.48f, alpha);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public bool AtivarEscudoElemental(int cargas = 2)
    {
        if (EstaMorto) return false;
        int meta = Mathf.Max(1, cargas);
        if (_cargasEscudo >= meta)
        {
            RecursoMineravel.EmitirAviso("Escudo Elemental já está com carga máxima!");
            return false;
        }

        _cargasEscudo = meta;
        if (_playerMovement != null)
        {
            _playerMovement.LimparLentidao();
        }

        GarantirAuraEscudo();
        AtualizarVisualEscudo();
        OnEscudoAlterado?.Invoke(_cargasEscudo);

        SFXManager.Instance?.TocarEscudoAtivar();
        EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(0.36f, 0.94f, 1f, 1f), 16, 2.8f);
        EfeitosVisuais2D.CriarTextoFlutuante(transform.position, $"Escudo ({_cargasEscudo} hits)!", new Color(0.45f, 0.96f, 1f, 1f));
        RecursoMineravel.EmitirAviso($"Escudo Elemental ativo! Absorve os próximos {_cargasEscudo} hits.");
        return true;
    }

    public void TomarDano(int quantidade)
    {
        if (quantidade <= 0 || _invencivel || EstaMorto) return;

        if (EstaEmDash)
        {
            if (Time.time - _ultimoAvisoEsquiva >= 0.35f)
            {
                _ultimoAvisoEsquiva = Time.time;
                EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(0.45f, 0.96f, 1f, 1f), 8, 2.4f);
                EfeitosVisuais2D.CriarTextoFlutuante(transform.position, "Esquiva!", new Color(0.55f, 0.98f, 1f, 1f));
            }
            return;
        }

        if (_cargasEscudo > 0)
        {
            _cargasEscudo = Mathf.Max(0, _cargasEscudo - 1);
            OnEscudoAlterado?.Invoke(_cargasEscudo);
            AtualizarVisualEscudo();

            if (_cargasEscudo > 0)
            {
                SFXManager.Instance?.TocarEscudoAbsorver();
                EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(0.35f, 0.95f, 1f, 1f), 14, 2.8f);
                EfeitosVisuais2D.CriarTextoFlutuante(transform.position, $"Escudo! ({_cargasEscudo})", new Color(0.48f, 0.96f, 1f, 1f));
            }
            else
            {
                SFXManager.Instance?.TocarEscudoQuebrar();
                EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(0.65f, 0.98f, 1f, 1f), 22, 3.8f);
                EfeitosVisuais2D.CriarOndaExplosao(transform.position, 1.3f, new Color(0.42f, 0.94f, 1f, 0.8f), 0.22f);
                EfeitosVisuais2D.CriarTextoFlutuante(transform.position, "Escudo Quebrou!", new Color(0.76f, 0.94f, 1f, 1f));
                RecursoMineravel.EmitirAviso("Seu Escudo Elemental quebrou!");
            }

            if (_rotinaInvencibilidade != null)
            {
                StopCoroutine(_rotinaInvencibilidade);
            }
            _rotinaInvencibilidade = StartCoroutine(RotinaGraceEscudo());
            return;
        }

        _vidaAtual = Mathf.Max(0, _vidaAtual - quantidade);
        (_playerAudio ??= PlayerAudio.ObterOuAdicionar(gameObject))?.PlayHurtSound();
        OnVidaAlterada?.Invoke(_vidaAtual, _vidaMaxima);

        if (_vidaAtual <= 0)
        {
            if (_rotinaInvencibilidade != null)
            {
                StopCoroutine(_rotinaInvencibilidade);
                _rotinaInvencibilidade = null;
            }
            _invencivel = false;
            _cargasEscudo = 0;
            AtualizarVisualEscudo();
            OnEscudoAlterado?.Invoke(0);
            if (_spriteRenderer != null)
            {
                _spriteRenderer.color = new Color(1f, 0.3f, 0.3f, 1f);
            }
            OnPlayerMorreu?.Invoke();
            return;
        }

        if (_rotinaInvencibilidade != null)
        {
            StopCoroutine(_rotinaInvencibilidade);
        }
        _rotinaInvencibilidade = StartCoroutine(RotinaPiscarInvencivel());
    }

    public void RecuperarVida(int quantidade)
    {
        if (quantidade <= 0 || EstaMorto || EstaVidaCheia) return;

        _vidaAtual = Mathf.Min(_vidaMaxima, _vidaAtual + quantidade);
        OnVidaAlterada?.Invoke(_vidaAtual, _vidaMaxima);
    }

    private void GarantirAuraEscudo()
    {
        if (_auraEscudo == null)
        {
            _auraEscudo = transform.Find("AuraEscudo");
        }

        if (_auraEscudo == null)
        {
            GameObject go = new GameObject("AuraEscudo");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0f, -0.05f, 0f);
            _auraEscudo = go.transform;
        }

        _srAuraEscudo = _auraEscudo.GetComponent<SpriteRenderer>();
        if (_srAuraEscudo == null)
        {
            _srAuraEscudo = _auraEscudo.gameObject.AddComponent<SpriteRenderer>();
        }

        if (_srAuraEscudo.sprite == null && _spriteAuraEscudo != null)
        {
            _srAuraEscudo.sprite = _spriteAuraEscudo;
        }
    }

    private void AtualizarVisualEscudo()
    {
        if (_auraEscudo != null)
        {
            _auraEscudo.gameObject.SetActive(_cargasEscudo > 0);
        }
    }

    private IEnumerator RotinaGraceEscudo()
    {
        _invencivel = true;
        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = new Color(0.75f, 0.96f, 1f, 1f);
        }
        yield return new WaitForSeconds(0.12f);
        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = _corOriginal;
        }
        yield return new WaitForSeconds(0.33f);
        _invencivel = false;
        _rotinaInvencibilidade = null;
    }

    private IEnumerator RotinaPiscarInvencivel()
    {
        _invencivel = true;
        float tempoDecorrido = 0f;
        float intervaloPisca = 0.1f;
        bool vermelho = true;

        while (tempoDecorrido < _tempoInvencivel)
        {
            if (_spriteRenderer != null)
            {
                _spriteRenderer.color = vermelho ? new Color(1f, 0.25f, 0.25f, 1f) : _corOriginal;
            }
            vermelho = !vermelho;
            yield return new WaitForSeconds(intervaloPisca);
            tempoDecorrido += intervaloPisca;
        }

        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = _corOriginal;
        }
        _invencivel = false;
        _rotinaInvencibilidade = null;
    }
}
