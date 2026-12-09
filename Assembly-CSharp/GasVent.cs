using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class GasVent : ObjectReal
{
	public bool releasedGas;

	public List<string> contents = new List<string>();

	public InvItem syringe;

	protected override void Awake()
	{
		base.Awake();
		this.OnFloor = true;
		base.Networkinteractable = false;
		this.bulletsCanPass = true;
		this.meleeCanPass = true;
		base.NetworkdamageAccumulates = false;
		this.noInterest = true;
		base.NetworknoLight = true;
		base.NetworkfireProof = true;
		this.syringe = null;
	}

	protected IEnumerator RemoveIfNoAirConditioner()
	{
		do
		{
			yield return null;
		}
		while (!this.gc.loadComplete);
		bool mustRemove = true;
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			if (this.gc.objectRealList[i].startingChunk == this.startingChunk && (this.gc.objectRealList[i].objectName == "AirConditioner" || this.gc.objectRealList[i].objectName == "Computer"))
			{
				mustRemove = false;
			}
		}
		if (mustRemove)
		{
			base.RemoveAgentInterests();
			this.gc.playfieldObjectDic.Remove(this.UID);
			this.gc.objectRealDic.Remove(this.objectRealID);
			this.gc.objectRealList.Remove(this);
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
		yield break;
	}

	public override void Trap(Agent myAgent)
	{
		base.Trap(myAgent);
		this.contents.Add("Poisoned");
		this.releasedGas = true;
		this.Operate(myAgent);
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
	}

	public void Operate(Agent myAgent)
	{
		Gas gas = this.gc.spawnerMain.SpawnGas(this, this.tr.position, this.contents, myAgent);
		gas.syringe = this.syringe;
		this.gc.audioHandler.Play(this, "GasSpawn");
	}

	private void UNetVersion()
	{
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		bool flag2;
		return flag2 || flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
	}
}
