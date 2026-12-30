using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    private static readonly string[] NomesCenasIlhas =
    {
        "Ilha_01_Primavera",
        "Ilha_02_Verao",
        "Ilha_03_Outono",
        "Ilha_04_Inverno",
        "Ilha_05_Vulcanica"
    };

    private static readonly string[] TitulosIlhas =
    {
        "1. Primavera",
        "2. Atol Solar",
        "3. Ruínas do Crepúsculo",
        "4. Arquipélago Glacial",
        "5. Caldeira Primordial"
    };

    [Header("Cenas")]
    [SerializeField] private string _cenaPrimeiraIlha = "Ilha_01_Primavera";
    [SerializeField] private string _cenaMenu = "Menu";

    [Header("Painéis do Menu")]
    [SerializeField] private GameObject _painelControles;
    [SerializeField] private GameObject _painelSlotsSave;
    [SerializeField] private GameObject _painelSelecaoIlhas;
    [SerializeField] private GameObject _painelConfirmarApagar;

    [Header("Sprites de Progresso")]
    [SerializeField] private Sprite _spriteEstrelaCheia;
    [SerializeField] private Sprite _spriteEstrelaVazia;
    [SerializeField] private Sprite _spriteCadeado;

    private int _slotPendenteExclusao = -1;

    private void Awake()
    {
        Time.timeScale = 1f;
        SaveManager.GarantirInstancia(false);
    }

    private void Start()
    {
        Time.timeScale = 1f;
        ResolverReferenciasPaineis();
        ConfigurarListenersInternos();

        if (_painelControles != null) _painelControles.SetActive(false);
        if (_painelSlotsSave != null) _painelSlotsSave.SetActive(false);
        if (_painelSelecaoIlhas != null) _painelSelecaoIlhas.SetActive(false);
        if (_painelConfirmarApagar != null) _painelConfirmarApagar.SetActive(false);
    }

    public void BtnStartGame()
    {
        SFXManager.Instance?.TocarBotao();
        ResolverReferenciasPaineis();

        if (_painelSlotsSave != null)
        {
            AbrirPainelSlotsSave();
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(_cenaPrimeiraIlha);
    }

    public void AbrirPainelSlotsSave()
    {
        ResolverReferenciasPaineis();
        ConfigurarListenersInternos();

        if (_painelControles != null) _painelControles.SetActive(false);
        if (_painelSelecaoIlhas != null) _painelSelecaoIlhas.SetActive(false);
        if (_painelConfirmarApagar != null) _painelConfirmarApagar.SetActive(false);
        if (_painelSlotsSave != null) _painelSlotsSave.SetActive(true);

        _slotPendenteExclusao = -1;
        AtualizarCardsSlots();
    }

    public void FecharPainelSlotsSave()
    {
        SFXManager.Instance?.TocarBotao();
        if (_painelConfirmarApagar != null) _painelConfirmarApagar.SetActive(false);
        if (_painelSlotsSave != null) _painelSlotsSave.SetActive(false);
        _slotPendenteExclusao = -1;
    }

    public void SelecionarOuCriarSlot(int slot)
    {
        SFXManager.Instance?.TocarBotao();
        SaveManager save = SaveManager.GarantirInstancia(false);
        save.CriarOuSelecionarSlot(slot);
        AbrirPainelSelecaoIlhas();
    }

    public void PedirConfirmacaoApagarSlot(int slot)
    {
        SFXManager.Instance?.TocarBotao();
        _slotPendenteExclusao = slot;

        if (_painelConfirmarApagar == null)
        {
            ConfirmarApagarSlot();
            return;
        }

        Text txtMsg = _painelConfirmarApagar.transform.Find("MolduraConfirmacao/TextoConfirmacao")?.GetComponent<Text>();
        if (txtMsg != null)
        {
            txtMsg.text = $"Apagar permanentemente o Slot {slot}?\nTodo o progresso deste perfil será perdido.";
        }
        _painelConfirmarApagar.SetActive(true);
    }

    public void ConfirmarApagarSlot()
    {
        SFXManager.Instance?.TocarBotao();
        if (_slotPendenteExclusao >= 1 && _slotPendenteExclusao <= SaveManager.TotalSlots)
        {
            SaveManager.GarantirInstancia(false).ApagarSlot(_slotPendenteExclusao);
        }
        _slotPendenteExclusao = -1;
        if (_painelConfirmarApagar != null) _painelConfirmarApagar.SetActive(false);
        AtualizarCardsSlots();
    }

    public void CancelarApagarSlot()
    {
        SFXManager.Instance?.TocarBotao();
        _slotPendenteExclusao = -1;
        if (_painelConfirmarApagar != null) _painelConfirmarApagar.SetActive(false);
    }

    public void AbrirPainelSelecaoIlhas()
    {
        ResolverReferenciasPaineis();
        ConfigurarListenersInternos();

        if (_painelSlotsSave != null) _painelSlotsSave.SetActive(false);
        if (_painelConfirmarApagar != null) _painelConfirmarApagar.SetActive(false);
        if (_painelSelecaoIlhas != null) _painelSelecaoIlhas.SetActive(true);

        AtualizarCardsIlhas();
    }

    public void VoltarParaSlotsSave()
    {
        SFXManager.Instance?.TocarBotao();
        AbrirPainelSlotsSave();
    }

    public void FecharSelecaoIlhas()
    {
        SFXManager.Instance?.TocarBotao();
        if (_painelSelecaoIlhas != null) _painelSelecaoIlhas.SetActive(false);
    }

    public void CarregarIlha(int indiceIlha1a5)
    {
        int idx = Mathf.Clamp(indiceIlha1a5, 1, NomesCenasIlhas.Length);
        SaveManager save = SaveManager.GarantirInstancia(false);
        DadosSaveSlot slot = save.SlotAtivo;

        if (slot != null && idx > slot.ilhaMaisAltaDesbloqueada)
        {
            return;
        }

        SFXManager.Instance?.TocarBotao();
        Time.timeScale = 1f;
        string cena = NomesCenasIlhas[idx - 1];
        if (Application.CanStreamedLevelBeLoaded(cena))
        {
            SceneManager.LoadScene(cena);
        }
        else
        {
            SceneManager.LoadScene(_cenaPrimeiraIlha);
        }
    }

    public void AtualizarCardsSlots()
    {
        if (_painelSlotsSave == null) return;

        SaveManager save = SaveManager.GarantirInstancia(false);
        Transform cont = _painelSlotsSave.transform.Find("MolduraModal");
        if (cont == null) return;

        for (int s = 1; s <= SaveManager.TotalSlots; s++)
        {
            Transform card = cont.Find($"CardSlot_{s}");
            if (card == null) continue;

            DadosSaveSlot dados = save.CarregarResumoSlot(s);
            Text txtTitulo = card.Find("TituloSlot")?.GetComponent<Text>();
            Text txtInfo = card.Find("InfoSlot")?.GetComponent<Text>();
            Text txtData = card.Find("DataSlot")?.GetComponent<Text>();
            Transform trBotaoPrim = card.Find("BotaoPrincipalSlot");
            Transform trBotaoApagar = card.Find("BotaoApagarSlot");

            if (dados.ocupado)
            {
                if (txtTitulo != null) txtTitulo.text = $"Slot {s}";
                if (txtInfo != null)
                {
                    txtInfo.text =
                        $"Ilha Alcançada: {dados.ilhaMaisAltaDesbloqueada}/5\n" +
                        $"★ Estrelas: {dados.TotalEstrelas()}/15\n" +
                        $"Essências Puras: {dados.essenciasPuras}";
                    txtInfo.color = new Color(0.98f, 0.95f, 0.88f, 1f);
                }
                if (txtData != null)
                {
                    txtData.text = string.IsNullOrEmpty(dados.ultimaAtualizacao)
                        ? "Salvo recentemente"
                        : $"Último save:\n{dados.ultimaAtualizacao}";
                }
                Text txtBtn = trBotaoPrim?.Find("TextoBotao")?.GetComponent<Text>();
                if (txtBtn != null) txtBtn.text = "Continuar";
                if (trBotaoApagar != null) trBotaoApagar.gameObject.SetActive(true);
            }
            else
            {
                if (txtTitulo != null) txtTitulo.text = $"Slot {s} — Vazio";
                if (txtInfo != null)
                {
                    txtInfo.text = "Perfil disponível\n\nInicie uma nova\njornada alquímica!";
                    txtInfo.color = new Color(0.82f, 0.80f, 0.76f, 0.9f);
                }
                if (txtData != null) txtData.text = string.Empty;
                Text txtBtn = trBotaoPrim?.Find("TextoBotao")?.GetComponent<Text>();
                if (txtBtn != null) txtBtn.text = "Novo Jogo";
                if (trBotaoApagar != null) trBotaoApagar.gameObject.SetActive(false);
            }
        }
    }

    public void AtualizarCardsIlhas()
    {
        if (_painelSelecaoIlhas == null) return;

        SaveManager save = SaveManager.GarantirInstancia(false);
        DadosSaveSlot slot = save.SlotAtivo;
        Transform cont = _painelSelecaoIlhas.transform.Find("MolduraModal");
        if (cont == null) return;

        Text txtCabecalho = cont.Find("TextoCabecalhoSlot")?.GetComponent<Text>();
        if (txtCabecalho != null)
        {
            if (slot != null)
            {
                txtCabecalho.text = $"Slot {slot.slotIndex}  •  ★ {slot.TotalEstrelas()}/15  •  Essências Puras: {slot.essenciasPuras}";
            }
            else
            {
                txtCabecalho.text = "Selecione um perfil de save";
            }
        }

        int maxDesbloqueada = slot != null ? slot.ilhaMaisAltaDesbloqueada : 1;

        for (int i = 1; i <= SaveManager.TotalIlhas; i++)
        {
            Transform card = cont.Find($"CardIlha_{i}");
            if (card == null) continue;

            bool desbloqueada = i <= maxDesbloqueada;
            int estrelas = slot != null ? slot.estrelasPorIlha[i - 1] : 0;
            float melhorTempo = slot != null ? slot.melhoresTempos[i - 1] : 0f;

            Image imgCard = card.GetComponent<Image>();
            if (imgCard != null)
            {
                imgCard.color = desbloqueada ? Color.white : new Color(0.56f, 0.54f, 0.58f, 0.92f);
            }

            Text txtNome = card.Find("NomeIlha")?.GetComponent<Text>();
            if (txtNome != null)
            {
                txtNome.text = TitulosIlhas[i - 1];
                txtNome.color = desbloqueada ? new Color(1f, 0.92f, 0.52f, 1f) : new Color(0.70f, 0.70f, 0.72f, 1f);
            }

            Image imgMini = card.Find("MiniaturaIlha")?.GetComponent<Image>();
            if (imgMini != null)
            {
                imgMini.color = desbloqueada ? Color.white : new Color(0.35f, 0.35f, 0.38f, 0.85f);
            }

            Transform trCadeado = card.Find("IconeCadeado");
            if (trCadeado != null)
            {
                trCadeado.gameObject.SetActive(!desbloqueada);
                Image imgCad = trCadeado.GetComponent<Image>();
                if (imgCad != null && _spriteCadeado != null) imgCad.sprite = _spriteCadeado;
            }

            Transform trEstrelas = card.Find("GrupoEstrelas");
            if (trEstrelas != null)
            {
                trEstrelas.gameObject.SetActive(desbloqueada);
                for (int e = 1; e <= 3; e++)
                {
                    Image imgEst = trEstrelas.Find($"Estrela_{e}")?.GetComponent<Image>();
                    if (imgEst != null)
                    {
                        imgEst.sprite = e <= estrelas ? _spriteEstrelaCheia : _spriteEstrelaVazia;
                        imgEst.color = Color.white;
                    }
                }
            }

            Text txtTempo = card.Find("TempoIlha")?.GetComponent<Text>();
            if (txtTempo != null)
            {
                if (!desbloqueada)
                {
                    txtTempo.text = "Bloqueada";
                    txtTempo.color = new Color(0.78f, 0.62f, 0.62f, 1f);
                }
                else
                {
                    txtTempo.text = melhorTempo > 0.01f
                        ? $"Melhor: {SaveManager.FormatarTempo(melhorTempo)}"
                        : "Ainda não concluída";
                    txtTempo.color = new Color(0.95f, 0.94f, 0.88f, 1f);
                }
            }

            Button btnJogar = card.Find("BotaoJogarIlha")?.GetComponent<Button>();
            Text txtBtnJogar = card.Find("BotaoJogarIlha/TextoBotao")?.GetComponent<Text>();
            if (btnJogar != null)
            {
                btnJogar.interactable = desbloqueada;
            }
            if (txtBtnJogar != null)
            {
                txtBtnJogar.text = desbloqueada ? "Jogar" : "Bloqueada";
                txtBtnJogar.color = desbloqueada ? Color.white : new Color(0.68f, 0.68f, 0.70f, 0.9f);
            }
        }
    }

    public void BtnAbrirControles()
    {
        SFXManager.Instance?.TocarBotao();
        if (_painelControles != null)
        {
            _painelControles.SetActive(true);
        }
    }

    public void BtnFecharControles()
    {
        SFXManager.Instance?.TocarBotao();
        if (_painelControles != null)
        {
            _painelControles.SetActive(false);
        }
    }

    public void BtnVoltarMenu()
    {
        SFXManager.Instance?.TocarBotao();
        Time.timeScale = 1f;
        SceneManager.LoadScene(_cenaMenu);
    }

    public void BtnQuit()
    {
        SFXManager.Instance?.TocarBotao();
        Debug.Log("Sair do jogo");
        Application.Quit();
    }

    private void ResolverReferenciasPaineis()
    {
        Canvas cv = FindAnyObjectByType<Canvas>();
        if (cv == null) return;

        if (_painelControles == null) _painelControles = cv.transform.Find("PainelControles")?.gameObject;
        if (_painelSlotsSave == null) _painelSlotsSave = cv.transform.Find("PainelSlotsSave")?.gameObject;
        if (_painelSelecaoIlhas == null) _painelSelecaoIlhas = cv.transform.Find("PainelSelecaoIlhas")?.gameObject;
        if (_painelConfirmarApagar == null && _painelSlotsSave != null)
        {
            _painelConfirmarApagar = _painelSlotsSave.transform.Find("PainelConfirmarApagar")?.gameObject;
        }
    }

    private void ConfigurarListenersInternos()
    {
        if (_painelSlotsSave != null)
        {
            Transform mod = _painelSlotsSave.transform.Find("MolduraModal");
            if (mod != null)
            {
                for (int s = 1; s <= SaveManager.TotalSlots; s++)
                {
                    int slotNum = s;
                    Transform card = mod.Find($"CardSlot_{s}");
                    if (card == null) continue;

                    Button btnPrim = card.Find("BotaoPrincipalSlot")?.GetComponent<Button>();
                    if (btnPrim != null)
                    {
                        btnPrim.onClick.RemoveAllListeners();
                        btnPrim.onClick.AddListener(() => SelecionarOuCriarSlot(slotNum));
                    }

                    Button btnApagar = card.Find("BotaoApagarSlot")?.GetComponent<Button>();
                    if (btnApagar != null)
                    {
                        btnApagar.onClick.RemoveAllListeners();
                        btnApagar.onClick.AddListener(() => PedirConfirmacaoApagarSlot(slotNum));
                    }
                }

                Button btnVoltar = mod.Find("BotaoVoltarSlots")?.GetComponent<Button>();
                if (btnVoltar != null)
                {
                    btnVoltar.onClick.RemoveAllListeners();
                    btnVoltar.onClick.AddListener(FecharPainelSlotsSave);
                }
            }
        }

        if (_painelConfirmarApagar != null)
        {
            Transform modConf = _painelConfirmarApagar.transform.Find("MolduraConfirmacao");
            if (modConf != null)
            {
                Button btnConf = modConf.Find("BotaoConfirmarApagar")?.GetComponent<Button>();
                if (btnConf != null)
                {
                    btnConf.onClick.RemoveAllListeners();
                    btnConf.onClick.AddListener(ConfirmarApagarSlot);
                }

                Button btnCanc = modConf.Find("BotaoCancelarApagar")?.GetComponent<Button>();
                if (btnCanc != null)
                {
                    btnCanc.onClick.RemoveAllListeners();
                    btnCanc.onClick.AddListener(CancelarApagarSlot);
                }
            }
        }

        if (_painelSelecaoIlhas != null)
        {
            Transform mod = _painelSelecaoIlhas.transform.Find("MolduraModal");
            if (mod != null)
            {
                for (int i = 1; i <= SaveManager.TotalIlhas; i++)
                {
                    int ilhaNum = i;
                    Button btnJogar = mod.Find($"CardIlha_{i}/BotaoJogarIlha")?.GetComponent<Button>();
                    if (btnJogar != null)
                    {
                        btnJogar.onClick.RemoveAllListeners();
                        btnJogar.onClick.AddListener(() => CarregarIlha(ilhaNum));
                    }
                }

                Button btnTrocar = mod.Find("BotaoTrocarSlot")?.GetComponent<Button>();
                if (btnTrocar != null)
                {
                    btnTrocar.onClick.RemoveAllListeners();
                    btnTrocar.onClick.AddListener(VoltarParaSlotsSave);
                }

                Button btnMenu = mod.Find("BotaoVoltarMenuIlhas")?.GetComponent<Button>();
                if (btnMenu != null)
                {
                    btnMenu.onClick.RemoveAllListeners();
                    btnMenu.onClick.AddListener(FecharSelecaoIlhas);
                }
            }
        }
    }
}
