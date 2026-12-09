using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GasVent : ObjectReal
{
	public List<string> contents = new List<string>();

	public InvItem syringe;

	public bool fumigationSelected;

	public bool releasedGas
	{
		get
		{
			return this.ora.bool1;
		}
		set
		{
			this.ora.bool1 = value;
		}
	}

	public bool stoppedGas
	{
		get
		{
			return this.ora.bool2;
		}
		set
		{
			this.ora.bool2 = value;
		}
	}

	public bool constantSpew
	{
		get
		{
			return this.ora.bool3;
		}
		set
		{
			this.ora.bool3 = value;
		}
	}

	public string initialContents
	{
		get
		{
			return this.ora.objectString1;
		}
		set
		{
			this.ora.NetworkobjectString1 = value;
		}
	}

	public void SetVars()
	{
		this.OnFloor = true;
		base.interactable = false;
		this.bulletsCanPass = true;
		this.meleeCanPass = true;
		base.damageAccumulates = false;
		this.noInterest = true;
		base.noLight = true;
		base.fireProof = true;
		this.syringe = null;
		this.ambientAudio = "GasConstant";
		this.specialCaseAmbient = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.releasedGas)
		{
			this.releasedGas = false;
		}
		if (this.stoppedGas)
		{
			this.stoppedGas = false;
		}
		if (this.constantSpew)
		{
			this.constantSpew = false;
		}
		this.contents.Clear();
		if (this.initialContents != "")
		{
			this.initialContents = "";
		}
		this.syringe = null;
		this.fumigationSelected = false;
	}

	public override void CheckSaveWorldData()
	{
		if (this.streamingModified || (!this.releasedGas && this.constantSpew) || this.stoppedGas)
		{
			this.gc.saveLoadStreaming.UpdateTileObject(this);
			return;
		}
		base.CheckSaveWorldData();
	}

	public override void SaveWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.SaveWorldData(worldData, elementPosition);
		worldData.boolList[elementPosition] = this.releasedGas;
		worldData.boolList2[elementPosition] = this.stoppedGas;
	}

	public override void LoadWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.LoadWorldData(worldData, elementPosition);
		this.releasedGas = worldData.boolList[elementPosition];
		this.stoppedGas = worldData.boolList2[elementPosition];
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
		if (this.gc.streamingWorld)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else
		{
			while (!this.gc.loadLevel.startedSetupMore)
			{
				yield return null;
			}
		}
		if (this.gc.serverPlayer && !this.fumigationSelected && this.gc.levelTheme == 1 && (this.startingChunkReal.description == "Hideout" || this.startingChunkReal.description == "Factory"))
		{
			if (this.gc.streamingWorld)
			{
				global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.streamingChunkObjectID);
			}
			else
			{
				global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID);
			}
			string text = this.gc.rnd.RandomSelect("FumigatingHideout", "Scenarios");
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				if (this.gc.objectRealList[i].objectName == "GasVent" && this.gc.objectRealList[i].startingChunk == base.startingChunk)
				{
					GasVent gasVent = (GasVent)this.gc.objectRealList[i];
					if (text == "Yes")
					{
						gasVent.constantSpew = true;
					}
					gasVent.fumigationSelected = true;
				}
			}
			if (text == "Yes")
			{
				for (int j = 0; j < this.gc.objectRealList.Count; j++)
				{
					if ((this.gc.objectRealList[j].objectName == "Turret" || this.gc.objectRealList[j].objectName == "SecurityCam") && this.gc.objectRealList[j].startingChunk == base.startingChunk)
					{
						this.gc.objectRealList[j].RemoveMe();
					}
				}
			}
		}
		if (this.constantSpew && this.gc.serverPlayer)
		{
			bool flag = false;
			if (this.initialContents != "" && this.initialContents != null)
			{
				this.contents.Add(this.initialContents);
				flag = true;
			}
			else
			{
				for (int k = 0; k < this.gc.objectRealList.Count; k++)
				{
					if (this.gc.objectRealList[k].objectName == "GasVent" && this.gc.objectRealList[k].startingChunk == base.startingChunk)
					{
						GasVent gasVent2 = (GasVent)this.gc.objectRealList[k];
						if (gasVent2.initialContents != "" && gasVent2.initialContents != null)
						{
							this.contents.Add(gasVent2.initialContents);
							flag = true;
						}
					}
				}
			}
			if (!flag)
			{
				if (this.gc.streamingWorld)
				{
					global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.streamingChunkObjectID);
				}
				else
				{
					global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID);
				}
				this.initialContents = this.gc.Choose<string>("Poisoned", "Slow", new string[] { "Acid", "Weak", "Confused" });
				this.contents.Add(this.initialContents);
				for (int l = 0; l < this.gc.agentList.Count; l++)
				{
					if (this.gc.agentList[l].startingChunk == base.startingChunk)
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
			this.releasedGas = true;
			this.Operate(null);
		}
		yield break;
	}

	protected IEnumerator RemoveIfNoAirConditioner()
	{
		if (this.gc.streamingWorld)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else
		{
			do
			{
				yield return null;
			}
			while (!this.gc.loadComplete);
		}
		bool flag = true;
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			if (this.gc.objectRealList[i].startingChunk == base.startingChunk && (this.gc.objectRealList[i].objectName == "AirConditioner" || this.gc.objectRealList[i].objectName == "Computer"))
			{
				flag = false;
			}
		}
		if (flag)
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
		if (gas == null)
		{
			if (this.danger == null)
			{
				this.constantSpew = false;
				this.releasedGas = false;
				this.contents.Clear();
				this.initialContents = "";
				return;
			}
		}
		else
		{
			gas.syringe = this.syringe;
			if (this.constantSpew)
			{
				gas.neverGoAway = true;
				base.StartCoroutine(base.WaitToStartAmbientAudio());
				return;
			}
			this.gc.audioHandler.Play(this, "GasSpawn");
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
		this.constantSpew = false;
		this.gc.audioHandler.Stop(this, this.ambientAudio);
		this.stoppedGas = true;
	}
}
