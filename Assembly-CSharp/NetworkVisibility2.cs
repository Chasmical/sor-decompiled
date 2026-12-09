using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

[RequireComponent(typeof(NetworkIdentity))]
public class NetworkVisibility2 : NetworkBehaviour
{
	private GameController gc;

	public NetworkIdentity networkIdentity;

	public List<NetworkConnection> playersObserving = new List<NetworkConnection>();

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.networkIdentity = base.GetComponent<NetworkIdentity>();
	}

	public override bool OnRebuildObservers(HashSet<NetworkConnection> observers, bool initial)
	{
		if (initial)
		{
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
		return true;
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

	public override void PreStartClient()
	{
	}
}
