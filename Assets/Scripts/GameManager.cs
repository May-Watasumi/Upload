using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// ゲーム管理クラス
public class GameManager : MonoBehaviour {

    // const.
    public const int MachingCount = 3;
    private const float SelectedPieceAlpha = 0.5f;

	// enum.
	private enum GameState
	{
		Begin,
		Idle,
		PieceMove,
		MatchCheck,
		DeletePiece,
		FillPiece,
		Wait,
		End,
	}
	
	[SerializeField]
    public Board board;
    [SerializeField]
    private UIManager uiManager;

	GameState currentState = GameState.Begin;
	Piece selectedPiece;
    GameObject selectedPieceObject;

	public float time = 60.0f;
	public int score = 0;


	private void Awake()
	{
		uiManager.boardParent.SetActive(false);
		uiManager.panelText.text = "Click Mouse";
	}

	// ゲームの初期化処理
	private void Start()
	{
		Application.targetFrameRate = 60;
	}

	// ゲームのメインループ
	private void Update()
	{
		switch (currentState)
		{
			case GameState.Idle:
				if (!ReduceTime())
					Idle();
				else
					EndGame();
				break;
			case GameState.PieceMove:
				if (!ReduceTime())
					PieceMove();
				else
					EndGame();
				break;
			case GameState.MatchCheck:
				MatchCheck();
				break;
			case GameState.DeletePiece:
				DeletePiece();
				break;
			case GameState.FillPiece:
				FillPiece();
				break;
			case GameState.Wait:
				break;
			default:
				break;
		}
		uiManager.SetStatusText(currentState.ToString());
	}

	IEnumerator StartGame()
	{
		currentState = GameState.Begin;

		time = 60.0f;
		score = 0;

		uiManager.panelText.text = "3";
		uiManager.frontPanel.SetActive(true);

		for (int a = 3; a > 0; a--)
		{
			uiManager.panelText.text = a.ToString();
			yield return new WaitForSeconds(1.0f);
		}

		uiManager.panelText.text = "Start";

		yield return new WaitForSeconds(1.0f);

		uiManager.frontPanel.SetActive(false);

		currentState = GameState.Idle;

		board.InitializeBoard(6, 6);

		uiManager.boardParent.SetActive(true);
	}

	void EndGame()
	{
		uiManager.boardParent.SetActive(false);
		currentState = GameState.End;

		uiManager.panelText.text = "Time Up\n" + "Score:" + score.ToString();
		uiManager.frontPanel.SetActive(true);
	}

	public void BeginCoroutine()
	{
		StartCoroutine(StartGame());
	}

	bool ReduceTime()
	{
		time -= Time.deltaTime;

		uiManager.time = time;

		return time < 0 ? true : false;
	}


	// プレイヤーの入力を検知し、ピースを選択状態にする
	void Idle()
    {
        if (Input.GetMouseButtonDown(0))
        {
            SelectPiece();
        }
    }

    // プレイヤーがピースを選択しているときの処理、入力終了を検知したら盤面のチェックの状態に移行する
    void PieceMove()
    {
        if (Input.GetMouseButton(0))
        {
            var piece = board.GetNearestPiece(Input.mousePosition);
            if (piece != selectedPiece)
            {
                board.SwitchPiece(selectedPiece, piece);
            }
            selectedPieceObject.transform.position = Input.mousePosition + Vector3.up * 10;
        }
        else if (Input.GetMouseButtonUp(0)) {
            selectedPiece.SetPieceAlpha(1f);
            Destroy(selectedPieceObject);
            currentState = GameState.MatchCheck;
        }
    }

    // 盤面上にマッチングしているピースがあるかどうかを判断する
    void MatchCheck()
    {
        if (board.HasMatch())
        {
            currentState = GameState.DeletePiece;
        }
        else
        {
            currentState = GameState.Idle;
        }
    }

    // マッチングしているピースを削除する
    void DeletePiece()
    {
        currentState = GameState.Wait;
        StartCoroutine(board.DeleteMatchPiece(() => currentState = GameState.FillPiece));
    }

    // 盤面上のかけている部分にピースを補充する
    void FillPiece()
    {
        currentState = GameState.Wait;
        StartCoroutine(board.FillPiece(() => currentState = GameState.MatchCheck));
    }

    // ピースを選択する処理
    void SelectPiece()
    {
        selectedPiece = board.GetNearestPiece(Input.mousePosition);
        var piece = board.InstantiatePiece(Input.mousePosition);
        piece.SetKind(selectedPiece.GetKind());
        piece.SetSize((int)(board.pieceWidth * 1.2f));
        piece.SetPieceAlpha(SelectedPieceAlpha);
        selectedPieceObject = piece.gameObject;

        selectedPiece.SetPieceAlpha(SelectedPieceAlpha);
        currentState = GameState.PieceMove;
    }
}
