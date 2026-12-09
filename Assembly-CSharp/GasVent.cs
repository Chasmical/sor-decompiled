using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class GasVent : ObjectReal
{
	[SyncVar]
	public bool releasedGas;

	[SyncVar]
	public bool stoppedGas;

	[SyncVar]
	public bool constantSpew;

	public List<string> contents = new List<string>();

	[SyncVar]
	public string initialContents;

	public InvItem syringe;

	public bool fumigationSelected;

	public void SetVars()
	{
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

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.NetworkreleasedGas = false;
		this.NetworkstoppedGas = false;
		this.NetworkconstantSpew = false;
		this.contents = new List<string>();
		this.NetworkinitialContents = string.Empty;
		this.syringe = null;
		this.fumigationSelected = false;
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
	}

	protected override void Start()
	{
		base.Start();
		TileData tileData = this.gc.tileInfo.GetTileData(this.tr.position);
		if ((tileData.dangerousToWalk || tileData.conveyorBelt || tileData.hole) && this.gc.serverPlayer)
		{
			base.RemoveMe();
			return;
		}
		if (!this.go.activeSelf)
		{
			this.go.SetActive(true);
		}
		base.StartCoroutine(this.StartLate());
	}

	private IEnumerator StartLate()
	{
		while (!this.gc.loadLevel.startedSetupMore)
		{
			yield return null;
		}
		if (this.gc.serverPlayer && !this.fumigationSelected && this.gc.levelTheme == 1 && (this.startingChunkReal.description == "Hideout" || this.startingChunkReal.description == "Factory"))
		{
			global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID);
			string text = this.gc.rnd.RandomSelect("FumigatingHideout", "Scenarios");
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				if (this.gc.objectRealList[i].objectName == "GasVent" && this.gc.objectRealList[i].startingChunk == this.startingChunk)
				{
					GasVent gasVent = (GasVent)this.gc.objectRealList[i];
					if (text == "Yes")
					{
						gasVent.NetworkconstantSpew = true;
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
		if (this.constantSpew && this.gc.serverPlayer)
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
				global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID);
				this.NetworkinitialContents = this.gc.Choose<string>("Poisoned", "Slow", new string[] { "Acid", "Weak", "Confused" });
				this.contents.Add(this.initialContents);
				for (int l = 0; l < this.gc.agentList.Count; l++)
				{
					if (this.gc.agentList[l].startingChunk == this.startingChunk)
					{
						if (this.gc.agentList[l].inventory.equippedArmorHead != null)
						{
							InvItem invItem = this.gc.agentList[l].inventory.FindItem(this.gc.agentList[l].inventory.equippedArmorHead.invItemName);
							this.gc.agentList[l].inventory.DestroyItem(invItem);
							InvItem invItem2 = new InvItem();
							invItem2.invItemName = "GasMask";
							invItem2.SetupDetails(false);
							invItem2.invItemCount = invItem2.initCount;
							this.gc.agentList[l].inventory.EquipArmorHead(invItem2);
						}
						else
						{
							this.gc.agentList[l].inventory.startingHeadPiece = "GasMask";
							this.gc.agentList[l].inventory.AddStartingHeadPiece2("GasMask");
						}
					}
				}
			}
			this.NetworkreleasedGas = true;
			this.Operate(null);
		}
		yield break;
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
			this.gc.objectRealList.Remove(this);
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
		yield break;
	}

	public override void Trap(Agent myAgent)
	{
		base.Trap(myAgent);
		this.contents.Add("Poisoned");
		this.NetworkreleasedGas = true;
		this.Operate(myAgent);
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
	}

	public void Operate(Agent myAgent)
	{
		Gas gas = this.gc.spawnerMain.SpawnGas(this, this.tr.position, this.contents, myAgent);
		if (gas == null)
		{
			if (this.danger == null)
			{
				this.NetworkconstantSpew = false;
				this.NetworkreleasedGas = false;
				this.contents.Clear();
				this.NetworkinitialContents = string.Empty;
			}
		}
		else
		{
			gas.syringe = this.syringe;
			if (this.constantSpew)
			{
				gas.neverGoAway = true;
				base.StartCoroutine(base.WaitToStartAmbientAudio());
			}
			else
			{
				this.gc.audioHandler.Play(this, "GasSpawn");
			}
		}
	}

	public void TurnOffGas()
	{
		for (int i = 0; i < this.gc.gasesList.Count; i++)
		{
			if (this.gc.gasesList[i].sourceObject == this)
			{
				this.gc.gasesList[i].neverGoAway = false;
				this.gc.gasesList[i].StopGas();
				this.gc.gasesList[i].timeLeft = 0f;
			}
		}
		this.gc.audioHandler.Stop(this, this.ambientAudio);
		this.NetworkstoppedGas = true;
	}

	private void UNetVersion()
	{
	}

	public bool NetworkreleasedGas
	{
		get
		{
			return this.releasedGas;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.releasedGas, 1048576U);
		}
	}

	public bool NetworkstoppedGas
	{
		get
		{
			return this.stoppedGas;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.stoppedGas, 2097152U);
		}
	}

	public bool NetworkconstantSpew
	{
		get
		{
			return this.constantSpew;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.constantSpew, 4194304U);
		}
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
			base.SetSyncVar<string>(value, ref this.initialContents, 8388608U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.releasedGas);
			writer.Write(this.stoppedGas);
			writer.Write(this.constantSpew);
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
			writer.Write(this.releasedGas);
		}
		if ((base.syncVarDirtyBits & 2097152U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.stoppedGas);
		}
		if ((base.syncVarDirtyBits & 4194304U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.constantSpew);
		}
		if ((base.syncVarDirtyBits & 8388608U) != 0U)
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
			this.releasedGas = reader.ReadBoolean();
			this.stoppedGas = reader.ReadBoolean();
			this.constantSpew = reader.ReadBoolean();
			this.initialContents = reader.ReadString();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.releasedGas = reader.ReadBoolean();
		}
		if ((num & 2097152) != 0)
		{
			this.stoppedGas = reader.ReadBoolean();
		}
		if ((num & 4194304) != 0)
		{
			this.constantSpew = reader.ReadBoolean();
		}
		if ((num & 8388608) != 0)
		{
			this.initialContents = reader.ReadString();
		}
	}
}
