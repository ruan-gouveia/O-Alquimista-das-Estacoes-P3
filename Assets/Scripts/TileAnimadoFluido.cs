using UnityEngine;
using UnityEngine.Tilemaps;

public class TileAnimadoFluido : Tile
{
    [Header("Animação de Fluido (4 frames)")]
    [SerializeField] private Sprite[] _framesAnimacao;
    [SerializeField] private float _velocidadeAnimacao = 4.0f;

    public Sprite[] FramesAnimacao => _framesAnimacao;
    public float VelocidadeAnimacao => _velocidadeAnimacao;

    public void Configurar(Sprite[] frames, float velocidade)
    {
        _framesAnimacao = frames;
        _velocidadeAnimacao = Mathf.Max(0.5f, velocidade);
        if (frames != null && frames.Length > 0 && frames[0] != null)
        {
            sprite = frames[0];
        }
        color = Color.white;
        colliderType = ColliderType.None;
    }

    public override bool GetTileAnimationData(Vector3Int position, ITilemap tilemap, ref TileAnimationData tileAnimationData)
    {
        if (_framesAnimacao == null || _framesAnimacao.Length < 2)
        {
            return false;
        }

        tileAnimationData.animatedSprites = _framesAnimacao;
        tileAnimationData.animationSpeed = _velocidadeAnimacao;
        // animationStartTime = 0 mantém as linhas de onda perfeitamente contínuas entre tiles vizinhos
        tileAnimationData.animationStartTime = 0f;
        return true;
    }
}
