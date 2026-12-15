
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class RaceManager : NetworkBehaviour
{
	private const int MAX_QUALIFIERS = 15;

	private readonly List<ulong> finishOrder = new List<ulong>();

	public void RegisterFinish(ulong clientId)
	{
		if (!IsServer)
			return;

		if (finishOrder.Contains(clientId))
			return;

		if (finishOrder.Count >= MAX_QUALIFIERS)
			return;

		finishOrder.Add(clientId);

		int position = finishOrder.Count;

		Debug.Log($"Jugador {clientId} ha llegado en posición {position}");

		PlayerFinishedClientRpc(clientId, position);

		if (finishOrder.Count == MAX_QUALIFIERS)
		{
			Debug.Log("¡Ya tenemos los 15 clasificados!");
		}
	}

	[ClientRpc]
	private void PlayerFinishedClientRpc(ulong clientId, int position)
	{
		Debug.Log($"Jugador {clientId} ha terminado en posición {position}");
	}

	public bool IsQualified(ulong clientId)
	{
		return finishOrder.IndexOf(clientId) < MAX_QUALIFIERS
			&& finishOrder.Contains(clientId);
	}

	public int GetPosition(ulong clientId)
	{
		return finishOrder.IndexOf(clientId) + 1;
	}

	public List<ulong> GetFinishOrder()
	{
		return new List<ulong>(finishOrder);
	}
}
