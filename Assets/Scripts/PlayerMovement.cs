using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer))]
public class PlayerMovement : MonoBehaviour
{
    public static event Action OnDashIniciado;

    [SerializeField] private float _velocidade = 5f;

    [Header("Dash Alquímico (Shift Esquerdo)")]
    [SerializeField] private float _velocidadeDash = 14.5f;
    [SerializeField] private float _duracaoDash = 0.18f;
    [SerializeField] private float _cooldownDash = 1.8f;

    [Header("Sprites de Caminhada")]
    [SerializeField] private Sprite _spriteIdle;
    [SerializeField] private Sprite _spriteWalk1;
    [SerializeField] private Sprite _spriteWalk2;
    [SerializeField] private float _fpsCaminhada = 7f;

    private Rigidbody2D _rb;
    private SpriteRenderer _spriteRenderer;
    private AnimadorSprite2D _animador;
    private Vector2 _direcaoInput;
    private float _multiplicadorVelocidade = 1f;
    private float _tempoFimBuffVelocidade;
    private float _multiplicadorLentidao = 1f;
    private float _tempoFimLentidao;
    private Color _corOriginal = Color.white;
    private Vector3 _escalaOriginal = Vector3.one;
    private bool _tinteGeloAtivo;
    private int _contadorZonasGelo;
    private float _proximoRastroVelocidade;
    private float _cronometroWalk;
    private bool _usandoFrame1;

    private Vector2 _direcaoDash = Vector2.down;
    private float _tempoInicioDash = -10f;
    private float _tempoFimDash = -10f;
    private float _proximoDashPermitido = -10f;
    private float _proximoRastroDash;
    private float _proximoFantasmaDash;

    public Vector2 UltimaDirecao { get; private set; } = Vector2.down;
    public bool BuffVelocidadeAtivo => Time.time < _tempoFimBuffVelocidade;
    public float TempoRestanteBuffVelocidade => Mathf.Max(0f, _tempoFimBuffVelocidade - Time.time);
    public bool EstaLento => Time.time < _tempoFimLentidao;
    public bool EmGelo => _contadorZonasGelo > 0;

    public bool EstaEmDash => Time.time < _tempoFimDash;
    public bool DashPronto => !EstaEmDash && Time.time >= _proximoDashPermitido;
    public float CooldownDash => Mathf.Max(0.4f, _cooldownDash - SaveManager.ReducaoCooldownDash);
    public float TempoRestanteCooldownDash => Mathf.Max(0f, _proximoDashPermitido - Time.time);
    public float ProgressoCooldownDash01
    {
        get
        {
            if (DashPronto) return 1f;
            float duracaoTotal = Mathf.Max(0.05f, CooldownDash);
            float decorrido = Time.time - _tempoInicioDash;
            return Mathf.Clamp01(decorrido / duracaoTotal);
        }
    }

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        if (_rb != null)
        {
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animador = GetComponent<AnimadorSprite2D>();
        _escalaOriginal = transform.localScale;
        if (_spriteRenderer != null)
        {
            _corOriginal = _spriteRenderer.color;
            if (_spriteIdle == null) _spriteIdle = _spriteRenderer.sprite;
        }
    }

    private void Start()
    {
        LuzPulsante2D luzPlayer = GetComponentInChildren<LuzPulsante2D>(true);
        if (luzPlayer != null && TemaEstacao.Instance != null && TemaEstacao.Instance.IndiceIlha == 5)
        {
            luzPlayer.DefinirMultiplicador(1.75f, 1.1f, 1.25f);
        }
    }

    private void Update()
    {
        if (Time.timeScale <= 0f) return;

        if (Time.time >= _tempoFimBuffVelocidade)
        {
            _multiplicadorVelocidade = 1f;
        }
        else if (!EstaEmDash && _direcaoInput.sqrMagnitude > 0.05f && Time.time >= _proximoRastroVelocidade)
        {
            _proximoRastroVelocidade = Time.time + 0.12f;
            EfeitosVisuais2D.CriarBurstParticulas(
                transform.position + new Vector3(0f, -0.38f, 0f),
                new Color(0.32f, 0.96f, 1f, 0.9f),
                3,
                1.2f
            );
        }

        if (Time.time >= _tempoFimLentidao)
        {
            _multiplicadorLentidao = 1f;
        }
        AtualizarTintLentidao();

        LerInput();
        AtualizarEfeitosDash();
        AtualizarOrientacaoVisual();
        AtualizarAnimacaoFrames();
    }

    private void FixedUpdate()
    {
        if (EstaEmDash)
        {
            _rb.linearVelocity = _direcaoDash * _velocidadeDash;
            return;
        }

        Vector2 alvo = _direcaoInput * (_velocidade * _multiplicadorVelocidade * _multiplicadorLentidao);
        if (EmGelo)
        {
            float taxa = _direcaoInput.sqrMagnitude > 0.01f ? 4.2f : 2.6f;
            _rb.linearVelocity = Vector2.Lerp(_rb.linearVelocity, alvo, Mathf.Clamp01(taxa * Time.fixedDeltaTime));
        }
        else
        {
            _rb.linearVelocity = alvo;
        }
    }

    public bool TentarIniciarDash()
    {
        if (Time.timeScale <= 0f || BancadaCraft.PainelAberto || NPCMentorAlquimico.PainelAberto) return false;
        if (PlayerVida.Instance != null && PlayerVida.Instance.EstaMorto) return false;
        if (!DashPronto) return false;

        Vector2 dir = _direcaoInput.sqrMagnitude > 0.01f
            ? _direcaoInput.normalized
            : (UltimaDirecao.sqrMagnitude > 0.01f ? UltimaDirecao.normalized : Vector2.down);

        _direcaoDash = dir;
        UltimaDirecao = dir;
        _tempoInicioDash = Time.time;
        _tempoFimDash = Time.time + Mathf.Max(0.08f, _duracaoDash);
        _proximoDashPermitido = _tempoInicioDash + Mathf.Max(0.25f, CooldownDash);
        _proximoRastroDash = 0f;
        _proximoFantasmaDash = 0f;

        Color corDash = ObterCorDashSazonal();
        EfeitosVisuais2D.CriarBurstParticulas(transform.position + new Vector3(0f, -0.18f, 0f), corDash, 10, 2.8f);
        SFXManager.Instance?.TocarDash();
        OnDashIniciado?.Invoke();
        return true;
    }

    private void AtualizarEfeitosDash()
    {
        if (EstaEmDash)
        {
            bool horizontal = Mathf.Abs(_direcaoDash.x) >= Mathf.Abs(_direcaoDash.y);
            Vector3 escalaDash = horizontal
                ? new Vector3(_escalaOriginal.x * 1.22f, _escalaOriginal.y * 0.82f, _escalaOriginal.z)
                : new Vector3(_escalaOriginal.x * 0.84f, _escalaOriginal.y * 1.20f, _escalaOriginal.z);
            transform.localScale = Vector3.Lerp(transform.localScale, escalaDash, Time.deltaTime * 28f);

            Color corDash = ObterCorDashSazonal();
            if (Time.time >= _proximoRastroDash)
            {
                _proximoRastroDash = Time.time + 0.032f;
                Vector3 atras = transform.position - (Vector3)(_direcaoDash * 0.28f) + new Vector3(0f, -0.18f, 0f);
                EfeitosVisuais2D.CriarBurstParticulas(atras, corDash, 4, 1.8f);
            }

            if (_spriteRenderer != null && Time.time >= _proximoFantasmaDash)
            {
                _proximoFantasmaDash = Time.time + 0.055f;
                Color corFantasma = new Color(corDash.r, corDash.g, corDash.b, 0.58f);
                EfeitosVisuais2D.CriarFantasmaDash(
                    _spriteRenderer.sprite,
                    transform.position,
                    transform.localScale,
                    _spriteRenderer.flipX,
                    _spriteRenderer.sortingOrder,
                    corFantasma,
                    0.16f
                );
            }
        }
        else if ((transform.localScale - _escalaOriginal).sqrMagnitude > 0.0001f)
        {
            transform.localScale = Vector3.Lerp(transform.localScale, _escalaOriginal, Time.deltaTime * 20f);
            if ((transform.localScale - _escalaOriginal).sqrMagnitude <= 0.0004f)
            {
                transform.localScale = _escalaOriginal;
            }
        }
    }

    private Color ObterCorDashSazonal()
    {
        if (TemaEstacao.Instance != null)
        {
            string nome = TemaEstacao.Instance.NomeEstacao ?? string.Empty;
            if (nome.Contains("Verão") || nome.Contains("Verao")) return new Color(1f, 0.85f, 0.30f, 1f);
            if (nome.Contains("Outono")) return new Color(1f, 0.66f, 0.24f, 1f);
            if (nome.Contains("Inverno")) return new Color(0.55f, 0.94f, 1f, 1f);
            if (nome.Contains("Vulc")) return new Color(1f, 0.72f, 0.22f, 1f);
        }
        return new Color(0.35f, 0.95f, 1f, 1f);
    }

    public void EntrarZonaGelo()
    {
        _contadorZonasGelo++;
    }

    public void SairZonaGelo()
    {
        _contadorZonasGelo = Mathf.Max(0, _contadorZonasGelo - 1);
    }

    public void AplicarLentidao(float multiplicador, float duracao)
    {
        if (EstaEmDash) return;
        if (PlayerVida.Instance != null && PlayerVida.Instance.EscudoAtivo) return;

        _multiplicadorLentidao = Mathf.Clamp(multiplicador, 0.25f, 1f);
        _tempoFimLentidao = Time.time + Mathf.Max(0.2f, duracao);
        EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(0.55f, 0.92f, 1f, 1f), 10, 2.0f);
    }

    public void LimparLentidao()
    {
        _multiplicadorLentidao = 1f;
        _tempoFimLentidao = 0f;
        AtualizarTintLentidao();
    }

    private void AtualizarTintLentidao()
    {
        if (_spriteRenderer == null) return;
        if (PlayerVida.Instance != null && PlayerVida.Instance.EstaInvencivel) return;

        if (EstaLento)
        {
            _spriteRenderer.color = new Color(0.68f, 0.90f, 1f, 1f);
            _tinteGeloAtivo = true;
        }
        else if (_tinteGeloAtivo)
        {
            _spriteRenderer.color = _corOriginal;
            _tinteGeloAtivo = false;
        }
    }

    public void AtivarVelocidadeExtra(float multiplicador, float duracao)
    {
        _multiplicadorVelocidade = Mathf.Max(1f, multiplicador);
        _tempoFimBuffVelocidade = Time.time + Mathf.Max(1f, duracao);
        EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(0.28f, 0.96f, 1f, 1f), 14, 2.8f);
    }

    private void LerInput()
    {
        Keyboard teclado = Keyboard.current;
        if (teclado == null)
        {
            _direcaoInput = Vector2.zero;
            return;
        }

        float x = 0f;
        float y = 0f;

        if (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed) x -= 1f;
        if (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed) x += 1f;
        if (teclado.sKey.isPressed || teclado.downArrowKey.isPressed) y -= 1f;
        if (teclado.wKey.isPressed || teclado.upArrowKey.isPressed) y += 1f;

        Vector2 bruto = new Vector2(x, y);
        _direcaoInput = bruto.sqrMagnitude > 1f ? bruto.normalized : bruto;

        if (_direcaoInput.sqrMagnitude > 0.0001f)
        {
            UltimaDirecao = _direcaoInput.normalized;
        }

        if (teclado.leftShiftKey.wasPressedThisFrame)
        {
            TentarIniciarDash();
        }
    }

    private void AtualizarOrientacaoVisual()
    {
        if (_spriteRenderer == null) return;

        float refX = EstaEmDash ? _direcaoDash.x : _direcaoInput.x;
        if (refX < -0.01f) _spriteRenderer.flipX = true;
        else if (refX > 0.01f) _spriteRenderer.flipX = false;
    }

    private void AtualizarAnimacaoFrames()
    {
        if (_animador != null) return;
        if (_spriteRenderer == null || _spriteIdle == null) return;

        bool andando = _direcaoInput.sqrMagnitude > 0.01f;
        if (andando && _spriteWalk1 != null && _spriteWalk2 != null)
        {
            float intervalo = 1f / Mathf.Max(1f, _fpsCaminhada * _multiplicadorVelocidade);
            _cronometroWalk += Time.deltaTime;
            if (_cronometroWalk >= intervalo)
            {
                _cronometroWalk = 0f;
                _usandoFrame1 = !_usandoFrame1;
            }
            _spriteRenderer.sprite = _usandoFrame1 ? _spriteWalk1 : _spriteWalk2;
        }
        else
        {
            _cronometroWalk = 0f;
            _spriteRenderer.sprite = _spriteIdle;
        }
    }
}
