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

    private ParticleSystem _ps;
    private Camera _cam;
    private Material _matInstancia;
    private Texture2D _texInstancia;

    private void Start()
    {
        if (_detectarAutomaticamente)
        {
            _clima = InferirClimaAtual();
        }
        _cam = Camera.main;
        ConstruirSistemaParticulas();
        SeguirCamera();
    }

    private void LateUpdate()
    {
        SeguirCamera();
    }

    private void OnDestroy()
    {
        if (_matInstancia != null) Destroy(_matInstancia);
        if (_texInstancia != null) Destroy(_texInstancia);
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
        float offsetY = _clima == TipoClimaEstacao.VulcanicaBrasas ? -6.2f : 6.4f;
        if (_clima == TipoClimaEstacao.VeraoMotesSolares) offsetY = 0f;
        transform.position = new Vector3(pos.x, pos.y + offsetY, 0f);
    }

    private void ConstruirSistemaParticulas()
    {
        _ps = GetComponent<ParticleSystem>();
        if (_ps == null) _ps = gameObject.AddComponent<ParticleSystem>();
        _ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = _ps.main;
        main.loop = true;
        main.prewarm = true;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.playOnAwake = true;
        main.gravityModifier = 0f;

        var emission = _ps.emission;
        emission.enabled = true;

        var shape = _ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Box;

        var vel = _ps.velocityOverLifetime;
        vel.enabled = true;
        vel.space = ParticleSystemSimulationSpace.World;

        var rot = _ps.rotationOverLifetime;
        rot.enabled = false;

        var noise = _ps.noise;
        noise.enabled = false;

        var colLife = _ps.colorOverLifetime;
        colLife.enabled = true;

        Gradient fade = new Gradient();
        fade.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[]
            {
                new GradientAlphaKey(0f, 0f),
                new GradientAlphaKey(0.82f, 0.14f),
                new GradientAlphaKey(0.80f, 0.82f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        colLife.color = new ParticleSystem.MinMaxGradient(fade);

        switch (_clima)
        {
            case TipoClimaEstacao.PrimaveraPetalas:
                main.maxParticles = 40;
                main.startLifetime = new ParticleSystem.MinMaxCurve(6.0f, 9.0f);
                main.startSpeed = new ParticleSystem.MinMaxCurve(0.2f, 0.45f);
                main.startSize = new ParticleSystem.MinMaxCurve(0.16f, 0.24f);
                main.startColor = new ParticleSystem.MinMaxGradient(
                    new Color(1f, 0.68f, 0.84f, 0.86f),
                    new Color(1f, 0.96f, 0.98f, 0.84f)
                );
                emission.rateOverTime = 5.5f;
                shape.scale = new Vector3(22f, 2f, 0.1f);
                vel.x = new ParticleSystem.MinMaxCurve(0.55f, 1.05f);
                vel.y = new ParticleSystem.MinMaxCurve(-1.15f, -0.75f);
                rot.enabled = true;
                rot.z = new ParticleSystem.MinMaxCurve(-1.2f, 1.2f);
                noise.enabled = true;
                noise.strength = 0.25f;
                noise.frequency = 0.45f;
                _texInstancia = CriarTexturaPixelPetala();
                break;

            case TipoClimaEstacao.VeraoMotesSolares:
                main.maxParticles = 38;
                main.startLifetime = new ParticleSystem.MinMaxCurve(3.4f, 5.5f);
                main.startSpeed = new ParticleSystem.MinMaxCurve(0.1f, 0.3f);
                main.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.20f);
                main.startColor = new ParticleSystem.MinMaxGradient(
                    new Color(1f, 0.90f, 0.42f, 0.72f),
                    new Color(1f, 0.98f, 0.78f, 0.68f)
                );
                emission.rateOverTime = 7.5f;
                shape.scale = new Vector3(20f, 11f, 0.1f);
                vel.x = new ParticleSystem.MinMaxCurve(0.20f, 0.55f);
                vel.y = new ParticleSystem.MinMaxCurve(0.08f, 0.28f);
                noise.enabled = true;
                noise.strength = 0.18f;
                noise.frequency = 0.6f;
                _texInstancia = CriarTexturaPixelDiamante();
                break;

            case TipoClimaEstacao.OutonoFolhas:
                main.maxParticles = 42;
                main.startLifetime = new ParticleSystem.MinMaxCurve(6.2f, 9.2f);
                main.startSpeed = new ParticleSystem.MinMaxCurve(0.15f, 0.4f);
                main.startSize = new ParticleSystem.MinMaxCurve(0.18f, 0.26f);
                main.startColor = new ParticleSystem.MinMaxGradient(
                    new Color(0.96f, 0.46f, 0.14f, 0.88f),
                    new Color(0.95f, 0.74f, 0.22f, 0.88f)
                );
                emission.rateOverTime = 6.0f;
                shape.scale = new Vector3(22f, 2f, 0.1f);
                vel.x = new ParticleSystem.MinMaxCurve(-0.45f, 0.75f);
                vel.y = new ParticleSystem.MinMaxCurve(-1.25f, -0.80f);
                rot.enabled = true;
                rot.z = new ParticleSystem.MinMaxCurve(-1.8f, 1.8f);
                noise.enabled = true;
                noise.strength = 0.45f;
                noise.frequency = 0.5f;
                _texInstancia = CriarTexturaPixelFolha();
                break;

            case TipoClimaEstacao.InvernoNeve:
                main.maxParticles = 54;
                main.startLifetime = new ParticleSystem.MinMaxCurve(5.5f, 8.2f);
                main.startSpeed = new ParticleSystem.MinMaxCurve(0.15f, 0.35f);
                main.startSize = new ParticleSystem.MinMaxCurve(0.11f, 0.19f);
                main.startColor = new ParticleSystem.MinMaxGradient(
                    new Color(1f, 1f, 1f, 0.88f),
                    new Color(0.76f, 0.92f, 1f, 0.82f)
                );
                emission.rateOverTime = 9.5f;
                shape.scale = new Vector3(23f, 2f, 0.1f);
                vel.x = new ParticleSystem.MinMaxCurve(-0.75f, -0.25f);
                vel.y = new ParticleSystem.MinMaxCurve(-1.65f, -1.05f);
                noise.enabled = true;
                noise.strength = 0.22f;
                noise.frequency = 0.55f;
                _texInstancia = CriarTexturaPixelFloco();
                break;

            case TipoClimaEstacao.VulcanicaBrasas:
                main.maxParticles = 48;
                main.startLifetime = new ParticleSystem.MinMaxCurve(4.2f, 6.8f);
                main.startSpeed = new ParticleSystem.MinMaxCurve(0.2f, 0.5f);
                main.startSize = new ParticleSystem.MinMaxCurve(0.11f, 0.18f);
                main.startColor = new ParticleSystem.MinMaxGradient(
                    new Color(1f, 0.44f, 0.12f, 0.88f),
                    new Color(1f, 0.85f, 0.30f, 0.86f)
                );
                emission.rateOverTime = 8.5f;
                shape.scale = new Vector3(22f, 1.8f, 0.1f);
                vel.x = new ParticleSystem.MinMaxCurve(-0.35f, 0.45f);
                vel.y = new ParticleSystem.MinMaxCurve(1.15f, 1.95f);
                noise.enabled = true;
                noise.strength = 0.38f;
                noise.frequency = 0.65f;
                _texInstancia = CriarTexturaPixelBrasa();
                break;
        }

        ParticleSystemRenderer r = _ps.GetComponent<ParticleSystemRenderer>();
        if (r != null)
        {
            Shader sh = Shader.Find("Sprites/Default");
            if (sh == null) sh = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            _matInstancia = new Material(sh);
            if (_texInstancia != null)
            {
                _matInstancia.mainTexture = _texInstancia;
            }
            r.material = _matInstancia;
            r.sortingLayerName = "Default";
            r.sortingOrder = 6400;
        }

        _ps.Play();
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
                    '+' => new Color32(255, 255, 255, 190),
                    _ => new Color32(0, 0, 0, 0)
                };
                tex.SetPixel(x, y, cor);
            }
        }
        tex.Apply();
        return tex;
    }

    private static Texture2D CriarTexturaPixelPetala() => CriarTexturaDeMapa(new[]
    {
        "..++....",
        ".####...",
        "######..",
        "######+.",
        ".#####..",
        "..###...",
        "...+....",
        "........"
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

    private static Texture2D CriarTexturaPixelFolha() => CriarTexturaDeMapa(new[]
    {
        "....++..",
        "...###..",
        "..####..",
        ".#####..",
        "#####...",
        ".###....",
        "+#......",
        "........"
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
