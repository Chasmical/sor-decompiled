using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Vectrosity;

public class QuestSlot : MonoBehaviour
{
	private GameController gc;

	public GameResources gr;

	public GameObject go;

	public InvInterface invInterface;

	public Agent agent;

	public Quest quest;

	public Quests quests;

	public Image questBackground;

	public Image questColorIndicator;

	public Transform questColorIndicatorTr;

	public CanvasGroup canvasGroup;

	public Image panelEdges;

	public Text questTitle;

	public Text questDescription;

	public Text questInstruction1;

	public Text questInstruction2;

	public Text questInstruction3;

	public Image questImage1;

	public Image questImage2;

	public Image questImage3;

	public InvSlot fakeSlot;

	public InvSlot questInstructionItem1;

	public GameObject questInstructionItem1Go;

	public InvSlot questInstructionItem2;

	public GameObject questInstructionItem2Go;

	public Text questStartingItems;

	public InvSlot questStartingItem1;

	public GameObject questStartingItem1Go;

	public InvSlot questStartingItem2;

	public GameObject questStartingItem2Go;

	public Text questRewards;

	public InvSlot questReward1;

	public GameObject questReward1Go;

	public InvSlot questReward2;

	public GameObject questReward2Go;

	public GameObject[] slotAgent;

	public bool[] setSlotAgent;

	public Text questStatus;

	public Text buttonText;

	public Button questActionButton;

	public Image questActionButtonImage;

	public GameObject questActionButtonGo;

	public GameObject questActionButtonReplacementTextGo;

	public Text questActionButtonReplacementText;

	public Text instructionText;

	public Text optionalText;

	public List<ChooseQuestButton> chooseQuestButtonList = new List<ChooseQuestButton>();

	public Quest myQuest;

	public QuestSheet questSheet;

	public List<VectorLine> questLines = new List<VectorLine>();

	public Material lineMaterial;

	public Texture lineTexture;

	public string slotColor;

	public Color32 blueBackground;

	public Color32 purpleBackground;

	public Color32 redBackground;

	public Color32 yellowBackground;

	public Color32 orangeBackground;

	public List<InvSlot> invSlots = new List<InvSlot>();

	public List<GameObject> questLineObjects = new List<GameObject>();

	private void Start()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.go = base.gameObject;
		this.quests = this.gc.scriptObject.GetComponent<Quests>();
		this.questSheet = base.transform.parent.GetComponent<QuestSheet>();
		this.invInterface = GameObject.FindGameObjectWithTag("Inventory").GetComponent<InvInterface>();
		this.agent = this.gc.playerAgent;
		this.quest = null;
		this.myQuest = null;
		this.questBackground = base.transform.Find("QuestBackground").GetComponent<Image>();
		this.questColorIndicator = base.transform.Find("QuestColorIndicator").GetComponent<Image>();
		this.questColorIndicatorTr = this.questColorIndicator.transform;
		this.questColorIndicatorTr.SetParent(this.questSheet.transform.Find("LineObjectNest").transform);
		this.canvasGroup = base.GetComponent<CanvasGroup>();
		this.questTitle = base.transform.Find("QuestTitle").GetComponent<Text>();
		this.questDescription = base.transform.Find("QuestDescription").GetComponent<Text>();
		this.fakeSlot = base.transform.Find("FakeSlot").GetComponent<InvSlot>();
		this.panelEdges = base.transform.Find("PanelEdges").GetComponent<Image>();
		this.questInstruction1 = base.transform.Find("QuestInstruction1").GetComponent<Text>();
		this.questInstruction2 = base.transform.Find("QuestInstruction2").GetComponent<Text>();
		this.questInstruction3 = base.transform.Find("QuestInstruction3").GetComponent<Text>();
		this.questImage1 = base.transform.Find("QuestImage1").GetComponent<Image>();
		this.questImage2 = base.transform.Find("QuestImage2").GetComponent<Image>();
		this.questImage3 = base.transform.Find("QuestImage3").GetComponent<Image>();
		this.questInstructionItem1 = base.transform.Find("QuestInstructionItem1").GetComponent<InvSlot>();
		this.invSlots.Add(this.questInstructionItem1);
		this.gc.mainGUI.AllSlots.Add(this.questInstructionItem1);
		this.questInstructionItem1Go = base.transform.Find("QuestInstructionItem1").gameObject;
		this.questInstructionItem1.slotType = "QuestItem";
		this.questInstructionItem1.slotTypeQuestItem = true;
		this.questInstructionItem2 = base.transform.Find("QuestInstructionItem2").GetComponent<InvSlot>();
		this.invSlots.Add(this.questInstructionItem2);
		this.gc.mainGUI.AllSlots.Add(this.questInstructionItem2);
		this.questInstructionItem2Go = base.transform.Find("QuestInstructionItem2").gameObject;
		this.questInstructionItem2.slotType = "QuestItem";
		this.questInstructionItem2.slotTypeQuestItem = true;
		this.optionalText = base.transform.Find("OptionalText").GetComponent<Text>();
		this.questStartingItems = base.transform.Find("QuestStartingItems").GetComponent<Text>();
		this.questStartingItem1 = base.transform.Find("QuestStartingItem1").GetComponent<InvSlot>();
		this.invSlots.Add(this.questStartingItem1);
		this.gc.mainGUI.AllSlots.Add(this.questStartingItem1);
		this.questStartingItem1Go = base.transform.Find("QuestStartingItem1").gameObject;
		this.questStartingItem1.slotType = "QuestItem";
		this.questStartingItem1.slotTypeQuestItem = true;
		this.questStartingItem2 = base.transform.Find("QuestStartingItem2").GetComponent<InvSlot>();
		this.invSlots.Add(this.questInstructionItem2);
		this.gc.mainGUI.AllSlots.Add(this.questStartingItem2);
		this.questStartingItem2Go = base.transform.Find("QuestStartingItem2").gameObject;
		this.questStartingItem2.slotType = "QuestItem";
		this.questStartingItem2.slotTypeQuestItem = true;
		this.questRewards = base.transform.Find("QuestRewards").GetComponent<Text>();
		this.questReward1 = base.transform.Find("QuestReward1").GetComponent<InvSlot>();
		this.invSlots.Add(this.questReward1);
		this.gc.mainGUI.AllSlots.Add(this.questReward1);
		this.questReward1Go = base.transform.Find("QuestReward1").gameObject;
		this.questReward1.slotType = "QuestItem";
		this.questReward1.slotTypeQuestItem = true;
		this.questReward2 = base.transform.Find("QuestReward2").GetComponent<InvSlot>();
		this.invSlots.Add(this.questReward2);
		this.gc.mainGUI.AllSlots.Add(this.questReward2);
		this.questReward2Go = base.transform.Find("QuestReward2").gameObject;
		this.questReward2.slotType = "QuestItem";
		this.questReward2.slotTypeQuestItem = true;
		this.questStatus = base.transform.Find("QuestStatus").GetComponent<Text>();
		this.buttonText = base.transform.Find("QuestActionButton").transform.GetChild(0).GetComponent<Text>();
		this.questActionButton = base.transform.Find("QuestActionButton").GetComponent<Button>();
		this.questActionButtonGo = base.transform.Find("QuestActionButton").gameObject;
		this.questActionButtonImage = this.questActionButtonGo.transform.Find("ButtonImage").GetComponent<Image>();
		this.questActionButtonReplacementTextGo = base.transform.Find("QuestActionButtonReplacementText").gameObject;
		this.questActionButtonReplacementText = this.questActionButtonReplacementTextGo.GetComponent<Text>();
		this.questActionButtonReplacementTextGo.SetActive(false);
		this.blueBackground = new Color32(0, 36, 36, 180);
		this.purpleBackground = new Color32(36, 0, 36, 180);
		this.redBackground = new Color32(36, 0, 0, 180);
		this.yellowBackground = new Color32(36, 36, 0, 180);
		this.orangeBackground = new Color32(36, 36, 0, 180);
		this.slotAgent = new GameObject[2];
		this.setSlotAgent = new bool[2];
		this.questRewards.text = this.gc.nameDB.GetName("Reward", "Interface");
		if (base.name == "QuestSlot4")
		{
			this.optionalText.text = this.gc.nameDB.GetName("Optional", "Interface");
		}
		else
		{
			this.optionalText.gameObject.SetActive(false);
		}
		this.slotAgent[0] = global::UnityEngine.Object.Instantiate<GameObject>(this.invInterface.slotAgent, this.questImage1.transform);
		this.slotAgent[0].transform.position = this.questImage1.transform.position;
		this.slotAgent[0].transform.localScale = new Vector3(1f, 1f, 1f);
		this.slotAgent[0].gameObject.SetActive(true);
		this.slotAgent[1] = global::UnityEngine.Object.Instantiate<GameObject>(this.invInterface.slotAgent, this.questImage2.transform);
		this.slotAgent[1].transform.position = this.questImage2.transform.position;
		this.slotAgent[1].transform.localScale = new Vector3(1f, 1f, 1f);
		this.slotAgent[1].gameObject.SetActive(true);
		this.HideSlotAgent();
	}

	public void RealStartB()
	{
		this.agent = this.gc.playerAgent;
		this.quest = null;
		this.myQuest = null;
		this.HideSlotAgent();
		this.questRewards.text = this.gc.nameDB.GetName("Reward", "Interface");
	}

	public void UpdateQuest()
	{
		if (this.questSheet.otherAgent != null && this.myQuest != null)
		{
			this.canvasGroup.alpha = 0.25f;
		}
		else
		{
			this.canvasGroup.alpha = 1f;
		}
		if (this.quest != null && this.quest == this.questSheet.questSlot[3].quest)
		{
			this.canvasGroup.alpha = 1f;
		}
		bool flag;
		if (this.questSheet.otherAgent != null && this.myQuest == null)
		{
			if (this.questSheet.otherAgent.questGiverQuest != null)
			{
				this.quest = this.questSheet.otherAgent.questGiverQuest;
			}
			else if (this.questSheet.otherAgent.questEnderQuest != null)
			{
				this.quest = this.questSheet.otherAgent.questEnderQuest;
			}
			flag = true;
		}
		else if (this.myQuest != null)
		{
			this.quest = this.myQuest;
			flag = true;
		}
		else
		{
			flag = false;
		}
		if (this.quest != null)
		{
			if (this.quest.questStatus == "Done" || this.quest.questStatus == "Failed" || (this.quest != this.questSheet.questSlot[3].quest && this.questSheet.otherAgent != null))
			{
				this.canvasGroup.alpha = 0.25f;
			}
			else
			{
				this.canvasGroup.alpha = 1f;
			}
		}
		if (this.questColorIndicator.sprite == null && this.gc.loadComplete && this.quest != null)
		{
			if (this.quest == this.questSheet.questSlot[0].quest)
			{
				this.questColorIndicator.sprite = this.gr.minimapImages[6];
				this.slotColor = "Red";
				this.panelEdges.color = Color.red;
				this.questBackground.color = this.redBackground;
			}
			else if (this.quest == this.questSheet.questSlot[1].quest)
			{
				this.questColorIndicator.sprite = this.gr.minimapImages[8];
				this.slotColor = "Blue";
				this.panelEdges.color = Color.cyan;
				this.questBackground.color = this.blueBackground;
			}
			else if (this.quest == this.questSheet.questSlot[2].quest)
			{
				this.questColorIndicator.sprite = this.gr.minimapImages[9];
				this.slotColor = "Magenta";
				this.panelEdges.color = Color.magenta;
				this.questBackground.color = this.purpleBackground;
			}
			else if (this.quest == this.questSheet.questSlot[3].quest)
			{
				this.questColorIndicator.sprite = this.gr.minimapImages[7];
				this.questColorIndicator.transform.localPosition = new Vector3(-this.questColorIndicator.transform.localPosition.x, this.questColorIndicator.transform.localPosition.y, this.questColorIndicator.transform.localPosition.z);
				this.slotColor = "Yellow";
				this.panelEdges.color = Color.yellow;
				this.questBackground.color = this.yellowBackground;
			}
		}
		if (flag)
		{
			this.questBackground.enabled = true;
			this.panelEdges.enabled = true;
			this.questColorIndicator.enabled = true;
			this.questTitle.text = "DESCRIPTION:\n";
			if (this.quest == this.questSheet.questSlot[3].quest)
			{
				this.optionalText.text = this.gc.nameDB.GetName("Optional", "Interface");
			}
			string questType = this.quest.questType;
			if (questType != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(questType);
				if (num <= 1230354862U)
				{
					if (num <= 740927535U)
					{
						if (num <= 321077238U)
						{
							if (num != 24605961U)
							{
								if (num == 321077238U)
								{
									if (questType == "DestroyAndRetrieve")
									{
										this.questInstruction1.text = this.gc.nameDB.GetName("Destroy", "Interface") + ":";
										this.questInstruction2.text = this.gc.nameDB.GetName("Retrieve", "Interface") + ":";
										this.questImage1.sprite = this.quest.targetObjectSprite;
										this.questInstructionItem1.slotObject = (ObjectReal)this.quest.questTarget1;
										this.questInstructionItem1.slotObjectType = "Object";
										this.questInstructionItem2.slotObject = null;
										this.questInstructionItem1.item = null;
										this.questInstructionItem2.item = this.quest.targetItem;
										this.questInstruction1.enabled = true;
										this.questInstruction2.enabled = true;
										this.questInstruction3.enabled = false;
										this.questImage1.enabled = true;
										this.questImage2.enabled = false;
										this.questImage3.enabled = false;
										if (!this.questInstructionItem1Go.activeSelf)
										{
											this.questInstructionItem1Go.SetActive(true);
										}
										if (!this.questInstructionItem2Go.activeSelf)
										{
											this.questInstructionItem2Go.SetActive(true);
										}
									}
								}
							}
							else if (questType == "PlantItem")
							{
								this.questInstruction1.text = this.gc.nameDB.GetName("PlantItem", "Interface") + ":";
								this.questInstruction2.text = this.gc.nameDB.GetName("In", "Interface") + ":";
								this.questInstructionItem1.item = this.quest.startingItem1;
								this.questInstructionItem1.slotObjectType = "Item";
								this.questInstructionItem1.slotObject = null;
								this.questImage2.sprite = this.quest.targetObjectSprite;
								this.questInstructionItem2.slotObject = (ObjectReal)this.quest.questTarget1;
								this.questInstructionItem2.slotObjectType = "Object";
								this.questInstructionItem2.item = null;
								this.questInstruction1.enabled = true;
								this.questInstruction2.enabled = true;
								this.questInstruction3.enabled = false;
								this.questImage1.enabled = false;
								this.questImage2.enabled = true;
								this.questImage3.enabled = false;
								if (!this.questInstructionItem1Go.activeSelf)
								{
									this.questInstructionItem1Go.SetActive(true);
								}
								if (!this.questInstructionItem2Go.activeSelf)
								{
									this.questInstructionItem2Go.SetActive(true);
								}
							}
						}
						else if (num != 637477804U)
						{
							if (num != 737074361U)
							{
								if (num == 740927535U)
								{
									if (questType == "UseAll")
									{
										this.questInstruction1.text = this.gc.nameDB.GetName("UseAll", "Interface") + ":";
										this.questImage1.sprite = this.quest.targetObjectSprite;
										this.questInstructionItem1.slotObject = (ObjectReal)this.quest.questTarget1;
										this.questInstructionItem1.slotObjectType = "Object";
										this.questInstructionItem2.slotObject = null;
										this.questInstructionItem1.item = null;
										this.questInstruction1.enabled = true;
										this.questInstruction2.enabled = false;
										this.questInstruction3.enabled = false;
										this.questImage1.enabled = true;
										this.questImage2.enabled = false;
										this.questImage3.enabled = false;
										if (!this.questInstructionItem1Go.activeSelf)
										{
											this.questInstructionItem1Go.SetActive(true);
										}
										if (this.questInstructionItem2Go.activeSelf)
										{
											this.questInstructionItem2Go.SetActive(false);
										}
									}
								}
							}
							else if (questType == "Kill")
							{
								this.questInstruction1.text = this.gc.nameDB.GetName("Kill", "Interface") + ":";
								this.questInstructionItem1.item = null;
								this.SetupSlotAgent(0);
								this.questInstruction1.enabled = true;
								this.questInstruction2.enabled = false;
								this.questInstruction3.enabled = false;
								this.questImage1.enabled = false;
								this.questImage2.enabled = false;
								this.questImage3.enabled = false;
								if (!this.questInstructionItem1Go.activeSelf)
								{
									this.questInstructionItem1Go.SetActive(true);
								}
								if (this.questInstructionItem2Go.activeSelf)
								{
									this.questInstructionItem2Go.SetActive(false);
								}
								this.questInstructionItem1.slotObject = null;
								this.questInstructionItem2.slotObject = null;
							}
						}
						else if (questType == "Rescue")
						{
							this.questInstruction1.text = this.gc.nameDB.GetName("Rescue", "Interface") + ":";
							this.questInstructionItem1.item = null;
							this.SetupSlotAgent(0);
							this.questInstruction1.enabled = true;
							this.questInstruction2.enabled = false;
							this.questInstruction3.enabled = false;
							this.questImage1.enabled = false;
							this.questImage2.enabled = false;
							this.questImage3.enabled = false;
							if (!this.questInstructionItem1Go.activeSelf)
							{
								this.questInstructionItem1Go.SetActive(true);
							}
							if (this.questInstructionItem2Go.activeSelf)
							{
								this.questInstructionItem2Go.SetActive(false);
							}
							this.questInstructionItem1.slotObject = null;
							this.questInstructionItem2.slotObject = null;
						}
					}
					else if (num <= 778721476U)
					{
						if (num != 748805737U)
						{
							if (num == 778721476U)
							{
								if (questType == "DestroyAll")
								{
									this.questInstruction1.text = this.gc.nameDB.GetName("DestroyAll", "Interface") + ":";
									this.questImage1.sprite = this.quest.targetObjectSprite;
									this.questInstructionItem1.slotObject = (ObjectReal)this.quest.questTarget1;
									this.questInstructionItem1.slotObjectType = "Object";
									this.questInstructionItem2.slotObject = null;
									this.questInstructionItem1.item = null;
									this.questInstruction1.enabled = true;
									this.questInstruction2.enabled = false;
									this.questInstruction3.enabled = false;
									this.questImage1.enabled = true;
									this.questImage2.enabled = false;
									this.questImage3.enabled = false;
									if (!this.questInstructionItem1Go.activeSelf)
									{
										this.questInstructionItem1Go.SetActive(true);
									}
									if (this.questInstructionItem2Go.activeSelf)
									{
										this.questInstructionItem2Go.SetActive(false);
									}
								}
							}
						}
						else if (questType == "Retrieve")
						{
							this.questInstruction1.text = this.gc.nameDB.GetName("Retrieve", "Interface") + ":";
							this.questInstruction2.text = this.gc.nameDB.GetName("From", "Interface") + ":";
							this.questInstructionItem1.item = this.quest.targetItem;
							this.questImage2.sprite = this.quest.targetObjectSprite;
							this.questInstructionItem1.slotObject = null;
							this.questInstructionItem2.slotObject = (ObjectReal)this.quest.questTarget1;
							this.questInstructionItem2.slotObjectType = "Object";
							this.questInstructionItem2.item = null;
							this.questInstruction1.enabled = true;
							this.questInstruction2.enabled = true;
							this.questInstruction3.enabled = false;
							this.questImage1.enabled = false;
							this.questImage2.enabled = true;
							this.questImage3.enabled = false;
							if (!this.questInstructionItem1Go.activeSelf)
							{
								this.questInstructionItem1Go.SetActive(true);
							}
							if (!this.questInstructionItem2Go.activeSelf)
							{
								this.questInstructionItem2Go.SetActive(true);
							}
						}
					}
					else if (num != 915147270U)
					{
						if (num != 1172247267U)
						{
							if (num == 1230354862U)
							{
								if (questType == "Deliver")
								{
									this.questInstruction1.text = this.gc.nameDB.GetName("Deliver", "Interface") + ":";
									this.questInstruction2.text = this.gc.nameDB.GetName("To", "Interface") + ":";
									this.questInstructionItem1.item = this.quest.targetItem;
									this.SetupSlotAgent(1);
									this.questInstruction1.enabled = true;
									this.questInstruction2.enabled = true;
									this.questInstruction3.enabled = false;
									this.questImage1.enabled = false;
									this.questImage2.enabled = false;
									this.questImage3.enabled = false;
									if (!this.questInstructionItem1Go.activeSelf)
									{
										this.questInstructionItem1Go.SetActive(true);
									}
									if (!this.questInstructionItem2Go.activeSelf)
									{
										this.questInstructionItem2Go.SetActive(true);
									}
									this.questInstructionItem1.slotObject = null;
									this.questInstructionItem2.slotObject = null;
								}
							}
						}
						else if (questType == "RoughUp")
						{
							this.questInstruction1.text = this.gc.nameDB.GetName("RoughUp", "Interface") + ":";
							this.questInstructionItem1.item = null;
							this.SetupSlotAgent(0);
							this.questInstruction1.enabled = true;
							this.questInstruction2.enabled = false;
							this.questInstruction3.enabled = false;
							this.questImage1.enabled = false;
							this.questImage2.enabled = false;
							this.questImage3.enabled = false;
							if (!this.questInstructionItem1Go.activeSelf)
							{
								this.questInstructionItem1Go.SetActive(true);
							}
							if (this.questInstructionItem2Go.activeSelf)
							{
								this.questInstructionItem2Go.SetActive(false);
							}
							this.questInstructionItem1.slotObject = null;
							this.questInstructionItem2.slotObject = null;
						}
					}
					else if (questType == "RetrieveDontKill")
					{
						this.questInstruction1.text = this.gc.nameDB.GetName("Retrieve", "Interface") + ":";
						this.questInstruction2.text = this.gc.nameDB.GetName("DontKill", "Interface");
						this.questInstructionItem1.item = this.quest.targetItem;
						this.questInstruction1.enabled = true;
						this.questInstruction2.enabled = true;
						this.questInstruction3.enabled = false;
						this.questImage1.enabled = false;
						this.questImage2.enabled = false;
						this.questImage3.enabled = false;
						if (!this.questInstructionItem1Go.activeSelf)
						{
							this.questInstructionItem1Go.SetActive(true);
						}
						if (this.questInstructionItem2Go.activeSelf)
						{
							this.questInstructionItem2Go.SetActive(false);
						}
						this.questInstructionItem1.slotObject = null;
						this.questInstructionItem2.slotObject = null;
					}
				}
				else if (num <= 2624426747U)
				{
					if (num <= 1593263083U)
					{
						if (num != 1299621093U)
						{
							if (num == 1593263083U)
							{
								if (questType == "MayorQuest")
								{
									this.questInstruction1.text = this.gc.nameDB.GetName("Retrieve", "Interface") + ":";
									this.questInstruction2.text = this.gc.nameDB.GetName("From", "Interface") + ":";
									this.questRewards.text = this.gc.nameDB.GetName("GiveSpeech", "Interface") + ":";
									this.questInstructionItem1.item = this.quest.targetItem;
									this.questInstructionItem1.slotObjectType = "Item";
									this.questInstructionItem1.slotObject = null;
									this.questInstructionItem2.slotObject = null;
									this.SetupSlotAgent(1);
									this.questImage3.sprite = this.gr.objectDic["Podium"];
									this.questInstructionItem2.item = null;
									this.questInstruction1.enabled = true;
									this.questInstruction2.enabled = true;
									this.questInstruction3.enabled = false;
									this.questImage1.enabled = false;
									this.questImage2.enabled = false;
									this.questImage3.enabled = true;
									if (!this.questInstructionItem1Go.activeSelf)
									{
										this.questInstructionItem1Go.SetActive(true);
									}
									if (!this.questInstructionItem2Go.activeSelf)
									{
										this.questInstructionItem2Go.SetActive(true);
									}
								}
							}
						}
						else if (questType == "Destroy")
						{
							this.questInstruction1.text = this.gc.nameDB.GetName("Destroy", "Interface") + ":";
							this.questImage1.sprite = this.quest.targetObjectSprite;
							this.questInstructionItem1.slotObject = (ObjectReal)this.quest.questTarget1;
							this.questInstructionItem1.slotObjectType = "Object";
							this.questInstructionItem2.slotObject = null;
							this.questInstructionItem1.item = null;
							this.questInstruction1.enabled = true;
							this.questInstruction2.enabled = false;
							this.questInstruction3.enabled = false;
							this.questImage1.enabled = true;
							this.questImage2.enabled = false;
							this.questImage3.enabled = false;
							if (!this.questInstructionItem1Go.activeSelf)
							{
								this.questInstructionItem1Go.SetActive(true);
							}
							if (this.questInstructionItem2Go.activeSelf)
							{
								this.questInstructionItem2Go.SetActive(false);
							}
						}
					}
					else if (num != 1758578471U)
					{
						if (num != 1968442976U)
						{
							if (num == 2624426747U)
							{
								if (questType == "GiveStatusEffect")
								{
									this.questInstruction1.text = this.gc.nameDB.GetName("GiveStatusEffect", "Interface") + ":";
									this.questInstruction2.text = this.gc.nameDB.GetName("With", "Interface") + ": \n\n\n" + this.gc.nameDB.GetName(this.quest.questTargetName1 + "_B", "StatusEffect");
									this.questInstructionItem1.item = null;
									this.SetupSlotAgent(0);
									this.questInstructionItem2.item = this.quest.startingItem1;
									this.questInstructionItem2.slotObjectType = "Item";
									this.questInstructionItem1.slotObject = null;
									this.questInstructionItem2.slotObject = null;
									this.questInstruction1.enabled = true;
									this.questInstruction2.enabled = true;
									this.questInstruction3.enabled = false;
									this.questImage1.enabled = false;
									this.questImage2.enabled = false;
									this.questImage3.enabled = false;
									if (!this.questInstructionItem1Go.activeSelf)
									{
										this.questInstructionItem1Go.SetActive(true);
									}
									if (!this.questInstructionItem2Go.activeSelf)
									{
										this.questInstructionItem2Go.SetActive(true);
									}
								}
							}
						}
						else if (questType == "KillAll")
						{
							this.questInstruction1.text = this.gc.nameDB.GetName("KillAll", "Interface");
							this.questInstruction1.enabled = true;
							this.questInstruction2.enabled = false;
							this.questInstruction3.enabled = false;
							this.questImage1.enabled = false;
							this.questImage2.enabled = false;
							this.questImage3.enabled = false;
							if (this.questInstructionItem1Go.activeSelf)
							{
								this.questInstructionItem1Go.SetActive(false);
							}
							if (this.questInstructionItem2Go.activeSelf)
							{
								this.questInstructionItem2Go.SetActive(false);
							}
							this.questInstructionItem1.slotObject = null;
							this.questInstructionItem2.slotObject = null;
						}
					}
					else if (questType == "FindBombs")
					{
						this.questInstruction1.text = this.gc.nameDB.GetName("FindBombs", "Interface") + ":";
						this.questInstructionItem1.item = this.quest.targetItem;
						this.questInstruction1.enabled = true;
						this.questInstruction2.enabled = false;
						this.questInstruction3.enabled = false;
						this.questImage1.enabled = false;
						this.questImage2.enabled = false;
						this.questImage3.enabled = false;
						if (!this.questInstructionItem1Go.activeSelf)
						{
							this.questInstructionItem1Go.SetActive(true);
						}
						if (this.questInstructionItem2Go.activeSelf)
						{
							this.questInstructionItem2Go.SetActive(false);
						}
						this.questInstructionItem1.slotObject = null;
						this.questInstructionItem2.slotObject = null;
					}
				}
				else if (num <= 3558474965U)
				{
					if (num != 3145842578U)
					{
						if (num == 3558474965U)
						{
							if (questType == "Escort")
							{
								this.questInstruction1.text = this.gc.nameDB.GetName("Escort", "Interface") + ":";
								this.questInstruction2.text = this.gc.nameDB.GetName("To", "Interface") + ":";
								this.questInstructionItem1.item = null;
								this.questInstructionItem2.item = null;
								this.SetupSlotAgent(0);
								this.SetupSlotAgent(1);
								this.questInstruction1.enabled = true;
								this.questInstruction2.enabled = true;
								this.questInstruction3.enabled = false;
								this.questImage1.enabled = false;
								this.questImage2.enabled = false;
								this.questImage3.enabled = false;
								if (!this.questInstructionItem1Go.activeSelf)
								{
									this.questInstructionItem1Go.SetActive(true);
								}
								if (!this.questInstructionItem2Go.activeSelf)
								{
									this.questInstructionItem2Go.SetActive(true);
								}
								this.questInstructionItem1.slotObject = null;
								this.questInstructionItem2.slotObject = null;
							}
						}
					}
					else if (questType == "FreeSlave")
					{
						this.questInstruction1.text = this.gc.nameDB.GetName("FreeSlave", "Interface") + ":";
						this.questInstructionItem1.item = null;
						this.SetupSlotAgent(0);
						this.questInstruction1.enabled = true;
						this.questInstruction2.enabled = false;
						this.questInstruction3.enabled = false;
						this.questImage1.enabled = false;
						this.questImage2.enabled = false;
						this.questImage3.enabled = false;
						if (!this.questInstructionItem1Go.activeSelf)
						{
							this.questInstructionItem1Go.SetActive(true);
						}
						if (this.questInstructionItem2Go.activeSelf)
						{
							this.questInstructionItem2Go.SetActive(false);
						}
						this.questInstructionItem1.slotObject = null;
						this.questInstructionItem2.slotObject = null;
					}
				}
				else if (num != 3858897898U)
				{
					if (num != 3859108611U)
					{
						if (num == 3907636557U)
						{
							if (questType == "PrisonBreak")
							{
								this.questInstruction1.text = this.gc.nameDB.GetName("PrisonBreak", "Interface");
								this.questInstruction1.enabled = true;
								this.questInstruction2.enabled = false;
								this.questInstruction3.enabled = false;
								this.questImage1.enabled = false;
								this.questImage2.enabled = false;
								this.questImage3.enabled = false;
								if (this.questInstructionItem1Go.activeSelf)
								{
									this.questInstructionItem1Go.SetActive(false);
								}
								if (this.questInstructionItem2Go.activeSelf)
								{
									this.questInstructionItem2Go.SetActive(false);
								}
								this.questInstructionItem1.slotObject = null;
								this.questInstructionItem2.slotObject = null;
							}
						}
					}
					else if (questType == "UseObject")
					{
						this.questInstruction1.text = this.gc.nameDB.GetName("UseObject", "Interface") + ":";
						this.questImage1.sprite = this.quest.targetObjectSprite;
						this.questInstructionItem1.slotObject = (ObjectReal)this.quest.questTarget1;
						this.questInstructionItem1.slotObjectType = "Object";
						this.questInstructionItem2.slotObject = null;
						this.questInstructionItem1.item = null;
						this.questInstruction1.enabled = true;
						this.questInstruction2.enabled = false;
						this.questInstruction3.enabled = false;
						this.questImage1.enabled = true;
						this.questImage2.enabled = false;
						this.questImage3.enabled = false;
						if (!this.questInstructionItem1Go.activeSelf)
						{
							this.questInstructionItem1Go.SetActive(true);
						}
						if (this.questInstructionItem2Go.activeSelf)
						{
							this.questInstructionItem2Go.SetActive(false);
						}
					}
				}
				else if (questType == "KillAndRetrieve")
				{
					this.questInstruction1.text = this.gc.nameDB.GetName("Retrieve", "Interface") + ":";
					this.questInstruction2.text = this.gc.nameDB.GetName("From", "Interface") + ":";
					this.questInstructionItem1.item = this.quest.targetItem;
					this.questInstructionItem1.slotObjectType = "Item";
					this.questInstructionItem1.slotObject = null;
					this.questInstructionItem2.slotObject = null;
					this.SetupSlotAgent(1);
					this.questInstructionItem2.item = null;
					this.questInstruction1.enabled = true;
					this.questInstruction2.enabled = true;
					this.questInstruction3.enabled = false;
					this.questImage1.enabled = false;
					this.questImage2.enabled = false;
					this.questImage3.enabled = false;
					if (!this.questInstructionItem1Go.activeSelf)
					{
						this.questInstructionItem1Go.SetActive(true);
					}
					if (!this.questInstructionItem2Go.activeSelf)
					{
						this.questInstructionItem2Go.SetActive(true);
					}
				}
			}
			if (this.questImage1.sprite != null)
			{
				this.questImage1.SetNativeSize();
				if (this.questImage1.rectTransform.sizeDelta.x == 128f)
				{
					this.questImage1.rectTransform.sizeDelta = new Vector2(64f, 64f);
				}
			}
			else
			{
				this.questImage1.sprite = this.gr.gui[0];
			}
			if (this.questImage2.sprite != null)
			{
				this.questImage2.SetNativeSize();
				if (this.questImage2.rectTransform.sizeDelta.x == 128f)
				{
					this.questImage2.rectTransform.sizeDelta = new Vector2(64f, 64f);
				}
			}
			else
			{
				this.questImage2.sprite = this.gr.gui[0];
			}
			if (this.questImage3 == null)
			{
				this.questImage3.sprite = this.gr.gui[0];
			}
			if (this.quest.questType == "MayorQuest")
			{
				this.questReward1.item = null;
			}
			else
			{
				this.questReward1.item = this.quest.reward1;
				if (this.questReward1 != null)
				{
					this.questRewards.enabled = true;
					if (!this.questReward1Go.activeSelf)
					{
						this.questReward1Go.SetActive(true);
					}
				}
				else
				{
					this.questRewards.enabled = false;
					if (this.questReward1Go.activeSelf)
					{
						this.questReward1Go.SetActive(false);
					}
				}
			}
			this.questStatus.enabled = true;
			this.questActionButton.enabled = true;
			if (!this.questActionButtonGo.activeSelf)
			{
				this.questActionButtonGo.SetActive(true);
			}
			if (this.questActionButtonReplacementTextGo.activeSelf)
			{
				this.questActionButtonReplacementTextGo.SetActive(false);
			}
			if (this.questSheet.openedByPlayer != null)
			{
				if (this.questSheet.openedByPlayer.controllerType == "Keyboard")
				{
					if (this.questActionButtonImage.gameObject.activeSelf)
					{
						this.questActionButtonImage.gameObject.SetActive(false);
					}
				}
				else
				{
					if (this.questSheet.openedByPlayer.isPlayer != 2 && this.questSheet.openedByPlayer.isPlayer != 3)
					{
						int isPlayer = this.questSheet.openedByPlayer.isPlayer;
					}
					if (!this.questActionButtonImage.gameObject.activeSelf)
					{
						this.questActionButtonImage.gameObject.SetActive(true);
					}
					this.questActionButtonImage.sprite = this.gc.playerControl.buttonA;
				}
			}
			foreach (ChooseQuestButton chooseQuestButton in this.chooseQuestButtonList)
			{
				if (this.questSheet.otherAgent != null)
				{
					if (chooseQuestButton.go.activeSelf)
					{
						chooseQuestButton.go.SetActive(false);
					}
				}
				else if (!chooseQuestButton.go.activeSelf)
				{
					chooseQuestButton.go.SetActive(true);
				}
			}
			if (this.quest.questStatus == "NotAccepted")
			{
				if (this.quest == this.questSheet.questSlot[3].quest)
				{
					this.questStatus.text = "";
				}
				else
				{
					this.questStatus.text = this.gc.nameDB.GetName("QuestNotAccepted", "Interface");
				}
				this.buttonText.text = this.gc.nameDB.GetName("QuestButtonAccept", "Interface");
			}
			else if (this.quest.questStatus == "Accepted")
			{
				if (!this.quest.discovered)
				{
					this.questStatus.text = this.gc.nameDB.GetName("QuestUndiscovered", "Interface");
				}
				else
				{
					this.questStatus.text = this.gc.nameDB.GetName("QuestAccepted", "Interface");
				}
				if (this.questActionButtonGo.activeSelf)
				{
					this.questActionButtonGo.SetActive(false);
				}
			}
			else if (this.quest.questStatus == "Done")
			{
				this.questStatus.text = "<color=lime>" + this.gc.nameDB.GetName("QuestDone", "Interface") + "</color>";
				if (this.questActionButtonGo.activeSelf)
				{
					this.questActionButtonGo.SetActive(false);
				}
			}
			else if (this.quest.questStatus == "Completed")
			{
				if (this.quest == this.questSheet.questSlot[3].quest && this.questSheet.otherAgent != null)
				{
					this.questStatus.text = "";
				}
				else
				{
					this.questStatus.text = "<color=lime>" + this.gc.nameDB.GetName("QuestCompleted", "Interface") + "</color>";
				}
				if (this.questSheet.otherAgent != null)
				{
					if ((this.quest.questType == "Retrieve" || this.quest.questType == "DestroyAndRetrieve" || this.quest.questType == "KillAndRetrieve" || this.quest.questType == "RetrieveDontKill" || this.quest.questType == "MayorQuest") && !this.questSheet.openedByPlayer.inventory.HasItem(this.quest.targetItem.invItemName))
					{
						if (this.questActionButtonGo.activeSelf)
						{
							this.questActionButtonGo.SetActive(false);
						}
						if (!this.questActionButtonReplacementTextGo.activeSelf)
						{
							this.questActionButtonReplacementTextGo.SetActive(true);
						}
						this.questActionButtonReplacementText.text = "<color=red>" + this.gc.nameDB.GetName("QuestDontHaveItem", "Interface") + "</color>";
					}
					else
					{
						this.buttonText.text = this.gc.nameDB.GetName("QuestButtonComplete", "Interface");
					}
				}
				else if (this.questActionButtonGo.activeSelf)
				{
					this.questActionButtonGo.SetActive(false);
				}
			}
			else if (this.quest.questStatus == "Failed")
			{
				this.questStatus.text = "<color=red>" + this.gc.nameDB.GetName("QuestFailed", "Interface") + "</color>";
				this.buttonText.text = this.gc.nameDB.GetName("QuestButtonCancel", "Interface");
				if (this.questActionButtonGo.activeSelf)
				{
					this.questActionButtonGo.SetActive(false);
				}
			}
			if (this.questSheet.openedByPlayer != null && this.questSheet.openedByPlayer.controllerType == "Keyboard")
			{
				Text text = this.buttonText;
				text.text += " <color=yellow>(E)</color>";
				return;
			}
		}
		else
		{
			this.questTitle.text = this.gc.nameDB.GetName("NoQuests", "Interface");
			this.optionalText.text = "";
			this.questBackground.enabled = false;
			this.panelEdges.enabled = false;
			this.questColorIndicator.enabled = false;
			this.questInstruction1.enabled = false;
			this.questInstruction2.enabled = false;
			this.questInstruction3.enabled = false;
			this.questImage1.enabled = false;
			this.questImage2.enabled = false;
			this.questImage3.enabled = false;
			if (this.questInstructionItem1Go.activeSelf)
			{
				this.questInstructionItem1Go.SetActive(false);
			}
			if (this.questInstructionItem2Go.activeSelf)
			{
				this.questInstructionItem2Go.SetActive(false);
			}
			this.questStartingItems.enabled = false;
			if (this.questStartingItem1Go.activeSelf)
			{
				this.questStartingItem1Go.SetActive(false);
			}
			if (this.questStartingItem2Go.activeSelf)
			{
				this.questStartingItem2Go.SetActive(false);
			}
			this.questRewards.enabled = false;
			if (this.questReward1Go.activeSelf)
			{
				this.questReward1Go.SetActive(false);
			}
			if (this.questReward2Go.activeSelf)
			{
				this.questReward2Go.SetActive(false);
			}
			this.questStatus.enabled = false;
			if (this.questActionButtonGo.activeSelf)
			{
				this.questActionButtonGo.SetActive(false);
			}
			this.HideSlotAgent();
		}
	}

	public void SetupSlotAgent(int n)
	{
		if (!this.setSlotAgent[n])
		{
			Agent agent = null;
			if (n == 0)
			{
				this.questInstructionItem1.slotAgent = (Agent)this.quest.questTarget1;
				this.questInstructionItem1.slotObjectType = "Agent";
				agent = (Agent)this.quest.questTarget1;
			}
			else if (n == 1)
			{
				string questType = this.quest.questType;
				if (questType != null)
				{
					if (questType == "Deliver")
					{
						agent = this.quest.questEnder;
						this.questInstructionItem2.slotAgent = this.quest.questEnder;
						this.questInstructionItem2.slotObjectType = "Agent";
						goto IL_0222;
					}
					if (questType == "Escort")
					{
						this.questInstructionItem2.slotAgent = this.quest.questEnder;
						this.questInstructionItem2.slotObjectType = "Agent";
						agent = this.quest.questEnder;
						goto IL_0222;
					}
					if (questType == "GiveStatusEffect")
					{
						this.questInstructionItem2.slotAgent = (Agent)this.quest.questTarget1;
						this.questInstructionItem2.slotObjectType = "Agent";
						agent = (Agent)this.quest.questTarget1;
						goto IL_0222;
					}
					if (questType == "KillAndRetrieve")
					{
						this.questInstructionItem2.slotAgent = (Agent)this.quest.questTarget1;
						this.questInstructionItem2.slotObjectType = "Agent";
						agent = (Agent)this.quest.questTarget1;
						goto IL_0222;
					}
					if (questType == "MayorQuest")
					{
						this.questInstructionItem2.slotAgent = (Agent)this.quest.questTarget1;
						this.questInstructionItem2.slotObjectType = "Agent";
						agent = (Agent)this.quest.questTarget1;
						goto IL_0222;
					}
				}
				this.questInstructionItem2.slotAgent = (Agent)this.quest.questTarget2;
				this.questInstructionItem2.slotObjectType = "Agent";
				agent = (Agent)this.quest.questTarget2;
			}
			IL_0222:
			bool flag = true;
			if (!flag)
			{
				agent.SetupAgentStats("");
				if (!this.slotAgent[n].gameObject.activeSelf)
				{
					this.slotAgent[n].gameObject.SetActive(true);
				}
				if (agent.oma.defaultSwimming)
				{
					this.slotAgent[n].transform.Find("Body").GetComponent<Image>().sprite = this.gr.bodyDic["ShapeShifterS"];
				}
				else
				{
					this.slotAgent[n].transform.Find("Body").GetComponent<Image>().sprite = this.gr.bodyDic[agent.agentName + "S"];
				}
				Color32 color = agent.agentHitboxScript.chooseSkinColor(agent.agentName);
				if (agent.shirtless)
				{
					this.slotAgent[n].transform.Find("Body").GetComponent<Image>().color = color;
				}
				else
				{
					this.slotAgent[n].transform.Find("Body").GetComponent<Image>().color = Color.white;
				}
				this.slotAgent[n].transform.Find("Head").transform.Find("Head").GetComponent<Image>().color = color;
				string text = agent.agentHitboxScript.chooseHairType(agent.agentName);
				Color32 color2 = agent.agentHitboxScript.chooseHairColor(agent.agentName, true);
				this.slotAgent[n].transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.hairDic[text + "S"];
				this.slotAgent[n].transform.Find("Head").transform.Find("Hair").GetComponent<Image>().color = color2;
				Vector2 vector = new Vector2(this.gr.hairDic[text + "S"].bounds.size.x * 100f, this.gr.hairDic[text + "S"].bounds.size.y * 100f);
				this.slotAgent[n].transform.Find("Head").transform.Find("Hair").GetComponent<RectTransform>().sizeDelta = vector;
				string text2 = agent.agentHitboxScript.chooseFacialHairType(agent.agentName);
				if (text2 == "" || text2 == "None")
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("FacialHair").gameObject.SetActive(false);
				}
				else
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("FacialHair").gameObject.SetActive(true);
					this.slotAgent[n].transform.Find("Head").transform.Find("FacialHair").GetComponent<Image>().sprite = this.gr.facialHairDic[text2 + "S"];
				}
				this.slotAgent[n].transform.Find("Head").transform.Find("FacialHair").GetComponent<Image>().color = agent.agentHitboxScript.facialHairColor;
				this.slotAgent[n].transform.Find("Arms").transform.Find("Arm1").GetComponent<Image>().color = color;
				this.slotAgent[n].transform.Find("Arms").transform.Find("Arm2").GetComponent<Image>().color = color;
				if (agent.pantsless)
				{
					this.slotAgent[n].transform.Find("Legs").transform.Find("Leg1").GetComponent<Image>().color = color;
					this.slotAgent[n].transform.Find("Legs").transform.Find("Leg2").GetComponent<Image>().color = color;
				}
				else
				{
					this.slotAgent[n].transform.Find("Legs").transform.Find("Leg1").GetComponent<Image>().color = agent.agentHitboxScript.legsColor;
					this.slotAgent[n].transform.Find("Legs").transform.Find("Leg2").GetComponent<Image>().color = agent.agentHitboxScript.legsColor;
				}
				this.slotAgent[n].transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().color = agent.agentHitboxScript.eyesColor;
				bool flag2 = false;
				using (List<RandomElement>.Enumerator enumerator = agent.agentHitboxScript.agent.gc.scriptObject.GetComponent<RandomSelection>().randomListTableStatic["CantShowUnderHeadPiece"].elementList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.rName == agent.agentHitboxScript.hairType)
						{
							flag2 = true;
							break;
						}
					}
				}
				this.slotAgent[n].transform.Find("Head").transform.Find("Hair").gameObject.SetActive(true);
				this.slotAgent[n].transform.Find("Head").transform.Find("HeadPiece").gameObject.SetActive(false);
				if (agent.inventory.equippedArmorHead == null && agent.inventory.defaultArmorHead != null)
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("HeadPiece").gameObject.SetActive(true);
					this.slotAgent[n].transform.Find("Head").transform.Find("HeadPiece").GetComponent<Image>().sprite = this.gr.headPiecesDic[agent.inventory.defaultArmorHead.invItemName + "S"];
					if (agent.inventory.defaultArmorHead.behindHair)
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
					if (agent.inventory.defaultArmorHead.cantShowHairAtAll)
					{
						this.slotAgent[n].transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.gui[0];
					}
					else if (flag2 && agent.inventory.defaultArmorHead.cantShowHair)
					{
						this.slotAgent[n].transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.hairDic[agent.agentHitboxScript.hairType + "S_U"];
					}
				}
			}
			if (flag)
			{
				this.slotAgent[n].gameObject.SetActive(true);
				try
				{
					if (agent.oma.defaultSwimming)
					{
						this.slotAgent[n].transform.Find("Body").GetComponent<Image>().sprite = this.gr.bodyDic["ShapeShifterS"];
					}
					else
					{
						this.slotAgent[n].transform.Find("Body").GetComponent<Image>().sprite = this.gr.bodyDic[agent.agentName + "S"];
					}
				}
				catch
				{
					this.slotAgent[n].gameObject.SetActive(false);
					return;
				}
				this.slotAgent[n].transform.Find("Body").GetComponent<Image>().color = agent.agentHitboxScript.bodyColor;
				if (agent.shirtless)
				{
					this.slotAgent[n].transform.Find("Body").GetComponent<Image>().color = agent.agentHitboxScript.skinColor;
				}
				else
				{
					this.slotAgent[n].transform.Find("Body").GetComponent<Image>().color = Color.white;
				}
				this.slotAgent[n].transform.Find("Head").transform.Find("Head").GetComponent<Image>().color = agent.agentHitboxScript.skinColor;
				this.slotAgent[n].transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.hairDic[agent.agentHitboxScript.hairType + "S"];
				this.slotAgent[n].transform.Find("Head").transform.Find("Hair").GetComponent<Image>().color = agent.agentHitboxScript.hairColor;
				Vector2 vector2 = new Vector2(this.gr.hairDic[agent.agentHitboxScript.hairType + "S"].bounds.size.x * 100f, this.gr.hairDic[agent.agentHitboxScript.hairType + "S"].bounds.size.y * 100f);
				this.slotAgent[n].transform.Find("Head").transform.Find("Hair").GetComponent<RectTransform>().sizeDelta = vector2;
				if (agent.agentHitboxScript.facialHairType == "" || agent.agentHitboxScript.facialHairType == "None")
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("FacialHair").gameObject.SetActive(false);
				}
				else
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("FacialHair").gameObject.SetActive(true);
					this.slotAgent[n].transform.Find("Head").transform.Find("FacialHair").GetComponent<Image>().sprite = this.gr.facialHairDic[agent.agentHitboxScript.facialHairType + "S"];
				}
				this.slotAgent[n].transform.Find("Head").transform.Find("FacialHair").GetComponent<Image>().color = agent.agentHitboxScript.facialHairColor;
				this.slotAgent[n].transform.Find("Arms").transform.Find("Arm1").GetComponent<Image>().color = agent.agentHitboxScript.skinColor;
				this.slotAgent[n].transform.Find("Arms").transform.Find("Arm2").GetComponent<Image>().color = agent.agentHitboxScript.skinColor;
				if (agent.pantsless)
				{
					this.slotAgent[n].transform.Find("Legs").transform.Find("Leg1").GetComponent<Image>().color = agent.agentHitboxScript.skinColor;
					this.slotAgent[n].transform.Find("Legs").transform.Find("Leg2").GetComponent<Image>().color = agent.agentHitboxScript.skinColor;
				}
				else
				{
					this.slotAgent[n].transform.Find("Legs").transform.Find("Leg1").GetComponent<Image>().color = agent.agentHitboxScript.legsColor;
					this.slotAgent[n].transform.Find("Legs").transform.Find("Leg2").GetComponent<Image>().color = agent.agentHitboxScript.legsColor;
				}
				this.slotAgent[n].transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().color = agent.agentHitboxScript.eyesColor;
				if (agent.agentName == "Cannibal")
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().sprite = this.gr.eyesDic["EyesCannibalS"];
				}
				else
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().sprite = this.gr.eyesDic["EyesS"];
				}
				bool flag3 = false;
				using (List<RandomElement>.Enumerator enumerator = agent.agentHitboxScript.agent.gc.scriptObject.GetComponent<RandomSelection>().randomListTableStatic["CantShowUnderHeadPiece"].elementList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.rName == agent.agentHitboxScript.hairType)
						{
							flag3 = true;
							break;
						}
					}
				}
				this.slotAgent[n].transform.Find("Head").transform.Find("Hair").gameObject.SetActive(true);
				if (agent.inventory.equippedArmorHead == null && agent.inventory.defaultArmorHead == null)
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("HeadPiece").gameObject.SetActive(false);
				}
				else if (agent.inventory.equippedArmorHead == null && agent.inventory.defaultArmorHead != null)
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("HeadPiece").gameObject.SetActive(true);
					this.slotAgent[n].transform.Find("Head").transform.Find("HeadPiece").GetComponent<Image>().sprite = this.gr.headPiecesDic[agent.inventory.defaultArmorHead.invItemName + "S"];
					if (agent.inventory.defaultArmorHead.behindHair)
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
					if (agent.inventory.defaultArmorHead.cantShowHairAtAll)
					{
						this.slotAgent[n].transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.gui[0];
					}
					else if (flag3 && agent.inventory.defaultArmorHead.cantShowHair)
					{
						this.slotAgent[n].transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.hairDic[agent.agentHitboxScript.hairType + "S_U"];
					}
				}
				else
				{
					this.slotAgent[n].transform.Find("Head").transform.Find("HeadPiece").gameObject.SetActive(true);
					this.slotAgent[n].transform.Find("Head").transform.Find("HeadPiece").GetComponent<Image>().sprite = this.gr.headPiecesDic[agent.inventory.equippedArmorHead.invItemName + "S"];
					if (agent.inventory.equippedArmorHead.behindHair)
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
					if (agent.inventory.equippedArmorHead.cantShowHairAtAll)
					{
						this.slotAgent[n].transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.gui[0];
					}
					else if (flag3 && agent.inventory.equippedArmorHead.cantShowHair)
					{
						this.slotAgent[n].transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.hairDic[agent.agentHitboxScript.hairType + "S_U"];
					}
				}
			}
			this.setSlotAgent[n] = true;
		}
	}

	public void HideSlotAgent()
	{
		this.setSlotAgent[0] = false;
		this.slotAgent[0].gameObject.SetActive(false);
		this.questInstructionItem1.slotAgent = null;
		this.questInstructionItem1.slotObject = null;
		this.questInstructionItem1.slotObjectType = "";
		this.setSlotAgent[1] = false;
		this.slotAgent[1].gameObject.SetActive(false);
		this.questInstructionItem2.slotAgent = null;
		this.questInstructionItem1.slotObject = null;
		this.questInstructionItem2.slotObjectType = "";
		InvItem invItem = new InvItem();
		this.questInstructionItem1.item = invItem;
		this.questInstructionItem2.item = invItem;
	}

	public void MousedOver(string type)
	{
		this.invInterface.ShowCursorText("Test");
		Vector3 vector = new Vector3(300f, 300f, 0f);
		if (type != null)
		{
			if (type == "StartingItem1")
			{
				this.invInterface.ShowTooltip(vector, this.questStartingItem1);
				this.invInterface.ShowCursorText(this.quest.startingItem1.invItemName);
				return;
			}
			if (type == "StartingItem2")
			{
				this.invInterface.ShowTooltip(vector, this.questStartingItem2);
				this.invInterface.ShowCursorText(this.quest.startingItem2.invItemName);
				return;
			}
			if (type == "Reward1")
			{
				this.invInterface.ShowTooltip(vector, this.questReward1);
				this.invInterface.ShowCursorText(this.quest.reward1.invItemName);
				return;
			}
			if (!(type == "Reward2"))
			{
				return;
			}
			this.invInterface.ShowTooltip(vector, this.questReward2);
			this.invInterface.ShowCursorText(this.quest.reward2.invItemName);
		}
	}

	public void MousedOff()
	{
		this.invInterface.HideCursorText();
	}

	public void PushedButton()
	{
		if (this.quest == null)
		{
			return;
		}
		string text = this.quest.questStatus;
		if (text != null)
		{
			if (!(text == "NotAccepted"))
			{
				if (!(text == "Accepted"))
				{
					if (!(text == "Completed"))
					{
						if (text == "Failed")
						{
							this.quests.RemoveQuest(this.quest.player, this.quest);
							this.HideSlotAgent();
						}
					}
					else
					{
						if (!this.gc.serverPlayer)
						{
							this.questSheet.lastOpenedByPlayer.objectMult.CompleteQuest();
							this.questSheet.lastOpenedByPlayer.mainGUI.HideQuestSheet();
						}
						else
						{
							this.quests.CompleteQuest(this.quest.player, this.quest);
						}
						this.gc.audioHandler.Play(this.gc.playerAgent, "OpenMenu");
					}
				}
			}
			else
			{
				this.quests.AddQuest(this.questSheet.lastOpenedByPlayer, this.quest);
				this.questSheet.lastOpenedByPlayer.objectMult.AcceptQuest();
				if (this.questSheet.lastOpenedByPlayer != null)
				{
					this.questSheet.lastOpenedByPlayer.mainGUI.HideQuestSheet();
				}
			}
		}
		if (this.questSheet.lastOpenedByPlayer.controllerType != "Keyboard" || (this.questSheet.lastOpenedByPlayer.controllerType == "Keyboard" && this.gc.playerControl.keyCheck(buttonType.Interact, this.questSheet.lastOpenedByPlayer)))
		{
			this.questSheet.lastOpenedByPlayer.mainGUI.invInterface.justClosedInterface = true;
		}
	}
}
