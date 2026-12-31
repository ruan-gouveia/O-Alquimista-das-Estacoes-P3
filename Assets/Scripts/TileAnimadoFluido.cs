using UnityEngine;
using UnityEngine.Tilemaps;

public class TileAnimadoFluido : Tile
{
    [Header("Animação de Fluido (Fallback 1x1)")]
    [SerializeField] private Sprite[] _framesAnimacao;
    [SerializeField] private float _velocidadeAnimacao = 4.5f;

    [Header("Animação Toroidal 2x2 (6 frames sem repetição)")]
    [SerializeField] private Sprite[] _framesQ00;
    [SerializeField] private Sprite[] _framesQ10;
    [SerializeField] private Sprite[] _framesQ01;
    [SerializeField] private Sprite[] _framesQ11;

    public Sprite[] FramesAnimacao => _framesAnimacao;
    public float VelocidadeAnimacao => _velocidadeAnimacao;
    public bool UsaGrade2x2 =>
        _framesQ00 != null && _framesQ00.Length >= 2 &&
        _framesQ10 != null && _framesQ10.Length >= 2 &&
        _framesQ01 != null && _framesQ01.Length >= 2 &&
        _framesQ11 != null && _framesQ11.Length >= 2;

    public int ContagemFrames => UsaGrade2x2 ? _framesQ00.Length : (_framesAnimacao != null ? _framesAnimacao.Length : 0);

    public void Configurar(Sprite[] frames, float velocidade)
    {
        _framesAnimacao = frames;
        _framesQ00 = null;
        _framesQ10 = null;
        _framesQ01 = null;
        _framesQ11 = null;
        _velocidadeAnimacao = Mathf.Max(0.5f, velocidade);
        if (frames != null && frames.Length > 0 && frames[0] != null)
        {
            sprite = frames[0];
        }
        color = Color.white;
        colliderType = ColliderType.None;
    }

    public void Configurar2x2(Sprite[] q00, Sprite[] q10, Sprite[] q01, Sprite[] q11, float velocidade)
    {
        _framesQ00 = q00;
        _framesQ10 = q10;
        _framesQ01 = q01;
        _framesQ11 = q11;
        _framesAnimacao = q00;
        _velocidadeAnimacao = Mathf.Max(0.5f, velocidade);
        if (q00 != null && q00.Length > 0 && q00[0] != null)
        {
            sprite = q00[0];
        }
        color = Color.white;
        colliderType = ColliderType.None;
    }

    private Sprite[] ObterFramesQuadrante(Vector3Int position)
    {
        if (!UsaGrade2x2) return _framesAnimacao;

        int qx = position.x & 1;
        int qy = position.y & 1;
        if (qx == 0 && qy == 0) return _framesQ00;
        if (qx == 1 && qy == 0) return _framesQ10;
        if (qx == 0 && qy == 1) return _framesQ01;
        return _framesQ11;
    }

    public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
    {
        base.GetTileData(position, tilemap, ref tileData);
        Sprite[] frames = ObterFramesQuadrante(position);
        if (frames != null && frames.Length > 0 && frames[0] != null)
        {
            tileData.sprite = frames[0];
        }
        tileData.color = Color.white;
        tileData.colliderType = ColliderType.None;
    }

    public override bool GetTileAnimationData(Vector3Int position, ITilemap tilemap, ref TileAnimationData tileAnimationData)
    {
        Sprite[] frames = ObterFramesQuadrante(position);
        if (frames == null || frames.Length < 2)
        {
            return false;
        }

        tileAnimationData.animatedSprites = frames;
        tileAnimationData.animationSpeed = _velocidadeAnimacao;
        // animationStartTime = 0 mantém as células toroidais 2x2 perfeitamente contínuas entre tiles vizinhos
        tileAnimationData.animationStartTime = 0f;
        return true;
    }
}
