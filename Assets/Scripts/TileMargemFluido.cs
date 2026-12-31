using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileMargemFluido : Tile
{
    // Bits de vizinhos de terra/penhasco em volta de uma célula de fluido:
    // N=1, E=2, S=4, W=8, NE=16, SE=32, SW=64, NW=128
    public const byte MaskN = 1;
    public const byte MaskE = 2;
    public const byte MaskS = 4;
    public const byte MaskW = 8;
    public const byte MaskNE = 16;
    public const byte MaskSE = 32;
    public const byte MaskSW = 64;
    public const byte MaskNW = 128;

    private static byte[] _mascarasValidasCache;
    private static Dictionary<byte, int> _indicePorMascaraCache;

    [SerializeField] private Sprite[] _spritesPorIndice;
    [SerializeField] private Color _corTint = Color.white;
    [SerializeField] private Vector3Int[] _posicoes;
    [SerializeField] private byte[] _indicesPorPosicao;

    private Dictionary<Vector3Int, byte> _mapaCelulas;

    public int TotalCelulasMapeadas => _posicoes != null ? _posicoes.Length : 0;

    public static byte[] ObterMascarasValidas()
    {
        if (_mascarasValidasCache != null) return _mascarasValidasCache;

        var lista = new List<byte>(46);
        var mapa = new Dictionary<byte, int>(46);

        for (int m = 1; m <= 255; m++)
        {
            byte canon = NormalizarMascara((byte)m);
            if (canon == m && !mapa.ContainsKey(canon))
            {
                mapa[canon] = lista.Count;
                lista.Add(canon);
            }
        }

        _mascarasValidasCache = lista.ToArray();
        _indicePorMascaraCache = mapa;
        return _mascarasValidasCache;
    }

    public static byte NormalizarMascara(byte mascaraBruta)
    {
        byte m = (byte)(mascaraBruta & 0x0F); // N, E, S, W sempre mantidos

        // Cantos diagonais só aparecem quando os dois cardinais adjacentes NÃO são terra (cantos convexos)
        if ((mascaraBruta & MaskNE) != 0 && (m & MaskN) == 0 && (m & MaskE) == 0) m |= MaskNE;
        if ((mascaraBruta & MaskSE) != 0 && (m & MaskS) == 0 && (m & MaskE) == 0) m |= MaskSE;
        if ((mascaraBruta & MaskSW) != 0 && (m & MaskS) == 0 && (m & MaskW) == 0) m |= MaskSW;
        if ((mascaraBruta & MaskNW) != 0 && (m & MaskN) == 0 && (m & MaskW) == 0) m |= MaskNW;

        return m;
    }

    public static int ObterIndiceParaMascara(byte mascaraBruta)
    {
        ObterMascarasValidas();
        byte canon = NormalizarMascara(mascaraBruta);
        if (canon == 0) return -1;
        return _indicePorMascaraCache.TryGetValue(canon, out int idx) ? idx : -1;
    }

    public void Configurar(Sprite[] spritesPorIndice, Color corTint, List<Vector3Int> posicoes, List<byte> indices)
    {
        _spritesPorIndice = spritesPorIndice;
        _corTint = corTint;
        _posicoes = posicoes != null ? posicoes.ToArray() : new Vector3Int[0];
        _indicesPorPosicao = indices != null ? indices.ToArray() : new byte[0];

        if (_spritesPorIndice != null && _spritesPorIndice.Length > 0)
        {
            sprite = _spritesPorIndice[0];
        }
        color = corTint;
        colliderType = ColliderType.None;
        ReconstruirMapa();
    }

    public override void OnEnable()
    {
        base.OnEnable();
        ReconstruirMapa();
    }

    private void ReconstruirMapa()
    {
        if (_mapaCelulas == null) _mapaCelulas = new Dictionary<Vector3Int, byte>();
        else _mapaCelulas.Clear();

        if (_posicoes == null || _indicesPorPosicao == null) return;
        int n = Mathf.Min(_posicoes.Length, _indicesPorPosicao.Length);
        for (int i = 0; i < n; i++)
        {
            _mapaCelulas[_posicoes[i]] = _indicesPorPosicao[i];
        }
    }

    public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
    {
        tileData.transform = Matrix4x4.identity;
        tileData.flags = TileFlags.LockTransform | TileFlags.LockColor;
        tileData.colliderType = ColliderType.None;
        tileData.color = _corTint;

        if (_mapaCelulas == null || (_mapaCelulas.Count == 0 && _posicoes != null && _posicoes.Length > 0))
        {
            ReconstruirMapa();
        }

        if (_spritesPorIndice != null && _mapaCelulas != null && _mapaCelulas.TryGetValue(position, out byte idx) && idx < _spritesPorIndice.Length)
        {
            tileData.sprite = _spritesPorIndice[idx];
        }
        else
        {
            tileData.sprite = null;
        }
    }
}
