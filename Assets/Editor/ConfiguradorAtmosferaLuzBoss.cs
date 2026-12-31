using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class ConfiguradorAtmosferaLuzBoss
{
    private const string PastaUI = "Assets/Sprites/UI";
    private const string CaminhoPrefabCanvas = "Assets/Prefabs/Canvas_Gameplay.prefab";
    private const string CaminhoPrefabGolem = "Assets/Prefabs/Inimigo_GolemMagma_Chefe.prefab";

    private static readonly string[] CenasCincoIlhas =
    {
        "Assets/Scenes/Ilha_01_Primavera.unity",
        "Assets/Scenes/Ilha_02_Verao.unity",
        "Assets/Scenes/Ilha_03_Outono.unity",
        "Assets/Scenes/Ilha_04_Inverno.unity",
        "Assets/Scenes/Ilha_05_Vulcanica.unity"
    };

    private static readonly string[] HexGlobalLight =
    {
        "#FFFFFF", // Ilha 1 Primavera
        "#FFFDF5", // Ilha 2 Verão
        "#FFF2E2", // Ilha 3 Outono
        "#EEF6FF", // Ilha 4 Inverno
        "#FFE4D6"  // Ilha 5 Vulcânica
    };

    private static readonly float[] IntensidadeGlobalLight = { 0.95f, 0.96f, 0.86f, 0.88f, 0.78f };

    private static readonly Color[] CorLuzCaldeiraoEstacao =
    {
        new Color(0.76f, 0.44f, 1.00f, 1f), // Primavera (lilás alquímico)
        new Color(1.00f, 0.82f, 0.34f, 1f), // Verão (dourado solar)
        new Color(1.00f, 0.58f, 0.24f, 1f), // Outono (âmbar místico)
        new Color(0.42f, 0.88f, 1.00f, 1f), // Inverno (ciano glacial)
        new Color(1.00f, 0.42f, 0.16f, 1f)  // Vulcânica (brasa incandescente)
    };

    private static readonly Color[] CorLuzCristalEstacao =
    {
        new Color(0.35f, 0.92f, 1.00f, 1f), // Primavera
        new Color(1.00f, 0.85f, 0.36f, 1f), // Verão
        new Color(1.00f, 0.62f, 0.26f, 1f), // Outono
        new Color(0.55f, 0.94f, 1.00f, 1f), // Inverno
        new Color(1.00f, 0.46f, 0.22f, 1f)  // Vulcânica
    };

    private static readonly Color[] CorLuzFendaEstacao =
    {
        new Color(0.74f, 0.32f, 1.00f, 1f),
        new Color(0.95f, 0.48f, 0.26f, 1f),
        new Color(0.84f, 0.36f, 0.92f, 1f),
        new Color(0.46f, 0.76f, 1.00f, 1f),
        new Color(1.00f, 0.32f, 0.16f, 1f)
    };

    [MenuItem("Alquimista/Configurar Atmosfera, Luz 2D e Chefe")]
    public static void AplicarTudo()
    {
        GeradorSFXComplementares.ExecutarTudo();

        ConfigurarLuzesNosPrefabs();
        ConfigurarPrefabChefeGolem();
        AdicionarBossBarNoCanvas();
        ConfigurarCincoIlhas();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorSceneManager.OpenScene("Assets/Scenes/Ilha_01_Primavera.unity", OpenSceneMode.Single);
        Debug.Log("[ConfiguradorAtmosferaLuzBoss] Clima, Iluminação 2D URP, Chefe Golem de Magma (2 fases) e Boss Bar configurados com sucesso!");
    }

    private static void ConfigurarLuzesNosPrefabs()
    {
        AdicionarLuzPulsanteNoPrefab("Assets/Prefabs/Player.prefab", "LuzPlayer", Vector3.zero,
            new Color(1f, 0.96f, 0.88f, 1f), 0.28f, 0.03f, 2.6f, 0.10f, 2.0f);

        AdicionarLuzPulsanteNoPrefab("Assets/Prefabs/NPC_Mentor.prefab", "LuzCajado", new Vector3(0.38f, 0.36f, 0f),
            new Color(0.56f, 0.96f, 1f, 1f), 0.65f, 0.12f, 2.4f, 0.18f, 2.8f);

        AdicionarLuzPulsanteNoPrefab("Assets/Prefabs/Caldeirao.prefab", "LuzCaldeirao", new Vector3(0f, 0.15f, 0f),
            new Color(0.76f, 0.44f, 1f, 1f), 0.80f, 0.14f, 3.4f, 0.25f, 2.6f);

        AdicionarLuzPulsanteNoPrefab("Assets/Prefabs/Fenda_Elemental.prefab", "LuzFenda", Vector3.zero,
            new Color(0.74f, 0.32f, 1f, 1f), 0.78f, 0.16f, 2.9f, 0.28f, 3.6f);

        AdicionarLuzPulsanteNoPrefab("Assets/Prefabs/Recurso_VeioCristal.prefab", "LuzCristal", new Vector3(0f, 0.1f, 0f),
            new Color(0.35f, 0.92f, 1f, 1f), 0.48f, 0.08f, 2.0f, 0.14f, 2.4f);

        AdicionarLuzPulsanteNoPrefab("Assets/Prefabs/Projetil_BombaAlquimica.prefab", "LuzProjetil", Vector3.zero,
            new Color(1f, 0.62f, 0.20f, 1f), 0.65f, 0.12f, 1.9f, 0.14f, 7.0f);

        AdicionarLuzPulsanteNoPrefab("Assets/Prefabs/Projetil_BolaFogo.prefab", "LuzProjetil", Vector3.zero,
            new Color(1f, 0.48f, 0.14f, 1f), 0.68f, 0.10f, 2.0f, 0.14f, 6.5f);

        // Geiser_Lava: Light2D controlada pelo GeiserLava.cs (inicia desativada)
        string pathGeiser = "Assets/Prefabs/Geiser_Lava.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(pathGeiser) != null)
        {
            GameObject root = PrefabUtility.LoadPrefabContents(pathGeiser);
            Transform trLuz = root.transform.Find("LuzGeiser");
            if (trLuz == null)
            {
                GameObject go = new GameObject("LuzGeiser");
                go.transform.SetParent(root.transform, false);
                trLuz = go.transform;
            }
            trLuz.localPosition = new Vector3(0f, 0.15f, 0f);
            Light2D l = trLuz.GetComponent<Light2D>() ?? trLuz.gameObject.AddComponent<Light2D>();
            l.lightType = Light2D.LightType.Point;
            l.color = new Color(1f, 0.50f, 0.14f, 1f);
            l.intensity = 0.8f;
            l.pointLightOuterRadius = 2.6f;
            l.pointLightInnerRadius = 0.6f;
            l.falloffIntensity = 0.65f;
            l.enabled = false;

            PrefabUtility.SaveAsPrefabAsset(root, pathGeiser);
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static void AdicionarLuzPulsanteNoPrefab(
        string caminhoPrefab,
        string nomeFilho,
        Vector3 posLocal,
        Color cor,
        float intensidade,
        float ampIntensidade,
        float raioExterno,
        float ampRaio,
        float velocidadePulso)
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(caminhoPrefab) == null) return;

        GameObject root = PrefabUtility.LoadPrefabContents(caminhoPrefab);
        Transform trLuz = root.transform.Find(nomeFilho);
        if (trLuz == null)
        {
            GameObject go = new GameObject(nomeFilho);
            go.transform.SetParent(root.transform, false);
            trLuz = go.transform;
        }
        trLuz.localPosition = posLocal;

        Light2D l = trLuz.GetComponent<Light2D>() ?? trLuz.gameObject.AddComponent<Light2D>();
        l.lightType = Light2D.LightType.Point;
        l.color = cor;
        l.intensity = intensidade;
        l.pointLightOuterRadius = raioExterno;
        l.pointLightInnerRadius = raioExterno * 0.25f;
        l.falloffIntensity = 0.65f;
        l.enabled = true;

        LuzPulsante2D lp = trLuz.GetComponent<LuzPulsante2D>() ?? trLuz.gameObject.AddComponent<LuzPulsante2D>();
        SerializedObject so = new SerializedObject(lp);
        so.FindProperty("_corBase").colorValue = cor;
        so.FindProperty("_intensidadeBase").floatValue = intensidade;
        so.FindProperty("_amplitudeIntensidade").floatValue = ampIntensidade;
        so.FindProperty("_raioExternoBase").floatValue = raioExterno;
        so.FindProperty("_amplitudeRaio").floatValue = ampRaio;
        so.FindProperty("_velocidadePulso").floatValue = velocidadePulso;
        so.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SaveAsPrefabAsset(root, caminhoPrefab);
        PrefabUtility.UnloadPrefabContents(root);
    }

    private static void ConfigurarPrefabChefeGolem()
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(CaminhoPrefabGolem) == null) return;

        GameObject prefabBolaFogo = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Projetil_BolaFogo.prefab");
        GameObject prefabEssencia = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Ingrediente_Essencia.prefab");

        GameObject root = PrefabUtility.LoadPrefabContents(CaminhoPrefabGolem);

        // Substituir InimigoElemental por ChefeGolemMagma para IA dedicada de 2 fases sem conflito
        InimigoElemental antigo = root.GetComponent<InimigoElemental>();
        if (antigo != null) Object.DestroyImmediate(antigo);

        Rigidbody2D rb = root.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        ChefeGolemMagma chefe = root.GetComponent<ChefeGolemMagma>() ?? root.AddComponent<ChefeGolemMagma>();
        SerializedObject so = new SerializedObject(chefe);
        so.FindProperty("_nomeBoss").stringValue = "GOLEM DE MAGMA • GUARDIÃO DA CALDEIRA";
        so.FindProperty("_vidaMaxima").intValue = 20;
        so.FindProperty("_danoContato").intValue = 2;
        so.FindProperty("_danoSismico").intValue = 2;
        so.FindProperty("_velocidadeFase1").floatValue = 1.85f;
        so.FindProperty("_velocidadeFase2").floatValue = 2.35f;
        so.FindProperty("_raioAtivacaoArena").floatValue = 7.8f;
        so.FindProperty("_raioDesativacao").floatValue = 14.5f;
        so.FindProperty("_raioGolpeSismico").floatValue = 2.6f;
        so.FindProperty("_duracaoTelegrafoSismico").floatValue = 0.85f;
        so.FindProperty("_duracaoRecuperacaoFase1").floatValue = 1.0f;
        so.FindProperty("_duracaoTelegrafoInvestida").floatValue = 0.65f;
        so.FindProperty("_duracaoInvestida").floatValue = 0.42f;
        so.FindProperty("_velocidadeInvestida").floatValue = 10.5f;
        so.FindProperty("_duracaoTelegrafoErupcao").floatValue = 0.90f;
        so.FindProperty("_duracaoRecuperacaoFase2").floatValue = 1.1f;
        so.FindProperty("_prefabBolaFogo").objectReferenceValue = prefabBolaFogo;
        so.FindProperty("_prefabDropEssencia").objectReferenceValue = prefabEssencia;
        so.FindProperty("_quantidadeDropEssencia").intValue = 4;
        so.FindProperty("_recompensaEssenciasPuras").intValue = 3;
        so.ApplyModifiedPropertiesWithoutUndo();

        // Luz pulsante de magma no Golem
        Transform trLuz = root.transform.Find("LuzChefe");
        if (trLuz == null)
        {
            GameObject go = new GameObject("LuzChefe");
            go.transform.SetParent(root.transform, false);
            trLuz = go.transform;
        }
        trLuz.localPosition = new Vector3(0f, 0.1f, 0f);
        Light2D l = trLuz.GetComponent<Light2D>() ?? trLuz.gameObject.AddComponent<Light2D>();
        l.lightType = Light2D.LightType.Point;
        l.color = new Color(1f, 0.44f, 0.14f, 1f);
        l.intensity = 0.85f;
        l.pointLightOuterRadius = 3.3f;
        l.pointLightInnerRadius = 0.8f;
        l.falloffIntensity = 0.65f;

        LuzPulsante2D lp = trLuz.GetComponent<LuzPulsante2D>() ?? trLuz.gameObject.AddComponent<LuzPulsante2D>();
        SerializedObject soLp = new SerializedObject(lp);
        soLp.FindProperty("_corBase").colorValue = new Color(1f, 0.44f, 0.14f, 1f);
        soLp.FindProperty("_intensidadeBase").floatValue = 0.85f;
        soLp.FindProperty("_amplitudeIntensidade").floatValue = 0.16f;
        soLp.FindProperty("_raioExternoBase").floatValue = 3.3f;
        soLp.FindProperty("_amplitudeRaio").floatValue = 0.25f;
        soLp.FindProperty("_velocidadePulso").floatValue = 3.0f;
        soLp.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SaveAsPrefabAsset(root, CaminhoPrefabGolem);
        PrefabUtility.UnloadPrefabContents(root);
    }

    private static void AdicionarBossBarNoCanvas()
    {
        GameObject root = PrefabUtility.LoadPrefabContents(CaminhoPrefabCanvas);
        if (root == null) return;

        Font fonte = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        Sprite spPainel = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_PainelMadeira.png");
        Sprite spBarraFundo = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_BarraFundo.png");
        Sprite spBarraPreench = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_BarraPreenchimento.png");

        Transform oldBoss = root.transform.Find("PainelBossBar");
        if (oldBoss != null) Object.DestroyImmediate(oldBoss.gameObject);

        // Posicionado no topo central abaixo do PainelProgressoHUD e com margem limpa entre PainelRecursos (492) e PainelMissaoAlquimica (916)
        GameObject painel = new GameObject("PainelBossBar", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        painel.transform.SetParent(root.transform, false);
        Transform prog = root.transform.Find("PainelProgressoHUD");
        if (prog != null) painel.transform.SetSiblingIndex(prog.GetSiblingIndex() + 1);

        RectTransform rt = painel.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(64f, -58f);
        rt.sizeDelta = new Vector2(404f, 68f);

        Image imgPainel = painel.GetComponent<Image>();
        imgPainel.sprite = spPainel;
        imgPainel.type = Image.Type.Sliced;
        imgPainel.color = Color.white;
        imgPainel.raycastTarget = false;

        GameObject fundo = new GameObject("FundoInterno", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        fundo.transform.SetParent(painel.transform, false);
        RectTransform rtF = fundo.GetComponent<RectTransform>();
        rtF.anchorMin = Vector2.zero;
        rtF.anchorMax = Vector2.one;
        rtF.offsetMin = new Vector2(8f, 8f);
        rtF.offsetMax = new Vector2(-8f, -8f);
        Image imF = fundo.GetComponent<Image>();
        imF.color = new Color(0.18f, 0.06f, 0.05f, 0.92f);
        imF.raycastTarget = false;

        Text txtNome = CriarTexto(painel.transform, "TextoNomeBoss", "GOLEM DE MAGMA • GUARDIÃO DA CALDEIRA", fonte, 12,
            new Color(1f, 0.92f, 0.56f, 1f), TextAnchor.MiddleLeft,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(14f, -10f), new Vector2(276f, 18f));
        txtNome.resizeTextForBestFit = true;
        txtNome.resizeTextMinSize = 10;
        txtNome.resizeTextMaxSize = 12;

        Text txtFase = CriarTexto(painel.transform, "TextoFaseBoss", "FASE I", fonte, 11,
            new Color(1f, 0.90f, 0.48f, 1f), TextAnchor.MiddleRight,
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
            new Vector2(-14f, -10f), new Vector2(118f, 18f));
        txtFase.resizeTextForBestFit = true;
        txtFase.resizeTextMinSize = 9;
        txtFase.resizeTextMaxSize = 11;

        GameObject barraFundoGo = new GameObject("BossBarraFundo", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        barraFundoGo.transform.SetParent(painel.transform, false);
        RectTransform rtBF = barraFundoGo.GetComponent<RectTransform>();
        rtBF.anchorMin = new Vector2(0.5f, 0f);
        rtBF.anchorMax = new Vector2(0.5f, 0f);
        rtBF.pivot = new Vector2(0.5f, 0f);
        rtBF.anchoredPosition = new Vector2(0f, 13f);
        rtBF.sizeDelta = new Vector2(376f, 22f);
        Image imBF = barraFundoGo.GetComponent<Image>();
        imBF.sprite = spBarraFundo;
        imBF.type = Image.Type.Sliced;
        imBF.color = Color.white;
        imBF.raycastTarget = false;

        GameObject barraPreenchGo = new GameObject("BossBarraPreenchimento", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        barraPreenchGo.transform.SetParent(barraFundoGo.transform, false);
        RectTransform rtBP = barraPreenchGo.GetComponent<RectTransform>();
        rtBP.anchorMin = Vector2.zero;
        rtBP.anchorMax = Vector2.one;
        rtBP.pivot = new Vector2(0f, 0.5f);
        rtBP.offsetMin = new Vector2(3f, 3f);
        rtBP.offsetMax = new Vector2(-3f, -3f);
        Image imBP = barraPreenchGo.GetComponent<Image>();
        imBP.sprite = spBarraPreench;
        imBP.type = Image.Type.Sliced;
        imBP.color = new Color(0.92f, 0.22f, 0.18f, 1f);
        imBP.raycastTarget = false;

        Text txtVida = CriarTexto(barraFundoGo.transform, "TextoVidaBoss", "20 / 20", fonte, 13,
            Color.white, TextAnchor.MiddleCenter,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
            Vector2.zero, Vector2.zero);

        painel.SetActive(false);

        HUDReceita hud = root.GetComponent<HUDReceita>();
        if (hud != null)
        {
            SerializedObject so = new SerializedObject(hud);
            so.FindProperty("_painelBossBar").objectReferenceValue = painel;
            so.FindProperty("_txtNomeBoss").objectReferenceValue = txtNome;
            so.FindProperty("_txtFaseBoss").objectReferenceValue = txtFase;
            so.FindProperty("_txtVidaBoss").objectReferenceValue = txtVida;
            so.FindProperty("_imgBarraBoss").objectReferenceValue = imBP;
            so.FindProperty("_rtBarraBoss").objectReferenceValue = rtBP;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        PrefabUtility.SaveAsPrefabAsset(root, CaminhoPrefabCanvas);
        PrefabUtility.UnloadPrefabContents(root);
    }

    private static void ConfigurarCincoIlhas()
    {
        for (int i = 0; i < CenasCincoIlhas.Length; i++)
        {
            string caminho = CenasCincoIlhas[i];
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(caminho) == null) continue;

            Scene cena = EditorSceneManager.OpenScene(caminho, OpenSceneMode.Single);

            // 1. Calibrar Global Light 2D mantendo excelente legibilidade
            GameObject goGlobal = GameObject.Find("Global Light 2D");
            if (goGlobal != null)
            {
                Light2D gl = goGlobal.GetComponent<Light2D>();
                if (gl != null)
                {
                    gl.lightType = Light2D.LightType.Global;
                    if (ColorUtility.TryParseHtmlString(HexGlobalLight[i], out Color colGlobal))
                    {
                        gl.color = colGlobal;
                    }
                    gl.intensity = IntensidadeGlobalLight[i];
                }
            }

            // 2. Ajustar cor sazonal das luzes de Caldeirão, Fendas e Veios de Cristal na cena
            Caldeirao cald = Object.FindAnyObjectByType<Caldeirao>();
            if (cald != null)
            {
                LuzPulsante2D lp = cald.GetComponentInChildren<LuzPulsante2D>(true);
                if (lp != null)
                {
                    lp.Configurar(CorLuzCaldeiraoEstacao[i], 0.80f, 0.14f, 3.4f, 0.25f, 2.6f);
                    EditorUtility.SetDirty(lp);
                }
            }

            foreach (FendaElemental f in Object.FindObjectsByType<FendaElemental>())
            {
                LuzPulsante2D lp = f.GetComponentInChildren<LuzPulsante2D>(true);
                if (lp != null)
                {
                    lp.Configurar(CorLuzFendaEstacao[i], 0.78f, 0.16f, 2.9f, 0.28f, 3.6f);
                    EditorUtility.SetDirty(lp);
                }
            }

            foreach (RecursoMineravel r in Object.FindObjectsByType<RecursoMineravel>())
            {
                if (r.NomeRecurso != "Cristal" && !r.gameObject.name.Contains("Cristal")) continue;
                LuzPulsante2D lp = r.GetComponentInChildren<LuzPulsante2D>(true);
                if (lp != null)
                {
                    lp.Configurar(CorLuzCristalEstacao[i], 0.48f, 0.08f, 2.0f, 0.14f, 2.4f);
                    EditorUtility.SetDirty(lp);
                }
            }

            // 3. Reverter override antigo do HUDReceita no Canvas para herdar referências da Boss Bar
            Canvas cv = Object.FindAnyObjectByType<Canvas>();
            if (cv != null && PrefabUtility.IsPartOfPrefabInstance(cv.gameObject))
            {
                HUDReceita hud = cv.GetComponent<HUDReceita>();
                if (hud != null) PrefabUtility.RevertObjectOverride(hud, InteractionMode.AutomatedAction);
            }

            EditorSceneManager.MarkSceneDirty(cena);
            EditorSceneManager.SaveScene(cena);
        }
    }

    private static Text CriarTexto(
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
        Vector2 size)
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
        ol.effectColor = new Color(0f, 0f, 0f, 0.92f);
        ol.effectDistance = new Vector2(1.2f, -1.2f);
        return t;
    }
}
