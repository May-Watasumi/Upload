using TMPro;
using UnityEngine;

// UI関連の表示を行う
public class UIManager : MonoBehaviour {

	// public.
	[SerializeField]
	public TMP_Text _score;
	[SerializeField]
	public TMP_Text _time;
//	[SerializeField]
//	public TMP_Text statusText;
	[SerializeField]
	public GameObject boardParent;
	[SerializeField]
	public GameObject frontPanel;
	[SerializeField]
	public TMP_Text panelText;

	public int score
	{
		set { _score.text = value.ToString(); }
	}

	public float time
	{
		set { _time.text = ((int)value).ToString(); }
	}
	
	public void SetStatusText(string status)
    {
//        statusText.text = status;
    }
}
