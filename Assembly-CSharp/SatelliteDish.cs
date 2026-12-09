using System;
using System.Collections.Generic;
using UnityEngine;

public class SatelliteDish : ObjectReal
{
	private bool mustSpawnExplosionOnClients;

	private List<int> chunksAffected = new List<int>();

	public bool adjustedSatellite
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

	public bool broadcasted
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

	public bool broadcastedHappy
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

	public void SetVars()
	{
		base.damageThreshold = 30;
		this.customShadow = true;
		base.fireProof = true;
		this.electronic = true;
		this.canChargeRobot = true;
		this.canExplosiveStimulate = true;
		this.dontDestroyImmediateOnClient = true;
		base.interactable = true;
		this.aimAtObject = true;
		base.hackable = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.chunksAffected.Clear();
		this.mustSpawnExplosionOnClients = false;
		if (this.adjustedSatellite)
		{
			this.adjustedSatellite = false;
		}
		if (this.broadcasted)
		{
			this.broadcasted = false;
		}
		if (this.broadcastedHappy)
		{
			this.broadcastedHappy = false;
		}
	}

	public override void CheckSaveWorldData()
	{
		if (this.streamingModified || !base.hackable || this.adjustedSatellite || this.broadcasted || this.broadcastedHappy)
		{
			this.gc.saveLoadStreaming.UpdateTileObject(this);
			return;
		}
		base.CheckSaveWorldData();
	}

	public override void SaveWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.SaveWorldData(worldData, elementPosition);
		worldData.boolList[elementPosition] = base.hackable;
		worldData.boolList2[elementPosition] = this.adjustedSatellite;
		worldData.boolList3[elementPosition] = this.broadcasted;
		worldData.boolList4[elementPosition] = this.broadcastedHappy;
	}

	public override void LoadWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.LoadWorldData(worldData, elementPosition);
		base.hackable = worldData.boolList[elementPosition];
		this.adjustedSatellite = worldData.boolList2[elementPosition];
		this.broadcasted = worldData.boolList3[elementPosition];
		this.broadcastedHappy = worldData.boolList4[elementPosition];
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
		if (!this.gc.streamingWorld)
		{
			this.spr.transform.localPosition = new Vector3(0f, 0.16f, 0f);
			this.objectCollider.offset = new Vector2(0f, 0.04f);
			this.objectCollider.size = new Vector2(0.96f, 0.32f);
		}
		base.MinimapDisplay();
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		base.ShowObjectButtons();
	}

	public override void InteractFar(Agent agent)
	{
		base.InteractFar(agent);
		if (!base.isBroken() && !this.tempNoOperating)
		{
			base.HackObject(agent);
		}
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (base.functional)
		{
			base.functional = false;
			base.DestroyLightReal();
		}
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			if (!this.adjustedSatellite)
			{
				this.buttons.Add("AdjustSatellite");
			}
			if ((this.interactingAgent.oma.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				this.buttons.Add("HackExplode");
				return;
			}
		}
		else if (this.interactingAgent.inventory.HasItem("Wrench") && !this.adjustedSatellite)
		{
			if (!this.startedFlashing)
			{
				this.buttons.Add("UseWrenchToAdjustSatellite");
				this.buttonsExtra.Add(" (" + this.interactingAgent.inventory.FindItem("Wrench").invItemCount.ToString() + ") -30");
				return;
			}
		}
		else
		{
			this.interactingAgent.SayDialogue("CantOperateSatelliteDish");
		}
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (buttonText == "AdjustSatellite")
			{
				this.AdjustSatellite(this.interactingAgent);
				base.StopInteraction();
				return;
			}
			if (buttonText == "UseWrenchToAdjustSatellite")
			{
				base.StartCoroutine(base.Operating(this.interactingAgent, this.interactingAgent.inventory.FindItem("Wrench"), 2f, true, "Tampering"));
				return;
			}
		}
		base.StopInteraction();
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (!(myAction == "UseWrenchToAdjustSatellite"))
			{
				if (!(myAction == "AdjustSatellite"))
				{
					if (!(myAction == "SatelliteBroadcast"))
					{
						if (myAction == "SatelliteBroadcastHappy")
						{
							this.SatelliteBroadcastHappy();
						}
					}
					else
					{
						this.SatelliteBroadcast();
					}
				}
				else
				{
					this.AdjustSatellite(causerAgent);
				}
			}
			else
			{
				this.UseWrenchToAdjustSatellite();
			}
		}
		this.noMoreObjectActions = false;
	}

	public override void FinishedOperating()
	{
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			base.ShowObjectButtons();
			return;
		}
		string invItemName = this.operatingItem.invItemName;
		if (invItemName != null && invItemName == "Wrench")
		{
			this.UseWrenchToAdjustSatellite();
			base.StopInteraction();
		}
	}

	public void UseWrenchToAdjustSatellite()
	{
		if (this.gc.serverPlayer)
		{
			this.AdjustSatellite(this.interactingAgent);
			this.interactingAgent.inventory.SubtractFromItemCount(this.interactingAgent.inventory.FindItem("Wrench"), 30);
			this.interactingAgent.skillPoints.AddPoints("TamperSatelliteDishPoints");
			this.gc.playerAgent.SetCheckUseWithItemsAgain(this);
			return;
		}
		this.interactingAgent.inventory.SubtractFromItemCount(this.interactingAgent.inventory.FindItem("Wrench"), 30);
		this.gc.playerAgent.SetCheckUseWithItemsAgain(this);
		this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "UseWrenchToAdjustSatellite");
	}

	public void AdjustSatellite(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			this.gc.audioHandler.Play(this, "SatelliteAdjust");
			this.adjustedSatellite = true;
			if ((!causerAgent.oma.superSpecialAbility || !(causerAgent.agentName == "Hacker")) && !causerAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				base.hackable = false;
			}
			base.interactable = false;
			return;
		}
		this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "AdjustSatellite");
	}

	public void SatelliteBroadcast()
	{
		if (this.gc.serverPlayer)
		{
			if (this.adjustedSatellite)
			{
				Vector3 vector = Vector3.zero;
				Vector3 vector2 = new Vector3(this.tr.position.x, this.tr.position.y - 0.64f, this.tr.position.z);
				Vector3 vector3 = new Vector3(this.tr.position.x, this.tr.position.y + 0.64f, this.tr.position.z);
				Vector3 vector4 = new Vector3(this.tr.position.x + 0.64f, this.tr.position.y, this.tr.position.z);
				Vector3 vector5 = new Vector3(this.tr.position.x - 0.64f, this.tr.position.y, this.tr.position.z);
				TileData tileData = this.gc.tileInfo.GetTileData(vector2);
				TileData tileData2 = this.gc.tileInfo.GetTileData(vector3);
				TileData tileData3 = this.gc.tileInfo.GetTileData(vector4);
				TileData tileData4 = this.gc.tileInfo.GetTileData(vector5);
				if (tileData.wallMaterial == wallMaterialType.None)
				{
					vector = vector2;
				}
				else if (tileData2.wallMaterial == wallMaterialType.None)
				{
					vector = vector3;
				}
				else if (tileData3.wallMaterial == wallMaterialType.None)
				{
					vector = vector4;
				}
				else if (tileData4.wallMaterial == wallMaterialType.None)
				{
					vector = vector5;
				}
				this.gc.spawnerMain.SpawnAgent(vector, this, "Alien", "SatelliteDish", null);
				this.gc.unlocks.DoUnlockEarly("FoundAlien", "Extra");
				if (this.gc.multiplayerMode)
				{
					this.gc.playerAgent.objectMult.CallRpcUnlockAllEarly("FoundAlien", "Extra");
				}
			}
			this.broadcasted = true;
			this.gc.audioHandler.Play(this, "SatelliteBroadcast");
			return;
		}
		this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "SatelliteBroadcast");
		this.broadcasted = true;
	}

	public void SatelliteBroadcastHappy()
	{
		if (this.gc.serverPlayer)
		{
			float num = 15.36f;
			this.AddAffectedChunk(new Vector2(this.tr.position.x, this.tr.position.y));
			this.AddAffectedChunk(new Vector2(this.tr.position.x + num, this.tr.position.y + num));
			this.AddAffectedChunk(new Vector2(this.tr.position.x + num, this.tr.position.y - num));
			this.AddAffectedChunk(new Vector2(this.tr.position.x - num, this.tr.position.y + num));
			this.AddAffectedChunk(new Vector2(this.tr.position.x - num, this.tr.position.y - num));
			this.AddAffectedChunk(new Vector2(this.tr.position.x + num, this.tr.position.y + 8f));
			this.AddAffectedChunk(new Vector2(this.tr.position.x + num, this.tr.position.y - 8f));
			this.AddAffectedChunk(new Vector2(this.tr.position.x - num, this.tr.position.y + 8f));
			this.AddAffectedChunk(new Vector2(this.tr.position.x - num, this.tr.position.y - 8f));
			this.AddAffectedChunk(new Vector2(this.tr.position.x + 8f, this.tr.position.y + num));
			this.AddAffectedChunk(new Vector2(this.tr.position.x - 8f, this.tr.position.y + num));
			this.AddAffectedChunk(new Vector2(this.tr.position.x + 8f, this.tr.position.y - num));
			this.AddAffectedChunk(new Vector2(this.tr.position.x - 8f, this.tr.position.y - num));
			for (int i = 0; i < this.chunksAffected.Count; i++)
			{
				List<Agent> agentList = this.gc.agentList;
				for (int j = 0; j < agentList.Count; j++)
				{
					Agent agent = agentList[j];
					if (agent.startingChunk == this.chunksAffected[i])
					{
						this.MakeAgentHappy(agent);
					}
				}
			}
			for (int k = 0; k < this.gc.activeBrainAgentList.Count; k++)
			{
				Agent agent2 = this.gc.activeBrainAgentList[k];
				if (agent2.startingChunk == 0 && Vector2.Distance(agent2.curPosition, this.curPosition) < 24f)
				{
					this.MakeAgentHappy(agent2);
				}
			}
			this.broadcastedHappy = true;
			this.gc.audioHandler.Play(this, "SatelliteBroadcast");
			return;
		}
		this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "SatelliteBroadcastHappy");
		this.broadcastedHappy = true;
	}

	public void MakeAgentHappy(Agent myAgent)
	{
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if ((agent.isPlayer != 0 || agent.hasEmployer) && myAgent.relationships.GetRel(agent) != "Hateful" && myAgent.relationships.GetRel(agent) != "Aligned" && myAgent.relationships.GetRel(agent) != "Loyal")
			{
				myAgent.relationships.SetRel(agent, "Friendly");
			}
		}
	}

	public void AddAffectedChunk(Vector2 myPos)
	{
		int chunkID = this.gc.tileInfo.GetTileData(new Vector2(myPos.x, myPos.y)).chunkID;
		if (!this.chunksAffected.Contains(chunkID) && chunkID != 0)
		{
			this.chunksAffected.Add(chunkID);
		}
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override bool playerHasUsableItem(InvItem myItem)
	{
		return myItem.invItemName == "Wrench";
	}
}
