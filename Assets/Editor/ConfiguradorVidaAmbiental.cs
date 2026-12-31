using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public static class ConfiguradorVidaAmbiental
{
    private const string PastaPixelArt = "Assets/Sprites/PixelArt";
    private const string PastaFluidos32 = "Assets/Sprites/PixelArt/Fluidos32";
    private const string PastaMargens32 = "Assets/Sprites/PixelArt/Margens32";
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

    private static readonly string[] NomesAssetsTileMargem =
    {
        "TileMargem_Ilha01_Primavera.asset",
        "TileMargem_Ilha02_Verao.asset",
        "TileMargem_Ilha03_Outono.asset",
        "TileMargem_Ilha04_Inverno.asset",
        "TileMargem_Ilha05_Vulcanica.asset"
    };

    private static readonly Color[] CoresMargemPorIlha =
    {
        new Color(1.00f, 1.00f, 1.00f, 0.96f), // Primavera: espuma branca cristalina
        new Color(1.00f, 1.00f, 1.00f, 0.98f), // Verão: espuma tropical viva
        new Color(0.95f, 0.98f, 0.98f, 0.88f), // Outono: espuma crepuscular suave
        new Color(0.92f, 0.97f, 1.00f, 0.92f), // Inverno: espuma glacial
        new Color(1.00f, 1.00f, 1.00f, 1.00f)  // Vulcânica: borda basáltica + brilho incandescente
    };

    private static readonly float[] VelocidadesFluido = { 4.2f, 4.6f, 3.8f, 3.6f, 5.0f };

    [MenuItem("Alquimista/Gerar Assets Terreno e Fluidos 32 PPU")]
    public static void GerarAssetsTerreno32PPUMenu()
    {
        GeradorSpritesPixelArt.GerarTerrenosEFluidos32PPUMenu();
        CriarOuAtualizarTilesAnimados2x2();
        Debug.Log("[ConfiguradorVidaAmbiental] Sprites 32x32 (32 PPU) e 5 TileAnimadoFluido 2x2 (6 frames) gerados!");
    }

    [MenuItem("Alquimista/Aplicar Terrenos, Fluidos e Margens 32 PPU nas 5 Ilhas")]
    public static void AplicarTerreno32PPUNas5IlhasMenu()
    {
        TileAnimadoFluido[] tilesAnimados = CriarOuAtualizarTilesAnimados2x2();
        Sprite[] spritesMargemAgua = CarregarSpritesMargem("Margem_Agua");
        Sprite[] spritesMargemLava = CarregarSpritesMargem("Margem_Lava");

        for (int i = 0; i < CenasCincoIlhas.Length; i++)
        {
            string caminho = CenasCincoIlhas[i];
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(caminho) == null) continue;

            Scene cena = EditorSceneManager.OpenScene(caminho, OpenSceneMode.Single);

            // 1. Atualizar Tilemap_Agua para 2x2 toroidal (6 frames) sem tocar em Tilemap_ColisaoAgua!
            AplicarTileAnimadoNaAgua(tilesAnimados[i]);

            // 2. Construir/atualizar camada dedicada Tilemap_MargemFluido com máscara blob 46
            Sprite[] spritesMargem = (i == 4) ? spritesMargemLava : spritesMargemAgua;
            AplicarMargemFluidoNaCena(i, spritesMargem, CoresMargemPorIlha[i]);

            // 3. Atualizar referências de FX 32x32 no VidaFluidoIlha2D
            ConfigurarVidaFluidoNaCena(i + 1);

            // 4. Forçar refresh nos Tilemaps visuais de terreno
            RefreshTilemap("Tilemap_Chao");
            RefreshTilemap("Tilemap_Borda");

            EditorSceneManager.MarkSceneDirty(cena);
            EditorSceneManager.SaveScene(cena);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorSceneManager.OpenScene("Assets/Scenes/Ilha_01_Primavera.unity", OpenSceneMode.Single);
        Debug.Log("[ConfiguradorVidaAmbiental] Fluidos 2x2 (6 frames), terrenos 32x32 e Tilemap_MargemFluido aplicados nas 5 ilhas!");
    }

    [MenuItem("Alquimista/Configurar Cerejeiras, Fluidos Animados e Vida Ambiental")]
    public static void AplicarTudo()
    {
        GeradorSpritesPixelArt.GerarAtmosferaEFluidosMenu();
        GerarAssetsTerreno32PPUMenu();
        AplicarTerreno32PPUNas5IlhasMenu();

        Scene cenaPrim = EditorSceneManager.OpenScene(CenasCincoIlhas[0], OpenSceneMode.Single);
        AplicarCerejeirasNaPrimavera();
        EditorSceneManager.MarkSceneDirty(cenaPrim);
        EditorSceneManager.SaveScene(cenaPrim);
        AssetDatabase.SaveAssets();
    }

    private static TileAnimadoFluido[] CriarOuAtualizarTilesAnimados2x2()
    {
        if (!AssetDatabase.IsValidFolder(PastaTiles))
        {
            AssetDatabase.CreateFolder(PastaPixelArt, "Tiles");
        }

        TileAnimadoFluido[] resultado = new TileAnimadoFluido[5];
        for (int i = 0; i < 5; i++)
        {
            string caminhoAsset = $"{PastaTiles}/{NomesAssetsTileAnimado[i]}";
            Sprite[] q00 = CarregarQuadrante(PrefixosSpritesFluido[i], 0, 0);
            Sprite[] q10 = CarregarQuadrante(PrefixosSpritesFluido[i], 1, 0);
            Sprite[] q01 = CarregarQuadrante(PrefixosSpritesFluido[i], 0, 1);
            Sprite[] q11 = CarregarQuadrante(PrefixosSpritesFluido[i], 1, 1);

            TileAnimadoFluido tile = AssetDatabase.LoadAssetAtPath<TileAnimadoFluido>(caminhoAsset);
            if (tile == null)
            {
                tile = ScriptableObject.CreateInstance<TileAnimadoFluido>();
                tile.Configurar2x2(q00, q10, q01, q11, VelocidadesFluido[i]);
                AssetDatabase.CreateAsset(tile, caminhoAsset);
            }
            else
            {
                tile.Configurar2x2(q00, q10, q01, q11, VelocidadesFluido[i]);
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

    private static Sprite[] CarregarQuadrante(string prefixo, int qx, int qy)
    {
        Sprite[] frames = new Sprite[6];
        for (int f = 0; f < 6; f++)
        {
            frames[f] = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaFluidos32}/{prefixo}_Q{qx}{qy}_{f}.png");
        }
        return frames;
    }

    private static Sprite[] CarregarSpritesMargem(string prefixo)
    {
        byte[] mascaras = TileMargemFluido.ObterMascarasValidas();
        Sprite[] sprites = new Sprite[mascaras.Length];
        for (int i = 0; i < mascaras.Length; i++)
        {
            sprites[i] = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaMargens32}/{prefixo}_M{mascaras[i]:D3}.png");
        }
        return sprites;
    }

    private static void AplicarMargemFluidoNaCena(int indiceIlha0a4, Sprite[] spritesMargem, Color corTint)
    {
        GameObject grid = GameObject.Find("GridIlha");
        if (grid == null) return;

        Tilemap tmAgua = grid.transform.Find("Tilemap_Agua")?.GetComponent<Tilemap>();
        Tilemap tmChao = grid.transform.Find("Tilemap_Chao")?.GetComponent<Tilemap>();
        Tilemap tmBorda = grid.transform.Find("Tilemap_Borda")?.GetComponent<Tilemap>();
        if (tmAgua == null || tmChao == null) return;

        // Criar ou reutilizar Tilemap_MargemFluido (sorting -17: acima de Agua -20, abaixo de FX -15 e Borda -12)
        Transform tfMargem = grid.transform.Find("Tilemap_MargemFluido");
        GameObject goMargem;
        if (tfMargem == null)
        {
            goMargem = new GameObject("Tilemap_MargemFluido");
            goMargem.transform.SetParent(grid.transform, false);
        }
        else
        {
            goMargem = tfMargem.gameObject;
        }

        Tilemap tmMargem = goMargem.GetComponent<Tilemap>();
        if (tmMargem == null) tmMargem = goMargem.AddComponent<Tilemap>();
        TilemapRenderer trMargem = goMargem.GetComponent<TilemapRenderer>();
        if (trMargem == null) trMargem = goMargem.AddComponent<TilemapRenderer>();
        TilemapRenderer trAgua = tmAgua.GetComponent<TilemapRenderer>();

        trMargem.sortingLayerName = "Default";
        trMargem.sortingOrder = -17;
        if (trAgua != null && trAgua.sharedMaterial != null)
        {
            trMargem.sharedMaterial = trAgua.sharedMaterial;
        }

        // Mapear todas as células sólidas de terra/penhasco (excluindo pontes para não pintar espuma nas tábuas)
        bool EhTerraOuPenhasco(Vector3Int p)
        {
            if (tmBorda != null && tmBorda.HasTile(p)) return true;
            if (!tmChao.HasTile(p)) return false;
            TileBase t = tmChao.GetTile(p);
            return t != null && !t.name.Contains("Ponte");
        }

        tmAgua.CompressBounds();
        BoundsInt bounds = tmAgua.cellBounds;

        var posicoes = new List<Vector3Int>();
        var indices = new List<byte>();

        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                if (!tmAgua.HasTile(pos)) continue;
                if (EhTerraOuPenhasco(pos)) continue;

                byte mask = 0;
                if (EhTerraOuPenhasco(new Vector3Int(x, y + 1, 0))) mask |= TileMargemFluido.MaskN;
                if (EhTerraOuPenhasco(new Vector3Int(x + 1, y, 0))) mask |= TileMargemFluido.MaskE;
                if (EhTerraOuPenhasco(new Vector3Int(x, y - 1, 0))) mask |= TileMargemFluido.MaskS;
                if (EhTerraOuPenhasco(new Vector3Int(x - 1, y, 0))) mask |= TileMargemFluido.MaskW;

                if (EhTerraOuPenhasco(new Vector3Int(x + 1, y + 1, 0))) mask |= TileMargemFluido.MaskNE;
                if (EhTerraOuPenhasco(new Vector3Int(x + 1, y - 1, 0))) mask |= TileMargemFluido.MaskSE;
                if (EhTerraOuPenhasco(new Vector3Int(x - 1, y - 1, 0))) mask |= TileMargemFluido.MaskSW;
                if (EhTerraOuPenhasco(new Vector3Int(x - 1, y + 1, 0))) mask |= TileMargemFluido.MaskNW;

                int idx = TileMargemFluido.ObterIndiceParaMascara(mask);
                if (idx >= 0)
                {
                    posicoes.Add(pos);
                    indices.Add((byte)idx);
                }
            }
        }

        string caminhoAsset = $"{PastaTiles}/{NomesAssetsTileMargem[indiceIlha0a4]}";
        TileMargemFluido tileMargem = AssetDatabase.LoadAssetAtPath<TileMargemFluido>(caminhoAsset);
        if (tileMargem == null)
        {
            tileMargem = ScriptableObject.CreateInstance<TileMargemFluido>();
            tileMargem.Configurar(spritesMargem, corTint, posicoes, indices);
            AssetDatabase.CreateAsset(tileMargem, caminhoAsset);
        }
        else
        {
            tileMargem.Configurar(spritesMargem, corTint, posicoes, indices);
            EditorUtility.SetDirty(tileMargem);
        }

        tmMargem.ClearAllTiles();
        for (int i = 0; i < posicoes.Count; i++)
        {
            tmMargem.SetTile(posicoes[i], tileMargem);
        }
        tmMargem.RefreshAllTiles();
        EditorUtility.SetDirty(tmMargem);
        EditorUtility.SetDirty(goMargem);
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

    private static void RefreshTilemap(string nome)
    {
        GameObject go = GameObject.Find(nome);
        if (go == null) return;
        Tilemap tm = go.GetComponent<Tilemap>();
        if (tm == null) return;
        tm.RefreshAllTiles();
        EditorUtility.SetDirty(tm);
    }

    private static void ConfigurarVidaFluidoNaCena(int indiceIlha1a5)
    {
        GameObject alvo = GameObject.Find("GridIlha");
        if (alvo == null) alvo = GameObject.Find("GameManager");
        if (alvo == null) return;

        VidaFluidoIlha2D vida = alvo.GetComponent<VidaFluidoIlha2D>();
        if (vida == null) vida = alvo.AddComponent<VidaFluidoIlha2D>();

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

        SpawnerIngredientes spawner = Object.FindAnyObjectByType<SpawnerIngredientes>();
        if (spawner != null)
        {
            SerializedObject so = new SerializedObject(spawner);
            so.FindProperty("_spriteArvore").objectReferenceValue = spCerejeira;
            so.FindProperty("_escalaArvore").floatValue = 1.55f;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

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
