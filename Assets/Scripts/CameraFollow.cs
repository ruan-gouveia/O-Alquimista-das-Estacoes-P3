using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public static CameraFollow Instance { get; private set; }

    [SerializeField] private Transform _alvo;
    [SerializeField] private float _suavizacao = 6f;

    private const float PosicaoZ = -10f;
    private float _tempoFimTremor;
    private float _duracaoTremor = 0.15f;
    private float _intensidadeTremor;

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        if (_alvo == null)
        {
            PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
            if (player != null)
            {
                _alvo = player.transform;
            }
        }
    }

    public static void AcionarTremor(float duracao = 0.15f, float intensidade = 0.18f)
    {
        if (Instance == null) return;
        Instance._duracaoTremor = Mathf.Max(0.05f, duracao);
        Instance._tempoFimTremor = Mathf.Max(Instance._tempoFimTremor, Time.time + Instance._duracaoTremor);
        Instance._intensidadeTremor = Mathf.Max(Instance._intensidadeTremor, intensidade);
    }

    private void LateUpdate()
    {
        if (_alvo == null) return;

        Vector3 posicaoDesejada = new Vector3(_alvo.position.x, _alvo.position.y, PosicaoZ);
        Vector3 posicaoSuavizada = Vector3.Lerp(transform.position, posicaoDesejada, _suavizacao * Time.deltaTime);

        if (Time.time < _tempoFimTremor)
        {
            float restante = Mathf.Clamp01((_tempoFimTremor - Time.time) / Mathf.Max(0.05f, _duracaoTremor));
            Vector2 offset = Random.insideUnitCircle * (_intensidadeTremor * restante);
            posicaoSuavizada.x += offset.x;
            posicaoSuavizada.y += offset.y;
        }
        else
        {
            _intensidadeTremor = 0f;
        }

        posicaoSuavizada.z = PosicaoZ;
        transform.position = posicaoSuavizada;
    }
}
