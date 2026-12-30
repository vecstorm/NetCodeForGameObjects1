
using Unity.Netcode;
using UnityEngine;

public class RaceProgress : NetworkBehaviour
{
	public NetworkVariable<int> CurrentCheckpoint =
		new NetworkVariable<int>(
			0,
			NetworkVariableReadPermission.Everyone,
			NetworkVariableWritePermission.Server
		);

	public void RegisterCheckpoint(int checkpointIndex)
	{
		if (!IsServer)
			return;

		// Solo aceptar el siguiente checkpoint.
		if (checkpointIndex != CurrentCheckpoint.Value + 1)
			return;

		CurrentCheckpoint.Value = checkpointIndex;

		Debug.Log(
			$"Jugador {OwnerClientId} ha alcanzado el checkpoint {checkpointIndex}"
		);
	}
}
