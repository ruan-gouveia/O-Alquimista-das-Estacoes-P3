using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public enum EstadoJogo
{
    Jogando,
    Vitoria,
    Derrota
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Transição de Fase")]
    [SerializeField] private string _nomeProximaCena = "";
    [SerializeField] private string _nomeCenaMenu = "Menu";
    [SerializeField] private string _nomeCenaVitoriaFinal = "VitoriaFinal";

    [Header("Equipamento Inicial da Fase")]
    [SerializeField] private bool _iniciarComPicareta;
    [SerializeField] private bool _iniciarComEspada;

    [Header("Painéis de UI")]
    [SerializeField] private GameObject _painelVitoria;
    [SerializeField] private GameObject _painelDerrota;
    [SerializeField] private GameObject _painelPausa;

    private bool _estaPausado;
    private float _tempoFaseSegundos;

    public EstadoJogo EstadoAtual { get; private set; } = EstadoJogo.Jogando;
    public bool EstaPausado => _estaPausado;
    public float TempoFaseSegundos => _tempoFaseSegundos;
    public int UltimasEstrelasGanhas { get; private set; }
    public int UltimasEssenciasGanhas { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        SaveManager.GarantirInstancia();
        Time.timeScale = 1f;
        _estaPausado = false;
        _tempoFaseSegundos = 0f;
        EstadoAtual = EstadoJogo.Jogando;
        ResolverReferenciasUI();
    }

    private void OnEnable()
    {
        Caldeirao.OnReceitaCompleta += AoVencerFase;
        PlayerVida.OnPlayerMorreu += AoPerderFase;
    }

    private void OnDisable()
    {
        Caldeirao.OnReceitaCompleta -= AoVencerFase;
        PlayerVida.OnPlayerMorreu -= AoPerderFase;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        _estaPausado = false;
        EstadoAtual = EstadoJogo.Jogando;
        ResolverReferenciasUI();
        AplicarEquipamentoInicialDaFase();

        if (_painelVitoria != null) _painelVitoria.SetActive(false);
        if (_painelDerrota != null) _painelDerrota.SetActive(false);
        if (_painelPausa != null) _painelPausa.SetActive(false);
    }

    private void AplicarEquipamentoInicialDaFase()
    {
        if (!_iniciarComPicareta && !_iniciarComEspada) return;

        if (InventarioAlquimista.Instance != null)
        {
            InventarioAlquimista.Instance.AplicarEquipamentoInicialDaFase(_iniciarComPicareta, _iniciarComEspada);
        }
        else if (HotbarAlquimista.Instance != null)
        {
            HotbarAlquimista.Instance.SelecionarSlot(0);
        }
    }

    private void Update()
    {
        if (EstadoAtual != EstadoJogo.Jogando) return;

        if (!_estaPausado && !BancadaCraft.PainelAberto && !NPCMentorAlquimico.PainelAberto)
        {
            _tempoFaseSegundos += Time.deltaTime;
        }

        Keyboard teclado = Keyboard.current;
        if (teclado != null && teclado.escapeKey.wasPressedThisFrame)
        {
            if (NPCMentorAlquimico.PainelAberto)
            {
                NPCMentorAlquimico.FecharPainelAtivo();
                return;
            }
            if (BancadaCraft.PainelAberto)
            {
                BancadaCraft.FecharPainelAtivo();
                return;
            }
            AlternarPausa();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void ResolverReferenciasUI()
    {
        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null) return;

        if (_painelVitoria == null)
        {
            Transform t = canvas.transform.Find("PainelVitoria");
            if (t != null) _painelVitoria = t.gameObject;
        }
        if (_painelDerrota == null)
        {
            Transform t = canvas.transform.Find("PainelDerrota");
            if (t != null) _painelDerrota = t.gameObject;
        }
        if (_painelPausa == null)
        {
            Transform t = canvas.transform.Find("PainelPausa");
            if (t != null) _painelPausa = t.gameObject;
        }

        VincularBotaoSeNecessario(_painelVitoria, "BotaoJogarNovamente", ReiniciarFase);
        VincularBotaoSeNecessario(_painelVitoria, "BotaoProximaIlha", CarregarProximaFase);
        VincularBotaoSeNecessario(_painelVitoria, "BotaoMenuPrincipal", VoltarAoMenu);

        VincularBotaoSeNecessario(_painelDerrota, "BotaoTentarNovamente", ReiniciarFase);
        VincularBotaoSeNecessario(_painelDerrota, "BotaoMenuPrincipal", VoltarAoMenu);

        VincularBotaoSeNecessario(_painelPausa, "BotaoContinuar", ContinuarJogo);
        VincularBotaoSeNecessario(_painelPausa, "BotaoReiniciarFase", ReiniciarFase);
        VincularBotaoSeNecessario(_painelPausa, "BotaoMenuPrincipal", VoltarAoMenu);
    }

    private void VincularBotaoSeNecessario(GameObject painel, string nomeBotao, UnityAction acao)
    {
        if (painel == null) return;
        Transform t = painel.transform.Find(nomeBotao);
        if (t == null) return;
        Button btn = t.GetComponent<Button>();
        if (btn != null && btn.onClick.GetPersistentEventCount() == 0)
        {
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(acao);
        }
    }

    public void AlternarPausa()
    {
        if (EstadoAtual != EstadoJogo.Jogando) return;

        if (_estaPausado)
        {
            ContinuarJogo();
        }
        else
        {
            PausarJogo();
        }
    }

    public void PausarJogo()
    {
        if (EstadoAtual != EstadoJogo.Jogando) return;

        _estaPausado = true;
        if (_painelPausa != null) _painelPausa.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ContinuarJogo()
    {
        SFXManager.Instance?.TocarBotao();
        _estaPausado = false;
        if (_painelPausa != null) _painelPausa.SetActive(false);
        if (EstadoAtual == EstadoJogo.Jogando)
        {
            Time.timeScale = 1f;
        }
    }

    private void AoVencerFase()
    {
        if (EstadoAtual != EstadoJogo.Jogando) return;

        _estaPausado = false;
        EstadoAtual = EstadoJogo.Vitoria;
        SFXManager.Instance?.TocarVitoria();

        int indiceIlha = ObterIndiceIlhaAtual();
        float metaTempo = TemaEstacao.Instance != null
            ? TemaEstacao.Instance.MetaTempoSegundos
            : (180f + (indiceIlha - 1) * 30f);

        int estrelas = 1;
        bool dentroMeta = _tempoFaseSegundos <= metaTempo;
        int vidaRestante = PlayerVida.Instance != null ? PlayerVida.Instance.VidaAtual : 5;
        if (dentroMeta)
        {
            estrelas = vidaRestante >= 3 ? 3 : 2;
        }

        UltimasEstrelasGanhas = estrelas;
        UltimasEssenciasGanhas = SaveManager.GarantirInstancia().RegistrarVitoriaIlha(indiceIlha, _tempoFaseSegundos, estrelas);

        if (_painelPausa != null) _painelPausa.SetActive(false);
        AtualizarResumoVitoriaUI(estrelas, metaTempo, UltimasEssenciasGanhas);
        if (_painelVitoria != null) _painelVitoria.SetActive(true);
        Time.timeScale = 0f;
    }

    private int ObterIndiceIlhaAtual()
    {
        if (TemaEstacao.Instance != null) return TemaEstacao.Instance.IndiceIlha;

        string nome = SceneManager.GetActiveScene().name;
        if (nome.Contains("02")) return 2;
        if (nome.Contains("03")) return 3;
        if (nome.Contains("04")) return 4;
        if (nome.Contains("05")) return 5;
        return 1;
    }

    private void AtualizarResumoVitoriaUI(int estrelas, float metaTempo, int essenciasGanhas)
    {
        if (_painelVitoria == null) return;

        Transform moldura = _painelVitoria.transform.Find("MolduraModal");
        if (moldura == null) return;

        Text sub = moldura.Find("SubtituloModal")?.GetComponent<Text>();
        if (sub != null)
        {
            string tempoFmt = SaveManager.FormatarTempo(_tempoFaseSegundos);
            string metaFmt = SaveManager.FormatarTempo(metaTempo);
            sub.text = $"Tempo: {tempoFmt} (Meta {metaFmt})  •  ★ {estrelas}/3  •  +{essenciasGanhas} Essências Puras";
        }

        HUDReceita hud = FindAnyObjectByType<HUDReceita>();
        if (hud != null)
        {
            hud.AtualizarEstrelasVitoria(estrelas);
        }
    }

    private void AoPerderFase()
    {
        if (EstadoAtual != EstadoJogo.Jogando) return;

        _estaPausado = false;
        EstadoAtual = EstadoJogo.Derrota;
        SFXManager.Instance?.TocarDerrota();
        if (_painelPausa != null) _painelPausa.SetActive(false);
        if (_painelDerrota != null) _painelDerrota.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ReiniciarFase()
    {
        SFXManager.Instance?.TocarBotao();
        _estaPausado = false;
        Time.timeScale = 1f;
        Scene cenaAtual = SceneManager.GetActiveScene();
        SceneManager.LoadScene(cenaAtual.name);
    }

    public void CarregarProximaFase()
    {
        SFXManager.Instance?.TocarBotao();
        _estaPausado = false;
        Time.timeScale = 1f;

        if (!string.IsNullOrWhiteSpace(_nomeProximaCena) && Application.CanStreamedLevelBeLoaded(_nomeProximaCena))
        {
            SceneManager.LoadScene(_nomeProximaCena);
            return;
        }

        if (!string.IsNullOrWhiteSpace(_nomeCenaVitoriaFinal) && Application.CanStreamedLevelBeLoaded(_nomeCenaVitoriaFinal))
        {
            SceneManager.LoadScene(_nomeCenaVitoriaFinal);
            return;
        }

        Debug.Log("Próxima ilha ou cena VitoriaFinal não encontrada no Build Profile. Reiniciando fase atual.");
        ReiniciarFase();
    }

    public void VoltarAoMenu()
    {
        SFXManager.Instance?.TocarBotao();
        _estaPausado = false;
        Time.timeScale = 1f;

        if (!string.IsNullOrWhiteSpace(_nomeCenaMenu) && Application.CanStreamedLevelBeLoaded(_nomeCenaMenu))
        {
            SceneManager.LoadScene(_nomeCenaMenu);
        }
        else
        {
            ReiniciarFase();
        }
    }
}
