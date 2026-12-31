using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Light2D))]
public class LuzPulsante2D : MonoBehaviour
{
    [Header("Parâmetros da Luz 2D")]
    [SerializeField] private Color _corBase = Color.white;
    [SerializeField] private float _intensidadeBase = 0.75f;
    [SerializeField] private float _amplitudeIntensidade = 0.14f;
    [SerializeField] private float _raioExternoBase = 2.6f;
    [SerializeField] private float _amplitudeRaio = 0.22f;
    [SerializeField] private float _velocidadePulso = 2.8f;

    private Light2D _luz;
    private float _faseAleatoria;
    private float _multIntensidade = 1f;
    private float _multVelocidade = 1f;
    private float _multRaio = 1f;
    private bool _usarCorOverride;
    private Color _corOverride = Color.white;

    public Light2D Luz => _luz;

    private void Awake()
    {
        _luz = GetComponent<Light2D>();
        _faseAleatoria = Random.Range(0f, Mathf.PI * 2f);
        AplicarImediato();
    }

    private void Update()
    {
        if (_luz == null || !_luz.enabled) return;

        float onda = Mathf.Sin((Time.time * _velocidadePulso * _multVelocidade) + _faseAleatoria);
        _luz.intensity = Mathf.Max(0f, (_intensidadeBase * _multIntensidade) + (onda * _amplitudeIntensidade * _multIntensidade));
        _luz.pointLightOuterRadius = Mathf.Max(0.2f, (_raioExternoBase * _multRaio) + (onda * _amplitudeRaio));
        _luz.color = _usarCorOverride ? _corOverride : _corBase;
    }

    public void Configurar(Color cor, float intensidade, float amplitudeIntensidade, float raioExterno, float amplitudeRaio, float velocidadePulso)
    {
        _corBase = cor;
        _intensidadeBase = intensidade;
        _amplitudeIntensidade = amplitudeIntensidade;
        _raioExternoBase = raioExterno;
        _amplitudeRaio = amplitudeRaio;
        _velocidadePulso = velocidadePulso;
        AplicarImediato();
    }

    public void DefinirMultiplicador(float multIntensidade, float multVelocidade, float multRaio = 1f)
    {
        _multIntensidade = Mathf.Max(0f, multIntensidade);
        _multVelocidade = Mathf.Max(0.1f, multVelocidade);
        _multRaio = Mathf.Max(0.2f, multRaio);
    }

    public void DefinirCorOverride(bool ativo, Color cor)
    {
        _usarCorOverride = ativo;
        _corOverride = cor;
    }

    private void AplicarImediato()
    {
        if (_luz == null) _luz = GetComponent<Light2D>();
        if (_luz == null) return;

        _luz.lightType = Light2D.LightType.Point;
        _luz.color = _usarCorOverride ? _corOverride : _corBase;
        _luz.intensity = _intensidadeBase * _multIntensidade;
        _luz.pointLightOuterRadius = _raioExternoBase * _multRaio;
        _luz.pointLightInnerRadius = _luz.pointLightOuterRadius * 0.25f;
        _luz.falloffIntensity = 0.65f;
    }
}
