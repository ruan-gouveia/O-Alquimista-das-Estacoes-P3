using System;
using System.IO;
using UnityEngine;

public enum TipoUpgrade
{
    Vigor = 0,
    Coleta = 1,
    Dash = 2,
    Poder = 3
}

[Serializable]
public class DadosSaveSlot
{
    public int slotIndex;
    public bool ocupado;
    public string ultimaAtualizacao = string.Empty;
    public int ilhaMaisAltaDesbloqueada = 1;
    public int essenciasPuras;
    public int[] estrelasPorIlha = new int[5];
    public float[] melhoresTempos = new float[5];

    public int nivelVigor;
    public int nivelColeta;
    public int nivelDash;
    public int nivelPoder;

    public static DadosSaveSlot CriarVazio(int slot)
    {
        return new DadosSaveSlot
        {
            slotIndex = slot,
            ocupado = false,
            ultimaAtualizacao = string.Empty,
            ilhaMaisAltaDesbloqueada = 1,
            essenciasPuras = 0,
            estrelasPorIlha = new int[5],
            melhoresTempos = new float[5],
            nivelVigor = 0,
            nivelColeta = 0,
            nivelDash = 0,
            nivelPoder = 0
        };
    }

    public static DadosSaveSlot CriarNovo(int slot)
    {
        DadosSaveSlot d = CriarVazio(slot);
        d.ocupado = true;
        d.ultimaAtualizacao = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
        return d;
    }

    public void Normalizar(int slotEsperado)
    {
        slotIndex = slotEsperado;
        ilhaMaisAltaDesbloqueada = Mathf.Clamp(ilhaMaisAltaDesbloqueada, 1, 5);
        essenciasPuras = Mathf.Max(0, essenciasPuras);

        if (estrelasPorIlha == null || estrelasPorIlha.Length != 5)
        {
            int[] novo = new int[5];
            if (estrelasPorIlha != null)
            {
                Array.Copy(estrelasPorIlha, novo, Mathf.Min(5, estrelasPorIlha.Length));
            }
            estrelasPorIlha = novo;
        }

        if (melhoresTempos == null || melhoresTempos.Length != 5)
        {
            float[] novo = new float[5];
            if (melhoresTempos != null)
            {
                Array.Copy(melhoresTempos, novo, Mathf.Min(5, melhoresTempos.Length));
            }
            melhoresTempos = novo;
        }

        for (int i = 0; i < 5; i++)
        {
            estrelasPorIlha[i] = Mathf.Clamp(estrelasPorIlha[i], 0, 3);
            if (melhoresTempos[i] < 0f) melhoresTempos[i] = 0f;
        }

        nivelVigor = Mathf.Clamp(nivelVigor, 0, SaveManager.ObterNivelMaximo(TipoUpgrade.Vigor));
        nivelColeta = Mathf.Clamp(nivelColeta, 0, SaveManager.ObterNivelMaximo(TipoUpgrade.Coleta));
        nivelDash = Mathf.Clamp(nivelDash, 0, SaveManager.ObterNivelMaximo(TipoUpgrade.Dash));
        nivelPoder = Mathf.Clamp(nivelPoder, 0, SaveManager.ObterNivelMaximo(TipoUpgrade.Poder));
    }

    public int TotalEstrelas()
    {
        if (estrelasPorIlha == null) return 0;
        int total = 0;
        for (int i = 0; i < estrelasPorIlha.Length; i++)
        {
            total += Mathf.Clamp(estrelasPorIlha[i], 0, 3);
        }
        return total;
    }

    public int ObterNivelUpgrade(TipoUpgrade tipo)
    {
        return tipo switch
        {
            TipoUpgrade.Vigor => nivelVigor,
            TipoUpgrade.Coleta => nivelColeta,
            TipoUpgrade.Dash => nivelDash,
            TipoUpgrade.Poder => nivelPoder,
            _ => 0
        };
    }

    public void DefinirNivelUpgrade(TipoUpgrade tipo, int nivel)
    {
        int clamped = Mathf.Clamp(nivel, 0, SaveManager.ObterNivelMaximo(tipo));
        switch (tipo)
        {
            case TipoUpgrade.Vigor:
                nivelVigor = clamped;
                break;
            case TipoUpgrade.Coleta:
                nivelColeta = clamped;
                break;
            case TipoUpgrade.Dash:
                nivelDash = clamped;
                break;
            case TipoUpgrade.Poder:
                nivelPoder = clamped;
                break;
        }
    }
}

public class SaveManager : MonoBehaviour
{
    public const int TotalSlots = 3;
    public const int TotalIlhas = 5;

    private static readonly int[] CustosVigor = { 3, 6 };
    private static readonly int[] CustosColeta = { 3, 5 };
    private static readonly int[] CustosDash = { 2, 4, 6 };
    private static readonly int[] CustosPoder = { 4, 7 };

    public static SaveManager Instance { get; private set; }
    public static event Action<DadosSaveSlot> OnSaveAlterado;
    public static event Action<TipoUpgrade, int> OnUpgradeComprado;

    public DadosSaveSlot SlotAtivo { get; private set; }
    public bool ModoTemporarioEditor { get; private set; }

    public static int BonusVidaMaxima => Instance != null && Instance.SlotAtivo != null ? Instance.SlotAtivo.nivelVigor : 0;
    public static int BonusDanoColeta => Instance != null && Instance.SlotAtivo != null ? Instance.SlotAtivo.nivelColeta : 0;
    public static float ReducaoCooldownDash => (Instance != null && Instance.SlotAtivo != null ? Instance.SlotAtivo.nivelDash : 0) * 0.3f;
    public static int BonusPoderElemental => Instance != null && Instance.SlotAtivo != null ? Instance.SlotAtivo.nivelPoder : 0;
    public static int EssenciasPurasAtuais => Instance != null && Instance.SlotAtivo != null ? Instance.SlotAtivo.essenciasPuras : 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public static SaveManager GarantirInstancia(bool criarSlotTemporarioSeNulo = true)
    {
        if (Instance == null)
        {
            SaveManager existente = FindAnyObjectByType<SaveManager>();
            if (existente != null)
            {
                Instance = existente;
            }
            else
            {
                GameObject go = new GameObject("SaveManager");
                Instance = go.AddComponent<SaveManager>();
            }
        }

        if (criarSlotTemporarioSeNulo && Instance.SlotAtivo == null)
        {
            Instance.IniciarSlotTemporarioMemoria();
        }

        return Instance;
    }

    public void IniciarSlotTemporarioMemoria()
    {
        ModoTemporarioEditor = true;
        SlotAtivo = DadosSaveSlot.CriarNovo(0);
        OnSaveAlterado?.Invoke(SlotAtivo);
    }

    public string ObterCaminhoSlot(int slot)
    {
        int s = Mathf.Clamp(slot, 1, TotalSlots);
        return Path.Combine(Application.persistentDataPath, $"save_slot_{s}.json");
    }

    public DadosSaveSlot CarregarResumoSlot(int slot)
    {
        if (slot < 1 || slot > TotalSlots)
        {
            return DadosSaveSlot.CriarVazio(slot);
        }

        string caminho = ObterCaminhoSlot(slot);
        if (!File.Exists(caminho))
        {
            return DadosSaveSlot.CriarVazio(slot);
        }

        try
        {
            string json = File.ReadAllText(caminho);
            if (string.IsNullOrWhiteSpace(json))
            {
                return DadosSaveSlot.CriarVazio(slot);
            }

            DadosSaveSlot dados = JsonUtility.FromJson<DadosSaveSlot>(json);
            if (dados == null)
            {
                return DadosSaveSlot.CriarVazio(slot);
            }

            dados.Normalizar(slot);
            return dados;
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[SaveManager] Falha ao ler {caminho}: {ex.Message}");
            return DadosSaveSlot.CriarVazio(slot);
        }
    }

    public DadosSaveSlot CriarOuSelecionarSlot(int slot)
    {
        int s = Mathf.Clamp(slot, 1, TotalSlots);
        DadosSaveSlot resumo = CarregarResumoSlot(s);

        ModoTemporarioEditor = false;
        if (!resumo.ocupado)
        {
            SlotAtivo = DadosSaveSlot.CriarNovo(s);
            SalvarSlotAtivo();
        }
        else
        {
            SlotAtivo = resumo;
            OnSaveAlterado?.Invoke(SlotAtivo);
        }

        return SlotAtivo;
    }

    public void ApagarSlot(int slot)
    {
        if (slot < 1 || slot > TotalSlots) return;

        string caminho = ObterCaminhoSlot(slot);
        try
        {
            if (File.Exists(caminho))
            {
                File.Delete(caminho);
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[SaveManager] Falha ao apagar {caminho}: {ex.Message}");
        }

        if (SlotAtivo != null && !ModoTemporarioEditor && SlotAtivo.slotIndex == slot)
        {
            SlotAtivo = null;
        }

        OnSaveAlterado?.Invoke(SlotAtivo);
    }

    public void SalvarSlotAtivo()
    {
        if (SlotAtivo == null) return;

        SlotAtivo.ocupado = true;
        SlotAtivo.ultimaAtualizacao = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

        if (ModoTemporarioEditor || SlotAtivo.slotIndex < 1 || SlotAtivo.slotIndex > TotalSlots)
        {
            OnSaveAlterado?.Invoke(SlotAtivo);
            return;
        }

        SlotAtivo.Normalizar(SlotAtivo.slotIndex);
        string caminho = ObterCaminhoSlot(SlotAtivo.slotIndex);
        try
        {
            string dir = Path.GetDirectoryName(caminho);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            string json = JsonUtility.ToJson(SlotAtivo, true);
            File.WriteAllText(caminho, json);
        }
        catch (Exception ex)
        {
            Debug.LogError($"[SaveManager] Erro ao gravar {caminho}: {ex.Message}");
        }

        OnSaveAlterado?.Invoke(SlotAtivo);
    }

    public int RegistrarVitoriaIlha(int indiceIlha1a5, float tempoSegundos, int estrelas)
    {
        if (SlotAtivo == null) IniciarSlotTemporarioMemoria();

        int idx = Mathf.Clamp(indiceIlha1a5, 1, TotalIlhas) - 1;
        int estrelasClamped = Mathf.Clamp(estrelas, 1, 3);
        float tempoSeguro = Mathf.Max(0.1f, tempoSegundos);

        int estrelasAnteriores = SlotAtivo.estrelasPorIlha[idx];
        int novasEstrelas = Mathf.Max(0, estrelasClamped - estrelasAnteriores);
        SlotAtivo.estrelasPorIlha[idx] = Mathf.Max(estrelasAnteriores, estrelasClamped);

        float melhorAtual = SlotAtivo.melhoresTempos[idx];
        if (melhorAtual <= 0.01f || tempoSeguro < melhorAtual)
        {
            SlotAtivo.melhoresTempos[idx] = tempoSeguro;
        }

        int proximaDesbloqueada = Mathf.Clamp(indiceIlha1a5 + 1, 1, TotalIlhas);
        if (proximaDesbloqueada > SlotAtivo.ilhaMaisAltaDesbloqueada)
        {
            SlotAtivo.ilhaMaisAltaDesbloqueada = proximaDesbloqueada;
        }

        int essenciasGanhas = 3 + novasEstrelas;
        SlotAtivo.essenciasPuras += essenciasGanhas;

        SalvarSlotAtivo();
        return essenciasGanhas;
    }

    public void AdicionarEssenciasPuras(int qtd)
    {
        if (qtd <= 0) return;
        if (SlotAtivo == null) IniciarSlotTemporarioMemoria();

        SlotAtivo.essenciasPuras += qtd;
        SalvarSlotAtivo();
    }

    public bool TentarComprarUpgrade(TipoUpgrade tipo)
    {
        if (SlotAtivo == null) IniciarSlotTemporarioMemoria();

        int nivelAtual = SlotAtivo.ObterNivelUpgrade(tipo);
        int custo = ObterCustoProximoNivel(tipo, nivelAtual);
        if (custo < 0 || SlotAtivo.essenciasPuras < custo)
        {
            return false;
        }

        SlotAtivo.essenciasPuras -= custo;
        int novoNivel = nivelAtual + 1;
        SlotAtivo.DefinirNivelUpgrade(tipo, novoNivel);

        SalvarSlotAtivo();
        OnUpgradeComprado?.Invoke(tipo, novoNivel);
        return true;
    }

    public static int ObterNivelMaximo(TipoUpgrade tipo)
    {
        return tipo switch
        {
            TipoUpgrade.Vigor => CustosVigor.Length,
            TipoUpgrade.Coleta => CustosColeta.Length,
            TipoUpgrade.Dash => CustosDash.Length,
            TipoUpgrade.Poder => CustosPoder.Length,
            _ => 0
        };
    }

    public static int ObterCustoProximoNivel(TipoUpgrade tipo, int nivelAtual)
    {
        int[] tabela = tipo switch
        {
            TipoUpgrade.Vigor => CustosVigor,
            TipoUpgrade.Coleta => CustosColeta,
            TipoUpgrade.Dash => CustosDash,
            TipoUpgrade.Poder => CustosPoder,
            _ => null
        };

        if (tabela == null || nivelAtual < 0 || nivelAtual >= tabela.Length)
        {
            return -1;
        }

        return tabela[nivelAtual];
    }

    public static string ObterNomeUpgrade(TipoUpgrade tipo)
    {
        return tipo switch
        {
            TipoUpgrade.Vigor => "Vigor Alquímico",
            TipoUpgrade.Coleta => "Maestria de Coleta",
            TipoUpgrade.Dash => "Passos de Vento",
            TipoUpgrade.Poder => "Poder Elemental",
            _ => "Upgrade"
        };
    }

    public static string ObterDescricaoUpgrade(TipoUpgrade tipo)
    {
        return tipo switch
        {
            TipoUpgrade.Vigor => "+1 Coração de vida máxima permanente",
            TipoUpgrade.Coleta => "+1 Dano de mineração em recursos",
            TipoUpgrade.Dash => "-0.3s na recarga do Dash Alquímico",
            TipoUpgrade.Poder => "+1 Dano na Espada e na Bomba Alquímica",
            _ => string.Empty
        };
    }

    public static string FormatarTempo(float segundos)
    {
        if (segundos <= 0.01f) return "--:--";
        int total = Mathf.FloorToInt(segundos);
        int min = total / 60;
        int seg = total % 60;
        return $"{min:00}:{seg:00}";
    }
}
