using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Collider2D))]
public class NPCMentorAlquimico : MonoBehaviour, IInteragivel
{
    public static NPCMentorAlquimico InstanciaAberta { get; private set; }
    public static bool PainelAberto => InstanciaAberta != null && InstanciaAberta._painelMentor != null && InstanciaAberta._painelMentor.activeSelf;

    [Header("Distância Máxima para Manter Aberto")]
    [SerializeField] private float _distanciaFecharAutomatico = 2.8f;

    [Header("Referências da UI (resolvidas automaticamente pelo Canvas)")]
    [SerializeField] private GameObject _painelMentor;
    [SerializeField] private Text _txtEssenciasMentor;
    [SerializeField] private Text _txtStatusVigor;
    [SerializeField] private Text _txtStatusColeta;
    [SerializeField] private Text _txtStatusDash;
    [SerializeField] private Text _txtStatusPoder;
    [SerializeField] private Button _btnVigor;
    [SerializeField] private Button _btnColeta;
    [SerializeField] private Button _btnDash;
    [SerializeField] private Button _btnPoder;

    private Transform _playerTransform;

    private void Awake()
    {
        ResolverReferenciasUI();
    }

    private void OnEnable()
    {
        SaveManager.OnSaveAlterado += AoAlterarSave;
    }

    private void OnDisable()
    {
        SaveManager.OnSaveAlterado -= AoAlterarSave;
        if (InstanciaAberta == this) InstanciaAberta = null;
    }

    private void Start()
    {
        ResolverReferenciasUI();
        if (_painelMentor != null) _painelMentor.SetActive(false);
    }

    private void Update()
    {
        if (!PainelAberto || InstanciaAberta != this) return;

        if (_playerTransform == null && PlayerVida.Instance != null)
        {
            _playerTransform = PlayerVida.Instance.transform;
        }

        if (_playerTransform != null && Vector2.Distance(transform.position, _playerTransform.position) > _distanciaFecharAutomatico)
        {
            FecharPainel();
        }
    }

    public void Interagir(PlayerAcoes player)
    {
        _playerTransform = player != null ? player.transform : null;
        ResolverReferenciasUI();
        if (_painelMentor == null) return;

        if (BancadaCraft.PainelAberto)
        {
            BancadaCraft.FecharPainelAtivo();
        }

        if (_painelMentor.activeSelf)
        {
            FecharPainel();
        }
        else
        {
            AbrirPainel();
        }
    }

    public void AbrirPainel()
    {
        ResolverReferenciasUI();
        if (_painelMentor == null) return;

        SaveManager.GarantirInstancia();
        InstanciaAberta = this;
        _painelMentor.SetActive(true);
        SFXManager.Instance?.TocarBotao();
        AtualizarUI();
    }

    public void FecharPainel()
    {
        if (_painelMentor != null) _painelMentor.SetActive(false);
        if (InstanciaAberta == this) InstanciaAberta = null;
    }

    public static void FecharPainelAtivo()
    {
        if (InstanciaAberta != null)
        {
            InstanciaAberta.FecharPainel();
        }
    }

    public string ObterPromptInteracao()
    {
        return PainelAberto ? "[E / ESC] Fechar Mentor" : "[E] Mentor Alquímico";
    }

    public void ComprarVigor() => ComprarUpgrade(TipoUpgrade.Vigor);
    public void ComprarColeta() => ComprarUpgrade(TipoUpgrade.Coleta);
    public void ComprarDash() => ComprarUpgrade(TipoUpgrade.Dash);
    public void ComprarPoder() => ComprarUpgrade(TipoUpgrade.Poder);

    public void ComprarUpgrade(TipoUpgrade tipo)
    {
        SaveManager save = SaveManager.GarantirInstancia();
        DadosSaveSlot slot = save.SlotAtivo;
        if (slot == null) return;

        int nivelAtual = slot.ObterNivelUpgrade(tipo);
        int nivelMax = SaveManager.ObterNivelMaximo(tipo);
        if (nivelAtual >= nivelMax)
        {
            RecursoMineravel.EmitirAviso($"{SaveManager.ObterNomeUpgrade(tipo)} já está no nível máximo!");
            return;
        }

        int custo = SaveManager.ObterCustoProximoNivel(tipo, nivelAtual);
        if (slot.essenciasPuras < custo)
        {
            RecursoMineravel.EmitirAviso($"Faltam Essências Puras ({slot.essenciasPuras}/{custo})! Sele Fendas ou purifique ilhas.");
            return;
        }

        if (save.TentarComprarUpgrade(tipo))
        {
            SFXManager.Instance?.TocarCraft();
            Vector3 posEfeito = _playerTransform != null ? _playerTransform.position : transform.position;
            EfeitosVisuais2D.CriarBurstParticulas(posEfeito, new Color(1f, 0.88f, 0.36f, 1f), 18, 3.0f);
            EfeitosVisuais2D.CriarBurstParticulas(transform.position + Vector3.up * 0.4f, new Color(0.40f, 0.95f, 1f, 1f), 14, 2.5f);

            int novoNivel = slot.ObterNivelUpgrade(tipo);
            string resumo = tipo switch
            {
                TipoUpgrade.Vigor => $"Vigor Alquímico Nv.{novoNivel}! (+1 Coração máximo)",
                TipoUpgrade.Coleta => $"Maestria de Coleta Nv.{novoNivel}! (+1 Dano de mineração)",
                TipoUpgrade.Dash => $"Passos de Vento Nv.{novoNivel}! (Dash -0.3s recarga)",
                TipoUpgrade.Poder => $"Poder Elemental Nv.{novoNivel}! (+1 Dano Espada/Bomba)",
                _ => "Upgrade adquirido!"
            };

            EfeitosVisuais2D.CriarTextoFlutuante(posEfeito, resumo, new Color(1f, 0.92f, 0.42f, 1f));
            RecursoMineravel.EmitirAviso(resumo);
            AtualizarUI();
        }
    }

    private void AoAlterarSave(DadosSaveSlot _)
    {
        AtualizarUI();
    }

    public void AtualizarUI()
    {
        if (_painelMentor == null || !_painelMentor.activeSelf) return;

        SaveManager save = SaveManager.GarantirInstancia();
        DadosSaveSlot slot = save.SlotAtivo;
        int essencias = slot != null ? slot.essenciasPuras : 0;

        if (_txtEssenciasMentor != null)
        {
            string avisoModo = save.ModoTemporarioEditor ? "  (Modo Teste Editor)" : $"  (Slot {slot.slotIndex})";
            _txtEssenciasMentor.text = $"Essências Puras disponíveis: {essencias}{avisoModo}";
        }

        AtualizarBotaoUpgrade(_txtStatusVigor, _btnVigor, TipoUpgrade.Vigor, slot, essencias,
            "Vigor Alquímico (+1 Coração máx)");
        AtualizarBotaoUpgrade(_txtStatusColeta, _btnColeta, TipoUpgrade.Coleta, slot, essencias,
            "Maestria de Coleta (+1 Mineração)");
        AtualizarBotaoUpgrade(_txtStatusDash, _btnDash, TipoUpgrade.Dash, slot, essencias,
            "Passos de Vento (-0.3s recarga Dash)");
        AtualizarBotaoUpgrade(_txtStatusPoder, _btnPoder, TipoUpgrade.Poder, slot, essencias,
            "Poder Elemental (+1 Espada e Bomba)");
    }

    private void AtualizarBotaoUpgrade(Text label, Button btn, TipoUpgrade tipo, DadosSaveSlot slot, int essencias, string titulo)
    {
        int nivel = slot != null ? slot.ObterNivelUpgrade(tipo) : 0;
        int max = SaveManager.ObterNivelMaximo(tipo);
        int custo = SaveManager.ObterCustoProximoNivel(tipo, nivel);
        bool maximo = nivel >= max || custo < 0;
        bool podeComprar = !maximo && essencias >= custo;

        if (label != null)
        {
            if (maximo)
            {
                label.text = $"{titulo}  [Nv. {nivel}/{max}] — MÁXIMO";
                label.color = new Color(0.55f, 1f, 0.65f, 1f);
            }
            else
            {
                label.text = $"{titulo}  [Nv. {nivel}/{max}] — Custo: {custo} Ess. Puras";
                label.color = podeComprar ? Color.white : new Color(0.88f, 0.78f, 0.72f, 0.85f);
            }
        }

        if (btn != null)
        {
            btn.interactable = true;
        }
    }

    private void ResolverReferenciasUI()
    {
        if (_painelMentor != null) return;

        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null) return;

        Transform painel = canvas.transform.Find("PainelMentor");
        if (painel == null) return;

        _painelMentor = painel.gameObject;
        _txtEssenciasMentor = painel.Find("TextoEssenciasMentor")?.GetComponent<Text>();

        VincularUpgrade(painel, "BotaoUpgradeVigor", out _txtStatusVigor, out _btnVigor, ComprarVigor);
        VincularUpgrade(painel, "BotaoUpgradeColeta", out _txtStatusColeta, out _btnColeta, ComprarColeta);
        VincularUpgrade(painel, "BotaoUpgradeDash", out _txtStatusDash, out _btnDash, ComprarDash);
        VincularUpgrade(painel, "BotaoUpgradePoder", out _txtStatusPoder, out _btnPoder, ComprarPoder);

        Transform btnFechar = painel.Find("BotaoFecharMentor");
        if (btnFechar != null)
        {
            Button b = btnFechar.GetComponent<Button>();
            if (b != null)
            {
                b.onClick.RemoveAllListeners();
                b.onClick.AddListener(() =>
                {
                    SFXManager.Instance?.TocarBotao();
                    FecharPainel();
                });
            }
        }
    }

    private void VincularUpgrade(Transform painel, string nomeBotao, out Text label, out Button btn, UnityEngine.Events.UnityAction acao)
    {
        label = null;
        btn = null;
        Transform t = painel.Find(nomeBotao);
        if (t == null) return;

        label = t.Find("TextoBotao")?.GetComponent<Text>();
        btn = t.GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(acao);
        }
    }
}
