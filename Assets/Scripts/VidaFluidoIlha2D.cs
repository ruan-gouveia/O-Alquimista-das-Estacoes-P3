using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class VidaFluidoIlha2D : MonoBehaviour
{
    private enum TipoEfeitoPool
    {
        Inativo,
        AnimacaoFrames,
        PeixeSalto,
        RespingoLava
    }

    private class ItemEfeitoPool
    {
        public GameObject Go;
        public SpriteRenderer Sr;
        public TipoEfeitoPool Tipo;
        public Sprite[] Frames;
        public float Tempo;
        public float Duracao;
        public Vector3 PosInicio;
        public Vector3 PosFim;
        public float AlturaArco;
        public Color Cor;
        public bool EmitirRespingoFinal;
        public bool EmitirFaiscaFinal;
    }

    [Header("Identidade da Ilha")]
    [SerializeField] private int _indiceIlha = 1; // 1..4 Água, 5 Lava

    [Header("Sprites FX Água")]
    [SerializeField] private Sprite[] _framesOndaAgua;
    [SerializeField] private Sprite[] _framesRespingoAgua;
    [SerializeField] private Sprite _spritePeixeSalto;

    [Header("Sprites FX Lava")]
    [SerializeField] private Sprite[] _framesBolhaLava;
    [SerializeField] private Sprite _spriteRespingoLava;

    [Header("Pool e Frequência")]
    [SerializeField] private int _tamanhoPool = 14;

    private readonly List<Vector3> _celulasFluidoLivres = new List<Vector3>();
    private readonly List<Vector3> _candidatasVisiveis = new List<Vector3>();
    private readonly List<ItemEfeitoPool> _pool = new List<ItemEfeitoPool>();

    private Camera _cam;
    private Transform _containerFX;
    private float _proximaOndaOuBolha;
    private float _proximoSaltoOuRespingo;

    private bool EhLava => _indiceIlha == 5;

    private void Start()
    {
        _cam = Camera.main;
        if (TemaEstacao.Instance != null)
        {
            _indiceIlha = TemaEstacao.Instance.IndiceIlha;
        }

        MapearCelulasFluidoLivres();
        CriarPool();

        _proximaOndaOuBolha = Time.time + Random.Range(0.35f, 0.9f);
        _proximoSaltoOuRespingo = Time.time + (EhLava ? Random.Range(1.4f, 2.8f) : Random.Range(2.4f, 4.8f));
    }

    private void Update()
    {
        if (Time.timeScale <= 0f) return;

        AtualizarPool();

        if (_celulasFluidoLivres.Count == 0) return;

        if (Time.time >= _proximaOndaOuBolha)
        {
            if (EhLava)
            {
                SpawnarBolhaLava();
                _proximaOndaOuBolha = Time.time + Random.Range(0.55f, 1.25f);
            }
            else
            {
                SpawnarOndaAgua();
                float minInt = _indiceIlha == 4 ? 1.1f : 0.55f;
                float maxInt = _indiceIlha == 4 ? 2.1f : 1.15f;
                _proximaOndaOuBolha = Time.time + Random.Range(minInt, maxInt);
            }
        }

        if (Time.time >= _proximoSaltoOuRespingo)
        {
            if (EhLava)
            {
                SpawnarRespingoLava();
                _proximoSaltoOuRespingo = Time.time + Random.Range(2.0f, 4.2f);
            }
            else
            {
                SpawnarPeixeSalto();
                _proximoSaltoOuRespingo = Time.time + Random.Range(3.5f, 7.2f);
            }
        }
    }

    public bool TentarForcarEventoAmbienteParaTeste()
    {
        if (_celulasFluidoLivres.Count == 0) MapearCelulasFluidoLivres();
        if (_pool.Count == 0) CriarPool();

        if (EhLava)
        {
            bool a = SpawnarBolhaLava();
            bool b = SpawnarRespingoLava();
            return a || b;
        }
        else
        {
            bool a = SpawnarOndaAgua();
            bool b = SpawnarPeixeSalto();
            return a || b;
        }
    }

    private void MapearCelulasFluidoLivres()
    {
        _celulasFluidoLivres.Clear();

        Tilemap tmAgua = GameObject.Find("Tilemap_Agua")?.GetComponent<Tilemap>();
        Tilemap tmChao = GameObject.Find("Tilemap_Chao")?.GetComponent<Tilemap>();
        Tilemap tmBorda = GameObject.Find("Tilemap_Borda")?.GetComponent<Tilemap>();
        if (tmAgua == null || tmChao == null) return;

        // Pontes quebradas também contam como área ocupada
        PonteQuebrada[] pontes = FindObjectsByType<PonteQuebrada>();
        var posPontes = new List<Vector3>();
        for (int i = 0; i < pontes.Length; i++)
        {
            if (pontes[i] != null) posPontes.Add(pontes[i].transform.position);
        }

        tmAgua.CompressBounds();
        BoundsInt b = tmAgua.cellBounds;

        for (int x = b.xMin; x < b.xMax; x++)
        {
            for (int y = b.yMin; y < b.yMax; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                if (!tmAgua.HasTile(pos)) continue;

                // Exigir pelo menos 1 célula inteira afastada de qualquer chão/borda/ponte (8 vizinhos + própria célula)
                bool encostaTerra = false;
                for (int dx = -1; dx <= 1 && !encostaTerra; dx++)
                {
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        Vector3Int nb = new Vector3Int(x + dx, y + dy, 0);
                        if (tmChao.HasTile(nb) || (tmBorda != null && tmBorda.HasTile(nb)))
                        {
                            encostaTerra = true;
                            break;
                        }
                    }
                }
                if (encostaTerra) continue;

                Vector3 mundo = tmAgua.GetCellCenterWorld(pos);
                mundo.z = 0f;

                bool pertoPonte = false;
                for (int p = 0; p < posPontes.Count; p++)
                {
                    if (Vector2.Distance(mundo, posPontes[p]) < 3.2f)
                    {
                        pertoPonte = true;
                        break;
                    }
                }
                if (pertoPonte) continue;

                _celulasFluidoLivres.Add(mundo);
            }
        }
    }

    private void CriarPool()
    {
        if (_containerFX == null)
        {
            GameObject c = new GameObject("PoolVidaFluido");
            c.transform.SetParent(transform, false);
            _containerFX = c.transform;
        }

        int total = Mathf.Clamp(_tamanhoPool, 6, 24);
        for (int i = _pool.Count; i < total; i++)
        {
            GameObject go = new GameObject($"FXFluido_{i}");
            go.transform.SetParent(_containerFX, false);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sortingLayerName = "Default";
            sr.sortingOrder = -15;
            go.SetActive(false);

            _pool.Add(new ItemEfeitoPool
            {
                Go = go,
                Sr = sr,
                Tipo = TipoEfeitoPool.Inativo
            });
        }
    }

    private ItemEfeitoPool ObterItemLivre()
    {
        for (int i = 0; i < _pool.Count; i++)
        {
            if (_pool[i].Tipo == TipoEfeitoPool.Inativo)
            {
                return _pool[i];
            }
        }
        return null;
    }

    private bool TentarEscolherPosicaoVisivel(out Vector3 posEscolhida)
    {
        posEscolhida = Vector3.zero;
        if (_celulasFluidoLivres.Count == 0) return false;

        if (_cam == null) _cam = Camera.main;
        Vector3 camPos = _cam != null ? _cam.transform.position : Vector3.zero;

        _candidatasVisiveis.Clear();
        for (int i = 0; i < _celulasFluidoLivres.Count; i++)
        {
            Vector3 p = _celulasFluidoLivres[i];
            if (Mathf.Abs(p.x - camPos.x) <= 9.6f && Mathf.Abs(p.y - camPos.y) <= 5.4f)
            {
                _candidatasVisiveis.Add(p);
            }
        }

        if (_candidatasVisiveis.Count == 0) return false;
        posEscolhida = _candidatasVisiveis[Random.Range(0, _candidatasVisiveis.Count)];
        return true;
    }

    private bool SpawnarOndaAgua()
    {
        if (_framesOndaAgua == null || _framesOndaAgua.Length == 0) return false;
        if (!TentarEscolherPosicaoVisivel(out Vector3 pos)) return false;

        ItemEfeitoPool item = ObterItemLivre();
        if (item == null) return false;

        item.Tipo = TipoEfeitoPool.AnimacaoFrames;
        item.Frames = _framesOndaAgua;
        item.Tempo = 0f;
        item.Duracao = Random.Range(0.75f, 1.15f);
        item.PosInicio = pos;
        item.PosFim = pos + new Vector3(Random.Range(0.25f, 0.55f), Random.Range(-0.08f, 0.08f), 0f);
        item.Cor = _indiceIlha == 4 ? new Color(0.84f, 0.96f, 1f, 0.72f) : new Color(1f, 1f, 1f, 0.78f);
        item.EmitirRespingoFinal = false;
        item.EmitirFaiscaFinal = false;

        item.Sr.sortingOrder = -15;
        item.Sr.sprite = _framesOndaAgua[0];
        item.Sr.color = item.Cor;
        item.Sr.flipX = false;
        item.Go.transform.position = pos;
        item.Go.transform.rotation = Quaternion.identity;
        item.Go.transform.localScale = Vector3.one * Random.Range(0.85f, 1.15f);
        item.Go.SetActive(true);
        return true;
    }

    private bool SpawnarPeixeSalto()
    {
        if (_spritePeixeSalto == null) return false;
        if (!TentarEscolherPosicaoVisivel(out Vector3 pos)) return false;

        ItemEfeitoPool item = ObterItemLivre();
        if (item == null) return false;

        float dirX = Random.value > 0.5f ? 1f : -1f;
        Vector3 destino = pos + new Vector3(dirX * Random.Range(1.0f, 1.5f), Random.Range(-0.18f, 0.18f), 0f);

        SpawnarRespingoAguaEm(pos);

        item.Tipo = TipoEfeitoPool.PeixeSalto;
        item.Frames = null;
        item.Tempo = 0f;
        item.Duracao = Random.Range(0.72f, 0.95f);
        item.PosInicio = pos;
        item.PosFim = destino;
        item.AlturaArco = Random.Range(0.95f, 1.35f);
        item.Cor = ObterCorPeixeEstacao();
        item.EmitirRespingoFinal = true;
        item.EmitirFaiscaFinal = false;

        item.Sr.sortingOrder = -14;
        item.Sr.sprite = _spritePeixeSalto;
        item.Sr.color = item.Cor;
        item.Sr.flipX = false;
        item.Sr.flipY = dirX < 0f;
        item.Go.transform.position = pos;
        item.Go.transform.localScale = Vector3.one * Random.Range(0.82f, 1.05f);
        item.Go.SetActive(true);
        return true;
    }

    private void SpawnarRespingoAguaEm(Vector3 pos)
    {
        if (_framesRespingoAgua == null || _framesRespingoAgua.Length == 0) return;
        ItemEfeitoPool item = ObterItemLivre();
        if (item == null) return;

        item.Tipo = TipoEfeitoPool.AnimacaoFrames;
        item.Frames = _framesRespingoAgua;
        item.Tempo = 0f;
        item.Duracao = 0.42f;
        item.PosInicio = pos;
        item.PosFim = pos;
        item.Cor = new Color(1f, 1f, 1f, 0.88f);
        item.EmitirRespingoFinal = false;
        item.EmitirFaiscaFinal = false;

        item.Sr.sortingOrder = -15;
        item.Sr.sprite = _framesRespingoAgua[0];
        item.Sr.color = item.Cor;
        item.Sr.flipX = false;
        item.Sr.flipY = false;
        item.Go.transform.position = pos;
        item.Go.transform.rotation = Quaternion.identity;
        item.Go.transform.localScale = Vector3.one * 0.95f;
        item.Go.SetActive(true);
    }

    private bool SpawnarBolhaLava()
    {
        if (_framesBolhaLava == null || _framesBolhaLava.Length == 0) return false;
        if (!TentarEscolherPosicaoVisivel(out Vector3 pos)) return false;

        ItemEfeitoPool item = ObterItemLivre();
        if (item == null) return false;

        item.Tipo = TipoEfeitoPool.AnimacaoFrames;
        item.Frames = _framesBolhaLava;
        item.Tempo = 0f;
        item.Duracao = Random.Range(0.65f, 1.05f);
        item.PosInicio = pos;
        item.PosFim = pos;
        item.Cor = Color.white;
        item.EmitirRespingoFinal = false;
        item.EmitirFaiscaFinal = true;

        item.Sr.sortingOrder = -15;
        item.Sr.sprite = _framesBolhaLava[0];
        item.Sr.color = Color.white;
        item.Sr.flipX = false;
        item.Sr.flipY = false;
        item.Go.transform.position = pos;
        item.Go.transform.rotation = Quaternion.identity;
        item.Go.transform.localScale = Vector3.one * Random.Range(0.85f, 1.25f);
        item.Go.SetActive(true);
        return true;
    }

    private bool SpawnarRespingoLava()
    {
        if (_spriteRespingoLava == null) return false;
        if (!TentarEscolherPosicaoVisivel(out Vector3 pos)) return false;

        ItemEfeitoPool item = ObterItemLivre();
        if (item == null) return false;

        float dirX = Random.value > 0.5f ? 1f : -1f;
        Vector3 destino = pos + new Vector3(dirX * Random.Range(0.65f, 1.15f), Random.Range(-0.15f, 0.15f), 0f);

        item.Tipo = TipoEfeitoPool.RespingoLava;
        item.Frames = null;
        item.Tempo = 0f;
        item.Duracao = Random.Range(0.55f, 0.78f);
        item.PosInicio = pos;
        item.PosFim = destino;
        item.AlturaArco = Random.Range(0.75f, 1.20f);
        item.Cor = Color.white;
        item.EmitirRespingoFinal = false;
        item.EmitirFaiscaFinal = true;

        item.Sr.sortingOrder = -14;
        item.Sr.sprite = _spriteRespingoLava;
        item.Sr.color = Color.white;
        item.Sr.flipX = false;
        item.Sr.flipY = false;
        item.Go.transform.position = pos;
        item.Go.transform.localScale = Vector3.one * Random.Range(0.75f, 1.05f);
        item.Go.SetActive(true);
        return true;
    }

    private void AtualizarPool()
    {
        for (int i = 0; i < _pool.Count; i++)
        {
            ItemEfeitoPool item = _pool[i];
            if (item.Tipo == TipoEfeitoPool.Inativo) continue;

            item.Tempo += Time.deltaTime;
            float p = Mathf.Clamp01(item.Tempo / Mathf.Max(0.05f, item.Duracao));

            if (item.Tipo == TipoEfeitoPool.AnimacaoFrames)
            {
                item.Go.transform.position = Vector3.Lerp(item.PosInicio, item.PosFim, p);
                if (item.Frames != null && item.Frames.Length > 0)
                {
                    int idx = Mathf.Min(item.Frames.Length - 1, Mathf.FloorToInt(p * item.Frames.Length));
                    item.Sr.sprite = item.Frames[idx];
                }
                float alpha = p > 0.75f ? Mathf.Lerp(item.Cor.a, 0f, (p - 0.75f) / 0.25f) : item.Cor.a;
                item.Sr.color = new Color(item.Cor.r, item.Cor.g, item.Cor.b, alpha);
            }
            else if (item.Tipo == TipoEfeitoPool.PeixeSalto || item.Tipo == TipoEfeitoPool.RespingoLava)
            {
                Vector3 posBase = Vector3.Lerp(item.PosInicio, item.PosFim, p);
                float arcoY = 4f * item.AlturaArco * p * (1f - p);
                item.Go.transform.position = new Vector3(posBase.x, posBase.y + arcoY, 0f);

                // Rotação acompanhando a tangente da trajetória parabólica
                float vx = (item.PosFim.x - item.PosInicio.x) / item.Duracao;
                float vy = ((item.PosFim.y - item.PosInicio.y) + 4f * item.AlturaArco * (1f - 2f * p)) / item.Duracao;
                float ang = Mathf.Atan2(vy, vx) * Mathf.Rad2Deg;
                item.Go.transform.rotation = Quaternion.Euler(0f, 0f, item.Tipo == TipoEfeitoPool.RespingoLava ? ang - 90f : ang);

                float alpha = p < 0.12f ? (p / 0.12f) : (p > 0.86f ? (1f - p) / 0.14f : 1f);
                item.Sr.color = new Color(item.Cor.r, item.Cor.g, item.Cor.b, alpha);
            }

            if (p >= 1f)
            {
                Vector3 posFim = item.PosFim;
                bool fazRespingo = item.EmitirRespingoFinal;
                bool fazFaisca = item.EmitirFaiscaFinal;

                item.Tipo = TipoEfeitoPool.Inativo;
                item.Go.SetActive(false);

                if (fazRespingo) SpawnarRespingoAguaEm(posFim);
                if (fazFaisca)
                {
                    EfeitosVisuais2D.CriarBurstParticulas(posFim, new Color(1f, 0.72f, 0.22f, 0.92f), 4, 1.8f);
                }
            }
        }
    }

    private Color ObterCorPeixeEstacao()
    {
        return _indiceIlha switch
        {
            1 => new Color(1f, 0.62f, 0.44f, 1f),    // Primavera: carpa coral-dourada
            2 => new Color(1f, 0.86f, 0.34f, 1f),    // Verão: peixe tropical dourado
            3 => new Color(0.96f, 0.56f, 0.26f, 1f), // Outono: truta âmbar
            _ => new Color(0.76f, 0.92f, 1f, 1f)     // Inverno: peixe prateado glacial
        };
    }
}
