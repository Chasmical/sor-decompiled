using System;
using System.Collections;
using System.Collections.Generic;
using Rewired;
using UnityEngine;
using UnityEngine.UI;

public class WorldSpaceGUI : MonoBehaviour
{
	private GameController gc;

	public GameObject go;

	public Agent agent;

	public GameObject statusEffectTextNest;

	public GameObject talkTextNest;

	public GameObject objectInfoNest;

	public GameObject stateIndicatorNest;

	public GameObject questMarkerTextNest;

	public GameObject agentHealthBarNest;

	public GameObject operatingBarNest;

	public GameObject playerIndicatorNest;

	public GameObject objectButtons;

	public Button takeAllButton;

	public MainGUI mainGUI;

	public int worldSpaceGUIID;

	public GameObject chest;

	public GameObject npcChest;

	public GameObject useOn;

	public GameObject startingInfo;

	public GameObject startingInfo2;

	public GameObject objectNameDisplay;

	public Text objectNameDisplayText;

	public RectTransform objectNameDisplayTextRect;

	public RectTransform objectNameDisplayBackgroundRect;

	public RectTransform objectNameDisplayPanelEdgesRect;

	public Image objectNameDisplayPanelEdgesImage;

	public Image objectNameDisplayBackgroundImage;

	public Transform tr;

	public bool overInterface;

	public bool showingInterface;

	public bool preventClicks;

	public GameObject intObject;

	public GameObject interactionObject;

	public bool takeAllClose;

	public float timeOnObjectButtons;

	public List<ObjectButton> ObjectButtonList = new List<ObjectButton>();

	public List<Button> ObjectButtonRealList = new List<Button>();

	public bool openedChest;

	public bool openedChest2;

	public bool openedNPCChest;

	public bool openedUseOn;

	public bool openedObjectButtons;

	public bool openedObjectButtons2;

	public bool openedObjectNameDisplay;

	public bool justClosedChest;

	public bool justClosedNPCChest;

	public bool justClosedUseOn;

	public bool justClosedObjectButtons;

	public bool destroyStartingInfo;

	public bool didSetStartingInfo;

	public bool didSetStartingInfoPositions;

	public bool didSetStartingInfoRevert;

	public bool didSetTooltipImages;

	private bool dontPlayCloseSound;

	public Transform worldSpaceGUIScalerTR;

	public Transform worldSpaceGUIMainScalerTR;

	public Transform worldSpaceGUIP1ScalerTR;

	public Transform worldSpaceGUIP2ScalerTR;

	public Transform worldSpaceGUIP3ScalerTR;

	public Transform worldSpaceGUIP4ScalerTR;

	public Transform worldSpaceGUIAltScalerTR;

	public float previousZoomFactor;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.go = base.gameObject;
	}

	public void RealAwake()
	{
		this.worldSpaceGUIID = this.gc.worldSpaceGUICount++;
		if (this.gc.coopMode)
		{
			if (this.worldSpaceGUIID == 0)
			{
				this.agent = this.gc.playerAgent2;
			}
			else if (this.worldSpaceGUIID == 1)
			{
				this.agent = this.gc.playerAgent;
			}
			else if (this.worldSpaceGUIID == 2)
			{
				this.agent = this.gc.playerAgent3;
			}
			else if (this.worldSpaceGUIID == 3)
			{
				this.agent = this.gc.playerAgent4;
			}
		}
		Debug.Log(string.Concat(new object[]
		{
			"WorldSpaceGUI Awake: ",
			this.gc.playerAgent,
			" - ",
			this.gc.playerAgent2
		}));
		this.statusEffectTextNest = GameObject.Find("StatusEffectTextNest");
		this.talkTextNest = GameObject.Find("TalkTextNest");
		this.objectInfoNest = this.gc.worldSpaceGUIMainTr.transform.Find("Scaler").Find("ObjectInfoNest").gameObject;
		this.stateIndicatorNest = GameObject.Find("StateIndicatorNest");
		this.questMarkerTextNest = GameObject.Find("QuestMarkerTextNest");
		this.agentHealthBarNest = GameObject.Find("AgentHealthBarNest");
		this.operatingBarNest = GameObject.Find("OperatingBarNest");
		this.playerIndicatorNest = GameObject.Find("PlayerIndicatorNest");
		this.chest = base.transform.Find("Scaler").transform.Find("Chest").gameObject;
		this.npcChest = base.transform.Find("Scaler").transform.Find("NPCChest").gameObject;
		this.useOn = base.transform.Find("Scaler").transform.Find("UseOn").gameObject;
		if (!this.gc.coopMode && !this.gc.fourPlayerMode)
		{
			this.useOn = this.agent.mainGUI.transform.Find("2Player").transform.Find("UseOn").gameObject;
		}
		try
		{
			if (this.agent.isPlayer == 1)
			{
				this.objectButtons = this.gc.objectButtonsGO;
				this.objectNameDisplay = this.gc.objectNameDisplayGO;
			}
			else if (this.agent.isPlayer == 2)
			{
				this.objectButtons = this.gc.objectButtonsGO2;
				this.objectNameDisplay = this.gc.objectNameDisplayGO2;
			}
			else if (this.agent.isPlayer == 3)
			{
				this.objectButtons = this.gc.objectButtonsGO3;
				this.objectNameDisplay = this.gc.objectNameDisplayGO3;
			}
			else if (this.agent.isPlayer == 4)
			{
				this.objectButtons = this.gc.objectButtonsGO4;
				this.objectNameDisplay = this.gc.objectNameDisplayGO4;
			}
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				if (this.agent.isPlayer == 1)
				{
					this.objectButtons.transform.SetParent(this.gc.worldSpaceGUIP1Tr.transform.Find("Scaler").transform);
					this.objectButtons.gameObject.layer = this.gc.worldSpaceGUIP1Tr.gameObject.layer;
					this.objectNameDisplay.transform.SetParent(this.gc.worldSpaceGUIP1Tr.transform.Find("Scaler").transform);
					this.objectNameDisplay.gameObject.layer = this.gc.worldSpaceGUIP1Tr.gameObject.layer;
				}
				else if (this.agent.isPlayer == 2)
				{
					this.objectButtons.transform.SetParent(this.gc.worldSpaceGUIP2Tr.transform.Find("Scaler").transform);
					this.objectButtons.gameObject.layer = this.gc.worldSpaceGUIP2Tr.gameObject.layer;
					this.objectNameDisplay.transform.SetParent(this.gc.worldSpaceGUIP2Tr.transform.Find("Scaler").transform);
					this.objectNameDisplay.gameObject.layer = this.gc.worldSpaceGUIP2Tr.gameObject.layer;
				}
				if (this.gc.fourPlayerMode)
				{
					if (this.agent.isPlayer == 3)
					{
						this.objectButtons.transform.SetParent(this.gc.worldSpaceGUIP3Tr.transform.Find("Scaler").transform);
						this.objectButtons.gameObject.layer = this.gc.worldSpaceGUIP3Tr.gameObject.layer;
						this.objectNameDisplay.transform.SetParent(this.gc.worldSpaceGUIP3Tr.transform.Find("Scaler").transform);
						this.objectNameDisplay.gameObject.layer = this.gc.worldSpaceGUIP3Tr.gameObject.layer;
					}
					else if (this.agent.isPlayer == 4)
					{
						this.objectButtons.transform.SetParent(this.gc.worldSpaceGUIP4Tr.transform.Find("Scaler").transform);
						this.objectButtons.gameObject.layer = this.gc.worldSpaceGUIP4Tr.gameObject.layer;
						this.objectNameDisplay.transform.SetParent(this.gc.worldSpaceGUIP4Tr.transform.Find("Scaler").transform);
						this.objectNameDisplay.gameObject.layer = this.gc.worldSpaceGUIP4Tr.gameObject.layer;
					}
				}
			}
		}
		catch
		{
		}
		this.objectNameDisplayText = this.objectNameDisplay.transform.GetChild(0).GetComponentInChildren<Text>();
		this.objectNameDisplayTextRect = this.objectNameDisplayText.GetComponent<RectTransform>();
		this.objectNameDisplayBackgroundRect = this.objectNameDisplay.transform.GetChild(0).transform.Find("Background").GetComponent<RectTransform>();
		this.objectNameDisplayPanelEdgesRect = this.objectNameDisplay.transform.GetChild(0).transform.Find("PanelEdges").GetComponent<RectTransform>();
		this.objectNameDisplayBackgroundImage = this.objectNameDisplay.transform.GetChild(0).transform.Find("Background").GetComponent<Image>();
		this.objectNameDisplayPanelEdgesImage = this.objectNameDisplay.transform.GetChild(0).transform.Find("PanelEdges").GetComponent<Image>();
		this.worldSpaceGUIScalerTR = base.transform.Find("Scaler").transform;
		this.worldSpaceGUIMainScalerTR = this.gc.worldSpaceGUIMainTr.Find("Scaler").transform;
		this.worldSpaceGUIP1ScalerTR = this.gc.worldSpaceGUIP1Tr.Find("Scaler").transform;
		this.worldSpaceGUIP2ScalerTR = this.gc.worldSpaceGUIP2Tr.Find("Scaler").transform;
		this.worldSpaceGUIP3ScalerTR = this.gc.worldSpaceGUIP3Tr.Find("Scaler").transform;
		this.worldSpaceGUIP4ScalerTR = this.gc.worldSpaceGUIP4Tr.Find("Scaler").transform;
		this.worldSpaceGUIAltScalerTR = this.gc.worldSpaceGUIAltTr.Find("Scaler").transform;
		if (this.agent == this.gc.playerAgent)
		{
			this.agent.specialAbilityIndicator = this.worldSpaceGUIP1ScalerTR.Find("SpecialAbilityIndicator").GetComponent<SpecialAbilityIndicator>();
		}
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			if (this.agent == this.gc.playerAgent)
			{
				this.agent.mainGUI = GameObject.Find("MainGUI").GetComponent<MainGUI>();
			}
			if (this.agent == this.gc.playerAgent2)
			{
				this.agent.mainGUI = this.gc.mainGUI2;
			}
			if (this.agent == this.gc.playerAgent3)
			{
				this.agent.mainGUI = this.gc.mainGUI3;
			}
			if (this.agent == this.gc.playerAgent4)
			{
				this.agent.mainGUI = this.gc.mainGUI4;
			}
			if (this.agent == this.gc.playerAgent2)
			{
				this.agent.specialAbilityIndicator = this.worldSpaceGUIP2ScalerTR.Find("SpecialAbilityIndicator").GetComponent<SpecialAbilityIndicator>();
			}
			else if (this.agent == this.gc.playerAgent3)
			{
				this.agent.specialAbilityIndicator = this.worldSpaceGUIP3ScalerTR.Find("SpecialAbilityIndicator").GetComponent<SpecialAbilityIndicator>();
			}
			else if (this.agent == this.gc.playerAgent4)
			{
				this.agent.specialAbilityIndicator = this.worldSpaceGUIP4ScalerTR.Find("SpecialAbilityIndicator").GetComponent<SpecialAbilityIndicator>();
			}
			this.chest.GetComponent<Canvas>().enabled = false;
			this.chest.GetComponent<GraphicRaycaster>().enabled = false;
			this.npcChest.GetComponent<Canvas>().enabled = false;
			this.npcChest.GetComponent<GraphicRaycaster>().enabled = false;
			this.useOn.SetActive(false);
			this.objectButtons.GetComponent<Canvas>().enabled = false;
			this.objectButtons.GetComponent<GraphicRaycaster>().enabled = false;
			this.objectNameDisplay.GetComponent<Canvas>().enabled = false;
			this.chest = this.agent.mainGUI.transform.Find("2Player").Find("Chest").gameObject;
			this.npcChest = this.agent.mainGUI.transform.Find("2Player").transform.Find("NPCChest").gameObject;
			this.useOn = this.agent.mainGUI.transform.Find("2Player").transform.Find("UseOn").gameObject;
			if (this.gc.coopMode)
			{
				if (this.agent == this.gc.playerAgent)
				{
					this.chest.transform.localPosition = new Vector2(-400f, -200f);
					this.npcChest.transform.localPosition = new Vector2(-276f, -200f);
				}
				else if (this.agent == this.gc.playerAgent2)
				{
					this.chest.transform.localPosition = new Vector2(-568f, -200f);
					this.npcChest.transform.localPosition = new Vector2(-648f, -200f);
				}
			}
			else if (this.gc.fourPlayerMode)
			{
				this.chest.transform.Find("Chest2").transform.localScale = new Vector3(0.9f, 0.9f, 1f);
				this.npcChest.transform.Find("NPCChest2").transform.localScale = new Vector3(0.9f, 0.9f, 1f);
				if (this.agent == this.gc.playerAgent)
				{
					this.chest.transform.localPosition = new Vector2(-752f, 84f);
					this.npcChest.transform.localPosition = new Vector2(-716f, 84f);
				}
				else if (this.agent == this.gc.playerAgent2)
				{
					this.chest.transform.localPosition = new Vector2(-212f, 84f);
					this.npcChest.transform.localPosition = new Vector2(-178f, 84f);
				}
				else if (this.agent == this.gc.playerAgent3)
				{
					this.chest.transform.localPosition = new Vector2(-1712f, -58f);
					this.npcChest.transform.localPosition = new Vector2(-1676f, -106f);
				}
				else if (this.agent == this.gc.playerAgent4)
				{
					this.chest.transform.localPosition = new Vector2(-212f, -58f);
					this.npcChest.transform.localPosition = new Vector2(-178f, -106f);
				}
			}
			this.agent.mainGUI.transform.Find("2Player").Find("ObjectButtons").gameObject.SetActive(false);
			if (this.agent.isPlayer == 2)
			{
				this.objectNameDisplayPanelEdgesImage.color = new Color32(77, byte.MaxValue, 122, byte.MaxValue);
				this.objectNameDisplayBackgroundImage.color = new Color32(0, 64, 24, 192);
			}
			else if (this.agent.isPlayer == 3)
			{
				this.objectNameDisplayPanelEdgesImage.color = new Color32(238, 77, byte.MaxValue, byte.MaxValue);
				this.objectNameDisplayBackgroundImage.color = new Color32(60, 0, 64, 192);
			}
			else if (this.agent.isPlayer == 4)
			{
				this.objectNameDisplayPanelEdgesImage.color = new Color32(byte.MaxValue, 206, 77, byte.MaxValue);
				this.objectNameDisplayBackgroundImage.color = new Color32(64, 49, 0, 192);
			}
			this.agent.mainGUI.transform.Find("2Player").Find("Chest").gameObject.SetActive(true);
			this.agent.mainGUI.transform.Find("2Player").Find("NPCChest").gameObject.SetActive(true);
			this.agent.mainGUI.transform.Find("2Player").Find("UseOn").gameObject.SetActive(false);
			this.agent.mainGUI.transform.Find("2Player").Find("ObjectButtons").gameObject.SetActive(false);
		}
		else
		{
			this.agent.mainGUI.transform.Find("2Player").Find("Chest").gameObject.SetActive(false);
			this.agent.mainGUI.transform.Find("2Player").Find("NPCChest").gameObject.SetActive(false);
			this.agent.mainGUI.transform.Find("2Player").Find("UseOn").gameObject.SetActive(false);
			this.agent.mainGUI.transform.Find("2Player").Find("ObjectButtons").gameObject.SetActive(false);
		}
		this.startingInfo = GameObject.Find("WorldSpaceGUIZoom").transform.Find("StartingInfo").gameObject;
		this.startingInfo2 = GameObject.Find("WorldSpaceGUIZoom").transform.Find("StartingInfo2").gameObject;
		this.tr = base.transform;
		this.takeAllButton = this.chest.transform.GetChild(0).transform.Find("TakeAllButton").GetComponent<Button>();
		if (this.agent.isPlayer == 1)
		{
			Color32 color = new Color32(77, 159, byte.MaxValue, byte.MaxValue);
			this.chest.transform.GetChild(0).transform.Find("PanelEdges").GetComponent<Image>().color = color;
			this.npcChest.transform.GetChild(0).transform.Find("PanelEdges").GetComponent<Image>().color = color;
		}
		else if (this.agent.isPlayer == 3)
		{
			Color32 color2 = new Color32(byte.MaxValue, 77, 147, byte.MaxValue);
			this.chest.transform.GetChild(0).transform.Find("PanelEdges").GetComponent<Image>().color = color2;
			this.npcChest.transform.GetChild(0).transform.Find("PanelEdges").GetComponent<Image>().color = color2;
		}
		else if (this.agent.isPlayer == 4)
		{
			Color32 color3 = new Color32(byte.MaxValue, 199, 77, byte.MaxValue);
			this.chest.transform.GetChild(0).transform.Find("PanelEdges").GetComponent<Image>().color = color3;
			this.npcChest.transform.GetChild(0).transform.Find("PanelEdges").GetComponent<Image>().color = color3;
		}
	}

	public void RealAwakeB()
	{
		this.worldSpaceGUIID = this.gc.worldSpaceGUICount++;
		if (this.gc.coopMode)
		{
			if (this.worldSpaceGUIID == 0)
			{
				this.agent = this.gc.playerAgent2;
			}
			else if (this.worldSpaceGUIID == 1)
			{
				this.agent = this.gc.playerAgent;
			}
			else if (this.worldSpaceGUIID == 2)
			{
				this.agent = this.gc.playerAgent3;
			}
			else if (this.worldSpaceGUIID == 3)
			{
				this.agent = this.gc.playerAgent4;
			}
		}
		if (this.agent == this.gc.playerAgent)
		{
			this.agent.specialAbilityIndicator = this.worldSpaceGUIP1ScalerTR.Find("SpecialAbilityIndicator").GetComponent<SpecialAbilityIndicator>();
		}
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			if (this.agent == this.gc.playerAgent)
			{
				this.agent.mainGUI = GameObject.Find("MainGUI").GetComponent<MainGUI>();
			}
			if (this.agent == this.gc.playerAgent2)
			{
				this.agent.mainGUI = this.gc.mainGUI2;
			}
			if (this.agent == this.gc.playerAgent3)
			{
				this.agent.mainGUI = this.gc.mainGUI3;
			}
			if (this.agent == this.gc.playerAgent4)
			{
				this.agent.mainGUI = this.gc.mainGUI4;
			}
			if (this.agent == this.gc.playerAgent2)
			{
				this.agent.specialAbilityIndicator = this.worldSpaceGUIP2ScalerTR.Find("SpecialAbilityIndicator").GetComponent<SpecialAbilityIndicator>();
			}
			else if (this.agent == this.gc.playerAgent3)
			{
				this.agent.specialAbilityIndicator = this.worldSpaceGUIP3ScalerTR.Find("SpecialAbilityIndicator").GetComponent<SpecialAbilityIndicator>();
			}
			else if (this.agent == this.gc.playerAgent4)
			{
				this.agent.specialAbilityIndicator = this.worldSpaceGUIP4ScalerTR.Find("SpecialAbilityIndicator").GetComponent<SpecialAbilityIndicator>();
			}
		}
	}

	private void Start()
	{
	}

	public void RealStart()
	{
		if (this.agent == null)
		{
			this.agent = this.gc.playerAgent;
		}
		this.mainGUI = this.agent.mainGUI;
		this.mainGUI.invInterface.tooltipParentChest = this.chest.transform.GetChild(0).transform.Find("TooltipParentChest").transform.Find("TooltipParentChest2");
		this.mainGUI.invInterface.tooltipParentNPCChest = this.npcChest.transform.GetChild(0).transform.Find("TooltipParentNPCChest").transform.Find("TooltipParentNPCChest2");
		this.HideObjectButtons();
		this.HideObjectNameDisplay();
		for (int i = 0; i < 12; i++)
		{
			this.ObjectButtonList.Add(new ObjectButton());
			this.ObjectButtonRealList.Add(this.objectButtons.transform.GetChild(0).transform.GetChild(i).GetComponent<Button>());
		}
		this.ShowChest();
		this.ShowNPCChest();
		this.HideChest(this.gc.playerAgent);
		this.HideNPCChest(this.gc.playerAgent);
		this.HideUseOn(this.gc.playerAgent);
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			this.HideChest(this.gc.playerAgent2);
			this.HideNPCChest(this.gc.playerAgent2);
			this.HideUseOn(this.gc.playerAgent2);
			if (this.gc.fourPlayerMode)
			{
				this.HideChest(this.gc.playerAgent3);
				this.HideNPCChest(this.gc.playerAgent3);
				this.HideUseOn(this.gc.playerAgent3);
				this.HideChest(this.gc.playerAgent4);
				this.HideNPCChest(this.gc.playerAgent4);
				this.HideUseOn(this.gc.playerAgent4);
			}
		}
		if (this.agent.controllerTypeSpecific != "Keyboard")
		{
			this.chest.GetComponent<CanvasGroup>().blocksRaycasts = false;
			this.npcChest.GetComponent<CanvasGroup>().blocksRaycasts = false;
			this.useOn.GetComponent<CanvasGroup>().blocksRaycasts = false;
			this.objectButtons.GetComponent<CanvasGroup>().blocksRaycasts = false;
		}
		if (this.gc.coopMode || this.gc.fourPlayerMode || this.agent.controllerType != "Keyboard")
		{
		}
		this.SetStartingInfo();
	}

	public void RealStartB()
	{
		if (this.agent == null)
		{
			this.agent = this.gc.playerAgent;
		}
		this.SetStartingInfo();
	}

	public void EnterWorldSpaceGUI()
	{
		this.overInterface = true;
	}

	public void ExitWorldSpaceGUI()
	{
		this.overInterface = false;
	}

	public void HideEverything()
	{
		bool flag = false;
		try
		{
			this.interactionObject.GetComponent<PlayfieldObject>().StopInteraction();
			if (this.gc.levelTransitioning)
			{
				flag = true;
			}
		}
		catch
		{
			flag = true;
		}
		if (flag)
		{
			if (this.openedChest)
			{
				this.HideChest(this.gc.playerAgent);
			}
			if (this.openedNPCChest)
			{
				this.HideNPCChest(this.gc.playerAgent);
			}
			if (this.openedUseOn)
			{
				this.HideUseOn(this.gc.playerAgent);
			}
			if (this.openedObjectButtons)
			{
				this.HideObjectButtons();
			}
			if (this.openedObjectNameDisplay)
			{
				this.HideObjectNameDisplay();
			}
		}
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			this.HideChest(this.gc.playerAgent2);
			this.HideNPCChest(this.gc.playerAgent2);
			this.HideUseOn(this.gc.playerAgent2);
			if (this.gc.fourPlayerMode)
			{
				this.HideChest(this.gc.playerAgent3);
				this.HideNPCChest(this.gc.playerAgent3);
				this.HideUseOn(this.gc.playerAgent3);
				this.HideChest(this.gc.playerAgent4);
				this.HideNPCChest(this.gc.playerAgent4);
				this.HideUseOn(this.gc.playerAgent4);
			}
		}
	}

	public void HideEverything2()
	{
		if (this.openedChest)
		{
			this.HideChest(this.gc.playerAgent);
		}
		if (this.openedNPCChest)
		{
			this.HideNPCChest(this.gc.playerAgent);
		}
		if (this.openedUseOn)
		{
			this.HideUseOn(this.gc.playerAgent);
		}
		if (this.openedObjectButtons)
		{
			this.HideObjectButtons();
		}
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			this.HideChest(this.gc.playerAgent2);
			this.HideNPCChest(this.gc.playerAgent2);
			this.HideUseOn(this.gc.playerAgent2);
			if (this.gc.fourPlayerMode)
			{
				this.HideChest(this.gc.playerAgent3);
				this.HideNPCChest(this.gc.playerAgent3);
				this.HideUseOn(this.gc.playerAgent3);
				this.HideChest(this.gc.playerAgent4);
				this.HideNPCChest(this.gc.playerAgent4);
				this.HideUseOn(this.gc.playerAgent4);
			}
		}
	}

	public void DestroyStartingInfo()
	{
		this.destroyStartingInfo = true;
	}

	public void SetStartingInfo()
	{
		if (this.gc.levelEditing || this.gc.customCampaign || this.gc.streamingWorld)
		{
			this.destroyStartingInfo = true;
		}
		if (!this.gc.sessionData.gotData || this.gc.arcadeMode)
		{
			base.StartCoroutine(this.SetStartingInfo2());
		}
		else
		{
			this.SetTooltipImages();
		}
	}

	private IEnumerator SetStartingInfo2()
	{
		while (!this.gc.loadCompleteEarly)
		{
			yield return null;
		}
		if (this.agent.isPlayer != 1)
		{
			while (!this.gc.worldSpaceGUI.didSetStartingInfoRevert)
			{
				yield return null;
			}
		}
		if (this.gc.customCampaign)
		{
			this.destroyStartingInfo = true;
		}
		this.startingInfo.gameObject.SetActive(true);
		this.startingInfo2.gameObject.SetActive(true);
		GameObject myStartingInfo;
		if (this.agent.isPlayer == 1)
		{
			myStartingInfo = this.startingInfo;
		}
		else if (this.gc.coopMode)
		{
			if (this.gc.sessionDataBig.player1Controller == "Keyboard")
			{
				myStartingInfo = this.startingInfo2;
			}
			else
			{
				myStartingInfo = this.startingInfo2;
				if (this.startingInfo != null)
				{
					this.startingInfo2.SetActive(false);
				}
			}
		}
		else if (this.gc.fourPlayerMode)
		{
			if (this.gc.sessionDataBig.player1Controller == "Keyboard")
			{
				myStartingInfo = this.startingInfo2;
			}
			else if (this.agent.isPlayer == 2)
			{
				myStartingInfo = this.startingInfo2;
				if (this.startingInfo != null)
				{
					this.startingInfo2.SetActive(false);
				}
			}
			else
			{
				myStartingInfo = this.startingInfo2;
				this.startingInfo2.SetActive(false);
			}
		}
		else
		{
			myStartingInfo = this.startingInfo2;
			this.startingInfo2.SetActive(false);
		}
		if (this.gc.arcadeMode)
		{
			this.startingInfo.SetActive(false);
			this.startingInfo2.SetActive(false);
		}
		if (!this.gc.coopMode && !this.gc.fourPlayerMode && this.startingInfo2 != null)
		{
			this.startingInfo2.SetActive(false);
		}
		if (myStartingInfo != null)
		{
			Text component = myStartingInfo.transform.Find("InstructionText1").GetComponent<Text>();
			Text component2 = myStartingInfo.transform.Find("InstructionText2").GetComponent<Text>();
			Text component3 = myStartingInfo.transform.Find("InstructionText3").GetComponent<Text>();
			Text component4 = myStartingInfo.transform.Find("InstructionText4").GetComponent<Text>();
			Text component5 = myStartingInfo.transform.Find("InstructionText5").GetComponent<Text>();
			Text component6 = myStartingInfo.transform.Find("InstructionText6").GetComponent<Text>();
			Text component7 = myStartingInfo.transform.Find("InstructionText7").GetComponent<Text>();
			Text component8 = myStartingInfo.transform.Find("InstructionText8").GetComponent<Text>();
			Text component9 = myStartingInfo.transform.Find("InstructionText9").GetComponent<Text>();
			Text component10 = myStartingInfo.transform.Find("InstructionText10").GetComponent<Text>();
			Text component11 = myStartingInfo.transform.Find("InstructionText11").GetComponent<Text>();
			Text component12 = myStartingInfo.transform.Find("InstructionText12").GetComponent<Text>();
			Text component13 = myStartingInfo.transform.Find("InstructionText13").GetComponent<Text>();
			Image component14 = myStartingInfo.transform.Find("InstructionTextImage1").GetComponent<Image>();
			Image component15 = myStartingInfo.transform.Find("InstructionTextImage2").GetComponent<Image>();
			Image component16 = myStartingInfo.transform.Find("InstructionTextImage3").GetComponent<Image>();
			Image component17 = myStartingInfo.transform.Find("InstructionTextImage4").GetComponent<Image>();
			Image component18 = myStartingInfo.transform.Find("InstructionTextImage5").GetComponent<Image>();
			Image component19 = myStartingInfo.transform.Find("InstructionTextImage6").GetComponent<Image>();
			Image component20 = myStartingInfo.transform.Find("InstructionTextImage7").GetComponent<Image>();
			Image component21 = myStartingInfo.transform.Find("InstructionTextImage8").GetComponent<Image>();
			Image component22 = myStartingInfo.transform.Find("InstructionTextImage9").GetComponent<Image>();
			Image component23 = myStartingInfo.transform.Find("InstructionTextImage10").GetComponent<Image>();
			Image component24 = myStartingInfo.transform.Find("InstructionTextImage11").GetComponent<Image>();
			Image component25 = myStartingInfo.transform.Find("InstructionTextImage12").GetComponent<Image>();
			Image component26 = myStartingInfo.transform.Find("InstructionTextImage13").GetComponent<Image>();
			Image component27 = myStartingInfo.transform.Find("InstructionTextImage14").GetComponent<Image>();
			if (this.agent.controllerType != "Keyboard")
			{
				component.text = this.gc.nameDB.GetName("StartingMove", "Interface");
				component2.text = this.gc.nameDB.GetName("StartingAim", "Interface");
				component3.text = this.gc.nameDB.GetName("StartingAttack", "Interface");
				component4.text = this.gc.nameDB.GetName("StartingSpecialAbility", "Interface");
				component5.text = this.gc.nameDB.GetName("StartingInteract", "Interface");
				component6.text = this.gc.nameDB.GetName("StartingInventory", "Interface");
				component7.text = this.gc.nameDB.GetName("StartingQuests", "Interface");
				component8.text = this.gc.nameDB.GetName("StartingCancel", "Interface");
				component9.text = this.gc.nameDB.GetName("StartingStats", "Interface");
				component10.text = this.gc.nameDB.GetName("StartingToolbar", "Interface");
				component11.text = this.gc.nameDB.GetName("StartingCycle", "Interface");
				component12.text = this.gc.nameDB.GetName("StartingExtraInfo", "Interface");
				if (!this.gc.coopMode)
				{
					component13.text = this.gc.nameDB.GetName("StartingTeleportToObjective", "Interface");
				}
				else
				{
					component13.text = this.gc.nameDB.GetName("StartingTeleportToOtherPlayer", "Interface");
				}
				Vector3 localPosition = component.rectTransform.localPosition;
				Vector3 localPosition2 = component2.rectTransform.localPosition;
				Vector3 localPosition3 = component3.rectTransform.localPosition;
				Vector3 localPosition4 = component4.rectTransform.localPosition;
				Vector3 localPosition5 = component5.rectTransform.localPosition;
				Vector3 localPosition6 = component6.rectTransform.localPosition;
				Vector3 localPosition7 = component7.rectTransform.localPosition;
				Vector3 localPosition8 = component8.rectTransform.localPosition;
				Vector3 localPosition9 = component9.rectTransform.localPosition;
				Vector3 localPosition10 = component10.rectTransform.localPosition;
				Vector3 localPosition11 = component11.rectTransform.localPosition;
				Vector3 localPosition12 = component12.rectTransform.localPosition;
				Vector3 localPosition13 = component13.rectTransform.localPosition;
				if (!this.didSetStartingInfo && !this.didSetStartingInfoPositions)
				{
					component.rectTransform.localPosition = new Vector3(localPosition.x + 20f, localPosition.y, localPosition.z);
					component2.rectTransform.localPosition = new Vector3(localPosition.x + 20f, localPosition2.y, localPosition2.z);
					component3.rectTransform.localPosition = new Vector3(localPosition.x + 20f, localPosition3.y, localPosition3.z);
					component4.rectTransform.localPosition = new Vector3(localPosition.x + 20f, localPosition4.y, localPosition4.z);
					component5.rectTransform.localPosition = new Vector3(localPosition.x + 20f, localPosition5.y, localPosition5.z);
					component6.rectTransform.localPosition = new Vector3(localPosition.x + 20f, localPosition6.y, localPosition6.z);
					component7.rectTransform.localPosition = new Vector3(localPosition.x + 20f, localPosition7.y, localPosition7.z);
					component8.rectTransform.localPosition = new Vector3(localPosition.x + 20f, localPosition8.y, localPosition8.z);
					component9.rectTransform.localPosition = new Vector3(localPosition.x + 20f, localPosition9.y, localPosition9.z);
					component10.rectTransform.localPosition = new Vector3(localPosition.x + 20f, localPosition10.y, localPosition10.z);
					component11.rectTransform.localPosition = new Vector3(localPosition.x + 60f, localPosition11.y, localPosition11.z);
					component12.rectTransform.localPosition = new Vector3(localPosition.x + 20f, localPosition12.y, localPosition10.z);
					component13.rectTransform.localPosition = new Vector3(localPosition.x + 20f, localPosition13.y, localPosition10.z);
					this.gc.worldSpaceGUI.didSetStartingInfoPositions = true;
					try
					{
						this.gc.worldSpaceGUI2.didSetStartingInfoPositions = true;
					}
					catch
					{
					}
					try
					{
						this.gc.worldSpaceGUI3.didSetStartingInfoPositions = true;
					}
					catch
					{
					}
					try
					{
						this.gc.worldSpaceGUI4.didSetStartingInfoPositions = true;
					}
					catch
					{
					}
				}
				if (this.gc.demoMode)
				{
					this.SetTooltipImages();
				}
				ControllerMap controllerMap;
				if (this.agent.isPlayer == 1)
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
				List<string> list = new List<string>();
				try
				{
					if (controllerMap != null)
					{
						foreach (ActionElementMap actionElementMap in controllerMap.AllMaps)
						{
							list.Add(actionElementMap.elementIdentifierName);
						}
						component14.sprite = this.gc.playerControl.buttonAnalogL;
						component15.sprite = this.gc.playerControl.buttonAnalogR;
						if (this.gc.consoleVersion)
						{
							component16.sprite = this.gc.playerControl.buttonRT;
							component17.sprite = this.gc.playerControl.buttonLT;
							component18.sprite = this.gc.playerControl.buttonA;
							if (this.gc.switchVersion)
							{
								component19.sprite = this.gc.playerControl.buttonY;
							}
							else
							{
								component19.sprite = this.gc.playerControl.buttonX;
							}
							if (this.gc.switchVersion)
							{
								component20.sprite = this.gc.playerControl.buttonX;
							}
							else
							{
								component20.sprite = this.gc.playerControl.buttonY;
							}
							component21.sprite = this.gc.playerControl.buttonB;
							component22.sprite = this.gc.playerControl.buttonBack;
							component23.sprite = this.gc.playerControl.buttonDPad;
							component24.sprite = this.gc.playerControl.buttonLB;
							component25.sprite = this.gc.playerControl.buttonRB;
							component26.sprite = this.gc.playerControl.buttonA;
							if (this.gc.switchVersion)
							{
								component27.sprite = this.gc.playerControl.buttonX;
							}
							else
							{
								component27.sprite = this.gc.playerControl.buttonY;
							}
							component16.sprite = this.gc.playerControl.buttonRT;
							component17.sprite = this.gc.playerControl.buttonLT;
							component18.sprite = this.gc.playerControl.buttonA;
							if (this.gc.switchVersion)
							{
								component19.sprite = this.gc.playerControl.buttonY;
							}
							else
							{
								component19.sprite = this.gc.playerControl.buttonX;
							}
							if (this.gc.switchVersion)
							{
								component20.sprite = this.gc.playerControl.buttonX;
							}
							else
							{
								component20.sprite = this.gc.playerControl.buttonY;
							}
							component21.sprite = this.gc.playerControl.buttonB;
							component22.sprite = this.gc.playerControl.buttonBack;
							component23.sprite = this.gc.playerControl.buttonDPad;
							component24.sprite = this.gc.playerControl.buttonLB;
							component25.sprite = this.gc.playerControl.buttonRB;
							component26.sprite = this.gc.playerControl.buttonA;
							if (this.gc.switchVersion)
							{
								component27.sprite = this.gc.playerControl.buttonX;
							}
							else
							{
								component27.sprite = this.gc.playerControl.buttonY;
							}
						}
						else
						{
							if (controllerMap.GetFirstButtonMapWithAction("AttackJ") != null)
							{
								component16.sprite = this.gc.menuGUI.GetButtonSprite(controllerMap.GetFirstButtonMapWithAction("AttackJ").elementIdentifierName);
							}
							if (controllerMap.GetFirstButtonMapWithAction("SpecialAbilityJ") != null)
							{
								component17.sprite = this.gc.menuGUI.GetButtonSprite(controllerMap.GetFirstButtonMapWithAction("SpecialAbilityJ").elementIdentifierName);
							}
							if (controllerMap.GetFirstButtonMapWithAction("InteractJ") != null)
							{
								component18.sprite = this.gc.menuGUI.GetButtonSprite(controllerMap.GetFirstButtonMapWithAction("InteractJ").elementIdentifierName);
							}
							if (controllerMap.GetFirstButtonMapWithAction("InventoryJ") != null)
							{
								component19.sprite = this.gc.menuGUI.GetButtonSprite(controllerMap.GetFirstButtonMapWithAction("InventoryJ").elementIdentifierName);
							}
							if (controllerMap.GetFirstButtonMapWithAction("QuestsJ") != null)
							{
								component20.sprite = this.gc.menuGUI.GetButtonSprite(controllerMap.GetFirstButtonMapWithAction("QuestsJ").elementIdentifierName);
							}
							if (controllerMap.GetFirstButtonMapWithAction("CancelJ") != null)
							{
								component21.sprite = this.gc.menuGUI.GetButtonSprite(controllerMap.GetFirstButtonMapWithAction("CancelJ").elementIdentifierName);
							}
							if (controllerMap.GetFirstButtonMapWithAction("StatsJ") != null)
							{
								component22.sprite = this.gc.menuGUI.GetButtonSprite(controllerMap.GetFirstButtonMapWithAction("StatsJ").elementIdentifierName);
							}
							component23.sprite = this.gc.playerControl.buttonDPad;
							if (controllerMap.GetFirstButtonMapWithAction("SelectPrevJ") != null)
							{
								component24.sprite = this.gc.menuGUI.GetButtonSprite(controllerMap.GetFirstButtonMapWithAction("SelectPrevJ").elementIdentifierName);
							}
							if (controllerMap.GetFirstButtonMapWithAction("SelectNextJ") != null)
							{
								component25.sprite = this.gc.menuGUI.GetButtonSprite(controllerMap.GetFirstButtonMapWithAction("SelectNextJ").elementIdentifierName);
							}
							if (controllerMap.GetFirstButtonMapWithAction("InteractJ") != null)
							{
								component26.sprite = this.gc.menuGUI.GetButtonSprite(controllerMap.GetFirstButtonMapWithAction("InteractJ").elementIdentifierName);
							}
							if (controllerMap.GetFirstButtonMapWithAction("QuestsJ") != null)
							{
								component27.sprite = this.gc.menuGUI.GetButtonSprite(controllerMap.GetFirstButtonMapWithAction("QuestsJ").elementIdentifierName);
							}
							if (controllerMap.GetFirstElementMapWithAction("AttackJ") != null)
							{
								component16.sprite = this.gc.menuGUI.GetButtonSprite(controllerMap.GetFirstElementMapWithAction("AttackJ").elementIdentifierName);
							}
							if (controllerMap.GetFirstElementMapWithAction("SpecialAbilityJ") != null)
							{
								component17.sprite = this.gc.menuGUI.GetButtonSprite(controllerMap.GetFirstElementMapWithAction("SpecialAbilityJ").elementIdentifierName);
							}
							if (controllerMap.GetFirstElementMapWithAction("InteractJ") != null)
							{
								component18.sprite = this.gc.menuGUI.GetButtonSprite(controllerMap.GetFirstElementMapWithAction("InteractJ").elementIdentifierName);
							}
							if (controllerMap.GetFirstElementMapWithAction("InventoryJ") != null)
							{
								component19.sprite = this.gc.menuGUI.GetButtonSprite(controllerMap.GetFirstElementMapWithAction("InventoryJ").elementIdentifierName);
							}
							if (controllerMap.GetFirstElementMapWithAction("QuestsJ") != null)
							{
								component20.sprite = this.gc.menuGUI.GetButtonSprite(controllerMap.GetFirstElementMapWithAction("QuestsJ").elementIdentifierName);
							}
							if (controllerMap.GetFirstElementMapWithAction("CancelJ") != null)
							{
								component21.sprite = this.gc.menuGUI.GetButtonSprite(controllerMap.GetFirstElementMapWithAction("CancelJ").elementIdentifierName);
							}
							if (controllerMap.GetFirstElementMapWithAction("StatsJ") != null)
							{
								component22.sprite = this.gc.menuGUI.GetButtonSprite(controllerMap.GetFirstElementMapWithAction("StatsJ").elementIdentifierName);
							}
							component23.sprite = this.gc.playerControl.buttonDPad;
							if (controllerMap.GetFirstElementMapWithAction("SelectPrevJ") != null)
							{
								component24.sprite = this.gc.menuGUI.GetButtonSprite(controllerMap.GetFirstElementMapWithAction("SelectPrevJ").elementIdentifierName);
							}
							if (controllerMap.GetFirstElementMapWithAction("SelectNextJ") != null)
							{
								component25.sprite = this.gc.menuGUI.GetButtonSprite(controllerMap.GetFirstElementMapWithAction("SelectNextJ").elementIdentifierName);
							}
							if (controllerMap.GetFirstElementMapWithAction("InteractJ") != null)
							{
								component26.sprite = this.gc.menuGUI.GetButtonSprite(controllerMap.GetFirstElementMapWithAction("InteractJ").elementIdentifierName);
							}
							if (controllerMap.GetFirstElementMapWithAction("QuestsJ") != null)
							{
								component27.sprite = this.gc.menuGUI.GetButtonSprite(controllerMap.GetFirstElementMapWithAction("QuestsJ").elementIdentifierName);
							}
						}
						this.mainGUI.invInterface.instructionTextImage1.sprite = this.gc.menuGUI.GetButtonSprite(list[6]);
						this.mainGUI.invInterface.instructionTextImage2.sprite = this.gc.menuGUI.GetButtonSprite(list[7]);
						this.mainGUI.invInterface.instructionTextImage3.sprite = this.gc.playerControl.buttonDPad;
						this.mainGUI.invInterface.instructionTextImage4.sprite = this.gc.playerControl.buttonRT;
						this.SetTooltipImages();
					}
					else
					{
						component14.sprite = this.gc.playerControl.buttonAnalogL;
						component15.sprite = this.gc.playerControl.buttonAnalogR;
						component16.sprite = this.gc.playerControl.buttonRT;
						component17.sprite = this.gc.playerControl.buttonLT;
						component18.sprite = this.gc.playerControl.buttonA;
						if (this.gc.switchVersion)
						{
							component19.sprite = this.gc.playerControl.buttonY;
						}
						else
						{
							component19.sprite = this.gc.playerControl.buttonX;
						}
						if (this.gc.switchVersion)
						{
							component20.sprite = this.gc.playerControl.buttonX;
						}
						else
						{
							component20.sprite = this.gc.playerControl.buttonY;
						}
						component21.sprite = this.gc.playerControl.buttonB;
						component22.sprite = this.gc.playerControl.buttonBack;
						component23.sprite = this.gc.playerControl.buttonDPad;
						component24.sprite = this.gc.playerControl.buttonLB;
						component25.sprite = this.gc.playerControl.buttonRB;
						component26.sprite = this.gc.playerControl.buttonA;
						if (this.gc.switchVersion)
						{
							component27.sprite = this.gc.playerControl.buttonX;
						}
						else
						{
							component27.sprite = this.gc.playerControl.buttonY;
						}
						this.mainGUI.invInterface.instructionTextImage1.sprite = this.gc.playerControl.buttonA;
						this.mainGUI.invInterface.instructionTextImage2.sprite = this.gc.playerControl.buttonB;
						this.mainGUI.invInterface.instructionTextImage3.sprite = this.gc.playerControl.buttonDPad;
						this.mainGUI.invInterface.instructionTextImage4.sprite = this.gc.playerControl.buttonRT;
						this.SetTooltipImages();
					}
				}
				catch
				{
					Debug.LogError("Failed to load buttons");
				}
			}
			else
			{
				ControllerMap controllerMap2 = this.gc.playerControl.rewiredPlayer[0].controllers.maps.GetFirstMapInCategory(ControllerType.Keyboard, 0, "Keyboard");
				List<string> list2 = new List<string>();
				foreach (ActionElementMap actionElementMap2 in controllerMap2.AllMaps)
				{
					list2.Add(actionElementMap2.elementIdentifierName);
				}
				component.text = string.Concat(new string[]
				{
					"<color=yellow>",
					this.gc.menuGUI.FixText(list2[3]),
					", ",
					this.gc.menuGUI.FixText(list2[2]),
					", ",
					this.gc.menuGUI.FixText(list2[0]),
					", ",
					this.gc.menuGUI.FixText(list2[1]),
					"</color> - ",
					this.gc.nameDB.GetName("StartingMove", "Interface")
				});
				if (controllerMap2.GetFirstButtonMapWithAction("InteractK") != null)
				{
					component4.text = "<color=yellow>" + this.gc.menuGUI.FixText(controllerMap2.GetFirstButtonMapWithAction("InteractK").elementIdentifierName) + "</color> - " + this.gc.nameDB.GetName("StartingInteract", "Interface");
				}
				if (controllerMap2.GetFirstButtonMapWithAction("InventoryK") != null)
				{
					component5.text = "<color=yellow>" + this.gc.menuGUI.FixText(controllerMap2.GetFirstButtonMapWithAction("InventoryK").elementIdentifierName) + "</color> - " + this.gc.nameDB.GetName("StartingInventory", "Interface");
				}
				if (controllerMap2.GetFirstButtonMapWithAction("QuestsK") != null)
				{
					component6.text = "<color=yellow>" + this.gc.menuGUI.FixText(controllerMap2.GetFirstButtonMapWithAction("QuestsK").elementIdentifierName) + "</color> - " + this.gc.nameDB.GetName("StartingQuests", "Interface");
				}
				if (controllerMap2.GetFirstButtonMapWithAction("StatsK") != null)
				{
					component7.text = "<color=yellow>" + this.gc.menuGUI.FixText(controllerMap2.GetFirstButtonMapWithAction("StatsK").elementIdentifierName) + "</color> - " + this.gc.nameDB.GetName("StartingStats", "Interface");
				}
				component8.text = "<color=yellow>" + this.gc.nameDB.GetName("StartingNums", "Interface") + "</color> - " + this.gc.nameDB.GetName("StartingToolbar", "Interface");
				component9.text = "<color=yellow>" + this.gc.nameDB.GetName("StartingMouseWheel", "Interface") + "</color> - " + this.gc.nameDB.GetName("StartingCycle", "Interface");
				if (controllerMap2.GetFirstButtonMapWithAction("UseHealthK") != null)
				{
					component10.text = "<color=yellow>" + this.gc.menuGUI.FixText(controllerMap2.GetFirstButtonMapWithAction("UseHealthK").elementIdentifierName) + "</color> - " + this.gc.nameDB.GetName("StartingUseHealth", "Interface");
				}
				if (controllerMap2.GetFirstButtonMapWithAction("ExtraInfo") != null)
				{
					component11.text = "<color=yellow>" + this.gc.menuGUI.FixText(controllerMap2.GetFirstButtonMapWithAction("ExtraInfo").elementIdentifierName) + "</color> - " + this.gc.nameDB.GetName("StartingExtraInfo", "Interface");
				}
				if (!this.gc.coopMode)
				{
					if (controllerMap2.GetFirstButtonMapWithAction("TeleportToObjective") != null)
					{
						component12.text = "<color=yellow>" + this.gc.menuGUI.FixText(controllerMap2.GetFirstButtonMapWithAction("TeleportToObjective").elementIdentifierName) + "</color> - " + this.gc.nameDB.GetName("StartingTeleportToObjective2", "Interface");
					}
				}
				else if (controllerMap2.GetFirstButtonMapWithAction("TeleportToObjective") != null)
				{
					component12.text = "<color=yellow>" + this.gc.menuGUI.FixText(controllerMap2.GetFirstButtonMapWithAction("TeleportToObjective").elementIdentifierName) + "</color> - " + this.gc.nameDB.GetName("StartingTeleportToOtherPlayer", "Interface");
				}
				component13.text = string.Empty;
				list2.Clear();
				controllerMap2 = this.gc.playerControl.rewiredPlayer[0].controllers.maps.GetFirstMapInCategory(ControllerType.Mouse, 0, "Keyboard");
				list2 = new List<string>();
				foreach (ActionElementMap actionElementMap3 in controllerMap2.AllMaps)
				{
					list2.Add(actionElementMap3.elementIdentifierName);
				}
				component2.text = "<color=yellow>" + this.gc.menuGUI.FixText(this.gc.menuGUI.FixText(list2[0])) + "</color> - " + this.gc.nameDB.GetName("StartingAttack", "Interface");
				component3.text = "<color=yellow>" + this.gc.menuGUI.FixText(this.gc.menuGUI.FixText(list2[1])) + "</color> - " + this.gc.nameDB.GetName("StartingSpecialAbility2", "Interface");
				component14.enabled = false;
				component15.enabled = false;
				component16.enabled = false;
				component17.enabled = false;
				component18.enabled = false;
				component19.enabled = false;
				component20.enabled = false;
				component21.enabled = false;
				component22.enabled = false;
				component23.enabled = false;
				component24.enabled = false;
				component25.enabled = false;
				component26.enabled = false;
				component27.enabled = false;
			}
		}
		if (this.destroyStartingInfo && this.startingInfo != null)
		{
			this.startingInfo.gameObject.SetActive(false);
			this.startingInfo2.gameObject.SetActive(false);
		}
		this.didSetStartingInfo = true;
		this.didSetStartingInfoRevert = true;
		yield break;
	}

	public void SetTooltipImages()
	{
		if (!this.didSetTooltipImages)
		{
			for (int i = 0; i < 2; i++)
			{
				this.mainGUI.invInterface.tooltipButtonImage2[i].sprite = this.gc.playerControl.buttonDPad;
				this.mainGUI.invInterface.tooltipButtonImage3[i].sprite = this.gc.playerControl.buttonRT;
				this.mainGUI.invInterface.tooltipButtonImage4[i].sprite = this.gc.playerControl.buttonLT;
				this.mainGUI.invInterface.tooltipButtonImage[i].sprite = this.gc.playerControl.buttonA;
			}
			this.didSetTooltipImages = true;
		}
	}

	public void ShowObjectButtons(GameObject go, List<string> buttons, List<string> buttonsExtra, List<int> buttonPrices)
	{
		if (buttons.Count == 0)
		{
			go.GetComponent<PlayfieldObject>().StopInteraction();
		}
		else
		{
			if (!this.gc.audioHandler.soundsPlayingRecently.Contains("OperatingElectronicsSuccess"))
			{
				this.gc.audioHandler.Play(this.agent, "ShowInterface");
			}
			this.agent.mainGUI.invInterface.HideTarget();
			if (this.agent.mainGUI.invInterface.draggedInvItem != null)
			{
				this.agent.mainGUI.invInterface.PutDraggedItemBack();
			}
			foreach (ObjectButton objectButton in this.ObjectButtonList)
			{
				objectButton.buttonName = string.Empty;
				objectButton.buttonPrice = 0;
			}
			this.openedObjectButtons = true;
			this.openedObjectButtons2 = true;
			this.agent.worldSpaceGUI.objectButtons.GetComponent<Canvas>().enabled = true;
			if (this.gc.playerAgent.controllerType == "Keyboard")
			{
				this.agent.worldSpaceGUI.objectButtons.GetComponent<GraphicRaycaster>().enabled = true;
			}
			this.ShowObjectNameDisplay();
			base.StartCoroutine(this.mainGUI.ShowInterfaceAnim("ObjectButtons"));
			base.StartCoroutine(this.mainGUI.ShowInterfaceAnim("ObjectNameDisplay"));
			if (!this.gc.coopMode && !this.gc.fourPlayerMode)
			{
				this.objectButtons.transform.position = new Vector3(go.transform.position.x, go.transform.position.y, 0f);
			}
			this.interactionObject = go;
			if (!buttons.Contains("Done"))
			{
				buttons.Add("Done");
			}
			int num = 0;
			foreach (string text in buttons)
			{
				GameObject gameObject = this.objectButtons.transform.GetChild(0).transform.GetChild(num).gameObject;
				ButtonHelper component = gameObject.GetComponent<ButtonHelper>();
				gameObject.SetActive(true);
				component.justOpened = true;
				if (num == 0)
				{
					component.buttonEdgesImage.sprite = component.edgesNoBottom;
				}
				else if (num == buttons.Count - 1)
				{
					component.buttonEdgesImage.sprite = component.edgesNoTop;
				}
				else
				{
					component.buttonEdgesImage.sprite = component.edgesNoTopOrBottom;
				}
				Text component2 = this.objectButtons.transform.GetChild(0).transform.GetChild(num).gameObject.transform.Find("Text").GetComponent<Text>();
				if (this.agent.personalObjectButtonsType == "Kick" || this.agent.personalObjectButtonsType == "Ban")
				{
					component2.text = text;
				}
				else
				{
					component2.text = this.gc.nameDB.GetName(text, "Interface");
				}
				if (buttonsExtra.Count > 0 && num <= buttonsExtra.Count - 1)
				{
					Text text2 = component2;
					text2.text += buttonsExtra[num];
				}
				this.ObjectButtonList[num].buttonName = text;
				if (num <= buttonPrices.Count - 1 && buttonPrices[num] != 0)
				{
					if (buttonPrices[num] == 6789)
					{
						Text text3 = component2;
						text3.text = text3.text + " - 1 " + this.gc.nameDB.GetName("Banana", "Interface");
						this.ObjectButtonList[num].buttonPrice = buttonPrices[num];
					}
					else if (buttonPrices[num] == 6666)
					{
						Text text4 = component2;
						text4.text = text4.text + " - " + this.gc.nameDB.GetName("HiringVoucher", "Interface");
						this.ObjectButtonList[num].buttonPrice = buttonPrices[num];
					}
					else
					{
						Text text5 = component2;
						text5.text = text5.text + " - $" + buttonPrices[num];
						this.ObjectButtonList[num].buttonPrice = buttonPrices[num];
					}
				}
				num++;
			}
			this.timeOnObjectButtons = 0.25f;
			this.intObject = go;
			if (go.GetComponent<PlayfieldObject>().playfieldObjectType == "Agent")
			{
				this.agent.statusEffects.TempExitBox();
				this.agent.statusEffects.RemoveInvisibleLimited();
			}
			this.mainGUI.curSelected = this.objectButtons.transform.GetChild(0).transform.GetChild(0).GetComponent<Selectable>();
			this.mainGUI.curSelectedChild = 0;
			this.mainGUI.HideEverything();
		}
	}

	public void HideObjectButtons()
	{
		if (this.openedObjectButtons)
		{
			bool flag = true;
			for (int i = 0; i < this.gc.soundHelperList.Count; i++)
			{
				if ((this.gc.soundHelperList[i].clipName == "DoorKnock" || this.gc.soundHelperList[i].clipName == "AgentOK" || this.gc.soundHelperList[i].clipName == "AgentJoin" || this.gc.soundHelperList[i].clipName == "BuyItem" || this.gc.soundHelperList[i].clipName == "ShowInterface" || this.gc.soundHelperList[i].clipName == "RapOnWindow" || this.gc.soundHelperList[i].clipName == "SelectItem" || this.gc.soundHelperList[i].clipName == "Operating" || this.gc.soundHelperList[i].clipName == "AgentRevive" || this.gc.soundHelperList[i].clipName == "SecurityShutdown" || this.gc.soundHelperList[i].clipName == "Heal" || this.gc.soundHelperList[i].clipName == "BeginCombine" || this.gc.soundHelperList[i].clipName == "HighVolume" || this.gc.soundHelperList[i].clipName == "SellItem" || this.gc.soundHelperList[i].clipName == "TakeMoney" || this.gc.soundHelperList[i].clipName == "ToiletPurge" || this.gc.soundHelperList[i].clipName == "InstallMalware" || this.gc.soundHelperList[i].clipName == "SatelliteBroadcast" || this.gc.soundHelperList[i].clipName == "SatelliteAdjust" || this.gc.soundHelperList[i].clipName == "ToiletTeleportIn" || this.gc.soundHelperList[i].clipName == "SpinRecordSuccess" || this.gc.soundHelperList[i].clipName == "SpinRecordFail" || this.gc.soundHelperList[i].clipName == "ATMDeposit" || this.gc.soundHelperList[i].clipName == "ThrowMoneyInWell" || this.gc.soundHelperList[i].clipName == "ChatMessage" || this.gc.soundHelperList[i].clipName == "BuyItem" || this.gc.soundHelperList[i].clipName == "RefillWaterCannon" || this.gc.soundHelperList[i].clipName == "DoorOpen" || this.gc.soundHelperList[i].clipName == "MeleeHitAgentCutSmallClients" || this.gc.soundHelperList[i].clipName == "ChatCommand" || this.gc.soundHelperList[i].clipName == "UseSyringe" || this.gc.soundHelperList[i].clipName == "DeliverPackage" || this.gc.soundHelperList[i].clipName == "OilChangeHealth" || this.gc.soundHelperList[i].clipName == "EnterMech" || this.gc.soundHelperList[i].clipName == "Success" || this.gc.soundHelperList[i].clipName == "CantDo") && this.gc.soundHelperList[i].clipTicks == 0)
				{
					flag = false;
				}
			}
			if (flag && !this.dontPlayCloseSound)
			{
				this.gc.audioHandler.Play(this.agent, "HideInterface");
			}
		}
		this.openedObjectButtons = false;
		if (!this.gc.loadComplete)
		{
			IEnumerator enumerator = this.objectButtons.transform.GetChild(0).transform.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					Transform transform = (Transform)obj;
					transform.gameObject.SetActive(false);
				}
			}
			finally
			{
				IDisposable disposable;
				if ((disposable = enumerator as IDisposable) != null)
				{
					disposable.Dispose();
				}
			}
			this.agent.worldSpaceGUI.objectButtons.GetComponent<Canvas>().enabled = false;
			this.agent.worldSpaceGUI.objectButtons.GetComponent<GraphicRaycaster>().enabled = false;
		}
		else if (!this.justClosedObjectButtons)
		{
			this.justClosedObjectButtons = true;
			base.StartCoroutine(this.mainGUI.HideInterfaceAnim("ObjectButtons"));
		}
		foreach (ObjectButton objectButton in this.ObjectButtonList)
		{
			objectButton.buttonName = null;
		}
		this.overInterface = false;
	}

	public void RefreshObjectButtons(PlayfieldObject myObject)
	{
		base.StartCoroutine(this.RefreshObjectButtons2(myObject));
	}

	public IEnumerator RefreshObjectButtons2(PlayfieldObject myObject)
	{
		int myButtonNum = this.mainGUI.curSelectedChild;
		yield return null;
		IEnumerator enumerator = this.objectButtons.transform.GetChild(0).transform.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				Transform transform = (Transform)obj;
				transform.gameObject.SetActive(false);
			}
		}
		finally
		{
			IDisposable disposable;
			if ((disposable = enumerator as IDisposable) != null)
			{
				disposable.Dispose();
			}
		}
		myObject.DetermineButtons();
		if (myObject.buttonsBeforePush > 2 || myObject.objectName == "Elevator")
		{
			myObject.ShowObjectButtons();
			this.mainGUI.curSelected = this.objectButtons.transform.GetChild(0).transform.GetChild(myButtonNum).GetComponent<Selectable>();
			this.mainGUI.curSelectedChild = myButtonNum;
		}
		else
		{
			myObject.StopInteraction();
		}
		yield break;
	}

	public void ShowObjectNameDisplay()
	{
		if (!this.openedObjectNameDisplay)
		{
			this.openedObjectNameDisplay = true;
			this.objectNameDisplay.GetComponent<Canvas>().enabled = true;
			base.StartCoroutine(this.mainGUI.ShowInterfaceAnim("ObjectNameDisplay"));
		}
	}

	public void HideObjectNameDisplay()
	{
		if (!this.gc.loadComplete)
		{
			this.objectNameDisplay.GetComponent<Canvas>().enabled = false;
		}
		if (this.openedObjectNameDisplay || !this.gc.loadComplete)
		{
			this.openedObjectNameDisplay = false;
			if (!this.gc.loadComplete)
			{
				this.objectNameDisplay.GetComponent<Canvas>().enabled = false;
			}
			base.StartCoroutine(this.mainGUI.HideInterfaceAnim("ObjectNameDisplay"));
		}
		else
		{
			base.StartCoroutine(this.HideObjectNameDisplay2());
		}
	}

	private IEnumerator HideObjectNameDisplay2()
	{
		yield return null;
		this.agent.wasInteractingCounter = false;
		this.agent.wasInteractingFar = false;
		yield break;
	}

	public void PressedButtonMouse(int buttonNum)
	{
		if (this.gc.coopMode)
		{
			if (Input.GetMouseButtonUp(0) || !this.gc.playerControl.rewiredPlayer[1].GetButtonDown("UISubmit"))
			{
				this.PressedButton(buttonNum);
			}
		}
		else if (this.gc.fourPlayerMode)
		{
			if (Input.GetMouseButtonUp(0) || !this.gc.playerControl.rewiredPlayer[1].GetButtonDown("UISubmit") || !this.gc.playerControl.rewiredPlayer[2].GetButtonDown("UISubmit") || !this.gc.playerControl.rewiredPlayer[3].GetButtonDown("UISubmit"))
			{
				this.PressedButton(buttonNum);
			}
		}
		else
		{
			this.PressedButton(buttonNum);
		}
	}

	public void PressedButton(int buttonNum)
	{
		if (this.interactionObject != null)
		{
			this.interactionObject.GetComponent<PlayfieldObject>().buttonsBeforePush = this.interactionObject.GetComponent<PlayfieldObject>().buttons.Count;
		}
		if (this.ObjectButtonList[buttonNum - 1].buttonName != "Done" && this.ObjectButtonList[buttonNum - 1].buttonName != "Open")
		{
			this.agent.statusEffects.TempExitBox();
			this.agent.statusEffects.RemoveInvisibleLimited();
			if (this.agent.interactingUsingItem != null && this.interactionObject != null && this.agent.interactingUsingItem.invItemName != string.Empty && this.ObjectButtonList[buttonNum - 1].buttonName != "ReadEmail" && !this.interactionObject.GetComponent<PlayfieldObject>().hackingToolUsed)
			{
				try
				{
					this.agent.interactingUsingItem.database.SubtractFromItemCount(this.agent.interactingUsingItem, 1);
					this.interactionObject.GetComponent<PlayfieldObject>().hackingToolUsed = true;
				}
				catch
				{
					this.agent.interactingUsingItem = null;
				}
			}
		}
		if (!this.mainGUI.interfaceAnimPlaying && this.interactionObject != null)
		{
			if (this.ObjectButtonList[buttonNum - 1].buttonPrice == 0)
			{
				this.interactionObject.GetComponent<PlayfieldObject>().PressedButton(this.ObjectButtonList[buttonNum - 1].buttonName);
			}
			else
			{
				this.interactionObject.GetComponent<PlayfieldObject>().PressedButton(this.ObjectButtonList[buttonNum - 1].buttonName, this.ObjectButtonList[buttonNum - 1].buttonPrice);
			}
			this.overInterface = false;
		}
	}

	public void EnteredButton(int buttonNum)
	{
		if (!this.mainGUI.interfaceAnimPlaying)
		{
			this.interactionObject.GetComponent<PlayfieldObject>().EnteredButton(this.ObjectButtonList[buttonNum - 1].buttonName);
		}
	}

	public void ShowChest()
	{
		this.chest.GetComponent<Canvas>().enabled = true;
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			this.chest.GetComponent<GraphicRaycaster>().enabled = true;
		}
	}

	public void ShowChest(GameObject go, InvDatabase invDatabase, Agent interactingAgent)
	{
		GameObject gameObject = interactingAgent.interactionHelper.interactionObject;
		if (invDatabase.isEmpty())
		{
			go.GetComponent<PlayfieldObject>().StopInteraction();
			go.GetComponent<PlayfieldObject>().MakeChestNonInteractable();
			interactingAgent.SayDialogue("EmptyChest");
			return;
		}
		this.openedChest2 = true;
		this.agent.mainGUI.invInterface.HideTarget();
		if (this.agent.controllerType != "Keyboard" && this.agent.mainGUI.invInterface.draggedInvItem != null)
		{
			this.agent.mainGUI.invInterface.PutDraggedItemBack();
		}
		if (!interactingAgent.mainGUI.openedInventory)
		{
			interactingAgent.mainGUI.ShowInventory();
		}
		interactingAgent.mainGUI.invInterface.chestDatabase = invDatabase;
		if (!this.gc.coopMode && !this.gc.fourPlayerMode)
		{
			this.chest.transform.position = new Vector3(go.transform.position.x + 1.28f, go.transform.position.y + 0.64f, 0f);
		}
		interactingAgent.mainGUI.invInterface.justOpenedChest = true;
		this.openedChest = true;
		this.chest.GetComponent<Canvas>().enabled = true;
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			this.chest.GetComponent<GraphicRaycaster>().enabled = true;
		}
		base.StartCoroutine(this.mainGUI.ShowInterfaceAnim("Chest"));
		this.HideUseOn(interactingAgent);
		interactingAgent.mainGUI.invInterface.UpdateInvInterface();
		this.intObject = go;
		this.agent.statusEffects.TempExitBox();
		this.agent.statusEffects.RemoveInvisibleLimited();
		this.mainGUI.curSelected = this.takeAllButton.GetComponent<Selectable>();
		if (this.agent.controllerType != "Keyboard")
		{
			this.mainGUI.invInterface.ShowTooltip(Vector3.zero, this.mainGUI.invInterface.Slots[this.mainGUI.invInterface.firstChestSlot]);
		}
		this.mainGUI.invInterface.transparentInventory = false;
		interactingAgent.interactionHelper.interactionObject = gameObject;
		gameObject.transform.parent.GetComponent<ObjectReal>().interactingAgent = interactingAgent;
		gameObject.transform.parent.GetComponent<ObjectReal>().someoneInteracting = true;
		if (this.agent.controllerType != "Keyboard" && !this.gc.coopMode && !this.gc.fourPlayerMode)
		{
			this.mainGUI.invInterface.tooltipWorldSpace.SetActive(true);
			this.mainGUI.invInterface.tooltipWorldSpace.transform.SetParent(this.mainGUI.invInterface.tooltipParentChest);
			this.mainGUI.invInterface.tooltipWorldSpace.transform.localPosition = new Vector3(this.mainGUI.invInterface.tooltipWorldSpace.transform.localPosition.x, -1000f, this.mainGUI.invInterface.tooltipWorldSpace.transform.localPosition.z);
			this.mainGUI.invInterface.tooltipInvslot = this.mainGUI.invInterface.Slots[this.mainGUI.invInterface.firstChestSlot];
			this.mainGUI.invInterface.SetTooltipPosition("High", "Under");
		}
	}

	public void HideChest(Agent interactingAgent)
	{
		if (this.openedChest && !this.gc.audioHandler.soundsPlayingRecently.Contains("ShowInterface") && !this.gc.audioHandler.soundsPlayingRecently.Contains("SelectItem") && !this.gc.audioHandler.soundsPlayingRecently.Contains("TakeMoney") && !this.gc.audioHandler.soundsPlayingRecently.Contains("BuyItem"))
		{
			this.gc.audioHandler.Play(this.agent, "HideInterface");
		}
		if (interactingAgent != null)
		{
			foreach (InvSlot invSlot in interactingAgent.mainGUI.AllSlots)
			{
				if (invSlot.overSlot && invSlot.slotType == "Chest")
				{
					invSlot.ExitSlot();
				}
			}
			this.mainGUI.curSelected = null;
			this.openedChest = false;
			this.openedChest2 = false;
			if (!this.gc.loadComplete)
			{
				this.chest.GetComponent<Canvas>().enabled = false;
				this.chest.GetComponent<GraphicRaycaster>().enabled = false;
			}
			else if (!this.justClosedChest)
			{
				this.justClosedChest = true;
				base.StartCoroutine(this.mainGUI.HideInterfaceAnim("Chest"));
			}
			this.interactionObject = null;
		}
	}

	public void TakeAllFromChest()
	{
		bool flag = true;
		if (!this.takeAllClose && !this.agent.inventory.TakeAll())
		{
			flag = false;
		}
		if (flag)
		{
			this.mainGUI.HideInventory();
			if (this.agent.controllerType != "Keyboard" || (this.agent.controllerType == "Keyboard" && this.gc.playerControl.keyCheck(buttonType.Interact, this.agent)))
			{
				this.mainGUI.invInterface.justClosedInterface = true;
			}
		}
	}

	public void ShowNPCChest()
	{
		this.npcChest.GetComponent<Canvas>().enabled = true;
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			this.npcChest.GetComponent<GraphicRaycaster>().enabled = true;
		}
	}

	public void ShowNPCChest(GameObject go, InvDatabase invDatabase, Agent interactingAgent, bool isSpecialDatabase)
	{
		this.dontPlayCloseSound = true;
		this.HideObjectButtons();
		this.dontPlayCloseSound = false;
		if (!interactingAgent.mainGUI.openedInventory)
		{
			interactingAgent.mainGUI.ShowInventory();
		}
		this.agent.mainGUI.invInterface.HideTarget();
		if (this.agent.mainGUI.invInterface.draggedInvItem != null)
		{
			this.agent.mainGUI.invInterface.PutDraggedItemBack();
		}
		interactingAgent.mainGUI.invInterface.chestDatabase = invDatabase;
		if (!this.gc.coopMode && !this.gc.fourPlayerMode)
		{
			this.npcChest.transform.position = new Vector3(go.transform.position.x + 1.28f, go.transform.position.y + 0.64f, 0f);
		}
		interactingAgent.mainGUI.invInterface.justOpenedChest = true;
		this.openedNPCChest = true;
		this.npcChest.GetComponent<Canvas>().enabled = true;
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			this.npcChest.GetComponent<GraphicRaycaster>().enabled = true;
		}
		base.StartCoroutine(this.mainGUI.ShowInterfaceAnim("NPCChest"));
		this.agent.NPCChestIsSpecial = isSpecialDatabase;
		interactingAgent.mainGUI.invInterface.UpdateInvInterface();
		this.intObject = go;
		this.agent.statusEffects.TempExitBox();
		this.agent.statusEffects.RemoveInvisibleLimited();
		this.mainGUI.curSelected = this.mainGUI.invInterface.Slots[this.mainGUI.invInterface.firstNPCChestSlot].GetComponent<Selectable>();
		this.mainGUI.invInterface.transparentInventory = false;
		if (this.agent.controllerType != "Keyboard" && !this.gc.coopMode && !this.gc.fourPlayerMode)
		{
			this.mainGUI.invInterface.tooltipWorldSpace.SetActive(true);
			this.mainGUI.invInterface.tooltipWorldSpace.transform.SetParent(this.mainGUI.invInterface.tooltipParentNPCChest);
			this.mainGUI.invInterface.tooltipWorldSpace.transform.localPosition = new Vector3(this.mainGUI.invInterface.tooltipWorldSpace.transform.localPosition.x, -1000f, this.mainGUI.invInterface.tooltipWorldSpace.transform.localPosition.z);
			this.mainGUI.invInterface.tooltipInvslot = this.mainGUI.invInterface.Slots[this.mainGUI.invInterface.firstNPCChestSlot];
			this.mainGUI.invInterface.SetTooltipPosition("High", "Under");
		}
	}

	public void HideNPCChest(Agent interactingAgent)
	{
		if (this.openedNPCChest && !this.gc.audioHandler.soundsPlayingRecently.Contains("ShowInterface"))
		{
			this.gc.audioHandler.Play(this.agent, "HideInterface");
		}
		if (interactingAgent != null)
		{
			foreach (InvSlot invSlot in interactingAgent.mainGUI.AllSlots)
			{
				if (invSlot.overSlot && invSlot.slotType == "NPCChest")
				{
					invSlot.ExitSlot();
				}
			}
			this.mainGUI.curSelected = null;
			this.openedNPCChest = false;
			if (!this.gc.loadComplete)
			{
				this.npcChest.GetComponent<Canvas>().enabled = false;
				this.npcChest.GetComponent<GraphicRaycaster>().enabled = false;
			}
			else if (!this.justClosedNPCChest)
			{
				this.justClosedNPCChest = true;
				base.StartCoroutine(this.mainGUI.HideInterfaceAnim("NPCChest"));
			}
			interactingAgent.usingVoucher = false;
			this.interactionObject = null;
		}
	}

	public void ShowUseOn(GameObject go, Agent interactingAgent, string useOnType)
	{
	}

	public void HideUseOn(Agent interactingAgent)
	{
	}

	public bool RightClickWorldSpaceGUI()
	{
		bool flag = false;
		if (this.gc.mainGUI.openedQuestSheet)
		{
			flag = true;
		}
		if ((this.gc.coopMode || this.gc.fourPlayerMode) && this.gc.mainGUI2.openedQuestSheet)
		{
			flag = true;
		}
		if (this.gc.fourPlayerMode)
		{
			if (this.gc.mainGUI3.openedQuestSheet)
			{
				flag = true;
			}
			if (this.gc.mainGUI4.openedQuestSheet)
			{
				flag = true;
			}
		}
		if (this.gc.playerControl.mouseButtonDown(1) && this.agent.controllerType == "Keyboard" && this.openedObjectButtons && !flag)
		{
			this.gc.mainGUI.invInterface.justPressedAttackOnInterface = true;
			this.interactionObject.GetComponent<PlayfieldObject>().StopInteraction();
			return true;
		}
		return false;
	}

	public void WorldSpaceGUIUpdate()
	{
		if (!this.openedObjectButtons && !this.openedUseOn)
		{
			if (this.interactionObject != null && !this.openedChest && !this.openedNPCChest && !this.mainGUI.openedScrollingMenu && !this.mainGUI.openedScrollingMenuPersonal && !this.mainGUI.openedOperatingBar && !this.mainGUI.openedBigImage)
			{
				this.interactionObject = null;
				this.agent.interactionHelper.interactionObject = null;
				this.agent.interactionHelper.interactionAgent = null;
				this.agent.interactionHelper.interactionObjectReal = null;
				this.agent.interactionHelper.interactionItem = null;
				this.agent.interactionHelper.clientInteracting = false;
				this.agent.interactionHelper.boxCollider2D.size = new Vector2(0.98f, 0.98f);
				this.agent.interactionHelper.interactingFar = false;
				this.agent.interactionHelper.interactingCounter = false;
			}
		}
		if (this.timeOnObjectButtons > 0f && Time.timeScale != 0f)
		{
			this.timeOnObjectButtons -= Time.deltaTime * (1f / Time.timeScale);
		}
	}

	public void WorldSpaceGUILateUpdate()
	{
		if (this.gc.loadComplete && this.agent != null)
		{
			float num = 0f;
			float num2 = 0f;
			if (this.intObject != null)
			{
				if (this.agent.tr.position.y < this.intObject.transform.position.y)
				{
					num2 = this.agent.tr.position.y;
					float num3 = this.intObject.transform.position.y;
				}
				else
				{
					num2 = this.intObject.transform.position.y;
					float num3 = this.agent.transform.position.y;
				}
				if (this.agent.interactionHelper.interactingFar || this.agent.wasInteractingFar)
				{
					if (this.agent.interactionHelper.interactingCounter || this.agent.wasInteractingCounter)
					{
						num = this.agent.tr.position.x;
					}
					else
					{
						num = this.intObject.transform.position.x;
						num2 = this.intObject.transform.position.y;
					}
				}
				else
				{
					num = this.intObject.transform.position.x;
				}
			}
			float num4 = 0f;
			float num5 = 0f;
			float num6 = 0f;
			float num7 = 0f;
			if ((this.gc.coopMode || this.gc.fourPlayerMode) && !this.gc.splitScreen && (this.objectButtons.activeSelf || this.objectNameDisplay.activeSelf || this.agent.operatingBar.go.activeSelf || this.agent.playerIndicator))
			{
				float num8 = 2f * this.mainGUI.agent.agentCamera.originalCamera.orthographicSize;
				float num9 = num8 * this.mainGUI.agent.agentCamera.originalCamera.aspect;
				num4 = this.mainGUI.agent.agentCamera.originalCamera.transform.position.x + num9 / 2f - 2.5f;
				num5 = this.mainGUI.agent.agentCamera.originalCamera.transform.position.x - num9 / 2f + 2.5f;
				num6 = this.mainGUI.agent.agentCamera.originalCamera.transform.position.y + num8 / 2f - 2.5f;
				num7 = this.mainGUI.agent.agentCamera.originalCamera.transform.position.y - num8 / 2f + 2.5f;
			}
			if (this.previousZoomFactor != this.agent.agentCamera.actualCamera.ZoomFactor)
			{
				this.worldSpaceGUIScalerTR.localScale = new Vector3(1f / this.agent.agentCamera.actualCamera.ZoomFactor * 0.01f, 1f / this.agent.agentCamera.actualCamera.ZoomFactor * 0.01f, 1f);
				if (this.gc.arcadeMode)
				{
					this.worldSpaceGUIMainScalerTR.localScale = new Vector3(1f / this.agent.agentCamera.actualCamera.ZoomFactor * 0.01f, 1f / this.agent.agentCamera.actualCamera.ZoomFactor * 0.01f, 1f);
					this.worldSpaceGUIAltScalerTR.localScale = new Vector3(1f / this.agent.agentCamera.actualCamera.ZoomFactor * 0.01f, 1f / this.agent.agentCamera.actualCamera.ZoomFactor * 0.01f, 1f);
				}
				if (this.agent == this.gc.playerAgent)
				{
					float num10 = this.agent.agentCamera.actualCamera.ZoomFactor;
					if (this.gc.splitScreen)
					{
						if (this.gc.coopMode)
						{
							num10 = 0.8f;
						}
						else if (this.gc.fourPlayerMode)
						{
							num10 = 0.6f;
						}
					}
					this.worldSpaceGUIP1ScalerTR.localScale = new Vector3(1f / this.agent.agentCamera.actualCamera.ZoomFactor * 0.01f, 1f / this.agent.agentCamera.actualCamera.ZoomFactor * 0.01f, 1f);
					this.worldSpaceGUIMainScalerTR.localScale = new Vector3(1f / num10 * 0.01f, 1f / num10 * 0.01f, 1f);
					this.worldSpaceGUIAltScalerTR.localScale = new Vector3(1f / num10 * 0.01f, 1f / num10 * 0.01f, 1f);
				}
				else if (this.agent == this.gc.playerAgent2)
				{
					this.worldSpaceGUIP2ScalerTR.localScale = new Vector3(1f / this.agent.agentCamera.actualCamera.ZoomFactor * 0.01f, 1f / this.agent.agentCamera.actualCamera.ZoomFactor * 0.01f, 1f);
				}
				else if (this.agent == this.gc.playerAgent3)
				{
					this.worldSpaceGUIP3ScalerTR.localScale = new Vector3(1f / this.agent.agentCamera.actualCamera.ZoomFactor * 0.01f, 1f / this.agent.agentCamera.actualCamera.ZoomFactor * 0.01f, 1f);
				}
				else if (this.agent == this.gc.playerAgent4)
				{
					this.worldSpaceGUIP4ScalerTR.localScale = new Vector3(1f / this.agent.agentCamera.actualCamera.ZoomFactor * 0.01f, 1f / this.agent.agentCamera.actualCamera.ZoomFactor * 0.01f, 1f);
				}
			}
			this.previousZoomFactor = this.agent.agentCamera.actualCamera.ZoomFactor;
			if (this.chest.activeSelf && !this.gc.coopMode && !this.gc.fourPlayerMode && this.openedChest)
			{
				this.chest.transform.position = new Vector3(num + 0.32f, num2 - 1.48f, 0f);
			}
			if (this.npcChest.activeSelf && !this.gc.coopMode && !this.gc.fourPlayerMode && this.openedNPCChest)
			{
				this.npcChest.transform.position = new Vector3(num + 1.6f, num2 + -1.48f, 0f);
			}
			if (this.objectButtons.activeSelf)
			{
				this.objectButtons.transform.position = new Vector3(num, num2 - 0.72f, 0f);
				if ((this.gc.coopMode || this.gc.fourPlayerMode) && !this.gc.splitScreen)
				{
					if (this.objectButtons.transform.position.x > num4)
					{
						this.objectButtons.transform.position = new Vector3(num4, this.objectButtons.transform.position.y - 0.48f, 0f);
					}
					else if (this.objectButtons.transform.position.x < num5)
					{
						this.objectButtons.transform.position = new Vector3(num5, this.objectButtons.transform.position.y - 0.48f, 0f);
					}
					if (this.objectButtons.transform.position.y > num6 - 0.48f + 1.92f)
					{
						this.objectButtons.transform.position = new Vector3(this.objectButtons.transform.position.x, num6 - 0.48f + 1.92f, 0f);
					}
					else if (this.objectButtons.transform.position.y < num7 - 0.48f)
					{
						this.objectButtons.transform.position = new Vector3(this.objectButtons.transform.position.x, num7 - 0.48f, 0f);
					}
				}
			}
			if (!this.objectButtons.activeSelf || this.openedObjectButtons2)
			{
			}
			if (this.objectNameDisplay.activeSelf)
			{
				this.objectNameDisplay.transform.position = new Vector3(num, num2 - 0.72f, 0f);
				if ((this.gc.coopMode || this.gc.fourPlayerMode) && !this.gc.splitScreen)
				{
					if (this.objectNameDisplay.transform.position.x > num4)
					{
						this.objectNameDisplay.transform.position = new Vector3(num4, this.objectNameDisplay.transform.position.y - 0.48f, 0f);
					}
					else if (this.objectNameDisplay.transform.position.x < num5)
					{
						this.objectNameDisplay.transform.position = new Vector3(num5, this.objectNameDisplay.transform.position.y - 0.48f, 0f);
					}
					if (this.objectNameDisplay.transform.position.y > num6 - 0.48f + 1.92f)
					{
						this.objectNameDisplay.transform.position = new Vector3(this.objectNameDisplay.transform.position.x, num6 - 0.48f + 1.92f, 0f);
					}
					else if (this.objectNameDisplay.transform.position.y < num7 - 0.48f)
					{
						this.objectNameDisplay.transform.position = new Vector3(this.objectNameDisplay.transform.position.x, num7 - 0.48f, 0f);
					}
				}
				float width = this.objectNameDisplayTextRect.rect.width;
				this.objectNameDisplayBackgroundRect.sizeDelta = new Vector2(width * 0.5f + 50f, this.objectNameDisplayBackgroundRect.sizeDelta.y);
				this.objectNameDisplayPanelEdgesRect.sizeDelta = new Vector2(width * 0.5f + 50f, this.objectNameDisplayPanelEdgesRect.sizeDelta.y);
			}
			if (this.agent.operatingBar.go.activeSelf)
			{
				this.agent.operatingBar.tr.position = new Vector3(num, num2 - 0.68f, 0f);
				if ((this.gc.coopMode || this.gc.fourPlayerMode) && !this.gc.splitScreen)
				{
					if (this.agent.operatingBar.tr.position.x > num4)
					{
						this.agent.operatingBar.tr.position = new Vector3(num4, this.agent.operatingBar.tr.position.y - 0.48f, 0f);
					}
					else if (this.agent.operatingBar.tr.position.x < num5)
					{
						this.agent.operatingBar.tr.position = new Vector3(num5, this.agent.operatingBar.tr.position.y - 0.48f, 0f);
					}
					if (this.agent.operatingBar.tr.position.y > num6 - 0.48f + 1.92f)
					{
						this.agent.operatingBar.tr.position = new Vector3(this.agent.operatingBar.tr.position.x, num6 - 0.48f + 1.92f, 0f);
					}
					else if (this.agent.operatingBar.tr.position.y < num7 - 0.48f)
					{
						this.agent.operatingBar.tr.position = new Vector3(this.agent.operatingBar.tr.position.x, num7 - 0.48f, 0f);
					}
				}
			}
			if (this.agent.playerIndicator.go.activeSelf)
			{
			}
			this.justClosedChest = false;
			this.justClosedNPCChest = false;
			this.justClosedObjectButtons = false;
			this.justClosedUseOn = false;
		}
	}
}
