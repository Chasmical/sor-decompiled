using System;
using System.Collections.Generic;
using Mirror;

public class NetworkVisibility0 : InterestManagement
{
	private ObjectMultPlayfield omp;

	private void Awake()
	{
		this.omp = base.GetComponent<ObjectMultPlayfield>();
	}

	public override void OnRebuildObservers(NetworkIdentity identity, HashSet<NetworkConnectionToClient> observers)
	{
		this.omp.DoRebuildObservers(observers);
	}

	public override bool OnCheckObserver(NetworkIdentity identity, NetworkConnectionToClient newObserver)
	{
		return this.omp.DoCheckObserver(newObserver);
	}
}
