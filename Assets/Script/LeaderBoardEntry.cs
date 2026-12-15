
using TMPro;
using UnityEngine;

public class LeaderboardEntry : MonoBehaviour
{
	[SerializeField] private TMP_Text positionText;
	[SerializeField] private TMP_Text nameText;

	public void SetData(int position, string playerName)
	{
		positionText.text = position + ".";
		nameText.text = playerName;
	}
}
