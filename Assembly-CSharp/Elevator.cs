using System;
using System.Collections;

public class Elevator : ObjectReal
{
	private bool showingSecondButtonSet;

	private StartingPoint myStartingPoint;

	private ExitPoint myExitPoint;

	public int elevatorLocation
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

	public void SetVars()
	{
		this.colliderSize = "Wide";
		base.damageAccumulates = false;
		base.damageThreshold = 100;
		this.cantBeDestroyed = true;
		base.fireProof = true;
		this.customShadow = true;
		this.importantToClient = true;
		this.collidersDontDisappear = true;
		this.myStartingPoint = this.tr.Find("StartingPoint").GetComponent<StartingPoint>();
		this.myExitPoint = this.tr.Find("ExitPoint").GetComponent<ExitPoint>();
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.elevatorLocation != 0)
		{
			this.elevatorLocation = 0;
		}
		this.showingSecondButtonSet = false;
		this.myStartingPoint.RevertAllVars();
		this.myExitPoint.RevertAllVars();
		this.myStartingPoint.gameObject.SetActive(false);
		this.myExitPoint.gameObject.SetActive(false);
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
			if (this.startingChunkReal.shape == 11 || (this.extraVar == 1 && this.gc.levelType != "Tutorial" && this.gc.levelType != "HomeBase"))
			{
				this.elevatorLocation = 1;
			}
			else
			{
				this.elevatorLocation = 0;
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
		if (this.gc.levelType != "Tutorial" && this.gc.levelType != "HomeBase")
		{
			if (this.elevatorLocation == 0)
			{
				this.CreateStartingPoint();
			}
			else if (this.elevatorLocation == 1)
			{
				this.CreateExitPoint();
			}
		}
		if (this.extraVar == 1 && this.gc.levelType == "HomeBase")
		{
			this.objectRealRealName = this.gc.nameDB.GetName("ElevatorLevelSkip", "Object");
		}
		if (this.myStartingPoint.gameObject.activeSelf)
		{
			this.myStartingPoint.DoStart();
		}
		if (this.myExitPoint.gameObject.activeSelf)
		{
			this.myExitPoint.DoStart();
		}
		if (this.gc.levelType != "Tutorial" && this.gc.levelType != "HomeBase")
		{
			base.StartCoroutine(this.CreateExitPointAtStart());
		}
	}

	public void CreateStartingPoint()
	{
		bool flag = true;
		if (!this.myStartingPoint.didAwake)
		{
			flag = false;
		}
		this.myStartingPoint.gameObject.SetActive(true);
		if (flag)
		{
			this.myStartingPoint.RecycleAwake();
		}
		this.myStartingPoint.objectName = "StartingPoint";
		this.myStartingPoint.startingChunk = base.startingChunk;
		this.myStartingPoint.startingChunkReal = this.startingChunkReal;
		this.myStartingPoint.description = this.description;
	}

	public void CreateExitPoint()
	{
		bool flag = true;
		if (!this.myExitPoint.didAwake)
		{
			flag = false;
		}
		this.myExitPoint.gameObject.SetActive(true);
		if (flag)
		{
			this.myExitPoint.RecycleAwake();
		}
		this.myExitPoint.objectName = "ExitPoint";
		this.myExitPoint.startingChunk = base.startingChunk;
		this.myExitPoint.startingChunkReal = this.startingChunkReal;
		this.myExitPoint.description = this.description;
	}

	private IEnumerator CreateExitPointAtStart()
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
			while (!this.gc.loadComplete)
			{
				yield return null;
			}
		}
		bool doCreate = false;
		if (this.gc.exitPoint == null)
		{
			doCreate = true;
		}
		else if (!this.gc.exitPoint.gameObject.activeSelf)
		{
			doCreate = true;
		}
		if (doCreate)
		{
			this.CreateExitPoint();
		}
		yield break;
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
			if (!this.gc.exitPoint.DetermineIfCanBodyguardExit(this.interactingAgent))
			{
				this.interactingAgent.SayDialogue("ElevatorWontGoUpBodyguard");
				base.StopInteraction();
			}
			else if (this.gc.exitPoint.DetermineIfCanExit())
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
			if (!this.gc.quests.CanHaveBigQuest(this.interactingAgent) || this.interactingAgent.bigQuest == string.Empty || this.interactingAgent.bigQuest == string.Empty)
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
		return !(this.gc.sessionData.bigQuestStatusGame[myAgent.isPlayer - 1] == "QuestFailed") && !(this.gc.sessionData.bigQuestStatusGame[myAgent.isPlayer - 1] == "QuestWaitForNextGame") && !(this.gc.sessionData.bigQuestStatusGame[myAgent.isPlayer - 1] == "QuestStartFromBeginning") && myAgent.oma.bigQuestObjectCountTotal != 255 && this.gc.sessionDataBig.curLevelEndless > 1 && !(myAgent.bigQuest == "Cop") && !(myAgent.bigQuest == "Doctor") && !(myAgent.bigQuest == "Businessman") && !(myAgent.bigQuest == "Hobo") && !(myAgent.bigQuest == "Firefighter") && !(myAgent.bigQuest == "Mafia") && !(myAgent.bigQuest == "Courier") && !(myAgent.bigQuest == string.Empty) && myAgent.bigQuest != null && this.gc.quests.CanHaveBigQuest(myAgent) && !this.gc.quests.CheckIfBigQuestFinishedElevator(myAgent);
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)base.damageThreshold)
		{
			base.functional = false;
		}
	}
}
