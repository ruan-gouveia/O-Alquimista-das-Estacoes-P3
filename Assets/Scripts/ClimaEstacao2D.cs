using System.Collections.Generic;
using UnityEngine;

public enum TipoClimaEstacao
{
    PrimaveraPetalas = 1,
    VeraoMotesSolares = 2,
    OutonoFolhas = 3,
    InvernoNeve = 4,
    VulcanicaBrasas = 5
}

public class ClimaEstacao2D : MonoBehaviour
{
    [SerializeField] private TipoClimaEstacao _clima = TipoClimaEstacao.PrimaveraPetalas;
    [SerializeField] private bool _detectarAutomaticamente = true;

    private Camera _cam;
    private readonly List<Material> _materiaisCriados = new List<Material>();
    private readonly List<Texture2D> _texturasCriadas = new List<Texture2D>();

    private void Start()
    {
        if (_detectarAutomaticamente)
        {
            _clima = InferirClimaAtual();
        }
        _cam = Camera.main;
        ConstruirCamadasClima();
        SeguirCamera();
    }

    private void LateUpdate()
    {
        SeguirCamera();
    }

    private void OnDestroy()
    {
        for (int i = 0; i < _materiaisCriados.Count; i++)
        {
            if (_materiaisCriados[i] != null) Destroy(_materiaisCriados[i]);
        }
        for (int i = 0; i < _texturasCriadas.Count; i++)
        {
            if (_texturasCriadas[i] != null) Destroy(_texturasCriadas[i]);
        }
    }

    public static ClimaEstacao2D GarantirNaCena(int indiceIlha1a5)
    {
        ClimaEstacao2D existente = FindAnyObjectByType<ClimaEstacao2D>();
        if (existente != null) return existente;

        GameObject go = new GameObject("ClimaEstacao2D");
        ClimaEstacao2D clima = go.AddComponent<ClimaEstacao2D>();
        clima._detectarAutomaticamente = false;
        clima._clima = (TipoClimaEstacao)Mathf.Clamp(indiceIlha1a5, 1, 5);
        return clima;
    }

    private TipoClimaEstacao InferirClimaAtual()
    {
        if (TemaEstacao.Instance != null)
        {
            return (TipoClimaEstacao)Mathf.Clamp(TemaEstacao.Instance.IndiceIlha, 1, 5);
        }

        string cena = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        if (cena.Contains("02")) return TipoClimaEstacao.VeraoMotesSolares;
        if (cena.Contains("03")) return TipoClimaEstacao.OutonoFolhas;
        if (cena.Contains("04")) return TipoClimaEstacao.InvernoNeve;
        if (cena.Contains("05")) return TipoClimaEstacao.VulcanicaBrasas;
        return TipoClimaEstacao.PrimaveraPetalas;
    }

    private void SeguirCamera()
    {
        if (_cam == null) _cam = Camera.main;
        if (_cam == null) return;

        Vector3 pos = _cam.transform.position;
        transform.position = new Vector3(pos.x, pos.y, 0f);
    }

    private void ConstruirCamadasClima()
    {
        switch (_clima)
        {
            case TipoClimaEstacao.PrimaveraPetalas:
                // Camada fundo (mais delicada, menor, paralaxe suave) + Camada frente (pétalas de cerejeira orgânicas)
                CriarCamada("PetalasFundo", new Vector3(0f, 6.2f, 0f), new Vector3(24f, 3f, 0.1f),
                    CriarTexturaPetalaCerejeira(), 60, 9.5f, 5.8f, 8.8f, 0.16f, 0.23f,
                    new Color(1f, 0.72f, 0.86f, 0.74f), new Color(1f, 0.94f, 0.97f, 0.72f),
                    new Vector2(0.45f, 0.95f), new Vector2(-1.15f, -0.75f),
                    true, 1.5f, 0.42f, 0.48f, 6395, 0.76f);

                CriarCamada("PetalasFrente", new Vector3(0f, 6.4f, 0f), new Vector3(24f, 2.5f, 0.1f),
                    CriarTexturaPetalaCerejeira(), 55, 8.5f, 5.2f, 7.8f, 0.24f, 0.34f,
                    new Color(1f, 0.58f, 0.78f, 0.92f), new Color(1f, 0.96f, 0.98f, 0.90f),
                    new Vector2(0.65f, 1.35f), new Vector2(-1.50f, -1.00f),
                    true, 2.1f, 0.62f, 0.52f, 6405, 0.92f);
                break;

            case TipoClimaEstacao.VeraoMotesSolares:
                // Camada 1: ondas/feixes translúcidos de calor (mormaço/miragem) subindo devagar
                CriarCamada("OndasCalorVerao", new Vector3(0f, -1.0f, 0f), new Vector3(22f, 11f, 0.1f),
                    CriarTexturaOndaCalor(), 48, 9.5f, 3.6f, 5.4f, 0.42f, 0.68f,
                    new Color(1f, 0.82f, 0.42f, 0.34f), new Color(1f, 0.68f, 0.38f, 0.26f),
                    new Vector2(-0.18f, 0.22f), new Vector2(0.65f, 1.25f),
                    false, 0f, 0.32f, 0.75f, 6395, 0.34f);

                // Camada 2: brilhos solares quentes cintilando na brisa
                CriarCamada("BrilhosSolaresVerao", new Vector3(0f, 0f, 0f), new Vector3(22f, 12f, 0.1f),
                    CriarTexturaPixelDiamante(), 52, 11.0f, 2.8f, 4.8f, 0.12f, 0.22f,
                    new Color(1f, 0.92f, 0.46f, 0.84f), new Color(1f, 0.98f, 0.78f, 0.76f),
                    new Vector2(0.25f, 0.65f), new Vector2(0.18f, 0.48f),
                    false, 0f, 0.24f, 0.70f, 6405, 0.84f);
                break;

            case TipoClimaEstacao.OutonoFolhas:
                CriarCamada("FolhasFundo", new Vector3(0f, 6.2f, 0f), new Vector3(24f, 3f, 0.1f),
                    CriarTexturaFolhaOutono(), 55, 8.8f, 6.0f, 9.0f, 0.18f, 0.25f,
                    new Color(0.95f, 0.48f, 0.16f, 0.76f), new Color(0.96f, 0.76f, 0.24f, 0.76f),
                    new Vector2(-0.45f, 0.85f), new Vector2(-1.25f, -0.80f),
                    true, 1.8f, 0.48f, 0.50f, 6395, 0.78f);

                CriarCamada("FolhasFrente", new Vector3(0f, 6.4f, 0f), new Vector3(24f, 2.5f, 0.1f),
                    CriarTexturaFolhaOutono(), 50, 8.0f, 5.2f, 8.0f, 0.25f, 0.35f,
                    new Color(0.88f, 0.28f, 0.16f, 0.92f), new Color(0.98f, 0.64f, 0.18f, 0.90f),
                    new Vector2(-0.55f, 1.15f), new Vector2(-1.55f, -1.00f),
                    true, 2.4f, 0.65f, 0.55f, 6405, 0.92f);
                break;

            case TipoClimaEstacao.InvernoNeve:
                // Nevasca leve/média com paralaxe (fundo menor/mais lento + frente maior/mais rápido)
                CriarCamada("NeveFundo", new Vector3(0f, 6.2f, 0f), new Vector3(25f, 3f, 0.1f),
                    CriarTexturaPixelFloco(), 75, 14.0f, 5.6f, 8.4f, 0.10f, 0.16f,
                    new Color(0.82f, 0.94f, 1f, 0.74f), new Color(1f, 1f, 1f, 0.70f),
                    new Vector2(-0.75f, -0.28f), new Vector2(-1.45f, -0.95f),
                    false, 0f, 0.22f, 0.55f, 6395, 0.76f);

                CriarCamada("NeveFrente", new Vector3(0f, 6.4f, 0f), new Vector3(25f, 2.5f, 0.1f),
                    CriarTexturaPixelFloco(), 52, 10.5f, 4.4f, 6.6f, 0.18f, 0.26f,
                    new Color(1f, 1f, 1f, 0.92f), new Color(0.86f, 0.96f, 1f, 0.88f),
                    new Vector2(-1.15f, -0.55f), new Vector2(-2.25f, -1.55f),
                    true, 1.0f, 0.32f, 0.60f, 6405, 0.92f);
                break;

            case TipoClimaEstacao.VulcanicaBrasas:
                // Brasas incandescentes brilhantes + cinzas/fagulhas quentes subindo
                CriarCamada("BrasasVulcanicas", new Vector3(0f, -6.2f, 0f), new Vector3(24f, 2.4f, 0.1f),
                    CriarTexturaPixelBrasa(), 76, 15.0f, 4.0f, 6.5f, 0.12f, 0.21f,
                    new Color(1f, 0.42f, 0.10f, 0.92f), new Color(1f, 0.86f, 0.32f, 0.90f),
                    new Vector2(-0.45f, 0.55f), new Vector2(1.35f, 2.35f),
                    false, 0f, 0.48f, 0.70f, 6405, 0.92f);

                CriarCamada("CinzasEFagulhas", new Vector3(0f, -5.8f, 0f), new Vector3(24f, 3.0f, 0.1f),
                    CriarTexturaPixelBrasa(), 38, 7.5f, 4.8f, 7.2f, 0.09f, 0.15f,
                    new Color(0.28f, 0.24f, 0.28f, 0.55f), new Color(1f, 0.62f, 0.20f, 0.68f),
                    new Vector2(-0.35f, 0.45f), new Vector2(0.85f, 1.55f),
                    false, 0f, 0.36f, 0.60f, 6395, 0.65f);
                break;
        }
    }

    private void CriarCamada(
        string nome,
        Vector3 offsetLocal,
        Vector3 escalaCaixa,
        Texture2D textura,
        int maxParticulas,
        float taxaEmissao,
        float vidaMin,
        float vidaMax,
        float tamMin,
        float tamMax,
        Color corA,
        Color corB,
        Vector2 velX,
        Vector2 velY,
        bool usarRotacao,
        float velRotacao,
        float forcaNoise,
        float freqNoise,
        int sortingOrder,
        float alphaPico)
    {
        GameObject go = new GameObject(nome);
        go.transform.SetParent(transform, false);
        go.transform.localPosition = offsetLocal;

        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.loop = true;
        main.prewarm = true;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.playOnAwake = true;
        main.gravityModifier = 0f;
        main.maxParticles = maxParticulas;
        main.startLifetime = new ParticleSystem.MinMaxCurve(vidaMin, vidaMax);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.08f, 0.28f);
        main.startSize = new ParticleSystem.MinMaxCurve(tamMin, tamMax);
        main.startColor = new ParticleSystem.MinMaxGradient(corA, corB);

        var emission = ps.emission;
        emission.enabled = true;
        emission.rateOverTime = taxaEmissao;

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = escalaCaixa;

        var vel = ps.velocityOverLifetime;
        vel.enabled = true;
        vel.space = ParticleSystemSimulationSpace.World;
        vel.x = new ParticleSystem.MinMaxCurve(velX.x, velX.y);
        vel.y = new ParticleSystem.MinMaxCurve(velY.x, velY.y);
        vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);

        var rot = ps.rotationOverLifetime;
        rot.enabled = usarRotacao;
        if (usarRotacao)
        {
            rot.z = new ParticleSystem.MinMaxCurve(-velRotacao, velRotacao);
        }

        var noise = ps.noise;
        noise.enabled = forcaNoise > 0.001f;
        if (noise.enabled)
        {
            noise.strength = forcaNoise;
            noise.frequency = freqNoise;
            noise.separateAxes = false;
        }

        var colLife = ps.colorOverLifetime;
        colLife.enabled = true;
        Gradient fade = new Gradient();
        fade.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[]
            {
                new GradientAlphaKey(0f, 0f),
                new GradientAlphaKey(alphaPico, 0.16f),
                new GradientAlphaKey(alphaPico, 0.80f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        colLife.color = new ParticleSystem.MinMaxGradient(fade);

        ParticleSystemRenderer r = ps.GetComponent<ParticleSystemRenderer>();
        if (r != null)
        {
            Shader sh = Shader.Find("Sprites/Default");
            if (sh == null) sh = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            Material mat = new Material(sh);
            if (textura != null)
            {
                mat.mainTexture = textura;
                _texturasCriadas.Add(textura);
            }
            _materiaisCriados.Add(mat);
            r.material = mat;
            r.sortingLayerName = "Default";
            r.sortingOrder = sortingOrder;
        }

        ps.Play();
    }

    private static Texture2D CriarTexturaDeMapa(string[] mapa)
    {
        int h = mapa.Length;
        int w = mapa[0].Length;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;

        for (int y = 0; y < h; y++)
        {
            string linha = mapa[h - 1 - y];
            for (int x = 0; x < w; x++)
            {
                char c = x < linha.Length ? linha[x] : '.';
                Color32 cor = c switch
                {
                    '#' => new Color32(255, 255, 255, 255),
                    '+' => new Color32(255, 240, 245, 200),
                    '-' => new Color32(255, 230, 236, 120),
                    _ => new Color32(0, 0, 0, 0)
                };
                tex.SetPixel(x, y, cor);
            }
        }
        tex.Apply();
        return tex;
    }

    // Pétala orgânica assimétrica de cerejeira (gota/coração fino levemente curvado)
    private static Texture2D CriarTexturaPetalaCerejeira() => CriarTexturaDeMapa(new[]
    {
        "....++..+.",
        "...####+#.",
        "..#######.",
        ".########.",
        ".#######+.",
        "..######..",
        "...####...",
        "....##+...",
        ".....+....",
        ".........."
    });

    // Feixe fino e ondulado de calor/miragem ascendente para o Verão
    private static Texture2D CriarTexturaOndaCalor() => CriarTexturaDeMapa(new[]
    {
        "..-...",
        "..+...",
        ".+#...",
        ".+#...",
        "..#+..",
        "..#+..",
        "...#+.",
        "...#+.",
        "..#+..",
        "..#+..",
        ".+#...",
        ".+#...",
        "..+...",
        "..-..."
    });

    private static Texture2D CriarTexturaPixelDiamante() => CriarTexturaDeMapa(new[]
    {
        "...+....",
        "..+#+...",
        ".+###+..",
        "+#####+.",
        ".+###+..",
        "..+#+...",
        "...+....",
        "........"
    });

    // Folha de outono recortada em pixel art
    private static Texture2D CriarTexturaFolhaOutono() => CriarTexturaDeMapa(new[]
    {
        ".....+....",
        "....###...",
        "..+#####..",
        ".########.",
        ".#######+.",
        "..######..",
        "...####...",
        "..+#+.....",
        ".+........",
        ".........."
    });

    private static Texture2D CriarTexturaPixelFloco() => CriarTexturaDeMapa(new[]
    {
        "...+....",
        ".+.+.+..",
        "..###...",
        "+#####+.",
        "..###...",
        ".+.+.+..",
        "...+....",
        "........"
    });

    private static Texture2D CriarTexturaPixelBrasa() => CriarTexturaDeMapa(new[]
    {
        "........",
        "..++++..",
        ".+####+.",
        ".+####+.",
        "..####..",
        "..++++..",
        "........",
        "........"
    });
}
