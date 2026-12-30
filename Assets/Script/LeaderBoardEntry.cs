
using TMPro;
using UnityEngine;

public class LeaderboardEntry : MonoBehaviour
{
	[SerializeField] private TMP_Text positionText;
	[SerializeField] private TMP_Text nameText;
	[SerializeField] private TMP_Text statusText;

	public void SetData(
		int position,
		string playerName,
		bool qualified)
	{
		positionText.text = position + ".";
		nameText.text = playerName;

		statusText.text = qualified ? "CLASIFICADO" : "EN CARRERA";
	}
}
