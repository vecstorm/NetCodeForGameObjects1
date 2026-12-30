
using Unity.Netcode;
using UnityEngine;

public class RaceCheckpoint : MonoBehaviour
{
	[SerializeField] private int checkpointIndex;

	private void OnTriggerEnter(Collider other)
	{
		if (!NetworkManager.Singleton.IsServer)
			return;

		PlayerController player =
			other.GetComponentInParent<PlayerController>();

		if (player == null)
			return;

		RaceProgress progress =
			player.GetComponent<RaceProgress>();

		if (progress == null)
			return;

		progress.RegisterCheckpoint(checkpointIndex);
	}
}
