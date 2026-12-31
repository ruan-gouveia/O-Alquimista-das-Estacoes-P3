using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(SpriteRenderer))]
public class ChefeGolemMagma : MonoBehaviour
{
    public static event Action<string, int, int, int> OnBossEstadoAlterado;
    public static event Action OnBossCombateEncerrado;

    private enum EstadoBoss
    {
        Patrulha,
        Perseguicao,
        TelegrafoSismico,
        TransicaoFase2,
        TelegrafoInvestida,
        ExecutandoInvestida,
        TelegrafoErupcao,
        Recuperacao
    }

    [Header("Identidade e Atributos")]
    [SerializeField] private string _nomeBoss = "GOLEM DE MAGMA • GUARDIÃO DA CALDEIRA";
    [SerializeField] private int _vidaMaxima = 20;
    [SerializeField] private int _danoContato = 2;
    [SerializeField] private int _danoSismico = 2;
    [SerializeField] private float _velocidadeFase1 = 1.85f;
    [SerializeField] private float _velocidadeFase2 = 2.35f;
    [SerializeField] private float _raioAtivacaoArena = 7.8f;
    [SerializeField] private float _raioDesativacao = 14.5f;
    [SerializeField] private float _tempoRecargaContato = 1.15f;

    [Header("Ataques Telegrafados")]
    [SerializeField] private float _raioGolpeSismico = 2.6f;
    [SerializeField] private float _duracaoTelegrafoSismico = 0.85f;
    [SerializeField] private float _duracaoRecuperacaoFase1 = 1.0f;
    [SerializeField] private float _duracaoTelegrafoInvestida = 0.65f;
    [SerializeField] private float _duracaoInvestida = 0.42f;
    [SerializeField] private float _velocidadeInvestida = 10.5f;
    [SerializeField] private float _duracaoTelegrafoErupcao = 0.90f;
    [SerializeField] private float _duracaoRecuperacaoFase2 = 1.1f;
    [SerializeField] private float _cooldownEntreEspeciaisFase1 = 2.6f;
    [SerializeField] private float _cooldownEntreEspeciaisFase2 = 2.0f;

    [Header("Prefabs e Recompensas")]
    [SerializeField] private GameObject _prefabBolaFogo;
    [SerializeField] private GameObject _prefabDropEssencia;
    [SerializeField] private int _quantidadeDropEssencia = 4;
    [SerializeField] private int _recompensaEssenciasPuras = 3;

    private int _vidaAtual;
    private int _faseAtual = 1;
    private bool _combateAtivo;
    private bool _invulneravel;
    private bool _proximoEspecialEhInvestida = true;

    private Rigidbody2D _rb;
    private SpriteRenderer _sr;
    private LuzPulsante2D _luzChefe;
    private Color _corBase = Color.white;
    private Transform _alvoPlayer;
    private Vector2 _posicaoInicial;
    private Vector2 _pontoPatrulha;
    private float _proximaTrocaPatrulha;

    private EstadoBoss _estado = EstadoBoss.Patrulha;
    private float _fimEstado;
    private float _proximoEspecial;
    private float _proximoContatoPermitido;
    private float _proximaFaiscaInvestida;
    private Vector2 _direcaoInvestida = Vector2.down;
    private Coroutine _rotinaPisca;

    private GameObject _marcadorChao;
    private SpriteRenderer _srMarcadorChao;
    private static Sprite _spriteDiscoTelegrafo;
    private static Sprite _spriteFaixaTelegrafo;

    public int VidaAtual => _vidaAtual;
    public int VidaMaxima => _vidaMaxima;
    public int FaseAtual => _faseAtual;
    public bool CombateAtivo => _combateAtivo;
    public bool TelegrafoAtivo => _marcadorChao != null && _marcadorChao.activeSelf;

    private void Awake()
    {
        _vidaMaxima = Mathf.Max(4, _vidaMaxima);
        _vidaAtual = _vidaMaxima;
        _rb = GetComponent<Rigidbody2D>();
        if (_rb != null)
        {
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }
        _sr = GetComponent<SpriteRenderer>();
        if (_sr != null) _corBase = _sr.color;
        _luzChefe = GetComponentInChildren<LuzPulsante2D>(true);
        _posicaoInicial = transform.position;
        _pontoPatrulha = _posicaoInicial;
        CriarMarcadorTelegrafo();
    }

    private void Start()
    {
        _posicaoInicial = transform.position;
        EscolherPontoPatrulha();
        LocalizarPlayer();
    }

    private void OnDestroy()
    {
        if (_marcadorChao != null) Destroy(_marcadorChao);
        if (_combateAtivo)
        {
            OnBossCombateEncerrado?.Invoke();
        }
    }

    private void FixedUpdate()
    {
        if (_vidaAtual <= 0) return;
        if (_alvoPlayer == null) LocalizarPlayer();

        if (!_combateAtivo)
        {
            if (_alvoPlayer != null && Vector2.Distance(transform.position, _alvoPlayer.position) <= _raioAtivacaoArena)
            {
                AtivarCombate();
                return;
            }
            ExecutarPatrulha();
            return;
        }

        if (_alvoPlayer != null &&
            _estado == EstadoBoss.Perseguicao &&
            Vector2.Distance(transform.position, _alvoPlayer.position) > _raioDesativacao &&
            Vector2.Distance(transform.position, _posicaoInicial) < 5f)
        {
            EncerrarCombateSemDerrota();
            return;
        }

        AtualizarMaquinaEstados();
    }

    private void Update()
    {
        if (_marcadorChao == null || !_marcadorChao.activeSelf || _srMarcadorChao == null) return;

        float pulso = 0.50f + Mathf.PingPong(Time.time * 4.5f, 0.35f);
        _srMarcadorChao.color = _faseAtual == 2
            ? new Color(1f, 0.28f, 0.10f, pulso)
            : new Color(1f, 0.45f, 0.12f, pulso);
    }

    public void AtivarCombate()
    {
        if (_combateAtivo || _vidaAtual <= 0) return;
        _combateAtivo = true;
        _estado = EstadoBoss.Perseguicao;
        _proximoEspecial = Time.time + 1.4f;
        SFXManager.Instance?.TocarBossRugido();
        CameraFollow.AcionarTremor(0.22f, 0.16f);
        NotificarHUD();
    }

    private void EncerrarCombateSemDerrota()
    {
        _combateAtivo = false;
        _estado = EstadoBoss.Patrulha;
        OcultarTelegrafo();
        _rb.linearVelocity = Vector2.zero;
        OnBossCombateEncerrado?.Invoke();
    }

    private void AtualizarMaquinaEstados()
    {
        switch (_estado)
        {
            case EstadoBoss.Perseguicao:
                ProcessarPerseguicao();
                break;

            case EstadoBoss.TelegrafoSismico:
                _rb.linearVelocity = Vector2.zero;
                PiscarPreparacao(new Color(1f, 0.56f, 0.16f, 1f));
                if (Time.time >= _fimEstado)
                {
                    ExecutarGolpeSismico();
                }
                break;

            case EstadoBoss.TransicaoFase2:
                _rb.linearVelocity = Vector2.zero;
                PiscarPreparacao(new Color(1f, 0.32f, 0.12f, 1f));
                if (Time.time >= _fimEstado)
                {
                    FinalizarTransicaoFase2();
                }
                break;

            case EstadoBoss.TelegrafoInvestida:
                _rb.linearVelocity = Vector2.zero;
                PiscarPreparacao(new Color(1f, 0.80f, 0.22f, 1f));
                if (Time.time >= _fimEstado)
                {
                    IniciarExecutandoInvestida();
                }
                break;

            case EstadoBoss.ExecutandoInvestida:
                _rb.linearVelocity = _direcaoInvestida * _velocidadeInvestida;
                if (Time.time >= _proximaFaiscaInvestida)
                {
                    _proximaFaiscaInvestida = Time.time + 0.05f;
                    EfeitosVisuais2D.CriarBurstParticulas(transform.position + Vector3.down * 0.25f, new Color(1f, 0.52f, 0.12f, 1f), 4, 2.2f);
                }
                if (Time.time >= _fimEstado)
                {
                    EntrarRecuperacao(_duracaoRecuperacaoFase2);
                }
                break;

            case EstadoBoss.TelegrafoErupcao:
                _rb.linearVelocity = Vector2.zero;
                PiscarPreparacao(new Color(1f, 0.42f, 0.12f, 1f));
                if (Time.time >= _fimEstado)
                {
                    ExecutarErupcaoRadial();
                }
                break;

            case EstadoBoss.Recuperacao:
                _rb.linearVelocity = Vector2.zero;
                if (Time.time >= _fimEstado)
                {
                    _estado = EstadoBoss.Perseguicao;
                    _proximoEspecial = Time.time + (_faseAtual == 1 ? _cooldownEntreEspeciaisFase1 : _cooldownEntreEspeciaisFase2);
                }
                break;
        }
    }

    private void ProcessarPerseguicao()
    {
        if (_alvoPlayer == null)
        {
            _rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 diff = (Vector2)_alvoPlayer.position - (Vector2)transform.position;
        float dist = diff.magnitude;
        Vector2 dir = dist > 0.01f ? (diff / dist) : Vector2.down;

        float vel = _faseAtual == 1 ? _velocidadeFase1 : _velocidadeFase2;
        _rb.linearVelocity = dir * vel;
        AtualizarFlip(dir.x);

        if (Time.time >= _proximoEspecial && dist <= 7.2f)
        {
            if (_faseAtual == 1)
            {
                IniciarTelegrafoSismico();
            }
            else
            {
                if (_proximoEspecialEhInvestida)
                {
                    IniciarTelegrafoInvestida(dir);
                }
                else
                {
                    IniciarTelegrafoErupcao();
                }
                _proximoEspecialEhInvestida = !_proximoEspecialEhInvestida;
            }
        }
    }

    public void IniciarTelegrafoSismico()
    {
        _estado = EstadoBoss.TelegrafoSismico;
        _fimEstado = Time.time + _duracaoTelegrafoSismico;
        _rb.linearVelocity = Vector2.zero;
        MostrarTelegrafoCircular(transform.position, _raioGolpeSismico);
    }

    private void ExecutarGolpeSismico()
    {
        OcultarTelegrafo();
        RestaurarCorSprite();

        // Dano em área no raio sísmico
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, _raioGolpeSismico);
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i] == null) continue;
            PlayerVida pv = hits[i].GetComponent<PlayerVida>();
            if (pv == null && hits[i].CompareTag("Player")) pv = PlayerVida.Instance;
            if (pv != null && !pv.EstaMorto)
            {
                pv.TomarDano(_danoSismico);
                break;
            }
        }

        // 4 bolas de fogo em cruz (N/S/L/O)
        Vector2[] cruz = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };
        for (int i = 0; i < cruz.Length; i++)
        {
            DispararBolaFogo(cruz[i]);
        }

        SFXManager.Instance?.TocarExplosaoBomba();
        CameraFollow.AcionarTremor(0.22f, 0.22f);
        EfeitosVisuais2D.CriarOndaExplosao(transform.position, _raioGolpeSismico, new Color(1f, 0.45f, 0.12f, 0.90f), 0.28f);
        EfeitosVisuais2D.CriarFlashLuz2D(transform.position, new Color(1f, 0.55f, 0.16f, 1f), 1.6f, 4.0f, 0.26f);
        EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(1f, 0.52f, 0.14f, 1f), 20, 3.8f);

        EntrarRecuperacao(_duracaoRecuperacaoFase1);
    }

    private void IniciarTransicaoFase2()
    {
        _faseAtual = 2;
        _invulneravel = true;
        _estado = EstadoBoss.TransicaoFase2;
        _fimEstado = Time.time + 0.80f;
        _rb.linearVelocity = Vector2.zero;
        OcultarTelegrafo();

        _corBase = new Color(1f, 0.68f, 0.52f, 1f);
        if (_luzChefe != null)
        {
            _luzChefe.DefinirCorOverride(true, new Color(1f, 0.34f, 0.10f, 1f));
            _luzChefe.DefinirMultiplicador(1.85f, 2.2f, 1.38f);
        }

        SFXManager.Instance?.TocarBossRugido();
        CameraFollow.AcionarTremor(0.45f, 0.26f);
        EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(1f, 0.38f, 0.10f, 1f), 28, 4.4f);
        EfeitosVisuais2D.CriarFlashLuz2D(transform.position, new Color(1f, 0.42f, 0.12f, 1f), 2.1f, 5.0f, 0.40f);
        EfeitosVisuais2D.CriarTextoFlutuante(transform.position + Vector3.up * 0.8f, "FÚRIA VULCÂNICA!", new Color(1f, 0.52f, 0.16f, 1f));
        RecursoMineravel.EmitirAviso("O Golem de Magma entrou em FÚRIA VULCÂNICA!");
        NotificarHUD();
    }

    private void FinalizarTransicaoFase2()
    {
        _invulneravel = false;
        RestaurarCorSprite();
        _estado = EstadoBoss.Perseguicao;
        _proximoEspecial = Time.time + 0.9f;
    }

    public void IniciarTelegrafoInvestida(Vector2 direcao)
    {
        _estado = EstadoBoss.TelegrafoInvestida;
        _fimEstado = Time.time + _duracaoTelegrafoInvestida;
        _direcaoInvestida = direcao.sqrMagnitude > 0.001f ? direcao.normalized : Vector2.down;
        _rb.linearVelocity = Vector2.zero;
        AtualizarFlip(_direcaoInvestida.x);
        MostrarTelegrafoLinha(transform.position, _direcaoInvestida, _velocidadeInvestida * _duracaoInvestida);
    }

    private void IniciarExecutandoInvestida()
    {
        OcultarTelegrafo();
        RestaurarCorSprite();
        _estado = EstadoBoss.ExecutandoInvestida;
        _fimEstado = Time.time + _duracaoInvestida;
        _proximaFaiscaInvestida = 0f;
        SFXManager.Instance?.TocarDash();
        EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(1f, 0.65f, 0.18f, 1f), 14, 3.2f);
    }

    public void IniciarTelegrafoErupcao()
    {
        _estado = EstadoBoss.TelegrafoErupcao;
        _fimEstado = Time.time + _duracaoTelegrafoErupcao;
        _rb.linearVelocity = Vector2.zero;
        MostrarTelegrafoCircular(transform.position, 2.2f);
    }

    private void ExecutarErupcaoRadial()
    {
        OcultarTelegrafo();
        RestaurarCorSprite();

        const int qtd = 8;
        float passo = 360f / qtd;
        for (int i = 0; i < qtd; i++)
        {
            float rad = (i * passo) * Mathf.Deg2Rad;
            DispararBolaFogo(new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)));
        }

        SFXManager.Instance?.TocarExplosaoBomba();
        CameraFollow.AcionarTremor(0.24f, 0.22f);
        EfeitosVisuais2D.CriarOndaExplosao(transform.position, 2.4f, new Color(1f, 0.42f, 0.12f, 0.90f), 0.28f);
        EfeitosVisuais2D.CriarFlashLuz2D(transform.position, new Color(1f, 0.48f, 0.12f, 1f), 1.8f, 4.4f, 0.28f);
        EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(1f, 0.45f, 0.12f, 1f), 24, 4.0f);

        EntrarRecuperacao(_duracaoRecuperacaoFase2);
    }

    private void EntrarRecuperacao(float duracao)
    {
        _estado = EstadoBoss.Recuperacao;
        _fimEstado = Time.time + Mathf.Max(0.4f, duracao);
        _rb.linearVelocity = Vector2.zero;
        OcultarTelegrafo();
        RestaurarCorSprite();
    }

    public void ReceberDano(int dano, Vector2 direcaoEmpurrao, float multiplicadorKnockback = 1f)
    {
        if (_vidaAtual <= 0) return;

        if (!_combateAtivo)
        {
            AtivarCombate();
        }

        if (_invulneravel)
        {
            EfeitosVisuais2D.CriarTextoFlutuante(transform.position + Vector3.up * 0.6f, "Imune!", new Color(1f, 0.82f, 0.42f, 1f));
            return;
        }

        int danoAplicado = Mathf.Max(1, dano);
        _vidaAtual = Mathf.Max(0, _vidaAtual - danoAplicado);
        SFXManager.Instance?.TocarInimigoHit();

        EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(1f, 0.48f, 0.16f, 1f), 10, 2.8f);
        EfeitosVisuais2D.CriarTextoFlutuante(transform.position + Vector3.up * 0.55f, $"-{danoAplicado}", new Color(1f, 0.84f, 0.32f, 1f));

        if (_vidaAtual <= 0)
        {
            DerrotarBoss();
            return;
        }

        NotificarHUD();

        if (_faseAtual == 1 && _vidaAtual <= (_vidaMaxima / 2))
        {
            IniciarTransicaoFase2();
            return;
        }

        if (_rotinaPisca != null) StopCoroutine(_rotinaPisca);
        _rotinaPisca = StartCoroutine(RotinaPiscarDano());
    }

    private void DerrotarBoss()
    {
        OcultarTelegrafo();
        _combateAtivo = false;

        SFXManager.Instance?.TocarBossRugido();
        SFXManager.Instance?.TocarExplosaoBomba();
        CameraFollow.AcionarTremor(0.45f, 0.30f);
        EfeitosVisuais2D.CriarExplosaoArea(transform.position, 3.0f);
        EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(1f, 0.46f, 0.12f, 1f), 32, 4.8f);
        EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(1f, 0.90f, 0.34f, 1f), 20, 4.0f);

        if (_prefabDropEssencia != null)
        {
            for (int i = 0; i < _quantidadeDropEssencia; i++)
            {
                Vector2 off = UnityEngine.Random.insideUnitCircle * 0.75f;
                Instantiate(_prefabDropEssencia, transform.position + (Vector3)off, _prefabDropEssencia.transform.rotation);
            }
        }

        SaveManager.GarantirInstancia().AdicionarEssenciasPuras(_recompensaEssenciasPuras);
        EfeitosVisuais2D.CriarTextoFlutuante(transform.position + Vector3.up * 0.75f, $"+{_recompensaEssenciasPuras} Essências Puras!", new Color(1f, 0.92f, 0.38f, 1f));
        RecursoMineravel.EmitirAviso($"Golem de Magma derrotado! +{_recompensaEssenciasPuras} Essências Puras");

        OnBossCombateEncerrado?.Invoke();
        Destroy(gameObject);
    }

    private void DispararBolaFogo(Vector2 direcao)
    {
        if (_prefabBolaFogo == null) return;
        Vector3 posSpawn = transform.position + (Vector3)(direcao.normalized * 0.65f);
        GameObject go = Instantiate(_prefabBolaFogo, posSpawn, Quaternion.identity);
        ProjetilInimigo proj = go.GetComponent<ProjetilInimigo>();
        if (proj != null)
        {
            proj.Inicializar(direcao, _danoContato);
        }
    }

    private void ExecutarPatrulha()
    {
        if (Time.time >= _proximaTrocaPatrulha) EscolherPontoPatrulha();

        Vector2 diff = _pontoPatrulha - (Vector2)transform.position;
        if (diff.sqrMagnitude <= 0.12f)
        {
            _rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 dir = diff.normalized;
        _rb.linearVelocity = dir * (_velocidadeFase1 * 0.45f);
        AtualizarFlip(dir.x);
    }

    private void EscolherPontoPatrulha()
    {
        _pontoPatrulha = _posicaoInicial + (UnityEngine.Random.insideUnitCircle * 1.4f);
        _proximaTrocaPatrulha = Time.time + UnityEngine.Random.Range(2.4f, 4.0f);
    }

    private void NotificarHUD()
    {
        OnBossEstadoAlterado?.Invoke(_nomeBoss, _vidaAtual, _vidaMaxima, _faseAtual);
    }

    private void AtualizarFlip(float dirX)
    {
        if (_sr == null) return;
        if (dirX < -0.05f) _sr.flipX = true;
        else if (dirX > 0.05f) _sr.flipX = false;
    }

    private void LocalizarPlayer()
    {
        if (PlayerVida.Instance != null)
        {
            _alvoPlayer = PlayerVida.Instance.transform;
            return;
        }
        PlayerMovement pm = FindAnyObjectByType<PlayerMovement>();
        if (pm != null) _alvoPlayer = pm.transform;
    }

    private void PiscarPreparacao(Color corAviso)
    {
        if (_sr == null || _rotinaPisca != null) return;
        _sr.color = Mathf.PingPong(Time.time * 14f, 1f) > 0.5f ? corAviso : _corBase;
    }

    private void RestaurarCorSprite()
    {
        if (_sr != null && _rotinaPisca == null) _sr.color = _corBase;
    }

    private IEnumerator RotinaPiscarDano()
    {
        if (_sr != null) _sr.color = Color.white;
        yield return new WaitForSeconds(0.07f);
        if (_sr != null) _sr.color = new Color(1f, 0.25f, 0.20f, 1f);
        yield return new WaitForSeconds(0.07f);
        if (_sr != null) _sr.color = _corBase;
        _rotinaPisca = null;
    }

    private void OnCollisionEnter2D(Collision2D collision) => TentarCausarDanoContato(collision.gameObject);
    private void OnCollisionStay2D(Collision2D collision) => TentarCausarDanoContato(collision.gameObject);

    private void TentarCausarDanoContato(GameObject obj)
    {
        if (Time.time < _proximoContatoPermitido || _vidaAtual <= 0) return;

        PlayerVida pv = obj.GetComponent<PlayerVida>();
        if (pv == null && obj.CompareTag("Player")) pv = PlayerVida.Instance;
        if (pv != null && !pv.EstaMorto)
        {
            if (pv.EstaEmDash)
            {
                pv.TomarDano(_danoContato);
                return;
            }
            _proximoContatoPermitido = Time.time + _tempoRecargaContato;
            pv.TomarDano(_danoContato);
        }
    }

    private void CriarMarcadorTelegrafo()
    {
        _marcadorChao = new GameObject("MarcadorTelegrafoBoss");
        _srMarcadorChao = _marcadorChao.AddComponent<SpriteRenderer>();
        _srMarcadorChao.sortingLayerName = "Default";
        _srMarcadorChao.sortingOrder = -3;
        _marcadorChao.SetActive(false);
    }

    private void MostrarTelegrafoCircular(Vector3 centro, float raio)
    {
        if (_marcadorChao == null || _srMarcadorChao == null) return;
        _srMarcadorChao.sprite = ObterSpriteDiscoTelegrafo();
        _marcadorChao.transform.position = new Vector3(centro.x, centro.y - 0.15f, 0f);
        _marcadorChao.transform.rotation = Quaternion.identity;
        float diametro = raio * 2f;
        _marcadorChao.transform.localScale = new Vector3(diametro, diametro, 1f);
        _marcadorChao.SetActive(true);
    }

    private void MostrarTelegrafoLinha(Vector3 origem, Vector2 direcao, float comprimento)
    {
        if (_marcadorChao == null || _srMarcadorChao == null) return;
        _srMarcadorChao.sprite = ObterSpriteFaixaTelegrafo();
        Vector2 dir = direcao.normalized;
        float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        _marcadorChao.transform.position = origem + (Vector3)(dir * (comprimento * 0.5f));
        _marcadorChao.transform.rotation = Quaternion.Euler(0f, 0f, ang);
        _marcadorChao.transform.localScale = new Vector3(comprimento, 1.15f, 1f);
        _marcadorChao.SetActive(true);
    }

    private void OcultarTelegrafo()
    {
        if (_marcadorChao != null) _marcadorChao.SetActive(false);
    }

    private static Sprite ObterSpriteDiscoTelegrafo()
    {
        if (_spriteDiscoTelegrafo != null) return _spriteDiscoTelegrafo;

        const int tam = 32;
        Texture2D tex = new Texture2D(tam, tam, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        Color32[] px = new Color32[tam * tam];
        for (int y = 0; y < tam; y++)
        {
            for (int x = 0; x < tam; x++)
            {
                float dx = (x - 15.5f) / 15f;
                float dy = (y - 15.5f) / 15f;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                if (r <= 1.0f && r >= 0.84f) px[y * tam + x] = new Color32(255, 255, 255, 235);
                else if (r < 0.84f) px[y * tam + x] = new Color32(255, 255, 255, 86);
            }
        }
        tex.SetPixels32(px);
        tex.Apply();
        _spriteDiscoTelegrafo = Sprite.Create(tex, new Rect(0, 0, tam, tam), new Vector2(0.5f, 0.5f), tam);
        return _spriteDiscoTelegrafo;
    }

    private static Sprite ObterSpriteFaixaTelegrafo()
    {
        if (_spriteFaixaTelegrafo != null) return _spriteFaixaTelegrafo;

        const int w = 32;
        const int h = 16;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        Color32[] px = new Color32[w * h];
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                bool borda = y == 0 || y == h - 1 || x == 0 || x == w - 1;
                px[y * w + x] = borda ? new Color32(255, 255, 255, 235) : new Color32(255, 255, 255, 92);
            }
        }
        tex.SetPixels32(px);
        tex.Apply();
        _spriteFaixaTelegrafo = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), w);
        return _spriteFaixaTelegrafo;
    }
}
