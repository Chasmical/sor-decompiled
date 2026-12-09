using System;
using System.Runtime.InteropServices;
using UnityEngine.Networking;

public class Elevator : ObjectReal
{
	[SyncVar]
	public int elevatorLocation;

	private bool showingSecondButtonSet;

	public void SetVars()
	{
		this.colliderSize = "Wide";
		base.NetworkdamageAccumulates = false;
		base.NetworkdamageThreshold = 100;
		this.cantBeDestroyed = true;
		base.NetworkfireProof = true;
		this.customShadow = true;
		this.importantToClient = true;
		this.collidersDontDisappear = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.NetworkelevatorLocation = 0;
		this.showingSecondButtonSet = false;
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
		if (this.gc.serverPlayer)
		{
			if (this.startingChunkReal.shape == 10)
			{
				this.NetworkelevatorLocation = 0;
			}
			else if (this.startingChunkReal.shape == 11)
			{
				this.NetworkelevatorLocation = 1;
			}
		}
		if (this.elevatorLocation == 0)
		{
			this.gc.elevatorDown = this;
		}
		else
		{
			this.gc.elevatorUp = this;
		}
		if (this.extraVar == 1)
		{
			this.objectRealRealName = this.gc.nameDB.GetName("ElevatorLevelSkip", "Object");
		}
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		if (this.gc.levelType == "Tutorial")
		{
			if (this.extraVar == 1)
			{
				this.gc.exitPoint.TryToExit(this.interactingAgent);
				base.StopInteraction();
			}
			else
			{
				if (this.interactingAgent.statusEffects.hasTrait("CantInteract"))
				{
					this.interactingAgent.SayDialogue("CantInteract");
				}
				else
				{
					this.interactingAgent.SayDialogue("ElevatorWontGoDown");
				}
				base.StopInteraction();
			}
		}
		else if (this.gc.levelType == "HomeBase")
		{
			if (this.extraVar == 1)
			{
				base.ShowScrollingMenu("Floors");
				base.StopInteraction();
			}
			else if (this.extraVar == 2)
			{
				if (this.interactingAgent.statusEffects.hasTrait("CantInteract"))
				{
					this.interactingAgent.SayDialogue("CantInteract");
				}
				else
				{
					this.interactingAgent.SayDialogue("ElevatorWontGoDown");
				}
				base.StopInteraction();
			}
			else
			{
				this.gc.mainGUI.ShowCharacterSelect();
				base.StopInteraction();
				if (this.gc.multiplayerMode)
				{
					if (this.gc.serverPlayer)
					{
						this.gc.playerAgent.objectMult.SendChatAnnouncement("WantsToGo", string.Empty, string.Empty);
						this.gc.playerAgent.objectMult.CallRpcForceShowCharacterSelect();
					}
					else
					{
						this.gc.playerAgent.objectMult.CallCmdForceShowCharacterSelect(string.Empty);
					}
				}
			}
		}
		else if (this.elevatorLocation == 1)
		{
			if (this.gc.exitPoint.DetermineIfCanExit())
			{
				this.showingSecondButtonSet = false;
				base.ShowObjectButtons();
			}
			else
			{
				this.interactingAgent.SayDialogue("ElevatorWontGoUp");
				base.StopInteraction();
			}
		}
		else
		{
			if (this.interactingAgent.statusEffects.hasTrait("CantInteract"))
			{
				this.interactingAgent.SayDialogue("CantInteract");
			}
			else
			{
				this.interactingAgent.SayDialogue("ElevatorWontGoDown");
			}
			base.StopInteraction();
		}
	}

	public override void SetObjectNameDisplay(Agent myAgent)
	{
		if (this.interactingAgent != null)
		{
			if (!this.gc.quests.CanHaveBigQuest(this.interactingAgent.agentName))
			{
				this.interactingAgent.worldSpaceGUI.objectNameDisplayText.text = "<color=lime>" + this.gc.nameDB.GetName("LevelClear", "Interface") + "</color>";
			}
			else if (this.gc.quests.CheckIfBigQuestFinishedElevator(this.interactingAgent))
			{
				this.interactingAgent.worldSpaceGUI.objectNameDisplayText.text = "<color=lime>" + this.gc.nameDB.GetName("LevelClear", "Interface") + "</color>";
			}
			else if (this.BigQuestRunning(myAgent))
			{
				if (this.showingSecondButtonSet)
				{
					this.interactingAgent.worldSpaceGUI.objectNameDisplayText.text = "<color=red>" + this.gc.nameDB.GetName("BigQuestIncomplete2", "Interface") + "</color>";
				}
				else
				{
					this.interactingAgent.worldSpaceGUI.objectNameDisplayText.text = "<color=red>" + this.gc.nameDB.GetName("BigQuestIncomplete", "Interface") + "</color>";
				}
			}
			else
			{
				this.interactingAgent.worldSpaceGUI.objectNameDisplayText.text = "<color=orange>" + this.gc.nameDB.GetName("BigQuestIncomplete", "Interface") + "</color>";
			}
		}
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		this.buttons.Add("ElevatorGoUp");
	}

	public override void PressedButton(string buttonText)
	{
		base.PressedButton(buttonText);
		if (buttonText != null)
		{
			if (buttonText == "StartTutorial")
			{
				this.gc.challenges.Clear();
				this.gc.SetDailyRunText();
				this.gc.sessionDataBig.coopMode = false;
				this.gc.sessionDataBig.fourPlayerMode = false;
				this.gc.sessionDataBig.threePlayer = false;
				this.gc.sessionDataBig.newCharacter = "Hobo";
				this.gc.loadLevel.RestartGame(101);
				return;
			}
			if (buttonText == "ElevatorGoUp")
			{
				Agent interactingAgent = this.interactingAgent;
				if (this.BigQuestRunning(interactingAgent) && !this.showingSecondButtonSet)
				{
					this.showingSecondButtonSet = true;
					base.RefreshButtons();
					this.SetObjectNameDisplay(interactingAgent);
				}
				else
				{
					base.StopInteraction();
					this.gc.exitPoint.TryToExit(interactingAgent);
					interactingAgent.mainGUI.invInterface.justPressedInteract = false;
				}
				return;
			}
		}
		base.StopInteraction();
	}

	public bool BigQuestRunning(Agent myAgent)
	{
		return !(this.gc.sessionData.bigQuestStatusGame[myAgent.isPlayer - 1] == "QuestFailed") && !(this.gc.sessionData.bigQuestStatusGame[myAgent.isPlayer - 1] == "QuestWaitForNextGame") && !(this.gc.sessionData.bigQuestStatusGame[myAgent.isPlayer - 1] == "QuestStartFromBeginning") && myAgent.objectMultExtraVars.bigQuestObjectCountTotal != 999 && this.gc.sessionDataBig.curLevelEndless > 1 && !(myAgent.bigQuest == "Cop") && !(myAgent.bigQuest == "Doctor") && !(myAgent.bigQuest == "Businessman") && !(myAgent.bigQuest == "Hobo") && !(myAgent.bigQuest == "Firefighter") && !(myAgent.bigQuest == string.Empty) && myAgent.bigQuest != null && this.gc.quests.CanHaveBigQuest(myAgent.agentName) && !this.gc.quests.CheckIfBigQuestFinishedElevator(myAgent);
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			base.Networkfunctional = false;
		}
	}

	private void UNetVersion()
	{
	}

	public int NetworkelevatorLocation
	{
		get
		{
			return this.elevatorLocation;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.elevatorLocation, 1048576U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.WritePackedUInt32((uint)this.elevatorLocation);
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
			writer.WritePackedUInt32((uint)this.elevatorLocation);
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
			this.elevatorLocation = (int)reader.ReadPackedUInt32();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.elevatorLocation = (int)reader.ReadPackedUInt32();
		}
	}
}
