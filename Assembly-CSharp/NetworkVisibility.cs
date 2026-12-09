using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

[RequireComponent(typeof(NetworkIdentity))]
public class NetworkVisibility : NetworkBehaviour
{
	private GameController gc;

	public List<NetworkConnection> playersObserving = new List<NetworkConnection>();

	public NetworkIdentity networkIdentity;

	public bool isPlayer;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.networkIdentity = base.GetComponent<NetworkIdentity>();
		if (base.tag == "Item" && this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			foreach (NetworkConnection networkConnection in this.gc.networkManagerExtra.networkConnectionList)
			{
				if (networkConnection != null)
				{
					this.playersObserving.Add(networkConnection);
					this.networkIdentity.RebuildObservers(true);
				}
			}
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				this.gc.playerAgentList[i].networkVisibilityPlayer.currentItems.Add(base.GetComponent<Item>());
				this.gc.playerAgentList[i].networkVisibilityPlayer.currentItemIDs.Add(base.GetComponent<Item>().UID);
			}
		}
	}

	public override bool OnRebuildObservers(HashSet<NetworkConnection> observers, bool initial)
	{
		if (initial && (this.isPlayer || base.name.Contains("Playerr")))
		{
			this.isPlayer = true;
			Debug.Log("Initial RebuildObservers: " + base.name);
			return base.OnRebuildObservers(observers, initial);
		}
		foreach (NetworkConnection networkConnection in this.playersObserving)
		{
			observers.Add(networkConnection);
		}
		return true;
	}

	public override bool OnCheckObserver(NetworkConnection newObserver)
	{
		if (base.name.Contains("Playerr"))
		{
			this.isPlayer = true;
			return true;
		}
		return false;
	}

	private void UNetVersion()
	{
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag;
		return flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
	}
}
