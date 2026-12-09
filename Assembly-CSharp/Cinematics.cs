using System;
using System.Collections;
using System.Collections.Generic;
using Rewired;
using UnityEngine;
using UnityEngine.UI;

public class Cinematics : MonoBehaviour
{
	private GameController gc;

	public int cinematicPart;

	public Transform cameraFocus;

	public string currentCinematic;

	public Agent cinematicPlayer;

	public bool canSkip;

	public string upText;

	public string downText;

	public string leftText;

	public string rightText;

	public string interactText;

	public string inventoryText;

	public string questSheetText;

	public string characterSheetText;

	public string attackText;

	public string specialAbilityText;

	public string cycleWeapon1Text;

	public string cycleWeapon2Text;

	public string useHealthText;

	public string extraInfoText;

	public string quickTeleportText;

	public bool wentInBathroom;

	public bool playedResistanceLeaderIntro;

	public bool didDoctorAfterTutorial;

	private void Start()
	{
		this.gc = GameController.gameController;
		this.cinematicPlayer = this.gc.playerAgent;
	}

	public void StartCinematic()
	{
		this.gc.cinematic = true;
		GameObject gameObject = this.gc.mainGUI.skipCutscene.gameObject;
		gameObject.SetActive(true);
		Text component = gameObject.transform.Find("InstructionText1").GetComponent<Text>();
		Image component2 = gameObject.transform.Find("InstructionTextImage1").GetComponent<Image>();
		gameObject.SetActive(true);
		if (this.cinematicPlayer.controllerType == "Keyboard")
		{
			ControllerMap firstMapInCategory = this.gc.playerControl.rewiredPlayer[0].controllers.maps.GetFirstMapInCategory(ControllerType.Keyboard, 0, "Keyboard");
			List<string> list = new List<string>();
			foreach (ActionElementMap actionElementMap in firstMapInCategory.AllMaps)
			{
				list.Add(actionElementMap.elementIdentifierName);
			}
			if (this.canSkip)
			{
				gameObject.gameObject.SetActive(true);
			}
			else
			{
				gameObject.gameObject.SetActive(false);
			}
			component.text = this.gc.menuGUI.FixText(list[11]) + " - " + this.gc.nameDB.GetName("SkipCutscene", "Interface");
			Vector3 localPosition = component.rectTransform.localPosition;
			component.rectTransform.localPosition = new Vector3(-40f, localPosition.y, localPosition.z);
			component2.gameObject.SetActive(false);
			if (firstMapInCategory.GetFirstButtonMapWithAction("MoveUpK") != null)
			{
				this.upText = this.gc.menuGUI.FixText(firstMapInCategory.GetFirstButtonMapWithAction("MoveUpK").elementIdentifierName);
			}
			if (firstMapInCategory.GetFirstButtonMapWithAction("MoveDownK") != null)
			{
				this.downText = this.gc.menuGUI.FixText(firstMapInCategory.GetFirstButtonMapWithAction("MoveDownK").elementIdentifierName);
			}
			if (firstMapInCategory.GetFirstButtonMapWithAction("MoveLeftK") != null)
			{
				this.leftText = this.gc.menuGUI.FixText(firstMapInCategory.GetFirstButtonMapWithAction("MoveLeftK").elementIdentifierName);
			}
			if (firstMapInCategory.GetFirstButtonMapWithAction("MoveRightK") != null)
			{
				this.rightText = this.gc.menuGUI.FixText(firstMapInCategory.GetFirstButtonMapWithAction("MoveRightK").elementIdentifierName);
			}
			if (firstMapInCategory.GetFirstButtonMapWithAction("InteractK") != null)
			{
				this.interactText = this.gc.menuGUI.FixText(firstMapInCategory.GetFirstButtonMapWithAction("InteractK").elementIdentifierName);
			}
			if (firstMapInCategory.GetFirstButtonMapWithAction("InventoryK") != null)
			{
				this.inventoryText = this.gc.menuGUI.FixText(firstMapInCategory.GetFirstButtonMapWithAction("InventoryK").elementIdentifierName);
			}
			if (firstMapInCategory.GetFirstButtonMapWithAction("QuestsK") != null)
			{
				this.questSheetText = this.gc.menuGUI.FixText(firstMapInCategory.GetFirstButtonMapWithAction("QuestsK").elementIdentifierName);
			}
			if (firstMapInCategory.GetFirstButtonMapWithAction("StatsK") != null)
			{
				this.characterSheetText = this.gc.menuGUI.FixText(firstMapInCategory.GetFirstButtonMapWithAction("StatsK").elementIdentifierName);
			}
			if (firstMapInCategory.GetFirstButtonMapWithAction("UseHealthK") != null)
			{
				this.useHealthText = this.gc.menuGUI.FixText(firstMapInCategory.GetFirstButtonMapWithAction("UseHealthK").elementIdentifierName);
			}
			if (firstMapInCategory.GetFirstButtonMapWithAction("ExtraInfo") != null)
			{
				this.extraInfoText = this.gc.menuGUI.FixText(firstMapInCategory.GetFirstButtonMapWithAction("ExtraInfo").elementIdentifierName);
			}
			if (firstMapInCategory.GetFirstButtonMapWithAction("TeleportToObjective") != null)
			{
				this.quickTeleportText = this.gc.menuGUI.FixText(firstMapInCategory.GetFirstButtonMapWithAction("TeleportToObjective").elementIdentifierName);
			}
		}
		else
		{
			ControllerMap controllerMap = null;
			try
			{
				if (this.gc.cinematics.cinematicPlayer.isPlayer == 1)
				{
					controllerMap = this.gc.playerControl.rewiredPlayer[0].controllers.maps.GetFirstMapInCategory(ControllerType.Joystick, this.gc.sessionDataBig.joystickAssignments[0], "Gamepad");
				}
				else if ((this.gc.debugMode && this.gc.playerAgent.controllerTypeSpecific == "Keyboard") || this.gc.sessionDataBig.player1Controller == "Keyboard")
				{
					controllerMap = this.gc.playerControl.rewiredPlayer[1].controllers.maps.GetFirstMapInCategory(ControllerType.Joystick, this.gc.sessionDataBig.joystickAssignments[1], "Gamepad");
				}
				else
				{
					controllerMap = this.gc.playerControl.rewiredPlayer[1].controllers.maps.GetFirstMapInCategory(ControllerType.Joystick, this.gc.sessionDataBig.joystickAssignments[1], "Gamepad");
				}
			}
			catch
			{
				Debug.LogError("StartCinematic Error 1");
			}
			List<string> list2 = new List<string>();
			try
			{
				if (controllerMap != null)
				{
					foreach (ActionElementMap actionElementMap2 in controllerMap.AllMaps)
					{
						list2.Add(actionElementMap2.elementIdentifierName);
					}
				}
			}
			catch
			{
				Debug.LogError("Failed to load buttons Cinematic");
			}
			try
			{
				if (this.canSkip)
				{
					gameObject.gameObject.SetActive(true);
				}
				else
				{
					gameObject.gameObject.SetActive(false);
				}
				component.text = this.gc.nameDB.GetName("SkipCutscene", "Interface");
				Vector3 localPosition2 = component.rectTransform.localPosition;
				component.rectTransform.localPosition = new Vector3(0f, localPosition2.y, localPosition2.z);
				component2.gameObject.SetActive(true);
			}
			catch
			{
				Debug.LogError("StartCinematic Error 2");
			}
			try
			{
				if (this.gc.consoleVersion)
				{
					if (this.gc.switchVersion)
					{
						this.interactText = this.gc.nameDB.GetName("NS_A", "Interface");
						this.inventoryText = this.gc.nameDB.GetName("NS_Y", "Interface");
						this.questSheetText = this.gc.nameDB.GetName("NS_X", "Interface");
						this.characterSheetText = this.gc.nameDB.GetName("NS_Minus", "Interface");
						this.attackText = this.gc.nameDB.GetName("NS_ZR", "Interface");
						this.specialAbilityText = this.gc.nameDB.GetName("NS_ZL", "Interface");
						this.cycleWeapon1Text = this.gc.nameDB.GetName("NS_R", "Interface");
						this.cycleWeapon2Text = this.gc.nameDB.GetName("NS_L", "Interface");
						this.useHealthText = this.gc.nameDB.GetName("NS_B", "Interface");
						this.extraInfoText = this.gc.nameDB.GetName("NS_A", "Interface");
						this.quickTeleportText = this.gc.nameDB.GetName("NS_X", "Interface");
					}
					else if (this.gc.xboxVersion)
					{
						this.interactText = this.gc.nameDB.GetName("Xbox_A", "Interface");
						this.inventoryText = this.gc.nameDB.GetName("Xbox_X", "Interface");
						this.questSheetText = this.gc.nameDB.GetName("Xbox_Y", "Interface");
						this.characterSheetText = this.gc.nameDB.GetName("Xbox_View", "Interface");
						this.attackText = this.gc.nameDB.GetName("Xbox_Right_Trigger", "Interface");
						this.specialAbilityText = this.gc.nameDB.GetName("Xbox_Left_Trigger", "Interface");
						this.cycleWeapon1Text = this.gc.nameDB.GetName("Xbox_Right_Shoulder", "Interface");
						this.cycleWeapon2Text = this.gc.nameDB.GetName("Xbox_Left_Shoulder", "Interface");
						this.useHealthText = this.gc.nameDB.GetName("Xbox_B", "Interface");
						this.extraInfoText = this.gc.nameDB.GetName("Xbox_A", "Interface");
						this.quickTeleportText = this.gc.nameDB.GetName("Xbox_Y", "Interface");
					}
					else if (this.gc.ps4Version)
					{
						this.interactText = this.gc.nameDB.GetName("PS4_Cross", "Interface");
						this.inventoryText = this.gc.nameDB.GetName("PS4_Square", "Interface");
						this.questSheetText = this.gc.nameDB.GetName("PS4_Triangle", "Interface");
						this.characterSheetText = this.gc.nameDB.GetName("PS4_TouchpadB_Button", "Interface");
						this.attackText = this.gc.nameDB.GetName("PS4_R2", "Interface");
						this.specialAbilityText = this.gc.nameDB.GetName("PS4_L2", "Interface");
						this.cycleWeapon1Text = this.gc.nameDB.GetName("PS4_R1", "Interface");
						this.cycleWeapon2Text = this.gc.nameDB.GetName("PS4_L1", "Interface");
						this.useHealthText = this.gc.nameDB.GetName("PS4_Circle", "Interface");
						this.extraInfoText = this.gc.nameDB.GetName("PS4_Cross", "Interface");
						this.quickTeleportText = this.gc.nameDB.GetName("PS4_Triangle", "Interface");
					}
					else
					{
						if (controllerMap.GetFirstButtonMapWithAction("InteractJ") != null)
						{
							this.interactText = this.gc.controlMapper.GetIdentifierName(controllerMap.GetFirstButtonMapWithAction("InteractJ").elementIdentifierName, false);
						}
						if (controllerMap.GetFirstButtonMapWithAction("InventoryJ") != null)
						{
							this.inventoryText = this.gc.controlMapper.GetIdentifierName(controllerMap.GetFirstButtonMapWithAction("InventoryJ").elementIdentifierName, false);
						}
						if (controllerMap.GetFirstButtonMapWithAction("QuestsJ") != null)
						{
							this.questSheetText = this.gc.controlMapper.GetIdentifierName(controllerMap.GetFirstButtonMapWithAction("QuestsJ").elementIdentifierName, false);
						}
						if (controllerMap.GetFirstButtonMapWithAction("StatsJ") != null)
						{
							this.characterSheetText = this.gc.controlMapper.GetIdentifierName(controllerMap.GetFirstButtonMapWithAction("StatsJ").elementIdentifierName, false);
						}
						this.attackText = this.gc.menuGUI.FixText("Joy1 Axis 10+");
						this.specialAbilityText = this.gc.menuGUI.FixText("Joy1 Axis 9+");
						if (controllerMap.GetFirstButtonMapWithAction("SelectNextJ") != null)
						{
							this.cycleWeapon1Text = this.gc.controlMapper.GetIdentifierName(controllerMap.GetFirstButtonMapWithAction("SelectNextJ").elementIdentifierName, false);
						}
						if (controllerMap.GetFirstButtonMapWithAction("SelectPrevJ") != null)
						{
							this.cycleWeapon2Text = this.gc.controlMapper.GetIdentifierName(controllerMap.GetFirstButtonMapWithAction("SelectPrevJ").elementIdentifierName, false);
						}
						if (controllerMap.GetFirstButtonMapWithAction("CancelJ") != null)
						{
							this.useHealthText = this.gc.controlMapper.GetIdentifierName(controllerMap.GetFirstButtonMapWithAction("CancelJ").elementIdentifierName, false);
						}
						if (controllerMap.GetFirstButtonMapWithAction("InteractJ") != null)
						{
							this.extraInfoText = this.gc.controlMapper.GetIdentifierName(controllerMap.GetFirstButtonMapWithAction("InteractJ").elementIdentifierName, false);
						}
						if (controllerMap.GetFirstButtonMapWithAction("QuestsJ") != null)
						{
							this.quickTeleportText = this.gc.controlMapper.GetIdentifierName(controllerMap.GetFirstButtonMapWithAction("QuestsJ").elementIdentifierName, false);
						}
					}
				}
				else
				{
					if (controllerMap.GetFirstButtonMapWithAction("InteractJ") != null)
					{
						this.interactText = this.gc.menuGUI.FixText(controllerMap.GetFirstButtonMapWithAction("InteractJ").elementIdentifierName);
					}
					if (controllerMap.GetFirstButtonMapWithAction("InventoryJ") != null)
					{
						this.inventoryText = this.gc.menuGUI.FixText(controllerMap.GetFirstButtonMapWithAction("InventoryJ").elementIdentifierName);
					}
					if (controllerMap.GetFirstButtonMapWithAction("QuestsJ") != null)
					{
						this.questSheetText = this.gc.menuGUI.FixText(controllerMap.GetFirstButtonMapWithAction("QuestsJ").elementIdentifierName);
					}
					if (controllerMap.GetFirstButtonMapWithAction("StatsJ") != null)
					{
						this.characterSheetText = this.gc.menuGUI.FixText(controllerMap.GetFirstButtonMapWithAction("StatsJ").elementIdentifierName);
					}
					this.attackText = this.gc.menuGUI.FixText("Joy1 Axis 10+");
					this.specialAbilityText = this.gc.menuGUI.FixText("Joy1 Axis 9+");
					if (controllerMap.GetFirstButtonMapWithAction("SelectNextJ") != null)
					{
						this.cycleWeapon1Text = this.gc.menuGUI.FixText(controllerMap.GetFirstButtonMapWithAction("SelectNextJ").elementIdentifierName);
					}
					if (controllerMap.GetFirstButtonMapWithAction("SelectPrevJ") != null)
					{
						this.cycleWeapon2Text = this.gc.menuGUI.FixText(controllerMap.GetFirstButtonMapWithAction("SelectPrevJ").elementIdentifierName);
					}
					if (controllerMap.GetFirstButtonMapWithAction("CancelJ") != null)
					{
						this.useHealthText = this.gc.menuGUI.FixText(controllerMap.GetFirstButtonMapWithAction("CancelJ").elementIdentifierName);
					}
					if (controllerMap.GetFirstButtonMapWithAction("InteractJ") != null)
					{
						this.extraInfoText = this.gc.menuGUI.FixText(controllerMap.GetFirstButtonMapWithAction("InteractJ").elementIdentifierName);
					}
					if (controllerMap.GetFirstButtonMapWithAction("QuestsJ") != null)
					{
						this.quickTeleportText = this.gc.menuGUI.FixText(controllerMap.GetFirstButtonMapWithAction("QuestsJ").elementIdentifierName);
					}
				}
			}
			catch
			{
				Debug.LogError("StartCinematic Error 3");
			}
		}
		this.gc.playerControl.SetCantPressGameplayButtons("Cinematics", 1, 0);
		this.gc.playerControl.SetCantPressGameplayButtons("Cinematics", 1, 1);
		this.gc.playerControl.SetCantPressGameplayButtons("Cinematics", 1, 2);
		this.gc.playerControl.SetCantPressGameplayButtons("Cinematics", 1, 3);
	}

	public void HideInterface()
	{
		this.gc.nonClickableGUI.gameObject.SetActive(false);
		this.gc.mainGUI.toolbar.SetActive(false);
		this.gc.worldSpaceGUI.HideObjectButtons();
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			this.gc.nonClickableGUI2.gameObject.SetActive(false);
			this.gc.mainGUI2.toolbar.SetActive(false);
			this.gc.worldSpaceGUI2.HideObjectButtons();
			if (this.gc.fourPlayerMode)
			{
				this.gc.nonClickableGUI3.gameObject.SetActive(false);
				this.gc.mainGUI3.toolbar.SetActive(false);
				this.gc.worldSpaceGUI3.HideObjectButtons();
				this.gc.nonClickableGUI4.gameObject.SetActive(false);
				this.gc.mainGUI4.toolbar.SetActive(false);
				this.gc.worldSpaceGUI4.HideObjectButtons();
				if (this.gc.splitScreenModeFourPlayer == "Split")
				{
					this.gc.minimap.gameObject.SetActive(false);
				}
			}
		}
	}

	public void ShowInterface()
	{
		this.gc.nonClickableGUI.gameObject.SetActive(true);
		this.gc.mainGUI.toolbar.SetActive(true);
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			this.gc.nonClickableGUI2.gameObject.SetActive(true);
			this.gc.mainGUI2.toolbar.SetActive(true);
			if (this.gc.fourPlayerMode)
			{
				this.gc.nonClickableGUI3.gameObject.SetActive(true);
				this.gc.mainGUI3.toolbar.SetActive(true);
				this.gc.nonClickableGUI4.gameObject.SetActive(true);
				this.gc.mainGUI4.toolbar.SetActive(true);
				if (this.gc.splitScreenModeFourPlayer == "Split")
				{
					this.gc.minimap.gameObject.SetActive(true);
				}
			}
		}
	}

	public void EndCinematic()
	{
		this.gc.cinematic = false;
		this.gc.mainGUI.skipCutscene.SetActive(false);
		this.gc.mainGUI.skipCutscene.gameObject.SetActive(false);
		if (this.gc.levelType != "HomeBase")
		{
			this.gc.nonClickableGUI.gameObject.SetActive(true);
			this.gc.mainGUI.toolbar.SetActive(true);
			if (this.gc.playerAgent.controllerType == "Gamepad")
			{
				this.gc.mainGUI.toolbar.transform.Find("PanelEdgesJ").gameObject.SetActive(false);
				this.gc.mainGUI.toolbar.transform.Find("PanelEdgesJ").gameObject.SetActive(true);
			}
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.gc.nonClickableGUI2.gameObject.SetActive(true);
				this.gc.mainGUI2.toolbar.SetActive(true);
				this.gc.mainGUI2.toolbar.transform.Find("PanelEdgesJ").gameObject.SetActive(false);
				this.gc.mainGUI2.toolbar.transform.Find("PanelEdgesJ").gameObject.SetActive(true);
				if (this.gc.fourPlayerMode)
				{
					this.gc.nonClickableGUI3.gameObject.SetActive(true);
					this.gc.mainGUI3.toolbar.SetActive(true);
					this.gc.mainGUI3.toolbar.transform.Find("PanelEdgesJ").gameObject.SetActive(false);
					this.gc.mainGUI3.toolbar.transform.Find("PanelEdgesJ").gameObject.SetActive(true);
					if (!this.gc.sessionDataBig.threePlayer)
					{
						this.gc.nonClickableGUI4.gameObject.SetActive(true);
						this.gc.mainGUI4.toolbar.SetActive(true);
						this.gc.mainGUI4.toolbar.transform.Find("PanelEdgesJ").gameObject.SetActive(false);
						this.gc.mainGUI4.toolbar.transform.Find("PanelEdgesJ").gameObject.SetActive(true);
					}
				}
			}
		}
		this.gc.playerControl.SetCantPressGameplayButtons("Cinematics", 0, 0);
		this.gc.playerControl.SetCantPressGameplayButtons("Cinematics", 0, 1);
		this.gc.playerControl.SetCantPressGameplayButtons("Cinematics", 0, 2);
		this.gc.playerControl.SetCantPressGameplayButtons("Cinematics", 0, 3);
	}

	public void TestCinematic()
	{
		this.canSkip = true;
		this.StartCinematic();
		this.currentCinematic = "TestCinematic";
		Agent agent = null;
		Agent agent2 = null;
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent3 = this.gc.agentList[i];
			if (agent3.agentName == "Doctor")
			{
				agent = agent3;
			}
			if (agent3.agentName == "Scientist")
			{
				agent2 = agent3;
			}
		}
		base.StartCoroutine(this.TestCinematic1(agent, agent2));
	}

	public IEnumerator TestCinematic1(Agent myDoctor, Agent myScientist)
	{
		this.cameraFocus = myDoctor.tr;
		yield return new WaitForSeconds(3f);
		this.gc.mainGUI.ShowDialogueBox();
		base.StartCoroutine(this.gc.dialogueBox.ShowText(myDoctor, this.gc.nameDB.GetName("Slavemaster_WontJoinA", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.cameraFocus = myScientist.tr;
		base.StartCoroutine(this.gc.dialogueBox.ShowText(myScientist, this.gc.nameDB.GetName("Slavemaster_WontJoinB", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.gc.mainGUI.HideDialogueBox();
		this.cameraFocus = myDoctor.tr;
		myDoctor.SetFinalDestPosition(new Vector2(15.85f, 5.03f));
		myDoctor.SetFinalDestObject(null);
		myDoctor.pathing = 1;
		yield return new WaitForSeconds(0.1f);
		while (myDoctor.walking)
		{
			yield return null;
		}
		myDoctor.Say("Hello");
		yield return new WaitForSeconds(3f);
		myDoctor.tripped = true;
		myDoctor.Say("Good Morning!");
		yield return new WaitForSeconds(3f);
		myDoctor.movement.RotateToObject(this.gc.playerAgent.gameObject);
		yield return new WaitForSeconds(2f);
		myDoctor.melee.Attack(this.gc.playerAgent);
		this.cameraFocus = this.gc.playerAgent.tr;
		yield return new WaitForSeconds(2f);
		this.gc.cinematics.EndCinematic();
		yield break;
	}

	public void AboutMeSoldier()
	{
		Agent agent = null;
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent2 = this.gc.agentList[i];
			if (agent2.agentName == "Soldier")
			{
				agent = agent2;
			}
		}
		this.cinematicPlayer = agent.interactingAgent;
		this.canSkip = false;
		this.StartCinematic();
		this.currentCinematic = "AboutMeSoldier";
		base.StartCoroutine(this.AboutMeSoldier2(agent));
		this.HideInterface();
	}

	public IEnumerator AboutMeSoldier2(Agent mySoldier)
	{
		this.cameraFocus = mySoldier.tr;
		this.gc.mainGUI.ShowDialogueBox();
		base.StartCoroutine(this.gc.dialogueBox.ShowText(mySoldier, this.gc.nameDB.GetName("Slavemaster_WontJoinA", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(mySoldier, this.gc.nameDB.GetName("Slavemaster_WontJoinB", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.gc.mainGUI.HideDialogueBox();
		this.gc.cinematics.EndCinematic();
		mySoldier.StopInteraction();
		yield break;
	}

	public void ResistanceLeaderIntro()
	{
		Agent agent = null;
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent2 = this.gc.agentList[i];
			if (agent2.agentName == "ResistanceLeader" && agent2.extraVar == 1)
			{
				agent = agent2;
			}
		}
		this.cinematicPlayer = this.gc.playerAgent;
		this.canSkip = false;
		this.StartCinematic();
		this.currentCinematic = "ResistanceLeaderIntro";
		base.StartCoroutine(this.ResistanceLeaderIntro2(agent));
		this.HideInterface();
	}

	public IEnumerator ResistanceLeaderIntro2(Agent myLeader)
	{
		this.gc.playerAgent.SetFinalDestPosition(new Vector2(44.2f, 33.28f));
		this.gc.playerAgent.SetFinalDestObject(null);
		this.gc.playerAgent.pathing = 1;
		base.StartCoroutine(this.PlayerWalkDuringResistanceLeaderIntro(myLeader));
		this.cameraFocus = myLeader.tr;
		this.gc.dialogueBox = this.gc.mainGUI.transform.Find("DialogueBox").GetComponent<DialogueBox>();
		this.gc.mainGUI.dialogueBox = this.gc.dialogueBox.gameObject;
		this.gc.mainGUI.dialogueBoxScript = this.gc.dialogueBox.GetComponent<DialogueBox>();
		this.gc.mainGUI.ShowDialogueBox();
		base.StartCoroutine(this.gc.dialogueBox.ShowText(myLeader, this.gc.nameDB.GetName("HB_ResistanceLeader_Intro1", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(myLeader, this.gc.nameDB.GetName("HB_ResistanceLeader_Intro2", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(myLeader, this.gc.nameDB.GetName("HB_ResistanceLeader_Intro3", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(myLeader, this.gc.nameDB.GetName("HB_ResistanceLeader_Intro4", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(myLeader, this.gc.nameDB.GetName("HB_ResistanceLeader_Intro5", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(myLeader, this.gc.nameDB.GetName("HB_ResistanceLeader_Intro6", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(myLeader, this.gc.nameDB.GetName("HB_ResistanceLeader_Intro7", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(myLeader, this.gc.nameDB.GetName("HB_ResistanceLeader_Intro8", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(myLeader, this.gc.nameDB.GetName("HB_ResistanceLeader_Intro9", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(myLeader, this.gc.nameDB.GetName("HB_ResistanceLeader_Intro10", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(myLeader, this.gc.nameDB.GetName("HB_ResistanceLeader_Intro11", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(myLeader, this.gc.nameDB.GetName("HB_ResistanceLeader_Intro12", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(myLeader, this.gc.nameDB.GetName("HB_ResistanceLeader_Intro13", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(myLeader, this.gc.nameDB.GetName("HB_ResistanceLeader_Intro14", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(myLeader, this.gc.nameDB.GetName("HB_ResistanceLeader_Intro15", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(myLeader, this.gc.nameDB.GetName("HB_ResistanceLeader_Intro16", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		base.StartCoroutine(this.gc.dialogueBox.ShowText(myLeader, this.gc.nameDB.GetName("HB_ResistanceLeader_Intro17", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		if (this.wentInBathroom)
		{
			base.StartCoroutine(this.gc.dialogueBox.ShowText(myLeader, this.gc.nameDB.GetName("Tut_ExitTutorial_5", "Dialogue")));
			while (!this.gc.dialogueBox.finished)
			{
				yield return null;
			}
			base.StartCoroutine(this.gc.dialogueBox.ShowText(myLeader, this.gc.nameDB.GetName("Tut_ExitTutorial_6", "Dialogue")));
			while (!this.gc.dialogueBox.finished)
			{
				yield return null;
			}
		}
		this.playedResistanceLeaderIntro = true;
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			ObjectReal objectReal = this.gc.objectRealList[i];
			string objectName = objectReal.objectName;
			if (objectName != null)
			{
				if (!(objectName == "Elevator"))
				{
				}
			}
		}
		this.gc.mainGUI.HideDialogueBox();
		this.gc.cinematics.EndCinematic();
		myLeader.StopInteraction();
		yield break;
	}

	private IEnumerator PlayerWalkDuringResistanceLeaderIntro(Agent myLeader)
	{
		yield return new WaitForSeconds(0.3f);
		while (this.gc.playerAgent.walking)
		{
			yield return null;
		}
		this.gc.playerAgent.movement.RotateToObject(myLeader.gameObject);
		yield break;
	}

	public void DoctorAfterTutorial(Agent myAgent)
	{
		this.didDoctorAfterTutorial = true;
		this.cinematicPlayer = myAgent.interactingAgent;
		this.canSkip = false;
		this.StartCinematic();
		this.currentCinematic = "DoctorAfterTutorial";
		base.StartCoroutine(this.DoctorAfterTutorial2(myAgent));
		this.HideInterface();
	}

	public IEnumerator DoctorAfterTutorial2(Agent myAgent)
	{
		this.cameraFocus = myAgent.tr;
		this.gc.mainGUI.ShowDialogueBox();
		base.StartCoroutine(this.gc.dialogueBox.ShowText(myAgent, this.gc.nameDB.GetName("HB_Doctor_Intro1", "Dialogue")));
		while (!this.gc.dialogueBox.finished)
		{
			yield return null;
		}
		this.gc.mainGUI.HideDialogueBox();
		this.gc.cinematics.EndCinematic();
		myAgent.StopInteraction();
		yield break;
	}

	public void SkipCinematic()
	{
		base.StopAllCoroutines();
		string text = this.currentCinematic;
		if (text != null)
		{
			if (text == "TestCinematic")
			{
				Agent agent = null;
				for (int i = 0; i < this.gc.agentList.Count; i++)
				{
					Agent agent2 = this.gc.agentList[i];
					if (agent2.agentName == "Doctor")
					{
						agent = agent2;
					}
					if (agent2.agentName == "Scientist")
					{
					}
					agent2.movement.PathStop();
					if (agent2.talkText != null)
					{
						agent2.talkText.DestroyMe();
					}
				}
				agent.tr.position = new Vector3(15.85f, 5.03f, agent.tr.position.z);
				agent.movement.RotateToObject(this.gc.playerAgent.gameObject);
				agent.tripped = false;
			}
		}
		this.gc.mainGUI.HideDialogueBox();
		this.gc.cameraScript.containerTr.position = new Vector3(this.gc.playerAgent.transform.position.x, this.gc.playerAgent.transform.position.y, this.gc.cameraScript.containerTr.position.z);
		this.EndCinematic();
	}

	public void CinematicFade()
	{
		this.gc.mainGUI.fader.GetComponent<Animator>().speed = 2f;
		this.gc.mainGUI.fader.GetComponent<Animator>().Play("FadeCutscene", -1, 0f);
	}

	public void CinematicsUpdate()
	{
		if (this.gc.cinematic && !this.gc.menuGUI.onMenu && this.canSkip)
		{
			if (this.cinematicPlayer == this.gc.playerAgent)
			{
				if (this.gc.playerAgent.controllerType == "Keyboard")
				{
					if (this.gc.playerControl.rewiredPlayer[0].GetButtonDown("InventoryK") || this.gc.playerControl.rewiredPlayer[0].GetButtonDown("InventoryJ"))
					{
						this.CinematicFade();
					}
				}
				else if (this.gc.playerControl.rewiredPlayer[0].GetButtonDown("InventoryK") || this.gc.playerControl.rewiredPlayer[0].GetButtonDown("InventoryJ"))
				{
					this.CinematicFade();
				}
			}
			else if (this.cinematicPlayer == this.gc.playerAgent2)
			{
				if (this.gc.playerControl.rewiredPlayer[1].GetButtonDown("InventoryJ"))
				{
					this.CinematicFade();
				}
			}
			else if (this.cinematicPlayer == this.gc.playerAgent3)
			{
				if (this.gc.playerControl.rewiredPlayer[2].GetButtonDown("InventoryJ"))
				{
					this.CinematicFade();
				}
			}
			else if (this.cinematicPlayer == this.gc.playerAgent4 && this.gc.playerControl.rewiredPlayer[3].GetButtonDown("InventoryJ"))
			{
				this.CinematicFade();
			}
		}
	}
}
