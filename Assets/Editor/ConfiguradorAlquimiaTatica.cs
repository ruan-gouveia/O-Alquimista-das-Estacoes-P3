using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class ConfiguradorAlquimiaTatica
{
    private const string PastaPixelArt = "Assets/Sprites/PixelArt";
    private const string PastaUI = "Assets/Sprites/UI";
    private const string CaminhoPrefabBomba = "Assets/Prefabs/Projetil_BombaAlquimica.prefab";
    private const string CaminhoPrefabPlayer = "Assets/Prefabs/Player.prefab";
    private const string CaminhoPrefabCanvas = "Assets/Prefabs/Canvas_Gameplay.prefab";

    private static readonly string[] CenasCincoIlhas =
    {
        "Assets/Scenes/Ilha_01_Primavera.unity",
        "Assets/Scenes/Ilha_02_Verao.unity",
        "Assets/Scenes/Ilha_03_Outono.unity",
        "Assets/Scenes/Ilha_04_Inverno.unity",
        "Assets/Scenes/Ilha_05_Vulcanica.unity"
    };

    [MenuItem("Alquimista/Configurar Dash e Alquimia Tatica")]
    public static void AplicarTudo()
    {
        GeradorSpritesPixelArt.GerarSpritesTaticosMenu();
        GeradorSFXComplementares.ExecutarTudo();

        CriarOuAtualizarPrefabBomba();
        AtualizarPrefabPlayer();
        AtualizarPrefabCanvasGameplay();
        SincronizarCincoIlhas();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[ConfiguradorAlquimiaTatica] Dash Alquímico, Bomba Alquímica, Escudo Elemental, Prefabs, HUD e 5 Ilhas configurados com sucesso!");
    }

    private static void CriarOuAtualizarPrefabBomba()
    {
        Sprite spBomba = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/Item_BombaAlquimica.png");

        GameObject root = new GameObject("Projetil_BombaAlquimica");
        root.layer = 0;
        root.transform.localScale = new Vector3(0.95f, 0.95f, 1f);

        SpriteRenderer sr = root.AddComponent<SpriteRenderer>();
        sr.sprite = spBomba;
        sr.color = Color.white;
        sr.sortingLayerName = "Default";
        sr.sortingOrder = 5800;

        CircleCollider2D col = root.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.28f;

        root.AddComponent<BombaAlquimica>();

        PrefabUtility.SaveAsPrefabAsset(root, CaminhoPrefabBomba);
        Object.DestroyImmediate(root);
    }

    private static void AtualizarPrefabPlayer()
    {
        GameObject root = PrefabUtility.LoadPrefabContents(CaminhoPrefabPlayer);
        if (root == null)
        {
            Debug.LogError("[ConfiguradorAlquimiaTatica] Player.prefab não encontrado!");
            return;
        }

        Sprite spBomba = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/Item_BombaAlquimica.png");
        Sprite spAura = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/Aura_EscudoElemental.png");
        GameObject prefabBomba = AssetDatabase.LoadAssetAtPath<GameObject>(CaminhoPrefabBomba);

        Rigidbody2D rb = root.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        Transform auraTr = root.transform.Find("AuraEscudo");
        if (auraTr == null)
        {
            GameObject auraGo = new GameObject("AuraEscudo");
            auraGo.transform.SetParent(root.transform, false);
            auraTr = auraGo.transform;
        }
        auraTr.localPosition = new Vector3(0f, -0.04f, 0f);
        auraTr.localRotation = Quaternion.identity;
        auraTr.localScale = new Vector3(1.12f, 1.12f, 1f);

        SpriteRenderer srAura = auraTr.GetComponent<SpriteRenderer>();
        if (srAura == null) srAura = auraTr.gameObject.AddComponent<SpriteRenderer>();
        srAura.sprite = spAura;
        srAura.color = new Color(0.55f, 0.96f, 1f, 0.72f);
        srAura.sortingLayerName = "Default";
        srAura.sortingOrder = 5002;
        auraTr.gameObject.SetActive(false);

        PlayerVida pv = root.GetComponent<PlayerVida>();
        if (pv != null)
        {
            SerializedObject soPv = new SerializedObject(pv);
            soPv.FindProperty("_auraEscudo").objectReferenceValue = auraTr;
            soPv.FindProperty("_spriteAuraEscudo").objectReferenceValue = spAura;
            soPv.ApplyModifiedPropertiesWithoutUndo();
        }

        PlayerAcoes pa = root.GetComponent<PlayerAcoes>();
        if (pa != null)
        {
            SerializedObject soPa = new SerializedObject(pa);
            soPa.FindProperty("_prefabBombaAlquimica").objectReferenceValue = prefabBomba;
            soPa.FindProperty("_spriteBombaAlquimica").objectReferenceValue = spBomba;
            soPa.ApplyModifiedPropertiesWithoutUndo();
        }

        PrefabUtility.SaveAsPrefabAsset(root, CaminhoPrefabPlayer);
        PrefabUtility.UnloadPrefabContents(root);
    }

    private static void AtualizarPrefabCanvasGameplay()
    {
        GameObject root = PrefabUtility.LoadPrefabContents(CaminhoPrefabCanvas);
        if (root == null)
        {
            Debug.LogError("[ConfiguradorAlquimiaTatica] Canvas_Gameplay.prefab não encontrado!");
            return;
        }

        Font fonte = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        Sprite spPainel = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_PainelMadeira.png");
        Sprite spSlotNormal = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_SlotNormal.png");
        Sprite spBarraFundo = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_BarraFundo.png");
        Sprite spBarraPreench = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_BarraPreenchimento.png");
        Sprite spBotaoNormal = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_BotaoNormal.png");
        Sprite spBotaoHover = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_BotaoHover.png");
        Sprite spIconeDash = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_IconeDash.png");
        Sprite spBomba = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/Item_BombaAlquimica.png");
        Sprite spEscudo = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/Item_EscudoElemental.png");
        Sprite spCristal = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/Drop_Cristal.png");
        Sprite spPedra = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/Drop_Pedra.png");
        Sprite spMadeira = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/Drop_Madeira.png");
        Sprite spEssencia = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/Drop_Essencia.png");

        // 1. Indicador compacto de Dash ao lado de BarraCoracoes (topo-esquerdo)
        Transform oldDash = root.transform.Find("PainelDash");
        if (oldDash != null) Object.DestroyImmediate(oldDash.gameObject);

        GameObject painelDash = new GameObject("PainelDash", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        painelDash.transform.SetParent(root.transform, false);
        Transform barraCor = root.transform.Find("BarraCoracoes");
        if (barraCor != null) painelDash.transform.SetSiblingIndex(barraCor.GetSiblingIndex() + 1);

        RectTransform rtDash = painelDash.GetComponent<RectTransform>();
        rtDash.anchorMin = new Vector2(0f, 1f);
        rtDash.anchorMax = new Vector2(0f, 1f);
        rtDash.pivot = new Vector2(0f, 1f);
        rtDash.anchoredPosition = new Vector2(236f, -16f);
        rtDash.sizeDelta = new Vector2(186f, 38f);
        Image imgPainelDash = painelDash.GetComponent<Image>();
        imgPainelDash.sprite = spPainel;
        imgPainelDash.type = Image.Type.Sliced;
        imgPainelDash.color = Color.white;
        imgPainelDash.raycastTarget = false;

        Image imgIconeDash = CriarImagemFilho(painelDash.transform, "IconeDash", spIconeDash,
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(20f, 0f), new Vector2(24f, 24f), true);

        GameObject barraFundoGo = new GameObject("DashBarraFundo", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        barraFundoGo.transform.SetParent(painelDash.transform, false);
        RectTransform rtBarraF = barraFundoGo.GetComponent<RectTransform>();
        rtBarraF.anchorMin = new Vector2(0f, 0.5f);
        rtBarraF.anchorMax = new Vector2(0f, 0.5f);
        rtBarraF.pivot = new Vector2(0f, 0.5f);
        rtBarraF.anchoredPosition = new Vector2(36f, 0f);
        rtBarraF.sizeDelta = new Vector2(88f, 14f);
        Image imgBarraF = barraFundoGo.GetComponent<Image>();
        imgBarraF.sprite = spBarraFundo;
        imgBarraF.type = Image.Type.Sliced;
        imgBarraF.color = Color.white;
        imgBarraF.raycastTarget = false;

        GameObject barraPreenchGo = new GameObject("DashBarraPreenchimento", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        barraPreenchGo.transform.SetParent(barraFundoGo.transform, false);
        RectTransform rtBarraP = barraPreenchGo.GetComponent<RectTransform>();
        rtBarraP.anchorMin = new Vector2(0f, 0f);
        rtBarraP.anchorMax = new Vector2(1f, 1f);
        rtBarraP.pivot = new Vector2(0f, 0.5f);
        rtBarraP.offsetMin = new Vector2(2f, 2f);
        rtBarraP.offsetMax = new Vector2(-2f, -2f);
        Image imgBarraP = barraPreenchGo.GetComponent<Image>();
        imgBarraP.sprite = spBarraPreench;
        imgBarraP.type = Image.Type.Sliced;
        imgBarraP.color = new Color(0.35f, 0.95f, 1f, 1f);
        imgBarraP.raycastTarget = false;

        Text txtDash = CriarTextoFilho(painelDash.transform, "TextoDash", "SHIFT", fonte, 12,
            new Color(0.55f, 0.98f, 1f, 1f), TextAnchor.MiddleCenter,
            new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
            new Vector2(-8f, 0f), new Vector2(52f, 22f));

        // 2. Mini-painel tático à esquerda da Hotbar (sem mexer nos 5 slots 1-5)
        Transform oldTatico = root.transform.Find("PainelTatico");
        if (oldTatico != null) Object.DestroyImmediate(oldTatico.gameObject);

        GameObject painelTatico = new GameObject("PainelTatico", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        painelTatico.transform.SetParent(root.transform, false);
        Transform hotbar = root.transform.Find("PainelHotbar");
        if (hotbar != null) painelTatico.transform.SetSiblingIndex(hotbar.GetSiblingIndex() + 1);

        RectTransform rtTatico = painelTatico.GetComponent<RectTransform>();
        rtTatico.anchorMin = new Vector2(0.5f, 0f);
        rtTatico.anchorMax = new Vector2(0.5f, 0f);
        rtTatico.pivot = new Vector2(0.5f, 0f);
        rtTatico.anchoredPosition = new Vector2(-262f, 12f);
        rtTatico.sizeDelta = new Vector2(148f, 76f);
        Image imgTatico = painelTatico.GetComponent<Image>();
        imgTatico.sprite = spPainel;
        imgTatico.type = Image.Type.Sliced;
        imgTatico.color = Color.white;
        imgTatico.raycastTarget = false;

        CriarSlotTatico(painelTatico.transform, "Slot_Bomba", new Vector2(-34f, 0f), "R", spSlotNormal, spBomba, fonte,
            out Image fundoBomba, out Image iconeBomba, out Text qtdBomba, out Button btnBomba, out _);
        CriarSlotTatico(painelTatico.transform, "Slot_Escudo", new Vector2(34f, 0f), "C", spSlotNormal, spEscudo, fonte,
            out Image fundoEscudo, out Image iconeEscudo, out Text qtdEscudo, out Button btnEscudo, out Text cargasEscudo, true);

        // 3. Atualizar PainelControles no canto inferior direito
        Transform painelCtrl = root.transform.Find("PainelControles");
        if (painelCtrl != null)
        {
            RectTransform rtCtrl = painelCtrl.GetComponent<RectTransform>();
            rtCtrl.sizeDelta = new Vector2(432f, 56f);
            Text txtCtrl = painelCtrl.Find("TextoControles")?.GetComponent<Text>();
            if (txtCtrl != null)
            {
                txtCtrl.text =
                    "WASD Mover • Shift Dash • 1-5 Itens • Esq Usar\n" +
                    "E Interagir • F Curar • Q Vel • R Bomba (+Clique) • C Escudo";
                txtCtrl.fontSize = 12;
                txtCtrl.resizeTextForBestFit = true;
                txtCtrl.resizeTextMinSize = 10;
                txtCtrl.resizeTextMaxSize = 13;
            }
        }

        // 4. Atualizar PainelBancada com 6 receitas (adicionando Bomba Alquímica e Escudo Elemental)
        Transform painelBancada = root.transform.Find("PainelBancada");
        if (painelBancada != null)
        {
            RectTransform rtBanc = painelBancada.GetComponent<RectTransform>();
            rtBanc.sizeDelta = new Vector2(760f, 566f);

            AjustarPosicaoFilho(painelBancada, "TituloBancada", new Vector2(0f, -20f), new Vector2(700f, 36f));
            AjustarPosicaoFilho(painelBancada, "TextoRecursosBancada", new Vector2(0f, -58f), new Vector2(720f, 24f));

            AjustarBotaoBancada(painelBancada.Find("BotaoCraftPicareta"), new Vector2(0f, 146f), new Vector2(676f, 50f));
            AjustarBotaoBancada(painelBancada.Find("BotaoCraftEspada"), new Vector2(0f, 88f), new Vector2(676f, 50f));
            AjustarBotaoBancada(painelBancada.Find("BotaoCraftPocaoVida"), new Vector2(0f, 30f), new Vector2(676f, 50f));
            AjustarBotaoBancada(painelBancada.Find("BotaoCraftPocaoVel"), new Vector2(0f, -28f), new Vector2(676f, 50f));

            Transform oldBtnBomba = painelBancada.Find("BotaoCraftBomba");
            if (oldBtnBomba != null) Object.DestroyImmediate(oldBtnBomba.gameObject);
            CriarBotaoReceitaBancada(
                painelBancada, "BotaoCraftBomba", new Vector2(0f, -86f), new Vector2(676f, 50f),
                "Bomba Alquímica x2 (Dano 3) — 2 Cristais, 2 Pedras, 1 Ess.",
                spBotaoNormal, spBotaoHover, spBomba,
                new[] { spEssencia, spPedra, spCristal }, fonte);

            Transform oldBtnEscudo = painelBancada.Find("BotaoCraftEscudo");
            if (oldBtnEscudo != null) Object.DestroyImmediate(oldBtnEscudo.gameObject);
            CriarBotaoReceitaBancada(
                painelBancada, "BotaoCraftEscudo", new Vector2(0f, -144f), new Vector2(676f, 50f),
                "Escudo Elemental (2 hits) — 2 Cristais, 2 Madeiras, 1 Ess.",
                spBotaoNormal, spBotaoHover, spEscudo,
                new[] { spEssencia, spMadeira, spCristal }, fonte);

            Transform btnFechar = painelBancada.Find("BotaoFecharBancada");
            if (btnFechar != null)
            {
                btnFechar.SetAsLastSibling();
                RectTransform rtF = btnFechar.GetComponent<RectTransform>();
                rtF.anchoredPosition = new Vector2(0f, -228f);
                rtF.sizeDelta = new Vector2(220f, 44f);
            }
        }

        // 5. Conectar todas as referências no HUDReceita
        HUDReceita hud = root.GetComponent<HUDReceita>();
        if (hud != null)
        {
            SerializedObject so = new SerializedObject(hud);
            so.FindProperty("_imgIconeDash").objectReferenceValue = imgIconeDash;
            so.FindProperty("_imgBarraDash").objectReferenceValue = imgBarraP;
            so.FindProperty("_rtBarraDash").objectReferenceValue = rtBarraP;
            so.FindProperty("_txtStatusDash").objectReferenceValue = txtDash;

            so.FindProperty("_fundoSlotBomba").objectReferenceValue = fundoBomba;
            so.FindProperty("_iconeSlotBomba").objectReferenceValue = iconeBomba;
            so.FindProperty("_txtQtdBomba").objectReferenceValue = qtdBomba;
            so.FindProperty("_btnSlotBomba").objectReferenceValue = btnBomba;

            so.FindProperty("_fundoSlotEscudo").objectReferenceValue = fundoEscudo;
            so.FindProperty("_iconeSlotEscudo").objectReferenceValue = iconeEscudo;
            so.FindProperty("_txtQtdEscudo").objectReferenceValue = qtdEscudo;
            so.FindProperty("_txtCargasEscudoAtivo").objectReferenceValue = cargasEscudo;
            so.FindProperty("_btnSlotEscudo").objectReferenceValue = btnEscudo;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        PrefabUtility.SaveAsPrefabAsset(root, CaminhoPrefabCanvas);
        PrefabUtility.UnloadPrefabContents(root);
    }

    private static void SincronizarCincoIlhas()
    {
        for (int i = 0; i < CenasCincoIlhas.Length; i++)
        {
            string caminho = CenasCincoIlhas[i];
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(caminho) == null) continue;

            Scene cena = EditorSceneManager.OpenScene(caminho, OpenSceneMode.Single);

            // Garantir que nenhuma override antiga de PainelBancada ou PainelControles bloqueie o prefab atualizado
            Canvas cv = Object.FindAnyObjectByType<Canvas>();
            if (cv != null && PrefabUtility.IsPartOfPrefabInstance(cv.gameObject))
            {
                Transform pb = cv.transform.Find("PainelBancada");
                if (pb != null)
                {
                    PrefabUtility.RevertObjectOverride(pb.GetComponent<RectTransform>(), InteractionMode.AutomatedAction);
                    Transform pc = cv.transform.Find("PainelControles");
                    if (pc != null)
                    {
                        PrefabUtility.RevertObjectOverride(pc.GetComponent<RectTransform>(), InteractionMode.AutomatedAction);
                        Text tCtrl = pc.Find("TextoControles")?.GetComponent<Text>();
                        if (tCtrl != null) PrefabUtility.RevertObjectOverride(tCtrl, InteractionMode.AutomatedAction);
                    }
                    string[] botoes = { "BotaoCraftPicareta", "BotaoCraftEspada", "BotaoCraftPocaoVida", "BotaoCraftPocaoVel", "BotaoFecharBancada", "TituloBancada", "TextoRecursosBancada" };
                    foreach (string bn in botoes)
                    {
                        Transform bt = pb.Find(bn);
                        if (bt != null) PrefabUtility.RevertObjectOverride(bt.GetComponent<RectTransform>(), InteractionMode.AutomatedAction);
                    }
                }
            }

            // Garantir Rigidbody2D Continuous no Player da cena
            PlayerMovement pm = Object.FindAnyObjectByType<PlayerMovement>();
            if (pm != null)
            {
                Rigidbody2D rb = pm.GetComponent<Rigidbody2D>();
                if (rb != null) rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            }

            EditorSceneManager.MarkSceneDirty(cena);
            EditorSceneManager.SaveScene(cena);
        }

        EditorSceneManager.OpenScene("Assets/Scenes/Ilha_01_Primavera.unity", OpenSceneMode.Single);
    }

    private static void CriarSlotTatico(
        Transform parent,
        string nome,
        Vector2 pos,
        string tecla,
        Sprite spSlot,
        Sprite spIcone,
        Font fonte,
        out Image fundo,
        out Image icone,
        out Text txtQtd,
        out Button btn,
        out Text txtBadgeAtivo,
        bool criarBadgeAtivo = false)
    {
        GameObject slotGo = new GameObject(nome, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        slotGo.transform.SetParent(parent, false);
        RectTransform rt = slotGo.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(58f, 58f);

        fundo = slotGo.GetComponent<Image>();
        fundo.sprite = spSlot;
        fundo.type = Image.Type.Sliced;
        fundo.color = Color.white;

        btn = slotGo.GetComponent<Button>();
        btn.targetGraphic = fundo;

        icone = CriarImagemFilho(slotGo.transform, "Icone", spIcone,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(36f, 36f), true);

        CriarTextoFilho(slotGo.transform, "Tecla", tecla, fonte, 12,
            new Color(1f, 0.92f, 0.52f, 1f), TextAnchor.UpperLeft,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(5f, -3f), new Vector2(22f, 18f));

        txtQtd = CriarTextoFilho(slotGo.transform, "Quantidade", "0", fonte, 13,
            Color.white, TextAnchor.LowerRight,
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f),
            new Vector2(-5f, 3f), new Vector2(26f, 18f));

        txtBadgeAtivo = null;
        if (criarBadgeAtivo)
        {
            txtBadgeAtivo = CriarTextoFilho(slotGo.transform, "BadgeAtivo", "(2)", fonte, 11,
                new Color(0.42f, 0.98f, 1f, 1f), TextAnchor.UpperRight,
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-4f, -3f), new Vector2(28f, 16f));
            txtBadgeAtivo.gameObject.SetActive(false);
        }
    }

    private static void CriarBotaoReceitaBancada(
        Transform parent,
        string nome,
        Vector2 pos,
        Vector2 tamanho,
        string textoInicial,
        Sprite spNormal,
        Sprite spHover,
        Sprite spIconeItem,
        Sprite[] iconesCusto,
        Font fonte)
    {
        GameObject btnGo = new GameObject(nome, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        btnGo.transform.SetParent(parent, false);
        RectTransform rt = btnGo.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = tamanho;

        Image img = btnGo.GetComponent<Image>();
        img.sprite = spNormal;
        img.type = Image.Type.Sliced;
        img.color = Color.white;

        Button btn = btnGo.GetComponent<Button>();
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

        Text txt = CriarTextoFilho(btnGo.transform, "TextoBotao", textoInicial, fonte, 14,
            Color.white, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(-12f, 0f), new Vector2(tamanho.x - 134f, tamanho.y - 8f));
        txt.resizeTextForBestFit = true;
        txt.resizeTextMinSize = 12;
        txt.resizeTextMaxSize = 15;

        CriarImagemFilho(btnGo.transform, "IconeItem", spIconeItem,
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(28f, 0f), new Vector2(32f, 32f), true);

        if (iconesCusto != null)
        {
            for (int i = 0; i < iconesCusto.Length; i++)
            {
                CriarImagemFilho(btnGo.transform, $"IconeCusto_{i}", iconesCusto[i],
                    new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2(-18f - (i * 24f), 0f), new Vector2(20f, 20f), true);
            }
        }
    }

    private static void AjustarPosicaoFilho(Transform parent, string nome, Vector2 pos, Vector2 size)
    {
        Transform t = parent.Find(nome);
        if (t == null) return;
        RectTransform rt = t.GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
        }
    }

    private static void AjustarBotaoBancada(Transform btnTr, Vector2 pos, Vector2 size)
    {
        if (btnTr == null) return;
        RectTransform rt = btnTr.GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
        }
        Transform txtTr = btnTr.Find("TextoBotao");
        if (txtTr != null)
        {
            RectTransform rtTxt = txtTr.GetComponent<RectTransform>();
            if (rtTxt != null)
            {
                rtTxt.anchoredPosition = new Vector2(-12f, 0f);
                rtTxt.sizeDelta = new Vector2(size.x - 134f, size.y - 8f);
            }
            Text t = txtTr.GetComponent<Text>();
            if (t != null)
            {
                t.fontSize = 15;
                t.resizeTextForBestFit = true;
                t.resizeTextMinSize = 12;
                t.resizeTextMaxSize = 15;
            }
        }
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
        ol.effectColor = new Color(0f, 0f, 0f, 0.9f);
        ol.effectDistance = new Vector2(1.2f, -1.2f);
        return t;
    }
}
