using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class GasVent : ObjectReal
{
	public bool releasedGas;

	public List<string> contents = new List<string>();

	[SyncVar]
	public string initialContents;

	public InvItem syringe;

	public bool fumigationSelected;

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
		this.ambientAudio = "GasConstant";
		this.specialCaseAmbient = true;
	}

	protected override void Start()
	{
		base.Start();
		TileData tileData = this.gc.tileInfo.GetTileData(this.tr.position);
		if (tileData.dangerousToWalk || tileData.conveyorBelt || tileData.hole)
		{
			base.RemoveMe();
			return;
		}
		if (this.gc.serverPlayer && !this.fumigationSelected && this.gc.levelTheme == 1 && (this.startingChunkReal.description == "Hideout" || this.startingChunkReal.description == "Factory"))
		{
			string text = this.gc.rnd.RandomSelect("FumigatingHideout", "Scenarios");
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				if (this.gc.objectRealList[i].objectName == "GasVent" && this.gc.objectRealList[i].startingChunk == this.startingChunk)
				{
					GasVent gasVent = (GasVent)this.gc.objectRealList[i];
					if (text == "Yes")
					{
						gasVent.extraVar = 1;
					}
					gasVent.fumigationSelected = true;
				}
			}
			if (text == "Yes")
			{
				for (int j = 0; j < this.gc.objectRealList.Count; j++)
				{
					if ((this.gc.objectRealList[j].objectName == "Turret" || this.gc.objectRealList[j].objectName == "SecurityCam") && this.gc.objectRealList[j].startingChunk == this.startingChunk)
					{
						this.gc.objectRealList[j].RemoveMe();
					}
				}
			}
		}
		if (this.extraVar == 1)
		{
			bool flag = false;
			if (this.initialContents != string.Empty && this.initialContents != null)
			{
				this.contents.Add(this.initialContents);
				flag = true;
			}
			else
			{
				for (int k = 0; k < this.gc.objectRealList.Count; k++)
				{
					if (this.gc.objectRealList[k].objectName == "GasVent" && this.gc.objectRealList[k].startingChunk == this.startingChunk)
					{
						GasVent gasVent2 = (GasVent)this.gc.objectRealList[k];
						if (gasVent2.initialContents != string.Empty && gasVent2.initialContents != null)
						{
							this.contents.Add(gasVent2.initialContents);
							flag = true;
						}
					}
				}
			}
			if (!flag)
			{
				this.NetworkinitialContents = this.gc.Choose<string>("Poisoned", "Slow", new string[] { "Acid", "Weak", "DecreaseAllStats", "Confused" });
				this.contents.Add(this.initialContents);
				for (int l = 0; l < this.gc.agentList.Count; l++)
				{
					if (this.gc.agentList[l].startingChunk == this.startingChunk)
					{
						this.gc.agentList[l].inventory.startingHeadPiece = "GasMask";
						this.gc.agentList[l].inventory.AddStartingHeadPiece("GasMask");
					}
				}
			}
			this.releasedGas = true;
			this.Operate(null);
		}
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
		if (this.extraVar == 1)
		{
			gas.neverGoAway = true;
			base.StartCoroutine(base.WaitToStartAmbientAudio());
		}
		else
		{
			this.gc.audioHandler.Play(this, "GasSpawn");
		}
	}

	private void UNetVersion()
	{
	}

	public string NetworkinitialContents
	{
		get
		{
			return this.initialContents;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.initialContents, 1048576U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.initialContents);
			return true;
		}
		bool flag2 = false;
		if ((base.syncVarDirtyBits & 1048576U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.initialContents);
		}
		if (!flag2)
		{
			writer.WritePackedUInt32(base.syncVarDirtyBits);
		}
		return flag2 || flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
		if (initialState)
		{
			this.initialContents = reader.ReadString();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.initialContents = reader.ReadString();
		}
	}
}
