using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class AlarmButton : ObjectReal
{
	[SyncVar]
	public bool switchOn;

	[SyncVar]
	public int numSpawns;

	[SyncVar]
	public bool hacked;

	public bool noLockdown;

	public static float lockdownTimer;

	public static float lockdownTimerBig;

	public static float lockdownTimerCooldown;

	public bool endLockDownGoing;

	public bool keepGoing;

	public bool firstTick;

	public bool mustKeepGoing;

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		base.NetworkdamageThreshold = 30;
		this.usable = true;
		this.customShadow = true;
		this.animates = true;
		this.pickUppable = false;
		base.Networkhackable = true;
		this.noStrikesIfDestroyed = true;
		AlarmButton.lockdownTimer = 7.5f;
		AlarmButton.lockdownTimerBig = 40f;
		AlarmButton.lockdownTimerCooldown = 0f;
		base.StartCoroutine(this.RemoveIfNoPoliceBox());
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.NetworkswitchOn = false;
		this.NetworknumSpawns = 0;
		this.noLockdown = false;
		this.Networkhacked = false;
		this.endLockDownGoing = false;
		this.keepGoing = false;
		this.firstTick = false;
		this.mustKeepGoing = false;
		base.StopAllCoroutines();
		base.CancelInvoke();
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

	private IEnumerator RemoveIfNoPoliceBox()
	{
		do
		{
			yield return null;
		}
		while (!this.gc.loadComplete);
		bool foundPoliceBox = false;
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			ObjectReal objectReal = this.gc.objectRealList[i];
			if (objectReal.objectName == "PoliceBox" && objectReal.curTileData.lockdownZone == this.curTileData.lockdownZone)
			{
				foundPoliceBox = true;
				break;
			}
		}
		if (!foundPoliceBox)
		{
			this.noLockdown = true;
		}
		yield break;
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		if (!base.isBroken())
		{
			this.lastHitByAgent = this.interactingAgent;
			if (agent.upperCrusty || this.hacked)
			{
				this.ToggleSwitch(this.interactingAgent, null);
			}
			else
			{
				base.Say("CantUseAlarmButton");
			}
			base.StopInteraction();
		}
	}

	public override void InteractFar(Agent agent)
	{
		base.InteractFar(agent);
		if (!base.isBroken())
		{
			base.HackObject(agent);
		}
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			if (!this.hacked)
			{
				this.buttons.Add("AllAccessAlarmButton");
			}
			if ((this.interactingAgent.objectMultExtraVars.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				this.buttons.Add("HackExplode");
			}
		}
	}

	public override void FinishedOperating()
	{
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			base.ShowObjectButtons();
		}
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (buttonText == "AllAccessAlarmButton")
			{
				if ((!this.interactingAgent.objectMultExtraVars.superSpecialAbility || !(this.interactingAgent.agentName == "Hacker")) && !this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
				{
					base.Networkhackable = false;
				}
				this.Networkhacked = true;
				base.StopInteraction();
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
			if (!(myAction == "ToggleSwitch"))
			{
				if (!(myAction == "DoLockdown"))
				{
					if (myAction == "EndLockdown")
					{
						if (!this.gc.serverPlayer)
						{
							this.EndLockdown();
						}
					}
				}
				else if (!this.gc.serverPlayer)
				{
					this.DoLockdown();
				}
			}
			else
			{
				this.ToggleSwitch(this.interactingAgent, null);
			}
		}
		this.noMoreObjectActions = false;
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

	public void DetermineCloserAgent()
	{
		if (this.lastHitByAgent == null)
		{
			float num = 100000f;
			this.lastHitByAgent = this.gc.playerAgent;
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				float num2 = Vector2.Distance(this.gc.playerAgentList[i].tr.position, this.tr.position);
				if (num2 < num && !this.gc.playerAgentList[i].ghost && !this.gc.playerAgentList[i].dead)
				{
					num = num2;
					this.lastHitByAgent = this.gc.playerAgentList[i];
				}
			}
		}
	}

	public void ToggleSwitch(Agent causerAgent, Agent criminal)
	{
		if (this.gc.serverPlayer)
		{
			if (causerAgent.isPlayer != 0)
			{
				bool flag = false;
				if (causerAgent.hasProtector)
				{
					flag = true;
				}
				if (flag)
				{
					base.Say("AlarmAlreadyActive");
					base.StopInteraction();
				}
				else
				{
					this.gc.audioHandler.Play(this, "AlarmButton");
					this.SpawnEnforcer(causerAgent, criminal);
					this.NetworknumSpawns = this.numSpawns + 1;
					if (this.numSpawns >= 8)
					{
						this.MakeNonFunctional(causerAgent);
					}
				}
			}
			else if (!this.switchOn)
			{
				if (!this.switchOn)
				{
					base.StartCoroutine(this.SetSwitchOn());
				}
				if (!this.destroyed || this.destroying)
				{
					this.gc.audioHandler.Play(this, "AlarmButton");
				}
				if (this.functional)
				{
					base.StartCoroutine(this.WaitToBecomeActive());
					this.SpawnEnforcer(causerAgent, criminal);
				}
			}
			if (criminal != null && criminal.isPlayer != 0)
			{
				this.DoLockdown();
			}
		}
		else
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "ToggleSwitch");
		}
	}

	private IEnumerator SetSwitchOn()
	{
		this.NetworkswitchOn = true;
		yield return new WaitForSeconds(0.5f);
		this.NetworkswitchOn = false;
		yield break;
	}

	public void SpawnEnforcer(Agent causerAgent, Agent criminal)
	{
		ObjectReal objectReal = null;
		float num = 99999f;
		if (this.gc.levelTheme != 4)
		{
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				ObjectReal objectReal2 = this.gc.objectRealList[i];
				if (objectReal2.objectName == "PoliceBox")
				{
					float num2 = Vector2.Distance(objectReal2.tr.position, this.tr.position);
					if (num2 < num)
					{
						num = num2;
						objectReal = objectReal2;
					}
				}
			}
		}
		else if (this.gc.levelTheme == 4)
		{
			TileData tileData = this.gc.tileInfo.GetTileData(this.tr.position);
			for (int j = 0; j < this.gc.objectRealList.Count; j++)
			{
				ObjectReal objectReal3 = this.gc.objectRealList[j];
				TileData tileData2 = this.gc.tileInfo.GetTileData(objectReal3.tr.position);
				if (objectReal3.objectName == "PoliceBox" && (tileData2.lockdownZone == tileData.lockdownZone || this.noLockdown))
				{
					float num3 = Vector2.Distance(objectReal3.tr.position, this.tr.position);
					if (num3 < num)
					{
						num = num3;
						objectReal = objectReal3;
					}
				}
			}
		}
		if (objectReal != null && objectReal.functional)
		{
			PoliceBox policeBox = (PoliceBox)objectReal;
			this.gc.spawnerMain.SpawnEnforcer(criminal, causerAgent, policeBox, "PoliceBox", Vector3.zero);
		}
	}

	private IEnumerator WaitToBecomeActive()
	{
		for (;;)
		{
			yield return null;
		}
		yield break;
	}

	public override void NPCUseObject(Agent interactingNPC, PlayfieldObject extraObject)
	{
		base.NPCUseObject(interactingNPC, extraObject);
		if (!this.switchOn)
		{
			this.ToggleSwitch(interactingNPC, (Agent)extraObject);
		}
	}

	public void DoLockdown()
	{
		if (this.gc.levelTheme == 4)
		{
			if (AlarmButton.lockdownTimerCooldown > 0f)
			{
				return;
			}
			if (this.gc.serverPlayer)
			{
				if (this.gc.lockdown)
				{
					AlarmButton.lockdownTimer = 7.5f;
				}
				else
				{
					AlarmButton.lockdownTimer = 7.5f;
					AlarmButton.lockdownTimerBig = 40f;
					if (!this.noLockdown)
					{
						this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "DoLockdown");
					}
					this.endLockDownGoing = true;
					this.keepGoing = true;
					this.firstTick = true;
					this.mustKeepGoing = false;
					base.InvokeRepeating("EndLockdownCoroutine", 0.01f, 0.1f);
					if (!this.noLockdown)
					{
						for (int i = 0; i < this.gc.agentList.Count; i++)
						{
							if (this.gc.agentList[i].pathing == 1)
							{
								this.gc.agentList[i].pathfindingAI.rePath = true;
								this.gc.tileInfo.DoWandererRepath();
							}
						}
					}
				}
			}
			if (!this.noLockdown && this.gc.levelFeeling != "WarZone" && this.gc.levelFeeling != "Ooze" && this.gc.levelFeeling != "Riot" && this.gc.levelFeeling != "Zombies" && !this.gc.challenges.Contains("ZombieMutator") && !this.gc.lockdown)
			{
				this.gc.audioHandler.Play(this.gc.playerAgent, "LockdownWallUp");
				for (int j = 0; j < this.gc.lockdownWallList.Count; j++)
				{
					LockdownWall lockdownWall = this.gc.lockdownWallList[j];
					lockdownWall.SetWallUpAnim();
				}
			}
			if (this.gc.serverPlayer)
			{
				int prison = this.gc.tileInfo.GetTileData(this.tr.position).prison;
				for (int k = 0; k < this.gc.objectRealList.Count; k++)
				{
					ObjectReal objectReal = this.gc.objectRealList[k];
					if (objectReal.startingChunk == this.startingChunk && objectReal.objectName == "Door" && prison != 0 && prison == this.gc.tileInfo.GetTileData(objectReal.tr.position).prison)
					{
						bool flag = true;
						for (int l = 0; l < this.gc.agentList.Count; l++)
						{
							Agent agent = this.gc.agentList[l];
							if (agent.curTileData.prison == prison && agent.curTileData.chunkID == this.startingChunk && (agent.ownerID != this.owner || agent.startingChunk != this.startingChunk) && !agent.upperCrusty)
							{
								flag = false;
							}
						}
						if (flag)
						{
							Door door = (Door)objectReal;
							door.CloseDoor(null);
						}
					}
				}
			}
		}
	}

	public void EndLockdownCoroutine()
	{
		AlarmButton.lockdownTimer -= 0.1f;
		AlarmButton.lockdownTimerBig -= 0.1f;
		this.keepGoing = false;
		if (this.mustKeepGoing)
		{
			this.keepGoing = true;
		}
		else
		{
			List<Agent> agentList = this.gc.agentList;
			for (int i = 0; i < agentList.Count; i++)
			{
				Agent agent = agentList[i];
				if (agent.agentName == "Cop2" && agent.investigation != 4 && agent.investigation != 0 && !agent.dead)
				{
					if ((AlarmButton.lockdownTimer > 0f && AlarmButton.lockdownTimerBig > 0f) || agent.inCombatRecently)
					{
						this.keepGoing = true;
						break;
					}
					agent.investigation = 6;
				}
			}
		}
		if (this.firstTick)
		{
			if (!this.keepGoing)
			{
				this.mustKeepGoing = true;
				this.keepGoing = true;
			}
			this.firstTick = false;
		}
		if (!this.keepGoing || AlarmButton.lockdownTimer <= 0f || AlarmButton.lockdownTimerBig <= 0f)
		{
			base.CancelInvoke();
			this.EndLockdown();
			this.keepGoing = false;
			this.firstTick = false;
			this.mustKeepGoing = false;
		}
	}

	public void EndLockdown()
	{
		if (AlarmButton.lockdownTimerBig <= 0f)
		{
			base.StartCoroutine(this.LockdownCooldown());
		}
		if (this.gc.levelTheme == 4)
		{
			if (this.gc.serverPlayer)
			{
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "EndLockdown");
			}
			if (!this.noLockdown)
			{
				for (int i = 0; i < this.gc.agentList.Count; i++)
				{
					if (this.gc.agentList[i].pathing == 1)
					{
						this.gc.agentList[i].pathfindingAI.rePath = true;
						this.gc.tileInfo.DoWandererRepath();
					}
				}
			}
			if (this.gc.lockdown)
			{
				this.gc.audioHandler.Play(this.gc.playerAgent, "LockdownWallDown");
			}
			for (int j = 0; j < this.gc.lockdownWallList.Count; j++)
			{
				LockdownWall lockdownWall = this.gc.lockdownWallList[j];
				if (lockdownWall.objectCollider.enabled)
				{
					lockdownWall.SetWallDownAnim();
				}
			}
			for (int k = 0; k < this.gc.objectRealListWithDestroyed.Count; k++)
			{
				ObjectReal objectReal = this.gc.objectRealListWithDestroyed[k];
				if (objectReal.objectName == "AlarmButton" && objectReal != null)
				{
					int prison = this.gc.tileInfo.GetTileData(objectReal.tr.position).prison;
					for (int l = 0; l < this.gc.objectRealList.Count; l++)
					{
						ObjectReal objectReal2 = this.gc.objectRealList[l];
						if (objectReal2.startingChunk == objectReal.startingChunk && objectReal2.objectName == "Door" && prison != 0 && prison == this.gc.tileInfo.GetTileData(objectReal2.tr.position).prison)
						{
							Door door = (Door)objectReal2;
							door.OpenDoor(null);
						}
					}
				}
			}
			base.StartCoroutine(this.JustEndedLockdown());
		}
	}

	private IEnumerator LockdownCooldown()
	{
		AlarmButton.lockdownTimerCooldown = 5f;
		while (AlarmButton.lockdownTimerCooldown > 0f)
		{
			AlarmButton.lockdownTimerCooldown -= 0.1f;
			if (!this.gc.loadComplete)
			{
				AlarmButton.lockdownTimerCooldown = 0f;
			}
			yield return new WaitForSeconds(0.1f);
		}
		AlarmButton.lockdownTimerCooldown = 0f;
		yield break;
	}

	private IEnumerator JustEndedLockdown()
	{
		this.gc.justEndedLockdown = true;
		yield return new WaitForSeconds(0.4f);
		this.gc.justEndedLockdown = false;
		yield break;
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		if (this.gc.serverPlayer && !this.hackExploding)
		{
			this.gc.audioHandler.Play(this, "AlarmButton");
			this.SpawnEnforcer(this.lastHitByAgent, this.lastHitByAgent);
			if (this.lastHitByAgent != null && this.lastHitByAgent.isPlayer != 0)
			{
				this.DoLockdown();
			}
		}
		base.DestroyMe(damagerObject);
	}

	public override bool playerHasUsableItem(InvItem myItem)
	{
		return myItem.canBeUsedOnComputer;
	}

	private void UNetVersion()
	{
	}

	public bool NetworkswitchOn
	{
		get
		{
			return this.switchOn;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.switchOn, 1048576U);
		}
	}

	public int NetworknumSpawns
	{
		get
		{
			return this.numSpawns;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.numSpawns, 2097152U);
		}
	}

	public bool Networkhacked
	{
		get
		{
			return this.hacked;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.hacked, 4194304U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.switchOn);
			writer.WritePackedUInt32((uint)this.numSpawns);
			writer.Write(this.hacked);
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
			writer.Write(this.switchOn);
		}
		if ((base.syncVarDirtyBits & 2097152U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt32((uint)this.numSpawns);
		}
		if ((base.syncVarDirtyBits & 4194304U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.hacked);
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
			this.switchOn = reader.ReadBoolean();
			this.numSpawns = (int)reader.ReadPackedUInt32();
			this.hacked = reader.ReadBoolean();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.switchOn = reader.ReadBoolean();
		}
		if ((num & 2097152) != 0)
		{
			this.numSpawns = (int)reader.ReadPackedUInt32();
		}
		if ((num & 4194304) != 0)
		{
			this.hacked = reader.ReadBoolean();
		}
	}
}
