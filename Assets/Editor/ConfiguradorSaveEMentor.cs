using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public static class ConfiguradorSaveEMentor
{
    private const string PastaPixelArt = "Assets/Sprites/PixelArt";
    private const string PastaUI = "Assets/Sprites/UI";
    private const string CaminhoPrefabSave = "Assets/Prefabs/SaveManager.prefab";
    private const string CaminhoPrefabMentor = "Assets/Prefabs/NPC_Mentor.prefab";
    private const string CaminhoPrefabCanvas = "Assets/Prefabs/Canvas_Gameplay.prefab";

    private static readonly string[] CenasCincoIlhas =
    {
        "Assets/Scenes/Ilha_01_Primavera.unity",
        "Assets/Scenes/Ilha_02_Verao.unity",
        "Assets/Scenes/Ilha_03_Outono.unity",
        "Assets/Scenes/Ilha_04_Inverno.unity",
        "Assets/Scenes/Ilha_05_Vulcanica.unity"
    };

    private static readonly float[] MetasTempoIlhas = { 180f, 210f, 240f, 270f, 300f };

    private static readonly string[] MiniaturasIlhas =
    {
        "Assets/Sprites/PixelArt/Arvore_Primavera.png",
        "Assets/Sprites/PixelArt/Arvore_Verao.png",
        "Assets/Sprites/PixelArt/Arvore_Outono.png",
        "Assets/Sprites/PixelArt/Arvore_Inverno.png",
        "Assets/Sprites/PixelArt/Geiser_Erupcao.png"
    };

    [MenuItem("Alquimista/Configurar Save, Mentor e Upgrades")]
    public static void AplicarTudo()
    {
        GeradorSpritesPixelArt.GerarSpritesMentorEProgressoMenu();

        CriarOuAtualizarPrefabSaveManager();
        CriarOuAtualizarPrefabMentor();
        AtualizarPrefabCanvasGameplay();
        ConfigurarCincoIlhas();
        ConfigurarCenaMenu();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorSceneManager.OpenScene("Assets/Scenes/Ilha_01_Primavera.unity", OpenSceneMode.Single);
        Debug.Log("[ConfiguradorSaveEMentor] SaveManager, Menu (3 slots + Seleção de Ilhas), NPC Mentor, PainelMentor, HUD 7 corações e 5 ilhas configurados!");
    }

    private static void CriarOuAtualizarPrefabSaveManager()
    {
        GameObject root = new GameObject("SaveManager");
        root.AddComponent<SaveManager>();
        PrefabUtility.SaveAsPrefabAsset(root, CaminhoPrefabSave);
        Object.DestroyImmediate(root);
    }

    private static void CriarOuAtualizarPrefabMentor()
    {
        Sprite[] framesIdle = new Sprite[4];
        for (int i = 0; i < 4; i++)
        {
            framesIdle[i] = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/NPC_Mentor_Idle_{i}.png");
        }

        GameObject root = new GameObject("NPC_Mentor");
        root.layer = 0;
        root.transform.localScale = Vector3.one;

        SpriteRenderer sr = root.AddComponent<SpriteRenderer>();
        sr.sprite = framesIdle[0];
        sr.color = Color.white;
        sr.sortingLayerName = "Default";

        BoxCollider2D col = root.AddComponent<BoxCollider2D>();
        col.isTrigger = false;
        col.size = new Vector2(0.75f, 0.55f);
        col.offset = new Vector2(0f, -0.25f);

        OrdenacaoProfundidade op = root.AddComponent<OrdenacaoProfundidade>();
        SerializedObject soOp = new SerializedObject(op);
        soOp.FindProperty("_objetoEstatico").boolValue = true;
        soOp.ApplyModifiedPropertiesWithoutUndo();

        ConstrutorIlhas.AlinharSombraAoSprite(root);

        AnimadorSprite2D anim = root.AddComponent<AnimadorSprite2D>();
        SerializedObject soAnim = new SerializedObject(anim);
        soAnim.FindProperty("_modo").enumValueIndex = (int)ModoAnimador2D.Caminhada;
        SerializedProperty propIdle = soAnim.FindProperty("_framesIdle");
        propIdle.arraySize = framesIdle.Length;
        for (int i = 0; i < framesIdle.Length; i++)
        {
            propIdle.GetArrayElementAtIndex(i).objectReferenceValue = framesIdle[i];
        }
        soAnim.FindProperty("_framesMovimento").arraySize = 0;
        soAnim.FindProperty("_fpsIdle").floatValue = 4.2f;
        soAnim.FindProperty("_anguloBalanco").floatValue = 0f;
        soAnim.FindProperty("_sombra").objectReferenceValue = root.transform.Find("Sombra");
        soAnim.FindProperty("_emitirParticulasPasso").boolValue = false;
        soAnim.ApplyModifiedPropertiesWithoutUndo();

        root.AddComponent<NPCMentorAlquimico>();

        PrefabUtility.SaveAsPrefabAsset(root, CaminhoPrefabMentor);
        Object.DestroyImmediate(root);
    }

    private static void AtualizarPrefabCanvasGameplay()
    {
        GameObject root = PrefabUtility.LoadPrefabContents(CaminhoPrefabCanvas);
        if (root == null)
        {
            Debug.LogError("[ConfiguradorSaveEMentor] Canvas_Gameplay.prefab não encontrado!");
            return;
        }

        Font fonte = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        Sprite spPainel = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_PainelMadeira.png");
        Sprite spBotaoNormal = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_BotaoNormal.png");
        Sprite spBotaoHover = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_BotaoHover.png");
        Sprite spCoracaoCheio = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_CoracaoCheio.png");
        Sprite spCoracaoVazio = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_CoracaoVazio.png");
        Sprite spEstrelaCheia = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_EstrelaCheia.png");
        Sprite spEstrelaVazia = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_EstrelaVazia.png");
        Sprite spEssenciaPura = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_EssenciaPura.png");
        Sprite spIconeDash = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_IconeDash.png");
        Sprite spPicareta = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/Ferramenta_Picareta.png");
        Sprite spEspada = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/Ferramenta_Espada.png");
        Sprite spMentorIcon = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/NPC_Mentor_Idle_0.png");

        // 1. Expandir BarraCoracoes para suportar até 7 corações sem colidir com PainelDash
        Image[] coracoes = new Image[7];
        Transform barraCor = root.transform.Find("BarraCoracoes");
        if (barraCor != null)
        {
            RectTransform rtBarra = barraCor.GetComponent<RectTransform>();
            rtBarra.anchorMin = new Vector2(0f, 1f);
            rtBarra.anchorMax = new Vector2(0f, 1f);
            rtBarra.pivot = new Vector2(0f, 1f);
            rtBarra.anchoredPosition = new Vector2(18f, -16f);
            rtBarra.sizeDelta = new Vector2(226f, 36f);

            for (int i = 0; i < 7; i++)
            {
                string nomeCor = $"Coracao_{i + 1}";
                Transform cTr = barraCor.Find(nomeCor);
                GameObject cGo;
                if (cTr == null)
                {
                    cGo = new GameObject(nomeCor, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                    cGo.transform.SetParent(barraCor, false);
                }
                else
                {
                    cGo = cTr.gameObject;
                }

                RectTransform rtC = cGo.GetComponent<RectTransform>();
                rtC.anchorMin = new Vector2(0f, 0.5f);
                rtC.anchorMax = new Vector2(0f, 0.5f);
                rtC.pivot = new Vector2(0f, 0.5f);
                rtC.anchoredPosition = new Vector2(i * 32f, 0f);
                rtC.sizeDelta = new Vector2(30f, 30f);

                Image imgC = cGo.GetComponent<Image>();
                imgC.sprite = spCoracaoCheio;
                imgC.preserveAspect = true;
                imgC.color = Color.white;
                imgC.raycastTarget = false;
                cGo.SetActive(i < 5);
                coracoes[i] = imgC;
            }
        }

        // Reposicionar PainelDash para ficar sempre limpo à direita dos 7 corações (x = 252..424)
        Transform painelDash = root.transform.Find("PainelDash");
        if (painelDash != null)
        {
            RectTransform rtDash = painelDash.GetComponent<RectTransform>();
            rtDash.anchoredPosition = new Vector2(252f, -16f);
            rtDash.sizeDelta = new Vector2(172f, 36f);
            Transform bf = painelDash.Find("DashBarraFundo");
            if (bf != null)
            {
                RectTransform rtBf = bf.GetComponent<RectTransform>();
                rtBf.anchoredPosition = new Vector2(34f, 0f);
                rtBf.sizeDelta = new Vector2(78f, 14f);
            }
        }

        // 2. PainelProgressoHUD no topo-centro (Cronômetro mm:ss + Essências Puras)
        Transform oldProg = root.transform.Find("PainelProgressoHUD");
        if (oldProg != null) Object.DestroyImmediate(oldProg.gameObject);

        GameObject painelProg = new GameObject("PainelProgressoHUD", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        painelProg.transform.SetParent(root.transform, false);
        if (painelDash != null) painelProg.transform.SetSiblingIndex(painelDash.GetSiblingIndex() + 1);

        RectTransform rtProg = painelProg.GetComponent<RectTransform>();
        rtProg.anchorMin = new Vector2(0.5f, 1f);
        rtProg.anchorMax = new Vector2(0.5f, 1f);
        rtProg.pivot = new Vector2(0.5f, 1f);
        rtProg.anchoredPosition = new Vector2(0f, -16f);
        rtProg.sizeDelta = new Vector2(228f, 36f);
        Image imgProg = painelProg.GetComponent<Image>();
        imgProg.sprite = spPainel;
        imgProg.type = Image.Type.Sliced;
        imgProg.color = Color.white;
        imgProg.raycastTarget = false;

        Text txtCrono = CriarTextoFilho(painelProg.transform, "TextoCronometro", "00:00", fonte, 16,
            new Color(0.98f, 0.96f, 0.88f, 1f), TextAnchor.MiddleCenter,
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
            new Vector2(14f, 0f), new Vector2(82f, 24f));

        CriarTextoFilho(painelProg.transform, "SeparadorProgresso", "|", fonte, 15,
            new Color(0.86f, 0.72f, 0.42f, 0.85f), TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(-2f, 0f), new Vector2(14f, 24f));

        CriarImagemFilho(painelProg.transform, "IconeEssenciaPura", spEssenciaPura,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(24f, 0f), new Vector2(22f, 22f), true);

        Text txtEssPura = CriarTextoFilho(painelProg.transform, "TextoEssenciasPuras", "0", fonte, 16,
            new Color(1f, 0.90f, 0.44f, 1f), TextAnchor.MiddleLeft,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 0.5f),
            new Vector2(40f, 0f), new Vector2(64f, 24f));

        // 3. PainelMentor (Modal de Upgrades Permanentes — inativo por padrão)
        Transform oldMentor = root.transform.Find("PainelMentor");
        if (oldMentor != null) Object.DestroyImmediate(oldMentor.gameObject);

        GameObject painelMentor = new GameObject("PainelMentor", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        painelMentor.transform.SetParent(root.transform, false);
        Transform painelBanc = root.transform.Find("PainelBancada");
        if (painelBanc != null) painelMentor.transform.SetSiblingIndex(painelBanc.GetSiblingIndex() + 1);

        RectTransform rtMentor = painelMentor.GetComponent<RectTransform>();
        rtMentor.anchorMin = new Vector2(0.5f, 0.5f);
        rtMentor.anchorMax = new Vector2(0.5f, 0.5f);
        rtMentor.pivot = new Vector2(0.5f, 0.5f);
        rtMentor.anchoredPosition = Vector2.zero;
        rtMentor.sizeDelta = new Vector2(760f, 470f);
        Image imgMentor = painelMentor.GetComponent<Image>();
        imgMentor.sprite = spPainel;
        imgMentor.type = Image.Type.Sliced;
        imgMentor.color = Color.white;

        GameObject fundoInternoMentor = new GameObject("FundoInterno", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        fundoInternoMentor.transform.SetParent(painelMentor.transform, false);
        RectTransform rtFIM = fundoInternoMentor.GetComponent<RectTransform>();
        rtFIM.anchorMin = Vector2.zero;
        rtFIM.anchorMax = Vector2.one;
        rtFIM.offsetMin = new Vector2(12f, 12f);
        rtFIM.offsetMax = new Vector2(-12f, -12f);
        Image imgFIM = fundoInternoMentor.GetComponent<Image>();
        imgFIM.color = new Color(0.11f, 0.08f, 0.14f, 0.94f);
        imgFIM.raycastTarget = false;

        CriarImagemFilho(painelMentor.transform, "IconeMentorHeader", spMentorIcon,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0.5f, 0.5f),
            new Vector2(56f, -44f), new Vector2(56f, 56f), true);

        CriarTextoFilho(painelMentor.transform, "TituloMentor", "Mentor Alquímico — Upgrades Permanentes", fonte, 24,
            new Color(1f, 0.90f, 0.44f, 1f), TextAnchor.MiddleCenter,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(18f, -18f), new Vector2(640f, 34f));

        CriarTextoFilho(painelMentor.transform, "TextoEssenciasMentor", "Essências Puras disponíveis: 0", fonte, 15,
            new Color(0.56f, 0.96f, 1f, 1f), TextAnchor.MiddleCenter,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(18f, -56f), new Vector2(640f, 24f));

        CriarBotaoUpgradeMentor(painelMentor.transform, "BotaoUpgradeVigor", new Vector2(0f, 94f), new Vector2(676f, 54f),
            "Vigor Alquímico (+1 Coração máx)  [Nv. 0/2] — Custo: 3 Ess. Puras",
            spBotaoNormal, spBotaoHover, spCoracaoCheio, spEssenciaPura, fonte);

        CriarBotaoUpgradeMentor(painelMentor.transform, "BotaoUpgradeColeta", new Vector2(0f, 32f), new Vector2(676f, 54f),
            "Maestria de Coleta (+1 Mineração)  [Nv. 0/2] — Custo: 3 Ess. Puras",
            spBotaoNormal, spBotaoHover, spPicareta, spEssenciaPura, fonte);

        CriarBotaoUpgradeMentor(painelMentor.transform, "BotaoUpgradeDash", new Vector2(0f, -30f), new Vector2(676f, 54f),
            "Passos de Vento (-0.3s recarga Dash)  [Nv. 0/3] — Custo: 2 Ess. Puras",
            spBotaoNormal, spBotaoHover, spIconeDash, spEssenciaPura, fonte);

        CriarBotaoUpgradeMentor(painelMentor.transform, "BotaoUpgradePoder", new Vector2(0f, -92f), new Vector2(676f, 54f),
            "Poder Elemental (+1 Espada e Bomba)  [Nv. 0/2] — Custo: 4 Ess. Puras",
            spBotaoNormal, spBotaoHover, spEspada, spEssenciaPura, fonte);

        CriarBotaoSimples(painelMentor.transform, "BotaoFecharMentor", "Fechar [ESC]",
            new Vector2(0f, -184f), new Vector2(220f, 44f), 17, spBotaoNormal, spBotaoHover, fonte);

        painelMentor.SetActive(false);

        // 4. Estrelas no PainelVitoria
        Image[] estrelasVitoria = new Image[3];
        Transform painelVit = root.transform.Find("PainelVitoria");
        if (painelVit != null)
        {
            Transform moldura = painelVit.Find("MolduraModal");
            if (moldura != null)
            {
                Transform oldGrp = moldura.Find("GrupoEstrelasVitoria");
                if (oldGrp != null) Object.DestroyImmediate(oldGrp.gameObject);

                GameObject grp = new GameObject("GrupoEstrelasVitoria", typeof(RectTransform));
                grp.transform.SetParent(moldura, false);
                RectTransform rtGrp = grp.GetComponent<RectTransform>();
                rtGrp.anchorMin = new Vector2(0.5f, 1f);
                rtGrp.anchorMax = new Vector2(0.5f, 1f);
                rtGrp.pivot = new Vector2(0.5f, 0.5f);
                rtGrp.anchoredPosition = new Vector2(0f, -88f);
                rtGrp.sizeDelta = new Vector2(180f, 44f);

                for (int i = 0; i < 3; i++)
                {
                    estrelasVitoria[i] = CriarImagemFilho(grp.transform, $"EstrelaVitoria_{i + 1}", spEstrelaVazia,
                        new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                        new Vector2((i - 1) * 52f, 0f), new Vector2(40f, 40f), true);
                }

                Transform titVit = moldura.Find("TituloModal");
                if (titVit != null)
                {
                    RectTransform rtT = titVit.GetComponent<RectTransform>();
                    rtT.anchorMin = new Vector2(0.5f, 1f);
                    rtT.anchorMax = new Vector2(0.5f, 1f);
                    rtT.pivot = new Vector2(0.5f, 0.5f);
                    rtT.anchoredPosition = new Vector2(0f, -40f);
                }
                Transform subVit = moldura.Find("SubtituloModal");
                if (subVit != null)
                {
                    RectTransform rtS = subVit.GetComponent<RectTransform>();
                    rtS.anchorMin = new Vector2(0.5f, 1f);
                    rtS.anchorMax = new Vector2(0.5f, 1f);
                    rtS.pivot = new Vector2(0.5f, 0.5f);
                    rtS.anchoredPosition = new Vector2(0f, -132f);
                    rtS.sizeDelta = new Vector2(560f, 34f);
                    Text tSub = subVit.GetComponent<Text>();
                    if (tSub != null)
                    {
                        tSub.fontSize = 16;
                        tSub.resizeTextForBestFit = true;
                        tSub.resizeTextMinSize = 12;
                        tSub.resizeTextMaxSize = 16;
                    }
                }
            }
        }

        // 5. Atualizar PainelControles para mencionar Mentor
        Transform painelCtrl = root.transform.Find("PainelControles");
        if (painelCtrl != null)
        {
            RectTransform rtCtrl = painelCtrl.GetComponent<RectTransform>();
            rtCtrl.sizeDelta = new Vector2(442f, 56f);
            Text txtCtrl = painelCtrl.Find("TextoControles")?.GetComponent<Text>();
            if (txtCtrl != null)
            {
                txtCtrl.text =
                    "WASD Mover • Shift Dash • 1-5 Itens • Esq Usar\n" +
                    "E Interagir/Mentor • F Curar • Q Vel • R Bomba • C Escudo";
            }
        }

        // 6. Conectar referências no HUDReceita
        HUDReceita hud = root.GetComponent<HUDReceita>();
        if (hud != null)
        {
            SerializedObject so = new SerializedObject(hud);
            SerializedProperty propCor = so.FindProperty("_coracoes");
            propCor.arraySize = coracoes.Length;
            for (int i = 0; i < coracoes.Length; i++)
            {
                propCor.GetArrayElementAtIndex(i).objectReferenceValue = coracoes[i];
            }
            so.FindProperty("_spriteCoracaoCheio").objectReferenceValue = spCoracaoCheio;
            so.FindProperty("_spriteCoracaoVazio").objectReferenceValue = spCoracaoVazio;

            so.FindProperty("_txtCronometro").objectReferenceValue = txtCrono;
            so.FindProperty("_txtEssenciasPuras").objectReferenceValue = txtEssPura;

            SerializedProperty propEst = so.FindProperty("_estrelasVitoria");
            propEst.arraySize = estrelasVitoria.Length;
            for (int i = 0; i < estrelasVitoria.Length; i++)
            {
                propEst.GetArrayElementAtIndex(i).objectReferenceValue = estrelasVitoria[i];
            }
            so.FindProperty("_spriteEstrelaCheia").objectReferenceValue = spEstrelaCheia;
            so.FindProperty("_spriteEstrelaVazia").objectReferenceValue = spEstrelaVazia;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        PrefabUtility.SaveAsPrefabAsset(root, CaminhoPrefabCanvas);
        PrefabUtility.UnloadPrefabContents(root);
    }

    private static void ConfigurarCincoIlhas()
    {
        GameObject prefabMentor = AssetDatabase.LoadAssetAtPath<GameObject>(CaminhoPrefabMentor);

        Vector3[] candidatosBase =
        {
            new Vector3(0f, -3.2f, 0f),
            new Vector3(-3.5f, -2.5f, 0f),
            new Vector3(3.5f, -2.5f, 0f),
            new Vector3(0f, 4.0f, 0f),
            new Vector3(3.5f, 3.0f, 0f),
            new Vector3(-3.5f, 3.0f, 0f)
        };

        for (int i = 0; i < CenasCincoIlhas.Length; i++)
        {
            string caminho = CenasCincoIlhas[i];
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(caminho) == null) continue;

            Scene cena = EditorSceneManager.OpenScene(caminho, OpenSceneMode.Single);

            // Configurar TemaEstacao (_indiceIlha e _metaTempoSegundos)
            TemaEstacao tema = Object.FindAnyObjectByType<TemaEstacao>();
            if (tema != null)
            {
                SerializedObject soT = new SerializedObject(tema);
                soT.FindProperty("_indiceIlha").intValue = i + 1;
                soT.FindProperty("_metaTempoSegundos").floatValue = MetasTempoIlhas[i];
                soT.ApplyModifiedPropertiesWithoutUndo();
            }

            // Limpar overrides antigos de Canvas para herdar 7 corações, PainelDash, PainelProgressoHUD e PainelMentor
            Canvas cv = Object.FindAnyObjectByType<Canvas>();
            if (cv != null && PrefabUtility.IsPartOfPrefabInstance(cv.gameObject))
            {
                ReverterOverrideRect(cv.transform.Find("BarraCoracoes"));
                ReverterOverrideRect(cv.transform.Find("PainelDash"));
                ReverterOverrideRect(cv.transform.Find("PainelControles"));
                Text tCtrl = cv.transform.Find("PainelControles/TextoControles")?.GetComponent<Text>();
                if (tCtrl != null) PrefabUtility.RevertObjectOverride(tCtrl, InteractionMode.AutomatedAction);
                ReverterOverrideRect(cv.transform.Find("PainelVitoria/MolduraModal/TituloModal"));
                ReverterOverrideRect(cv.transform.Find("PainelVitoria/MolduraModal/SubtituloModal"));
                HUDReceita hud = cv.GetComponent<HUDReceita>();
                if (hud != null) PrefabUtility.RevertObjectOverride(hud, InteractionMode.AutomatedAction);
            }

            // Remover instâncias antigas do Mentor e posicionar NPC_Mentor em área livre do acampamento central
            foreach (NPCMentorAlquimico antigo in Object.FindObjectsByType<NPCMentorAlquimico>(FindObjectsInactive.Include))
            {
                Object.DestroyImmediate(antigo.gameObject);
            }

            if (prefabMentor != null)
            {
                Vector3 posMentor = EscolherPosicaoLivreAcampamento(candidatosBase);
                GameObject inst = PrefabUtility.InstantiatePrefab(prefabMentor) as GameObject;
                if (inst != null)
                {
                    inst.transform.position = posMentor;
                }
            }

            EditorSceneManager.MarkSceneDirty(cena);
            EditorSceneManager.SaveScene(cena);
        }
    }

    private static Vector3 EscolherPosicaoLivreAcampamento(Vector3[] candidatos)
    {
        Vector3 pl = Object.FindAnyObjectByType<PlayerMovement>()?.transform.position ?? Vector3.zero;
        Vector3 banc = Object.FindAnyObjectByType<BancadaCraft>()?.transform.position ?? Vector3.zero;
        Vector3 cald = Object.FindAnyObjectByType<Caldeirao>()?.transform.position ?? Vector3.zero;
        Tilemap tmChao = GameObject.Find("Tilemap_Chao")?.GetComponent<Tilemap>();
        Tilemap tmCol = GameObject.Find("Tilemap_ColisaoAgua")?.GetComponent<Tilemap>();

        Vector3 melhor = candidatos[0];
        float melhorScore = -999f;

        foreach (Vector3 cand in candidatos)
        {
            float dP = Vector2.Distance(cand, pl);
            float dB = Vector2.Distance(cand, banc);
            float dC = Vector2.Distance(cand, cald);
            if (dP < 2.5f || dB < 2.5f || dC < 2.5f) continue;

            if (tmChao != null && !tmChao.HasTile(tmChao.WorldToCell(cand))) continue;
            if (tmCol != null && tmCol.HasTile(tmCol.WorldToCell(cand))) continue;

            float minObs = 99f;
            foreach (Collider2D col in Object.FindObjectsByType<Collider2D>())
            {
                if (col == null || col.isTrigger ||
                    col.GetComponent<TilemapCollider2D>() != null ||
                    col.GetComponent<CompositeCollider2D>() != null)
                {
                    continue;
                }
                float d = Vector2.Distance(cand, col.transform.position);
                if (d < minObs) minObs = d;
            }

            if (minObs < 1.8f) continue;

            // Preferir áreas bem abertas e próximas ao centro do acampamento
            float score = minObs * 2f - Vector2.Distance(cand, Vector2.zero) * 0.4f;
            if (score > melhorScore)
            {
                melhorScore = score;
                melhor = cand;
            }
        }

        return melhor;
    }

    private static void ConfigurarCenaMenu()
    {
        Scene cena = EditorSceneManager.OpenScene("Assets/Scenes/Menu.unity", OpenSceneMode.Single);
        Canvas cv = Object.FindAnyObjectByType<Canvas>();
        MenuManager mm = Object.FindAnyObjectByType<MenuManager>();
        if (cv == null || mm == null) return;

        // Garantir exatamente 1 SaveManager na cena Menu
        foreach (SaveManager oldSm in Object.FindObjectsByType<SaveManager>(FindObjectsInactive.Include))
        {
            Object.DestroyImmediate(oldSm.gameObject);
        }
        GameObject prefabSave = AssetDatabase.LoadAssetAtPath<GameObject>(CaminhoPrefabSave);
        if (prefabSave != null)
        {
            PrefabUtility.InstantiatePrefab(prefabSave);
        }

        Font fonte = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        Sprite spPainel = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_PainelMadeira.png");
        Sprite spBotaoNormal = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_BotaoNormal.png");
        Sprite spBotaoHover = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_BotaoHover.png");
        Sprite spEstrelaCheia = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_EstrelaCheia.png");
        Sprite spEstrelaVazia = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_EstrelaVazia.png");
        Sprite spCadeado = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_Cadeado.png");

        // 1. Atualizar TextoInstrucoes no PainelControles ("Como Jogar")
        Text txtInst = cv.transform.Find("PainelControles/TextoInstrucoes")?.GetComponent<Text>();
        if (txtInst != null)
        {
            txtInst.text =
                "• WASD / Setas : Mover o Alquimista   |   Shift Esquerdo : Dash Alquímico (esquiva invulnerável)\n" +
                "• 1 a 5 / Scroll / Clique na Hotbar : Trocar item (Picareta, Espada, Fruta, Poção de Vida, Elixir)\n" +
                "• Espaço / Clique Esquerdo : Minerar, Atacar ou Usar item equipado\n" +
                "• E : Colher Arbustos, abrir Bancada, falar com o Mentor Alquímico (upgrades) ou Reparar Pontes\n" +
                "• F : Cura rápida (+2/+1 HP)   |   Q : Elixir de Velocidade   |   R (+Clique) : Bomba   |   C : Escudo\n" +
                "• ESC : Pausar / Fechar Painéis   |   Progresso salvo automaticamente em 3 slots com seleção de ilhas\n\n" +
                "OBJETIVO: Colete recursos, sele Fendas (+1 Essência Pura), evolua no Mentor e purifique as 5 ilhas!";
        }

        // 2. Criar PainelSlotsSave (3 cards + confirmação de apagar + Voltar)
        Transform oldSlots = cv.transform.Find("PainelSlotsSave");
        if (oldSlots != null) Object.DestroyImmediate(oldSlots.gameObject);

        GameObject painelSlots = CriarOverlayModal(cv.transform, "PainelSlotsSave");
        Transform modSlots = CriarMolduraModal(painelSlots.transform, "MolduraModal", new Vector2(1040f, 560f), spPainel);

        CriarTextoFilho(modSlots, "TituloSlots", "SELECIONAR PERFIL DE SAVE", fonte, 32,
            new Color(1f, 0.90f, 0.42f, 1f), TextAnchor.MiddleCenter,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -26f), new Vector2(780f, 44f), true);

        CriarTextoFilho(modSlots, "SubtituloSlots", "Escolha um dos 3 slots independentes para iniciar ou continuar sua jornada", fonte, 15,
            new Color(0.92f, 0.90f, 0.84f, 0.95f), TextAnchor.MiddleCenter,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -72f), new Vector2(820f, 24f));

        for (int s = 1; s <= 3; s++)
        {
            float posX = (s - 2) * 320f;
            GameObject card = new GameObject($"CardSlot_{s}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            card.transform.SetParent(modSlots, false);
            RectTransform rtCard = card.GetComponent<RectTransform>();
            rtCard.anchorMin = new Vector2(0.5f, 0.5f);
            rtCard.anchorMax = new Vector2(0.5f, 0.5f);
            rtCard.pivot = new Vector2(0.5f, 0.5f);
            rtCard.anchoredPosition = new Vector2(posX, -6f);
            rtCard.sizeDelta = new Vector2(298f, 328f);
            Image imgCard = card.GetComponent<Image>();
            imgCard.sprite = spPainel;
            imgCard.type = Image.Type.Sliced;
            imgCard.color = new Color(0.92f, 0.88f, 0.84f, 1f);

            CriarFundoInterno(card.transform, new Color(0.14f, 0.09f, 0.07f, 0.95f));

            CriarTextoFilho(card.transform, "TituloSlot", $"Slot {s} — Vazio", fonte, 21,
                new Color(1f, 0.90f, 0.44f, 1f), TextAnchor.MiddleCenter,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -20f), new Vector2(268f, 34f));

            CriarTextoFilho(card.transform, "InfoSlot", "Perfil disponível", fonte, 16,
                Color.white, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 36f), new Vector2(264f, 102f));

            CriarTextoFilho(card.transform, "DataSlot", "", fonte, 13,
                new Color(0.76f, 0.84f, 0.92f, 0.92f), TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -34f), new Vector2(264f, 40f));

            CriarBotaoSimples(card.transform, "BotaoPrincipalSlot", "Novo Jogo",
                new Vector2(0f, -90f), new Vector2(226f, 44f), 17, spBotaoNormal, spBotaoHover, fonte);

            GameObject btnApagar = CriarBotaoSimples(card.transform, "BotaoApagarSlot", "Apagar",
                new Vector2(0f, -136f), new Vector2(150f, 34f), 14, spBotaoNormal, spBotaoHover, fonte);
            btnApagar.GetComponent<Image>().color = new Color(0.95f, 0.56f, 0.56f, 1f);
            btnApagar.SetActive(false);
        }

        CriarBotaoSimples(modSlots, "BotaoVoltarSlots", "Voltar",
            new Vector2(0f, -228f), new Vector2(240f, 48f), 19, spBotaoNormal, spBotaoHover, fonte);

        // Sub-modal de confirmação de exclusão
        GameObject painelConf = CriarOverlayModal(painelSlots.transform, "PainelConfirmarApagar");
        Transform modConf = CriarMolduraModal(painelConf.transform, "MolduraConfirmacao", new Vector2(540f, 240f), spPainel);

        CriarTextoFilho(modConf, "TituloConfirmacao", "CONFIRMAR EXCLUSÃO", fonte, 23,
            new Color(1f, 0.52f, 0.48f, 1f), TextAnchor.MiddleCenter,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -22f), new Vector2(480f, 34f));

        CriarTextoFilho(modConf, "TextoConfirmacao", "Apagar permanentemente o Slot?", fonte, 16,
            Color.white, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 10f), new Vector2(480f, 64f));

        GameObject btnConf = CriarBotaoSimples(modConf, "BotaoConfirmarApagar", "Confirmar",
            new Vector2(-106f, -72f), new Vector2(180f, 44f), 17, spBotaoNormal, spBotaoHover, fonte);
        btnConf.GetComponent<Image>().color = new Color(1f, 0.55f, 0.52f, 1f);

        CriarBotaoSimples(modConf, "BotaoCancelarApagar", "Cancelar",
            new Vector2(106f, -72f), new Vector2(180f, 44f), 17, spBotaoNormal, spBotaoHover, fonte);

        painelConf.SetActive(false);
        painelSlots.SetActive(false);

        // 3. Criar PainelSelecaoIlhas (Mapa das 5 Ilhas)
        Transform oldIlhas = cv.transform.Find("PainelSelecaoIlhas");
        if (oldIlhas != null) Object.DestroyImmediate(oldIlhas.gameObject);

        GameObject painelIlhas = CriarOverlayModal(cv.transform, "PainelSelecaoIlhas");
        Transform modIlhas = CriarMolduraModal(painelIlhas.transform, "MolduraModal", new Vector2(1140f, 586f), spPainel);

        CriarTextoFilho(modIlhas, "TituloSelecaoIlhas", "MAPA DAS ESTAÇÕES", fonte, 32,
            new Color(1f, 0.90f, 0.42f, 1f), TextAnchor.MiddleCenter,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -24f), new Vector2(760f, 42f), true);

        CriarTextoFilho(modIlhas, "TextoCabecalhoSlot", "Slot 1  •  ★ 0/15  •  Essências Puras: 0", fonte, 17,
            new Color(0.56f, 0.96f, 1f, 1f), TextAnchor.MiddleCenter,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -72f), new Vector2(880f, 28f));

        string[] nomesIlhas =
        {
            "1. Primavera",
            "2. Atol Solar",
            "3. Ruínas do Crepúsculo",
            "4. Arquipélago Glacial",
            "5. Caldeira Primordial"
        };

        for (int i = 0; i < 5; i++)
        {
            float posX = (i - 2) * 214f;
            GameObject card = new GameObject($"CardIlha_{i + 1}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            card.transform.SetParent(modIlhas, false);
            RectTransform rtCard = card.GetComponent<RectTransform>();
            rtCard.anchorMin = new Vector2(0.5f, 0.5f);
            rtCard.anchorMax = new Vector2(0.5f, 0.5f);
            rtCard.pivot = new Vector2(0.5f, 0.5f);
            rtCard.anchoredPosition = new Vector2(posX, -6f);
            rtCard.sizeDelta = new Vector2(202f, 344f);
            Image imgCard = card.GetComponent<Image>();
            imgCard.sprite = spPainel;
            imgCard.type = Image.Type.Sliced;
            imgCard.color = Color.white;

            CriarFundoInterno(card.transform, new Color(0.14f, 0.09f, 0.07f, 0.94f));

            Text txtNome = CriarTextoFilho(card.transform, "NomeIlha", nomesIlhas[i], fonte, 15,
                new Color(1f, 0.92f, 0.52f, 1f), TextAnchor.MiddleCenter,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -16f), new Vector2(180f, 40f));
            txtNome.resizeTextForBestFit = true;
            txtNome.resizeTextMinSize = 12;
            txtNome.resizeTextMaxSize = 15;

            Sprite spMini = AssetDatabase.LoadAssetAtPath<Sprite>(MiniaturasIlhas[i]);
            CriarImagemFilho(card.transform, "MiniaturaIlha", spMini,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 52f), new Vector2(82f, 82f), true);

            Image imgCad = CriarImagemFilho(card.transform, "IconeCadeado", spCadeado,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 52f), new Vector2(46f, 46f), true);
            imgCad.gameObject.SetActive(false);

            GameObject grpEst = new GameObject("GrupoEstrelas", typeof(RectTransform));
            grpEst.transform.SetParent(card.transform, false);
            RectTransform rtEst = grpEst.GetComponent<RectTransform>();
            rtEst.anchorMin = new Vector2(0.5f, 0.5f);
            rtEst.anchorMax = new Vector2(0.5f, 0.5f);
            rtEst.pivot = new Vector2(0.5f, 0.5f);
            rtEst.anchoredPosition = new Vector2(0f, -22f);
            rtEst.sizeDelta = new Vector2(130f, 32f);

            for (int e = 1; e <= 3; e++)
            {
                CriarImagemFilho(grpEst.transform, $"Estrela_{e}", spEstrelaVazia,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2((e - 2) * 34f, 0f), new Vector2(28f, 28f), true);
            }

            CriarTextoFilho(card.transform, "TempoIlha", "Ainda não concluída", fonte, 13,
                Color.white, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -66f), new Vector2(178f, 28f));

            CriarBotaoSimples(card.transform, "BotaoJogarIlha", "Jogar",
                new Vector2(0f, -124f), new Vector2(158f, 42f), 16, spBotaoNormal, spBotaoHover, fonte);
        }

        CriarBotaoSimples(modIlhas, "BotaoTrocarSlot", "Trocar Slot",
            new Vector2(-148f, -236f), new Vector2(240f, 48f), 18, spBotaoNormal, spBotaoHover, fonte);

        CriarBotaoSimples(modIlhas, "BotaoVoltarMenuIlhas", "Menu Principal",
            new Vector2(148f, -236f), new Vector2(240f, 48f), 18, spBotaoNormal, spBotaoHover, fonte);

        painelIlhas.SetActive(false);

        // 4. Conectar campos no MenuManager
        SerializedObject soMm = new SerializedObject(mm);
        soMm.FindProperty("_painelSlotsSave").objectReferenceValue = painelSlots;
        soMm.FindProperty("_painelSelecaoIlhas").objectReferenceValue = painelIlhas;
        soMm.FindProperty("_painelConfirmarApagar").objectReferenceValue = painelConf;
        soMm.FindProperty("_spriteEstrelaCheia").objectReferenceValue = spEstrelaCheia;
        soMm.FindProperty("_spriteEstrelaVazia").objectReferenceValue = spEstrelaVazia;
        soMm.FindProperty("_spriteCadeado").objectReferenceValue = spCadeado;
        soMm.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(cena);
        EditorSceneManager.SaveScene(cena);
    }

    private static void ReverterOverrideRect(Transform t)
    {
        if (t == null) return;
        RectTransform rt = t.GetComponent<RectTransform>();
        if (rt != null) PrefabUtility.RevertObjectOverride(rt, InteractionMode.AutomatedAction);
    }

    private static GameObject CriarOverlayModal(Transform parent, string nome)
    {
        GameObject go = new GameObject(nome, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        Image img = go.GetComponent<Image>();
        img.color = new Color(0.04f, 0.06f, 0.11f, 0.84f);
        return go;
    }

    private static Transform CriarMolduraModal(Transform parent, string nome, Vector2 tamanho, Sprite spPainel)
    {
        GameObject modal = new GameObject(nome, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        modal.transform.SetParent(parent, false);
        RectTransform rt = modal.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = tamanho;
        Image img = modal.GetComponent<Image>();
        img.sprite = spPainel;
        img.type = Image.Type.Sliced;
        img.color = Color.white;

        CriarFundoInterno(modal.transform, new Color(0.12f, 0.08f, 0.06f, 0.96f));
        return modal.transform;
    }

    private static void CriarFundoInterno(Transform parent, Color cor)
    {
        GameObject fundo = new GameObject("FundoInterno", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        fundo.transform.SetParent(parent, false);
        RectTransform rt = fundo.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(12f, 12f);
        rt.offsetMax = new Vector2(-12f, -12f);
        Image img = fundo.GetComponent<Image>();
        img.color = cor;
        img.raycastTarget = false;
    }

    private static GameObject CriarBotaoSimples(
        Transform parent,
        string nome,
        string texto,
        Vector2 pos,
        Vector2 tamanho,
        int fontSize,
        Sprite spNormal,
        Sprite spHover,
        Font fonte)
    {
        GameObject go = new GameObject(nome, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = tamanho;

        Image img = go.GetComponent<Image>();
        img.sprite = spNormal;
        img.type = Image.Type.Sliced;
        img.color = Color.white;

        Button btn = go.GetComponent<Button>();
        btn.targetGraphic = img;
        if (spHover != null)
        {
            btn.transition = Selectable.Transition.SpriteSwap;
            SpriteState st = btn.spriteState;
            st.highlightedSprite = spHover;
            st.selectedSprite = spHover;
            st.pressedSprite = spHover;
            btn.spriteState = st;
        }

        CriarTextoFilho(go.transform, "TextoBotao", texto, fonte, fontSize,
            Color.white, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(tamanho.x - 16f, tamanho.y - 8f));

        return go;
    }

    private static void CriarBotaoUpgradeMentor(
        Transform parent,
        string nome,
        Vector2 pos,
        Vector2 tamanho,
        string textoInicial,
        Sprite spNormal,
        Sprite spHover,
        Sprite spIconeUpgrade,
        Sprite spIconeCusto,
        Font fonte)
    {
        GameObject btnGo = CriarBotaoSimples(parent, nome, textoInicial, pos, tamanho, 15, spNormal, spHover, fonte);
        Transform txtTr = btnGo.transform.Find("TextoBotao");
        if (txtTr != null)
        {
            RectTransform rtT = txtTr.GetComponent<RectTransform>();
            rtT.anchoredPosition = new Vector2(4f, 0f);
            rtT.sizeDelta = new Vector2(tamanho.x - 110f, tamanho.y - 8f);
            Text t = txtTr.GetComponent<Text>();
            if (t != null)
            {
                t.resizeTextForBestFit = true;
                t.resizeTextMinSize = 12;
                t.resizeTextMaxSize = 15;
            }
        }

        CriarImagemFilho(btnGo.transform, "IconeUpgrade", spIconeUpgrade,
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(28f, 0f), new Vector2(30f, 30f), true);

        CriarImagemFilho(btnGo.transform, "IconeCusto", spIconeCusto,
            new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(-24f, 0f), new Vector2(24f, 24f), true);
    }

    private static Image CriarImagemFilho(
        Transform parent,
        string nome,
        Sprite sp,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 pivot,
        Vector2 pos,
        Vector2 size,
        bool preserveAspect)
    {
        GameObject go = new GameObject(nome, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        Image img = go.GetComponent<Image>();
        img.sprite = sp;
        img.preserveAspect = preserveAspect;
        img.color = Color.white;
        img.raycastTarget = false;
        return img;
    }

    private static Text CriarTextoFilho(
        Transform parent,
        string nome,
        string texto,
        Font fonte,
        int fontSize,
        Color cor,
        TextAnchor alinhamento,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 pivot,
        Vector2 pos,
        Vector2 size,
        bool comSombra = false)
    {
        GameObject go = new GameObject(nome, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text), typeof(Outline));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        Text t = go.GetComponent<Text>();
        t.font = fonte;
        t.text = texto;
        t.fontSize = fontSize;
        t.fontStyle = FontStyle.Bold;
        t.color = cor;
        t.alignment = alinhamento;
        t.raycastTarget = false;

        Outline ol = go.GetComponent<Outline>();
        ol.effectColor = new Color(0f, 0f, 0f, 0.9f);
        ol.effectDistance = new Vector2(1.2f, -1.2f);

        if (comSombra)
        {
            Shadow sh = go.AddComponent<Shadow>();
            sh.effectColor = new Color(0.06f, 0.04f, 0.03f, 0.88f);
            sh.effectDistance = new Vector2(2f, -2f);
        }

        return t;
    }
}
