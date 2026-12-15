
using Unity.Netcode;
using UnityEngine;

public class FinishLine : MonoBehaviour
{
	[SerializeField] private RaceManager raceManager;

	private void Start()
	{
		raceManager = FindFirstObjectByType<RaceManager>();

		if (raceManager == null)
		{
			Debug.LogError("No se ha encontrado RaceManager.");
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (raceManager == null)
			return;

		PlayerController player = other.GetComponentInParent<PlayerController>();

		if (player == null)
			return;

		NetworkObject networkObject = player.GetComponent<NetworkObject>();

		if (networkObject == null)
			return;

		// Solo el servidor registra las llegadas.
		if (!NetworkManager.Singleton.IsServer)
			return;

		raceManager.RegisterFinish(networkObject.OwnerClientId);
	}
}