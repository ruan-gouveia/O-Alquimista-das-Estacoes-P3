using System.IO;
using UnityEditor;
using UnityEngine;

public static partial class GeradorSpritesPixelArt
{
    private const string PastaFluidos32 = "Assets/Sprites/PixelArt/Fluidos32";
    private const string PastaMargens32 = "Assets/Sprites/PixelArt/Margens32";

    [MenuItem("Alquimista/Gerar Terrenos e Fluidos 32 PPU")]
    public static void GerarTerrenosEFluidos32PPUMenu()
    {
        GerarTerrenosEFluidos32PPU(true);
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        ConfigurarImportacaoTerreno32PPU();
        Debug.Log("[GeradorSpritesPixelArt] Terrenos, pontes, fluidos toroidais 2x2 (6 frames), margens (46 masks) e FX 32x32 (32 PPU) gerados!");
    }

    public static void GerarTerrenosEFluidos32PPU(bool sobrescrever)
    {
        if (!Directory.Exists(PastaPixelArt)) Directory.CreateDirectory(PastaPixelArt);
        if (!Directory.Exists(PastaFluidos32)) Directory.CreateDirectory(PastaFluidos32);
        if (!Directory.Exists(PastaMargens32)) Directory.CreateDirectory(PastaMargens32);

        GerarFluidosToroidais2x2(sobrescrever);
        GerarMargensBlob32(sobrescrever);
        GerarTerrenosEPontes32(sobrescrever);
        GerarSpritesFXFluidos32(sobrescrever);
    }

    private static void ConfigurarImportacaoTerreno32PPU()
    {
        string[] terrenos32 =
        {
            "Tile_Grama", "Tile_GramaFlor", "Tile_Caminho", "Tile_BordaTerra", "Tile_Agua",
            "Tile_Areia_Verao", "Tile_Grama_Verao", "Tile_Caminho_Verao", "Tile_Borda_Verao", "Tile_Agua_Verao",
            "Tile_Folhas_Outono", "Tile_Grama_Outono", "Tile_Caminho_Outono", "Tile_Borda_Outono", "Tile_Agua_Outono",
            "Tile_Neve_Inverno", "Tile_Gelo_Inverno", "Tile_GeloEscorregadio", "Tile_Caminho_Inverno", "Tile_Borda_Inverno", "Tile_Agua_Inverno",
            "Tile_Basalto_Vulcanica", "Tile_Cinza_Vulcanica", "Tile_Caminho_Vulcanica", "Tile_Borda_Vulcanica", "Tile_Lava_Vulcanica",
            "Tile_PonteMadeira", "Tile_PonteMadeira_H", "Tile_PonteMadeira_V",
            "Tile_PontePedra", "Tile_PontePedra_H", "Tile_PontePedra_V",
            "FX_OndaAgua_0", "FX_OndaAgua_1", "FX_OndaAgua_2", "FX_OndaAgua_3",
            "FX_RespingoAgua_0", "FX_RespingoAgua_1", "FX_RespingoAgua_2",
            "FX_PeixeSalto",
            "FX_BolhaLava_0", "FX_BolhaLava_1", "FX_BolhaLava_2", "FX_BolhaLava_3",
            "FX_RespingoLava"
        };

        AssetDatabase.StartAssetEditing();
        try
        {
            for (int i = 0; i < terrenos32.Length; i++)
            {
                string p = $"{PastaPixelArt}/{terrenos32[i]}.png";
                if (File.Exists(p)) ConfigurarImporter(p, 32f, Vector4.zero);
            }

            if (Directory.Exists(PastaFluidos32))
            {
                foreach (string f in Directory.GetFiles(PastaFluidos32, "*.png"))
                {
                    ConfigurarImporter(f.Replace("\\", "/"), 32f, Vector4.zero);
                }
            }

            if (Directory.Exists(PastaMargens32))
            {
                foreach (string f in Directory.GetFiles(PastaMargens32, "*.png"))
                {
                    ConfigurarImporter(f.Replace("\\", "/"), 32f, Vector4.zero);
                }
            }
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
        }
    }

    // =========================================================================
    // 1. FLUIDOS TOROIDAIS 2x2 (64x64 -> 4 quadrantes 32x32 x 6 frames sem emenda)
    // =========================================================================
    private static void GerarFluidosToroidais2x2(bool sobrescrever)
    {
        // Ilha 1 — Primavera: turquesa vibrante com cáusticas celulares delicadas
        GerarAguaToroidal6Frames("Tile_Agua_Primavera", "Tile_Agua", 101,
            new Color32(28, 138, 194, 255),
            new Color32(42, 162, 214, 255),
            new Color32(72, 192, 236, 255),
            new Color32(164, 234, 252, 255),
            new Color32(236, 252, 255, 255),
            sobrescrever);

        // Ilha 2 — Verão: azul-caribe cristalino estilo water-tiles.png
        GerarAguaToroidal6Frames("Tile_Agua_Verao", "Tile_Agua_Verao", 202,
            new Color32(34, 158, 206, 255),
            new Color32(52, 184, 224, 255),
            new Color32(94, 214, 244, 255),
            new Color32(186, 244, 255, 255),
            new Color32(246, 254, 255, 255),
            sobrescrever);

        // Ilha 3 — Outono: azul-petróleo crepuscular suave
        GerarAguaToroidal6Frames("Tile_Agua_Outono", "Tile_Agua_Outono", 303,
            new Color32(44, 120, 148, 255),
            new Color32(60, 144, 170, 255),
            new Color32(92, 176, 198, 255),
            new Color32(162, 218, 232, 255),
            new Color32(220, 244, 248, 255),
            sobrescrever);

        // Ilha 4 — Inverno: azul-glacial cristalino
        GerarAguaToroidal6Frames("Tile_Agua_Inverno", "Tile_Agua_Inverno", 404,
            new Color32(38, 102, 156, 255),
            new Color32(56, 128, 184, 255),
            new Color32(98, 168, 218, 255),
            new Color32(178, 222, 252, 255),
            new Color32(236, 248, 255, 255),
            sobrescrever);

        // Ilha 5 — Vulcânica: lava celular Worley/Voronoi inspirada em q4b757.png
        GerarLavaToroidal6Frames("Tile_Lava_Vulcanica", "Tile_Lava_Vulcanica", 505, sobrescrever);
    }

    private static void GerarLavaToroidal6Frames(string prefixo, string fallbackRaiz, int seed, bool sobrescrever)
    {
        const int dom = 64;
        const int celulas = 6; // 6x6 = 36 bolsas orgânicas no patch 64x64 (~9 por tile 32x32, igual q4b757.png!)
        const int frames = 6;

        // Paleta direta da referência q4b757.png
        Color32 magmaProfundo = new Color32(196, 40, 0, 255);    // #C42800
        Color32 magmaBase = new Color32(232, 76, 0, 255);        // #E84C00
        Color32 magmaQuente = new Color32(255, 122, 0, 255);     // #FF7A00
        Color32 veioOuro = new Color32(255, 210, 63, 255);       // #FFD23F
        Color32 veioBranco = new Color32(255, 245, 158, 255);    // #FFF59E

        Vector2[] ptsBase;
        float[] fasesSeed;
        float[] raiosOrbita;
        GerarPontosWorleyToroidais(seed, celulas, dom, 0.36f, 1.55f, out ptsBase, out fasesSeed, out raiosOrbita);

        for (int f = 0; f < frames; f++)
        {
            float angFrame = (f / (float)frames) * Mathf.PI * 2f;
            Vector2[] pts = CalcularPontosNoFrame(ptsBase, fasesSeed, raiosOrbita, angFrame, dom);
            Color32[] img = new Color32[dom * dom];

            for (int y = 0; y < dom; y++)
            {
                for (int x = 0; x < dom; x++)
                {
                    // Pequena distorção periódica para quebrar retas perfeitas de Voronoi
                    float u = (x / (float)dom) * Mathf.PI * 2f;
                    float v = (y / (float)dom) * Mathf.PI * 2f;
                    float wx = x + Mathf.Sin(v * 2f + angFrame) * 0.85f + Mathf.Cos(u * 3f - v * 2f) * 0.45f;
                    float wy = y + Mathf.Cos(u * 2f - angFrame) * 0.85f + Mathf.Sin(v * 3f + u * 2f) * 0.45f;

                    AvaliarWorleyToroidal(wx, wy, pts, dom, out float f1, out float f2);
                    float borda = f2 - f1; // pequeno nas arestas da rede incandescente!
                    float pulso = 0.08f * Mathf.Sin(u * 2f + v * 2f + angFrame);
                    float d = borda + pulso;

                    // Textura pixel art orgânica sutil dentro de cada bolsa de magma
                    int hash = Hash2D(x, y, seed + f * 31);
                    float jitter = ((hash & 7) - 3.5f) * 0.055f;

                    Color32 cor;
                    if (d < 0.72f)
                    {
                        cor = (d < 0.36f || (hash & 15) == 0) ? veioBranco : veioOuro;
                    }
                    else if (d < 1.55f)
                    {
                        cor = (d + jitter < 1.12f) ? veioOuro : magmaQuente;
                    }
                    else if (d < 3.05f)
                    {
                        cor = (d + jitter < 2.25f) ? magmaQuente : magmaBase;
                    }
                    else
                    {
                        cor = (f1 < 3.4f && (hash & 3) != 0) ? magmaProfundo : magmaBase;
                    }

                    img[y * dom + x] = cor;
                }
            }

            SalvarQuadrantes64(prefixo, fallbackRaiz, f, img, sobrescrever);
        }
    }

    private static void GerarAguaToroidal6Frames(
        string prefixo,
        string fallbackRaiz,
        int seed,
        Color32 fundo,
        Color32 baseAzul,
        Color32 claro,
        Color32 caustica,
        Color32 brilho,
        bool sobrescrever)
    {
        const int dom = 64;
        const int celulas = 5; // 5x5 = 25 células aquáticas suaves no patch 64x64 (~6 por tile 32x32)
        const int frames = 6;

        Vector2[] ptsBase;
        float[] fasesSeed;
        float[] raiosOrbita;
        GerarPontosWorleyToroidais(seed, celulas, dom, 0.34f, 1.85f, out ptsBase, out fasesSeed, out raiosOrbita);

        for (int f = 0; f < frames; f++)
        {
            float angFrame = (f / (float)frames) * Mathf.PI * 2f;
            Vector2[] pts = CalcularPontosNoFrame(ptsBase, fasesSeed, raiosOrbita, angFrame, dom);
            Color32[] img = new Color32[dom * dom];

            for (int y = 0; y < dom; y++)
            {
                for (int x = 0; x < dom; x++)
                {
                    float u = (x / (float)dom) * Mathf.PI * 2f;
                    float v = (y / (float)dom) * Mathf.PI * 2f;

                    // Ondulação aquática suave periódica (efeito de refração subaquática)
                    float wx = x + Mathf.Sin(v * 2f + angFrame) * 1.15f;
                    float wy = y + Mathf.Cos(u * 2f + angFrame) * 0.95f;

                    AvaliarWorleyToroidal(wx, wy, pts, dom, out float f1, out float f2);
                    float borda = f2 - f1;
                    float ondaSuave = Mathf.Sin(u * 2f - v + angFrame) * 0.5f + Mathf.Cos(v * 2f + u - angFrame) * 0.5f;
                    int hash = Hash2D(x, y, seed);

                    // Rede delicada de cáusticas (fina e limpa, deixando a água azul vibrante legível)
                    Color32 cor;
                    if (borda < 0.58f && ondaSuave > 0.25f)
                    {
                        cor = (borda < 0.26f && ondaSuave > 0.62f) ? brilho : caustica;
                    }
                    else if (borda < 1.15f)
                    {
                        cor = (borda < 0.72f || ondaSuave > 0.35f) ? claro : baseAzul;
                    }
                    else if (f1 < 3.6f && ondaSuave < -0.15f)
                    {
                        cor = fundo;
                    }
                    else
                    {
                        // Sutil brilho arredondado no corpo da célula
                        cor = (ondaSuave > 0.68f && (hash & 7) == 0) ? claro : baseAzul;
                    }

                    img[y * dom + x] = cor;
                }
            }

            SalvarQuadrantes64(prefixo, fallbackRaiz, f, img, sobrescrever);
        }
    }

    private static void GerarPontosWorleyToroidais(
        int seed, int grade, int dom, float jitterFrac, float raioOrbita,
        out Vector2[] ptsBase, out float[] fases, out float[] raios)
    {
        var rng = new System.Random(seed);
        int total = grade * grade;
        ptsBase = new Vector2[total];
        fases = new float[total];
        raios = new float[total];
        float passo = dom / (float)grade;

        int idx = 0;
        for (int gy = 0; gy < grade; gy++)
        {
            for (int gx = 0; gx < grade; gx++)
            {
                float px = (gx + 0.5f + ((float)rng.NextDouble() * 2f - 1f) * jitterFrac) * passo;
                float py = (gy + 0.5f + ((float)rng.NextDouble() * 2f - 1f) * jitterFrac) * passo;
                ptsBase[idx] = new Vector2(Repetir(px, dom), Repetir(py, dom));
                fases[idx] = (float)rng.NextDouble() * Mathf.PI * 2f;
                raios[idx] = raioOrbita * (0.65f + (float)rng.NextDouble() * 0.65f);
                idx++;
            }
        }
    }

    private static Vector2[] CalcularPontosNoFrame(Vector2[] ptsBase, float[] fases, float[] raios, float angFrame, int dom)
    {
        Vector2[] res = new Vector2[ptsBase.Length];
        for (int i = 0; i < ptsBase.Length; i++)
        {
            float a = angFrame + fases[i];
            float rx = ptsBase[i].x + Mathf.Cos(a) * raios[i];
            float ry = ptsBase[i].y + Mathf.Sin(a) * raios[i];
            res[i] = new Vector2(Repetir(rx, dom), Repetir(ry, dom));
        }
        return res;
    }

    private static void AvaliarWorleyToroidal(float px, float py, Vector2[] pts, int dom, out float f1, out float f2)
    {
        f1 = 9999f;
        f2 = 9999f;
        float half = dom * 0.5f;

        for (int i = 0; i < pts.Length; i++)
        {
            float dx = Mathf.Abs(px - pts[i].x);
            if (dx > half) dx = dom - dx;
            float dy = Mathf.Abs(py - pts[i].y);
            if (dy > half) dy = dom - dy;

            float d2 = dx * dx + dy * dy;
            if (d2 < f1)
            {
                f2 = f1;
                f1 = d2;
            }
            else if (d2 < f2)
            {
                f2 = d2;
            }
        }

        f1 = Mathf.Sqrt(f1);
        f2 = Mathf.Sqrt(f2);
    }

    private static void SalvarQuadrantes64(string prefixo, string fallbackRaiz, int frame, Color32[] img64, bool sobrescrever)
    {
        const int dom = 64;
        const int tile = 32;

        for (int qy = 0; qy < 2; qy++)
        {
            for (int qx = 0; qx < 2; qx++)
            {
                Texture2D tex = CriarTexturaLimpa(tile, tile);
                Color32[] sub = new Color32[tile * tile];
                int ox = qx * tile;
                int oy = qy * tile;

                for (int y = 0; y < tile; y++)
                {
                    for (int x = 0; x < tile; x++)
                    {
                        sub[y * tile + x] = img64[(oy + y) * dom + (ox + x)];
                    }
                }
                tex.SetPixels32(sub);

                string caminho = $"{PastaFluidos32}/{prefixo}_Q{qx}{qy}_{frame}.png";
                if (frame == 0 && qx == 0 && qy == 0 && !string.IsNullOrEmpty(fallbackRaiz))
                {
                    Texture2D copia = CriarTexturaLimpa(tile, tile);
                    copia.SetPixels32(sub);
                    SalvarTextura($"{PastaPixelArt}/{fallbackRaiz}.png", copia, sobrescrever);
                }
                SalvarTextura(caminho, tex, sobrescrever);
            }
        }
    }

    // =========================================================================
    // 2. MARGENS / COSTAS 32x32 (46 máscaras canônicas blob para Água e Lava)
    // =========================================================================
    private static void GerarMargensBlob32(bool sobrescrever)
    {
        byte[] mascaras = TileMargemFluido.ObterMascarasValidas();
        for (int i = 0; i < mascaras.Length; i++)
        {
            byte m = mascaras[i];
            GerarSpriteMargemAgua32(m, sobrescrever);
            GerarSpriteMargemLava32(m, sobrescrever);
        }
    }

    private static float DistanciaMargemTerra(int x, int y, byte mask)
    {
        // Distância em pixels (0..32) do pixel (x,y) até a borda de terra mais próxima
        float d = 99f;

        if ((mask & TileMargemFluido.MaskN) != 0) d = Mathf.Min(d, 31 - y);
        if ((mask & TileMargemFluido.MaskS) != 0) d = Mathf.Min(d, y);
        if ((mask & TileMargemFluido.MaskE) != 0) d = Mathf.Min(d, 31 - x);
        if ((mask & TileMargemFluido.MaskW) != 0) d = Mathf.Min(d, x);

        // Cantos convexos externos (arredondados com distância euclidiana ao vértice da terra)
        if ((mask & TileMargemFluido.MaskNE) != 0) d = Mathf.Min(d, Vector2.Distance(new Vector2(x, y), new Vector2(31.5f, 31.5f)));
        if ((mask & TileMargemFluido.MaskSE) != 0) d = Mathf.Min(d, Vector2.Distance(new Vector2(x, y), new Vector2(31.5f, -0.5f)));
        if ((mask & TileMargemFluido.MaskSW) != 0) d = Mathf.Min(d, Vector2.Distance(new Vector2(x, y), new Vector2(-0.5f, -0.5f)));
        if ((mask & TileMargemFluido.MaskNW) != 0) d = Mathf.Min(d, Vector2.Distance(new Vector2(x, y), new Vector2(-0.5f, 31.5f)));

        return d;
    }

    private static void GerarSpriteMargemAgua32(byte mask, bool sobrescrever)
    {
        Texture2D tex = CriarTexturaLimpa(32, 32);

        // Estilo nítido da referência water-tiles.png (direita):
        // Contorno escuro fino na junção + linha branca nítida de espuma + suave halo ciano interno
        Color32 sombraCosta = new Color32(18, 86, 128, 175);
        Color32 espumaBranca = new Color32(255, 255, 255, 245);
        Color32 espumaClara = new Color32(204, 246, 255, 200);
        Color32 brilhoAgua = new Color32(154, 232, 252, 95);

        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                float d = DistanciaMargemTerra(x, y, mask);
                if (d > 5.8f) continue;

                // Pequena ondulação orgânica ao longo da margem (sem quebrar continuidade nas pontas!)
                int coordLinha = ((x == 0 || x == 31) ? y : x);
                float onda = (((x + y) % 9 == 0) ? 0.35f : 0f);

                if (d <= 0.85f)
                {
                    SetPx(tex, x, y, sombraCosta);
                }
                else if (d <= 2.15f)
                {
                    // Linha principal de espuma branca nítida (estilo water-tiles.png)
                    bool pausaSutil = (d > 1.75f && ((coordLinha + 3) % 11 == 0));
                    SetPx(tex, x, y, pausaSutil ? espumaClara : espumaBranca);
                }
                else if (d <= 3.35f + onda)
                {
                    SetPx(tex, x, y, espumaClara);
                }
                else if (d <= 4.75f)
                {
                    if ((x + y) % 2 == 0 || d <= 4.0f)
                    {
                        SetPx(tex, x, y, brilhoAgua);
                    }
                }
            }
        }

        // Pontinhos charmosos de brilho nos cantos côncavos (igual water-tiles.png!)
        void DesenharPontinhoCanto(int cx, int cy)
        {
            SetPx(tex, cx, cy, espumaBranca);
            SetPx(tex, cx + 1, cy, espumaClara);
        }
        if ((mask & TileMargemFluido.MaskN) != 0 && (mask & TileMargemFluido.MaskW) != 0) DesenharPontinhoCanto(4, 27);
        if ((mask & TileMargemFluido.MaskN) != 0 && (mask & TileMargemFluido.MaskE) != 0) DesenharPontinhoCanto(26, 27);
        if ((mask & TileMargemFluido.MaskS) != 0 && (mask & TileMargemFluido.MaskW) != 0) DesenharPontinhoCanto(4, 4);
        if ((mask & TileMargemFluido.MaskS) != 0 && (mask & TileMargemFluido.MaskE) != 0) DesenharPontinhoCanto(26, 4);

        SalvarTextura($"{PastaMargens32}/Margem_Agua_M{mask:D3}.png", tex, sobrescrever);
    }

    private static void GerarSpriteMargemLava32(byte mask, bool sobrescrever)
    {
        Texture2D tex = CriarTexturaLimpa(32, 32);

        // Estilo direto da referência q4b757.png:
        // Lábio de basalto escuro irregular + filete incandescente amarelo-claro/ouro + halo laranja
        Color32 basaltoBorda = new Color32(42, 27, 36, 245);
        Color32 crostaQuente = new Color32(118, 40, 22, 235);
        Color32 brilhoBranco = new Color32(255, 248, 178, 250);
        Color32 brilhoOuro = new Color32(255, 212, 64, 235);
        Color32 haloLaranja = new Color32(255, 132, 20, 155);
        Color32 haloSuave = new Color32(232, 76, 0, 75);

        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                float d = DistanciaMargemTerra(x, y, mask);
                if (d > 6.8f) continue;

                int h = Hash2D(x, y, 913);
                float recorte = ((h & 3) == 0) ? 0.55f : 0f;

                if (d <= 0.95f + recorte * 0.6f)
                {
                    SetPx(tex, x, y, (h & 7) == 0 ? crostaQuente : basaltoBorda);
                }
                else if (d <= 2.35f + recorte * 0.5f)
                {
                    SetPx(tex, x, y, (d <= 1.75f || (h & 3) == 0) ? brilhoBranco : brilhoOuro);
                }
                else if (d <= 3.75f + recorte * 0.4f)
                {
                    SetPx(tex, x, y, (h & 1) == 0 ? brilhoOuro : haloLaranja);
                }
                else if (d <= 5.2f)
                {
                    SetPx(tex, x, y, haloLaranja);
                }
                else if (d <= 6.3f && (x + y) % 2 == 0)
                {
                    SetPx(tex, x, y, haloSuave);
                }
            }
        }

        SalvarTextura($"{PastaMargens32}/Margem_Lava_M{mask:D3}.png", tex, sobrescrever);
    }

    // =========================================================================
    // 3. TILES DE CHÃO, PENHASCO (BORDA) E PONTES EM 32x32 (PPU = 32)
    // =========================================================================
    private static void GerarTerrenosEPontes32(bool sobrescrever)
    {
        // --- PRIMAVERA ---
        GerarGrama32("Tile_Grama.png", 11,
            new Color32(102, 194, 84, 255), new Color32(128, 214, 100, 255),
            new Color32(82, 168, 66, 255), new Color32(148, 226, 118, 255), false, sobrescrever);
        GerarGrama32("Tile_GramaFlor.png", 12,
            new Color32(102, 194, 84, 255), new Color32(128, 214, 100, 255),
            new Color32(82, 168, 66, 255), new Color32(148, 226, 118, 255), true, sobrescrever);
        GerarCaminho32("Tile_Caminho.png", 13,
            new Color32(216, 182, 122, 255), new Color32(236, 206, 148, 255),
            new Color32(190, 152, 96, 255), new Color32(166, 136, 98, 255), sobrescrever);
        GerarBordaPenhasco32("Tile_BordaTerra.png", 14,
            new Color32(92, 182, 74, 255), new Color32(174, 126, 76, 255),
            new Color32(138, 92, 54, 255), new Color32(102, 64, 36, 255),
            new Color32(70, 42, 24, 255), false, sobrescrever);

        // --- VERÃO ---
        GerarAreiaOndulada32("Tile_Areia_Verao.png", 21, sobrescrever);
        GerarGrama32("Tile_Grama_Verao.png", 22,
            new Color32(78, 168, 52, 255), new Color32(104, 194, 68, 255),
            new Color32(60, 142, 42, 255), new Color32(134, 218, 86, 255), false, sobrescrever);
        GerarCaminho32("Tile_Caminho_Verao.png", 23,
            new Color32(228, 198, 138, 255), new Color32(246, 224, 174, 255),
            new Color32(204, 170, 108, 255), new Color32(182, 146, 92, 255), sobrescrever);
        GerarBordaPenhasco32("Tile_Borda_Verao.png", 24,
            new Color32(226, 186, 104, 255), new Color32(196, 144, 72, 255),
            new Color32(158, 106, 48, 255), new Color32(124, 78, 34, 255),
            new Color32(88, 54, 24, 255), false, sobrescrever);

        // --- OUTONO ---
        GerarGrama32("Tile_Grama_Outono.png", 31,
            new Color32(198, 136, 54, 255), new Color32(220, 160, 72, 255),
            new Color32(170, 112, 42, 255), new Color32(238, 186, 92, 255), false, sobrescrever);
        GerarFolhasOutono32("Tile_Folhas_Outono.png", 32, sobrescrever);
        GerarCaminho32("Tile_Caminho_Outono.png", 33,
            new Color32(184, 138, 86, 255), new Color32(210, 164, 110, 255),
            new Color32(154, 110, 64, 255), new Color32(128, 92, 58, 255), sobrescrever);
        GerarBordaPenhasco32("Tile_Borda_Outono.png", 34,
            new Color32(186, 126, 52, 255), new Color32(156, 100, 46, 255),
            new Color32(126, 76, 36, 255), new Color32(96, 58, 28, 255),
            new Color32(68, 40, 20, 255), false, sobrescrever);

        // --- INVERNO ---
        GerarNeve32("Tile_Neve_Inverno.png", 41, sobrescrever);
        GerarGelo32("Tile_Gelo_Inverno.png", 42, false, sobrescrever);
        GerarGelo32("Tile_GeloEscorregadio.png", 43, true, sobrescrever);
        GerarCaminho32("Tile_Caminho_Inverno.png", 44,
            new Color32(198, 216, 236, 255), new Color32(224, 238, 252, 255),
            new Color32(168, 190, 216, 255), new Color32(142, 166, 194, 255), sobrescrever);
        GerarBordaPenhasco32("Tile_Borda_Inverno.png", 45,
            new Color32(230, 242, 255, 255), new Color32(146, 174, 206, 255),
            new Color32(106, 134, 168, 255), new Color32(78, 104, 138, 255),
            new Color32(54, 74, 104, 255), false, sobrescrever);

        // --- VULCÂNICA (inspirada em q4b757.png, com ótima legibilidade para Player/Boss) ---
        GerarBasaltoVulcanico32("Tile_Basalto_Vulcanica.png", 51, false, sobrescrever);
        GerarBasaltoVulcanico32("Tile_Cinza_Vulcanica.png", 52, true, sobrescrever);
        GerarCaminhoVulcanico32("Tile_Caminho_Vulcanica.png", 53, sobrescrever);
        GerarBordaPenhasco32("Tile_Borda_Vulcanica.png", 54,
            new Color32(74, 62, 78, 255), new Color32(62, 50, 66, 255),
            new Color32(48, 38, 52, 255), new Color32(36, 26, 38, 255),
            new Color32(198, 72, 18, 255), true, sobrescrever);

        // --- PONTES 32x32 (sem mixels!) ---
        GerarPonteMadeira32("Tile_PonteMadeira.png", true, sobrescrever);
        GerarPonteMadeira32("Tile_PonteMadeira_H.png", true, sobrescrever);
        GerarPonteMadeira32("Tile_PonteMadeira_V.png", false, sobrescrever);
        GerarPontePedra32("Tile_PontePedra.png", true, sobrescrever);
        GerarPontePedra32("Tile_PontePedra_H.png", true, sobrescrever);
        GerarPontePedra32("Tile_PontePedra_V.png", false, sobrescrever);
    }

    private static void GerarGrama32(
        string nome, int seed,
        Color32 baseC, Color32 claro, Color32 escuro, Color32 brilho,
        bool comFloresEPetalas, bool sobrescrever)
    {
        Texture2D tex = CriarTexturaLimpa(32, 32);
        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                int h = Hash2D(x, y, seed);
                Color32 c = baseC;
                if ((h & 15) == 0) c = escuro;
                else if ((h & 31) == 1) c = claro;
                tex.SetPixel(x, y, c);
            }
        }

        // Tufinhos orgânicos de grama (3-4px) bem distribuídos sem grade
        int[,] tufos =
        {
            {4, 5}, {14, 3}, {25, 6}, {9, 13}, {20, 11}, {29, 15},
            {3, 21}, {13, 20}, {23, 23}, {7, 28}, {18, 27}, {28, 29}
        };
        for (int i = 0; i < tufos.GetLength(0); i++)
        {
            int tx = tufos[i, 0];
            int ty = tufos[i, 1];
            SetPxWrap(tex, tx, ty, escuro);
            SetPxWrap(tex, tx + 1, ty, escuro);
            SetPxWrap(tex, tx, ty + 1, claro);
            SetPxWrap(tex, tx + 1, ty + 1, (i % 3 == 0) ? brilho : claro);
            if (i % 2 == 0) SetPxWrap(tex, tx - 1, ty + 1, claro);
        }

        if (comFloresEPetalas)
        {
            Color32 rosaSakura = new Color32(252, 166, 206, 255);
            Color32 rosaClaro = new Color32(255, 224, 240, 255);
            Color32 brancoFlor = new Color32(255, 250, 236, 255);
            Color32 mioloOuro = new Color32(252, 214, 68, 255);

            DesenharFlorzinha(tex, 7, 8, brancoFlor, mioloOuro);
            DesenharFlorzinha(tex, 21, 18, rosaSakura, rosaClaro);
            DesenharFlorzinha(tex, 12, 26, brancoFlor, mioloOuro);
            // Pétalas caídas sutis
            SetPxWrap(tex, 26, 9, rosaSakura);
            SetPxWrap(tex, 27, 9, rosaClaro);
            SetPxWrap(tex, 4, 17, rosaClaro);
        }

        SalvarTextura($"{PastaPixelArt}/{nome}", tex, sobrescrever);
    }

    private static void DesenharFlorzinha(Texture2D tex, int cx, int cy, Color32 petala, Color32 miolo)
    {
        SetPxWrap(tex, cx, cy, miolo);
        SetPxWrap(tex, cx - 1, cy, petala);
        SetPxWrap(tex, cx + 1, cy, petala);
        SetPxWrap(tex, cx, cy - 1, petala);
        SetPxWrap(tex, cx, cy + 1, petala);
    }

    private static void GerarAreiaOndulada32(string nome, int seed, bool sobrescrever)
    {
        // Inspirado diretamente na areia do water-tiles.png:
        // Ondulações delicadas em arco/crescente com highlight superior e sombra suave inferior
        Texture2D tex = CriarTexturaLimpa(32, 32);
        Color32 baseAreia = new Color32(228, 198, 134, 255);
        Color32 luzAreia = new Color32(246, 222, 162, 255);
        Color32 sombraAreia = new Color32(204, 168, 102, 255);
        Color32 graoEscuro = new Color32(188, 152, 90, 255);

        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                int h = Hash2D(x, y, seed);
                Color32 c = baseAreia;
                if ((h & 31) == 0) c = graoEscuro;
                else if ((h & 31) == 1) c = luzAreia;
                tex.SetPixel(x, y, c);
            }
        }

        // Padrão escalonado de ondinhas de areia em crescente (estilo water-tiles.png)
        int[,] ondas =
        {
            {2, 3}, {14, 2}, {25, 4},
            {8, 10}, {20, 11}, {30, 9},
            {3, 18}, {15, 19}, {26, 17},
            {9, 26}, {21, 27}, {31, 25}
        };
        for (int i = 0; i < ondas.GetLength(0); i++)
        {
            int ox = ondas[i, 0];
            int oy = ondas[i, 1];
            // Arco suave de 7px de largura
            SetPxWrap(tex, ox, oy + 1, luzAreia);
            SetPxWrap(tex, ox + 1, oy + 2, luzAreia);
            SetPxWrap(tex, ox + 2, oy + 2, luzAreia);
            SetPxWrap(tex, ox + 3, oy + 2, luzAreia);
            SetPxWrap(tex, ox + 4, oy + 1, luzAreia);

            SetPxWrap(tex, ox + 1, oy + 1, sombraAreia);
            SetPxWrap(tex, ox + 2, oy + 1, sombraAreia);
            SetPxWrap(tex, ox + 3, oy + 1, sombraAreia);
            SetPxWrap(tex, ox + 2, oy, sombraAreia);
        }

        SalvarTextura($"{PastaPixelArt}/{nome}", tex, sobrescrever);
    }

    private static void GerarFolhasOutono32(string nome, int seed, bool sobrescrever)
    {
        Texture2D tex = CriarTexturaLimpa(32, 32);
        Color32 baseC = new Color32(196, 134, 54, 255);
        Color32 escuro = new Color32(168, 108, 42, 255);
        Color32 laranja = new Color32(228, 106, 38, 255);
        Color32 vermelho = new Color32(196, 62, 34, 255);
        Color32 dourado = new Color32(246, 192, 66, 255);

        for (int y = 0; y < 32; y++)
            for (int x = 0; x < 32; x++)
                tex.SetPixel(x, y, (Hash2D(x, y, seed) & 7) == 0 ? escuro : baseC);

        int[,] folhas =
        {
            {4, 5, 0}, {14, 4, 1}, {24, 7, 2}, {9, 14, 2}, {19, 13, 0},
            {28, 16, 1}, {5, 22, 1}, {15, 23, 0}, {25, 25, 2}, {11, 29, 0}
        };
        for (int i = 0; i < folhas.GetLength(0); i++)
        {
            int fx = folhas[i, 0];
            int fy = folhas[i, 1];
            Color32 c = folhas[i, 2] == 0 ? laranja : (folhas[i, 2] == 1 ? vermelho : dourado);
            SetPxWrap(tex, fx, fy, escuro);
            SetPxWrap(tex, fx, fy + 1, c);
            SetPxWrap(tex, fx + 1, fy + 1, c);
            SetPxWrap(tex, fx + 1, fy + 2, dourado);
        }

        SalvarTextura($"{PastaPixelArt}/{nome}", tex, sobrescrever);
    }

    private static void GerarNeve32(string nome, int seed, bool sobrescrever)
    {
        Texture2D tex = CriarTexturaLimpa(32, 32);
        Color32 neveBase = new Color32(236, 246, 255, 255);
        Color32 neveSombra = new Color32(208, 226, 246, 255);
        Color32 neveFunda = new Color32(188, 212, 238, 255);
        Color32 brilho = new Color32(255, 255, 255, 255);

        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                int h = Hash2D(x, y, seed);
                Color32 c = neveBase;
                if ((h & 31) == 0) c = brilho;
                else if ((h & 15) == 1) c = neveSombra;
                tex.SetPixel(x, y, c);
            }
        }

        // Ondas suaves de neve soprada pelo vento
        int[,] dunas = { {3, 6}, {18, 4}, {10, 15}, {25, 16}, {5, 25}, {20, 26} };
        for (int i = 0; i < dunas.GetLength(0); i++)
        {
            int dx = dunas[i, 0];
            int dy = dunas[i, 1];
            for (int k = 0; k < 7; k++)
            {
                int oy = (k >= 2 && k <= 4) ? 1 : 0;
                SetPxWrap(tex, dx + k, dy + oy + 1, brilho);
                SetPxWrap(tex, dx + k, dy + oy, (k >= 2 && k <= 4) ? neveFunda : neveSombra);
            }
        }

        SalvarTextura($"{PastaPixelArt}/{nome}", tex, sobrescrever);
    }

    private static void GerarGelo32(string nome, int seed, bool escorregadio, bool sobrescrever)
    {
        Texture2D tex = CriarTexturaLimpa(32, 32);
        Color32 baseGelo = escorregadio ? new Color32(138, 212, 248, 255) : new Color32(168, 220, 248, 255);
        Color32 sombra = escorregadio ? new Color32(102, 184, 234, 255) : new Color32(136, 198, 236, 255);
        Color32 brilho = new Color32(236, 250, 255, 255);
        Color32 branco = new Color32(255, 255, 255, 255);

        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                int h = Hash2D(x, y, seed);
                Color32 c = ((h & 15) == 0) ? sombra : baseGelo;
                if (escorregadio)
                {
                    int diag = (x + y) & 15;
                    if (diag == 3 || diag == 4) c = brilho;
                    else if (diag == 11) c = sombra;
                }
                tex.SetPixel(x, y, c);
            }
        }

        // Reflexos cristalinos diagonais
        int[,] reflexos = { {5, 7}, {19, 12}, {8, 23}, {23, 25} };
        for (int i = 0; i < reflexos.GetLength(0); i++)
        {
            int rx = reflexos[i, 0];
            int ry = reflexos[i, 1];
            for (int k = 0; k < 4; k++)
            {
                SetPxWrap(tex, rx + k, ry + k, k == 1 ? branco : brilho);
                SetPxWrap(tex, rx + k + 1, ry + k, sombra);
            }
        }

        SalvarTextura($"{PastaPixelArt}/{nome}", tex, sobrescrever);
    }

    private static void GerarBasaltoVulcanico32(string nome, int seed, bool comRachadurasMagma, bool sobrescrever)
    {
        // Inspirado no chão de basalto escuro rachado + pedrinhas de q4b757.png,
        // calibrado para boa legibilidade sob Global Light 2D (0.78)
        Texture2D tex = CriarTexturaLimpa(32, 32);
        Color32 basaltoBase = new Color32(74, 64, 80, 255);
        Color32 basaltoClaro = new Color32(92, 80, 98, 255);
        Color32 basaltoSombra = new Color32(56, 48, 62, 255);
        Color32 rachadura = new Color32(38, 30, 44, 255);
        Color32 brasaQuente = new Color32(232, 86, 18, 255);
        Color32 brasaOuro = new Color32(255, 198, 62, 255);

        // Microtextura de placas de basalto usando Worley periódico 32x32
        Vector2[] pts;
        float[] fases, raios;
        GerarPontosWorleyToroidais(seed, 3, 32, 0.35f, 0f, out pts, out fases, out raios);

        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                AvaliarWorleyToroidal(x, y, pts, 32, out float f1, out float f2);
                float borda = f2 - f1;
                int h = Hash2D(x, y, seed);

                Color32 c = basaltoBase;
                if (borda < 0.72f)
                {
                    if (comRachadurasMagma && borda < 0.42f && ((x * 3 + y * 5) % 13 < 4))
                    {
                        c = (borda < 0.22f) ? brasaOuro : brasaQuente;
                    }
                    else
                    {
                        c = rachadura;
                    }
                }
                else if (borda < 1.35f && (h & 3) == 0)
                {
                    c = basaltoSombra;
                }
                else if ((h & 15) == 0)
                {
                    c = basaltoClaro;
                }
                else if ((h & 15) == 1)
                {
                    c = basaltoSombra;
                }
                tex.SetPixel(x, y, c);
            }
        }

        // Pedrinhas vulcânicas soltas (igual os pequenos seixos do chão em q4b757.png)
        int[,] pedrinhas = { {5, 6}, {22, 10}, {12, 20}, {26, 25}, {7, 27} };
        for (int i = 0; i < pedrinhas.GetLength(0); i++)
        {
            int px = pedrinhas[i, 0];
            int py = pedrinhas[i, 1];
            SetPxWrap(tex, px, py, rachadura);
            SetPxWrap(tex, px + 1, py, rachadura);
            SetPxWrap(tex, px + 2, py, rachadura);
            SetPxWrap(tex, px, py + 1, basaltoClaro);
            SetPxWrap(tex, px + 1, py + 1, basaltoClaro);
            SetPxWrap(tex, px + 2, py + 1, basaltoSombra);
        }

        SalvarTextura($"{PastaPixelArt}/{nome}", tex, sobrescrever);
    }

    private static void GerarCaminhoVulcanico32(string nome, int seed, bool sobrescrever)
    {
        Texture2D tex = CriarTexturaLimpa(32, 32);
        Color32 baseP = new Color32(106, 96, 114, 255);
        Color32 luz = new Color32(128, 118, 138, 255);
        Color32 sombra = new Color32(82, 74, 90, 255);
        Color32 junta = new Color32(58, 50, 66, 255);

        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                int h = Hash2D(x, y, seed);
                Color32 c = baseP;
                if ((h & 15) == 0) c = luz;
                else if ((h & 15) == 1) c = sombra;

                // Lajotas de pedra vulcânica sutis
                bool linhaH = (y == 0 || y == 16);
                int xOff = y < 16 ? 0 : 8;
                bool linhaV = ((x + xOff) % 16 == 0);
                if (linhaH || linhaV) c = junta;
                else if (y == 15 || y == 31) c = luz;
                else if (y == 1 || y == 17) c = sombra;

                tex.SetPixel(x, y, c);
            }
        }
        SalvarTextura($"{PastaPixelArt}/{nome}", tex, sobrescrever);
    }

    private static void GerarCaminho32(string nome, int seed, Color32 baseC, Color32 luz, Color32 sombra, Color32 pedra, bool sobrescrever)
    {
        Texture2D tex = CriarTexturaLimpa(32, 32);
        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                int h = Hash2D(x, y, seed);
                Color32 c = baseC;
                if ((h & 15) == 0) c = luz;
                else if ((h & 15) == 1) c = sombra;
                tex.SetPixel(x, y, c);
            }
        }

        int[,] seixos = { {5, 6}, {17, 4}, {26, 11}, {10, 16}, {22, 21}, {6, 26}, {19, 28} };
        for (int i = 0; i < seixos.GetLength(0); i++)
        {
            int px = seixos[i, 0];
            int py = seixos[i, 1];
            SetPxWrap(tex, px, py, sombra);
            SetPxWrap(tex, px + 1, py, sombra);
            SetPxWrap(tex, px + 2, py, pedra);
            SetPxWrap(tex, px, py + 1, luz);
            SetPxWrap(tex, px + 1, py + 1, pedra);
        }

        SalvarTextura($"{PastaPixelArt}/{nome}", tex, sobrescrever);
    }

    private static void GerarBordaPenhasco32(
        string nome, int seed,
        Color32 topoLabio, Color32 rochaClara, Color32 rochaBase, Color32 rochaEscura, Color32 baseContato,
        bool ehVulcanica, bool sobrescrever)
    {
        Texture2D tex = CriarTexturaLimpa(32, 32);
        Color32 magmaBrilho = new Color32(255, 166, 38, 255);
        Color32 magmaForte = new Color32(232, 76, 0, 255);

        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                int h = Hash2D(x, y, seed);
                int denteTopo = (Hash2D(x, 0, seed + 7) & 3) == 0 ? 1 : 0;
                int denteEstrato = Mathf.RoundToInt(Mathf.Sin((x / 32f) * Mathf.PI * 4f) * 1.5f);

                Color32 c;
                if (y >= 28 - denteTopo)
                {
                    // Lábio superior conectando com o chão da ilha
                    c = (y == 31 || (h & 3) == 0) ? topoLabio : rochaClara;
                }
                else if (y >= 21 + denteEstrato)
                {
                    // Face superior iluminada do penhasco com fissuras verticais
                    bool fendaV = ((x + 3) % 8 == 0 && y < 27);
                    c = fendaV ? rochaEscura : ((h & 7) == 0 ? rochaBase : rochaClara);
                }
                else if (y >= 10 + denteEstrato)
                {
                    bool bloco = ((x + (y < 16 ? 4 : 0)) % 9 == 0);
                    c = bloco ? rochaEscura : ((h & 7) == 0 ? rochaClara : rochaBase);
                }
                else if (y >= 3)
                {
                    if (ehVulcanica)
                    {
                        // Reflexo quente de magma nos blocos escuros da base do penhasco (q4b757.png!)
                        bool pedraEscura = ((x + y * 2) % 7 < 3 && y >= 5);
                        if (pedraEscura) c = rochaEscura;
                        else if (y <= 5) c = ((h & 3) == 0) ? magmaBrilho : magmaForte;
                        else c = ((h & 3) == 0) ? baseContato : rochaEscura;
                    }
                    else
                    {
                        c = (h & 3) == 0 ? baseContato : rochaEscura;
                    }
                }
                else
                {
                    // Base do penhasco (linha de contato com o Tilemap_MargemFluido logo abaixo)
                    c = ehVulcanica ? ((y == 0 && (x % 3 != 0)) ? magmaBrilho : baseContato) : baseContato;
                }

                tex.SetPixel(x, y, c);
            }
        }

        SalvarTextura($"{PastaPixelArt}/{nome}", tex, sobrescrever);
    }

    private static void GerarPonteMadeira32(string nome, bool horizontal, bool sobrescrever)
    {
        Texture2D tex = CriarTexturaLimpa(32, 32);
        Color32 contorno = new Color32(58, 34, 18, 255);
        Color32 madEscura = new Color32(114, 70, 34, 255);
        Color32 madBase = new Color32(158, 104, 52, 255);
        Color32 madLuz = new Color32(196, 142, 80, 255);
        Color32 prego = new Color32(72, 78, 90, 255);

        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                int u = horizontal ? x : y; // eixo da travessia
                int v = horizontal ? y : x; // eixo da largura (corrimões em v=0..3 e v=28..31)

                Color32 c;
                if (v == 0 || v == 31) c = contorno;
                else if (v == 1 || v == 30) c = madEscura;
                else if (v == 2 || v == 29) c = madLuz;
                else if (v == 3 || v == 28) c = contorno;
                else
                {
                    int tabua = u % 8;
                    if (tabua == 0) c = contorno;
                    else if (tabua == 1) c = madLuz;
                    else if (tabua == 7) c = madEscura;
                    else c = ((Hash2D(u, v, 77) & 7) == 0) ? madEscura : madBase;

                    // Pregos nas pontas de cada tábua
                    if ((tabua == 4) && (v == 6 || v == 25)) c = prego;
                }
                tex.SetPixel(x, y, c);
            }
        }
        SalvarTextura($"{PastaPixelArt}/{nome}", tex, sobrescrever);
    }

    private static void GerarPontePedra32(string nome, bool horizontal, bool sobrescrever)
    {
        Texture2D tex = CriarTexturaLimpa(32, 32);
        Color32 contorno = new Color32(46, 42, 56, 255);
        Color32 parapeitoLuz = new Color32(192, 186, 204, 255);
        Color32 pedraBase = new Color32(142, 134, 154, 255);
        Color32 pedraSombra = new Color32(106, 98, 118, 255);
        Color32 junta = new Color32(76, 68, 88, 255);

        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                int u = horizontal ? x : y;
                int v = horizontal ? y : x;

                Color32 c;
                if (v == 0 || v == 31) c = contorno;
                else if (v == 1 || v == 30) c = parapeitoLuz;
                else if (v == 2 || v == 29) c = pedraBase;
                else if (v == 3 || v == 28) c = contorno;
                else
                {
                    bool linhaU = (u % 16 == 0);
                    int vOff = (u % 32 < 16) ? 0 : 6;
                    bool linhaV = ((v + vOff) % 12 == 0);
                    if (linhaU || linhaV) c = junta;
                    else if ((u % 16) == 1) c = parapeitoLuz;
                    else if ((Hash2D(u, v, 88) & 7) == 0) c = pedraSombra;
                    else c = pedraBase;
                }
                tex.SetPixel(x, y, c);
            }
        }
        SalvarTextura($"{PastaPixelArt}/{nome}", tex, sobrescrever);
    }

    // =========================================================================
    // 4. FX AMBIENTAIS DE ÁGUA E LAVA EM 32x32 (PPU = 32)
    // =========================================================================
    private static void GerarSpritesFXFluidos32(bool sobrescrever)
    {
        Color32 branco = new Color32(255, 255, 255, 235);
        Color32 ciano = new Color32(184, 244, 255, 180);
        Color32 cianoSuave = new Color32(142, 224, 248, 110);

        // --- FX_OndaAgua_0..3.png (32x32): crista curva nítida deslizando ---
        for (int f = 0; f < 4; f++)
        {
            Texture2D tex = CriarTexturaLimpa(32, 32);
            int meiaLarg = f == 0 ? 5 : (f == 1 ? 9 : (f == 2 ? 11 : 7));
            for (int dx = -meiaLarg; dx <= meiaLarg; dx++)
            {
                float norm = dx / (float)Mathf.Max(1, meiaLarg);
                int arcoY = Mathf.RoundToInt((1f - norm * norm) * (f == 2 ? 3.2f : 2.2f));
                int x = 16 + dx;
                int y = 14 + arcoY;

                if (f == 3 && Mathf.Abs(dx) < 3) continue; // dissipando no centro
                SetPx(tex, x, y, f == 3 ? ciano : branco);
                if (f == 1 || f == 2) SetPx(tex, x, y + 1, Mathf.Abs(dx) <= meiaLarg - 3 ? branco : ciano);
                SetPx(tex, x, y - 1, cianoSuave);
            }
            SalvarTextura($"{PastaPixelArt}/FX_OndaAgua_{f}.png", tex, sobrescrever);
        }

        // --- FX_RespingoAgua_0..2.png (32x32): anéis concêntricos de respingo ---
        float[] raiosX = { 4.5f, 8.5f, 12.0f };
        float[] raiosY = { 2.8f, 5.2f, 7.2f };
        for (int f = 0; f < 3; f++)
        {
            Texture2D tex = CriarTexturaLimpa(32, 32);
            for (int y = 0; y < 32; y++)
            {
                for (int x = 0; x < 32; x++)
                {
                    float dx = (x - 15.5f) / raiosX[f];
                    float dy = (y - 15.5f) / raiosY[f];
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    if (Mathf.Abs(r - 1f) < (f == 2 ? 0.14f : 0.22f))
                    {
                        if (f == 2 && ((x + y) % 3 == 0)) continue;
                        SetPx(tex, x, y, Mathf.Abs(r - 1f) < 0.10f ? branco : ciano);
                    }
                }
            }
            // Gotinhas subindo no frame 0 e 1
            if (f < 2)
            {
                int gy = 18 + f * 3;
                SetPx(tex, 13 - f * 2, gy, branco);
                SetPx(tex, 18 + f * 2, gy + 1, branco);
                SetPx(tex, 15, gy + 2, ciano);
            }
            SalvarTextura($"{PastaPixelArt}/FX_RespingoAgua_{f}.png", tex, sobrescrever);
        }

        // --- FX_PeixeSalto.png (32x32): peixinho pixel art detalhado (tintável por estação) ---
        {
            Texture2D tex = CriarTexturaLimpa(32, 32);
            Color32 contorno = new Color32(26, 32, 48, 255);
            Color32 brilhoPeixe = new Color32(255, 255, 255, 255);
            Color32 corpoClaro = new Color32(236, 244, 252, 255);
            Color32 corpoMedio = new Color32(198, 214, 232, 255);
            Color32 barbatana = new Color32(168, 190, 216, 255);
            Color32 olho = new Color32(20, 22, 32, 255);

            // Corpo fusiforme voltado para direita (x = 9..26, y = 11..20)
            for (int y = 10; y <= 21; y++)
            {
                for (int x = 9; x <= 26; x++)
                {
                    float nx = (x - 17.5f) / 8.5f;
                    float ny = (y - 15.5f) / (4.6f * (1f - 0.35f * Mathf.Max(0f, -nx)));
                    if (nx * nx + ny * ny <= 1f)
                    {
                        Color32 c = y >= 17 ? brilhoPeixe : (y >= 14 ? corpoClaro : corpoMedio);
                        SetPx(tex, x, y, c);
                    }
                }
            }
            // Cauda bifurcada à esquerda (x = 4..9)
            for (int k = 0; k < 5; k++)
            {
                FillRect(tex, 5 + k / 2, 16 + k, 2, 1, barbatana);
                FillRect(tex, 5 + k / 2, 15 - k, 2, 1, barbatana);
            }
            // Barbatana dorsal e peitoral
            FillRect(tex, 14, 20, 5, 2, barbatana);
            FillRect(tex, 15, 22, 3, 1, corpoMedio);
            FillRect(tex, 15, 10, 3, 2, barbatana);
            // Olho nítido
            FillRect(tex, 22, 16, 2, 2, olho);
            SetPx(tex, 22, 17, brilhoPeixe);

            AplicarContorno(tex, contorno);
            SalvarTextura($"{PastaPixelArt}/FX_PeixeSalto.png", tex, sobrescrever);
        }

        // --- FX_BolhaLava_0..3.png (32x32): bolha de magma inflando e estourando ---
        {
            Color32 bordaEsc = new Color32(142, 28, 6, 245);
            Color32 laranja = new Color32(255, 114, 16, 250);
            Color32 ouro = new Color32(255, 214, 62, 255);
            Color32 brancoQuente = new Color32(255, 250, 198, 255);

            float[] raios = { 4.2f, 7.2f, 9.6f };
            for (int f = 0; f < 3; f++)
            {
                Texture2D tex = CriarTexturaLimpa(32, 32);
                for (int y = 0; y < 32; y++)
                {
                    for (int x = 0; x < 32; x++)
                    {
                        float dx = x - 15.5f;
                        float dy = (y - 15.5f) * 1.12f;
                        float d = Mathf.Sqrt(dx * dx + dy * dy);
                        if (d > raios[f]) continue;

                        if (d > raios[f] - 1.3f) SetPx(tex, x, y, bordaEsc);
                        else if (f == 2 && d < raios[f] * 0.48f) SetPx(tex, x, y, new Color32(0, 0, 0, 0)); // começando a romper
                        else if (dx < 0 && dy > 0 && d < raios[f] * 0.62f) SetPx(tex, x, y, brancoQuente);
                        else if (d < raios[f] * 0.78f) SetPx(tex, x, y, ouro);
                        else SetPx(tex, x, y, laranja);
                    }
                }
                SalvarTextura($"{PastaPixelArt}/FX_BolhaLava_{f}.png", tex, sobrescrever);
            }

            // Frame 3: estouro em faíscas incandescentes
            Texture2D pop = CriarTexturaLimpa(32, 32);
            int[,] gotas =
            {
                {7, 16}, {24, 16}, {15, 25}, {16, 7},
                {9, 22}, {22, 22}, {10, 10}, {21, 10},
                {13, 18}, {19, 15}
            };
            for (int i = 0; i < gotas.GetLength(0); i++)
            {
                int gx = gotas[i, 0];
                int gy = gotas[i, 1];
                FillRect(pop, gx, gy, 2, 2, i % 2 == 0 ? ouro : laranja);
                SetPx(pop, gx, gy + 1, brancoQuente);
            }
            SalvarTextura($"{PastaPixelArt}/FX_BolhaLava_3.png", pop, sobrescrever);
        }

        // --- FX_RespingoLava.png (32x32): gota incandescente de magma ---
        {
            Texture2D tex = CriarTexturaLimpa(32, 32);
            Color32 bordaEsc = new Color32(132, 26, 8, 255);
            Color32 laranja = new Color32(255, 118, 18, 255);
            Color32 ouro = new Color32(255, 218, 66, 255);
            Color32 brancoQuente = new Color32(255, 252, 206, 255);

            for (int y = 7; y <= 25; y++)
            {
                float t = (y - 7f) / 18f; // 0 embaixo (ponta), 1 em cima (cabeça arredondada)
                float larg = t < 0.65f ? Mathf.Lerp(1.2f, 4.6f, t / 0.65f) : Mathf.Lerp(4.6f, 0.8f, (t - 0.65f) / 0.35f);
                for (int x = 10; x <= 21; x++)
                {
                    float dx = Mathf.Abs(x - 15.5f);
                    if (dx <= larg)
                    {
                        Color32 c = (dx < larg * 0.38f && t > 0.4f && t < 0.82f) ? brancoQuente
                            : (dx < larg * 0.70f ? ouro : laranja);
                        SetPx(tex, x, y, c);
                    }
                }
            }
            AplicarContorno(tex, bordaEsc);
            // Duas fagulhinhas na cauda
            SetPx(tex, 14, 4, ouro);
            SetPx(tex, 17, 5, laranja);
            SalvarTextura($"{PastaPixelArt}/FX_RespingoLava.png", tex, sobrescrever);
        }
    }

    // =========================================================================
    // UTILITÁRIOS DETERMINÍSTICOS
    // =========================================================================
    private static void SetPxWrap(Texture2D tex, int x, int y, Color32 c)
    {
        int wx = ((x % tex.width) + tex.width) % tex.width;
        int wy = ((y % tex.height) + tex.height) % tex.height;
        tex.SetPixel(wx, wy, c);
    }

    private static float Repetir(float v, float max)
    {
        float r = v % max;
        return r < 0f ? r + max : r;
    }

    private static int Hash2D(int x, int y, int seed)
    {
        unchecked
        {
            int h = x * 374761393 + y * 668265263 + seed * 1442695041;
            h = (h ^ (h >> 13)) * 1274126177;
            return (h ^ (h >> 16)) & 0x7FFFFFFF;
        }
    }
}
