using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public static class ConfiguradorVidaAmbiental
{
    private const string PastaPixelArt = "Assets/Sprites/PixelArt";
    private const string PastaTiles = "Assets/Sprites/PixelArt/Tiles";

    private static readonly string[] CenasCincoIlhas =
    {
        "Assets/Scenes/Ilha_01_Primavera.unity",
        "Assets/Scenes/Ilha_02_Verao.unity",
        "Assets/Scenes/Ilha_03_Outono.unity",
        "Assets/Scenes/Ilha_04_Inverno.unity",
        "Assets/Scenes/Ilha_05_Vulcanica.unity"
    };

    private static readonly string[] PrefixosSpritesFluido =
    {
        "Tile_Agua_Primavera",
        "Tile_Agua_Verao",
        "Tile_Agua_Outono",
        "Tile_Agua_Inverno",
        "Tile_Lava_Vulcanica"
    };

    private static readonly string[] NomesAssetsTileAnimado =
    {
        "TileAnim_Agua_Primavera.asset",
        "TileAnim_Agua_Verao.asset",
        "TileAnim_Agua_Outono.asset",
        "TileAnim_Agua_Inverno.asset",
        "TileAnim_Lava_Vulcanica.asset"
    };

    private static readonly float[] VelocidadesFluido = { 3.8f, 4.2f, 3.6f, 3.4f, 4.0f };

    [MenuItem("Alquimista/Configurar Cerejeiras, Fluidos Animados e Vida Ambiental")]
    public static void AplicarTudo()
    {
        GeradorSpritesPixelArt.GerarAtmosferaEFluidosMenu();
        TileAnimadoFluido[] tilesAnimados = CriarOuAtualizarTilesAnimados();

        for (int i = 0; i < CenasCincoIlhas.Length; i++)
        {
            string caminho = CenasCincoIlhas[i];
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(caminho) == null) continue;

            Scene cena = EditorSceneManager.OpenScene(caminho, OpenSceneMode.Single);

            // 1. Substituir apenas tiles visuais de Tilemap_Agua (sem tocar em Tilemap_ColisaoAgua!)
            AplicarTileAnimadoNaAgua(tilesAnimados[i]);

            // 2. Anexar e configurar VidaFluidoIlha2D no GridIlha
            ConfigurarVidaFluidoNaCena(i + 1);

            // 3. Primavera: aplicar Cerejeira (Sakura) nas árvores, SpawnerIngredientes e pétalas caídas sutis
            if (i == 0)
            {
                AplicarCerejeirasNaPrimavera();
            }

            EditorSceneManager.MarkSceneDirty(cena);
            EditorSceneManager.SaveScene(cena);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorSceneManager.OpenScene("Assets/Scenes/Ilha_01_Primavera.unity", OpenSceneMode.Single);
        Debug.Log("[ConfiguradorVidaAmbiental] Cerejeiras, 5 fluidos animados (4 frames) e VidaFluidoIlha2D aplicados com sucesso!");
    }

    private static TileAnimadoFluido[] CriarOuAtualizarTilesAnimados()
    {
        if (!AssetDatabase.IsValidFolder(PastaTiles))
        {
            AssetDatabase.CreateFolder(PastaPixelArt, "Tiles");
        }

        TileAnimadoFluido[] resultado = new TileAnimadoFluido[5];
        for (int i = 0; i < 5; i++)
        {
            string caminhoAsset = $"{PastaTiles}/{NomesAssetsTileAnimado[i]}";
            Sprite[] frames = new Sprite[4];
            for (int f = 0; f < 4; f++)
            {
                frames[f] = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/{PrefixosSpritesFluido[i]}_{f}.png");
            }

            TileAnimadoFluido tile = AssetDatabase.LoadAssetAtPath<TileAnimadoFluido>(caminhoAsset);
            if (tile == null)
            {
                tile = ScriptableObject.CreateInstance<TileAnimadoFluido>();
                tile.Configurar(frames, VelocidadesFluido[i]);
                AssetDatabase.CreateAsset(tile, caminhoAsset);
            }
            else
            {
                tile.Configurar(frames, VelocidadesFluido[i]);
                EditorUtility.SetDirty(tile);
            }

            resultado[i] = tile;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        for (int i = 0; i < 5; i++)
        {
            resultado[i] = AssetDatabase.LoadAssetAtPath<TileAnimadoFluido>($"{PastaTiles}/{NomesAssetsTileAnimado[i]}");
        }
        return resultado;
    }

    private static void AplicarTileAnimadoNaAgua(TileAnimadoFluido tileAnimado)
    {
        if (tileAnimado == null) return;

        GameObject goAgua = GameObject.Find("Tilemap_Agua");
        if (goAgua == null) return;
        Tilemap tmAgua = goAgua.GetComponent<Tilemap>();
        if (tmAgua == null) return;

        int qtdUsados = tmAgua.GetUsedTilesCount();
        if (qtdUsados > 0)
        {
            TileBase[] usados = new TileBase[qtdUsados];
            tmAgua.GetUsedTilesNonAlloc(usados);
            for (int i = 0; i < usados.Length; i++)
            {
                if (usados[i] != null && usados[i] != tileAnimado)
                {
                    tmAgua.SwapTile(usados[i], tileAnimado);
                }
            }
        }

        tmAgua.RefreshAllTiles();
        EditorUtility.SetDirty(tmAgua);
        EditorUtility.SetDirty(goAgua);
    }

    private static void ConfigurarVidaFluidoNaCena(int indiceIlha1a5)
    {
        GameObject alvo = GameObject.Find("GridIlha") ?? GameObject.Find("GameManager");
        if (alvo == null) return;

        VidaFluidoIlha2D vida = alvo.GetComponent<VidaFluidoIlha2D>() ?? alvo.AddComponent<VidaFluidoIlha2D>();

        Sprite[] ondas = new Sprite[4];
        Sprite[] bolhas = new Sprite[4];
        for (int f = 0; f < 4; f++)
        {
            ondas[f] = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/FX_OndaAgua_{f}.png");
            bolhas[f] = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/FX_BolhaLava_{f}.png");
        }

        Sprite[] respingos = new Sprite[3];
        for (int f = 0; f < 3; f++)
        {
            respingos[f] = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/FX_RespingoAgua_{f}.png");
        }

        Sprite spPeixe = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/FX_PeixeSalto.png");
        Sprite spRespLava = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/FX_RespingoLava.png");

        SerializedObject so = new SerializedObject(vida);
        so.FindProperty("_indiceIlha").intValue = indiceIlha1a5;
        PreencherArray(so.FindProperty("_framesOndaAgua"), ondas);
        PreencherArray(so.FindProperty("_framesRespingoAgua"), respingos);
        so.FindProperty("_spritePeixeSalto").objectReferenceValue = spPeixe;
        PreencherArray(so.FindProperty("_framesBolhaLava"), bolhas);
        so.FindProperty("_spriteRespingoLava").objectReferenceValue = spRespLava;
        so.FindProperty("_tamanhoPool").intValue = 14;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void AplicarCerejeirasNaPrimavera()
    {
        Sprite spCerejeira = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/Arvore_Primavera_Cerejeira.png");
        Sprite spPetalas = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/Decor_PetalasCaidas.png");
        if (spCerejeira == null) return;

        // 1. Atualizar todas as árvores existentes em Ilha_01_Primavera preservando colliders, drops e sombra na base
        foreach (RecursoMineravel r in Object.FindObjectsByType<RecursoMineravel>())
        {
            if (r.NomeRecurso != "Arvore" && !r.gameObject.name.Contains("Arvore")) continue;

            SpriteRenderer sr = r.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.sprite = spCerejeira;
                sr.color = Color.white;
            }
            r.transform.localScale = new Vector3(1.55f, 1.55f, 1f);
            ConstrutorIlhas.AlinharSombraAoSprite(r.gameObject);
            EditorUtility.SetDirty(r.gameObject);
        }

        // 2. Atualizar SpawnerIngredientes para que árvores que renasçam na Primavera também sejam Cerejeiras
        SpawnerIngredientes spawner = Object.FindAnyObjectByType<SpawnerIngredientes>();
        if (spawner != null)
        {
            SerializedObject so = new SerializedObject(spawner);
            so.FindProperty("_spriteArvore").objectReferenceValue = spCerejeira;
            so.FindProperty("_escalaArvore").floatValue = 1.55f;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // 3. Pétalas caídas sutis na grama (sem sobrepor recursos ou água)
        if (spPetalas != null)
        {
            GameObject decorPai = GameObject.Find("DecoracoesIlha");
            if (decorPai != null)
            {
                for (int i = decorPai.transform.childCount - 1; i >= 0; i--)
                {
                    Transform c = decorPai.transform.GetChild(i);
                    if (c.name.StartsWith("Decor_PetalasSakura_"))
                    {
                        Object.DestroyImmediate(c.gameObject);
                    }
                }

                Tilemap tmChao = GameObject.Find("Tilemap_Chao")?.GetComponent<Tilemap>();
                Vector3[] pontosPetalas =
                {
                    new Vector3(-5.8f, 2.2f, 0f),
                    new Vector3(-6.4f, -1.6f, 0f),
                    new Vector3(-4.2f, -3.2f, 0f),
                    new Vector3(-2.6f, 3.6f, 0f),
                    new Vector3(2.8f, 3.2f, 0f),
                    new Vector3(3.4f, -1.8f, 0f),
                    new Vector3(-1.4f, -2.4f, 0f),
                    new Vector3(-7.6f, 0.4f, 0f)
                };

                int idx = 1;
                foreach (Vector3 pt in pontosPetalas)
                {
                    if (tmChao != null && !tmChao.HasTile(tmChao.WorldToCell(pt))) continue;
                    GameObject go = new GameObject($"Decor_PetalasSakura_{idx++}");
                    go.transform.SetParent(decorPai.transform, false);
                    go.transform.position = pt;
                    go.transform.localScale = Vector3.one * 0.9f;
                    SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
                    sr.sprite = spPetalas;
                    sr.color = new Color(1f, 1f, 1f, 0.92f);
                    sr.sortingLayerName = "Default";
                    sr.sortingOrder = -7;
                }
            }
        }
    }

    private static void PreencherArray(SerializedProperty prop, Sprite[] sprites)
    {
        prop.arraySize = sprites.Length;
        for (int i = 0; i < sprites.Length; i++)
        {
            prop.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];
        }
    }
}
