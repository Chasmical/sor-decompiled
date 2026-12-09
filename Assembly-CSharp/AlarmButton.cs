using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlarmButton : ObjectReal
{
	public bool noLockdown;

	public static float lockdownTimer;

	public static float lockdownTimerBig;

	public static float lockdownTimerCooldown;

	public bool endLockDownGoing;

	public bool keepGoing;

	public bool firstTick;

	public bool mustKeepGoing;

	public bool switchOn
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

	public int numSpawns
	{
		get
		{
			return this.ora.objectInt1;
		}
		set
		{
			this.ora.objectInt1 = value;
		}
	}

	public bool hacked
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

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		base.damageThreshold = 30;
		this.usable = true;
		this.customShadow = true;
		this.animates = true;
		this.pickUppable = false;
		base.hackable = true;
		this.noStrikesIfDestroyed = true;
		this.electronic = true;
		AlarmButton.lockdownTimer = 7.5f;
		AlarmButton.lockdownTimerBig = 40f;
		AlarmButton.lockdownTimerCooldown = 0f;
		base.StartCoroutine(this.RemoveIfNoPoliceBox());
	}

	public override void CheckSaveWorldData()
	{
		if (this.streamingModified || this.switchOn || this.numSpawns != 0 || this.hacked)
		{
			this.gc.saveLoadStreaming.UpdateTileObject(this);
			return;
		}
		base.CheckSaveWorldData();
	}

	public override void SaveWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.SaveWorldData(worldData, elementPosition);
		worldData.boolList[elementPosition] = this.switchOn;
		worldData.intList[elementPosition] = this.numSpawns;
		worldData.boolList2[elementPosition] = this.hacked;
	}

	public override void LoadWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.LoadWorldData(worldData, elementPosition);
		this.switchOn = worldData.boolList[elementPosition];
		this.numSpawns = worldData.intList[elementPosition];
		this.hacked = worldData.boolList2[elementPosition];
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.switchOn)
		{
			this.switchOn = false;
		}
		if (this.numSpawns != 0)
		{
			this.numSpawns = 0;
		}
		this.noLockdown = false;
		if (this.hacked)
		{
			this.hacked = false;
		}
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
		bool flag = false;
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			ObjectReal objectReal = this.gc.objectRealList[i];
			if (objectReal.objectName == "PoliceBox" && objectReal.curTileData.lockdownZone == this.curTileData.lockdownZone)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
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
		if (!base.isBroken() && !this.tempNoOperating)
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
			if ((this.interactingAgent.oma.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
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
		if (buttonText != null && buttonText == "AllAccessAlarmButton")
		{
			if ((!this.interactingAgent.oma.superSpecialAbility || !(this.interactingAgent.agentName == "Hacker")) && !this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				base.hackable = false;
			}
			this.hacked = true;
			if (!this.gc.serverPlayer)
			{
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "AllAccess");
			}
			base.StopInteraction();
			return;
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
					if (!(myAction == "EndLockdown"))
					{
						if (myAction == "AllAccess")
						{
							if ((!causerAgent.oma.superSpecialAbility || !(causerAgent.agentName == "Hacker")) && !causerAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
							{
								base.hackable = false;
							}
							this.hacked = true;
						}
					}
					else if (!this.gc.serverPlayer)
					{
						this.EndLockdown();
					}
				}
				else if (!this.gc.serverPlayer)
				{
					this.DoLockdown(true);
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
		if (base.functional)
		{
			base.functional = false;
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
				else if (causerAgent.spawnedSupercops >= 3 && !this.gc.challenges.Contains("NoLimits"))
				{
					base.Say("AlarmLimitReached");
					base.StopInteraction();
				}
				else
				{
					this.gc.audioHandler.Play(this, "AlarmButton");
					this.SpawnEnforcer(causerAgent, criminal);
					int numSpawns = this.numSpawns;
					this.numSpawns = numSpawns + 1;
					if (causerAgent.localPlayer)
					{
						this.gc.unlocks.DoUnlock("SupercopsReplaceCops", "Challenge");
					}
					else if (this.gc.multiplayerMode && !causerAgent.localPlayer)
					{
						causerAgent.objectMult.CallRpcUnlock("SupercopsReplaceCops", "Challenge");
					}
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
				if (!base.destroyed || this.destroying)
				{
					this.gc.audioHandler.Play(this, "AlarmButton");
				}
				if (base.functional)
				{
					base.StartCoroutine(this.WaitToBecomeActive());
					this.SpawnEnforcer(causerAgent, criminal);
				}
				if (!this.destroying)
				{
					causerAgent.usedAlarmButton = true;
				}
			}
			if (criminal != null && criminal.isPlayer != 0)
			{
				this.DoLockdown(true);
				return;
			}
		}
		else
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "ToggleSwitch");
		}
	}

	private IEnumerator SetSwitchOn()
	{
		this.switchOn = true;
		yield return new WaitForSeconds(0.5f);
		this.switchOn = false;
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
				try
				{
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
				catch
				{
					string text = "Error in AlarmButton.SpawnEnforcer: ";
					ObjectReal objectReal3 = objectReal2;
					Debug.LogError(text + ((objectReal3 != null) ? objectReal3.ToString() : null));
				}
			}
		}
		else if (this.gc.levelTheme == 4 || this.gc.loadLevel.hasLockdownWalls)
		{
			TileData tileData = this.gc.tileInfo.GetTileData(this.tr.position);
			for (int j = 0; j < this.gc.objectRealList.Count; j++)
			{
				ObjectReal objectReal4 = this.gc.objectRealList[j];
				try
				{
					TileData tileData2 = this.gc.tileInfo.GetTileData(objectReal4.tr.position);
					if (objectReal4.objectName == "PoliceBox" && (tileData2.lockdownZone == tileData.lockdownZone || this.noLockdown))
					{
						float num3 = Vector2.Distance(objectReal4.tr.position, this.tr.position);
						if (num3 < num)
						{
							num = num3;
							objectReal = objectReal4;
						}
					}
				}
				catch
				{
					string text2 = "Error in AlarmButton.SpawnEnforcer 2: ";
					ObjectReal objectReal5 = objectReal4;
					Debug.LogError(text2 + ((objectReal5 != null) ? objectReal5.ToString() : null));
				}
			}
		}
		if (objectReal != null && objectReal.functional)
		{
			PoliceBox policeBox = (PoliceBox)objectReal;
			this.gc.spawnerMain.SpawnEnforcer(criminal, causerAgent, policeBox, "PoliceBox", Vector3.zero);
			if (causerAgent != null)
			{
				causerAgent.spawnedSupercops++;
			}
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

	public void DoLockdown(bool closePanicRoomDoors)
	{
		if (this.gc.levelTheme == 4 || this.gc.loadLevel.hasLockdownWalls)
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
					this.gc.lockdownWallList[j].SetWallUpAnim();
				}
			}
			if (this.gc.serverPlayer && closePanicRoomDoors)
			{
				int prison = this.gc.tileInfo.GetTileData(this.tr.position).prison;
				for (int k = 0; k < this.gc.objectRealList.Count; k++)
				{
					ObjectReal objectReal = this.gc.objectRealList[k];
					if (objectReal.startingChunk == base.startingChunk && objectReal.objectName == "Door" && prison != 0 && prison == this.gc.tileInfo.GetTileData(objectReal.tr.position).prison)
					{
						bool flag = true;
						for (int l = 0; l < this.gc.agentList.Count; l++)
						{
							Agent agent = this.gc.agentList[l];
							if (agent.curTileData.prison == prison && agent.curTileData.chunkID == base.startingChunk && (agent.ownerID != base.owner || agent.startingChunk != base.startingChunk) && !agent.upperCrusty)
							{
								flag = false;
							}
						}
						if (flag)
						{
							((Door)objectReal).CloseDoor(null);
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
		if (AlarmButton.lockdownTimerCooldown <= 0f)
		{
			base.StartCoroutine(this.LockdownCooldown());
		}
		if (this.gc.levelTheme == 4 || this.gc.loadLevel.hasLockdownWalls)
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
							((Door)objectReal2).OpenDoor(null);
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
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		if (!this.destroying && this.gc.serverPlayer)
		{
			if (!this.hackExploding && base.functional)
			{
				this.gc.audioHandler.Play(this, "AlarmButton");
				this.SpawnEnforcer(this.lastHitByAgent, this.lastHitByAgent);
				if (this.lastHitByAgent != null && this.lastHitByAgent.isPlayer != 0)
				{
					this.DoLockdown(false);
				}
			}
			base.DestroyMe(damagerObject);
		}
	}

	public override bool playerHasUsableItem(InvItem myItem)
	{
		return myItem.canBeUsedOnComputer && base.functional;
	}
}
