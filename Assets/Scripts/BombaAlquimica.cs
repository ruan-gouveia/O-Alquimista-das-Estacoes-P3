using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(CircleCollider2D), typeof(SpriteRenderer))]
public class BombaAlquimica : MonoBehaviour
{
    [Header("Atributos da Bomba Alquímica")]
    [SerializeField] private float _velocidade = 7.4f;
    [SerializeField] private float _tempoFusivel = 0.45f;
    [SerializeField] private float _raioExplosao = 2.2f;
    [SerializeField] private int _danoExplosao = 3;
    [SerializeField] private float _multiplicadorKnockback = 1.9f;
    [SerializeField] private float _velocidadeRotacao = 520f;

    private Vector2 _direcao = Vector2.right;
    private float _tempoDecorrido;
    private float _tempoFusivelAtual;
    private float _proximaFaisca;
    private bool _explodiu;
    private Vector3 _escalaBase = Vector3.one;

    private void Awake()
    {
        CircleCollider2D col = GetComponent<CircleCollider2D>();
        if (col != null)
        {
            col.isTrigger = true;
            if (col.radius <= 0.01f) col.radius = 0.28f;
        }
        _escalaBase = transform.localScale;
        _tempoFusivelAtual = _tempoFusivel;
    }

    public void Inicializar(Vector2 direcao, Sprite spriteOverride = null, float duracaoFusivelOverride = -1f)
    {
        _direcao = direcao.sqrMagnitude > 0.001f ? direcao.normalized : Vector2.right;
        _tempoDecorrido = 0f;
        _tempoFusivelAtual = duracaoFusivelOverride > 0.08f ? duracaoFusivelOverride : _tempoFusivel;
        _explodiu = false;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            if (spriteOverride != null && sr.sprite == null)
            {
                sr.sprite = spriteOverride;
            }
            sr.sortingOrder = 5800;
        }
    }

    private void Update()
    {
        if (_explodiu) return;

        _tempoDecorrido += Time.deltaTime;
        float duracao = Mathf.Max(0.1f, _tempoFusivelAtual);
        float p = Mathf.Clamp01(_tempoDecorrido / duracao);

        // Movimento suave com leve desaceleração e arco visual (escala)
        float fatorVel = Mathf.Lerp(1.1f, 0.55f, p);
        transform.position += (Vector3)(_direcao * (_velocidade * fatorVel * Time.deltaTime));
        transform.Rotate(0f, 0f, -_velocidadeRotacao * Time.deltaTime);

        float arco = 1f + Mathf.Sin(p * Mathf.PI) * 0.28f;
        transform.localScale = _escalaBase * arco;

        if (Time.time >= _proximaFaisca)
        {
            _proximaFaisca = Time.time + 0.055f;
            EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(1f, 0.72f, 0.22f, 0.95f), 2, 1.3f);
        }

        if (_tempoDecorrido >= duracao)
        {
            Explodir();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_explodiu || other == null) return;

        if (other.CompareTag("Player") ||
            other.GetComponent<PlayerVida>() != null ||
            other.GetComponent<BombaAlquimica>() != null ||
            other.GetComponent<ProjetilInimigo>() != null ||
            other.GetComponent<IngredienteColetavel>() != null ||
            other.GetComponent<TilemapCollider2D>() != null ||
            other.GetComponent<CompositeCollider2D>() != null)
        {
            return;
        }

        if (other.GetComponent<InimigoElemental>() != null ||
            other.GetComponent<ChefeGolemMagma>() != null ||
            other.GetComponent<FendaElemental>() != null ||
            other.GetComponent<RecursoMineravel>() != null)
        {
            Explodir();
        }
    }

    public void Explodir()
    {
        if (_explodiu) return;
        _explodiu = true;

        Vector2 centro = transform.position;
        int danoCombate = _danoExplosao + SaveManager.BonusPoderElemental;
        int danoMineracao = _danoExplosao + SaveManager.BonusDanoColeta;
        Collider2D[] atingidos = Physics2D.OverlapCircleAll(centro, _raioExplosao);
        HashSet<GameObject> processados = new HashSet<GameObject>();

        for (int i = 0; i < atingidos.Length; i++)
        {
            Collider2D col = atingidos[i];
            if (col == null) continue;

            if (!processados.Add(col.gameObject)) continue;

            InimigoElemental inimigo = col.GetComponent<InimigoElemental>();
            if (inimigo != null)
            {
                Vector2 dirEmpurrao = (Vector2)inimigo.transform.position - centro;
                if (dirEmpurrao.sqrMagnitude < 0.001f) dirEmpurrao = _direcao;
                inimigo.ReceberDano(danoCombate, dirEmpurrao.normalized, _multiplicadorKnockback);
                continue;
            }

            ChefeGolemMagma chefe = col.GetComponent<ChefeGolemMagma>();
            if (chefe != null)
            {
                Vector2 dirEmpurrao = (Vector2)chefe.transform.position - centro;
                if (dirEmpurrao.sqrMagnitude < 0.001f) dirEmpurrao = _direcao;
                chefe.ReceberDano(danoCombate, dirEmpurrao.normalized, _multiplicadorKnockback);
                continue;
            }

            FendaElemental fenda = col.GetComponent<FendaElemental>();
            if (fenda != null)
            {
                fenda.ReceberGolpe(danoCombate, true, true);
                continue;
            }

            RecursoMineravel recurso = col.GetComponent<RecursoMineravel>();
            if (recurso != null)
            {
                recurso.ReceberGolpe(danoMineracao, true, true);
            }
        }

        SFXManager.Instance?.TocarExplosaoBomba();
        CameraFollow.AcionarTremor(0.16f, 0.18f);
        EfeitosVisuais2D.CriarExplosaoArea(transform.position, _raioExplosao);
        EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(1f, 0.45f, 0.12f, 1f), 24, 4.6f);
        EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(0.45f, 0.94f, 1f, 1f), 14, 3.6f);
        EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(1f, 0.92f, 0.36f, 1f), 14, 3.2f);

        Destroy(gameObject);
    }
}
