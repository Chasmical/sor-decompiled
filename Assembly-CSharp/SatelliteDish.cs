using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class SatelliteDish : ObjectReal
{
	[SyncVar]
	public bool adjustedSatellite;

	[SyncVar]
	public bool broadcasted;

	[SyncVar]
	public bool broadcastedHappy;

	private bool mustSpawnExplosionOnClients;

	private List<int> chunksAffected = new List<int>();

	public void SetVars()
	{
		base.NetworkdamageThreshold = 30;
		this.customShadow = true;
		base.NetworkfireProof = true;
		this.electronic = true;
		this.dontDestroyImmediateOnClient = true;
		base.Networkinteractable = true;
		this.aimAtObject = true;
		base.Networkhackable = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.chunksAffected = new List<int>();
		this.mustSpawnExplosionOnClients = false;
		this.NetworkadjustedSatellite = false;
		this.Networkbroadcasted = false;
		this.NetworkbroadcastedHappy = false;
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
		this.spr.transform.position = new Vector3(this.spr.transform.position.x, this.spr.transform.position.y + 0.16f, this.spr.transform.position.z);
		this.objectCollider.offset = new Vector2(0f, 0.04f);
		this.objectCollider.size = new Vector2(0.96f, 0.32f);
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
		if (!base.isBroken())
		{
			base.HackObject(agent);
		}
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (this.functional)
		{
			base.Networkfunctional = false;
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
			if ((this.interactingAgent.objectMultExtraVars.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				this.buttons.Add("HackExplode");
			}
		}
		else if (this.interactingAgent.inventory.HasItem("Wrench") && !this.adjustedSatellite)
		{
			if (!this.startedFlashing)
			{
				this.buttons.Add("UseWrenchToAdjustSatellite");
				this.buttonsExtra.Add(" (" + this.interactingAgent.inventory.FindItem("Wrench").invItemCount + ") -30");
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
					this.AdjustSatellite(this.interactingAgent);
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
		}
		else
		{
			string invItemName = this.operatingItem.invItemName;
			if (invItemName != null)
			{
				if (invItemName == "Wrench")
				{
					this.UseWrenchToAdjustSatellite();
					base.StopInteraction();
				}
			}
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
		}
		else
		{
			this.gc.playerAgent.SetCheckUseWithItemsAgain(this);
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "UseWrenchToAdjustSatellite");
		}
	}

	public void AdjustSatellite(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			this.gc.audioHandler.Play(this, "SatelliteAdjust");
			this.NetworkadjustedSatellite = true;
			if ((!causerAgent.objectMultExtraVars.superSpecialAbility || !(causerAgent.agentName == "Hacker")) && !causerAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				base.Networkhackable = false;
			}
			base.Networkinteractable = false;
		}
		else
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "AdjustSatellite");
		}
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
				Agent agent = this.gc.spawnerMain.SpawnAgent(vector, this, "Alien", "SatelliteDish", null);
				this.gc.unlocks.DoUnlockEarly("FoundAlien", "Extra");
				if (this.gc.multiplayerMode)
				{
					this.gc.playerAgent.objectMult.CallRpcUnlockAllEarly("FoundAlien", "Extra");
				}
			}
			this.Networkbroadcasted = true;
			this.gc.audioHandler.Play(this, "SatelliteBroadcast");
		}
		else
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "SatelliteBroadcast");
			this.Networkbroadcasted = true;
		}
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
			this.NetworkbroadcastedHappy = true;
			this.gc.audioHandler.Play(this, "SatelliteBroadcast");
		}
		else
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "SatelliteBroadcastHappy");
			this.NetworkbroadcastedHappy = true;
		}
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
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override bool playerHasUsableItem(InvItem myItem)
	{
		return myItem.invItemName == "Wrench";
	}

	private void UNetVersion()
	{
	}

	public bool NetworkadjustedSatellite
	{
		get
		{
			return this.adjustedSatellite;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.adjustedSatellite, 1048576U);
		}
	}

	public bool Networkbroadcasted
	{
		get
		{
			return this.broadcasted;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.broadcasted, 2097152U);
		}
	}

	public bool NetworkbroadcastedHappy
	{
		get
		{
			return this.broadcastedHappy;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.broadcastedHappy, 4194304U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.adjustedSatellite);
			writer.Write(this.broadcasted);
			writer.Write(this.broadcastedHappy);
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
			writer.Write(this.adjustedSatellite);
		}
		if ((base.syncVarDirtyBits & 2097152U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.broadcasted);
		}
		if ((base.syncVarDirtyBits & 4194304U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.broadcastedHappy);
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
			this.adjustedSatellite = reader.ReadBoolean();
			this.broadcasted = reader.ReadBoolean();
			this.broadcastedHappy = reader.ReadBoolean();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.adjustedSatellite = reader.ReadBoolean();
		}
		if ((num & 2097152) != 0)
		{
			this.broadcasted = reader.ReadBoolean();
		}
		if ((num & 4194304) != 0)
		{
			this.broadcastedHappy = reader.ReadBoolean();
		}
	}
}
