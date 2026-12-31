using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(SpriteRenderer))]
public class GeiserLava : MonoBehaviour
{
    private enum EstadoGeiser
    {
        Inativo,
        Aviso,
        Erupcao
    }

    [Header("Sprites do Ciclo")]
    [SerializeField] private Sprite _spriteInativo;
    [SerializeField] private Sprite _spriteAviso;
    [SerializeField] private Sprite _spriteErupcao;

    [Header("Tempos e Dano")]
    [SerializeField] private float _duracaoInativo = 4.5f;
    [SerializeField] private float _duracaoAviso = 1.6f;
    [SerializeField] private float _duracaoErupcao = 1.2f;
    [SerializeField] private float _raioDano = 0.85f;
    [SerializeField] private int _dano = 1;

    private SpriteRenderer _spriteRenderer;
    private Light2D _luzGeiser;
    private EstadoGeiser _estado = EstadoGeiser.Inativo;
    private float _cronometroEstado;
    private float _proximoPulsoParticula;
    private float _proximoTickDano;
    private Vector3 _posicaoBase;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _posicaoBase = transform.position;
        if (_spriteRenderer != null)
        {
            _spriteRenderer.sortingOrder = -6;
        }
        _luzGeiser = GetComponentInChildren<Light2D>(true);
    }

    private void Start()
    {
        _posicaoBase = transform.position;
        _estado = EstadoGeiser.Inativo;
        // Fase inicial randomizada para os gêiseres não explodirem sincronizados
        _cronometroEstado = Random.Range(0f, Mathf.Max(0.5f, _duracaoInativo));
        AtualizarSprite();
    }

    private void Update()
    {
        _cronometroEstado += Time.deltaTime;

        switch (_estado)
        {
            case EstadoGeiser.Inativo:
                if (_cronometroEstado >= _duracaoInativo)
                {
                    TrocarEstado(EstadoGeiser.Aviso);
                }
                break;

            case EstadoGeiser.Aviso:
                transform.position = _posicaoBase + new Vector3(
                    Random.Range(-0.04f, 0.04f),
                    Random.Range(-0.04f, 0.04f),
                    0f
                );
                if (Time.time >= _proximoPulsoParticula)
                {
                    _proximoPulsoParticula = Time.time + 0.25f;
                    EfeitosVisuais2D.CriarBurstParticulas(_posicaoBase, new Color(1f, 0.58f, 0.14f, 1f), 4, 1.5f);
                }
                if (_luzGeiser != null)
                {
                    _luzGeiser.enabled = true;
                    _luzGeiser.intensity = 0.60f + Mathf.PingPong(Time.time * 2.2f, 0.35f);
                    _luzGeiser.pointLightOuterRadius = 2.4f;
                }
                if (_cronometroEstado >= _duracaoAviso)
                {
                    TrocarEstado(EstadoGeiser.Erupcao);
                }
                break;

            case EstadoGeiser.Erupcao:
                if (Time.time >= _proximoTickDano)
                {
                    _proximoTickDano = Time.time + 0.35f;
                    VerificarDanoNoRaio();
                }
                if (_cronometroEstado >= _duracaoErupcao)
                {
                    TrocarEstado(EstadoGeiser.Inativo);
                }
                break;
        }
    }

    private void TrocarEstado(EstadoGeiser novo)
    {
        _estado = novo;
        _cronometroEstado = 0f;
        transform.position = _posicaoBase;
        AtualizarSprite();

        if (novo == EstadoGeiser.Erupcao)
        {
            EfeitosVisuais2D.CriarBurstParticulas(_posicaoBase + Vector3.up * 0.2f, new Color(1f, 0.38f, 0.10f, 1f), 16, 3.2f);
            EfeitosVisuais2D.CriarBurstParticulas(_posicaoBase + Vector3.up * 0.3f, new Color(1f, 0.85f, 0.25f, 1f), 8, 2.4f);
            _proximoTickDano = 0f;
            VerificarDanoNoRaio();
        }
    }

    private void AtualizarSprite()
    {
        if (_spriteRenderer == null) return;
        Sprite alvo = _estado switch
        {
            EstadoGeiser.Aviso => _spriteAviso,
            EstadoGeiser.Erupcao => _spriteErupcao,
            _ => _spriteInativo
        };
        if (_spriteRenderer != null && alvo != null) _spriteRenderer.sprite = alvo;
        if (_luzGeiser != null)
        {
            if (_estado == EstadoGeiser.Inativo)
            {
                _luzGeiser.enabled = false;
            }
            else if (_estado == EstadoGeiser.Aviso)
            {
                _luzGeiser.enabled = true;
                _luzGeiser.color = new Color(1f, 0.62f, 0.18f, 1f);
                _luzGeiser.intensity = 0.72f;
                _luzGeiser.pointLightOuterRadius = 2.4f;
            }
            else
            {
                _luzGeiser.enabled = true;
                _luzGeiser.color = new Color(1f, 0.42f, 0.12f, 1f);
                _luzGeiser.intensity = 1.55f;
                _luzGeiser.pointLightOuterRadius = 3.5f;
            }
        }
    }

    private void VerificarDanoNoRaio()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(_posicaoBase, _raioDano);
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i] == null) continue;
            PlayerVida pv = hits[i].GetComponent<PlayerVida>();
            if (pv == null && hits[i].CompareTag("Player")) pv = PlayerVida.Instance;
            if (pv != null && !pv.EstaMorto)
            {
                pv.TomarDano(_dano);
                break;
            }
        }
    }
}
