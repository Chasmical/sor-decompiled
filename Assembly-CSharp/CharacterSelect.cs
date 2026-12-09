using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CharacterSelect : MonoBehaviour
{
	public GameController gc;

	public GameResources gr;

	public Agent agent;

	public InvInterface invInterface;

	public GameObject acceptButton;

	public Canvas canvas;

	public bool justOpened;

	public bool[] setSlotAgent;

	public GameObject[] slotAgent;

	public bool[] unlocked;

	public string[,] skinColor;

	public string[,] hairColor;

	public string[,] facialHairColor;

	public Color32[,] skinColor32;

	public Color32[,] hairColor32;

	public Color32[,] facialHairColor32;

	public string[,] hairType;

	public string[,] facialHairType;

	public bool[] armorBehindHair;

	public bool[] cantShowHair;

	public List<string> slotAgentTypes = new List<string>();

	public List<string> slotAgentTypesComplete = new List<string>();

	public List<string> skinColors = new List<string>();

	public List<string> skinColorsZombie = new List<string>();

	public List<string> hairTypes = new List<string>();

	public List<string> facialHairTypes = new List<string>();

	public List<string> hairColors = new List<string>();

	public List<string> unlockedInFreeVersion = new List<string>();

	public Agent dummyAgent;

	public string[] curSelected;

	public int[] curSelectedNum;

	public InvSlot[] selectedInvSlot;

	public Text[] characterSelectStatsText;

	public Text[] characterSelectDescriptionText;

	public Text[] characterSelectQuestBigText;

	public Text[] characterSelectUnlockInfoText;

	public bool[] choiceAccepted;

	public bool[] justAcceptedChoice;

	public InvSlot fakeSlot;

	public Selectable[] selectableHairType;

	public Selectable[] selectableHairColor;

	public Selectable[] selectableFacialHairType;

	public Selectable[] selectableSkinColor;

	public Selectable[] lastSelected;

	public Selectable[] lastSelectableCosmetic;

	public Transform[] instructionText;

	public Text[] instructionText1;

	public Text[] instructionText2;

	public Text[] instructionText3;

	public Text[] instructionText4;

	public Image[] instructionTextImage1;

	public Image[] instructionTextImage2;

	public Image[] instructionTextImage3;

	public Image[] instructionTextImage4;

	public Transform[] bigSlot;

	public Text[] bigSlotText;

	public Transform player1Tr;

	public Transform player2Tr;

	public Transform player3Tr;

	public Transform player4Tr;

	public GameObject characterSelectSelectables1;

	public GameObject acceptBox1;

	public GameObject acceptBox2;

	public GameObject acceptBox3;

	public GameObject acceptBox4;

	public GameObject blocker2;

	public Animator[] slotAgentAnimator;

	public bool unlockedNewCharacters;

	public bool resettingSlotAgent;

	public bool[] characterLoaded;

	public bool[] attemptedCharacterLoad;

	public bool allSlotsLoaded;

	public bool didSetupCharacters2;

	public bool setOriginalPositions;

	private Vector3 player1OPCharacterSelectStats;

	private Vector3 player1OPCharacterSelectDescription;

	private Vector3 player1OPCharacterSelectBigSlot;

	private Vector3 player1OPCharacterSelectQuestBig;

	private Vector3 player1OPCharacterSelectUnlockInfo;

	private Vector3 player1OPCharacterSelectSelectables;

	private Vector3 player1OPAcceptButton;

	private Vector3 player1OPInstructionText;

	private Vector3 player2OPCharacterSelectStats;

	private Vector3 player2OPCharacterSelectDescription;

	private Vector3 player2OPCharacterSelectBigSlot;

	private Vector3 player2OPCharacterSelectQuestBig;

	private Vector3 player2OPCharacterSelectUnlockInfo;

	private Vector3 player2OPCharacterSelectSelectables;

	private Vector3 player2OPAcceptButton;

	private Vector3 player2OPInstructionText;

	private Vector3 player3OPCharacterSelectStats;

	private Vector3 player3OPCharacterSelectDescription;

	private Vector3 player3OPCharacterSelectBigSlot;

	private Vector3 player3OPCharacterSelectQuestBig;

	private Vector3 player3OPCharacterSelectUnlockInfo;

	private Vector3 player3OPCharacterSelectSelectables;

	private Vector3 player3OPAcceptButton;

	private Vector3 player3OPInstructionText;

	private Vector3 player4OPCharacterSelectStats;

	private Vector3 player4OPCharacterSelectDescription;

	private Vector3 player4OPCharacterSelectBigSlot;

	private Vector3 player4OPCharacterSelectQuestBig;

	private Vector3 player4OPCharacterSelectUnlockInfo;

	private Vector3 player4OPCharacterSelectSelectables;

	private Vector3 player4OPAcceptButton;

	private Vector3 player4OPInstructionText;

	private Vector3 characterBoxesOP;

	private Color characterSelectStatsImageOP;

	private Color characterSelectStatsPanelEdgesOP;

	private Color characterSelectStatsImage2OP;

	private Color characterSelectStatsPanelEdges2OP;

	public bool awoken;

	private bool removingCustomCharacter;

	public float pauseCountdown;

	private bool settingInitialInstructionText;

	private void Awake()
	{
		this.slotAgentTypes.Add("Hobo");
		this.slotAgentTypes.Add("Soldier");
		this.slotAgentTypes.Add("Gangbanger");
		this.slotAgentTypes.Add("Thief");
		this.slotAgentTypes.Add("Shopkeeper");
		this.slotAgentTypes.Add("GangbangerB");
		this.slotAgentTypes.Add("Bartender");
		this.slotAgentTypes.Add("Hacker");
		this.slotAgentTypes.Add("Doctor");
		this.slotAgentTypes.Add("Scientist");
		this.slotAgentTypes.Add("Gorilla");
		this.slotAgentTypes.Add("Cop");
		this.slotAgentTypes.Add("Vampire");
		this.slotAgentTypes.Add("Wrestler");
		this.slotAgentTypes.Add("Assassin");
		this.slotAgentTypes.Add("Comedian");
		this.slotAgentTypes.Add("Athlete");
		this.slotAgentTypes.Add("ShapeShifter");
		this.slotAgentTypes.Add("Businessman");
		this.slotAgentTypes.Add("Werewolf");
		this.slotAgentTypes.Add("Cannibal");
		this.slotAgentTypes.Add("Slavemaster");
		if (!GameController.gameController.demoMode)
		{
			this.slotAgentTypes.Add("Zombie");
		}
		this.slotAgentTypes.Add("Firefighter");
		this.slotAgentTypes.Add("Mafia");
		this.slotAgentTypes.Add("RobotPlayer");
		if (GameController.gameController.dcContent)
		{
			this.slotAgentTypes.Add("Bouncer");
			this.slotAgentTypes.Add("Courier");
			this.slotAgentTypes.Add("Alien");
			this.slotAgentTypes.Add("Guard");
			this.slotAgentTypes.Add("Demolitionist");
			this.slotAgentTypes.Add("MechPilot");
		}
		this.unlockedInFreeVersion.Add("Hobo");
		this.unlockedInFreeVersion.Add("Soldier");
		this.unlockedInFreeVersion.Add("Gangbanger");
		this.unlockedInFreeVersion.Add("Thief");
		this.unlockedInFreeVersion.Add("Hacker");
		this.unlockedInFreeVersion.Add("Doctor");
		this.unlockedInFreeVersion.Add("Scientist");
		this.unlockedInFreeVersion.Add("Gorilla");
		for (int i = 0; i < this.slotAgentTypes.Count; i++)
		{
			this.slotAgentTypesComplete.Add(this.slotAgentTypes[i]);
		}
		this.slotAgentTypesComplete.Add("UpperCruster");
		this.slotAgentTypesComplete.Add("Cop2");
		if (GameController.gameController.dcContent)
		{
			this.slotAgentTypesComplete.Add("Guard2");
		}
		this.canvas = base.GetComponent<Canvas>();
		this.characterLoaded = new bool[16];
		this.attemptedCharacterLoad = new bool[16];
		this.awoken = true;
	}

	public void AddDLCCharactersSeparate()
	{
		Debug.Log("Add DLC Characters");
		this.slotAgentTypes.Add("Bouncer");
		this.slotAgentTypes.Add("Courier");
		this.slotAgentTypes.Add("Alien");
		this.slotAgentTypes.Add("Guard");
		this.slotAgentTypes.Add("Demolitionist");
		this.slotAgentTypes.Add("MechPilot");
	}

	private void Start()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
	}

	public void RealStart()
	{
		base.Invoke("SetupCharacters", 0.1f);
		if (((this.gc.sessionDataBig.curLevel == 0 || this.gc.levelType == "HomeBase") && (this.gc.alphasMode || this.gc.sessionDataBig.mustSelectCharacter)) || this.gc.mainGUI.doingInitialCharacterSelect)
		{
			base.transform.Find("BlackBackground").gameObject.SetActive(true);
		}
	}

	public void RealStartB()
	{
		base.Invoke("RealStartB2", 0.1f);
	}

	public void RealStartB2()
	{
		this.agent = this.gc.playerAgent;
		this.dummyAgent = this.gc.dummyAgent;
		if (this.dummyAgent == null)
		{
			this.dummyAgent = GameObject.Find("DummyAgent").GetComponent<Agent>();
		}
	}

	public void LoadCharacters()
	{
		base.StartCoroutine(this.LoadCharacters2());
	}

	private IEnumerator LoadCharacters2()
	{
		yield return null;
		CharacterCreation component = GameObject.Find("CharacterCreation").GetComponent<CharacterCreation>();
		for (int i = 32; i < 48; i++)
		{
			if (this.gc.sessionDataBig.customCharacterSlots[i - 32] != "" && this.gc.sessionDataBig.customCharacterSlots[i - 32] != null)
			{
				if (this.gc.sessionDataBig.customCharacterSlotsDetails[i - 32].characterName != "" && this.gc.sessionDataBig.customCharacterSlotsDetails[i - 32].characterName != null)
				{
					this.characterLoaded[i - 32] = false;
					this.attemptedCharacterLoad[i - 32] = true;
				}
				else
				{
					component.LoadCharacterLight(i - 32, false);
				}
			}
			else
			{
				this.characterLoaded[i - 32] = false;
				this.attemptedCharacterLoad[i - 32] = true;
			}
		}
		bool slotsLoaded = false;
		do
		{
			slotsLoaded = true;
			for (int j = 0; j < 16; j++)
			{
				if (!this.attemptedCharacterLoad[j])
				{
					slotsLoaded = false;
				}
			}
			if (!slotsLoaded)
			{
				yield return null;
			}
		}
		while (!slotsLoaded);
		this.allSlotsLoaded = true;
		yield break;
	}

	public void SetupCharacters()
	{
		this.gc.mainGUI.StartCoroutine(this.gc.mainGUI.SetupCharacters());
	}

	public void SetupCharacters2()
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		for (int i = 0; i < this.slotAgentTypes.Count; i++)
		{
			if (this.gc.freeVersion && this.unlockedInFreeVersion.Contains(this.slotAgentTypes[i]))
			{
				list.Add(this.slotAgentTypes[i]);
			}
			else if (!this.gc.freeVersion && this.gc.unlocks.IsUnlocked(this.slotAgentTypes[i], "Agent"))
			{
				list.Add(this.slotAgentTypes[i]);
			}
			else
			{
				list2.Add(this.slotAgentTypes[i]);
			}
		}
		this.slotAgentTypes.Clear();
		for (int j = 0; j < list.Count; j++)
		{
			this.slotAgentTypes.Add(list[j]);
		}
		for (int k = 0; k < list2.Count; k++)
		{
			this.slotAgentTypes.Add(list2[k]);
		}
		this.dummyAgent = this.gc.dummyAgent;
		if (this.dummyAgent == null)
		{
			this.dummyAgent = GameObject.Find("DummyAgent").GetComponent<Agent>();
		}
		for (int l = 0; l < 48; l++)
		{
			if (l < this.slotAgentTypes.Count)
			{
				try
				{
					this.SetupSlotAgent(l, this.slotAgentTypes[l], this.agent);
				}
				catch
				{
					string[] array = new string[6];
					array[0] = "SetupSlotAgent Fail: ";
					array[1] = l.ToString();
					array[2] = " - ";
					array[3] = this.slotAgentTypes[l];
					array[4] = " - ";
					int num = 5;
					Agent agent = this.agent;
					array[num] = ((agent != null) ? agent.ToString() : null);
					Debug.LogError(string.Concat(array));
				}
				if (this.gc.freeVersion && this.unlockedInFreeVersion.Contains(this.slotAgentTypes[l]))
				{
					this.unlocked[l] = true;
				}
				else if (!this.gc.freeVersion && this.gc.unlocks.IsUnlocked(this.slotAgentTypes[l], "Agent"))
				{
					this.unlocked[l] = true;
				}
				else
				{
					this.slotAgent[l].transform.Find("DisabledImage").gameObject.SetActive(true);
				}
			}
			else
			{
				if (l >= 32 && l < 48)
				{
					try
					{
						bool flag = false;
						if (this.gc.sessionDataBig.customCharacterSlots[l - 32] != "" && this.gc.sessionDataBig.customCharacterSlots[l - 32] != null)
						{
							bool flag2 = (this.gc.sessionDataBig.customCharacterSlotsDetails[l - 32].characterName != "" && this.gc.sessionDataBig.customCharacterSlotsDetails[l - 32].characterName != null) || this.characterLoaded[l - 32];
							if (flag2)
							{
								try
								{
									this.SetupSlotAgent(l, this.gc.sessionDataBig.customCharacterSlots[l - 32], this.agent);
								}
								catch
								{
									string[] array2 = new string[6];
									array2[0] = "SetupSlotAgent Fail: ";
									array2[1] = l.ToString();
									array2[2] = " - ";
									array2[3] = this.slotAgentTypes[l];
									array2[4] = " - ";
									int num2 = 5;
									Agent agent2 = this.agent;
									array2[num2] = ((agent2 != null) ? agent2.ToString() : null);
									Debug.LogError(string.Concat(array2));
								}
								flag = this.gc.sessionDataBig.customCharacterSlotsDetails[l - 32].exceededPoints;
								if (!this.gc.freeVersion)
								{
									this.unlocked[l] = true;
								}
							}
							else
							{
								this.slotAgent[l].gameObject.SetActive(false);
								this.gc.sessionDataBig.customCharacterSlots[l - 32] = "";
							}
						}
						else
						{
							this.slotAgent[l].gameObject.SetActive(false);
						}
						if (!this.gc.multiplayerMode || this.gc.sessionDataBig.passwordProtection || this.gc.debugMode || !flag)
						{
							bool freeVersion = this.gc.freeVersion;
						}
						goto IL_0520;
					}
					catch
					{
						Debug.LogError("Error loading custom character " + (l - 32).ToString());
						try
						{
							this.slotAgent[l].gameObject.SetActive(false);
							this.gc.sessionDataBig.customCharacterSlots[l - 32] = "";
						}
						catch
						{
							Debug.LogError("Second error loading custom character.  customCharacterSlots.Count = " + this.gc.sessionDataBig.customCharacterSlots.Count.ToString());
						}
						goto IL_0520;
					}
				}
				this.slotAgent[l].gameObject.SetActive(false);
			}
			IL_0520:;
		}
		this.didSetupCharacters2 = true;
	}

	public void SelectInitialAgent()
	{
		string text = "Hobo";
		string text2 = "Soldier";
		string text3 = "Gangbanger";
		string text4 = "Thief";
		if (this.gc.playerAgent.agentName != "" && this.gc.playerAgent.agentName != null && this.gc.playerAgent.agentName != "Playerr")
		{
			if (this.gc.playerAgent.agentName == "Custom" && !this.gc.playerAgent.possessing)
			{
				for (int i = 32; i < 48; i++)
				{
					if (this.slotAgent[i].transform.parent.GetComponent<InvSlot>().characterSelectType == this.gc.playerAgent.agentRealName)
					{
						text = this.gc.playerAgent.agentRealName;
					}
				}
			}
			else if (this.gc.playerAgent.agentName == "Cop2" && !this.gc.playerAgent.possessing)
			{
				text = "Cop";
			}
			else if (this.gc.playerAgent.agentName == "Guard2" && !this.gc.playerAgent.possessing)
			{
				text = "Guard";
			}
			else if (this.gc.playerAgent.agentName == "UpperCruster" && !this.gc.playerAgent.possessing)
			{
				text = "Hobo";
			}
			else if (this.gc.playerAgent.agentName == "MechFilled" && this.gc.playerAgent.oma.originalName != "Custom")
			{
				text = "MechPilot";
			}
			else if (this.gc.playerAgent.mechFilled)
			{
				for (int j = 32; j < 48; j++)
				{
					if (this.slotAgent[j].transform.parent.GetComponent<InvSlot>().characterSelectType == this.gc.playerAgent.statusEffects.customShapeShifterOriginalName)
					{
						text = this.gc.playerAgent.statusEffects.customShapeShifterOriginalName;
					}
				}
			}
			else if (this.gc.playerAgent.transforming || this.gc.playerAgent.agentName == "WerewolfB")
			{
				text = "Werewolf";
			}
			else if (this.gc.playerAgent.possessing || !this.slotAgentTypes.Contains(this.gc.playerAgent.agentName))
			{
				if (this.gc.playerAgent.statusEffects.customShapeShifter)
				{
					for (int k = 32; k < 48; k++)
					{
						if (this.slotAgent[k].transform.parent.GetComponent<InvSlot>().characterSelectType == this.gc.playerAgent.statusEffects.customShapeShifterOriginalName)
						{
							text = this.gc.playerAgent.statusEffects.customShapeShifterOriginalName;
						}
					}
				}
				else
				{
					text = "ShapeShifter";
				}
			}
			else
			{
				text = this.gc.playerAgent.agentName;
			}
		}
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			if (this.gc.playerAgent2.agentName != "" && this.gc.playerAgent2.agentName != null && this.gc.playerAgent.agentName != "Playerr")
			{
				if (this.gc.playerAgent2.agentName == "Custom")
				{
					for (int l = 32; l < 48; l++)
					{
						if (this.slotAgent[l].transform.parent.GetComponent<InvSlot>().characterSelectType == this.gc.playerAgent2.agentRealName)
						{
							text2 = this.gc.playerAgent2.agentRealName;
						}
					}
				}
				else if (this.gc.playerAgent2.agentName == "Cop2" && !this.gc.playerAgent2.possessing)
				{
					text2 = "Cop";
				}
				else if (this.gc.playerAgent2.agentName == "Guard2" && !this.gc.playerAgent2.possessing)
				{
					text2 = "Guard";
				}
				else if (this.gc.playerAgent2.agentName == "UpperCruster" && !this.gc.playerAgent2.possessing)
				{
					text2 = "Hobo";
				}
				else if (this.gc.playerAgent2.agentName == "MechFilled" && this.gc.playerAgent2.oma.originalName != "Custom")
				{
					text2 = "MechPilot";
				}
				else if (this.gc.playerAgent2.mechFilled)
				{
					for (int m = 32; m < 48; m++)
					{
						if (this.slotAgent[m].transform.parent.GetComponent<InvSlot>().characterSelectType == this.gc.playerAgent2.statusEffects.customShapeShifterOriginalName)
						{
							text2 = this.gc.playerAgent2.statusEffects.customShapeShifterOriginalName;
						}
					}
				}
				else if (this.gc.playerAgent2.transforming || this.gc.playerAgent2.agentName == "WerewolfB")
				{
					text2 = "Werewolf";
				}
				else if (this.gc.playerAgent2.possessing || !this.slotAgentTypes.Contains(this.gc.playerAgent2.agentName))
				{
					if (this.gc.playerAgent2.statusEffects.customShapeShifter)
					{
						for (int n = 32; n < 48; n++)
						{
							if (this.slotAgent[n].transform.parent.GetComponent<InvSlot>().characterSelectType == this.gc.playerAgent2.statusEffects.customShapeShifterOriginalName)
							{
								text2 = this.gc.playerAgent2.statusEffects.customShapeShifterOriginalName;
							}
						}
					}
					else
					{
						text2 = "ShapeShifter";
					}
				}
				else
				{
					text2 = this.gc.playerAgent2.agentName;
				}
			}
			if (this.gc.fourPlayerMode)
			{
				if (this.gc.playerAgent3.agentName != "" && this.gc.playerAgent3.agentName != null && this.gc.playerAgent.agentName != "Playerr")
				{
					if (this.gc.playerAgent3.agentName == "Custom")
					{
						for (int num = 32; num < 48; num++)
						{
							if (this.slotAgent[num].transform.parent.GetComponent<InvSlot>().characterSelectType == this.gc.playerAgent3.agentRealName)
							{
								text3 = this.gc.playerAgent3.agentRealName;
							}
						}
					}
					else if (this.gc.playerAgent3.agentName == "Cop2" && !this.gc.playerAgent3.possessing)
					{
						text3 = "Cop";
					}
					else if (this.gc.playerAgent3.agentName == "Guard2" && !this.gc.playerAgent3.possessing)
					{
						text3 = "Guard";
					}
					else if (this.gc.playerAgent3.agentName == "UpperCruster" && !this.gc.playerAgent3.possessing)
					{
						text3 = "Hobo";
					}
					else if (this.gc.playerAgent3.agentName == "MechFilled" && this.gc.playerAgent3.oma.originalName != "Custom")
					{
						text3 = "MechPilot";
					}
					else if (this.gc.playerAgent3.mechFilled)
					{
						for (int num2 = 32; num2 < 48; num2++)
						{
							if (this.slotAgent[num2].transform.parent.GetComponent<InvSlot>().characterSelectType == this.gc.playerAgent3.statusEffects.customShapeShifterOriginalName)
							{
								text3 = this.gc.playerAgent3.statusEffects.customShapeShifterOriginalName;
							}
						}
					}
					else if (this.gc.playerAgent3.transforming || this.gc.playerAgent3.agentName == "WerewolfB")
					{
						text3 = "Werewolf";
					}
					else if (this.gc.playerAgent3.possessing || !this.slotAgentTypes.Contains(this.gc.playerAgent3.agentName))
					{
						if (this.gc.playerAgent3.statusEffects.customShapeShifter)
						{
							for (int num3 = 32; num3 < 48; num3++)
							{
								if (this.slotAgent[num3].transform.parent.GetComponent<InvSlot>().characterSelectType == this.gc.playerAgent3.statusEffects.customShapeShifterOriginalName)
								{
									text3 = this.gc.playerAgent3.statusEffects.customShapeShifterOriginalName;
								}
							}
						}
						else
						{
							text3 = "ShapeShifter";
						}
					}
					else
					{
						text3 = this.gc.playerAgent3.agentName;
					}
				}
				if (!this.gc.sessionDataBig.threePlayer && this.gc.playerAgent4.agentName != "" && this.gc.playerAgent4.agentName != null && this.gc.playerAgent.agentName != "Playerr")
				{
					if (this.gc.playerAgent4.agentName == "Custom")
					{
						for (int num4 = 32; num4 < 48; num4++)
						{
							if (this.slotAgent[num4].transform.parent.GetComponent<InvSlot>().characterSelectType == this.gc.playerAgent4.agentRealName)
							{
								text4 = this.gc.playerAgent4.agentRealName;
							}
						}
					}
					else if (this.gc.playerAgent4.agentName == "Cop2" && !this.gc.playerAgent4.possessing)
					{
						text4 = "Cop";
					}
					else if (this.gc.playerAgent4.agentName == "Guard2" && !this.gc.playerAgent4.possessing)
					{
						text4 = "Guard";
					}
					else if (this.gc.playerAgent4.agentName == "UpperCruster" && !this.gc.playerAgent4.possessing)
					{
						text4 = "Hobo";
					}
					else if (this.gc.playerAgent4.agentName == "MechFilled" && this.gc.playerAgent4.oma.originalName != "Custom")
					{
						text4 = "MechPilot";
					}
					else if (this.gc.playerAgent4.mechFilled)
					{
						for (int num5 = 32; num5 < 48; num5++)
						{
							if (this.slotAgent[num5].transform.parent.GetComponent<InvSlot>().characterSelectType == this.gc.playerAgent4.statusEffects.customShapeShifterOriginalName)
							{
								text4 = this.gc.playerAgent4.statusEffects.customShapeShifterOriginalName;
							}
						}
					}
					else if (this.gc.playerAgent4.transforming || this.gc.playerAgent4.agentName == "WerewolfB")
					{
						text4 = "Werewolf";
					}
					else if (this.gc.playerAgent4.possessing || !this.slotAgentTypes.Contains(this.gc.playerAgent4.agentName))
					{
						if (this.gc.playerAgent4.statusEffects.customShapeShifter)
						{
							for (int num6 = 32; num6 < 48; num6++)
							{
								if (this.slotAgent[num6].transform.parent.GetComponent<InvSlot>().characterSelectType == this.gc.playerAgent4.statusEffects.customShapeShifterOriginalName)
								{
									text4 = this.gc.playerAgent4.statusEffects.customShapeShifterOriginalName;
								}
							}
						}
						else
						{
							text4 = "ShapeShifter";
						}
					}
					else
					{
						text4 = this.gc.playerAgent4.agentName;
					}
				}
			}
		}
		this.slotAgent[48] = this.player1Tr.Find("CharacterSelectBigSlot").transform.Find("SlotAgent").gameObject;
		try
		{
			this.SetupSlotAgent(48, text, this.gc.playerAgent);
		}
		catch
		{
			string text5 = "Failed SetupSlotAgent for ";
			string text6 = text;
			string text7 = ", ";
			Agent playerAgent = this.gc.playerAgent;
			Debug.LogError(text5 + text6 + text7 + ((playerAgent != null) ? playerAgent.ToString() : null));
		}
		this.gc.playerAgent.mainGUI.curSelected = this.selectedInvSlot[0].GetComponent<Selectable>();
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			this.slotAgent[49] = this.player2Tr.Find("CharacterSelectBigSlot").transform.Find("SlotAgent").gameObject;
			try
			{
				this.SetupSlotAgent(48, text2, this.gc.playerAgent2);
			}
			catch
			{
				string text8 = "Failed SetupSlotAgent for ";
				string text9 = text2;
				string text10 = ", ";
				Agent playerAgent2 = this.gc.playerAgent2;
				Debug.LogError(text8 + text9 + text10 + ((playerAgent2 != null) ? playerAgent2.ToString() : null));
			}
			this.gc.playerAgent2.mainGUI.curSelected = this.selectedInvSlot[1].GetComponent<Selectable>();
			if (this.gc.fourPlayerMode)
			{
				this.slotAgent[50] = this.player3Tr.Find("CharacterSelectBigSlot").transform.Find("SlotAgent").gameObject;
				try
				{
					this.SetupSlotAgent(48, text3, this.gc.playerAgent3);
				}
				catch
				{
					string text11 = "Failed SetupSlotAgent for ";
					string text12 = text3;
					string text13 = ", ";
					Agent playerAgent3 = this.gc.playerAgent3;
					Debug.LogError(text11 + text12 + text13 + ((playerAgent3 != null) ? playerAgent3.ToString() : null));
				}
				this.gc.playerAgent3.mainGUI.curSelected = this.selectedInvSlot[2].GetComponent<Selectable>();
				if (!this.gc.sessionDataBig.threePlayer)
				{
					this.slotAgent[51] = this.player4Tr.Find("CharacterSelectBigSlot").transform.Find("SlotAgent").gameObject;
					try
					{
						this.SetupSlotAgent(48, text4, this.gc.playerAgent4);
					}
					catch
					{
						string text14 = "Failed SetupSlotAgent for ";
						string text15 = text4;
						string text16 = ", ";
						Agent playerAgent4 = this.gc.playerAgent4;
						Debug.LogError(text14 + text15 + text16 + ((playerAgent4 != null) ? playerAgent4.ToString() : null));
					}
					this.gc.playerAgent4.mainGUI.curSelected = this.selectedInvSlot[3].GetComponent<Selectable>();
				}
			}
		}
	}

	public void UnlockAgent(string agentName)
	{
		for (int i = 0; i < this.slotAgentTypes.Count; i++)
		{
			if (this.slotAgentTypes[i] == agentName)
			{
				this.unlocked[i] = true;
				this.slotAgent[i].transform.Find("DisabledImage").gameObject.SetActive(false);
				this.unlockedNewCharacters = true;
			}
		}
	}

	public void AddCustomCharacter(int slotNum)
	{
		this.SetupSlotAgent(slotNum + 32, this.gc.sessionDataBig.customCharacterSlots[slotNum], this.gc.mainGUI.characterCreationScript.agent);
		this.unlocked[slotNum + 32] = true;
		this.SetupSlotAgent(slotNum + 32, this.gc.sessionDataBig.customCharacterSlots[slotNum], this.gc.mainGUI.characterCreationScript.agent);
		this.SetupSlotAgent(48, this.gc.sessionDataBig.customCharacterSlots[slotNum], this.gc.mainGUI.characterCreationScript.agent);
	}

	public void RemoveCustomCharacter(string agentName)
	{
		for (int i = 32; i < 48; i++)
		{
			if (this.slotAgent[i].transform.parent.GetComponent<InvSlot>().characterSelectType == agentName)
			{
				this.unlocked[i] = false;
				this.slotAgent[i].gameObject.SetActive(false);
				this.gc.sessionDataBig.customCharacterSlots[i - 32] = "";
				this.gc.sessionDataBig.customCharacterSlotsDetails[i - 32] = null;
				this.slotAgent[i].transform.parent.GetComponent<InvSlot>().characterSelectType = "";
				this.removingCustomCharacter = true;
				if (this.selectedInvSlot[0] != null && this.selectedInvSlot[0].slotNumber == i)
				{
					this.UnAcceptChoice(0);
					this.SetupSlotAgent(48, "", this.gc.playerAgent);
				}
				if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					if (this.selectedInvSlot[1] != null && this.selectedInvSlot[1].slotNumber == i)
					{
						this.UnAcceptChoice(1);
						this.SetupSlotAgent(48, "", this.gc.playerAgent2);
					}
					if (this.gc.fourPlayerMode)
					{
						if (this.selectedInvSlot[2] != null && this.selectedInvSlot[2].slotNumber == i)
						{
							this.UnAcceptChoice(2);
							this.SetupSlotAgent(48, "", this.gc.playerAgent3);
						}
						if (!this.gc.sessionDataBig.threePlayer && this.selectedInvSlot[3] != null && this.selectedInvSlot[3].slotNumber == i)
						{
							this.UnAcceptChoice(3);
							this.SetupSlotAgent(48, "", this.gc.playerAgent4);
						}
					}
				}
				this.removingCustomCharacter = false;
			}
		}
	}

	public void FakeStart()
	{
		this.gc = GameController.gameController;
		this.agent = this.gc.playerAgent;
		this.invInterface = this.agent.mainGUI.invInterface;
		this.selectedInvSlot = new InvSlot[4];
		this.curSelected = new string[4];
		this.curSelectedNum = new int[4];
		this.characterSelectStatsText = new Text[4];
		this.characterSelectDescriptionText = new Text[4];
		this.characterSelectQuestBigText = new Text[4];
		this.characterSelectUnlockInfoText = new Text[4];
		this.choiceAccepted = new bool[4];
		this.justAcceptedChoice = new bool[4];
		this.selectableHairType = new Selectable[4];
		this.selectableHairColor = new Selectable[4];
		this.selectableFacialHairType = new Selectable[4];
		this.selectableSkinColor = new Selectable[4];
		this.lastSelected = new Selectable[4];
		this.lastSelectableCosmetic = new Selectable[4];
		this.instructionText = new Transform[4];
		this.instructionText1 = new Text[4];
		this.instructionText2 = new Text[4];
		this.instructionText3 = new Text[4];
		this.instructionText4 = new Text[4];
		this.instructionTextImage1 = new Image[4];
		this.instructionTextImage2 = new Image[4];
		this.instructionTextImage3 = new Image[4];
		this.instructionTextImage4 = new Image[4];
		this.bigSlot = new Transform[4];
		this.bigSlotText = new Text[4];
		this.slotAgentAnimator = new Animator[4];
		this.player1Tr = base.transform.Find("Player1").transform;
		this.player2Tr = base.transform.Find("Player2").transform;
		this.player3Tr = base.transform.Find("Player3").transform;
		this.player4Tr = base.transform.Find("Player4").transform;
		this.characterSelectSelectables1 = this.player1Tr.Find("CharacterSelectSelectables").gameObject;
		this.acceptButton = this.player1Tr.transform.Find("AcceptButton").gameObject;
		this.player2Tr.transform.Find("AcceptButton").gameObject.SetActive(false);
		this.player3Tr.transform.Find("AcceptButton").gameObject.SetActive(false);
		this.player4Tr.transform.Find("AcceptButton").gameObject.SetActive(false);
		this.acceptButton.GetComponentInChildren<Text>().text = this.gc.nameDB.GetName("Accept", "Interface") + " <color=yellow>(E)</color>";
		this.characterSelectStatsText[0] = this.player1Tr.transform.Find("CharacterSelectStats").GetComponentInChildren<Text>();
		this.characterSelectStatsText[1] = this.player2Tr.transform.Find("CharacterSelectStats").GetComponentInChildren<Text>();
		this.characterSelectStatsText[2] = this.player3Tr.transform.Find("CharacterSelectStats").GetComponentInChildren<Text>();
		this.characterSelectStatsText[3] = this.player4Tr.transform.Find("CharacterSelectStats").GetComponentInChildren<Text>();
		this.characterSelectDescriptionText[0] = this.player1Tr.transform.Find("CharacterSelectDescription").GetComponentInChildren<Text>();
		this.characterSelectDescriptionText[1] = this.player2Tr.transform.Find("CharacterSelectDescription").GetComponentInChildren<Text>();
		this.characterSelectDescriptionText[2] = this.player3Tr.transform.Find("CharacterSelectDescription").GetComponentInChildren<Text>();
		this.characterSelectDescriptionText[3] = this.player4Tr.transform.Find("CharacterSelectDescription").GetComponentInChildren<Text>();
		this.characterSelectQuestBigText[0] = this.player1Tr.transform.Find("CharacterSelectQuestBig").GetComponentInChildren<Text>();
		this.characterSelectQuestBigText[1] = this.player2Tr.transform.Find("CharacterSelectQuestBig").GetComponentInChildren<Text>();
		this.characterSelectQuestBigText[2] = this.player3Tr.transform.Find("CharacterSelectQuestBig").GetComponentInChildren<Text>();
		this.characterSelectQuestBigText[3] = this.player4Tr.transform.Find("CharacterSelectQuestBig").GetComponentInChildren<Text>();
		this.characterSelectUnlockInfoText[0] = this.player1Tr.transform.Find("CharacterSelectUnlockInfo").GetComponentInChildren<Text>();
		this.characterSelectUnlockInfoText[1] = this.player2Tr.transform.Find("CharacterSelectUnlockInfo").GetComponentInChildren<Text>();
		this.characterSelectUnlockInfoText[2] = this.player3Tr.transform.Find("CharacterSelectUnlockInfo").GetComponentInChildren<Text>();
		this.characterSelectUnlockInfoText[3] = this.player4Tr.transform.Find("CharacterSelectUnlockInfo").GetComponentInChildren<Text>();
		this.fakeSlot = base.transform.Find("FakeSlot").GetComponent<InvSlot>();
		this.selectableHairType[0] = this.player1Tr.transform.Find("CharacterSelectSelectables").transform.Find("SelectableHairType").transform.GetChild(0).GetComponent<Selectable>();
		this.selectableHairColor[0] = this.player1Tr.transform.Find("CharacterSelectSelectables").transform.Find("SelectableHairColor").transform.GetChild(0).GetComponent<Selectable>();
		this.selectableFacialHairType[0] = this.player1Tr.transform.Find("CharacterSelectSelectables").transform.Find("SelectableFacialHairType").transform.GetChild(0).GetComponent<Selectable>();
		this.selectableSkinColor[0] = this.player1Tr.transform.Find("CharacterSelectSelectables").transform.Find("SelectableSkinColor").transform.GetChild(0).GetComponent<Selectable>();
		this.selectableHairType[1] = this.player2Tr.transform.Find("CharacterSelectSelectables").transform.Find("SelectableHairType").transform.GetChild(0).GetComponent<Selectable>();
		this.selectableHairColor[1] = this.player2Tr.transform.Find("CharacterSelectSelectables").transform.Find("SelectableHairColor").transform.GetChild(0).GetComponent<Selectable>();
		this.selectableFacialHairType[1] = this.player2Tr.transform.Find("CharacterSelectSelectables").transform.Find("SelectableFacialHairType").transform.GetChild(0).GetComponent<Selectable>();
		this.selectableSkinColor[1] = this.player2Tr.transform.Find("CharacterSelectSelectables").transform.Find("SelectableSkinColor").transform.GetChild(0).GetComponent<Selectable>();
		this.selectableHairType[2] = this.player3Tr.transform.Find("CharacterSelectSelectables").transform.Find("SelectableHairType").transform.GetChild(0).GetComponent<Selectable>();
		this.selectableHairColor[2] = this.player3Tr.transform.Find("CharacterSelectSelectables").transform.Find("SelectableHairColor").transform.GetChild(0).GetComponent<Selectable>();
		this.selectableFacialHairType[2] = this.player3Tr.transform.Find("CharacterSelectSelectables").transform.Find("SelectableFacialHairType").transform.GetChild(0).GetComponent<Selectable>();
		this.selectableSkinColor[2] = this.player3Tr.transform.Find("CharacterSelectSelectables").transform.Find("SelectableSkinColor").transform.GetChild(0).GetComponent<Selectable>();
		this.selectableHairType[3] = this.player4Tr.transform.Find("CharacterSelectSelectables").transform.Find("SelectableHairType").transform.GetChild(0).GetComponent<Selectable>();
		this.selectableHairColor[3] = this.player4Tr.transform.Find("CharacterSelectSelectables").transform.Find("SelectableHairColor").transform.GetChild(0).GetComponent<Selectable>();
		this.selectableFacialHairType[3] = this.player4Tr.transform.Find("CharacterSelectSelectables").transform.Find("SelectableFacialHairType").transform.GetChild(0).GetComponent<Selectable>();
		this.selectableSkinColor[3] = this.player4Tr.transform.Find("CharacterSelectSelectables").transform.Find("SelectableSkinColor").transform.GetChild(0).GetComponent<Selectable>();
		this.instructionText[0] = this.player1Tr.transform.Find("InstructionText").transform;
		this.instructionText[1] = this.player2Tr.transform.Find("InstructionText").transform;
		this.instructionText[2] = this.player3Tr.transform.Find("InstructionText").transform;
		this.instructionText[3] = this.player4Tr.transform.Find("InstructionText").transform;
		this.instructionText1[0] = this.instructionText[0].transform.Find("InstructionText1").GetComponent<Text>();
		this.instructionText1[1] = this.instructionText[1].transform.Find("InstructionText1").GetComponent<Text>();
		this.instructionText1[2] = this.instructionText[2].transform.Find("InstructionText1").GetComponent<Text>();
		this.instructionText1[3] = this.instructionText[3].transform.Find("InstructionText1").GetComponent<Text>();
		this.instructionText2[0] = this.instructionText[0].transform.Find("InstructionText2").GetComponent<Text>();
		this.instructionText2[1] = this.instructionText[1].transform.Find("InstructionText2").GetComponent<Text>();
		this.instructionText2[2] = this.instructionText[2].transform.Find("InstructionText2").GetComponent<Text>();
		this.instructionText2[3] = this.instructionText[3].transform.Find("InstructionText2").GetComponent<Text>();
		this.instructionText3[0] = this.instructionText[0].transform.Find("InstructionText3").GetComponent<Text>();
		this.instructionText3[1] = this.instructionText[1].transform.Find("InstructionText3").GetComponent<Text>();
		this.instructionText3[2] = this.instructionText[2].transform.Find("InstructionText3").GetComponent<Text>();
		this.instructionText3[3] = this.instructionText[3].transform.Find("InstructionText3").GetComponent<Text>();
		this.instructionText4[0] = this.instructionText[0].transform.Find("InstructionText4").GetComponent<Text>();
		this.instructionText4[1] = this.instructionText[1].transform.Find("InstructionText4").GetComponent<Text>();
		this.instructionText4[2] = this.instructionText[2].transform.Find("InstructionText4").GetComponent<Text>();
		this.instructionText4[3] = this.instructionText[3].transform.Find("InstructionText4").GetComponent<Text>();
		this.instructionTextImage1[0] = this.instructionText[0].transform.Find("InstructionTextImage1").GetComponent<Image>();
		this.instructionTextImage1[1] = this.instructionText[1].transform.Find("InstructionTextImage1").GetComponent<Image>();
		this.instructionTextImage1[2] = this.instructionText[2].transform.Find("InstructionTextImage1").GetComponent<Image>();
		this.instructionTextImage1[3] = this.instructionText[3].transform.Find("InstructionTextImage1").GetComponent<Image>();
		this.instructionTextImage2[0] = this.instructionText[0].transform.Find("InstructionTextImage2").GetComponent<Image>();
		this.instructionTextImage2[1] = this.instructionText[1].transform.Find("InstructionTextImage2").GetComponent<Image>();
		this.instructionTextImage2[2] = this.instructionText[2].transform.Find("InstructionTextImage2").GetComponent<Image>();
		this.instructionTextImage2[3] = this.instructionText[3].transform.Find("InstructionTextImage2").GetComponent<Image>();
		this.instructionTextImage3[0] = this.instructionText[0].transform.Find("InstructionTextImage3").GetComponent<Image>();
		this.instructionTextImage3[1] = this.instructionText[1].transform.Find("InstructionTextImage3").GetComponent<Image>();
		this.instructionTextImage3[2] = this.instructionText[2].transform.Find("InstructionTextImage3").GetComponent<Image>();
		this.instructionTextImage3[3] = this.instructionText[3].transform.Find("InstructionTextImage3").GetComponent<Image>();
		this.instructionTextImage4[0] = this.instructionText[0].transform.Find("InstructionTextImage4").GetComponent<Image>();
		this.instructionTextImage4[1] = this.instructionText[1].transform.Find("InstructionTextImage4").GetComponent<Image>();
		this.instructionTextImage4[2] = this.instructionText[2].transform.Find("InstructionTextImage4").GetComponent<Image>();
		this.instructionTextImage4[3] = this.instructionText[3].transform.Find("InstructionTextImage4").GetComponent<Image>();
		this.bigSlot[0] = this.player1Tr.Find("CharacterSelectBigSlot").transform;
		this.bigSlot[1] = this.player2Tr.Find("CharacterSelectBigSlot").transform;
		this.bigSlot[2] = this.player3Tr.Find("CharacterSelectBigSlot").transform;
		this.bigSlot[3] = this.player4Tr.Find("CharacterSelectBigSlot").transform;
		this.bigSlotText[0] = this.bigSlot[0].Find("Text").GetComponent<Text>();
		this.bigSlotText[1] = this.bigSlot[1].Find("Text").GetComponent<Text>();
		this.bigSlotText[2] = this.bigSlot[2].Find("Text").GetComponent<Text>();
		this.bigSlotText[3] = this.bigSlot[3].Find("Text").GetComponent<Text>();
		this.blocker2 = base.transform.Find("Blocker2").gameObject;
		if (this.gc.sessionDataBig.gameLanguage == "schinese" || this.gc.sessionDataBig.specialCharacterSizeFitting)
		{
			for (int i = 0; i < 4; i++)
			{
				this.characterSelectStatsText[i].resizeTextForBestFit = false;
				this.characterSelectDescriptionText[i].resizeTextForBestFit = false;
				this.characterSelectQuestBigText[i].resizeTextForBestFit = false;
			}
		}
		if (!this.setOriginalPositions)
		{
			this.setOriginalPositions = true;
			this.player1OPCharacterSelectStats = this.player1Tr.Find("CharacterSelectStats").transform.localPosition;
			this.player1OPCharacterSelectDescription = this.player1Tr.Find("CharacterSelectDescription").transform.localPosition;
			this.player1OPCharacterSelectBigSlot = this.player1Tr.Find("CharacterSelectBigSlot").transform.localPosition;
			this.player1OPCharacterSelectQuestBig = this.player1Tr.Find("CharacterSelectQuestBig").transform.localPosition;
			this.player1OPCharacterSelectUnlockInfo = this.player1Tr.Find("CharacterSelectUnlockInfo").transform.localPosition;
			this.player1OPCharacterSelectSelectables = this.player1Tr.Find("CharacterSelectSelectables").transform.localPosition;
			this.player1OPAcceptButton = this.player1Tr.Find("AcceptButton").transform.localPosition;
			this.player1OPInstructionText = this.player1Tr.Find("InstructionText").transform.localPosition;
			this.player2OPCharacterSelectStats = this.player2Tr.Find("CharacterSelectStats").transform.localPosition;
			this.player2OPCharacterSelectDescription = this.player2Tr.Find("CharacterSelectDescription").transform.localPosition;
			this.player2OPCharacterSelectBigSlot = this.player2Tr.Find("CharacterSelectBigSlot").transform.localPosition;
			this.player2OPCharacterSelectQuestBig = this.player2Tr.Find("CharacterSelectQuestBig").transform.localPosition;
			this.player2OPCharacterSelectUnlockInfo = this.player2Tr.Find("CharacterSelectUnlockInfo").transform.localPosition;
			this.player2OPCharacterSelectSelectables = this.player2Tr.Find("CharacterSelectSelectables").transform.localPosition;
			this.player2OPAcceptButton = this.player2Tr.Find("AcceptButton").transform.localPosition;
			this.player2OPInstructionText = this.player2Tr.Find("InstructionText").transform.localPosition;
			this.player3OPCharacterSelectStats = this.player3Tr.Find("CharacterSelectStats").transform.localPosition;
			this.player3OPCharacterSelectDescription = this.player3Tr.Find("CharacterSelectDescription").transform.localPosition;
			this.player3OPCharacterSelectBigSlot = this.player3Tr.Find("CharacterSelectBigSlot").transform.localPosition;
			this.player3OPCharacterSelectQuestBig = this.player3Tr.Find("CharacterSelectQuestBig").transform.localPosition;
			this.player3OPCharacterSelectUnlockInfo = this.player3Tr.Find("CharacterSelectUnlockInfo").transform.localPosition;
			this.player3OPCharacterSelectSelectables = this.player3Tr.Find("CharacterSelectSelectables").transform.localPosition;
			this.player3OPAcceptButton = this.player3Tr.Find("AcceptButton").transform.localPosition;
			this.player3OPInstructionText = this.player3Tr.Find("InstructionText").transform.localPosition;
			this.player4OPCharacterSelectStats = this.player4Tr.Find("CharacterSelectStats").transform.localPosition;
			this.player4OPCharacterSelectDescription = this.player4Tr.Find("CharacterSelectDescription").transform.localPosition;
			this.player4OPCharacterSelectBigSlot = this.player4Tr.Find("CharacterSelectBigSlot").transform.localPosition;
			this.player4OPCharacterSelectQuestBig = this.player4Tr.Find("CharacterSelectQuestBig").transform.localPosition;
			this.player4OPCharacterSelectUnlockInfo = this.player4Tr.Find("CharacterSelectUnlockInfo").transform.localPosition;
			this.player4OPCharacterSelectSelectables = this.player4Tr.Find("CharacterSelectSelectables").transform.localPosition;
			this.player4OPAcceptButton = this.player4Tr.Find("AcceptButton").transform.localPosition;
			this.player4OPInstructionText = this.player4Tr.Find("InstructionText").transform.localPosition;
			this.characterBoxesOP = base.transform.Find("CharacterBoxes").transform.localPosition;
			this.characterSelectStatsImageOP = this.player1Tr.Find("CharacterSelectStats").transform.Find("Image").GetComponent<Image>().color;
			this.characterSelectStatsPanelEdgesOP = this.player1Tr.Find("CharacterSelectStats").transform.Find("PanelEdges").GetComponent<Image>().color;
			this.characterSelectStatsImage2OP = this.player2Tr.Find("CharacterSelectStats").transform.Find("Image").GetComponent<Image>().color;
			this.characterSelectStatsPanelEdges2OP = this.player2Tr.Find("CharacterSelectStats").transform.Find("PanelEdges").GetComponent<Image>().color;
		}
		else
		{
			this.player1Tr.Find("CharacterSelectStats").transform.localPosition = this.player1OPCharacterSelectStats;
			this.player1Tr.Find("CharacterSelectDescription").transform.localPosition = this.player1OPCharacterSelectDescription;
			this.player1Tr.Find("CharacterSelectBigSlot").transform.localPosition = this.player1OPCharacterSelectBigSlot;
			this.player1Tr.Find("CharacterSelectQuestBig").transform.localPosition = this.player1OPCharacterSelectQuestBig;
			this.player1Tr.Find("CharacterSelectUnlockInfo").transform.localPosition = this.player1OPCharacterSelectUnlockInfo;
			this.player1Tr.Find("CharacterSelectSelectables").transform.localPosition = this.player1OPCharacterSelectSelectables;
			this.player1Tr.Find("AcceptButton").transform.localPosition = this.player1OPAcceptButton;
			this.player1Tr.Find("InstructionText").transform.localPosition = this.player1OPInstructionText;
			this.player2Tr.Find("CharacterSelectStats").transform.localPosition = this.player2OPCharacterSelectStats;
			this.player2Tr.Find("CharacterSelectDescription").transform.localPosition = this.player2OPCharacterSelectDescription;
			this.player2Tr.Find("CharacterSelectBigSlot").transform.localPosition = this.player2OPCharacterSelectBigSlot;
			this.player2Tr.Find("CharacterSelectQuestBig").transform.localPosition = this.player2OPCharacterSelectQuestBig;
			this.player2Tr.Find("CharacterSelectUnlockInfo").transform.localPosition = this.player2OPCharacterSelectUnlockInfo;
			this.player2Tr.Find("CharacterSelectSelectables").transform.localPosition = this.player2OPCharacterSelectSelectables;
			this.player2Tr.Find("AcceptButton").transform.localPosition = this.player2OPAcceptButton;
			this.player2Tr.Find("InstructionText").transform.localPosition = this.player2OPInstructionText;
			this.player3Tr.Find("CharacterSelectStats").transform.localPosition = this.player3OPCharacterSelectStats;
			this.player3Tr.Find("CharacterSelectDescription").transform.localPosition = this.player3OPCharacterSelectDescription;
			this.player3Tr.Find("CharacterSelectBigSlot").transform.localPosition = this.player3OPCharacterSelectBigSlot;
			this.player3Tr.Find("CharacterSelectQuestBig").transform.localPosition = this.player3OPCharacterSelectQuestBig;
			this.player3Tr.Find("CharacterSelectUnlockInfo").transform.localPosition = this.player3OPCharacterSelectUnlockInfo;
			this.player3Tr.Find("CharacterSelectSelectables").transform.localPosition = this.player3OPCharacterSelectSelectables;
			this.player3Tr.Find("AcceptButton").transform.localPosition = this.player3OPAcceptButton;
			this.player3Tr.Find("InstructionText").transform.localPosition = this.player3OPInstructionText;
			this.player4Tr.Find("CharacterSelectStats").transform.localPosition = this.player4OPCharacterSelectStats;
			this.player4Tr.Find("CharacterSelectDescription").transform.localPosition = this.player4OPCharacterSelectDescription;
			this.player4Tr.Find("CharacterSelectBigSlot").transform.localPosition = this.player4OPCharacterSelectBigSlot;
			this.player4Tr.Find("CharacterSelectQuestBig").transform.localPosition = this.player4OPCharacterSelectQuestBig;
			this.player4Tr.Find("CharacterSelectUnlockInfo").transform.localPosition = this.player4OPCharacterSelectUnlockInfo;
			this.player4Tr.Find("CharacterSelectSelectables").transform.localPosition = this.player4OPCharacterSelectSelectables;
			this.player4Tr.Find("AcceptButton").transform.localPosition = this.player4OPAcceptButton;
			this.player4Tr.Find("InstructionText").transform.localPosition = this.player4OPInstructionText;
			base.transform.Find("CharacterBoxes").transform.localPosition = this.characterBoxesOP;
			base.transform.Find("TitleText").gameObject.SetActive(true);
			this.player1Tr.Find("CharacterSelectDescription").gameObject.SetActive(true);
			this.player1Tr.Find("CharacterSelectQuestBig").gameObject.SetActive(true);
			this.player1Tr.Find("CharacterSelectUnlockInfo").gameObject.SetActive(true);
			this.player1Tr.Find("InstructionText").gameObject.SetActive(true);
			this.player2Tr.Find("CharacterSelectDescription").gameObject.SetActive(true);
			this.player2Tr.Find("CharacterSelectQuestBig").gameObject.SetActive(true);
			this.player2Tr.Find("CharacterSelectUnlockInfo").gameObject.SetActive(true);
			this.player2Tr.Find("InstructionText").gameObject.SetActive(true);
			this.player1Tr.Find("CharacterSelectStats").transform.Find("Image").GetComponent<Image>().color = this.characterSelectStatsImageOP;
			this.player1Tr.Find("CharacterSelectStats").transform.Find("PanelEdges").GetComponent<Image>().color = this.characterSelectStatsPanelEdgesOP;
			this.player2Tr.Find("CharacterSelectStats").transform.Find("Image").GetComponent<Image>().color = this.characterSelectStatsImage2OP;
			this.player2Tr.Find("CharacterSelectStats").transform.Find("PanelEdges").GetComponent<Image>().color = this.characterSelectStatsPanelEdges2OP;
		}
		if (!this.gc.coopMode && !this.gc.fourPlayerMode)
		{
			this.player1Tr.Find("CharacterSelectStats").Find("PanelEdges").GetComponent<RectTransform>()
				.sizeDelta = new Vector2(375f, 954.88f);
			this.player1Tr.Find("CharacterSelectStats").Find("Image").GetComponent<RectTransform>()
				.sizeDelta = new Vector2(375f, 954.43f);
			this.player1Tr.Find("CharacterSelectStats").Find("Text").GetComponent<RectTransform>()
				.sizeDelta = new Vector2(680f, 1845.7f);
			this.player1Tr.Find("CharacterSelectStats").Find("Text").GetComponent<Text>()
				.fontSize = 60;
			this.player1Tr.Find("CharacterSelectStats").Find("Text").GetComponent<Text>()
				.resizeTextMaxSize = 60;
			this.player1Tr.Find("CharacterSelectDescription").Find("Text").GetComponent<Text>()
				.fontSize = 60;
			this.player1Tr.Find("CharacterSelectDescription").Find("Text").GetComponent<Text>()
				.resizeTextMaxSize = 60;
			this.player1Tr.Find("CharacterSelectQuestBig").Find("Text").GetComponent<Text>()
				.fontSize = 60;
			this.player1Tr.Find("CharacterSelectQuestBig").Find("Text").GetComponent<Text>()
				.resizeTextMaxSize = 60;
			if (!this.gc.multiplayerMode)
			{
				this.player1Tr.Find("CharacterSelectDescription").Find("PanelEdges").GetComponent<RectTransform>()
					.sizeDelta = new Vector2(375f, 637f);
				this.player1Tr.Find("CharacterSelectDescription").Find("Image").GetComponent<RectTransform>()
					.sizeDelta = new Vector2(375f, 636.5f);
				this.player1Tr.Find("CharacterSelectDescription").Find("Text").GetComponent<RectTransform>()
					.sizeDelta = new Vector2(660f, 1220f);
				this.player1Tr.Find("CharacterSelectQuestBig").Find("PanelEdges").GetComponent<RectTransform>()
					.sizeDelta = new Vector2(375f, 306f);
				this.player1Tr.Find("CharacterSelectQuestBig").Find("Image").GetComponent<RectTransform>()
					.sizeDelta = new Vector2(375f, 306f);
				this.player1Tr.Find("CharacterSelectQuestBig").Find("Text").GetComponent<RectTransform>()
					.sizeDelta = new Vector2(660f, 535.9f);
				this.player1Tr.Find("CharacterSelectStats").localPosition = new Vector2(-250f, this.player1Tr.Find("CharacterSelectStats").localPosition.y);
				this.player1Tr.Find("CharacterSelectDescription").localPosition = new Vector2(1000f, this.player1Tr.Find("CharacterSelectDescription").localPosition.y + 20f);
				this.player1Tr.Find("CharacterSelectQuestBig").localPosition = new Vector2(1000f, this.player1Tr.Find("CharacterSelectQuestBig").localPosition.y + 20f);
				this.player1Tr.Find("CharacterSelectDescription").Find("Text").localPosition = new Vector2(-372f, this.player1Tr.Find("CharacterSelectDescription").Find("Text").localPosition.y);
				this.player1Tr.Find("CharacterSelectQuestBig").Find("Text").localPosition = new Vector2(-372f, this.player1Tr.Find("CharacterSelectQuestBig").Find("Text").localPosition.y);
			}
			else
			{
				this.player1Tr.Find("CharacterSelectDescription").Find("PanelEdges").GetComponent<RectTransform>()
					.sizeDelta = new Vector2(500f, 420f);
				this.player1Tr.Find("CharacterSelectDescription").Find("Image").GetComponent<RectTransform>()
					.sizeDelta = new Vector2(500f, 420f);
				this.player1Tr.Find("CharacterSelectDescription").Find("Text").GetComponent<RectTransform>()
					.sizeDelta = new Vector2(920f, 764f);
				this.player1Tr.Find("CharacterSelectQuestBig").Find("PanelEdges").GetComponent<RectTransform>()
					.sizeDelta = new Vector2(500f, 228f);
				this.player1Tr.Find("CharacterSelectQuestBig").Find("Image").GetComponent<RectTransform>()
					.sizeDelta = new Vector2(500f, 228f);
				this.player1Tr.Find("CharacterSelectQuestBig").Find("Text").GetComponent<RectTransform>()
					.sizeDelta = new Vector2(920f, 378f);
				this.player1Tr.Find("CharacterSelectStats").localPosition = new Vector2(-187.5f, this.player1Tr.Find("CharacterSelectStats").localPosition.y);
				this.player1Tr.Find("CharacterSelectDescription").localPosition = new Vector2(1000f, 128f);
				this.player1Tr.Find("CharacterSelectQuestBig").localPosition = new Vector2(1000f, 280f);
				this.player1Tr.Find("CharacterSelectDescription").Find("Text").localPosition = new Vector2(-374f, 16f);
				this.player1Tr.Find("CharacterSelectQuestBig").Find("Text").localPosition = new Vector2(-374f, -467f);
			}
			this.instructionText[0].transform.localPosition = new Vector2(-112f, this.instructionText[0].transform.localPosition.y);
			this.player1Tr.Find("CharacterSelectBigSlot").localPosition = new Vector2(-110.6f, this.player1Tr.Find("CharacterSelectBigSlot").localPosition.y);
			this.player1Tr.Find("CharacterSelectSelectables").localPosition = new Vector2(110.6f, this.player1Tr.Find("CharacterSelectSelectables").localPosition.y);
			this.player1Tr.Find("AcceptButton").localPosition = new Vector2(-110.6f, this.player1Tr.Find("AcceptButton").localPosition.y);
		}
		else if (this.gc.coopMode)
		{
			Vector3 vector = this.player2Tr.Find("CharacterSelectStats").transform.localPosition;
			this.player2Tr.Find("CharacterSelectStats").transform.localPosition = new Vector3(-vector.x + 747f, vector.y, vector.z);
			vector = this.player2Tr.Find("CharacterSelectDescription").transform.localPosition;
			this.player2Tr.Find("CharacterSelectDescription").transform.localPosition = new Vector3(-vector.x + 748f, vector.y, vector.z);
			vector = this.player2Tr.Find("CharacterSelectBigSlot").transform.localPosition;
			this.player2Tr.Find("CharacterSelectBigSlot").transform.localPosition = new Vector3(-vector.x, vector.y, vector.z);
			vector = this.player2Tr.Find("CharacterSelectQuestBig").transform.localPosition;
			this.player2Tr.Find("CharacterSelectQuestBig").transform.localPosition = new Vector3(-vector.x + 748f, vector.y, vector.z);
			vector = this.player2Tr.Find("CharacterSelectUnlockInfo").transform.localPosition;
			this.player2Tr.Find("CharacterSelectUnlockInfo").transform.localPosition = new Vector3(-vector.x + 792f, vector.y, vector.z);
			vector = this.player2Tr.Find("CharacterSelectSelectables").transform.localPosition;
			this.player2Tr.Find("CharacterSelectSelectables").transform.localPosition = new Vector3(-vector.x, vector.y, vector.z);
			vector = this.player2Tr.Find("AcceptButton").transform.localPosition;
			this.player2Tr.Find("AcceptButton").transform.localPosition = new Vector3(-vector.x, vector.y, vector.z);
			vector = this.player2Tr.Find("InstructionText").transform.localPosition;
			this.player2Tr.Find("InstructionText").transform.localPosition = new Vector3(-vector.x - 38f, vector.y, vector.z);
			this.instructionText[0].transform.localPosition = new Vector2(-315f, this.instructionText[0].transform.localPosition.y);
			this.instructionText[1].transform.Find("Image").GetComponent<Image>().color = new Color32(0, 36, 9, 192);
			this.instructionText[1].transform.Find("PanelEdges").GetComponent<Image>().color = new Color32(0, 189, 9, byte.MaxValue);
			this.bigSlot[1].transform.Find("Image").GetComponent<Image>().color = new Color32(0, 36, 9, 192);
			this.bigSlot[1].transform.Find("PanelEdges").GetComponent<Image>().color = new Color32(0, 189, 9, byte.MaxValue);
			this.selectableSkinColor[1].GetComponent<Outline>().effectColor = new Color32(0, 189, 9, byte.MaxValue);
			this.selectableHairColor[1].GetComponent<Outline>().effectColor = new Color32(0, 189, 9, byte.MaxValue);
			this.selectableHairType[1].GetComponent<Outline>().effectColor = new Color32(0, 189, 9, byte.MaxValue);
			this.selectableFacialHairType[1].GetComponent<Outline>().effectColor = new Color32(0, 189, 9, byte.MaxValue);
			this.selectableHairType[1].transform.parent.transform.Find("ButtonEdges").GetComponent<Image>().color = new Color32(0, 189, 9, byte.MaxValue);
			this.selectableHairColor[1].transform.parent.transform.Find("ButtonEdges").GetComponent<Image>().color = new Color32(0, 189, 9, byte.MaxValue);
			this.selectableFacialHairType[1].transform.parent.transform.Find("ButtonEdges").GetComponent<Image>().color = new Color32(0, 189, 9, byte.MaxValue);
			this.selectableSkinColor[1].transform.parent.transform.Find("ButtonEdges").GetComponent<Image>().color = new Color32(0, 189, 9, byte.MaxValue);
		}
		else if (this.gc.fourPlayerMode)
		{
			base.transform.Find("TitleText").gameObject.SetActive(false);
			Transform transform = base.transform.Find("CharacterBoxes").transform;
			transform.transform.localPosition = new Vector2(transform.transform.localPosition.x, 104f);
			Vector3 vector2 = this.player1Tr.Find("CharacterSelectStats").transform.localPosition;
			this.player1Tr.Find("CharacterSelectStats").transform.localPosition = new Vector3(vector2.x, 24f, vector2.z);
			this.player1Tr.Find("CharacterSelectDescription").gameObject.SetActive(false);
			vector2 = this.player1Tr.Find("CharacterSelectBigSlot").transform.localPosition;
			this.player1Tr.Find("CharacterSelectBigSlot").transform.localPosition = new Vector3(vector2.x, 350f, vector2.z);
			this.player1Tr.Find("CharacterSelectQuestBig").gameObject.SetActive(false);
			this.player1Tr.Find("CharacterSelectUnlockInfo").gameObject.SetActive(false);
			vector2 = this.player1Tr.Find("CharacterSelectSelectables").transform.localPosition;
			this.player1Tr.Find("CharacterSelectSelectables").transform.localPosition = new Vector3(vector2.x, 386f, vector2.z);
			vector2 = this.player1Tr.Find("AcceptButton").transform.localPosition;
			this.player1Tr.Find("AcceptButton").transform.localPosition = new Vector3(vector2.x, 173f, vector2.z);
			this.player1Tr.Find("InstructionText").gameObject.SetActive(false);
			this.player1Tr.Find("CharacterSelectStats").transform.Find("Image").GetComponent<Image>().color = new Color32(0, 20, 53, 192);
			this.player1Tr.Find("CharacterSelectStats").transform.Find("PanelEdges").GetComponent<Image>().color = new Color32(0, 181, byte.MaxValue, byte.MaxValue);
			vector2 = this.player2Tr.Find("CharacterSelectStats").transform.localPosition;
			this.player2Tr.Find("CharacterSelectStats").transform.localPosition = new Vector3(-vector2.x + 747f, 24f, vector2.z);
			this.player2Tr.Find("CharacterSelectDescription").gameObject.SetActive(false);
			vector2 = this.player2Tr.Find("CharacterSelectBigSlot").transform.localPosition;
			this.player2Tr.Find("CharacterSelectBigSlot").transform.localPosition = new Vector3(-vector2.x, 350f, vector2.z);
			this.player2Tr.Find("CharacterSelectQuestBig").gameObject.SetActive(false);
			this.player2Tr.Find("CharacterSelectUnlockInfo").gameObject.SetActive(false);
			vector2 = this.player2Tr.Find("CharacterSelectSelectables").transform.localPosition;
			this.player2Tr.Find("CharacterSelectSelectables").transform.localPosition = new Vector3(-vector2.x, 386f, vector2.z);
			vector2 = this.player2Tr.Find("AcceptButton").transform.localPosition;
			this.player2Tr.Find("AcceptButton").transform.localPosition = new Vector3(-vector2.x, vector2.y, vector2.z);
			this.player2Tr.Find("InstructionText").gameObject.SetActive(false);
			this.bigSlot[1].transform.Find("Image").GetComponent<Image>().color = new Color32(0, 36, 9, 192);
			this.bigSlot[1].transform.Find("PanelEdges").GetComponent<Image>().color = new Color32(0, 189, 9, byte.MaxValue);
			this.player2Tr.Find("CharacterSelectStats").transform.Find("Image").GetComponent<Image>().color = new Color32(0, 36, 9, 192);
			this.player2Tr.Find("CharacterSelectStats").transform.Find("PanelEdges").GetComponent<Image>().color = new Color32(0, 189, 9, byte.MaxValue);
			this.selectableSkinColor[1].GetComponent<Outline>().effectColor = new Color32(0, 189, 9, byte.MaxValue);
			this.selectableHairColor[1].GetComponent<Outline>().effectColor = new Color32(0, 189, 9, byte.MaxValue);
			this.selectableHairType[1].GetComponent<Outline>().effectColor = new Color32(0, 189, 9, byte.MaxValue);
			this.selectableFacialHairType[1].GetComponent<Outline>().effectColor = new Color32(0, 189, 9, byte.MaxValue);
			this.selectableHairType[1].transform.parent.transform.Find("ButtonEdges").GetComponent<Image>().color = new Color32(0, 189, 9, byte.MaxValue);
			this.selectableHairColor[1].transform.parent.transform.Find("ButtonEdges").GetComponent<Image>().color = new Color32(0, 189, 9, byte.MaxValue);
			this.selectableFacialHairType[1].transform.parent.transform.Find("ButtonEdges").GetComponent<Image>().color = new Color32(0, 189, 9, byte.MaxValue);
			this.selectableSkinColor[1].transform.parent.transform.Find("ButtonEdges").GetComponent<Image>().color = new Color32(0, 189, 9, byte.MaxValue);
			vector2 = this.player3Tr.Find("CharacterSelectStats").transform.localPosition;
			this.player3Tr.Find("CharacterSelectStats").transform.localPosition = new Vector3(vector2.x - 263f, 24f, vector2.z);
			this.player3Tr.Find("CharacterSelectDescription").gameObject.SetActive(false);
			vector2 = this.player3Tr.Find("CharacterSelectBigSlot").transform.localPosition;
			this.player3Tr.Find("CharacterSelectBigSlot").transform.localPosition = new Vector3(vector2.x, -436f, vector2.z);
			this.player3Tr.Find("CharacterSelectQuestBig").gameObject.SetActive(false);
			this.player3Tr.Find("CharacterSelectUnlockInfo").gameObject.SetActive(false);
			vector2 = this.player3Tr.Find("CharacterSelectSelectables").transform.localPosition;
			this.player3Tr.Find("CharacterSelectSelectables").transform.localPosition = new Vector3(vector2.x, -400f, vector2.z);
			vector2 = this.player3Tr.Find("AcceptButton").transform.localPosition;
			this.player3Tr.Find("AcceptButton").transform.localPosition = new Vector3(-vector2.x, vector2.y, vector2.z);
			this.player3Tr.Find("InstructionText").gameObject.SetActive(false);
			this.bigSlot[2].transform.Find("Image").GetComponent<Image>().color = new Color32(53, 0, 29, 192);
			this.bigSlot[2].transform.Find("PanelEdges").GetComponent<Image>().color = new Color32(byte.MaxValue, 0, 111, byte.MaxValue);
			this.player3Tr.Find("CharacterSelectStats").transform.Find("Image").GetComponent<Image>().color = new Color32(53, 0, 29, 192);
			this.player3Tr.Find("CharacterSelectStats").transform.Find("PanelEdges").GetComponent<Image>().color = new Color32(byte.MaxValue, 0, 111, byte.MaxValue);
			this.selectableSkinColor[2].GetComponent<Outline>().effectColor = new Color32(byte.MaxValue, 0, 111, byte.MaxValue);
			this.selectableHairColor[2].GetComponent<Outline>().effectColor = new Color32(byte.MaxValue, 0, 111, byte.MaxValue);
			this.selectableHairType[2].GetComponent<Outline>().effectColor = new Color32(byte.MaxValue, 0, 111, byte.MaxValue);
			this.selectableFacialHairType[2].GetComponent<Outline>().effectColor = new Color32(byte.MaxValue, 0, 111, byte.MaxValue);
			this.selectableHairType[2].transform.parent.transform.Find("ButtonEdges").GetComponent<Image>().color = new Color32(byte.MaxValue, 0, 111, byte.MaxValue);
			this.selectableHairColor[2].transform.parent.transform.Find("ButtonEdges").GetComponent<Image>().color = new Color32(byte.MaxValue, 0, 111, byte.MaxValue);
			this.selectableFacialHairType[2].transform.parent.transform.Find("ButtonEdges").GetComponent<Image>().color = new Color32(byte.MaxValue, 0, 111, byte.MaxValue);
			this.selectableSkinColor[2].transform.parent.transform.Find("ButtonEdges").GetComponent<Image>().color = new Color32(byte.MaxValue, 0, 111, byte.MaxValue);
			if (!this.gc.sessionDataBig.threePlayer)
			{
				vector2 = this.player4Tr.Find("CharacterSelectStats").transform.localPosition;
				this.player4Tr.Find("CharacterSelectStats").transform.localPosition = new Vector3(-vector2.x + 1010f, 24f, vector2.z);
				this.player4Tr.Find("CharacterSelectDescription").gameObject.SetActive(false);
				vector2 = this.player4Tr.Find("CharacterSelectBigSlot").transform.localPosition;
				this.player4Tr.Find("CharacterSelectBigSlot").transform.localPosition = new Vector3(-vector2.x, -436f, vector2.z);
				this.player4Tr.Find("CharacterSelectQuestBig").gameObject.SetActive(false);
				this.player4Tr.Find("CharacterSelectUnlockInfo").gameObject.SetActive(false);
				vector2 = this.player4Tr.Find("CharacterSelectSelectables").transform.localPosition;
				this.player4Tr.Find("CharacterSelectSelectables").transform.localPosition = new Vector3(-vector2.x, -400f, vector2.z);
				vector2 = this.player4Tr.Find("AcceptButton").transform.localPosition;
				this.player4Tr.Find("AcceptButton").transform.localPosition = new Vector3(-vector2.x, vector2.y, vector2.z);
				this.player4Tr.Find("InstructionText").gameObject.SetActive(false);
				this.bigSlot[3].transform.Find("Image").GetComponent<Image>().color = new Color32(53, 38, 0, 192);
				this.bigSlot[3].transform.Find("PanelEdges").GetComponent<Image>().color = new Color32(byte.MaxValue, 195, 0, byte.MaxValue);
				this.player4Tr.Find("CharacterSelectStats").transform.Find("Image").GetComponent<Image>().color = new Color32(53, 38, 0, 192);
				this.player4Tr.Find("CharacterSelectStats").transform.Find("PanelEdges").GetComponent<Image>().color = new Color32(byte.MaxValue, 195, 0, byte.MaxValue);
				this.selectableSkinColor[3].GetComponent<Outline>().effectColor = new Color32(byte.MaxValue, 195, 0, byte.MaxValue);
				this.selectableHairColor[3].GetComponent<Outline>().effectColor = new Color32(byte.MaxValue, 195, 0, byte.MaxValue);
				this.selectableHairType[3].GetComponent<Outline>().effectColor = new Color32(byte.MaxValue, 195, 0, byte.MaxValue);
				this.selectableFacialHairType[3].GetComponent<Outline>().effectColor = new Color32(byte.MaxValue, 195, 0, byte.MaxValue);
				this.selectableHairType[3].transform.parent.transform.Find("ButtonEdges").GetComponent<Image>().color = new Color32(byte.MaxValue, 195, 0, byte.MaxValue);
				this.selectableHairColor[3].transform.parent.transform.Find("ButtonEdges").GetComponent<Image>().color = new Color32(byte.MaxValue, 195, 0, byte.MaxValue);
				this.selectableFacialHairType[3].transform.parent.transform.Find("ButtonEdges").GetComponent<Image>().color = new Color32(byte.MaxValue, 195, 0, byte.MaxValue);
				this.selectableSkinColor[3].transform.parent.transform.Find("ButtonEdges").GetComponent<Image>().color = new Color32(byte.MaxValue, 195, 0, byte.MaxValue);
			}
		}
		this.acceptBox1 = base.transform.Find("AcceptBox1").gameObject;
		this.acceptBox2 = base.transform.Find("AcceptBox2").gameObject;
		this.acceptBox3 = base.transform.Find("AcceptBox3").gameObject;
		this.acceptBox4 = base.transform.Find("AcceptBox4").gameObject;
		base.transform.Find("TitleText").GetComponent<Text>().text = this.gc.nameDB.GetName("CharacterSelectTitle", "Interface");
		this.selectableHairType[0].transform.parent.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("HairType", "Interface");
		this.selectableHairColor[0].transform.parent.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("HairColor", "Interface");
		this.selectableFacialHairType[0].transform.parent.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("FacialHairType", "Interface");
		this.selectableSkinColor[0].transform.parent.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("SkinColor", "Interface");
		this.selectableHairType[1].transform.parent.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("HairType", "Interface");
		this.selectableHairColor[1].transform.parent.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("HairColor", "Interface");
		this.selectableFacialHairType[1].transform.parent.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("FacialHairType", "Interface");
		this.selectableSkinColor[1].transform.parent.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("SkinColor", "Interface");
		this.selectableHairType[2].transform.parent.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("HairType", "Interface");
		this.selectableHairColor[2].transform.parent.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("HairColor", "Interface");
		this.selectableFacialHairType[2].transform.parent.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("FacialHairType", "Interface");
		this.selectableSkinColor[2].transform.parent.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("SkinColor", "Interface");
		this.selectableHairType[3].transform.parent.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("HairType", "Interface");
		this.selectableHairColor[3].transform.parent.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("HairColor", "Interface");
		this.selectableFacialHairType[3].transform.parent.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("FacialHairType", "Interface");
		this.selectableSkinColor[3].transform.parent.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("SkinColor", "Interface");
		this.slotAgent = new GameObject[52];
		this.unlocked = new bool[52];
		this.setSlotAgent = new bool[52];
		this.skinColor = new string[4, 52];
		this.hairColor = new string[4, 52];
		this.facialHairColor = new string[4, 52];
		this.skinColor32 = new Color32[4, 52];
		this.hairColor32 = new Color32[4, 52];
		this.facialHairColor32 = new Color32[4, 52];
		this.hairType = new string[4, 52];
		this.facialHairType = new string[4, 52];
		this.armorBehindHair = new bool[52];
		this.cantShowHair = new bool[52];
		this.slotAgentAnimator[0] = this.bigSlot[0].Find("SlotAgent").GetComponent<Animator>();
		this.slotAgentAnimator[1] = this.bigSlot[1].Find("SlotAgent").GetComponent<Animator>();
		this.slotAgentAnimator[2] = this.bigSlot[2].Find("SlotAgent").GetComponent<Animator>();
		this.slotAgentAnimator[3] = this.bigSlot[3].Find("SlotAgent").GetComponent<Animator>();
		if (this.gc.sessionDataBig.CShairType[0, 0] != null && this.gc.sessionDataBig.CShairType[0, 0] != "")
		{
			this.hairType = this.gc.sessionDataBig.CShairType;
			this.hairColor = this.gc.sessionDataBig.CShairColor;
			this.facialHairColor = this.gc.sessionDataBig.CSfacialHairColor;
			this.facialHairType = this.gc.sessionDataBig.CSfacialHairType;
			this.skinColor = this.gc.sessionDataBig.CSskinColor;
			this.hairColor32 = this.gc.sessionDataBig.CShairColor32;
			this.facialHairColor32 = this.gc.sessionDataBig.CSfacialHairColor32;
			this.skinColor32 = this.gc.sessionDataBig.CSskinColor32;
			this.armorBehindHair = this.gc.sessionDataBig.CSarmorBehindHair;
			this.cantShowHair = this.gc.sessionDataBig.CScantShowHair;
		}
		this.skinColors.Add("SuperPaleSkin");
		this.skinColors.Add("PaleSkin");
		this.skinColors.Add("WhiteSkin");
		this.skinColors.Add("PinkSkin");
		this.skinColors.Add("GoldSkin");
		this.skinColors.Add("MixedSkin");
		this.skinColors.Add("LightBlackSkin");
		this.skinColors.Add("BlackSkin");
		this.skinColorsZombie.Add("ZombieSkin1");
		this.skinColorsZombie.Add("ZombieSkin2");
		this.hairTypes.Add("Afro");
		this.hairTypes.Add("Bald");
		this.hairTypes.Add("Balding");
		this.hairTypes.Add("BangsLong");
		this.hairTypes.Add("BangsMedium");
		this.hairTypes.Add("Curtains");
		this.hairTypes.Add("Cutoff");
		this.hairTypes.Add("FlatLong");
		this.hairTypes.Add("Leia");
		this.hairTypes.Add("HoboBeard");
		this.hairTypes.Add("MessyLong");
		this.hairTypes.Add("Military");
		this.hairTypes.Add("Mohawk");
		this.hairTypes.Add("Normal");
		this.hairTypes.Add("NormalHigh");
		this.hairTypes.Add("Pompadour");
		this.hairTypes.Add("Ponytail");
		this.hairTypes.Add("PuffyLong");
		this.hairTypes.Add("PuffyShort");
		this.hairTypes.Add("Sidewinder");
		this.hairTypes.Add("Spiky");
		this.hairTypes.Add("SpikyShort");
		this.hairTypes.Add("Suave");
		this.hairTypes.Add("Wave");
		this.facialHairTypes.Add("None");
		this.facialHairTypes.Add("Mustache");
		this.facialHairTypes.Add("MustacheCircus");
		this.facialHairTypes.Add("MustacheRedneck");
		this.facialHairTypes.Add("Beard");
		this.hairColors.Add("Brown");
		this.hairColors.Add("Black");
		this.hairColors.Add("Blonde");
		this.hairColors.Add("Orange");
		this.hairColors.Add("Grey");
		this.hairColors.Add("Red");
		this.hairColors.Add("Green");
		this.hairColors.Add("Purple");
		this.hairColors.Add("Pink");
		this.hairColors.Add("Blue");
		base.StartCoroutine(this.SetInstructionTextWhenPossible());
	}

	public void SetupSlotAgent(int n, string mySlotAgentType, Agent curPlayer)
	{
		if (this.gc.sessionDataBig.CShairType[0, 0] != null && this.gc.sessionDataBig.CShairType[0, 0] != "" && !this.setSlotAgent[n] && n != 48 && !this.resettingSlotAgent)
		{
			this.setSlotAgent[n] = true;
			this.dummyAgent.agentHitboxScript.canHaveFacialHair = false;
			this.dummyAgent.inventory.DestroyAllItems();
			this.dummyAgent.inventory.startingHeadPiece = "";
			this.dummyAgent.inventory.equippedSpecialAbility = null;
			this.dummyAgent.inventory.defaultArmorHead = null;
			this.dummyAgent.inventory.equippedArmor = null;
			this.dummyAgent.inventory.equippedArmorHead = null;
			this.dummyAgent.customCharacterData = null;
			this.dummyAgent.hasSpecialAbilityArm2 = false;
			this.dummyAgent.zombified = false;
			this.dummyAgent.statusEffects.TraitList.Clear();
			if (n >= 32 && n < 48)
			{
				this.dummyAgent.agentName = "Custom";
				this.dummyAgent.bigQuest = "";
				this.dummyAgent.customCharacterData = this.gc.sessionDataBig.customCharacterSlotsDetails[n - 32];
				this.dummyAgent.agentHitboxScript.GetColorFromString(this.dummyAgent.customCharacterData.bodyColorName, "Body");
				this.dummyAgent.agentHitboxScript.GetColorFromString(this.dummyAgent.customCharacterData.hairColorName, "Hair");
				this.dummyAgent.agentHitboxScript.GetColorFromString(this.dummyAgent.customCharacterData.skinColorName, "Skin");
				this.dummyAgent.agentHitboxScript.GetColorFromString(this.dummyAgent.customCharacterData.legsColorName, "Legs");
				this.dummyAgent.agentHitboxScript.GetColorFromString(this.dummyAgent.customCharacterData.eyesColorName, "Eyes");
				this.dummyAgent.agentHitboxScript.facialHairColor = this.dummyAgent.agentHitboxScript.facialHairColor;
				this.dummyAgent.agentHitboxScript.hairType = this.dummyAgent.customCharacterData.hairType;
				this.dummyAgent.agentHitboxScript.facialHairType = this.dummyAgent.customCharacterData.facialHair;
				if (this.dummyAgent.customCharacterData.startingHeadPiece != "" && this.dummyAgent.customCharacterData.startingHeadPiece != null)
				{
					this.dummyAgent.agentInvDatabase.AddStartingHeadPiece(this.dummyAgent.customCharacterData.startingHeadPiece);
				}
			}
			else
			{
				this.dummyAgent.agentName = mySlotAgentType;
			}
			this.dummyAgent.SetupAgentStats("");
			this.slotAgent[n].gameObject.SetActive(true);
			if (mySlotAgentType == "Cop2")
			{
				mySlotAgentType = "Cop";
			}
			if (mySlotAgentType == "Cop" && this.gc.challenges.Contains("SuperSpecialCharacters") && this.gc.unlocks.isBigQuestCompleted(mySlotAgentType))
			{
				mySlotAgentType = "Cop2";
			}
			if (mySlotAgentType == "Guard2")
			{
				mySlotAgentType = "Guard";
			}
			if (mySlotAgentType == "Guard" && this.gc.challenges.Contains("SuperSpecialCharacters") && this.gc.unlocks.isBigQuestCompleted(mySlotAgentType))
			{
				mySlotAgentType = "Guard2";
			}
			if (mySlotAgentType == "UpperCruster")
			{
				mySlotAgentType = "Hobo";
			}
			if (mySlotAgentType == "Hobo" && this.gc.challenges.Contains("SuperSpecialCharacters") && this.gc.unlocks.isBigQuestCompleted(mySlotAgentType))
			{
				mySlotAgentType = "UpperCruster";
			}
			this.slotAgent[n].transform.parent.GetComponent<InvSlot>().characterSelectType = mySlotAgentType;
			if (this.dummyAgent.agentName == "Custom")
			{
				Vector2 vector;
				if (this.dummyAgent.customCharacterData.bodyType.Contains("G_"))
				{
					this.slotAgent[n].transform.Find("Body").GetComponent<Image>().sprite = this.gr.bodyGDic[this.dummyAgent.customCharacterData.bodyType + "S"];
					vector = new Vector2(this.gr.bodyGDic[this.dummyAgent.customCharacterData.bodyType + "S"].bounds.size.x * 100f, this.gr.bodyGDic[this.dummyAgent.customCharacterData.bodyType + "S"].bounds.size.y * 100f);
				}
				else
				{
					this.slotAgent[n].transform.Find("Body").GetComponent<Image>().sprite = this.gr.bodyDic[this.dummyAgent.customCharacterData.bodyType + "S"];
					vector = new Vector2(this.gr.bodyDic[this.dummyAgent.customCharacterData.bodyType + "S"].bounds.size.x * 100f, this.gr.bodyDic[this.dummyAgent.customCharacterData.bodyType + "S"].bounds.size.y * 100f);
				}
				this.slotAgent[n].transform.transform.Find("Body").GetComponent<RectTransform>().sizeDelta = vector;
			}
			else
			{
				this.slotAgent[n].transform.Find("Body").GetComponent<Image>().sprite = this.gr.bodyDic[this.dummyAgent.agentName + "S"];
				Vector2 vector = new Vector2(this.gr.bodyDic[this.dummyAgent.agentName + "S"].bounds.size.x * 100f, this.gr.bodyDic[this.dummyAgent.agentName + "S"].bounds.size.y * 100f);
				this.slotAgent[n].transform.transform.Find("Body").GetComponent<RectTransform>().sizeDelta = vector;
			}
			if (this.dummyAgent.agentName == "Custom")
			{
				this.slotAgent[n].transform.Find("Body").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.bodyColor;
			}
			else if (mySlotAgentType == "Wrestler" || mySlotAgentType == "ShapeShifter")
			{
				this.slotAgent[n].transform.Find("Body").GetComponent<Image>().color = this.skinColor32[curPlayer.isPlayer - 1, n];
			}
			else
			{
				this.slotAgent[n].transform.Find("Body").GetComponent<Image>().color = Color.white;
			}
			if (this.dummyAgent.agentName == "Custom")
			{
				this.slotAgent[n].transform.Find("Head").transform.Find("Head").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.skinColor;
			}
			else
			{
				this.slotAgent[n].transform.Find("Head").transform.Find("Head").GetComponent<Image>().color = this.skinColor32[curPlayer.isPlayer - 1, n];
			}
			string text = "";
			if (this.dummyAgent.agentName == "Custom")
			{
				text = this.dummyAgent.agentHitboxScript.hairType;
			}
			else
			{
				text = this.hairType[curPlayer.isPlayer - 1, n];
			}
			if (this.dummyAgent.agentName == "Slavemaster")
			{
				this.slotAgent[n].transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.hairDic["SlavemasterMaskSpecialS"];
			}
			else
			{
				this.slotAgent[n].transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.hairDic[text + "S"];
			}
			bool flag = false;
			bool flag2 = false;
			foreach (RandomElement randomElement in this.gc.rnd.randomListTableStatic["NotHairStyles"].elementList)
			{
				if (randomElement.rName == this.hairType[curPlayer.isPlayer - 1, n])
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("Hair").GetComponent<Image>().color = AgentHitbox.white;
					if (this.dummyAgent.agentName != "Custom")
					{
						flag = true;
					}
					if (randomElement.rName != "Hoodie" && randomElement.rName != "AssassinMask" && randomElement.rName != "SlavemasterMask")
					{
						flag2 = true;
						break;
					}
					break;
				}
			}
			if (!flag)
			{
				if (this.dummyAgent.agentName == "Custom")
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("Hair").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.hairColor;
				}
				else
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("Hair").GetComponent<Image>().color = this.hairColor32[curPlayer.isPlayer - 1, n];
				}
			}
			if (flag2)
			{
				this.slotAgent[n].transform.Find("Head").transform.Find("Head").gameObject.SetActive(false);
				this.slotAgent[n].transform.Find("Head").transform.Find("Eyes").gameObject.SetActive(false);
			}
			else
			{
				this.slotAgent[n].transform.Find("Head").transform.Find("Head").gameObject.SetActive(true);
				this.slotAgent[n].transform.Find("Head").transform.Find("Eyes").gameObject.SetActive(true);
			}
			Vector2 vector2 = new Vector2(this.gr.hairDic[text + "S"].bounds.size.x * 100f, this.gr.hairDic[text + "S"].bounds.size.y * 100f);
			this.slotAgent[n].transform.Find("Head").transform.Find("Hair").GetComponent<RectTransform>().sizeDelta = vector2;
			if (this.dummyAgent.agentName == "Custom")
			{
				if (this.dummyAgent.agentHitboxScript.facialHairType == "None")
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("FacialHair").gameObject.SetActive(false);
				}
				else
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("FacialHair").gameObject.SetActive(true);
				}
			}
			else if (this.facialHairType[curPlayer.isPlayer - 1, n] == "None")
			{
				this.slotAgent[n].transform.Find("Head").transform.Find("FacialHair").gameObject.SetActive(false);
			}
			else
			{
				this.slotAgent[n].transform.Find("Head").transform.Find("FacialHair").gameObject.SetActive(true);
			}
			if (this.dummyAgent.agentName == "Custom")
			{
				this.slotAgent[n].transform.Find("Head").transform.Find("FacialHair").GetComponent<Image>().sprite = this.gr.facialHairDic[this.dummyAgent.agentHitboxScript.facialHairType + "S"];
				this.slotAgent[n].transform.Find("Head").transform.Find("FacialHair").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.hairColor;
			}
			else
			{
				this.slotAgent[n].transform.Find("Head").transform.Find("FacialHair").GetComponent<Image>().sprite = this.gr.facialHairDic[this.facialHairType[curPlayer.isPlayer - 1, n] + "S"];
				this.slotAgent[n].transform.Find("Head").transform.Find("FacialHair").GetComponent<Image>().color = this.facialHairColor32[curPlayer.isPlayer - 1, n];
			}
			if (this.dummyAgent.agentName == "Custom")
			{
				this.slotAgent[n].transform.Find("Arms").transform.Find("Arm1").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.skinColor;
				if (this.dummyAgent.hasSpecialAbilityArm2)
				{
					string invItemName = this.dummyAgent.inventory.equippedSpecialAbility.invItemName;
					this.slotAgent[n].transform.Find("Arms").transform.Find("Arm2").GetComponent<Image>().color = Color.white;
					if (invItemName == "WaterCannon" || invItemName == "LaserGun")
					{
						this.slotAgent[n].transform.Find("Arms").transform.Find("Arm2").GetComponent<RectTransform>().sizeDelta = new Vector2(64f, 64f);
					}
					else
					{
						this.slotAgent[n].transform.Find("Arms").transform.Find("Arm2").GetComponent<RectTransform>().sizeDelta = new Vector2(16f, 16f);
					}
					this.slotAgent[n].transform.Find("Arms").transform.Find("Arm2").GetComponent<Image>().sprite = this.gr.itemDic[invItemName + "Melee"];
				}
				else
				{
					this.slotAgent[n].transform.Find("Arms").transform.Find("Arm2").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.skinColor;
					this.slotAgent[n].transform.Find("Arms").transform.Find("Arm2").GetComponent<RectTransform>().sizeDelta = new Vector2(16f, 16f);
					this.slotAgent[n].transform.Find("Arms").transform.Find("Arm2").GetComponent<Image>().sprite = this.gr.itemDic["Arm"];
				}
			}
			else
			{
				this.slotAgent[n].transform.Find("Arms").transform.Find("Arm1").GetComponent<Image>().color = this.skinColor32[curPlayer.isPlayer - 1, n];
				if (this.dummyAgent.hasSpecialAbilityArm2)
				{
					string invItemName2 = this.dummyAgent.inventory.equippedSpecialAbility.invItemName;
					this.slotAgent[n].transform.Find("Arms").transform.Find("Arm2").GetComponent<Image>().color = Color.white;
					if (invItemName2 == "WaterCannon" || invItemName2 == "LaserGun")
					{
						this.slotAgent[n].transform.Find("Arms").transform.Find("Arm2").GetComponent<RectTransform>().sizeDelta = new Vector2(64f, 64f);
					}
					else
					{
						this.slotAgent[n].transform.Find("Arms").transform.Find("Arm2").GetComponent<RectTransform>().sizeDelta = new Vector2(16f, 16f);
					}
					this.slotAgent[n].transform.Find("Arms").transform.Find("Arm2").GetComponent<Image>().sprite = this.gr.itemDic[invItemName2 + "Melee"];
				}
				else
				{
					this.slotAgent[n].transform.Find("Arms").transform.Find("Arm2").GetComponent<Image>().color = this.skinColor32[curPlayer.isPlayer - 1, n];
					this.slotAgent[n].transform.Find("Arms").transform.Find("Arm2").GetComponent<RectTransform>().sizeDelta = new Vector2(16f, 16f);
					this.slotAgent[n].transform.Find("Arms").transform.Find("Arm2").GetComponent<Image>().sprite = this.gr.itemDic["Arm"];
				}
			}
			if (mySlotAgentType == "ShapeShifter")
			{
				this.slotAgent[n].transform.Find("Legs").transform.Find("Leg1").GetComponent<Image>().color = this.skinColor32[curPlayer.isPlayer - 1, n];
				this.slotAgent[n].transform.Find("Legs").transform.Find("Leg2").GetComponent<Image>().color = this.skinColor32[curPlayer.isPlayer - 1, n];
			}
			else
			{
				this.slotAgent[n].transform.Find("Legs").transform.Find("Leg1").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.legsColor;
				this.slotAgent[n].transform.Find("Legs").transform.Find("Leg2").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.legsColor;
			}
			if (this.dummyAgent.statusEffects.hasTrait("RollerSkates"))
			{
				this.slotAgent[n].transform.Find("Legs").transform.Find("Leg1").transform.Find("Footwear1").gameObject.SetActive(true);
				this.slotAgent[n].transform.Find("Legs").transform.Find("Leg2").transform.Find("Footwear2").gameObject.SetActive(true);
				this.slotAgent[n].transform.Find("Legs").transform.Find("Leg1").transform.Find("Footwear1").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.footwearColor;
				this.slotAgent[n].transform.Find("Legs").transform.Find("Leg2").transform.Find("Footwear2").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.footwearColor;
			}
			else
			{
				this.slotAgent[n].transform.Find("Legs").transform.Find("Leg1").transform.Find("Footwear1").gameObject.SetActive(false);
				this.slotAgent[n].transform.Find("Legs").transform.Find("Leg2").transform.Find("Footwear2").gameObject.SetActive(false);
			}
			if (mySlotAgentType == "ShapeShifter")
			{
				this.slotAgent[n].transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().color = Color.red;
			}
			else if (mySlotAgentType == "Zombie")
			{
				this.slotAgent[n].transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().color = Color.yellow;
			}
			else
			{
				this.slotAgent[n].transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.eyesColor;
			}
			string text2 = "Eyes";
			if (this.dummyAgent.agentName == "Custom")
			{
				text2 = this.dummyAgent.customCharacterData.eyesType;
				if (text2 == "" || text2 == null)
				{
					text2 = "Eyes";
				}
			}
			else if (this.dummyAgent.agentName == "Cannibal")
			{
				text2 = "EyesCannibal";
			}
			else if (this.dummyAgent.agentName == "Zombie")
			{
				text2 = "EyesZombie";
			}
			if (text2 == "EyesCannibal")
			{
				this.slotAgent[n].transform.Find("Head").transform.Find("Head").GetComponent<Image>().sprite = this.gr.headDic["HeadCannibal"];
				this.slotAgent[n].transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().sprite = this.gr.eyesDic["EyesCannibalS"];
			}
			else if (text2 == "EyesZombie")
			{
				this.slotAgent[n].transform.Find("Head").transform.Find("Head").GetComponent<Image>().sprite = this.gr.headDic["Head"];
				this.slotAgent[n].transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().sprite = this.gr.eyesDic["EyesZombieS"];
			}
			else
			{
				this.slotAgent[n].transform.Find("Head").transform.Find("Head").GetComponent<Image>().sprite = this.gr.headDic["Head"];
				this.slotAgent[n].transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().sprite = this.gr.eyesDic[text2 + "S"];
			}
			bool flag3 = false;
			using (List<RandomElement>.Enumerator enumerator = this.dummyAgent.agentHitboxScript.agent.gc.scriptObject.GetComponent<RandomSelection>().randomListTableStatic["CantShowUnderHeadPiece"].elementList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.rName == text)
					{
						flag3 = true;
						break;
					}
				}
			}
			this.slotAgent[n].transform.Find("Head").transform.Find("HeadPiece").gameObject.SetActive(false);
			if (this.dummyAgent.inventory.equippedArmorHead == null && this.dummyAgent.inventory.defaultArmorHead != null)
			{
				this.slotAgent[n].transform.Find("Head").transform.Find("HeadPiece").gameObject.SetActive(true);
				this.slotAgent[n].transform.Find("Head").transform.Find("HeadPiece").GetComponent<Image>().sprite = this.gr.headPiecesDic[this.dummyAgent.inventory.defaultArmorHead.invItemName + "S"];
			}
			if (this.armorBehindHair[n] && !flag2)
			{
				this.slotAgent[n].transform.Find("Head").transform.Find("Head").transform.SetParent(this.slotAgent[n].transform.Find("Body").transform);
				this.slotAgent[n].transform.Find("Body").transform.Find("Head").transform.SetParent(this.slotAgent[n].transform.Find("Head").transform);
				this.slotAgent[n].transform.Find("Head").transform.Find("Eyes").transform.SetParent(this.slotAgent[n].transform.Find("Body").transform);
				this.slotAgent[n].transform.Find("Body").transform.Find("Eyes").transform.SetParent(this.slotAgent[n].transform.Find("Head").transform);
				this.slotAgent[n].transform.Find("Head").transform.Find("HeadPiece").transform.SetParent(this.slotAgent[n].transform.Find("Body").transform);
				this.slotAgent[n].transform.Find("Body").transform.Find("HeadPiece").transform.SetParent(this.slotAgent[n].transform.Find("Head").transform);
				this.slotAgent[n].transform.Find("Head").transform.Find("Hair").transform.SetParent(this.slotAgent[n].transform.Find("Body").transform);
				this.slotAgent[n].transform.Find("Body").transform.Find("Hair").transform.SetParent(this.slotAgent[n].transform.Find("Head").transform);
				this.slotAgent[n].transform.Find("Head").transform.Find("FacialHair").transform.SetParent(this.slotAgent[n].transform.Find("Body").transform);
				this.slotAgent[n].transform.Find("Body").transform.Find("FacialHair").transform.SetParent(this.slotAgent[n].transform.Find("Head").transform);
			}
			else
			{
				this.slotAgent[n].transform.Find("Head").transform.Find("Head").transform.SetParent(this.slotAgent[n].transform.Find("Body").transform);
				this.slotAgent[n].transform.Find("Body").transform.Find("Head").transform.SetParent(this.slotAgent[n].transform.Find("Head").transform);
				this.slotAgent[n].transform.Find("Head").transform.Find("Eyes").transform.SetParent(this.slotAgent[n].transform.Find("Body").transform);
				this.slotAgent[n].transform.Find("Body").transform.Find("Eyes").transform.SetParent(this.slotAgent[n].transform.Find("Head").transform);
				this.slotAgent[n].transform.Find("Head").transform.Find("Hair").transform.SetParent(this.slotAgent[n].transform.Find("Body").transform);
				this.slotAgent[n].transform.Find("Body").transform.Find("Hair").transform.SetParent(this.slotAgent[n].transform.Find("Head").transform);
				this.slotAgent[n].transform.Find("Head").transform.Find("FacialHair").transform.SetParent(this.slotAgent[n].transform.Find("Body").transform);
				this.slotAgent[n].transform.Find("Body").transform.Find("FacialHair").transform.SetParent(this.slotAgent[n].transform.Find("Head").transform);
				this.slotAgent[n].transform.Find("Head").transform.Find("HeadPiece").transform.SetParent(this.slotAgent[n].transform.Find("Body").transform);
				this.slotAgent[n].transform.Find("Body").transform.Find("HeadPiece").transform.SetParent(this.slotAgent[n].transform.Find("Head").transform);
			}
			if (this.dummyAgent.inventory.defaultArmorHead != null)
			{
				if (this.dummyAgent.inventory.defaultArmorHead.cantShowHairAtAll)
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.gui[0];
					return;
				}
				if (flag3 && this.dummyAgent.inventory.defaultArmorHead.cantShowHair)
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.hairDic[text + "S_U"];
					return;
				}
			}
		}
		else
		{
			if ((!this.setSlotAgent[n] || (n >= 32 && n < 48) || this.resettingSlotAgent) && n != 48)
			{
				this.setSlotAgent[n] = true;
				this.dummyAgent.agentHitboxScript.canHaveFacialHair = false;
				this.dummyAgent.inventory.DestroyAllItems();
				this.dummyAgent.inventory.startingHeadPiece = "";
				this.dummyAgent.inventory.equippedSpecialAbility = null;
				this.dummyAgent.inventory.defaultArmorHead = null;
				this.dummyAgent.inventory.equippedArmor = null;
				this.dummyAgent.inventory.equippedArmorHead = null;
				this.dummyAgent.customCharacterData = null;
				this.dummyAgent.hasSpecialAbilityArm2 = false;
				this.dummyAgent.zombified = false;
				this.dummyAgent.statusEffects.TraitList.Clear();
				if (n >= 32 && n < 48)
				{
					this.dummyAgent.agentName = "Custom";
					this.dummyAgent.bigQuest = "";
					this.dummyAgent.customCharacterData = this.gc.sessionDataBig.customCharacterSlotsDetails[n - 32];
					this.dummyAgent.agentHitboxScript.GetColorFromString(this.dummyAgent.customCharacterData.bodyColorName, "Body");
					this.dummyAgent.agentHitboxScript.GetColorFromString(this.dummyAgent.customCharacterData.hairColorName, "Hair");
					this.dummyAgent.agentHitboxScript.GetColorFromString(this.dummyAgent.customCharacterData.skinColorName, "Skin");
					this.dummyAgent.agentHitboxScript.GetColorFromString(this.dummyAgent.customCharacterData.legsColorName, "Legs");
					this.dummyAgent.agentHitboxScript.GetColorFromString(this.dummyAgent.customCharacterData.eyesColorName, "Eyes");
					this.dummyAgent.agentHitboxScript.facialHairColor = this.dummyAgent.agentHitboxScript.facialHairColor;
					this.dummyAgent.agentHitboxScript.hairType = this.dummyAgent.customCharacterData.hairType;
					this.dummyAgent.agentHitboxScript.facialHairType = this.dummyAgent.customCharacterData.facialHair;
					if (this.dummyAgent.customCharacterData.startingHeadPiece != "" && this.dummyAgent.customCharacterData.startingHeadPiece != null)
					{
						this.dummyAgent.agentInvDatabase.AddStartingHeadPiece(this.dummyAgent.customCharacterData.startingHeadPiece);
					}
				}
				else
				{
					this.dummyAgent.agentName = mySlotAgentType;
				}
				this.dummyAgent.SetupAgentStats("");
				this.slotAgent[n].gameObject.SetActive(true);
				if (mySlotAgentType == "Cop2")
				{
					mySlotAgentType = "Cop";
				}
				if (mySlotAgentType == "Cop" && this.gc.challenges.Contains("SuperSpecialCharacters") && this.gc.unlocks.isBigQuestCompleted(mySlotAgentType))
				{
					mySlotAgentType = "Cop2";
				}
				if (mySlotAgentType == "Guard2")
				{
					mySlotAgentType = "Guard";
				}
				if (mySlotAgentType == "Guard" && this.gc.challenges.Contains("SuperSpecialCharacters") && this.gc.unlocks.isBigQuestCompleted(mySlotAgentType))
				{
					mySlotAgentType = "Guard2";
				}
				if (mySlotAgentType == "UpperCruster")
				{
					mySlotAgentType = "Hobo";
				}
				if (mySlotAgentType == "Hobo" && this.gc.challenges.Contains("SuperSpecialCharacters") && this.gc.unlocks.isBigQuestCompleted(mySlotAgentType))
				{
					mySlotAgentType = "UpperCruster";
				}
				this.slotAgent[n].transform.parent.GetComponent<InvSlot>().characterSelectType = mySlotAgentType;
				if (this.dummyAgent.agentName == "Custom")
				{
					Vector2 vector;
					if (this.dummyAgent.customCharacterData.bodyType.Contains("G_"))
					{
						this.slotAgent[n].transform.Find("Body").GetComponent<Image>().sprite = this.gr.bodyGDic[this.dummyAgent.customCharacterData.bodyType + "S"];
						vector = new Vector2(this.gr.bodyGDic[this.dummyAgent.customCharacterData.bodyType + "S"].bounds.size.x * 100f, this.gr.bodyGDic[this.dummyAgent.customCharacterData.bodyType + "S"].bounds.size.y * 100f);
					}
					else
					{
						this.slotAgent[n].transform.Find("Body").GetComponent<Image>().sprite = this.gr.bodyDic[this.dummyAgent.customCharacterData.bodyType + "S"];
						vector = new Vector2(this.gr.bodyDic[this.dummyAgent.customCharacterData.bodyType + "S"].bounds.size.x * 100f, this.gr.bodyDic[this.dummyAgent.customCharacterData.bodyType + "S"].bounds.size.y * 100f);
					}
					this.slotAgent[n].transform.transform.Find("Body").GetComponent<RectTransform>().sizeDelta = vector;
				}
				else
				{
					this.slotAgent[n].transform.Find("Body").GetComponent<Image>().sprite = this.gr.bodyDic[this.dummyAgent.agentName + "S"];
					Vector2 vector = new Vector2(this.gr.bodyDic[this.dummyAgent.agentName + "S"].bounds.size.x * 100f, this.gr.bodyDic[this.dummyAgent.agentName + "S"].bounds.size.y * 100f);
					this.slotAgent[n].transform.transform.Find("Body").GetComponent<RectTransform>().sizeDelta = vector;
				}
				Color32 color = Color.white;
				if (this.dummyAgent.agentName != "Custom")
				{
					this.dummyAgent.agentHitboxScript.chooseSkinColor(this.dummyAgent.agentName);
				}
				color = this.dummyAgent.agentHitboxScript.skinColor;
				if (this.dummyAgent.agentName == "Custom")
				{
					this.slotAgent[n].transform.Find("Body").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.bodyColor;
				}
				else if (mySlotAgentType == "Wrestler" || mySlotAgentType == "ShapeShifter")
				{
					this.slotAgent[n].transform.Find("Body").GetComponent<Image>().color = color;
				}
				else
				{
					this.slotAgent[n].transform.Find("Body").GetComponent<Image>().color = Color.white;
				}
				this.slotAgent[n].transform.Find("Head").transform.Find("Head").GetComponent<Image>().color = color;
				string text3 = "";
				if (this.dummyAgent.agentName == "Custom")
				{
					text3 = this.dummyAgent.agentHitboxScript.hairType;
				}
				else
				{
					text3 = this.dummyAgent.agentHitboxScript.chooseHairType(this.dummyAgent.agentName);
				}
				bool flag4 = false;
				bool flag5 = false;
				Color32 color2 = Color.white;
				if (this.dummyAgent.agentName == "Custom")
				{
					color2 = this.dummyAgent.agentHitboxScript.hairColor;
				}
				else
				{
					color2 = this.dummyAgent.agentHitboxScript.chooseHairColor(this.dummyAgent.agentName, true);
				}
				Color32 color3 = color2;
				if (this.dummyAgent.agentName == "Custom")
				{
					color3 = this.dummyAgent.agentHitboxScript.hairColor;
				}
				foreach (RandomElement randomElement2 in this.gc.rnd.randomListTableStatic["NotHairStyles"].elementList)
				{
					if (randomElement2.rName == text3)
					{
						color2 = AgentHitbox.white;
						if (this.dummyAgent.agentName != "Custom")
						{
							flag4 = true;
						}
						if (randomElement2.rName != "Hoodie" && randomElement2.rName != "AssassinMask" && randomElement2.rName != "SlavemasterMask")
						{
							flag5 = true;
							break;
						}
						break;
					}
				}
				if (!flag4)
				{
					color2 = color3;
				}
				if (flag5)
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("Head").gameObject.SetActive(false);
					this.slotAgent[n].transform.Find("Head").transform.Find("Eyes").gameObject.SetActive(false);
				}
				else
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("Head").gameObject.SetActive(true);
					this.slotAgent[n].transform.Find("Head").transform.Find("Eyes").gameObject.SetActive(true);
				}
				if (this.dummyAgent.agentName == "Slavemaster")
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.hairDic["SlavemasterMaskSpecialS"];
				}
				else
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.hairDic[text3 + "S"];
				}
				this.slotAgent[n].transform.Find("Head").transform.Find("Hair").GetComponent<Image>().color = color2;
				Vector2 vector2 = new Vector2(this.gr.hairDic[text3 + "S"].bounds.size.x * 100f, this.gr.hairDic[text3 + "S"].bounds.size.y * 100f);
				this.slotAgent[n].transform.Find("Head").transform.Find("Hair").GetComponent<RectTransform>().sizeDelta = vector2;
				string text4;
				if (this.dummyAgent.agentName == "Custom")
				{
					text4 = this.dummyAgent.agentHitboxScript.facialHairType;
				}
				else
				{
					text4 = this.dummyAgent.agentHitboxScript.chooseFacialHairType(this.dummyAgent.agentName);
				}
				if (text4 == "" || text4 == "None")
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("FacialHair").gameObject.SetActive(false);
				}
				else
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("FacialHair").gameObject.SetActive(true);
					this.slotAgent[n].transform.Find("Head").transform.Find("FacialHair").GetComponent<Image>().sprite = this.gr.facialHairDic[text4 + "S"];
				}
				this.slotAgent[n].transform.Find("Head").transform.Find("FacialHair").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.hairColor;
				this.slotAgent[n].transform.Find("Arms").transform.Find("Arm1").GetComponent<Image>().color = color;
				if (this.dummyAgent.hasSpecialAbilityArm2)
				{
					string invItemName3 = this.dummyAgent.inventory.equippedSpecialAbility.invItemName;
					this.slotAgent[n].transform.Find("Arms").transform.Find("Arm2").GetComponent<Image>().color = Color.white;
					if (invItemName3 == "WaterCannon" || invItemName3 == "LaserGun")
					{
						this.slotAgent[n].transform.Find("Arms").transform.Find("Arm2").GetComponent<RectTransform>().sizeDelta = new Vector2(64f, 64f);
					}
					else
					{
						this.slotAgent[n].transform.Find("Arms").transform.Find("Arm2").GetComponent<RectTransform>().sizeDelta = new Vector2(16f, 16f);
					}
					this.slotAgent[n].transform.Find("Arms").transform.Find("Arm2").GetComponent<Image>().sprite = this.gr.itemDic[invItemName3 + "Melee"];
				}
				else
				{
					this.slotAgent[n].transform.Find("Arms").transform.Find("Arm2").GetComponent<Image>().color = color;
					this.slotAgent[n].transform.Find("Arms").transform.Find("Arm2").GetComponent<RectTransform>().sizeDelta = new Vector2(16f, 16f);
					this.slotAgent[n].transform.Find("Arms").transform.Find("Arm2").GetComponent<Image>().sprite = this.gr.itemDic["Arm"];
				}
				if (mySlotAgentType == "ShapeShifter")
				{
					this.slotAgent[n].transform.Find("Legs").transform.Find("Leg1").GetComponent<Image>().color = color;
					this.slotAgent[n].transform.Find("Legs").transform.Find("Leg2").GetComponent<Image>().color = color;
				}
				else
				{
					this.slotAgent[n].transform.Find("Legs").transform.Find("Leg1").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.legsColor;
					this.slotAgent[n].transform.Find("Legs").transform.Find("Leg2").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.legsColor;
				}
				if (this.dummyAgent.statusEffects.hasTrait("RollerSkates"))
				{
					this.slotAgent[n].transform.Find("Legs").transform.Find("Leg1").transform.Find("Footwear1").gameObject.SetActive(true);
					this.slotAgent[n].transform.Find("Legs").transform.Find("Leg2").transform.Find("Footwear2").gameObject.SetActive(true);
					this.slotAgent[n].transform.Find("Legs").transform.Find("Leg1").transform.Find("Footwear1").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.footwearColor;
					this.slotAgent[n].transform.Find("Legs").transform.Find("Leg2").transform.Find("Footwear2").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.footwearColor;
				}
				else
				{
					this.slotAgent[n].transform.Find("Legs").transform.Find("Leg1").transform.Find("Footwear1").gameObject.SetActive(false);
					this.slotAgent[n].transform.Find("Legs").transform.Find("Leg2").transform.Find("Footwear2").gameObject.SetActive(false);
				}
				if (mySlotAgentType == "ShapeShifter")
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().color = Color.red;
				}
				else if (mySlotAgentType == "Zombie")
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().color = Color.yellow;
				}
				else
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.eyesColor;
				}
				string text5 = "Eyes";
				if (this.dummyAgent.agentName == "Custom")
				{
					text5 = this.dummyAgent.customCharacterData.eyesType;
					if (text5 == "" || text5 == null)
					{
						text5 = "Eyes";
					}
				}
				else if (this.dummyAgent.agentName == "Cannibal")
				{
					text5 = "EyesCannibal";
				}
				else if (this.dummyAgent.agentName == "Zombie")
				{
					text5 = "EyesZombie";
				}
				if (text5 == "EyesCannibal")
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("Head").GetComponent<Image>().sprite = this.gr.headDic["HeadCannibal"];
					this.slotAgent[n].transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().sprite = this.gr.eyesDic["EyesCannibalS"];
				}
				else if (text5 == "EyesZombie")
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("Head").GetComponent<Image>().sprite = this.gr.headDic["Head"];
					this.slotAgent[n].transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().sprite = this.gr.eyesDic["EyesZombieS"];
				}
				else
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("Head").GetComponent<Image>().sprite = this.gr.headDic["Head"];
					this.slotAgent[n].transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().sprite = this.gr.eyesDic[text5 + "S"];
				}
				bool flag3 = false;
				using (List<RandomElement>.Enumerator enumerator = this.dummyAgent.agentHitboxScript.agent.gc.scriptObject.GetComponent<RandomSelection>().randomListTableStatic["CantShowUnderHeadPiece"].elementList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.rName == this.dummyAgent.agentHitboxScript.hairType)
						{
							flag3 = true;
							break;
						}
					}
				}
				this.slotAgent[n].transform.Find("Head").transform.Find("Hair").gameObject.SetActive(true);
				this.slotAgent[n].transform.Find("Head").transform.Find("HeadPiece").gameObject.SetActive(false);
				if (this.dummyAgent.inventory.equippedArmorHead == null && this.dummyAgent.inventory.defaultArmorHead != null)
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("HeadPiece").gameObject.SetActive(true);
					this.slotAgent[n].transform.Find("Head").transform.Find("HeadPiece").GetComponent<Image>().sprite = this.gr.headPiecesDic[this.dummyAgent.inventory.defaultArmorHead.invItemName + "S"];
					if (this.dummyAgent.inventory.defaultArmorHead.behindHair && !flag5)
					{
						this.slotAgent[n].transform.Find("Head").transform.Find("Head").transform.SetParent(this.slotAgent[n].transform.Find("Body").transform);
						this.slotAgent[n].transform.Find("Body").transform.Find("Head").transform.SetParent(this.slotAgent[n].transform.Find("Head").transform);
						this.slotAgent[n].transform.Find("Head").transform.Find("Eyes").transform.SetParent(this.slotAgent[n].transform.Find("Body").transform);
						this.slotAgent[n].transform.Find("Body").transform.Find("Eyes").transform.SetParent(this.slotAgent[n].transform.Find("Head").transform);
						this.slotAgent[n].transform.Find("Head").transform.Find("HeadPiece").transform.SetParent(this.slotAgent[n].transform.Find("Body").transform);
						this.slotAgent[n].transform.Find("Body").transform.Find("HeadPiece").transform.SetParent(this.slotAgent[n].transform.Find("Head").transform);
						this.slotAgent[n].transform.Find("Head").transform.Find("Hair").transform.SetParent(this.slotAgent[n].transform.Find("Body").transform);
						this.slotAgent[n].transform.Find("Body").transform.Find("Hair").transform.SetParent(this.slotAgent[n].transform.Find("Head").transform);
						this.slotAgent[n].transform.Find("Head").transform.Find("FacialHair").transform.SetParent(this.slotAgent[n].transform.Find("Body").transform);
						this.slotAgent[n].transform.Find("Body").transform.Find("FacialHair").transform.SetParent(this.slotAgent[n].transform.Find("Head").transform);
						this.armorBehindHair[n] = true;
					}
					else
					{
						this.slotAgent[n].transform.Find("Head").transform.Find("Head").transform.SetParent(this.slotAgent[n].transform.Find("Body").transform);
						this.slotAgent[n].transform.Find("Body").transform.Find("Head").transform.SetParent(this.slotAgent[n].transform.Find("Head").transform);
						this.slotAgent[n].transform.Find("Head").transform.Find("Eyes").transform.SetParent(this.slotAgent[n].transform.Find("Body").transform);
						this.slotAgent[n].transform.Find("Body").transform.Find("Eyes").transform.SetParent(this.slotAgent[n].transform.Find("Head").transform);
						this.slotAgent[n].transform.Find("Head").transform.Find("Hair").transform.SetParent(this.slotAgent[n].transform.Find("Body").transform);
						this.slotAgent[n].transform.Find("Body").transform.Find("Hair").transform.SetParent(this.slotAgent[n].transform.Find("Head").transform);
						this.slotAgent[n].transform.Find("Head").transform.Find("FacialHair").transform.SetParent(this.slotAgent[n].transform.Find("Body").transform);
						this.slotAgent[n].transform.Find("Body").transform.Find("FacialHair").transform.SetParent(this.slotAgent[n].transform.Find("Head").transform);
						this.slotAgent[n].transform.Find("Head").transform.Find("HeadPiece").transform.SetParent(this.slotAgent[n].transform.Find("Body").transform);
						this.slotAgent[n].transform.Find("Body").transform.Find("HeadPiece").transform.SetParent(this.slotAgent[n].transform.Find("Head").transform);
					}
					if (this.dummyAgent.inventory.defaultArmorHead.cantShowHairAtAll)
					{
						this.slotAgent[n].transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.gui[0];
					}
					else if (flag3 && this.dummyAgent.inventory.defaultArmorHead.cantShowHair)
					{
						this.slotAgent[n].transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.hairDic[text3 + "S_U"];
					}
					this.cantShowHair[n] = true;
				}
				this.hairType[0, n] = this.dummyAgent.agentHitboxScript.hairType;
				this.facialHairType[0, n] = this.dummyAgent.agentHitboxScript.facialHairType;
				this.skinColor[0, n] = this.dummyAgent.agentHitboxScript.skinColorName;
				this.hairColor[0, n] = this.dummyAgent.agentHitboxScript.hairColorName;
				this.facialHairColor[0, n] = this.dummyAgent.agentHitboxScript.facialHairColorName;
				this.skinColor32[0, n] = this.dummyAgent.agentHitboxScript.skinColor;
				this.hairColor32[0, n] = color2;
				this.facialHairColor32[0, n] = color3;
				this.dummyAgent.agentHitboxScript.hasSetup = false;
				this.dummyAgent.agentHitboxScript.SetupFeatures();
				if (!flag4)
				{
					if (this.dummyAgent.agentName == "Custom")
					{
						color2 = this.dummyAgent.agentHitboxScript.hairColor;
					}
					else
					{
						color2 = this.dummyAgent.agentHitboxScript.chooseHairColor(this.dummyAgent.agentName, true);
					}
					color3 = color2;
				}
				if (this.dummyAgent.agentName == "Custom")
				{
					color2 = this.dummyAgent.agentHitboxScript.hairColor;
				}
				else
				{
					this.dummyAgent.agentHitboxScript.chooseHairColor(this.dummyAgent.agentName, false);
				}
				this.hairType[1, n] = this.dummyAgent.agentHitboxScript.hairType;
				this.facialHairType[1, n] = this.dummyAgent.agentHitboxScript.facialHairType;
				this.skinColor[1, n] = this.dummyAgent.agentHitboxScript.skinColorName;
				this.hairColor[1, n] = this.dummyAgent.agentHitboxScript.hairColorName;
				this.facialHairColor[1, n] = this.dummyAgent.agentHitboxScript.facialHairColorName;
				this.skinColor32[1, n] = this.dummyAgent.agentHitboxScript.skinColor;
				this.hairColor32[1, n] = color2;
				this.facialHairColor32[1, n] = color3;
				this.dummyAgent.agentHitboxScript.hasSetup = false;
				this.dummyAgent.agentHitboxScript.SetupFeatures();
				if (!flag4)
				{
					if (this.dummyAgent.agentName == "Custom")
					{
						color2 = this.dummyAgent.agentHitboxScript.hairColor;
					}
					else
					{
						color2 = this.dummyAgent.agentHitboxScript.chooseHairColor(this.dummyAgent.agentName, true);
					}
					color3 = color2;
				}
				this.hairType[2, n] = this.dummyAgent.agentHitboxScript.hairType;
				this.facialHairType[2, n] = this.dummyAgent.agentHitboxScript.facialHairType;
				this.skinColor[2, n] = this.dummyAgent.agentHitboxScript.skinColorName;
				this.hairColor[2, n] = this.dummyAgent.agentHitboxScript.hairColorName;
				this.facialHairColor[2, n] = this.dummyAgent.agentHitboxScript.facialHairColorName;
				this.skinColor32[2, n] = this.dummyAgent.agentHitboxScript.skinColor;
				this.hairColor32[2, n] = color2;
				this.facialHairColor32[2, n] = color3;
				this.dummyAgent.agentHitboxScript.hasSetup = false;
				this.dummyAgent.agentHitboxScript.SetupFeatures();
				if (!flag4)
				{
					if (this.dummyAgent.agentName == "Custom")
					{
						color2 = this.dummyAgent.agentHitboxScript.hairColor;
					}
					else
					{
						color2 = this.dummyAgent.agentHitboxScript.chooseHairColor(this.dummyAgent.agentName, true);
					}
					color3 = color2;
				}
				this.hairType[3, n] = this.dummyAgent.agentHitboxScript.hairType;
				this.facialHairType[3, n] = this.dummyAgent.agentHitboxScript.facialHairType;
				this.skinColor[3, n] = this.dummyAgent.agentHitboxScript.skinColorName;
				this.hairColor[3, n] = this.dummyAgent.agentHitboxScript.hairColorName;
				this.facialHairColor[3, n] = this.dummyAgent.agentHitboxScript.facialHairColorName;
				this.skinColor32[3, n] = this.dummyAgent.agentHitboxScript.skinColor;
				this.hairColor32[3, n] = color2;
				this.facialHairColor32[3, n] = color3;
				return;
			}
			if (n == 48 && mySlotAgentType != "")
			{
				int num = 0;
				GameObject gameObject = null;
				GameObject gameObject2 = this.slotAgent[n + (curPlayer.isPlayer - 1)];
				this.dummyAgent.agentHitboxScript.canHaveFacialHair = false;
				this.dummyAgent.inventory.DestroyAllItems();
				this.dummyAgent.inventory.startingHeadPiece = "";
				this.dummyAgent.inventory.equippedSpecialAbility = null;
				this.dummyAgent.inventory.defaultArmorHead = null;
				this.dummyAgent.inventory.equippedArmor = null;
				this.dummyAgent.inventory.equippedArmorHead = null;
				this.dummyAgent.customCharacterData = null;
				this.dummyAgent.hasSpecialAbilityArm2 = false;
				this.dummyAgent.zombified = false;
				this.dummyAgent.statusEffects.TraitList.Clear();
				bool flag6 = false;
				int num2 = 0;
				for (int i = 32; i < 48; i++)
				{
					if (this.slotAgent[i].transform.parent.GetComponent<InvSlot>().characterSelectType == mySlotAgentType)
					{
						this.dummyAgent.agentName = "Custom";
						this.dummyAgent.bigQuest = "";
						this.dummyAgent.customCharacterData = this.gc.sessionDataBig.customCharacterSlotsDetails[i - 32];
						this.dummyAgent.agentHitboxScript.GetColorFromString(this.dummyAgent.customCharacterData.bodyColorName, "Body");
						this.dummyAgent.agentHitboxScript.GetColorFromString(this.dummyAgent.customCharacterData.hairColorName, "Hair");
						this.dummyAgent.agentHitboxScript.GetColorFromString(this.dummyAgent.customCharacterData.skinColorName, "Skin");
						this.dummyAgent.agentHitboxScript.GetColorFromString(this.dummyAgent.customCharacterData.legsColorName, "Legs");
						this.dummyAgent.agentHitboxScript.GetColorFromString(this.dummyAgent.customCharacterData.eyesColorName, "Eyes");
						this.dummyAgent.agentHitboxScript.facialHairColor = this.dummyAgent.agentHitboxScript.facialHairColor;
						this.dummyAgent.agentHitboxScript.hairType = this.dummyAgent.customCharacterData.hairType;
						this.dummyAgent.agentHitboxScript.facialHairType = this.dummyAgent.customCharacterData.facialHair;
						if (this.dummyAgent.customCharacterData.startingHeadPiece != "" && this.dummyAgent.customCharacterData.startingHeadPiece != null)
						{
							this.dummyAgent.agentInvDatabase.AddStartingHeadPiece(this.dummyAgent.customCharacterData.startingHeadPiece);
						}
						flag6 = true;
						gameObject = this.slotAgent[i];
						num2 = i;
					}
				}
				if (!flag6)
				{
					this.dummyAgent.agentName = mySlotAgentType;
				}
				this.dummyAgent.SetupAgentStats("");
				gameObject2.transform.Find("Body").gameObject.SetActive(true);
				gameObject2.transform.Find("Head").transform.Find("Head").gameObject.SetActive(true);
				gameObject2.transform.Find("Head").transform.Find("Hair").gameObject.SetActive(true);
				gameObject2.transform.Find("Head").transform.Find("FacialHair").gameObject.SetActive(true);
				gameObject2.transform.Find("Head").transform.Find("Eyes").gameObject.SetActive(true);
				gameObject2.transform.Find("Head").transform.Find("HeadPiece").gameObject.SetActive(true);
				gameObject2.transform.Find("Arms").transform.Find("Arm1").gameObject.SetActive(true);
				gameObject2.transform.Find("Arms").transform.Find("Arm2").gameObject.SetActive(true);
				gameObject2.transform.Find("Legs").transform.Find("Leg1").gameObject.SetActive(true);
				gameObject2.transform.Find("Legs").transform.Find("Leg2").gameObject.SetActive(true);
				this.curSelected[curPlayer.isPlayer - 1] = mySlotAgentType;
				if (mySlotAgentType == "Cop2" && this.gc.challenges.Contains("SuperSpecialCharacters") && this.gc.unlocks.isBigQuestCompleted("Cop") && !this.slotAgentTypes.Contains("Cop2"))
				{
					mySlotAgentType = "Cop";
				}
				if (mySlotAgentType == "Guard2" && this.gc.challenges.Contains("SuperSpecialCharacters") && this.gc.unlocks.isBigQuestCompleted("Guard") && !this.slotAgentTypes.Contains("Guard2"))
				{
					mySlotAgentType = "Guard";
				}
				if (mySlotAgentType == "UpperCruster" && this.gc.challenges.Contains("SuperSpecialCharacters") && this.gc.unlocks.isBigQuestCompleted("Hobo") && !this.slotAgentTypes.Contains("UpperCruster"))
				{
					mySlotAgentType = "Hobo";
				}
				if (this.dummyAgent.agentName != "Custom")
				{
					using (List<string>.Enumerator enumerator2 = this.slotAgentTypes.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							if (enumerator2.Current == mySlotAgentType)
							{
								gameObject = this.slotAgent[num];
								this.curSelectedNum[curPlayer.isPlayer - 1] = num;
								num2 = num;
								break;
							}
							num++;
						}
					}
				}
				if (mySlotAgentType == "Cop2")
				{
					mySlotAgentType = "Cop";
				}
				if (mySlotAgentType == "Cop" && this.gc.challenges.Contains("SuperSpecialCharacters") && this.gc.unlocks.isBigQuestCompleted(mySlotAgentType))
				{
					mySlotAgentType = "Cop2";
				}
				if (mySlotAgentType == "Guard2")
				{
					mySlotAgentType = "Guard";
				}
				if (mySlotAgentType == "Guard" && this.gc.challenges.Contains("SuperSpecialCharacters") && this.gc.unlocks.isBigQuestCompleted(mySlotAgentType))
				{
					mySlotAgentType = "Guard2";
				}
				if (mySlotAgentType == "UpperCruster")
				{
					mySlotAgentType = "Hobo";
				}
				if (mySlotAgentType == "Hobo" && this.gc.challenges.Contains("SuperSpecialCharacters") && this.gc.unlocks.isBigQuestCompleted(mySlotAgentType))
				{
					mySlotAgentType = "UpperCruster";
				}
				if (this.dummyAgent.agentName == "Custom")
				{
					this.MakeSelectablesInteractable(curPlayer.isPlayer - 1, false);
				}
				else
				{
					this.MakeSelectablesInteractable(curPlayer.isPlayer - 1, true);
				}
				gameObject.gameObject.SetActive(true);
				gameObject.transform.parent.GetComponent<InvSlot>().characterSelectType = mySlotAgentType;
				gameObject2.transform.Find("Body").GetComponent<Image>().sprite = gameObject.transform.Find("Body").GetComponent<Image>().sprite;
				if (this.dummyAgent.agentName == "Custom")
				{
					Vector2 vector;
					if (this.dummyAgent.customCharacterData.bodyType.Contains("G_"))
					{
						vector = new Vector2(this.gr.bodyGDic[this.dummyAgent.customCharacterData.bodyType + "S"].bounds.size.x * 100f, this.gr.bodyGDic[this.dummyAgent.customCharacterData.bodyType + "S"].bounds.size.y * 100f);
					}
					else
					{
						vector = new Vector2(this.gr.bodyDic[this.dummyAgent.customCharacterData.bodyType + "S"].bounds.size.x * 100f, this.gr.bodyDic[this.dummyAgent.customCharacterData.bodyType + "S"].bounds.size.y * 100f);
					}
					gameObject2.transform.transform.Find("Body").GetComponent<RectTransform>().sizeDelta = vector;
				}
				else
				{
					Vector2 vector = new Vector2(this.gr.bodyDic[this.dummyAgent.agentName + "S"].bounds.size.x * 100f, this.gr.bodyDic[this.dummyAgent.agentName + "S"].bounds.size.y * 100f);
					gameObject2.transform.transform.Find("Body").GetComponent<RectTransform>().sizeDelta = vector;
				}
				if (this.dummyAgent.agentName == "Custom")
				{
					gameObject2.transform.Find("Body").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.bodyColor;
				}
				else if (mySlotAgentType == "Wrestler" || mySlotAgentType == "ShapeShifter")
				{
					gameObject2.transform.Find("Body").GetComponent<Image>().color = this.skinColor32[curPlayer.isPlayer - 1, num];
				}
				else
				{
					gameObject2.transform.Find("Body").GetComponent<Image>().color = Color.white;
				}
				if (this.dummyAgent.agentName == "Custom")
				{
					gameObject2.transform.Find("Head").transform.Find("Head").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.skinColor;
				}
				else
				{
					gameObject2.transform.Find("Head").transform.Find("Head").GetComponent<Image>().color = this.skinColor32[curPlayer.isPlayer - 1, num];
				}
				if (this.dummyAgent.agentName == "Custom")
				{
					gameObject2.transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.hairDic[this.dummyAgent.agentHitboxScript.hairType + "S"];
				}
				else if (this.dummyAgent.agentName == "Slavemaster")
				{
					gameObject2.transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.hairDic["SlavemasterMaskSpecialS"];
				}
				else
				{
					gameObject2.transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.hairDic[this.hairType[curPlayer.isPlayer - 1, num] + "S"];
				}
				string text6 = "";
				if (this.dummyAgent.agentName == "Custom")
				{
					text6 = this.dummyAgent.agentHitboxScript.hairType;
				}
				else
				{
					text6 = this.hairType[curPlayer.isPlayer - 1, num];
				}
				bool flag7 = false;
				bool flag8 = false;
				foreach (RandomElement randomElement3 in this.gc.rnd.randomListTableStatic["NotHairStyles"].elementList)
				{
					if (randomElement3.rName == text6)
					{
						gameObject2.transform.Find("Head").transform.Find("Hair").GetComponent<Image>().color = AgentHitbox.white;
						if (this.dummyAgent.agentName != "Custom")
						{
							flag7 = true;
						}
						if (randomElement3.rName != "Hoodie" && randomElement3.rName != "AssassinMask" && randomElement3.rName != "SlavemasterMask")
						{
							flag8 = true;
							break;
						}
						break;
					}
				}
				if (!flag7)
				{
					if (this.dummyAgent.agentName == "Custom")
					{
						gameObject2.transform.Find("Head").transform.Find("Hair").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.hairColor;
					}
					else
					{
						gameObject2.transform.Find("Head").transform.Find("Hair").GetComponent<Image>().color = this.hairColor32[curPlayer.isPlayer - 1, num];
					}
				}
				if (flag8)
				{
					gameObject2.transform.Find("Head").transform.Find("Head").gameObject.SetActive(false);
					gameObject2.transform.Find("Head").transform.Find("Eyes").gameObject.SetActive(false);
				}
				else
				{
					gameObject2.transform.Find("Head").transform.Find("Head").gameObject.SetActive(true);
					gameObject2.transform.Find("Head").transform.Find("Eyes").gameObject.SetActive(true);
				}
				Vector2 vector2 = new Vector2(this.gr.hairDic[text6 + "S"].bounds.size.x * 100f, this.gr.hairDic[text6 + "S"].bounds.size.y * 100f);
				gameObject2.transform.Find("Head").transform.Find("Hair").GetComponent<RectTransform>().sizeDelta = vector2;
				if (this.dummyAgent.agentName == "Custom")
				{
					if (this.dummyAgent.agentHitboxScript.facialHairType == "None")
					{
						gameObject2.transform.Find("Head").transform.Find("FacialHair").gameObject.SetActive(false);
					}
					else
					{
						gameObject2.transform.Find("Head").transform.Find("FacialHair").gameObject.SetActive(true);
					}
				}
				else if (this.facialHairType[curPlayer.isPlayer - 1, num] == "None")
				{
					gameObject2.transform.Find("Head").transform.Find("FacialHair").gameObject.SetActive(false);
				}
				else
				{
					gameObject2.transform.Find("Head").transform.Find("FacialHair").gameObject.SetActive(true);
				}
				if (this.dummyAgent.agentName == "Custom")
				{
					gameObject2.transform.Find("Head").transform.Find("FacialHair").GetComponent<Image>().sprite = this.gr.facialHairDic[this.dummyAgent.agentHitboxScript.facialHairType + "S"];
				}
				else
				{
					gameObject2.transform.Find("Head").transform.Find("FacialHair").GetComponent<Image>().sprite = this.gr.facialHairDic[this.facialHairType[curPlayer.isPlayer - 1, num] + "S"];
				}
				if (this.dummyAgent.agentName == "Custom")
				{
					gameObject2.transform.Find("Head").transform.Find("FacialHair").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.hairColor;
				}
				else
				{
					gameObject2.transform.Find("Head").transform.Find("FacialHair").GetComponent<Image>().color = this.facialHairColor32[curPlayer.isPlayer - 1, num];
				}
				if (this.dummyAgent.agentName == "Custom")
				{
					gameObject2.transform.Find("Arms").transform.Find("Arm1").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.skinColor;
					if (this.dummyAgent.hasSpecialAbilityArm2)
					{
						string invItemName4 = this.dummyAgent.inventory.equippedSpecialAbility.invItemName;
						gameObject2.transform.Find("Arms").transform.Find("Arm2").GetComponent<Image>().color = Color.white;
						if (invItemName4 == "WaterCannon" || invItemName4 == "LaserGun")
						{
							gameObject2.transform.Find("Arms").transform.Find("Arm2").GetComponent<RectTransform>().sizeDelta = new Vector2(64f, 64f);
						}
						else
						{
							gameObject2.transform.Find("Arms").transform.Find("Arm2").GetComponent<RectTransform>().sizeDelta = new Vector2(16f, 16f);
						}
						gameObject2.transform.Find("Arms").transform.Find("Arm2").GetComponent<Image>().sprite = this.gr.itemDic[invItemName4 + "Melee"];
					}
					else
					{
						gameObject2.transform.Find("Arms").transform.Find("Arm2").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.skinColor;
						gameObject2.transform.Find("Arms").transform.Find("Arm2").GetComponent<RectTransform>().sizeDelta = new Vector2(16f, 16f);
						gameObject2.transform.Find("Arms").transform.Find("Arm2").GetComponent<Image>().sprite = this.gr.itemDic["Arm"];
					}
				}
				else
				{
					gameObject2.transform.Find("Arms").transform.Find("Arm1").GetComponent<Image>().color = this.skinColor32[curPlayer.isPlayer - 1, num];
					if (this.dummyAgent.hasSpecialAbilityArm2)
					{
						string invItemName5 = this.dummyAgent.inventory.equippedSpecialAbility.invItemName;
						gameObject2.transform.Find("Arms").transform.Find("Arm2").GetComponent<Image>().color = Color.white;
						if (invItemName5 == "WaterCannon" || invItemName5 == "LaserGun")
						{
							gameObject2.transform.Find("Arms").transform.Find("Arm2").GetComponent<RectTransform>().sizeDelta = new Vector2(64f, 64f);
						}
						else
						{
							gameObject2.transform.Find("Arms").transform.Find("Arm2").GetComponent<RectTransform>().sizeDelta = new Vector2(16f, 16f);
						}
						gameObject2.transform.Find("Arms").transform.Find("Arm2").GetComponent<Image>().sprite = this.gr.itemDic[invItemName5 + "Melee"];
					}
					else
					{
						gameObject2.transform.Find("Arms").transform.Find("Arm2").GetComponent<Image>().color = this.skinColor32[curPlayer.isPlayer - 1, num];
						gameObject2.transform.Find("Arms").transform.Find("Arm2").GetComponent<RectTransform>().sizeDelta = new Vector2(16f, 16f);
						gameObject2.transform.Find("Arms").transform.Find("Arm2").GetComponent<Image>().sprite = this.gr.itemDic["Arm"];
					}
				}
				if (mySlotAgentType == "ShapeShifter")
				{
					gameObject2.transform.Find("Legs").transform.Find("Leg1").GetComponent<Image>().color = this.skinColor32[curPlayer.isPlayer - 1, num];
					gameObject2.transform.Find("Legs").transform.Find("Leg2").GetComponent<Image>().color = this.skinColor32[curPlayer.isPlayer - 1, num];
				}
				else
				{
					gameObject2.transform.Find("Legs").transform.Find("Leg1").GetComponent<Image>().color = gameObject.transform.Find("Legs").transform.Find("Leg1").GetComponent<Image>().color;
					gameObject2.transform.Find("Legs").transform.Find("Leg2").GetComponent<Image>().color = gameObject.transform.Find("Legs").transform.Find("Leg2").GetComponent<Image>().color;
				}
				if (this.dummyAgent.statusEffects.hasTrait("RollerSkates"))
				{
					gameObject2.transform.Find("Legs").transform.Find("Leg1").transform.Find("Footwear1").gameObject.SetActive(true);
					gameObject2.transform.Find("Legs").transform.Find("Leg2").transform.Find("Footwear2").gameObject.SetActive(true);
					gameObject2.transform.Find("Legs").transform.Find("Leg1").transform.Find("Footwear1").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.footwearColor;
					gameObject2.transform.Find("Legs").transform.Find("Leg2").transform.Find("Footwear2").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.footwearColor;
				}
				else
				{
					gameObject2.transform.Find("Legs").transform.Find("Leg1").transform.Find("Footwear1").gameObject.SetActive(false);
					gameObject2.transform.Find("Legs").transform.Find("Leg2").transform.Find("Footwear2").gameObject.SetActive(false);
				}
				if (mySlotAgentType == "ShapeShifter")
				{
					gameObject2.transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().color = Color.red;
				}
				else if (mySlotAgentType == "Zombie")
				{
					gameObject2.transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().color = Color.yellow;
				}
				else
				{
					gameObject2.transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.eyesColor;
				}
				string text7 = "Eyes";
				if (this.dummyAgent.agentName == "Custom")
				{
					text7 = this.dummyAgent.customCharacterData.eyesType;
					if (text7 == "" || text7 == null)
					{
						text7 = "Eyes";
					}
				}
				else if (this.dummyAgent.agentName == "Cannibal")
				{
					text7 = "EyesCannibal";
				}
				else if (this.dummyAgent.agentName == "Zombie")
				{
					text7 = "EyesZombie";
				}
				if (text7 == "EyesCannibal")
				{
					gameObject2.transform.Find("Head").transform.Find("Head").GetComponent<Image>().sprite = this.gr.headDic["HeadCannibal"];
					gameObject2.transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().sprite = this.gr.eyesDic["EyesCannibalS"];
				}
				else if (text7 == "EyesZombie")
				{
					gameObject2.transform.Find("Head").transform.Find("Head").GetComponent<Image>().sprite = this.gr.headDic["Head"];
					gameObject2.transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().sprite = this.gr.eyesDic["EyesZombieS"];
				}
				else
				{
					gameObject2.transform.Find("Head").transform.Find("Head").GetComponent<Image>().sprite = this.gr.headDic["Head"];
					gameObject2.transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().sprite = this.gr.eyesDic[text7 + "S"];
				}
				gameObject2.transform.Find("Head").transform.Find("HeadPiece").gameObject.SetActive(gameObject.transform.Find("Head").transform.Find("HeadPiece").gameObject.activeSelf);
				gameObject2.transform.Find("Head").transform.Find("HeadPiece").gameObject.SetActive(gameObject.transform.Find("Head").transform.Find("HeadPiece").gameObject.activeSelf);
				gameObject2.transform.Find("Head").transform.Find("HeadPiece").GetComponent<Image>().sprite = gameObject.transform.Find("Head").transform.Find("HeadPiece").GetComponent<Image>().sprite;
				bool flag3 = false;
				using (List<RandomElement>.Enumerator enumerator = this.dummyAgent.agentHitboxScript.agent.gc.scriptObject.GetComponent<RandomSelection>().randomListTableStatic["CantShowUnderHeadPiece"].elementList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.rName == text6)
						{
							flag3 = true;
							break;
						}
					}
				}
				if (this.armorBehindHair[num2] && !flag8)
				{
					gameObject2.transform.Find("Head").transform.Find("Head").transform.SetParent(gameObject2.transform.Find("Body").transform);
					gameObject2.transform.Find("Body").transform.Find("Head").transform.SetParent(gameObject2.transform.Find("Head").transform);
					gameObject2.transform.Find("Head").transform.Find("Eyes").transform.SetParent(gameObject2.transform.Find("Body").transform);
					gameObject2.transform.Find("Body").transform.Find("Eyes").transform.SetParent(gameObject2.transform.Find("Head").transform);
					gameObject2.transform.Find("Head").transform.Find("HeadPiece").transform.SetParent(gameObject2.transform.Find("Body").transform);
					gameObject2.transform.Find("Body").transform.Find("HeadPiece").transform.SetParent(gameObject2.transform.Find("Head").transform);
					gameObject2.transform.Find("Head").transform.Find("Hair").transform.SetParent(gameObject2.transform.Find("Body").transform);
					gameObject2.transform.Find("Body").transform.Find("Hair").transform.SetParent(gameObject2.transform.Find("Head").transform);
					gameObject2.transform.Find("Head").transform.Find("FacialHair").transform.SetParent(gameObject2.transform.Find("Body").transform);
					gameObject2.transform.Find("Body").transform.Find("FacialHair").transform.SetParent(gameObject2.transform.Find("Head").transform);
				}
				else
				{
					gameObject2.transform.Find("Head").transform.Find("Head").transform.SetParent(gameObject2.transform.Find("Body").transform);
					gameObject2.transform.Find("Body").transform.Find("Head").transform.SetParent(gameObject2.transform.Find("Head").transform);
					gameObject2.transform.Find("Head").transform.Find("Eyes").transform.SetParent(gameObject2.transform.Find("Body").transform);
					gameObject2.transform.Find("Body").transform.Find("Eyes").transform.SetParent(gameObject2.transform.Find("Head").transform);
					gameObject2.transform.Find("Head").transform.Find("Hair").transform.SetParent(gameObject2.transform.Find("Body").transform);
					gameObject2.transform.Find("Body").transform.Find("Hair").transform.SetParent(gameObject2.transform.Find("Head").transform);
					gameObject2.transform.Find("Head").transform.Find("FacialHair").transform.SetParent(gameObject2.transform.Find("Body").transform);
					gameObject2.transform.Find("Body").transform.Find("FacialHair").transform.SetParent(gameObject2.transform.Find("Head").transform);
					gameObject2.transform.Find("Head").transform.Find("HeadPiece").transform.SetParent(gameObject2.transform.Find("Body").transform);
					gameObject2.transform.Find("Body").transform.Find("HeadPiece").transform.SetParent(gameObject2.transform.Find("Head").transform);
				}
				if (this.dummyAgent.inventory.defaultArmorHead != null)
				{
					if (this.dummyAgent.inventory.defaultArmorHead.cantShowHairAtAll)
					{
						this.slotAgent[n].transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.gui[0];
					}
					else if (flag3 && this.dummyAgent.inventory.defaultArmorHead.cantShowHair)
					{
						gameObject2.transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.hairDic[text6 + "S_U"];
					}
				}
				this.dummyAgent.agentHitboxScript.canHaveFacialHair = false;
				this.dummyAgent.inventory.DestroyAllItems();
				this.dummyAgent.inventory.startingHeadPiece = "";
				this.dummyAgent.inventory.equippedSpecialAbility = null;
				this.dummyAgent.inventory.defaultArmorHead = null;
				this.dummyAgent.statusEffects.TraitList.Clear();
				this.dummyAgent.SetupAgentStats("");
				this.characterSelectStatsText[curPlayer.isPlayer - 1].text = "";
				if (this.gc.multiplayerMode && !this.gc.sessionDataBig.passwordProtection && !this.gc.debugMode && this.agent.controllerType == "Gamepad" && this.agent.mainGUI.curSelected != null && this.agent.mainGUI.curSelected.GetComponent<InvSlot>() != null)
				{
					int slotNumber = this.agent.mainGUI.curSelected.GetComponent<InvSlot>().slotNumber;
					if (slotNumber >= 32 && this.gc.multiplayerMode && !this.gc.sessionDataBig.passwordProtection && this.gc.sessionDataBig.customCharacterSlotsDetails[slotNumber - 32] != null && this.gc.sessionDataBig.customCharacterSlotsDetails[slotNumber - 32].exceededPoints)
					{
						this.characterSelectStatsText[curPlayer.isPlayer - 1].text = "<color=orange>" + this.gc.nameDB.GetName("OnlyPasswordProtected", "Interface") + "</color>\n\n";
					}
				}
				if (this.dummyAgent.customCharacterData != null && this.dummyAgent.customCharacterData.exceededPoints)
				{
					Text text8 = this.characterSelectStatsText[curPlayer.isPlayer - 1];
					text8.text = text8.text + "<color=red>" + this.gc.nameDB.GetName("ExceededPoints", "Interface") + "</color>\n\n";
				}
				this.bigSlotText[curPlayer.isPlayer - 1].text = this.dummyAgent.agentRealName;
				if (this.gc.fourPlayerMode)
				{
					string text9 = this.dummyAgent.agentName;
					if (text9 == "UpperCruster")
					{
						text9 = "Hobo";
					}
					else if (text9 == "Cop2")
					{
						text9 = "Cop";
					}
					else if (text9 == "Guard2")
					{
						text9 = "Guard";
					}
					if (this.gc.unlocks.isBigQuestCompleted(text9))
					{
						Text text10 = this.characterSelectStatsText[curPlayer.isPlayer - 1];
						text10.text = text10.text + "<color=lime>" + this.gc.nameDB.GetName("BigQuestCompleted", "Interface") + "</color>\n\n";
					}
				}
				Text text11 = this.characterSelectStatsText[curPlayer.isPlayer - 1];
				text11.text = text11.text + "<color=yellow>- " + this.gc.nameDB.GetName("Stats", "Interface") + " - </color>\n";
				Text text12 = this.characterSelectStatsText[curPlayer.isPlayer - 1];
				text12.text = string.Concat(new string[]
				{
					text12.text,
					this.gc.nameDB.GetName("Endurance", "Interface"),
					": ",
					(this.dummyAgent.enduranceStatMod + 1).ToString(),
					"/4\n"
				});
				if (this.dummyAgent.statusEffects.hasTrait("Rechargeable"))
				{
					text12 = this.characterSelectStatsText[curPlayer.isPlayer - 1];
					text12.text = string.Concat(new string[]
					{
						text12.text,
						this.gc.nameDB.GetName("Speed", "Interface"),
						": ",
						this.gc.nameDB.GetName("Rechargeable", "StatusEffect"),
						"\n"
					});
				}
				else if (this.dummyAgent.statusEffects.hasTrait("RollerSkates"))
				{
					text12 = this.characterSelectStatsText[curPlayer.isPlayer - 1];
					text12.text = string.Concat(new string[]
					{
						text12.text,
						this.gc.nameDB.GetName("Speed", "Interface"),
						": ",
						this.gc.nameDB.GetName("RollerSkates", "StatusEffect"),
						"\n"
					});
				}
				else
				{
					text12 = this.characterSelectStatsText[curPlayer.isPlayer - 1];
					text12.text = string.Concat(new string[]
					{
						text12.text,
						this.gc.nameDB.GetName("Speed", "Interface"),
						": ",
						(this.dummyAgent.speedStatMod + 1).ToString(),
						"/4\n"
					});
				}
				if (this.dummyAgent.statusEffects.hasTrait("Rechargeable"))
				{
					text12 = this.characterSelectStatsText[curPlayer.isPlayer - 1];
					text12.text = string.Concat(new string[]
					{
						text12.text,
						this.gc.nameDB.GetName("Strength", "Interface"),
						": ",
						this.gc.nameDB.GetName("Rechargeable", "StatusEffect"),
						"\n"
					});
				}
				else if (this.dummyAgent.statusEffects.hasTrait("CantAttack"))
				{
					text12 = this.characterSelectStatsText[curPlayer.isPlayer - 1];
					text12.text = string.Concat(new string[]
					{
						text12.text,
						this.gc.nameDB.GetName("Strength", "Interface"),
						": ",
						this.gc.nameDB.GetName("CantAttack", "StatusEffect"),
						"\n"
					});
				}
				else if (this.dummyAgent.statusEffects.hasTrait("AttacksOneDamage"))
				{
					text12 = this.characterSelectStatsText[curPlayer.isPlayer - 1];
					text12.text = string.Concat(new string[]
					{
						text12.text,
						this.gc.nameDB.GetName("Strength", "Interface"),
						": ",
						this.gc.nameDB.GetName("AttacksOneDamage", "StatusEffect"),
						"\n"
					});
				}
				else
				{
					text12 = this.characterSelectStatsText[curPlayer.isPlayer - 1];
					text12.text = string.Concat(new string[]
					{
						text12.text,
						this.gc.nameDB.GetName("Strength", "Interface"),
						": ",
						(this.dummyAgent.strengthStatMod + 1).ToString(),
						"/4\n"
					});
				}
				if (this.dummyAgent.statusEffects.hasTrait("Rechargeable"))
				{
					text12 = this.characterSelectStatsText[curPlayer.isPlayer - 1];
					text12.text = string.Concat(new string[]
					{
						text12.text,
						this.gc.nameDB.GetName("Accuracy", "Interface"),
						": ",
						this.gc.nameDB.GetName("Rechargeable", "StatusEffect"),
						"\n"
					});
				}
				else if (this.dummyAgent.statusEffects.hasTrait("CantAttack"))
				{
					text12 = this.characterSelectStatsText[curPlayer.isPlayer - 1];
					text12.text = string.Concat(new string[]
					{
						text12.text,
						this.gc.nameDB.GetName("Accuracy", "Interface"),
						": ",
						this.gc.nameDB.GetName("CantAttack", "StatusEffect"),
						"\n"
					});
				}
				else if (this.dummyAgent.statusEffects.hasTrait("AttacksOneDamage"))
				{
					text12 = this.characterSelectStatsText[curPlayer.isPlayer - 1];
					text12.text = string.Concat(new string[]
					{
						text12.text,
						this.gc.nameDB.GetName("Accuracy", "Interface"),
						": ",
						this.gc.nameDB.GetName("AttacksOneDamage", "StatusEffect"),
						"\n"
					});
				}
				else
				{
					text12 = this.characterSelectStatsText[curPlayer.isPlayer - 1];
					text12.text = string.Concat(new string[]
					{
						text12.text,
						this.gc.nameDB.GetName("Accuracy", "Interface"),
						": ",
						(this.dummyAgent.accuracyStatMod + 1).ToString(),
						"/4\n"
					});
				}
				if (this.dummyAgent.inventory.equippedSpecialAbility != null)
				{
					Text text13 = this.characterSelectStatsText[curPlayer.isPlayer - 1];
					text13.text = text13.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("SpecialAbility", "Interface") + " - </color>\n";
					text12 = this.characterSelectStatsText[curPlayer.isPlayer - 1];
					text12.text = string.Concat(new string[]
					{
						text12.text,
						"<color=cyan>",
						this.gc.nameDB.GetName(this.dummyAgent.inventory.equippedSpecialAbility.invItemName, "Item"),
						"</color>\n<color=white>",
						this.gc.nameDB.GetName(this.dummyAgent.inventory.equippedSpecialAbility.invItemName, "Description"),
						"</color>\n"
					});
				}
				if (this.dummyAgent.statusEffects.TraitList.Count > 0)
				{
					Text text14 = this.characterSelectStatsText[curPlayer.isPlayer - 1];
					text14.text = text14.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("Traits", "Interface") + " - </color>\n";
					foreach (Trait trait in this.dummyAgent.statusEffects.TraitList)
					{
						text12 = this.characterSelectStatsText[curPlayer.isPlayer - 1];
						text12.text = string.Concat(new string[]
						{
							text12.text,
							"<color=cyan>",
							this.gc.nameDB.GetName(trait.traitName, "StatusEffect"),
							"</color>\n<color=white>",
							this.gc.nameDB.GetName(trait.traitName, "Description"),
							"</color>\n"
						});
					}
				}
				bool flag9 = false;
				foreach (InvItem invItem in this.dummyAgent.inventory.InvItemList)
				{
					if (invItem.invItemName != null && invItem.invItemName != "")
					{
						flag9 = true;
					}
				}
				if (flag9)
				{
					Text text15 = this.characterSelectStatsText[curPlayer.isPlayer - 1];
					text15.text = text15.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("StartingItems", "Interface") + " - </color>\n";
					foreach (InvItem invItem2 in this.dummyAgent.inventory.InvItemList)
					{
						if (invItem2.invItemName != null && invItem2.invItemName != "")
						{
							Text text16 = this.characterSelectStatsText[curPlayer.isPlayer - 1];
							text16.text += invItem2.invItemRealName;
							if (invItem2.invItemCount > 1 && invItem2.itemType != "WeaponProjectile" && invItem2.itemType != "WeaponMelee" && !invItem2.isArmor && !invItem2.isArmorHead)
							{
								Text text17 = this.characterSelectStatsText[curPlayer.isPlayer - 1];
								text17.text = text17.text + " (" + invItem2.invItemCount.ToString() + ")\n";
							}
							else
							{
								Text text18 = this.characterSelectStatsText[curPlayer.isPlayer - 1];
								text18.text += "\n";
							}
						}
					}
				}
				if (this.dummyAgent.agentName == "Custom")
				{
					this.characterSelectDescriptionText[curPlayer.isPlayer - 1].text = this.dummyAgent.customCharacterData.characterDescription;
				}
				else
				{
					this.characterSelectDescriptionText[curPlayer.isPlayer - 1].text = this.gc.nameDB.GetName(this.dummyAgent.agentName, "Description") + "\n";
				}
				this.characterSelectQuestBigText[curPlayer.isPlayer - 1].text = this.gc.nameDB.GetName(this.dummyAgent.agentName + "_BQ", "Unlock") + "\n" + this.gc.nameDB.GetName("D_" + this.dummyAgent.agentName + "_BQ", "Unlock");
				if ((this.gc.challenges.Contains("SuperSpecialCharacters") && this.dummyAgent.oma.superSpecialAbility) || this.dummyAgent.agentName == "Cop2" || this.dummyAgent.agentName == "Guard2" || this.dummyAgent.agentName == "UpperCruster")
				{
					this.characterSelectQuestBigText[curPlayer.isPlayer - 1].text = "<color=magenta>" + this.gc.nameDB.GetName("SuperSpecialAbility", "Interface") + "</color>";
					string text19 = this.dummyAgent.agentName;
					if (text19 == "Cop2")
					{
						text19 = "Cop";
					}
					else if (text19 == "Guard2")
					{
						text19 = "Guard";
					}
					else if (text19 == "UpperCruster")
					{
						text19 = "Hobo";
					}
					Text text20 = this.characterSelectQuestBigText[curPlayer.isPlayer - 1];
					text20.text = text20.text + "\n" + this.gc.nameDB.GetName("BQC_" + text19, "Unlock");
				}
				else
				{
					string text21 = this.dummyAgent.agentName;
					bool flag10 = this.gc.unlocks.IsUnlocked(text21, "Agent");
					this.characterSelectQuestBigText[curPlayer.isPlayer - 1].text = "<color=yellow>- " + this.gc.nameDB.GetName("BigQuest", "Interface") + " -</color>";
					if (text21 == "Cop2")
					{
						text21 = "Cop";
					}
					else if (text21 == "Guard2")
					{
						text21 = "Guard";
					}
					else if (text21 == "UpperCruster")
					{
						text21 = "Hobo";
					}
					string text22 = text21;
					if (text21 == "Custom")
					{
						text22 = this.dummyAgent.bigQuest;
						flag10 = true;
					}
					string name = this.gc.nameDB.GetName(text22 + "_BQ", "Unlock");
					if (this.gc.freeVersion)
					{
						Text text23 = this.characterSelectQuestBigText[curPlayer.isPlayer - 1];
						text23.text = text23.text + "\n(" + this.gc.nameDB.GetName("SteamOnlyShort", "Interface") + ")";
					}
					else if (name.Contains("E_"))
					{
						if (text21 != "Custom")
						{
							Text text24 = this.characterSelectQuestBigText[curPlayer.isPlayer - 1];
							text24.text = text24.text + "\n(" + this.gc.nameDB.GetName("ComingSoon", "Interface") + ")";
						}
						else
						{
							this.characterSelectQuestBigText[curPlayer.isPlayer - 1].text = "";
						}
					}
					else if (!flag10)
					{
						this.characterSelectQuestBigText[curPlayer.isPlayer - 1].text = "";
					}
					else
					{
						Text text25 = this.characterSelectQuestBigText[curPlayer.isPlayer - 1];
						text25.text = text25.text + "\n<color=cyan>" + name + "</color>";
						if (this.gc.unlocks.isBigQuestCompleted(text22))
						{
							Text text26 = this.characterSelectQuestBigText[curPlayer.isPlayer - 1];
							text26.text = text26.text + "\n<color=lime>" + this.gc.nameDB.GetName("QuestCompleted", "Interface") + "</color>";
						}
						Text text27 = this.characterSelectQuestBigText[curPlayer.isPlayer - 1];
						text27.text = text27.text + "\n" + this.gc.nameDB.GetName("D_" + text22 + "_BQ", "Unlock");
					}
				}
				if (this.gc.freeVersion && !this.unlockedInFreeVersion.Contains(this.dummyAgent.agentName))
				{
					this.characterSelectStatsText[curPlayer.isPlayer - 1].text = "<color=yellow>- " + this.gc.nameDB.GetName("SteamOnlyShort", "Interface") + " - </color>\n";
				}
				else if (!this.gc.freeVersion && !this.gc.unlocks.IsUnlocked(this.dummyAgent.agentName, "Agent") && this.dummyAgent.agentName != "Custom")
				{
					this.characterSelectStatsText[curPlayer.isPlayer - 1].text = "<color=yellow>- " + this.gc.nameDB.GetName("Prerequisites", "Unlock") + " - </color>\n" + this.gc.unlocks.GetSpecialUnlockInfo(this.dummyAgent.agentName, this.gc.unlocks.GetUnlock(this.dummyAgent.agentName, "Agent"));
				}
				this.selectedInvSlot[curPlayer.isPlayer - 1] = gameObject.transform.parent.GetComponent<InvSlot>();
				if (curPlayer.controllerType == "Keyboard" || curPlayer.controllerType == "")
				{
					curPlayer.mainGUI.invInterface.selectionBoxMainTr.position = this.selectedInvSlot[curPlayer.isPlayer - 1].tr.position;
				}
				if (this.dummyAgent.agentName == "Custom")
				{
					this.curSelectedNum[curPlayer.isPlayer - 1] = this.selectedInvSlot[curPlayer.isPlayer - 1].slotNumber;
					return;
				}
			}
			else if (n == 48 && mySlotAgentType == "" && (curPlayer.controllerType != "Keyboard" || this.removingCustomCharacter))
			{
				GameObject gameObject3 = this.slotAgent[n + (curPlayer.isPlayer - 1)];
				gameObject3.transform.Find("Body").gameObject.SetActive(false);
				gameObject3.transform.Find("Head").transform.Find("Head").gameObject.SetActive(false);
				gameObject3.transform.Find("Head").transform.Find("Hair").gameObject.SetActive(false);
				gameObject3.transform.Find("Head").transform.Find("FacialHair").gameObject.SetActive(false);
				gameObject3.transform.Find("Head").transform.Find("Eyes").gameObject.SetActive(false);
				gameObject3.transform.Find("Head").transform.Find("HeadPiece").gameObject.SetActive(false);
				gameObject3.transform.Find("Arms").transform.Find("Arm1").gameObject.SetActive(false);
				gameObject3.transform.Find("Arms").transform.Find("Arm2").gameObject.SetActive(false);
				gameObject3.transform.Find("Legs").transform.Find("Leg1").gameObject.SetActive(false);
				gameObject3.transform.Find("Legs").transform.Find("Leg2").gameObject.SetActive(false);
				this.bigSlotText[curPlayer.isPlayer - 1].text = "";
				if (this.agent.mainGUI.curSelected.GetComponent<InvSlot>().slotNumber >= 32)
				{
					this.characterSelectStatsText[curPlayer.isPlayer - 1].text = this.gc.nameDB.GetName("CreateMe", "Interface");
				}
				else
				{
					this.characterSelectStatsText[curPlayer.isPlayer - 1].text = "";
				}
				this.characterSelectDescriptionText[curPlayer.isPlayer - 1].text = "";
				if (this.gc.multiplayerMode && !this.gc.sessionDataBig.passwordProtection && !this.gc.debugMode && this.agent.controllerType == "Gamepad" && this.agent.mainGUI.curSelected != null && this.agent.mainGUI.curSelected.GetComponent<InvSlot>() != null)
				{
					int slotNumber2 = this.agent.mainGUI.curSelected.GetComponent<InvSlot>().slotNumber;
					if (slotNumber2 >= 32 && this.gc.multiplayerMode && !this.gc.sessionDataBig.passwordProtection && this.gc.sessionDataBig.customCharacterSlotsDetails[slotNumber2 - 32] != null && this.gc.sessionDataBig.customCharacterSlotsDetails[slotNumber2 - 32].exceededPoints)
					{
						this.characterSelectStatsText[curPlayer.isPlayer - 1].text = "<color=orange>" + this.gc.nameDB.GetName("OnlyPasswordProtected", "Interface") + "</color>";
					}
				}
				if (this.gc.freeVersion && this.agent.controllerType == "Gamepad" && this.agent.mainGUI.curSelected != null && this.agent.mainGUI.curSelected.GetComponent<InvSlot>() != null && this.agent.mainGUI.curSelected.GetComponent<InvSlot>().slotNumber >= 32)
				{
					this.characterSelectStatsText[curPlayer.isPlayer - 1].text = string.Concat(new string[]
					{
						"<color=orange>",
						this.gc.nameDB.GetName("CharacterCreation", "Interface"),
						"\n",
						this.gc.nameDB.GetName("SteamOnly", "Interface"),
						"</color>"
					});
				}
				this.characterSelectQuestBigText[curPlayer.isPlayer - 1].text = "";
				this.selectedInvSlot[curPlayer.isPlayer - 1] = null;
				this.MakeSelectablesInteractable(curPlayer.isPlayer - 1, false);
			}
		}
	}

	public bool CanChangeBodyParts(Agent curPlayer, string bodyPart)
	{
		return !(this.curSelected[curPlayer.isPlayer - 1] == "Gorilla") && !(this.curSelected[curPlayer.isPlayer - 1] == "RobotPlayer") && !(this.curSelected[curPlayer.isPlayer - 1] == "Alien") && (!(this.curSelected[curPlayer.isPlayer - 1] == "DrugDealer") || !(bodyPart == "HairType")) && (!(this.curSelected[curPlayer.isPlayer - 1] == "Assassin") || (!(bodyPart == "HairType") && !(bodyPart == "HairColor") && !(bodyPart == "FacialHairType"))) && (!(this.curSelected[curPlayer.isPlayer - 1] == "Slavemaster") || (!(bodyPart == "HairType") && !(bodyPart == "HairColor") && !(bodyPart == "FacialHairType")));
	}

	public void ChangeHairType(string dir)
	{
		this.ChangeHairType(dir, this.gc.playerAgent);
	}

	public void ChangeHairType(string dir, Agent curPlayer)
	{
		if (this.CanChangeBodyParts(curPlayer, "HairType") && !this.choiceAccepted[curPlayer.isPlayer - 1])
		{
			int num = 0;
			GameObject gameObject = null;
			this.gc.audioHandler.PlayMust(this.agent, "MenuMove");
			string text = this.curSelected[curPlayer.isPlayer - 1];
			if (text == "Cop2")
			{
				text = "Cop";
			}
			else if (text == "Guard2")
			{
				text = "Guard";
			}
			else if (text == "UpperCruster")
			{
				text = "Hobo";
			}
			using (List<string>.Enumerator enumerator = this.slotAgentTypes.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current == text)
					{
						gameObject = this.slotAgent[num];
						break;
					}
					num++;
				}
			}
			int num2 = 0;
			using (List<string>.Enumerator enumerator = this.hairTypes.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current == this.hairType[curPlayer.isPlayer - 1, num])
					{
						this.hairType[curPlayer.isPlayer - 1, num];
						break;
					}
					num2++;
				}
			}
			if (dir == "Down")
			{
				num2++;
				if (num2 > this.hairTypes.Count - 1)
				{
					num2 = 0;
				}
			}
			else if (dir == "Up")
			{
				num2--;
				if (num2 < 0)
				{
					num2 = this.hairTypes.Count - 1;
				}
			}
			string text2 = this.hairTypes[num2];
			this.hairType[curPlayer.isPlayer - 1, num] = text2;
			if (curPlayer.isPlayer > 0)
			{
				gameObject.transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.hairDic[text2 + "S"];
			}
			gameObject.transform.Find("Head").transform.Find("Hair").gameObject.SetActive(true);
			foreach (RandomElement randomElement in this.dummyAgent.agentHitboxScript.agent.gc.scriptObject.GetComponent<RandomSelection>().randomListTableStatic["CantShowUnderHeadPiece"].elementList)
			{
				if (this.dummyAgent.inventory.defaultArmorHead != null)
				{
					if (this.dummyAgent.inventory.defaultArmorHead.cantShowHairAtAll)
					{
						gameObject.transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.gui[0];
					}
					else if (randomElement.rName == this.hairType[curPlayer.isPlayer - 1, num] && this.dummyAgent.inventory.defaultArmorHead.cantShowHair)
					{
						gameObject.transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.hairDic[text2 + "S_U"];
						break;
					}
				}
			}
			this.SetupSlotAgent(48, this.slotAgentTypes[num], curPlayer);
			return;
		}
		this.gc.audioHandler.PlayMust(this.agent, "CantDo");
	}

	public void ChangeFacialHairType(string dir)
	{
		this.ChangeFacialHairType(dir, this.gc.playerAgent);
	}

	public void ChangeFacialHairType(string dir, Agent curPlayer)
	{
		if (this.CanChangeBodyParts(curPlayer, "FacialHairType") && !this.choiceAccepted[curPlayer.isPlayer - 1])
		{
			int num = 0;
			GameObject gameObject = null;
			this.gc.audioHandler.PlayMust(this.agent, "MenuMove");
			string text = this.curSelected[curPlayer.isPlayer - 1];
			if (text == "Cop2")
			{
				text = "Cop";
			}
			else if (text == "Guard2")
			{
				text = "Guard";
			}
			else if (text == "UpperCruster")
			{
				text = "Hobo";
			}
			using (List<string>.Enumerator enumerator = this.slotAgentTypes.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current == text)
					{
						gameObject = this.slotAgent[num];
						break;
					}
					num++;
				}
			}
			int num2 = 0;
			using (List<string>.Enumerator enumerator = this.facialHairTypes.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current == this.facialHairType[curPlayer.isPlayer - 1, num])
					{
						this.facialHairType[curPlayer.isPlayer - 1, num];
						break;
					}
					num2++;
				}
			}
			if (dir == "Down")
			{
				num2++;
				if (num2 > this.facialHairTypes.Count - 1)
				{
					num2 = 0;
				}
			}
			else if (dir == "Up")
			{
				num2--;
				if (num2 < 0)
				{
					num2 = this.facialHairTypes.Count - 1;
				}
			}
			string text2 = this.facialHairTypes[num2];
			this.facialHairType[curPlayer.isPlayer - 1, num] = text2;
			gameObject.transform.Find("Head").transform.Find("FacialHair").gameObject.SetActive(true);
			if (curPlayer.isPlayer > 0)
			{
				if (text2 == "None")
				{
					gameObject.transform.Find("Head").transform.Find("FacialHair").gameObject.SetActive(false);
				}
				else
				{
					gameObject.transform.Find("Head").transform.Find("FacialHair").gameObject.SetActive(true);
					gameObject.transform.Find("Head").transform.Find("FacialHair").GetComponent<Image>().sprite = this.gr.facialHairDic[text2 + "S"];
				}
			}
			this.SetupSlotAgent(48, this.slotAgentTypes[num], curPlayer);
			return;
		}
		this.gc.audioHandler.PlayMust(this.agent, "CantDo");
	}

	public void ChangeHairColor(string dir)
	{
		this.ChangeHairColor(dir, this.gc.playerAgent);
	}

	public void ChangeHairColor(string dir, Agent curPlayer)
	{
		if (this.CanChangeBodyParts(curPlayer, "HairColor") && !this.choiceAccepted[curPlayer.isPlayer - 1])
		{
			int num = 0;
			GameObject gameObject = null;
			this.gc.audioHandler.PlayMust(this.agent, "MenuMove");
			string text = this.curSelected[curPlayer.isPlayer - 1];
			if (text == "Cop2")
			{
				text = "Cop";
			}
			else if (text == "Guard2")
			{
				text = "Guard";
			}
			else if (text == "UpperCruster")
			{
				text = "Hobo";
			}
			using (List<string>.Enumerator enumerator = this.slotAgentTypes.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current == text)
					{
						gameObject = this.slotAgent[num];
						break;
					}
					num++;
				}
			}
			int num2 = 0;
			using (List<string>.Enumerator enumerator = this.hairColors.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current == this.hairColor[curPlayer.isPlayer - 1, num])
					{
						this.hairColor[curPlayer.isPlayer - 1, num];
						break;
					}
					num2++;
				}
			}
			if (dir == "Down")
			{
				num2++;
				if (num2 > this.hairColors.Count - 1)
				{
					num2 = 0;
				}
			}
			else if (dir == "Up")
			{
				num2--;
				if (num2 < 0)
				{
					num2 = this.hairColors.Count - 1;
				}
			}
			string text2 = this.hairColors[num2];
			this.hairColor[curPlayer.isPlayer - 1, num] = text2;
			this.facialHairColor[curPlayer.isPlayer - 1, num] = text2;
			Color32 color = Color.red;
			if (text2 != null)
			{
				uint num3 = <PrivateImplementationDetails>.ComputeStringHash(text2);
				if (num3 <= 1897638649U)
				{
					if (num3 <= 721696580U)
					{
						if (num3 != 45660623U)
						{
							if (num3 == 721696580U)
							{
								if (text2 == "Black")
								{
									color = AgentHitbox.black;
								}
							}
						}
						else if (text2 == "Brown")
						{
							color = AgentHitbox.brown;
						}
					}
					else if (num3 != 851310790U)
					{
						if (num3 != 1827351814U)
						{
							if (num3 == 1897638649U)
							{
								if (text2 == "Blonde")
								{
									color = AgentHitbox.blonde;
								}
							}
						}
						else if (text2 == "White")
						{
							color = AgentHitbox.white;
						}
					}
					else if (text2 == "Grey")
					{
						color = AgentHitbox.grey;
					}
				}
				else if (num3 <= 2743015548U)
				{
					if (num3 != 1920678155U)
					{
						if (num3 != 2344092557U)
						{
							if (num3 == 2743015548U)
							{
								if (text2 == "Red")
								{
									color = AgentHitbox.red;
								}
							}
						}
						else if (text2 == "Pink")
						{
							color = AgentHitbox.pink;
						}
					}
					else if (text2 == "Orange")
					{
						color = AgentHitbox.orange;
					}
				}
				else if (num3 != 2840840028U)
				{
					if (num3 != 3062020639U)
					{
						if (num3 == 3923582957U)
						{
							if (text2 == "Blue")
							{
								color = AgentHitbox.blue;
							}
						}
					}
					else if (text2 == "Purple")
					{
						color = AgentHitbox.purple;
					}
				}
				else if (text2 == "Green")
				{
					color = AgentHitbox.green;
				}
			}
			this.hairColor32[curPlayer.isPlayer - 1, num] = color;
			this.facialHairColor32[curPlayer.isPlayer - 1, num] = color;
			if (curPlayer.isPlayer > 0)
			{
				bool flag = false;
				bool flag2 = false;
				foreach (RandomElement randomElement in this.gc.rnd.randomListTableStatic["NotHairStyles"].elementList)
				{
					if (randomElement.rName == this.hairType[curPlayer.isPlayer - 1, num])
					{
						gameObject.transform.Find("Head").transform.Find("Hair").GetComponent<Image>().color = AgentHitbox.white;
						if (this.dummyAgent.agentName != "Custom")
						{
							flag = true;
						}
						if (randomElement.rName != "Hoodie" && randomElement.rName != "AssassinMask" && randomElement.rName != "SlavemasterMask")
						{
							flag2 = true;
						}
						this.hairColor32[curPlayer.isPlayer - 1, num] = AgentHitbox.white;
						break;
					}
				}
				if (!flag)
				{
					gameObject.transform.Find("Head").transform.Find("Hair").GetComponent<Image>().color = color;
				}
				if (flag2)
				{
					gameObject.transform.Find("Head").transform.Find("Head").gameObject.SetActive(false);
					gameObject.transform.Find("Head").transform.Find("Eyes").gameObject.SetActive(false);
				}
				else
				{
					gameObject.transform.Find("Head").transform.Find("Head").gameObject.SetActive(true);
					gameObject.transform.Find("Head").transform.Find("Eyes").gameObject.SetActive(true);
				}
				gameObject.transform.Find("Head").transform.Find("FacialHair").GetComponent<Image>().color = color;
			}
			this.SetupSlotAgent(48, this.slotAgentTypes[num], curPlayer);
			return;
		}
		this.gc.audioHandler.PlayMust(this.agent, "CantDo");
	}

	public void ChangeSkinColor(string dir)
	{
		this.ChangeSkinColor(dir, this.gc.playerAgent);
	}

	public void ChangeSkinColor(string dir, Agent curPlayer)
	{
		if (this.CanChangeBodyParts(curPlayer, "SkinColor") && !this.choiceAccepted[curPlayer.isPlayer - 1])
		{
			int num = 0;
			GameObject gameObject = null;
			this.gc.audioHandler.PlayMust(this.agent, "MenuMove");
			string text = this.curSelected[curPlayer.isPlayer - 1];
			if (text == "Cop2")
			{
				text = "Cop";
			}
			else if (text == "Guard2")
			{
				text = "Guard";
			}
			else if (text == "UpperCruster")
			{
				text = "Hobo";
			}
			using (List<string>.Enumerator enumerator = this.slotAgentTypes.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current == text)
					{
						gameObject = this.slotAgent[num];
						break;
					}
					num++;
				}
			}
			int num2 = 0;
			List<string> list;
			if (this.slotAgentTypes[num] == "Zombie")
			{
				list = this.skinColorsZombie;
			}
			else
			{
				list = this.skinColors;
			}
			using (List<string>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current == this.skinColor[curPlayer.isPlayer - 1, num])
					{
						this.skinColor[curPlayer.isPlayer - 1, num];
						break;
					}
					num2++;
				}
			}
			if (dir == "Down")
			{
				num2++;
				if (num2 > list.Count - 1)
				{
					num2 = 0;
				}
			}
			else if (dir == "Up")
			{
				num2--;
				if (num2 < 0)
				{
					num2 = list.Count - 1;
				}
			}
			string text2 = list[num2];
			this.skinColor[curPlayer.isPlayer - 1, num] = text2;
			Color32 color = Color.red;
			if (text2 != null)
			{
				uint num3 = <PrivateImplementationDetails>.ComputeStringHash(text2);
				if (num3 <= 2170178597U)
				{
					if (num3 <= 2086290502U)
					{
						if (num3 <= 1055669224U)
						{
							if (num3 != 655783576U)
							{
								if (num3 == 1055669224U)
								{
									if (text2 == "PaleSkin")
									{
										color = AgentHitbox.skinPale;
									}
								}
							}
							else if (text2 == "GorillaSkin")
							{
								color = AgentHitbox.skinGorilla;
							}
						}
						else if (num3 != 1769400016U)
						{
							if (num3 == 2086290502U)
							{
								if (text2 == "ZombieSkin4")
								{
									color = AgentHitbox.skinZombie4;
								}
							}
						}
						else if (text2 == "PinkSkin")
						{
							color = AgentHitbox.skinPink;
						}
					}
					else if (num3 <= 2119845740U)
					{
						if (num3 != 2091880013U)
						{
							if (num3 == 2119845740U)
							{
								if (text2 == "ZombieSkin2")
								{
									color = AgentHitbox.skinZombie2;
								}
							}
						}
						else if (text2 == "WerewolfSkin")
						{
							color = AgentHitbox.skinWerewolf;
						}
					}
					else if (num3 != 2136623359U)
					{
						if (num3 == 2170178597U)
						{
							if (text2 == "ZombieSkin1")
							{
								color = AgentHitbox.skinZombie1;
							}
						}
					}
					else if (text2 == "ZombieSkin3")
					{
						color = AgentHitbox.skinZombie3;
					}
				}
				else if (num3 <= 3269103069U)
				{
					if (num3 <= 3080343741U)
					{
						if (num3 != 3072329842U)
						{
							if (num3 == 3080343741U)
							{
								if (text2 == "SuperPaleSkin")
								{
									color = AgentHitbox.skinSuperPale;
								}
							}
						}
						else if (text2 == "GoldSkin")
						{
							color = AgentHitbox.skinGold;
						}
					}
					else if (num3 != 3080402321U)
					{
						if (num3 == 3269103069U)
						{
							if (text2 == "MechSkin")
							{
								color = AgentHitbox.skinMech;
							}
						}
					}
					else if (text2 == "MixedSkin")
					{
						color = AgentHitbox.skinMixed;
					}
				}
				else if (num3 <= 3990898019U)
				{
					if (num3 != 3713311123U)
					{
						if (num3 == 3990898019U)
						{
							if (text2 == "WhiteSkin")
							{
								color = AgentHitbox.skinWhite;
							}
						}
					}
					else if (text2 == "LightBlackSkin")
					{
						color = AgentHitbox.skinLightBlack;
					}
				}
				else if (num3 != 4009631243U)
				{
					if (num3 == 4072484357U)
					{
						if (text2 == "BlackSkin")
						{
							color = AgentHitbox.skinBlack;
						}
					}
				}
				else if (text2 == "RobotPlayerSkin")
				{
					color = AgentHitbox.skinCopBot;
				}
			}
			this.skinColor32[curPlayer.isPlayer - 1, num] = color;
			if (curPlayer.isPlayer > 0)
			{
				if (this.slotAgentTypes[num] == "Wrestler" || this.slotAgentTypes[num] == "ShapeShifter")
				{
					gameObject.transform.Find("Body").GetComponent<Image>().color = color;
				}
				else
				{
					gameObject.transform.Find("Body").GetComponent<Image>().color = Color.white;
				}
				if (this.slotAgentTypes[num] == "ShapeShifter")
				{
					gameObject.transform.Find("Legs").transform.Find("Leg1").GetComponent<Image>().color = color;
					gameObject.transform.Find("Legs").transform.Find("Leg2").GetComponent<Image>().color = color;
				}
				else
				{
					gameObject.transform.Find("Legs").transform.Find("Leg1").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.legsColor;
					gameObject.transform.Find("Legs").transform.Find("Leg2").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.legsColor;
				}
				if (this.dummyAgent.statusEffects.hasTrait("RollerSkates"))
				{
					gameObject.transform.Find("Legs").transform.Find("Leg1").transform.Find("Footwear1").gameObject.SetActive(true);
					gameObject.transform.Find("Legs").transform.Find("Leg2").transform.Find("Footwear2").gameObject.SetActive(true);
					gameObject.transform.Find("Legs").transform.Find("Leg1").transform.Find("Footwear1").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.footwearColor;
					gameObject.transform.Find("Legs").transform.Find("Leg2").transform.Find("Footwear2").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.footwearColor;
				}
				else
				{
					gameObject.transform.Find("Legs").transform.Find("Leg1").transform.Find("Footwear1").gameObject.SetActive(false);
					gameObject.transform.Find("Legs").transform.Find("Leg2").transform.Find("Footwear2").gameObject.SetActive(false);
				}
				if (this.slotAgentTypes[num] == "ShapeShifter")
				{
					gameObject.transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().color = Color.red;
				}
				else if (this.slotAgentTypes[num] == "Zombie")
				{
					gameObject.transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().color = Color.yellow;
				}
				else
				{
					gameObject.transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.eyesColor;
				}
				string text3 = "Eyes";
				if (this.slotAgentTypes[num] == "Custom")
				{
					text3 = this.dummyAgent.customCharacterData.eyesType;
					if (text3 == "" || text3 == null)
					{
						text3 = "Eyes";
					}
				}
				else if (this.slotAgentTypes[num] == "Cannibal")
				{
					text3 = "EyesCannibal";
				}
				else if (this.slotAgentTypes[num] == "Zombie")
				{
					text3 = "EyesZombie";
				}
				if (text3 == "EyesCannibal")
				{
					gameObject.transform.Find("Head").transform.Find("Head").GetComponent<Image>().sprite = this.gr.headDic["HeadCannibal"];
					gameObject.transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().sprite = this.gr.eyesDic["EyesCannibalS"];
				}
				else if (text3 == "EyesZombie")
				{
					gameObject.transform.Find("Head").transform.Find("Head").GetComponent<Image>().sprite = this.gr.headDic["Head"];
					gameObject.transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().sprite = this.gr.eyesDic["EyesZombieS"];
				}
				else
				{
					gameObject.transform.Find("Head").transform.Find("Head").GetComponent<Image>().sprite = this.gr.headDic["Head"];
					gameObject.transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().sprite = this.gr.eyesDic[text3 + "S"];
				}
				gameObject.transform.Find("Head").transform.Find("Head").GetComponent<Image>().color = color;
				gameObject.transform.Find("Arms").transform.Find("Arm1").GetComponent<Image>().color = color;
				if (!this.dummyAgent.hasSpecialAbilityArm2)
				{
					gameObject.transform.Find("Arms").transform.Find("Arm2").GetComponent<Image>().color = color;
				}
			}
			this.SetupSlotAgent(48, this.slotAgentTypes[num], curPlayer);
			return;
		}
		this.gc.audioHandler.PlayMust(this.agent, "CantDo");
	}

	public void AcceptChoice()
	{
		if (!this.choiceAccepted[0])
		{
			this.AcceptChoice(0);
			return;
		}
		this.UnAcceptChoice(0);
	}

	public void AcceptChoice(int playerNum)
	{
		bool flag = true;
		bool flag2 = false;
		if (this.gc.multiplayerMode && !this.gc.sessionDataBig.passwordProtection && this.selectedInvSlot[0] != null && this.selectedInvSlot[0].slotNumber >= 32 && this.gc.sessionDataBig.customCharacterSlotsDetails[this.selectedInvSlot[0].slotNumber - 32] != null)
		{
			flag2 = this.gc.sessionDataBig.customCharacterSlotsDetails[this.selectedInvSlot[0].slotNumber - 32].exceededPoints;
		}
		if (flag && !this.gc.mainGUI.justClosedCharacterCreation)
		{
			if (this.selectedInvSlot[playerNum] == null)
			{
				Debug.Log("BadAccept - One");
				return;
			}
			if (!this.unlocked[this.curSelectedNum[playerNum]])
			{
				Debug.Log("BadAccept - Two");
				this.gc.audioHandler.PlayMust(this.agent, "CantDo");
				return;
			}
			if (this.selectedInvSlot[playerNum].slotNumber >= 32 && this.gc.multiplayerMode && ((flag2 && !this.gc.debugMode) || this.gc.challenges.Contains("NoCustomCharacters")))
			{
				this.gc.audioHandler.PlayMust(this.agent, "CantDo");
				return;
			}
			Debug.Log("Character Accepted: " + playerNum.ToString());
			this.choiceAccepted[playerNum] = true;
			this.justAcceptedChoice[playerNum] = true;
			if (playerNum == 0 && this.gc.playerAgent.controllerType == "Keyboard")
			{
				this.acceptButton.GetComponentInChildren<Text>().text = this.gc.nameDB.GetName("UnAccept", "Interface") + " <color=yellow>(E)</color>";
				this.blocker2.SetActive(true);
			}
			int num = this.curSelectedNum[playerNum];
			Agent playerAgent = this.gc.playerAgent;
			if (playerNum == 1)
			{
				Agent playerAgent2 = this.gc.playerAgent2;
			}
			else if (playerNum == 2)
			{
				Agent playerAgent3 = this.gc.playerAgent3;
			}
			else if (playerNum == 3)
			{
				Agent playerAgent4 = this.gc.playerAgent4;
			}
			this.gc.loadLevel.nextHairType[playerNum + 1] = this.hairType[playerNum, num];
			this.gc.loadLevel.nextHairColor[playerNum + 1] = this.hairColor[playerNum, num];
			this.gc.loadLevel.nextFacialHairColor[playerNum + 1] = this.facialHairColor[playerNum, num];
			this.gc.loadLevel.nextFacialHairType[playerNum + 1] = this.facialHairType[playerNum, num];
			this.gc.loadLevel.nextSkinColor[playerNum + 1] = this.skinColor[playerNum, num];
			this.gc.loadLevel.nextHairColor32[playerNum + 1] = this.hairColor32[playerNum, num];
			this.gc.loadLevel.nextFacialHairColor32[playerNum + 1] = this.facialHairColor32[playerNum, num];
			this.gc.loadLevel.nextSkinColor32[playerNum + 1] = this.skinColor32[playerNum, num];
			if (!this.gc.loadComplete)
			{
				this.gc.loadLevel.SetNextLevelSkinHair();
			}
			this.gc.spawnerMain.SpawnUIAnim("EquipItem", this.selectedInvSlot[playerNum].tr.position, null, this.gc.mainGUI);
			if (playerNum == 0)
			{
				this.gc.audioHandler.PlayMust(this.agent, "SelectCharacter");
			}
			else if (playerNum == 1)
			{
				this.gc.audioHandler.PlayMust(this.agent, "SelectCharacter2");
			}
			else if (playerNum == 2)
			{
				this.gc.audioHandler.PlayMust(this.agent, "SelectCharacter3");
			}
			else if (playerNum == 3)
			{
				this.gc.audioHandler.PlayMust(this.agent, "SelectCharacter4");
			}
			if (playerNum == 0)
			{
				this.gc.playerAgent.mainGUI.curSelected = this.fakeSlot.GetComponent<Selectable>();
				this.acceptBox1.SetActive(true);
				this.acceptBox1.transform.position = this.selectedInvSlot[playerNum].tr.position;
			}
			else if (playerNum == 1)
			{
				this.gc.playerAgent2.mainGUI.curSelected = this.fakeSlot.GetComponent<Selectable>();
				this.acceptBox2.SetActive(true);
				this.acceptBox2.transform.position = this.selectedInvSlot[playerNum].tr.position;
			}
			else if (playerNum == 2)
			{
				this.gc.playerAgent3.mainGUI.curSelected = this.fakeSlot.GetComponent<Selectable>();
				this.acceptBox3.SetActive(true);
				this.acceptBox3.transform.position = this.selectedInvSlot[playerNum].tr.position;
			}
			else if (playerNum == 3)
			{
				this.gc.playerAgent4.mainGUI.curSelected = this.fakeSlot.GetComponent<Selectable>();
				this.acceptBox4.SetActive(true);
				this.acceptBox4.transform.position = this.selectedInvSlot[playerNum].tr.position;
			}
			if (this.dummyAgent.agentName == "Custom")
			{
				this.gc.playerAgent.objectMult.SendChatAnnouncement("SelectedCharacterCustom", this.curSelected[0], "");
			}
			else
			{
				this.gc.playerAgent.objectMult.SendChatAnnouncement("SelectedCharacter", this.curSelected[0], "");
			}
			if (this.isChoiceAccepted())
			{
				base.StartCoroutine(this.PauseBeforeRestart());
			}
		}
	}

	public void UnAcceptChoice(int playerNum)
	{
		this.UnAcceptChoice(playerNum, true, true);
	}

	public void UnAcceptChoice(int playerNum, bool doAnnounce)
	{
		this.UnAcceptChoice(playerNum, doAnnounce, true);
	}

	public void UnAcceptChoice(int playerNum, bool doAnnounce, bool sendChatAnnouncement)
	{
		if (this.gc.playerAgent.objectMult.doingFinalCheckBeforeSceneChange)
		{
			return;
		}
		if (this.choiceAccepted[playerNum])
		{
			Debug.Log("UNACCEPTED");
			this.choiceAccepted[playerNum] = false;
			if (doAnnounce && !this.gc.levelTransitioning)
			{
				this.gc.audioHandler.PlayMust(this.agent, "HideInterface");
				if (sendChatAnnouncement)
				{
					this.gc.playerAgent.objectMult.SendChatAnnouncement("DeselectedCharacter", "", "");
				}
				if (this.gc.multiplayerMode)
				{
					this.gc.playerAgent.objectMult.CharacterSelected("");
				}
			}
			if (playerNum == 0 && this.gc.playerAgent.controllerType == "Keyboard")
			{
				this.acceptButton.GetComponentInChildren<Text>().text = this.gc.nameDB.GetName("Accept", "Interface") + " <color=yellow>(E)</color>";
				this.blocker2.SetActive(false);
			}
			if (playerNum == 0 && this.gc.playerAgent != null)
			{
				this.gc.playerAgent.mainGUI.curSelected = this.selectedInvSlot[playerNum].GetComponent<Selectable>();
				this.acceptBox1.SetActive(false);
				return;
			}
			if (playerNum == 1 && this.gc.playerAgent2 != null)
			{
				this.gc.playerAgent2.mainGUI.curSelected = this.selectedInvSlot[playerNum].GetComponent<Selectable>();
				this.acceptBox2.SetActive(false);
				return;
			}
			if (playerNum == 2 && this.gc.playerAgent3 != null)
			{
				this.gc.playerAgent3.mainGUI.curSelected = this.selectedInvSlot[playerNum].GetComponent<Selectable>();
				this.acceptBox3.SetActive(false);
				return;
			}
			if (playerNum == 3 && this.gc.playerAgent4 != null)
			{
				this.gc.playerAgent4.mainGUI.curSelected = this.selectedInvSlot[playerNum].GetComponent<Selectable>();
				this.acceptBox4.SetActive(false);
			}
		}
	}

	public bool isChoiceAccepted()
	{
		return (!this.gc.coopMode && !this.gc.fourPlayerMode && this.choiceAccepted[0]) || (this.gc.coopMode && this.choiceAccepted[0] && this.choiceAccepted[1]) || (this.gc.fourPlayerMode && this.gc.sessionDataBig.threePlayer && this.choiceAccepted[0] && this.choiceAccepted[1] && this.choiceAccepted[2]) || (this.gc.fourPlayerMode && !this.gc.sessionDataBig.threePlayer && this.choiceAccepted[0] && this.choiceAccepted[1] && this.choiceAccepted[2] && this.choiceAccepted[3]);
	}

	public IEnumerator PauseBeforeRestart()
	{
		bool stillAccepted = false;
		this.pauseCountdown = 1f;
		do
		{
			stillAccepted = this.isChoiceAccepted();
			yield return null;
		}
		while (stillAccepted && this.pauseCountdown > 0f);
		if (!this.gc.serverPlayer)
		{
			bool serverAgentChoseCharacter = false;
			bool didFirstTime = false;
			do
			{
				int i = 0;
				while (i < this.gc.playerAgentList.Count)
				{
					if (this.gc.playerAgentList[i].playerColor == 1)
					{
						Agent agent = this.gc.playerAgentList[i];
						if (agent.agentName != "" && agent.agentName != null)
						{
							serverAgentChoseCharacter = true;
							break;
						}
						break;
					}
					else
					{
						i++;
					}
				}
				if (!didFirstTime && !serverAgentChoseCharacter && this.gc.levelType != "HomeBase")
				{
					didFirstTime = true;
					if (this.gc.chatLog.scrollBar.value != 0f)
					{
						bool activeSelf = this.gc.chatLog.scrollBarGo.activeSelf;
					}
					this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatCommand");
					this.gc.chatLog.AddChatlogText(this.gc.nameDB.GetName("MultMsg_WaitingForHostToSelect", "Interface"), true);
				}
				if (!serverAgentChoseCharacter)
				{
					yield return null;
				}
			}
			while (!serverAgentChoseCharacter);
		}
		stillAccepted = this.isChoiceAccepted();
		if (stillAccepted)
		{
			if (!this.gc.mainGUI.questNotification.gameIsOver)
			{
				this.gc.playerAgent.statusEffects.Reappear();
			}
			if (this.gc.playerAgent.playerColor == 1)
			{
				this.gc.playerAgent.oma.notReadyToEnterLevel = false;
			}
			if (this.selectedInvSlot[0].slotNumber >= 32)
			{
				this.gc.sessionDataBig.customData1 = this.gc.sessionDataBig.customCharacterSlotsDetails[this.selectedInvSlot[0].slotNumber - 32];
				this.gc.sessionDataBig.newCharacter = "Custom";
				Debug.Log("Player 1 Chose Character: Custom");
			}
			else
			{
				this.gc.sessionDataBig.customData1 = null;
				this.gc.sessionDataBig.newCharacter = this.curSelected[0];
				Debug.Log("Player 1 Chose Character: " + this.gc.sessionDataBig.newCharacter);
			}
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				if (this.selectedInvSlot[1].slotNumber >= 32)
				{
					this.gc.sessionDataBig.customData2 = this.gc.sessionDataBig.customCharacterSlotsDetails[this.selectedInvSlot[1].slotNumber - 32];
					this.gc.sessionDataBig.newCharacter2 = "Custom";
					Debug.Log("Player 2 Chose Character: Custom");
				}
				else
				{
					this.gc.sessionDataBig.customData2 = null;
					this.gc.sessionDataBig.newCharacter2 = this.curSelected[1];
					Debug.Log("Player 2 Chose Character: " + this.gc.sessionDataBig.newCharacter2);
				}
				if (this.gc.fourPlayerMode)
				{
					if (this.selectedInvSlot[2].slotNumber >= 32)
					{
						this.gc.sessionDataBig.customData3 = this.gc.sessionDataBig.customCharacterSlotsDetails[this.selectedInvSlot[2].slotNumber - 32];
						this.gc.sessionDataBig.newCharacter3 = "Custom";
						Debug.Log("Player 3 Chose Character: Custom");
					}
					else
					{
						this.gc.sessionDataBig.customData3 = null;
						this.gc.sessionDataBig.newCharacter3 = this.curSelected[2];
						Debug.Log("Player 3 Chose Character: " + this.gc.sessionDataBig.newCharacter3);
					}
					if (!this.gc.sessionDataBig.threePlayer)
					{
						if (this.selectedInvSlot[3].slotNumber >= 32)
						{
							this.gc.sessionDataBig.customData4 = this.gc.sessionDataBig.customCharacterSlotsDetails[this.selectedInvSlot[3].slotNumber - 32];
							this.gc.sessionDataBig.newCharacter4 = "Custom";
							Debug.Log("Player 4 Chose Character: Custom");
						}
						else
						{
							this.gc.sessionDataBig.customData4 = null;
							this.gc.sessionDataBig.newCharacter4 = this.curSelected[3];
							Debug.Log("Player 4 Chose Character: " + this.gc.sessionDataBig.newCharacter4);
						}
					}
				}
			}
			if (!this.unlockedNewCharacters)
			{
				this.gc.sessionDataBig.CShairType = this.hairType;
				this.gc.sessionDataBig.CShairColor = this.hairColor;
				this.gc.sessionDataBig.CSfacialHairColor = this.facialHairColor;
				this.gc.sessionDataBig.CSfacialHairType = this.facialHairType;
				this.gc.sessionDataBig.CSskinColor = this.skinColor;
				this.gc.sessionDataBig.CShairColor32 = this.hairColor32;
				this.gc.sessionDataBig.CSfacialHairColor32 = this.facialHairColor32;
				this.gc.sessionDataBig.CSskinColor32 = this.skinColor32;
				this.gc.sessionDataBig.CSarmorBehindHair = this.armorBehindHair;
				this.gc.sessionDataBig.CScantShowHair = this.cantShowHair;
			}
			if (this.gc.mainGUI.doingInitialCharacterSelect)
			{
				this.gc.nonClickableGUI.gameObject.SetActive(true);
				this.gc.spawnerMain.TransformAgent(this.gc.playerAgent, this.gc.sessionDataBig.newCharacter);
				this.agent.agentHitboxScript.hasSetup = false;
				this.agent.agentHitboxScript.StartSetup2();
				this.agent.agentHitboxScript.prevDir = "";
				if (!this.gc.serverPlayer && (this.gc.levelFeeling == "Ooze" || this.gc.levelFeeling == "HarmAtIntervals"))
				{
					for (int j = 0; j < this.gc.playerAgentList.Count; j++)
					{
						if (this.gc.playerAgentList[j].playerColor == 1)
						{
							this.agent.tr.position = this.agent.FindTeleportLocation(this.gc.playerAgentList[j].tr.position, "");
						}
					}
				}
				this.gc.mainGUI.curtains.SetActive(true);
				this.gc.mainGUI.fader.SetActive(true);
				this.gc.mainGUI.curtains.GetComponent<Animator>().enabled = true;
				this.gc.mainGUI.curtains.GetComponent<Canvas>().enabled = true;
				this.gc.mainGUI.fader.GetComponent<Animator>().enabled = true;
				this.gc.mainGUI.fader.GetComponent<Canvas>().enabled = true;
				base.transform.Find("BlackBackground").gameObject.SetActive(false);
				this.gc.mainGUI.fader.GetComponent<Animator>().Play("FadedOut", -1, 0f);
				this.gc.loadLevel.SetupMore5();
				if (!this.gc.serverPlayer)
				{
					this.gc.sessionData.Store(this.gc.playerAgent.playerColor, null, false);
					this.gc.saveGame.Save();
				}
			}
			if (this.gc.sessionDataBig.mustSelectCharacter)
			{
				this.gc.sessionDataBig.mustSelectCharacter = false;
			}
			if (!this.gc.multiplayerMode)
			{
				if (this.gc.sessionDataBig.elevatorLevel != -1)
				{
					this.gc.sessionDataBig.comingFromElevator = true;
					this.gc.loadLevel.RestartGame(this.gc.sessionDataBig.elevatorLevel);
				}
				else
				{
					this.gc.loadLevel.RestartGame(1);
				}
			}
			else
			{
				this.gc.playerAgent.objectMult.CharacterSelected(this.gc.sessionDataBig.newCharacter);
				if (this.gc.serverPlayer && !this.gc.mainGUI.doingInitialCharacterSelect)
				{
					if (this.gc.sessionDataBig.elevatorLevel != -1)
					{
						this.gc.loadLevel.StartCoroutine(this.gc.loadLevel.WaitForEveryoneToSelectCharacter(this.gc.sessionDataBig.elevatorLevel));
					}
					else
					{
						this.gc.loadLevel.StartCoroutine(this.gc.loadLevel.WaitForEveryoneToSelectCharacter(1));
					}
				}
			}
			if (this.gc.mainGUI.doingInitialCharacterSelect)
			{
				this.gc.mainGUI.justClosedCharacterSelectMultiplayer = true;
				this.gc.mainGUI.doingInitialCharacterSelect = false;
				this.gc.mainGUI.HideCharacterSelect(false);
			}
		}
		yield break;
	}

	public void MoveToCosmeticChoices(int playerNum)
	{
		if (this.characterSelectStatsText[playerNum].text != "")
		{
			this.gc.audioHandler.PlayMust(this.agent, "ShowInterface");
			if (playerNum == 0)
			{
				this.lastSelected[playerNum] = this.gc.playerAgent.mainGUI.curSelected;
				if (this.lastSelectableCosmetic[playerNum] == null)
				{
					this.gc.playerAgent.mainGUI.curSelected = this.selectableHairType[playerNum];
					return;
				}
				this.gc.playerAgent.mainGUI.curSelected = this.lastSelectableCosmetic[playerNum];
				return;
			}
			else if (playerNum == 1)
			{
				this.lastSelected[playerNum] = this.gc.playerAgent2.mainGUI.curSelected;
				if (this.lastSelectableCosmetic[playerNum] == null)
				{
					this.gc.playerAgent2.mainGUI.curSelected = this.selectableHairType[playerNum];
					return;
				}
				this.gc.playerAgent2.mainGUI.curSelected = this.lastSelectableCosmetic[playerNum];
				return;
			}
			else if (playerNum == 2)
			{
				this.lastSelected[playerNum] = this.gc.playerAgent3.mainGUI.curSelected;
				if (this.lastSelectableCosmetic[playerNum] == null)
				{
					this.gc.playerAgent3.mainGUI.curSelected = this.selectableHairType[playerNum];
					return;
				}
				this.gc.playerAgent3.mainGUI.curSelected = this.lastSelectableCosmetic[playerNum];
				return;
			}
			else if (playerNum == 3)
			{
				this.lastSelected[playerNum] = this.gc.playerAgent4.mainGUI.curSelected;
				if (this.lastSelectableCosmetic[playerNum] == null)
				{
					this.gc.playerAgent4.mainGUI.curSelected = this.selectableHairType[playerNum];
					return;
				}
				this.gc.playerAgent4.mainGUI.curSelected = this.lastSelectableCosmetic[playerNum];
			}
		}
	}

	public void MoveBackFromCosmeticChoices(int playerNum)
	{
		this.gc.audioHandler.PlayMust(this.agent, "HideInterface");
		if (playerNum == 0)
		{
			this.lastSelectableCosmetic[playerNum] = this.gc.playerAgent.mainGUI.curSelected;
			this.gc.playerAgent.mainGUI.curSelected = this.lastSelected[playerNum];
			return;
		}
		if (playerNum == 1)
		{
			this.lastSelectableCosmetic[playerNum] = this.gc.playerAgent2.mainGUI.curSelected;
			this.gc.playerAgent2.mainGUI.curSelected = this.lastSelected[playerNum];
			return;
		}
		if (playerNum == 2)
		{
			this.lastSelectableCosmetic[playerNum] = this.gc.playerAgent3.mainGUI.curSelected;
			this.gc.playerAgent3.mainGUI.curSelected = this.lastSelected[playerNum];
			return;
		}
		if (playerNum == 3)
		{
			this.lastSelectableCosmetic[playerNum] = this.gc.playerAgent4.mainGUI.curSelected;
			this.gc.playerAgent4.mainGUI.curSelected = this.lastSelected[playerNum];
		}
	}

	public void RefreshSuperSpecials()
	{
		this.setSlotAgent[0] = false;
		this.SetupSlotAgent(0, this.gc.mainGUI.characterSelectScript.slotAgentTypes[0], this.gc.playerAgent);
		this.setSlotAgent[11] = false;
		this.SetupSlotAgent(11, this.gc.mainGUI.characterSelectScript.slotAgentTypes[11], this.gc.playerAgent);
		if (this.gc.dcContent)
		{
			this.setSlotAgent[29] = false;
			this.SetupSlotAgent(29, this.gc.mainGUI.characterSelectScript.slotAgentTypes[29], this.gc.playerAgent);
		}
	}

	private IEnumerator SetInstructionTextWhenPossible()
	{
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		this.settingInitialInstructionText = true;
		try
		{
			this.SetInstructionText(0);
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.SetInstructionText(1);
			}
			if (this.gc.fourPlayerMode)
			{
				this.SetInstructionText(2);
			}
			if (this.gc.fourPlayerMode && !this.gc.sessionDataBig.threePlayer)
			{
				this.SetInstructionText(3);
			}
		}
		catch
		{
		}
		this.settingInitialInstructionText = false;
		yield break;
	}

	public void SetInstructionText(int playerNum)
	{
		if (playerNum != 0 || !(this.gc.playerAgent.controllerType == "Keyboard"))
		{
			if ((this.gc.mainGUI.openedCharacterSelect || this.settingInitialInstructionText) && !this.gc.mainGUI.openedCharacterCreation)
			{
				bool flag = false;
				if (this.gc.playerAgent.mainGUI.curSelected != null && playerNum == 0 && this.gc.playerAgent.mainGUI.curSelected.GetComponent<InvSlot>() == null)
				{
					flag = true;
				}
				if (this.gc.coopMode)
				{
					if (this.gc.playerAgent2.mainGUI.curSelected != null && playerNum == 1 && this.gc.playerAgent2.mainGUI.curSelected.GetComponent<InvSlot>() == null)
					{
						flag = true;
					}
				}
				else if (this.gc.fourPlayerMode)
				{
					if (this.gc.playerAgent2.mainGUI.curSelected != null && playerNum == 1 && this.gc.playerAgent2.mainGUI.curSelected.GetComponent<InvSlot>() == null)
					{
						flag = true;
					}
					if (this.gc.playerAgent3.mainGUI.curSelected != null && playerNum == 2 && this.gc.playerAgent3.mainGUI.curSelected.GetComponent<InvSlot>() == null)
					{
						flag = true;
					}
					if (!this.gc.sessionDataBig.threePlayer && this.gc.playerAgent4.mainGUI.curSelected != null && playerNum == 3 && this.gc.playerAgent4.mainGUI.curSelected.GetComponent<InvSlot>() == null)
					{
						flag = true;
					}
				}
				if (!this.gc.fourPlayerMode || playerNum == 2 || playerNum != 3)
				{
				}
				if (this.choiceAccepted[playerNum])
				{
					this.gc.nameDB.GetName("CharacterSelectionInstr1", "Interface");
					this.instructionText1[playerNum].text = this.gc.nameDB.GetName("CharacterSelectInstr4", "Interface");
					this.instructionText2[playerNum].text = "";
					this.instructionText3[playerNum].text = "";
					this.instructionText4[playerNum].text = "";
					Vector3 localPosition = this.instructionText1[playerNum].rectTransform.localPosition;
					this.instructionText1[playerNum].rectTransform.localPosition = new Vector3(90f, 27.25f, localPosition.z);
					this.instructionTextImage1[playerNum].sprite = this.gc.playerControl.buttonA;
					if (this.gc.switchVersion)
					{
						this.instructionTextImage2[playerNum].sprite = this.gc.playerControl.buttonY;
						this.instructionTextImage3[playerNum].sprite = this.gc.playerControl.buttonX;
					}
					else
					{
						this.instructionTextImage2[playerNum].sprite = this.gc.playerControl.buttonX;
						this.instructionTextImage3[playerNum].sprite = this.gc.playerControl.buttonY;
					}
					this.instructionTextImage4[playerNum].sprite = this.gc.playerControl.buttonB;
					Vector3 localPosition2 = this.instructionTextImage1[playerNum].rectTransform.localPosition;
					Vector3 localPosition3 = this.instructionTextImage2[playerNum].rectTransform.localPosition;
					Vector3 localPosition4 = this.instructionTextImage3[playerNum].rectTransform.localPosition;
					Vector3 localPosition5 = this.instructionTextImage4[playerNum].rectTransform.localPosition;
					this.instructionTextImage2[playerNum].rectTransform.localPosition = new Vector3(localPosition2.x + 40f, localPosition2.y, localPosition3.z);
					this.instructionTextImage3[playerNum].rectTransform.localPosition = new Vector3(localPosition2.x + 80f, localPosition2.y, localPosition4.z);
					this.instructionTextImage4[playerNum].rectTransform.localPosition = new Vector3(localPosition2.x + 120f, localPosition2.y, localPosition5.z);
					this.instructionTextImage3[playerNum].gameObject.SetActive(true);
					this.instructionTextImage4[playerNum].gameObject.SetActive(true);
					return;
				}
				if (flag)
				{
					this.instructionText1[playerNum].text = this.gc.nameDB.GetName("CharacterSelectInstr5", "Interface");
					this.instructionText2[playerNum].text = "";
					this.instructionText3[playerNum].text = this.gc.nameDB.GetName("CharacterSelectInstr12", "Interface");
					this.instructionText4[playerNum].text = "";
					Vector3 localPosition6 = this.instructionText1[playerNum].rectTransform.localPosition;
					this.instructionText1[playerNum].rectTransform.localPosition = new Vector3(90f, 27.25f, localPosition6.z);
					this.instructionText3[playerNum].rectTransform.localPosition = new Vector3(143.7f, -10.75f, localPosition6.z);
					this.instructionTextImage1[playerNum].sprite = this.gc.playerControl.buttonA;
					this.instructionTextImage3[playerNum].sprite = this.gc.playerControl.buttonB;
					if (this.gc.switchVersion)
					{
						this.instructionTextImage2[playerNum].sprite = this.gc.playerControl.buttonY;
						this.instructionTextImage4[playerNum].sprite = this.gc.playerControl.buttonX;
					}
					else
					{
						this.instructionTextImage2[playerNum].sprite = this.gc.playerControl.buttonX;
						this.instructionTextImage4[playerNum].sprite = this.gc.playerControl.buttonY;
					}
					Vector3 localPosition7 = this.instructionTextImage1[playerNum].rectTransform.localPosition;
					Vector3 localPosition8 = this.instructionTextImage2[playerNum].rectTransform.localPosition;
					Vector3 localPosition9 = this.instructionTextImage3[playerNum].rectTransform.localPosition;
					Vector3 localPosition10 = this.instructionTextImage4[playerNum].rectTransform.localPosition;
					this.instructionTextImage2[playerNum].rectTransform.localPosition = new Vector3(localPosition7.x + 40f, localPosition7.y, localPosition8.z);
					this.instructionTextImage3[playerNum].rectTransform.localPosition = new Vector3(localPosition7.x + 80f, localPosition7.y, localPosition9.z);
					this.instructionTextImage4[playerNum].rectTransform.localPosition = new Vector3(localPosition7.x, localPosition7.y - 68f, localPosition10.z);
					this.instructionTextImage4[playerNum].gameObject.SetActive(true);
					return;
				}
				Agent agent = this.gc.playerAgent;
				if (playerNum == 1)
				{
					agent = this.gc.playerAgent2;
				}
				else if (playerNum == 2)
				{
					agent = this.gc.playerAgent3;
				}
				else if (playerNum == 3)
				{
					agent = this.gc.playerAgent4;
				}
				this.instructionText1[playerNum].text = this.gc.nameDB.GetName("CharacterSelectInstr6", "Interface");
				this.instructionText2[playerNum].text = this.gc.nameDB.GetName("CharacterSelectInstr7", "Interface");
				this.instructionText3[playerNum].text = this.gc.nameDB.GetName("CharacterSelectInstr10", "Interface");
				this.instructionText4[playerNum].text = this.gc.nameDB.GetName("CharacterSelectInstr8", "Interface");
				this.instructionTextImage3[playerNum].gameObject.SetActive(true);
				this.instructionTextImage4[playerNum].gameObject.SetActive(true);
				Vector3 localPosition11 = this.instructionText1[playerNum].rectTransform.localPosition;
				Vector3 localPosition12 = this.instructionText2[playerNum].rectTransform.localPosition;
				Vector3 localPosition13 = this.instructionText3[playerNum].rectTransform.localPosition;
				Vector3 localPosition14 = this.instructionText4[playerNum].rectTransform.localPosition;
				this.instructionText1[playerNum].rectTransform.localPosition = new Vector3(143.7f, 57.25f, localPosition11.z);
				this.instructionText2[playerNum].rectTransform.localPosition = new Vector3(143.7f, localPosition12.y, localPosition12.z);
				this.instructionText3[playerNum].rectTransform.localPosition = new Vector3(143.7f, -2.75f, localPosition13.z);
				this.instructionText4[playerNum].rectTransform.localPosition = new Vector3(143.7f, localPosition14.y, localPosition14.z);
				this.instructionText1[playerNum].rectTransform.sizeDelta = new Vector2(623.9f, 71f);
				this.instructionText2[playerNum].rectTransform.sizeDelta = new Vector2(623.9f, 71f);
				this.instructionText3[playerNum].rectTransform.sizeDelta = new Vector2(623.9f, 71f);
				this.instructionText4[playerNum].rectTransform.sizeDelta = new Vector2(623.9f, 71f);
				this.instructionTextImage1[playerNum].sprite = this.gc.playerControl.buttonA;
				if (this.gc.switchVersion)
				{
					this.instructionTextImage2[playerNum].sprite = this.gc.playerControl.buttonY;
					this.instructionTextImage3[playerNum].sprite = this.gc.playerControl.buttonX;
				}
				else
				{
					this.instructionTextImage2[playerNum].sprite = this.gc.playerControl.buttonX;
					this.instructionTextImage3[playerNum].sprite = this.gc.playerControl.buttonY;
				}
				this.instructionTextImage4[playerNum].sprite = this.gc.playerControl.buttonB;
				Vector3 localPosition15 = this.instructionTextImage1[playerNum].rectTransform.localPosition;
				Vector3 localPosition16 = this.instructionTextImage2[playerNum].rectTransform.localPosition;
				Vector3 localPosition17 = this.instructionTextImage3[playerNum].rectTransform.localPosition;
				Vector3 localPosition18 = this.instructionTextImage4[playerNum].rectTransform.localPosition;
				this.instructionTextImage2[playerNum].rectTransform.localPosition = new Vector3(localPosition15.x, localPosition15.y - 30f, localPosition16.z);
				this.instructionTextImage3[playerNum].rectTransform.localPosition = new Vector3(localPosition15.x, localPosition15.y - 60f, localPosition17.z);
				this.instructionTextImage4[playerNum].rectTransform.localPosition = new Vector3(localPosition15.x, localPosition15.y - 90f, localPosition18.z);
				if (((this.gc.alphasMode || this.gc.sessionDataBig.mustSelectCharacter) && this.gc.levelType == "HomeBase") || (this.gc.multiplayerMode && this.gc.loadCompleteEarly && !this.gc.loadComplete))
				{
					this.instructionText4[playerNum].text = "";
					this.instructionTextImage4[playerNum].gameObject.SetActive(false);
				}
				if (agent.mainGUI.curSelected != null)
				{
					InvSlot component = agent.mainGUI.curSelected.GetComponent<InvSlot>();
					if (component != null)
					{
						if (component.slotNumber >= 32)
						{
							if (component.characterSelectType == "" || component.characterSelectType == null)
							{
								this.instructionText1[playerNum].text = this.gc.nameDB.GetName("CreateCharacter", "Interface");
								this.instructionText2[playerNum].text = this.gc.nameDB.GetName("CreateCharacter", "Interface");
								return;
							}
							this.instructionText2[playerNum].text = this.gc.nameDB.GetName("EditCharacter", "Interface");
							return;
						}
						else if (component.characterSelectType == "" || component.characterSelectType == null)
						{
							this.instructionText1[playerNum].text = this.gc.nameDB.GetName("CharacterSelectInstr10", "Interface");
							this.instructionText2[playerNum].text = this.gc.nameDB.GetName("CharacterSelectInstr8", "Interface");
							this.instructionText3[playerNum].text = "";
							this.instructionText4[playerNum].text = "";
							if (this.gc.switchVersion)
							{
								this.instructionTextImage1[playerNum].sprite = this.gc.playerControl.buttonX;
							}
							else
							{
								this.instructionTextImage1[playerNum].sprite = this.gc.playerControl.buttonY;
							}
							this.instructionTextImage2[playerNum].sprite = this.gc.playerControl.buttonB;
							this.instructionTextImage3[playerNum].gameObject.SetActive(false);
							this.instructionTextImage4[playerNum].gameObject.SetActive(false);
						}
					}
				}
			}
			return;
		}
		if (this.choiceAccepted[playerNum])
		{
			this.instructionText1[playerNum].text = "<color=yellow>" + this.gc.nameDB.GetName("CharacterSelectInstr1", "Interface") + "</color> " + this.gc.nameDB.GetName("CharacterSelectInstr1_2", "Interface");
			this.instructionText2[playerNum].text = "";
			this.instructionText3[playerNum].text = "";
			this.instructionText4[playerNum].text = "";
			this.instructionTextImage1[playerNum].gameObject.SetActive(false);
			this.instructionTextImage2[playerNum].gameObject.SetActive(false);
			this.instructionTextImage3[playerNum].gameObject.SetActive(false);
			this.instructionTextImage4[playerNum].gameObject.SetActive(false);
			return;
		}
		this.instructionText1[playerNum].text = "<color=yellow>" + this.gc.nameDB.GetName("CharacterSelectInstr2", "Interface") + "</color> " + this.gc.nameDB.GetName("CharacterSelectInstr2_2", "Interface");
		this.instructionText2[playerNum].text = "<color=yellow>" + this.gc.nameDB.GetName("CharacterSelectInstr3", "Interface") + "</color> " + this.gc.nameDB.GetName("CharacterSelectInstr3_2", "Interface");
		this.instructionText3[playerNum].text = "<color=yellow>" + this.gc.nameDB.GetName("CharacterSelectInstr9", "Interface") + "</color> " + this.gc.nameDB.GetName("CharacterSelectInstr9_2", "Interface");
		this.instructionText4[playerNum].text = "<color=yellow>" + this.gc.nameDB.GetName("CharacterSelectInstr11", "Interface") + "</color> " + this.gc.nameDB.GetName("CharacterSelectInstr11_2", "Interface");
		this.instructionTextImage1[playerNum].gameObject.SetActive(false);
		this.instructionTextImage2[playerNum].gameObject.SetActive(false);
		this.instructionTextImage3[playerNum].gameObject.SetActive(false);
		this.instructionTextImage4[playerNum].gameObject.SetActive(false);
	}

	public void MakeSelectablesInteractable(int playerNum, bool isInteractable)
	{
		this.selectableHairType[playerNum].transform.parent.transform.Find("ButtonHairTypeDown").GetComponent<Button>().interactable = isInteractable;
		this.selectableHairType[playerNum].transform.parent.transform.Find("ButtonHairTypeUp").GetComponent<Button>().interactable = isInteractable;
		this.selectableHairColor[playerNum].transform.parent.transform.Find("ButtonHairColorDown").GetComponent<Button>().interactable = isInteractable;
		this.selectableHairColor[playerNum].transform.parent.transform.Find("ButtonHairColorUp").GetComponent<Button>().interactable = isInteractable;
		this.selectableFacialHairType[playerNum].transform.parent.transform.Find("ButtonFacialHairTypeDown").GetComponent<Button>().interactable = isInteractable;
		this.selectableFacialHairType[playerNum].transform.parent.transform.Find("ButtonFacialHairTypeUp").GetComponent<Button>().interactable = isInteractable;
		this.selectableSkinColor[playerNum].transform.parent.transform.Find("ButtonSkinColorDown").GetComponent<Button>().interactable = isInteractable;
		this.selectableSkinColor[playerNum].transform.parent.transform.Find("ButtonSkinColorUp").GetComponent<Button>().interactable = isInteractable;
	}

	private void Update()
	{
		if (!this.gc.gameEventsStarted || !this.gc.loadCompleteEarly || !this.canvas.enabled || this.justOpened)
		{
			return;
		}
		if (this.gc.menuGUI.onMenu)
		{
			return;
		}
		if (this.pauseCountdown > 0f)
		{
			this.pauseCountdown -= Time.deltaTime;
		}
		if (this.gc.chatLog.chatting)
		{
			return;
		}
		if (this.gc.mainGUI.openedCharacterCreation)
		{
			return;
		}
		if (this.gc.mainGUI.characterCreationScript.justClosed)
		{
			return;
		}
		if (this.gc.loadCompleteEarly)
		{
			this.SetInstructionText(0);
		}
		if (this.gc.playerControl.pressButtonDown("UISubmit", this.gc.playerAgent) || this.gc.playerControl.pressButtonDown("UISubmit2", this.gc.playerAgent))
		{
			if (!(this.gc.playerAgent.mainGUI.curSelected == null))
			{
				if (this.gc.playerAgent.mainGUI.curSelected.GetComponent<InvSlot>() == null)
				{
					this.MoveBackFromCosmeticChoices(0);
				}
				else
				{
					int num = 0;
					if (this.gc.playerAgent.mainGUI.curSelected.GetComponent<InvSlot>() != null)
					{
						num = this.gc.playerAgent.mainGUI.curSelected.GetComponent<InvSlot>().slotNumber;
					}
					bool flag = true;
					if (num >= 32 && (this.gc.sessionDataBig.customCharacterSlots[num - 32] == "" || this.gc.sessionDataBig.customCharacterSlots[num - 32] == null))
					{
						this.gc.mainGUI.ShowCharacterCreation(null, this.gc.playerAgent, num);
						flag = false;
					}
					if (flag)
					{
						if (!this.choiceAccepted[0])
						{
							this.AcceptChoice(0);
						}
						else
						{
							this.UnAcceptChoice(0);
						}
					}
				}
			}
		}
		else if (this.gc.playerControl.mouseButtonDown(0) && this.choiceAccepted[0] && !this.justAcceptedChoice[0])
		{
			this.UnAcceptChoice(0);
		}
		else if (this.gc.playerControl.pressButtonDown("UICancel", this.gc.playerAgent))
		{
			bool flag2 = true;
			if (this.choiceAccepted[0])
			{
				this.UnAcceptChoice(0);
				flag2 = false;
			}
			else if (this.gc.playerAgent.mainGUI.curSelected != null && this.gc.playerAgent.mainGUI.curSelected.GetComponent<InvSlot>() == null)
			{
				this.MoveBackFromCosmeticChoices(0);
				flag2 = false;
			}
			if (flag2 && !(this.gc.playerAgent.mainGUI.curSelected == this.fakeSlot.GetComponent<Selectable>()))
			{
				if (Input.GetButtonDown("Menu") && this.gc.loadCompleteEarly && (this.gc.alphasMode || this.gc.sessionDataBig.mustSelectCharacter) && this.gc.levelType == "HomeBase" && !this.gc.mainGUI.openedCharacterCreation)
				{
					this.gc.loadLevel.QuitToMainMenu("CancelFromCharacterSelect");
				}
				else if (Input.GetButtonDown("Menu") && this.gc.multiplayerMode && this.gc.loadCompleteEarly && !this.gc.loadComplete && !this.gc.mainGUI.openedCharacterCreation)
				{
					if (this.gc.sessionDataBig.multGameType == "LAN")
					{
						this.gc.loadLevel.QuitToMainMenu("CancelFromCharacterSelectMultLAN");
					}
					else if (this.gc.serverPlayer)
					{
						this.gc.loadLevel.QuitToMainMenu("CancelFromCharacterSelectMultHost");
					}
					else
					{
						this.gc.loadLevel.QuitToMainMenu("CancelFromCharacterSelectMultJoin");
					}
				}
				else
				{
					this.gc.playerAgent.mainGUI.HideCharacterSelect();
					if (this.gc.multiplayerMode && this.gc.levelType == "HomeBase")
					{
						if (this.gc.serverPlayer)
						{
							this.gc.playerAgent.objectMult.SendChatAnnouncement("NeedsMoreTime", "", "");
							this.gc.playerAgent.objectMult.CallRpcForceHideCharacterSelect();
						}
						else
						{
							this.gc.playerAgent.objectMult.CallCmdForceHideCharacterSelect();
						}
					}
				}
			}
		}
		else if (this.gc.playerControl.pressButtonDown("UIExtra", this.gc.playerAgent) && this.gc.playerAgent.controllerType != "Keyboard")
		{
			int num2 = 0;
			if (this.gc.playerAgent.mainGUI.curSelected.GetComponent<InvSlot>() != null)
			{
				num2 = this.gc.playerAgent.mainGUI.curSelected.GetComponent<InvSlot>().slotNumber;
			}
			bool flag3 = true;
			if (num2 >= 32)
			{
				this.gc.mainGUI.ShowCharacterCreation(null, this.gc.playerAgent, num2);
				flag3 = false;
			}
			if (flag3)
			{
				if (this.choiceAccepted[0])
				{
					this.UnAcceptChoice(0);
				}
				else if (this.gc.playerAgent.mainGUI.curSelected.GetComponent<InvSlot>() == null)
				{
					this.MoveBackFromCosmeticChoices(0);
				}
				else
				{
					this.MoveToCosmeticChoices(0);
				}
			}
		}
		else if (this.gc.playerControl.pressButtonDown("UIExtra2", this.gc.playerAgent))
		{
			if (this.choiceAccepted[0])
			{
				this.UnAcceptChoice(0);
			}
			else if (this.gc.playerAgent.mainGUI.curSelected.GetComponent<InvSlot>() == null)
			{
				int num3 = this.curSelectedNum[0];
				if (num3 < 32)
				{
					global::UnityEngine.Random.InitState((int)(Time.timeSinceLevelLoad * 1000f));
					this.gc.audioHandler.PlayMust(this.agent, "MenuMove");
					this.setSlotAgent[0] = false;
					this.setSlotAgent[num3] = false;
					this.resettingSlotAgent = true;
					this.SetupSlotAgent(num3, this.gc.mainGUI.characterSelectScript.slotAgentTypes[num3], this.gc.playerAgent);
					this.SetupSlotAgent(48, this.slotAgent[num3].transform.parent.GetComponent<InvSlot>().characterSelectType, this.gc.playerAgent);
					this.resettingSlotAgent = false;
				}
			}
			else
			{
				bool flag4 = false;
				global::UnityEngine.Random.InitState((int)(Time.timeSinceLevelLoad * 1000f));
				do
				{
					int num4 = global::UnityEngine.Random.Range(0, 48);
					if (this.unlocked[num4] && this.slotAgent[num4].transform.parent.GetComponent<InvSlot>() != this.selectedInvSlot[0])
					{
						flag4 = true;
						this.gc.audioHandler.PlayMust(this.agent, "MenuMove");
						this.slotAgentAnimator[0].Play("SlotAgentUp", 0, 0f);
						this.SetupSlotAgent(48, this.slotAgent[num4].transform.parent.GetComponent<InvSlot>().characterSelectType, this.gc.playerAgent);
						this.gc.playerAgent.mainGUI.curSelected = this.selectedInvSlot[0].GetComponent<Selectable>();
					}
				}
				while (!flag4);
			}
		}
		else if (this.gc.playerControl.pressButtonDown("TeleportToObjective", this.gc.playerAgent))
		{
			int num5 = this.curSelectedNum[0];
			if (num5 < 32)
			{
				global::UnityEngine.Random.InitState((int)(Time.timeSinceLevelLoad * 1000f));
				this.gc.audioHandler.PlayMust(this.agent, "MenuMove");
				this.setSlotAgent[0] = false;
				this.setSlotAgent[num5] = false;
				this.resettingSlotAgent = true;
				this.SetupSlotAgent(num5, this.gc.mainGUI.characterSelectScript.slotAgentTypes[num5], this.gc.playerAgent);
				this.SetupSlotAgent(48, this.slotAgent[num5].transform.parent.GetComponent<InvSlot>().characterSelectType, this.gc.playerAgent);
				this.resettingSlotAgent = false;
			}
		}
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			if (this.gc.loadCompleteEarly)
			{
				this.SetInstructionText(1);
			}
			if (this.gc.playerControl.pressButtonDown("UISubmit", this.gc.playerAgent2))
			{
				if (this.gc.playerAgent2.mainGUI.curSelected.GetComponent<InvSlot>() == null)
				{
					this.MoveBackFromCosmeticChoices(1);
				}
				else
				{
					int num6 = 0;
					if (this.gc.playerAgent2.mainGUI.curSelected.GetComponent<InvSlot>() != null)
					{
						num6 = this.gc.playerAgent2.mainGUI.curSelected.GetComponent<InvSlot>().slotNumber;
					}
					bool flag5 = true;
					if (num6 >= 32 && (this.gc.sessionDataBig.customCharacterSlots[num6 - 32] == "" || this.gc.sessionDataBig.customCharacterSlots[num6 - 32] == null))
					{
						this.gc.mainGUI.ShowCharacterCreation(null, this.gc.playerAgent2, num6);
						flag5 = false;
					}
					if (flag5)
					{
						if (!this.choiceAccepted[1])
						{
							this.AcceptChoice(1);
						}
						else
						{
							this.UnAcceptChoice(1);
						}
					}
				}
			}
			else if (this.gc.playerControl.pressButtonDown("UICancel", this.gc.playerAgent2))
			{
				if (this.choiceAccepted[1])
				{
					this.UnAcceptChoice(1);
				}
				else if (this.gc.playerAgent2.mainGUI.curSelected.GetComponent<InvSlot>() == null)
				{
					this.MoveBackFromCosmeticChoices(1);
				}
				else if (!(this.gc.playerAgent2.mainGUI.curSelected == this.fakeSlot.GetComponent<Selectable>()))
				{
					this.gc.playerAgent.mainGUI.HideCharacterSelect();
				}
			}
			else if (this.gc.playerControl.pressButtonDown("UIExtra", this.gc.playerAgent2))
			{
				int num7 = 0;
				if (this.gc.playerAgent2.mainGUI.curSelected.GetComponent<InvSlot>() != null)
				{
					num7 = this.gc.playerAgent2.mainGUI.curSelected.GetComponent<InvSlot>().slotNumber;
				}
				bool flag6 = true;
				if (num7 >= 32)
				{
					this.gc.mainGUI.ShowCharacterCreation(null, this.gc.playerAgent2, num7);
					flag6 = false;
				}
				if (flag6)
				{
					if (this.choiceAccepted[1])
					{
						this.UnAcceptChoice(1);
					}
					else if (this.gc.playerAgent2.mainGUI.curSelected.GetComponent<InvSlot>() == null)
					{
						this.MoveBackFromCosmeticChoices(1);
					}
					else
					{
						this.MoveToCosmeticChoices(1);
					}
				}
			}
			else if (this.gc.playerControl.pressButtonDown("UIExtra2", this.gc.playerAgent2))
			{
				if (this.choiceAccepted[1])
				{
					this.UnAcceptChoice(1);
				}
				else if (this.gc.playerAgent2.mainGUI.curSelected.GetComponent<InvSlot>() == null)
				{
					int num8 = this.curSelectedNum[1];
					if (num8 < 32)
					{
						global::UnityEngine.Random.InitState((int)(Time.timeSinceLevelLoad * 1000f));
						this.gc.audioHandler.PlayMust(this.agent, "MenuMove");
						this.setSlotAgent[1] = false;
						this.setSlotAgent[num8] = false;
						this.resettingSlotAgent = true;
						this.SetupSlotAgent(num8, this.gc.mainGUI.characterSelectScript.slotAgentTypes[num8], this.gc.playerAgent2);
						this.SetupSlotAgent(48, this.slotAgent[num8].transform.parent.GetComponent<InvSlot>().characterSelectType, this.gc.playerAgent2);
						this.resettingSlotAgent = false;
					}
				}
				else
				{
					bool flag7 = false;
					global::UnityEngine.Random.InitState((int)(Time.timeSinceLevelLoad * 1000f));
					do
					{
						int num9 = global::UnityEngine.Random.Range(0, 48);
						if (this.unlocked[num9] && this.slotAgent[num9].transform.parent.GetComponent<InvSlot>() != this.selectedInvSlot[1])
						{
							flag7 = true;
							this.gc.audioHandler.PlayMust(this.agent, "MenuMove");
							this.slotAgentAnimator[1].Play("SlotAgentUp", 0, 0f);
							this.SetupSlotAgent(48, this.slotAgent[num9].transform.parent.GetComponent<InvSlot>().characterSelectType, this.gc.playerAgent2);
							this.gc.playerAgent2.mainGUI.curSelected = this.selectedInvSlot[1].GetComponent<Selectable>();
						}
					}
					while (!flag7);
				}
			}
		}
		if (this.gc.fourPlayerMode)
		{
			if (this.gc.loadCompleteEarly)
			{
				this.SetInstructionText(2);
			}
			if (this.gc.playerControl.pressButtonDown("UISubmit", this.gc.playerAgent3))
			{
				if (this.gc.playerAgent3.mainGUI.curSelected.GetComponent<InvSlot>() == null)
				{
					this.MoveBackFromCosmeticChoices(2);
				}
				else
				{
					int num10 = 0;
					if (this.gc.playerAgent3.mainGUI.curSelected.GetComponent<InvSlot>() != null)
					{
						num10 = this.gc.playerAgent3.mainGUI.curSelected.GetComponent<InvSlot>().slotNumber;
					}
					bool flag8 = true;
					if (num10 >= 32 && (this.gc.sessionDataBig.customCharacterSlots[num10 - 32] == "" || this.gc.sessionDataBig.customCharacterSlots[num10 - 32] == null))
					{
						this.gc.mainGUI.ShowCharacterCreation(null, this.gc.playerAgent3, num10);
						flag8 = false;
					}
					if (flag8)
					{
						if (!this.choiceAccepted[2])
						{
							this.AcceptChoice(2);
						}
						else
						{
							this.UnAcceptChoice(2);
						}
					}
				}
			}
			else if (this.gc.playerControl.pressButtonDown("UICancel", this.gc.playerAgent3))
			{
				if (this.choiceAccepted[2])
				{
					this.UnAcceptChoice(2);
				}
				else if (this.gc.playerAgent3.mainGUI.curSelected.GetComponent<InvSlot>() == null)
				{
					this.MoveBackFromCosmeticChoices(2);
				}
				else if (!(this.gc.playerAgent3.mainGUI.curSelected == this.fakeSlot.GetComponent<Selectable>()))
				{
					this.gc.playerAgent.mainGUI.HideCharacterSelect();
				}
			}
			else if (this.gc.playerControl.pressButtonDown("UIExtra", this.gc.playerAgent3))
			{
				int num11 = 0;
				if (this.gc.playerAgent3.mainGUI.curSelected.GetComponent<InvSlot>() != null)
				{
					num11 = this.gc.playerAgent3.mainGUI.curSelected.GetComponent<InvSlot>().slotNumber;
				}
				bool flag9 = true;
				if (num11 >= 32)
				{
					this.gc.mainGUI.ShowCharacterCreation(null, this.gc.playerAgent3, num11);
					flag9 = false;
				}
				if (flag9)
				{
					if (this.choiceAccepted[2])
					{
						this.UnAcceptChoice(2);
					}
					else if (this.gc.playerAgent3.mainGUI.curSelected.GetComponent<InvSlot>() == null)
					{
						this.MoveBackFromCosmeticChoices(2);
					}
					else
					{
						this.MoveToCosmeticChoices(2);
					}
				}
			}
			else if (this.gc.playerControl.pressButtonDown("UIExtra2", this.gc.playerAgent3))
			{
				if (this.choiceAccepted[2])
				{
					this.UnAcceptChoice(2);
				}
				else if (this.gc.playerAgent3.mainGUI.curSelected.GetComponent<InvSlot>() == null)
				{
					int num12 = this.curSelectedNum[2];
					if (num12 < 32)
					{
						global::UnityEngine.Random.InitState((int)(Time.timeSinceLevelLoad * 1000f));
						this.gc.audioHandler.PlayMust(this.agent, "MenuMove");
						this.setSlotAgent[2] = false;
						this.setSlotAgent[num12] = false;
						this.resettingSlotAgent = true;
						this.SetupSlotAgent(num12, this.gc.mainGUI.characterSelectScript.slotAgentTypes[num12], this.gc.playerAgent3);
						this.SetupSlotAgent(48, this.slotAgent[num12].transform.parent.GetComponent<InvSlot>().characterSelectType, this.gc.playerAgent3);
						this.resettingSlotAgent = false;
					}
				}
				else
				{
					bool flag10 = false;
					global::UnityEngine.Random.InitState((int)(Time.timeSinceLevelLoad * 1000f));
					do
					{
						int num13 = global::UnityEngine.Random.Range(0, 48);
						if (this.unlocked[num13] && this.slotAgent[num13].transform.parent.GetComponent<InvSlot>() != this.selectedInvSlot[2])
						{
							flag10 = true;
							this.gc.audioHandler.PlayMust(this.agent, "MenuMove");
							this.slotAgentAnimator[2].Play("SlotAgentUp", 0, 0f);
							this.SetupSlotAgent(48, this.slotAgent[num13].transform.parent.GetComponent<InvSlot>().characterSelectType, this.gc.playerAgent3);
							this.gc.playerAgent3.mainGUI.curSelected = this.selectedInvSlot[2].GetComponent<Selectable>();
						}
					}
					while (!flag10);
				}
			}
		}
		if (this.gc.fourPlayerMode && !this.gc.sessionDataBig.threePlayer)
		{
			if (this.gc.loadCompleteEarly)
			{
				this.SetInstructionText(3);
			}
			if (this.gc.playerControl.pressButtonDown("UISubmit", this.gc.playerAgent4))
			{
				if (this.gc.playerAgent4.mainGUI.curSelected.GetComponent<InvSlot>() == null)
				{
					this.MoveBackFromCosmeticChoices(3);
				}
				else
				{
					int num14 = 0;
					if (this.gc.playerAgent4.mainGUI.curSelected.GetComponent<InvSlot>() != null)
					{
						num14 = this.gc.playerAgent4.mainGUI.curSelected.GetComponent<InvSlot>().slotNumber;
					}
					bool flag11 = true;
					if (num14 >= 32 && (this.gc.sessionDataBig.customCharacterSlots[num14 - 32] == "" || this.gc.sessionDataBig.customCharacterSlots[num14 - 32] == null))
					{
						this.gc.mainGUI.ShowCharacterCreation(null, this.gc.playerAgent4, num14);
						flag11 = false;
					}
					if (flag11)
					{
						if (!this.choiceAccepted[3])
						{
							this.AcceptChoice(3);
						}
						else
						{
							this.UnAcceptChoice(3);
						}
					}
				}
			}
			else if (this.gc.playerControl.pressButtonDown("UICancel", this.gc.playerAgent4))
			{
				if (this.choiceAccepted[3])
				{
					this.UnAcceptChoice(3);
				}
				else if (this.gc.playerAgent4.mainGUI.curSelected.GetComponent<InvSlot>() == null)
				{
					this.MoveBackFromCosmeticChoices(3);
				}
				else if (!(this.gc.playerAgent4.mainGUI.curSelected == this.fakeSlot.GetComponent<Selectable>()))
				{
					this.gc.playerAgent.mainGUI.HideCharacterSelect();
				}
			}
			else if (this.gc.playerControl.pressButtonDown("UIExtra", this.gc.playerAgent4))
			{
				int num15 = 0;
				if (this.gc.playerAgent4.mainGUI.curSelected.GetComponent<InvSlot>() != null)
				{
					num15 = this.gc.playerAgent4.mainGUI.curSelected.GetComponent<InvSlot>().slotNumber;
				}
				bool flag12 = true;
				if (num15 >= 32)
				{
					this.gc.mainGUI.ShowCharacterCreation(null, this.gc.playerAgent4, num15);
					flag12 = false;
				}
				if (flag12)
				{
					if (this.choiceAccepted[3])
					{
						this.UnAcceptChoice(3);
					}
					else if (this.gc.playerAgent4.mainGUI.curSelected.GetComponent<InvSlot>() == null)
					{
						this.MoveBackFromCosmeticChoices(3);
					}
					else
					{
						this.MoveToCosmeticChoices(3);
					}
				}
			}
			else if (this.gc.playerControl.pressButtonDown("UIExtra2", this.gc.playerAgent4))
			{
				if (this.choiceAccepted[3])
				{
					this.UnAcceptChoice(3);
				}
				else if (this.gc.playerAgent4.mainGUI.curSelected.GetComponent<InvSlot>() == null)
				{
					int num16 = this.curSelectedNum[3];
					if (num16 < 32)
					{
						global::UnityEngine.Random.InitState((int)(Time.timeSinceLevelLoad * 1000f));
						this.gc.audioHandler.PlayMust(this.agent, "MenuMove");
						this.setSlotAgent[3] = false;
						this.setSlotAgent[num16] = false;
						this.resettingSlotAgent = true;
						this.SetupSlotAgent(num16, this.gc.mainGUI.characterSelectScript.slotAgentTypes[num16], this.gc.playerAgent4);
						this.SetupSlotAgent(48, this.slotAgent[num16].transform.parent.GetComponent<InvSlot>().characterSelectType, this.gc.playerAgent4);
						this.resettingSlotAgent = false;
					}
				}
				else
				{
					bool flag13 = false;
					global::UnityEngine.Random.InitState((int)(Time.timeSinceLevelLoad * 1000f));
					do
					{
						int num17 = global::UnityEngine.Random.Range(0, 48);
						if (this.unlocked[num17] && this.slotAgent[num17].transform.parent.GetComponent<InvSlot>() != this.selectedInvSlot[3])
						{
							flag13 = true;
							this.gc.audioHandler.PlayMust(this.agent, "MenuMove");
							this.slotAgentAnimator[3].Play("SlotAgentUp", 0, 0f);
							this.SetupSlotAgent(48, this.slotAgent[num17].transform.parent.GetComponent<InvSlot>().characterSelectType, this.gc.playerAgent4);
							this.gc.playerAgent4.mainGUI.curSelected = this.selectedInvSlot[3].GetComponent<Selectable>();
						}
					}
					while (!flag13);
				}
			}
		}
		this.justAcceptedChoice[0] = false;
		this.justAcceptedChoice[1] = false;
	}
}
