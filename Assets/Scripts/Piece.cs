using UnityEngine;
using UnityEngine.UI;

public enum PieceKind // ゲーム内にて利用するピースの種類
{
	Red = 0,
	Blue,
	Green,
	Yellow,
}

// ピースクラス
public class Piece : MonoBehaviour
{
    public bool deleteFlag;

    Image thisImage;
    RectTransform thisRectTransform;
    PieceKind kind;

    void Awake()
    {
        // アタッチされている各コンポーネントを取得
        thisImage = GetComponent<Image>();
        thisRectTransform = GetComponent<RectTransform>();

        // フラグを初期化
        deleteFlag = false;
    }

    // ピースの種類とそれに応じた色をセットする
    public void SetKind(PieceKind pieceKind)
    {
        kind = pieceKind;
        SetColor();
    }

    // ピースの種類を返す
    public PieceKind GetKind()
    {
        return kind;
    }

    // ピースのサイズをセットする
    public void SetSize(int size)
    {
        this.thisRectTransform.sizeDelta = Vector2.one * size;
    }

    // ピースの透過を設定する
    public void SetPieceAlpha(float alpha)
    {
        var col = thisImage.color;
        col.a = alpha;
        thisImage.color = col;
    }

    // ピースの色を自身の種類の物に変える
    void SetColor()
    {
        switch (kind)
        {
            case PieceKind.Red:
                thisImage.color = Color.red;
                break;
            case PieceKind.Blue:
                thisImage.color = Color.blue;
                break;
            case PieceKind.Green:
                thisImage.color = Color.green;
                break;
            case PieceKind.Yellow:
                thisImage.color = Color.yellow;
                break;
            default:
                break;
        }
    }
}
