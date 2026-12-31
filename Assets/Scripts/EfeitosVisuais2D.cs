using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public static class EfeitosVisuais2D
{
    private static Material _materialParticula;
    private static Font _fontePadrao;

    public static void CriarBurstParticulas(Vector3 posicao, Color cor, int quantidade = 10, float velocidade = 2.6f)
    {
        GameObject go = new GameObject("BurstParticulas2D");
        go.transform.position = new Vector3(posicao.x, posicao.y, 0f);

        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.duration = 0.5f;
        main.loop = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.25f, 0.48f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(velocidade * 0.45f, velocidade);
        main.startSize = new ParticleSystem.MinMaxCurve(0.10f, 0.20f);
        main.startColor = cor;
        main.gravityModifier = 0.35f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.stopAction = ParticleSystemStopAction.Destroy;

        var emission = ps.emission;
        emission.enabled = true;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)Mathf.Clamp(quantidade, 1, 40)) });

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.18f;

        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        AnimationCurve curva = new AnimationCurve();
        curva.AddKey(0f, 1f);
        curva.AddKey(1f, 0f);
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, curva);

        ParticleSystemRenderer renderer = ps.GetComponent<ParticleSystemRenderer>();
        if (renderer != null)
        {
            renderer.material = ObterMaterialParticula();
            renderer.sortingOrder = 7000;
        }

        ps.Play();
    }

    public static void CriarTextoIngredienteFlutuante(Vector3 posicao, TipoIngrediente tipo, int quantidade)
    {
        string nome = TemaEstacao.ObterNomeIngrediente(tipo);
        Color cor = TemaEstacao.ObterCorIngrediente(tipo);
        CriarTextoFlutuante(posicao, $"+{quantidade} {nome}", cor);
    }

    public static void CriarTextoFlutuante(Vector3 posicao, string mensagem, Color cor)
    {
        GameObject go = new GameObject("TextoFlutuante2D");
        go.transform.position = new Vector3(posicao.x, posicao.y + 0.45f, 0f);

        Canvas canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 8000;

        RectTransform rtCanvas = go.GetComponent<RectTransform>();
        rtCanvas.sizeDelta = new Vector2(280f, 50f);
        rtCanvas.localScale = Vector3.one * 0.012f;

        GameObject txtGo = new GameObject("Texto");
        txtGo.transform.SetParent(go.transform, false);
        RectTransform rtTxt = txtGo.AddComponent<RectTransform>();
        rtTxt.anchorMin = Vector2.zero;
        rtTxt.anchorMax = Vector2.one;
        rtTxt.offsetMin = Vector2.zero;
        rtTxt.offsetMax = Vector2.zero;

        Text txt = txtGo.AddComponent<Text>();
        if (_fontePadrao == null)
        {
            _fontePadrao = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }
        txt.font = _fontePadrao;
        txt.fontSize = 26;
        txt.fontStyle = FontStyle.Bold;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.horizontalOverflow = HorizontalWrapMode.Overflow;
        txt.verticalOverflow = VerticalWrapMode.Overflow;
        txt.color = cor;
        txt.text = mensagem;

        Outline outline = txtGo.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.9f);
        outline.effectDistance = new Vector2(1.8f, -1.8f);

        TextoFlutuanteComportamento comp = go.AddComponent<TextoFlutuanteComportamento>();
        comp.Inicializar(txt);
    }

    public static void IniciarAnimacaoSurgimento(GameObject alvo, float escalaInicial, float escalaOvershoot, float duracao, Color corParticula)
    {
        if (alvo == null) return;
        AnimacaoSurgimento2D anim = alvo.GetComponent<AnimacaoSurgimento2D>();
        if (anim == null) anim = alvo.AddComponent<AnimacaoSurgimento2D>();
        anim.Iniciar(escalaInicial, escalaOvershoot, duracao, corParticula);
    }

    public static void CriarFantasmaDash(Sprite sprite, Vector3 posicao, Vector3 escala, bool flipX, int sortingOrder, Color cor, float duracao = 0.16f)
    {
        if (sprite == null) return;

        GameObject go = new GameObject("FantasmaDash2D");
        go.transform.position = posicao;
        go.transform.localScale = escala;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.flipX = flipX;
        sr.color = cor;
        sr.sortingOrder = sortingOrder - 1;

        FantasmaFade2D fade = go.AddComponent<FantasmaFade2D>();
        fade.Inicializar(sr, duracao);
    }

    public static void CriarOndaExplosao(Vector3 posicao, float raioFinal, Color cor, float duracao = 0.24f)
    {
        GameObject go = new GameObject("OndaExplosao2D");
        go.transform.position = new Vector3(posicao.x, posicao.y, 0f);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = ObterSpriteAnel();
        sr.color = cor;
        sr.sortingOrder = 6950;

        OndaExplosaoComportamento onda = go.AddComponent<OndaExplosaoComportamento>();
        onda.Inicializar(sr, raioFinal, duracao);
    }

    public static void CriarExplosaoArea(Vector3 posicao, float raioFinal = 2.2f)
    {
        // Núcleo de fogo brilhante que expande e transiciona amarelo -> laranja -> fumaça
        GameObject go = new GameObject("ExplosaoArea2D");
        go.transform.position = new Vector3(posicao.x, posicao.y, 0f);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = ObterSpriteBolaFogo();
        sr.color = new Color(1f, 0.96f, 0.72f, 0.95f);
        sr.sortingOrder = 6960;

        ExplosaoAreaComportamento exp = go.AddComponent<ExplosaoAreaComportamento>();
        exp.Inicializar(sr, raioFinal, 0.32f);

        // Onda de choque externa delimitando o raio de dano em área
        CriarOndaExplosao(posicao, raioFinal, new Color(1f, 0.56f, 0.14f, 0.92f), 0.28f);
        CriarOndaExplosao(posicao, raioFinal * 0.78f, new Color(0.45f, 0.96f, 1f, 0.75f), 0.22f);
        CriarFlashLuz2D(posicao, new Color(1f, 0.68f, 0.24f, 1f), 1.65f, raioFinal * 1.6f, 0.28f);
    }

    public static void CriarFlashLuz2D(Vector3 posicao, Color cor, float intensidade = 1.4f, float raio = 3.0f, float duracao = 0.25f)
    {
        GameObject go = new GameObject("FlashLuz2D");
        go.transform.position = new Vector3(posicao.x, posicao.y, 0f);

        Light2D luz = go.AddComponent<Light2D>();
        luz.lightType = Light2D.LightType.Point;
        luz.color = cor;
        luz.intensity = intensidade;
        luz.pointLightOuterRadius = raio;
        luz.pointLightInnerRadius = raio * 0.2f;
        luz.falloffIntensity = 0.65f;

        FlashLuz2DComportamento comp = go.AddComponent<FlashLuz2DComportamento>();
        comp.Inicializar(luz, intensidade, raio, duracao);
    }

    private static Sprite _spriteAnel;
    private static Sprite _spriteBolaFogo;

    private static Sprite ObterSpriteBolaFogo()
    {
        if (_spriteBolaFogo != null) return _spriteBolaFogo;

        const int tam = 32;
        Texture2D tex = new Texture2D(tam, tam, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        Color32[] pixels = new Color32[tam * tam];
        for (int y = 0; y < tam; y++)
        {
            for (int x = 0; x < tam; x++)
            {
                float dx = (x - 15.5f) / 14.5f;
                float dy = (y - 15.5f) / 14.5f;
                float ang = Mathf.Atan2(dy, dx);
                float borda = 0.88f + 0.12f * Mathf.Sin(ang * 7f);
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                if (r <= borda * 0.48f)
                {
                    pixels[y * tam + x] = new Color32(255, 252, 224, 245);
                }
                else if (r <= borda * 0.78f)
                {
                    pixels[y * tam + x] = new Color32(255, 168, 48, 220);
                }
                else if (r <= borda)
                {
                    pixels[y * tam + x] = new Color32(236, 72, 28, 175);
                }
            }
        }
        tex.SetPixels32(pixels);
        tex.Apply();
        _spriteBolaFogo = Sprite.Create(tex, new Rect(0, 0, tam, tam), new Vector2(0.5f, 0.5f), 16f);
        return _spriteBolaFogo;
    }

    private static Sprite ObterSpriteAnel()
    {
        if (_spriteAnel != null) return _spriteAnel;

        const int tam = 32;
        Texture2D tex = new Texture2D(tam, tam, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        Color32[] pixels = new Color32[tam * tam];
        for (int y = 0; y < tam; y++)
        {
            for (int x = 0; x < tam; x++)
            {
                float dx = (x - 15.5f) / 14.5f;
                float dy = (y - 15.5f) / 14.5f;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                if (r <= 1.0f && r >= 0.72f)
                {
                    pixels[y * tam + x] = new Color32(255, 255, 255, 235);
                }
                else if (r < 0.72f)
                {
                    pixels[y * tam + x] = new Color32(255, 255, 255, 58);
                }
            }
        }
        tex.SetPixels32(pixels);
        tex.Apply();
        _spriteAnel = Sprite.Create(tex, new Rect(0, 0, tam, tam), new Vector2(0.5f, 0.5f), 16f);
        return _spriteAnel;
    }

    private static Material ObterMaterialParticula()
    {
        if (_materialParticula != null) return _materialParticula;

        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        _materialParticula = new Material(shader);
        return _materialParticula;
    }
}

public class AnimacaoSurgimento2D : MonoBehaviour
{
    public void Iniciar(float escalaInicial, float escalaOvershoot, float duracao, Color corParticula)
    {
        StopAllCoroutines();
        StartCoroutine(RotinaSurgir(escalaInicial, escalaOvershoot, duracao, corParticula));
    }

    private IEnumerator RotinaSurgir(float escalaInicial, float escalaOvershoot, float duracao, Color corParticula)
    {
        Vector3 escalaFinal = transform.localScale;
        AnimacaoProcedural2D animProc = GetComponent<AnimacaoProcedural2D>();
        bool estavaAtivo = animProc != null && animProc.enabled;
        if (animProc != null) animProc.enabled = false;

        EfeitosVisuais2D.CriarBurstParticulas(transform.position, corParticula, 12, 2.2f);

        float tPico = duracao * 0.72f;
        float tAssentar = duracao * 0.28f;
        float t = 0f;

        while (t < tPico)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / tPico);
            float f = Mathf.Lerp(escalaInicial, escalaOvershoot, p);
            transform.localScale = escalaFinal * f;
            yield return null;
        }

        t = 0f;
        while (t < tAssentar)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / tAssentar);
            float f = Mathf.Lerp(escalaOvershoot, 1f, p);
            transform.localScale = escalaFinal * f;
            yield return null;
        }

        transform.localScale = escalaFinal;
        if (animProc != null && estavaAtivo) animProc.enabled = true;
    }
}

public class TextoFlutuanteComportamento : MonoBehaviour
{
    private Text _texto;
    private Color _corInicial;
    private float _tempo;
    private const float Duracao = 0.85f;

    public void Inicializar(Text texto)
    {
        _texto = texto;
        if (_texto != null) _corInicial = _texto.color;
    }

    private void Update()
    {
        _tempo += Time.deltaTime;
        transform.position += Vector3.up * (1.15f * Time.deltaTime);

        if (_texto != null)
        {
            float alpha = Mathf.Clamp01(1f - (_tempo / Duracao));
            _texto.color = new Color(_corInicial.r, _corInicial.g, _corInicial.b, alpha);
        }

        if (_tempo >= Duracao)
        {
            Destroy(gameObject);
        }
    }
}

public class FantasmaFade2D : MonoBehaviour
{
    private SpriteRenderer _sr;
    private Color _corInicial;
    private float _duracao = 0.16f;
    private float _tempo;

    public void Inicializar(SpriteRenderer sr, float duracao)
    {
        _sr = sr;
        _duracao = Mathf.Max(0.04f, duracao);
        if (_sr != null) _corInicial = _sr.color;
    }

    private void Update()
    {
        _tempo += Time.deltaTime;
        float p = Mathf.Clamp01(_tempo / _duracao);
        if (_sr != null)
        {
            _sr.color = new Color(_corInicial.r, _corInicial.g, _corInicial.b, _corInicial.a * (1f - p));
        }
        if (_tempo >= _duracao)
        {
            Destroy(gameObject);
        }
    }
}

public class OndaExplosaoComportamento : MonoBehaviour
{
    private SpriteRenderer _sr;
    private Color _corInicial;
    private float _raioFinal = 2.2f;
    private float _duracao = 0.24f;
    private float _tempo;

    public void Inicializar(SpriteRenderer sr, float raioFinal, float duracao)
    {
        _sr = sr;
        _raioFinal = Mathf.Max(0.5f, raioFinal);
        _duracao = Mathf.Max(0.08f, duracao);
        if (_sr != null) _corInicial = _sr.color;
        transform.localScale = Vector3.one * 0.25f;
    }

    private void Update()
    {
        _tempo += Time.deltaTime;
        float p = Mathf.Clamp01(_tempo / _duracao);
        float ease = 1f - Mathf.Pow(1f - p, 2f);
        float escala = Mathf.Lerp(0.25f, _raioFinal * 1.05f, ease);
        transform.localScale = new Vector3(escala, escala, 1f);

        if (_sr != null)
        {
            _sr.color = new Color(_corInicial.r, _corInicial.g, _corInicial.b, _corInicial.a * (1f - p));
        }
        if (_tempo >= _duracao)
        {
            Destroy(gameObject);
        }
    }
}

public class ExplosaoAreaComportamento : MonoBehaviour
{
    private SpriteRenderer _sr;
    private float _raioFinal = 2.2f;
    private float _duracao = 0.32f;
    private float _tempo;

    public void Inicializar(SpriteRenderer sr, float raioFinal, float duracao)
    {
        _sr = sr;
        _raioFinal = Mathf.Max(0.6f, raioFinal);
        _duracao = Mathf.Max(0.12f, duracao);
        transform.localScale = Vector3.one * 0.35f;
    }

    private void Update()
    {
        _tempo += Time.deltaTime;
        float p = Mathf.Clamp01(_tempo / _duracao);
        float ease = 1f - Mathf.Pow(1f - p, 2.4f);
        float escala = Mathf.Lerp(0.35f, _raioFinal * 0.96f, ease);
        transform.localScale = new Vector3(escala, escala, 1f);
        transform.Rotate(0f, 0f, 110f * Time.deltaTime);

        if (_sr != null)
        {
            Color cor;
            if (p < 0.35f)
            {
                cor = Color.Lerp(new Color(1f, 0.98f, 0.80f, 0.96f), new Color(1f, 0.56f, 0.14f, 0.90f), p / 0.35f);
            }
            else
            {
                float t2 = (p - 0.35f) / 0.65f;
                cor = Color.Lerp(new Color(1f, 0.56f, 0.14f, 0.90f), new Color(0.55f, 0.18f, 0.12f, 0f), t2);
            }
            _sr.color = cor;
        }

        if (_tempo >= _duracao)
        {
            Destroy(gameObject);
        }
    }
}

public class FlashLuz2DComportamento : MonoBehaviour
{
    private Light2D _luz;
    private float _intensidadeInicial;
    private float _raioInicial;
    private float _duracao = 0.25f;
    private float _tempo;

    public void Inicializar(Light2D luz, float intensidade, float raio, float duracao)
    {
        _luz = luz;
        _intensidadeInicial = intensidade;
        _raioInicial = raio;
        _duracao = Mathf.Max(0.06f, duracao);
    }

    private void Update()
    {
        _tempo += Time.deltaTime;
        float p = Mathf.Clamp01(_tempo / _duracao);
        if (_luz != null)
        {
            _luz.intensity = Mathf.Lerp(_intensidadeInicial, 0f, p);
            _luz.pointLightOuterRadius = Mathf.Lerp(_raioInicial, _raioInicial * 1.25f, p);
        }
        if (_tempo >= _duracao)
        {
            Destroy(gameObject);
        }
    }
}
