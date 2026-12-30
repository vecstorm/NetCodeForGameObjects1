
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;
using Unity.Collections;

public class LeaderboardManager : NetworkBehaviour
{
	[Header("UI")]
	[SerializeField] private Transform content;
	[SerializeField] private LeaderboardEntry entryPrefab;

	[Header("Race")]
	[SerializeField] private RaceManager raceManager;

	private readonly Dictionary<ulong, LeaderboardEntry> entries = new();

	private float updateTimer;
	[SerializeField] private float updateInterval = 0.5f;

	public override void OnNetworkSpawn()
	{
		base.OnNetworkSpawn();

		if (IsServer)
			UpdateLeaderboard();
	}

	private void Update()
	{
		if (!IsServer)
			return;

		updateTimer += Time.deltaTime;

		if (updateTimer >= updateInterval)
		{
			updateTimer = 0f;
			UpdateLeaderboard();
		}
	}

	private void UpdateLeaderboard()
	{
		if (raceManager == null)
		{
			Debug.LogError("LeaderboardManager: falta asignar RaceManager.");
			return;
		}

		var players = NetworkManager.Singleton.SpawnManager
			.SpawnedObjectsList
			.Where(p => p.GetComponent<RaceProgress>() != null)
			.Select(p => new
			{
				Id = p.OwnerClientId,
				Progress = p.GetComponent<RaceProgress>()
			})
			.OrderByDescending(p => p.Progress.CurrentCheckpoint.Value)
			.ThenBy(p => p.Id)
			.ToList();

		List<ulong> ids = players.Select(p => p.Id).ToList();

		List<FixedString64Bytes> names = new();
		List<bool> qualifications = new();

		foreach (var player in players)
		{
			PlayerNameNetwork playerName =
				NetworkManager.Singleton.SpawnManager
				.GetPlayerNetworkObject(player.Id)
				.GetComponent<PlayerNameNetwork>();

			names.Add(new FixedString64Bytes(
				playerName != null
					? playerName.PlayerName.Value.ToString()
					: "Jugador " + player.Id
			));

			qualifications.Add(raceManager.IsQualified(player.Id));
		}

		UpdateLeaderboardClientRpc(
			ids.ToArray(),
			names.ToArray(),
			qualifications.ToArray()
		);
	}

	[ClientRpc]
	private void UpdateLeaderboardClientRpc(
		ulong[] ids,
		FixedString64Bytes[] names,
		bool[] qualifications)
	{
		for (int i = 0; i < ids.Length; i++)
		{
			if (!entries.ContainsKey(ids[i]))
			{
				LeaderboardEntry newEntry =
					Instantiate(entryPrefab, content);

				entries.Add(ids[i], newEntry);
			}

			entries[ids[i]].SetData(
				i + 1,
				names[i].ToString(),
				qualifications[i]
			);
		}

		List<ulong> currentIds = ids.ToList();

		foreach (var entry in entries.ToList())
		{
			if (!currentIds.Contains(entry.Key))
			{
				Destroy(entry.Value.gameObject);
				entries.Remove(entry.Key);
			}
		}
	}
}
