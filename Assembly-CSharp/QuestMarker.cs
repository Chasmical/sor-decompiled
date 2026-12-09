using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

[NetworkSettings(channel = 3, sendInterval = 0.1f)]
public class QuestMarker : NetworkBehaviour
{
	public GameController gc;

	public GameResources gr;

	public Transform tr;

	public GameObject go;

	public Quest quest;

	[SyncVar]
	public int questNum = -1;

	public bool playerSeen;

	[SyncVar]
	public bool giver;

	[SyncVar]
	public bool ender;

	[SyncVar]
	public bool target;

	[SyncVar]
	public bool nonQuestObject;

	[SyncVar]
	public bool nonQuestAgent;

	[SyncVar]
	public string homeBaseMarkerType;

	public QuestMarkerSmall questMarkerSmall;

	public QuestMarkerSmall questMarkerSmall2;

	public QuestMarkerText questMarkerText;

	public tk2dSprite mySprite;

	public Image smallImage;

	public Image smallImage2;

	public PlayfieldObject myObject;

	[SyncVar]
	public NetworkInstanceId myObjectID;

	public NetworkInstanceId myObjectIDSaved;

	[SyncVar]
	private NetworkInstanceId questMarkerSmallID;

	[SyncVar]
	private NetworkInstanceId questMarkerSmall2ID;

	[SyncVar]
	private NetworkInstanceId questMarkerTextID;

	public NetworkInstanceId objectNetID;

	public bool reallyStarted;

	[SyncVar]
	public bool controlledByServer;

	public Vector3 objectPos;

	public Animator animator;

	public bool previouslyOnCamera;

	public int missionMarker;

	public int missionComplete;

	public int targetSprite;

	public int targetSpriteYellow;

	public int targetSpriteBlue;

	public int targetSpriteMagenta;

	public int targetSpriteOrange;

	public Sprite missionMarkerSmall;

	public Sprite missionCompleteSmall;

	public Sprite targetSmall;

	public Sprite targetSmallYellow;

	public Sprite targetSmallBlue;

	public Sprite targetSmallMagenta;

	public Sprite nonQuestSprite;

	public Sprite nonQuestAgentSprite;

	public Sprite nonQuestObjectSprite;

	public Color vis;

	public Color invis;

	public Color transparent;

	public Color transparentMore;

	public Color orangeish;

	public Color orange;

	public float visDistance;

	public bool rescuePart2;

	public questStatusType curQuestStatusCode;

	public bool previousPlayerSeen;

	public bool previousDiscovered;

	public bool specialQuestCheck;

	public bool colorVis;

	public bool colorInvis;

	public bool isHomeBaseMarker;

	public bool hasRogueVision;

	public int hasQuestInvolvement;

	public bool isBigQuestMarker;

	public bool destroyingOrDisabling;

	public bool isDestroyStreaming;

	public bool destroyingLate;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.tr = base.transform;
		this.go = base.gameObject;
		this.animator = base.GetComponent<Animator>();
		this.animator.enabled = false;
		this.mySprite = this.tr.GetChild(0).GetComponent<tk2dSprite>();
		this.gc.questMarkerList.Add(this);
		this.curQuestStatusCode = questStatusType.None;
		if (this.gc.challenges.Contains("RogueVision"))
		{
			this.hasRogueVision = true;
		}
	}

	private void Start()
	{
		base.StartCoroutine(this.WaitToStart());
	}

	private IEnumerator WaitToStart()
	{
		while (this.gc.playerAgent == null)
		{
			yield return null;
		}
		if (!this.gc.serverPlayer && this.controlledByServer)
		{
			base.StartCoroutine(this.ClientWaitToStart());
		}
		else if (!this.reallyStarted)
		{
			while (this.tr.parent == null)
			{
				yield return null;
			}
			if (this.gc.streamingWorld)
			{
				while (this.tr.parent.name == "QuestMarkerNest")
				{
					yield return null;
				}
			}
			if (!this.gc.streamingWorld)
			{
				this.StartReal();
			}
		}
		yield break;
	}

	public void RevertAllVars()
	{
		this.quest = null;
		this.NetworkquestNum = -1;
		this.playerSeen = false;
		this.Networkgiver = false;
		this.Networkender = false;
		this.Networktarget = false;
		this.NetworknonQuestObject = false;
		this.NetworknonQuestAgent = false;
		this.NetworkhomeBaseMarkerType = "";
		this.questMarkerSmall = null;
		this.questMarkerSmall2 = null;
		this.questMarkerText = null;
		this.smallImage = null;
		this.smallImage2 = null;
		this.myObject = null;
		this.NetworkmyObjectID = NetworkInstanceId.Invalid;
		this.myObjectIDSaved = NetworkInstanceId.Invalid;
		this.NetworkquestMarkerSmallID = NetworkInstanceId.Invalid;
		this.NetworkquestMarkerSmall2ID = NetworkInstanceId.Invalid;
		this.NetworkquestMarkerTextID = NetworkInstanceId.Invalid;
		this.objectNetID = NetworkInstanceId.Invalid;
		this.reallyStarted = false;
		this.NetworkcontrolledByServer = false;
		this.objectPos = Vector3.zero;
		this.previouslyOnCamera = false;
		this.rescuePart2 = false;
		this.curQuestStatusCode = questStatusType.None;
		this.previousPlayerSeen = false;
		this.previousDiscovered = false;
		this.specialQuestCheck = false;
		this.isHomeBaseMarker = false;
		this.hasRogueVision = false;
		this.hasQuestInvolvement = 0;
		this.isBigQuestMarker = false;
		this.destroyingOrDisabling = false;
		this.isDestroyStreaming = false;
		this.destroyingLate = false;
	}

	private IEnumerator ClientWaitToStart()
	{
		bool foundMyObject = false;
		bool foundQuestMarkerSmall = false;
		bool foundQuestMarkerSmall2 = false;
		bool foundQuestMarkerText = false;
		if (this.myObjectID == NetworkInstanceId.Invalid)
		{
			foundMyObject = true;
		}
		if (this.questMarkerSmallID == NetworkInstanceId.Invalid)
		{
			foundQuestMarkerSmall = true;
		}
		if (this.questMarkerSmall2ID == NetworkInstanceId.Invalid)
		{
			foundQuestMarkerSmall2 = true;
		}
		if (this.questMarkerTextID == NetworkInstanceId.Invalid)
		{
			foundQuestMarkerText = true;
		}
		do
		{
			if (!foundMyObject)
			{
				GameObject gameObject = ClientScene.FindLocalObject(this.myObjectID);
				if (gameObject != null)
				{
					this.myObject = gameObject.GetComponent<PlayfieldObject>();
					foundMyObject = true;
					this.tr.SetParent(this.myObject.transform);
				}
			}
			if (!foundQuestMarkerSmall)
			{
				GameObject gameObject = ClientScene.FindLocalObject(this.questMarkerSmallID);
				if (gameObject != null)
				{
					this.questMarkerSmall = gameObject.GetComponent<QuestMarkerSmall>();
					foundQuestMarkerSmall = true;
					this.smallImage = this.questMarkerSmall.GetComponent<Image>();
				}
			}
			if (!foundQuestMarkerSmall2)
			{
				GameObject gameObject = ClientScene.FindLocalObject(this.questMarkerSmall2ID);
				if (gameObject != null)
				{
					this.questMarkerSmall2 = gameObject.GetComponent<QuestMarkerSmall>();
					foundQuestMarkerSmall2 = true;
					this.smallImage2 = this.questMarkerSmall2.GetComponent<Image>();
				}
			}
			if (!foundQuestMarkerText)
			{
				GameObject gameObject = ClientScene.FindLocalObject(this.questMarkerTextID);
				if (gameObject != null)
				{
					this.questMarkerText = gameObject.GetComponent<QuestMarkerText>();
					foundQuestMarkerText = true;
				}
			}
			yield return new WaitForSeconds(0.1f);
		}
		while (!foundMyObject || !foundQuestMarkerSmall || !foundQuestMarkerSmall2 || !foundQuestMarkerText);
		while (this.gc.playerAgent == null)
		{
			yield return null;
		}
		while (!this.gc.playerAgent.objectMult.gotAllQuests)
		{
			yield return null;
		}
		if (this.questNum != -1)
		{
			this.quest = this.gc.quests.unchangingQuestList[this.questNum];
		}
		Debug.Log("Created QuestMarker: " + ((this != null) ? this.ToString() : null));
		this.StartReal();
		yield break;
	}

	public void StartReal()
	{
		this.reallyStarted = true;
		this.myObject = this.tr.parent.GetComponent<PlayfieldObject>();
		Vector3 vector = new Vector3(this.tr.parent.transform.position.x, this.tr.parent.transform.position.y + 0.85f + (this.myObject.objectSprite.tr.localScale.x / 1.6f - 0.625f), -6f);
		this.tr.position = vector;
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				this.objectNetID = base.GetComponent<NetworkIdentity>().netId;
				if (this.quest != null)
				{
					for (int i = 0; i < this.gc.quests.mainQuestList.Count; i++)
					{
						if (this.gc.quests.mainQuestList[i] == this.quest)
						{
							this.NetworkquestNum = i;
						}
					}
				}
				if (this.myObject != null)
				{
					this.NetworkmyObjectID = this.myObject.GetComponent<NetworkIdentity>().netId;
				}
				else
				{
					this.NetworkmyObjectID = NetworkInstanceId.Invalid;
				}
				if (this.questMarkerSmall != null)
				{
					this.NetworkquestMarkerSmallID = this.questMarkerSmall.GetComponent<NetworkIdentity>().netId;
				}
				else
				{
					this.NetworkquestMarkerSmallID = NetworkInstanceId.Invalid;
				}
				if (this.questMarkerSmall2 != null)
				{
					this.NetworkquestMarkerSmall2ID = this.questMarkerSmall2.GetComponent<NetworkIdentity>().netId;
				}
				else
				{
					this.NetworkquestMarkerSmall2ID = NetworkInstanceId.Invalid;
				}
				if (this.questMarkerText != null)
				{
					this.NetworkquestMarkerTextID = this.questMarkerText.GetComponent<NetworkIdentity>().netId;
				}
				else
				{
					this.NetworkquestMarkerTextID = NetworkInstanceId.Invalid;
				}
			}
			else if (!this.gc.serverPlayer && this.myObject != null)
			{
				this.myObjectIDSaved = this.myObject.GetComponent<NetworkIdentity>().netId;
			}
		}
		this.missionMarker = this.mySprite.GetSpriteIdByName("MissionMarker");
		this.missionComplete = this.mySprite.GetSpriteIdByName("MissionCompleteMarker");
		this.targetSprite = this.mySprite.GetSpriteIdByName("Arrow");
		this.targetSpriteYellow = this.mySprite.GetSpriteIdByName("ArrowYellow");
		this.targetSpriteBlue = this.mySprite.GetSpriteIdByName("ArrowBlue");
		this.targetSpriteMagenta = this.mySprite.GetSpriteIdByName("ArrowMagenta");
		this.targetSpriteOrange = this.mySprite.GetSpriteIdByName("ArrowOrange");
		this.missionMarkerSmall = this.gr.minimapImages[4];
		this.missionCompleteSmall = this.gr.minimapImages[5];
		this.targetSmall = this.gr.minimapImages[6];
		this.targetSmallYellow = this.gr.minimapImages[7];
		this.targetSmallBlue = this.gr.minimapImages[8];
		this.targetSmallMagenta = this.gr.minimapImages[9];
		try
		{
			if (this.tr.parent.GetComponent<PlayfieldObject>().objectName == "EventTriggerFloor")
			{
				EventTriggerFloor component = this.tr.parent.GetComponent<EventTriggerFloor>();
				if (component.triggerType == "DeportationCenter")
				{
					this.nonQuestSprite = this.gr.objectDic["DeportationCenter"];
				}
				else if (component.triggerType == "ConfiscationCenter")
				{
					this.nonQuestSprite = this.gr.objectDic["ConfiscationCenter"];
				}
			}
			else
			{
				this.nonQuestSprite = this.gr.objectDic[this.tr.parent.GetComponent<PlayfieldObject>().objectName];
			}
		}
		catch
		{
		}
		this.nonQuestAgentSprite = null;
		this.nonQuestObjectSprite = null;
		this.vis = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		this.invis = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 0);
		this.transparent = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 128);
		this.transparentMore = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 96);
		this.orangeish = new Color32(byte.MaxValue, 207, 0, byte.MaxValue);
		this.orange = new Color32(253, 112, 0, byte.MaxValue);
		if (this.nonQuestObject || this.nonQuestAgent)
		{
			this.mySprite.color = this.invis;
			this.smallImage.color = this.invis;
			this.smallImage2.color = this.invis;
			this.colorVis = false;
			this.colorInvis = true;
			if (this.questMarkerText != null)
			{
				this.questMarkerText.canvasGroup.alpha = 0f;
			}
		}
		if (this.homeBaseMarkerType != "" && this.homeBaseMarkerType != null)
		{
			this.isHomeBaseMarker = true;
			this.mySprite.SetSprite(this.targetSpriteYellow);
			this.mySprite.color = this.vis;
			this.colorVis = true;
			this.colorInvis = false;
			this.smallImage.sprite = this.targetSmallYellow;
			this.smallImage2.sprite = this.targetSmallYellow;
			this.questMarkerText.myText.color = this.orangeish;
		}
		if (this.gc.levelType == "Tutorial")
		{
			this.visDistance = 11f;
		}
		else
		{
			this.visDistance = 13.44f;
		}
		base.StartCoroutine(this.CheckIfMapFilled());
	}

	private IEnumerator CheckIfMapFilled()
	{
		while (this.gc.playerAgent == null)
		{
			yield return null;
		}
		while (this.gc.playerAgent.name == "TempPlayerAgent")
		{
			yield return null;
		}
		while (!this.gc.playerAgent.setupStats || (this.gc.playerAgent.agentName == "Playerr" && !this.gc.debugMode))
		{
			yield return null;
		}
		if (this.gc.playerAgent.statusEffects.hasTrait("MapFilled"))
		{
			this.playerSeen = true;
		}
		else if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				if (this.gc.playerAgentList[i].statusEffects.hasTrait("MapFilled"))
				{
					this.playerSeen = true;
				}
			}
		}
		this.CheckIfSeen();
		yield break;
	}

	public void CheckIfSeen()
	{
		base.StartCoroutine(this.CheckIfSeen2());
	}

	private IEnumerator CheckIfSeen2()
	{
		bool firstCheck = false;
		while (!this.playerSeen || !firstCheck)
		{
			firstCheck = true;
			yield return new WaitForSeconds(0.1f);
			if (!(this.gc.playerAgent == null))
			{
				bool flag = false;
				if (this.hasRogueVision && this.quest == null)
				{
					if (this.myObject.rogueVisionSeen || this.playerSeen)
					{
						flag = true;
					}
				}
				else if (Vector2.Distance(this.gc.playerAgent.curPosition, this.tr.position) < this.visDistance || this.playerSeen)
				{
					flag = true;
				}
				if (flag)
				{
					this.playerSeen = true;
					if (this.quest != null)
					{
						if (this.quest.hasQuestGiver)
						{
							if (this.giver)
							{
								this.quest.discovered = true;
							}
						}
						else
						{
							this.quest.discovered = true;
						}
					}
				}
				if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					for (int i = 0; i < this.gc.playerAgentList.Count; i++)
					{
						bool flag2 = false;
						if (this.hasRogueVision && this.quest == null)
						{
							if (this.myObject.rogueVisionSeen || this.playerSeen)
							{
								flag2 = true;
							}
						}
						else if (Vector2.Distance(this.gc.playerAgentList[i].curPosition, this.tr.position) < this.visDistance || this.playerSeen)
						{
							flag2 = true;
						}
						if (flag2)
						{
							this.playerSeen = true;
							if (this.quest != null)
							{
								this.quest.discovered = true;
							}
						}
					}
				}
				bool flag3 = false;
				if (this.myObject.showBigQuestMarker)
				{
					flag3 = true;
				}
				if (this.nonQuestObject && this.myObject.isBigQuestObject && !this.myObject.noBigQuestMarker)
				{
					if (this.myObject.bigQuestMarkerAlwaysSeen)
					{
						this.playerSeen = true;
					}
					this.nonQuestObjectSprite = this.gr.minimapImages[15];
					this.isBigQuestMarker = true;
					if (flag3)
					{
						this.mySprite.SetSprite(this.targetSpriteOrange);
						this.mySprite.color = this.vis;
						if (this.questMarkerText != null)
						{
							this.questMarkerText.myText.color = this.orange;
						}
					}
					this.smallImage2.sprite = this.nonQuestObjectSprite;
					if (this.hasQuestInvolvement == 0)
					{
						if (this.myObject.playfieldObjectReal.QuestInvolvementFull())
						{
							this.hasQuestInvolvement = 2;
						}
						else
						{
							this.hasQuestInvolvement = 1;
						}
					}
					if (this.hasQuestInvolvement == 2)
					{
						this.smallImage2.color = this.invis;
					}
					else if (this.playerSeen)
					{
						this.smallImage2.color = this.vis;
					}
					else
					{
						this.smallImage2.color = this.invis;
					}
					if (this.myObject.bigQuestType == "Courier")
					{
						this.smallImage.sprite = this.nonQuestObjectSprite;
						this.smallImage.color = this.vis;
						this.questMarkerSmall.myText.text = this.tr.parent.GetComponent<ObjectReal>().objectRealRealName;
					}
					this.colorVis = true;
					this.colorInvis = false;
					this.questMarkerSmall2.myText.text = this.tr.parent.GetComponent<ObjectReal>().objectRealRealName;
				}
				else if (this.playerSeen && this.nonQuestObject && (!this.myObject.isBigQuestObject || this.myObject.noBigQuestMarker))
				{
					this.smallImage2.sprite = this.nonQuestSprite;
					this.smallImage2.color = this.vis;
					this.colorVis = true;
					this.colorInvis = false;
					this.questMarkerSmall2.myText.text = this.tr.parent.GetComponent<ObjectReal>().objectRealRealName;
				}
				else if (this.nonQuestAgent)
				{
					if (this.myObject.isBigQuestObject && !this.myObject.noBigQuestMarker)
					{
						if (this.myObject.bigQuestMarkerAlwaysSeen && !this.myObject.bigQuestMarkerMustBeDiscovered)
						{
							this.playerSeen = true;
						}
						this.nonQuestAgentSprite = this.gr.minimapImages[15];
						this.isBigQuestMarker = true;
						if (flag3)
						{
							this.mySprite.SetSprite(this.targetSpriteOrange);
							this.mySprite.color = this.vis;
							if (this.questMarkerText != null)
							{
								this.questMarkerText.myText.color = this.orange;
							}
						}
						this.smallImage2.sprite = this.nonQuestAgentSprite;
						if (this.hasQuestInvolvement == 0)
						{
							if (this.myObject.playfieldObjectAgent.QuestInvolvementFull())
							{
								this.hasQuestInvolvement = 2;
							}
							else
							{
								this.hasQuestInvolvement = 1;
							}
						}
						if (this.hasQuestInvolvement == 2)
						{
							if (this.myObject.bigQuestMarkerMustBeDiscovered)
							{
								if (this.playerSeen)
								{
									this.smallImage2.color = this.vis;
								}
								else
								{
									this.smallImage2.color = this.transparent;
								}
							}
							else
							{
								this.smallImage2.color = this.invis;
							}
						}
						else if (this.playerSeen)
						{
							this.smallImage2.color = this.vis;
						}
						else if (this.myObject.bigQuestMarkerMustBeDiscovered)
						{
							this.smallImage2.color = this.transparent;
						}
						else
						{
							this.smallImage2.color = this.invis;
						}
						if (this.myObject.bigQuestType == "Courier" || this.myObject.bigQuestType == "Bouncer")
						{
							this.smallImage.sprite = this.nonQuestAgentSprite;
							this.smallImage.color = this.vis;
							try
							{
								this.questMarkerSmall.myText.text = this.tr.parent.GetComponent<Agent>().agentRealName;
							}
							catch
							{
							}
						}
						this.colorVis = true;
						this.colorInvis = false;
						this.questMarkerSmall2.myText.text = this.tr.parent.GetComponent<Agent>().agentRealName;
					}
					else if (this.myObject.objectName == "Robot")
					{
						this.playerSeen = true;
						this.nonQuestAgentSprite = this.gr.minimapImages[14];
						this.smallImage.sprite = this.nonQuestAgentSprite;
						this.smallImage2.sprite = this.nonQuestAgentSprite;
						this.smallImage.color = this.vis;
						this.smallImage2.color = this.vis;
						this.colorVis = true;
						this.colorInvis = false;
						this.questMarkerSmall.myText.text = this.tr.parent.GetComponent<Agent>().agentRealName;
						this.questMarkerSmall2.myText.text = this.tr.parent.GetComponent<Agent>().agentRealName;
					}
					else if (this.myObject.objectName == "Shopkeeper" && this.playerSeen)
					{
						this.nonQuestAgentSprite = this.gr.minimapImages[11];
						this.smallImage2.sprite = this.nonQuestAgentSprite;
						this.smallImage2.color = this.vis;
						this.colorVis = true;
						this.colorInvis = false;
						this.questMarkerSmall2.myText.text = this.tr.parent.GetComponent<Agent>().agentRealName;
					}
					else if (this.myObject.objectName == "Bartender" && this.playerSeen)
					{
						this.nonQuestAgentSprite = this.gr.minimapImages[12];
						this.smallImage2.sprite = this.nonQuestAgentSprite;
						this.smallImage2.color = this.vis;
						this.colorVis = true;
						this.colorInvis = false;
						this.questMarkerSmall2.myText.text = this.tr.parent.GetComponent<Agent>().agentRealName;
					}
					else if (this.myObject.objectName == "DrugDealer" && this.playerSeen)
					{
						this.nonQuestAgentSprite = this.gr.minimapImages[13];
						this.smallImage2.sprite = this.nonQuestAgentSprite;
						this.smallImage2.color = this.vis;
						this.colorVis = true;
						this.colorInvis = false;
						this.questMarkerSmall2.myText.text = this.tr.parent.GetComponent<Agent>().agentRealName;
					}
					else if (this.myObject.objectName == "MechEmpty")
					{
						this.nonQuestAgentSprite = this.gr.minimapImages[16];
						this.smallImage2.sprite = this.nonQuestAgentSprite;
						this.smallImage2.color = this.vis;
						this.colorVis = true;
						this.colorInvis = false;
						this.questMarkerSmall2.myText.text = this.tr.parent.GetComponent<Agent>().agentRealName;
					}
				}
			}
		}
		yield break;
	}

	public void QuestUpdate()
	{
		if (!this.reallyStarted)
		{
			return;
		}
		if (this.quest.questStatusCode == questStatusType.NotAccepted && this.target && this.quest.hasQuestGiver)
		{
			if (this.gc.quests.questSheet.otherAgent != null)
			{
				this.mySprite.SetSprite(this.targetSpriteYellow);
				this.mySprite.color = this.vis;
				this.smallImage.sprite = this.targetSmallYellow;
				this.smallImage.color = this.vis;
				this.smallImage2.sprite = this.targetSmallYellow;
				this.smallImage2.color = this.vis;
				this.colorVis = true;
				this.colorInvis = false;
				this.curQuestStatusCode = this.quest.questStatusCode;
				this.previousDiscovered = this.quest.discovered;
				this.previousPlayerSeen = this.playerSeen;
			}
			else
			{
				this.mySprite.color = this.invis;
				this.smallImage.color = this.invis;
				this.smallImage2.color = this.invis;
				this.colorVis = false;
				this.colorInvis = true;
				if (this.questMarkerText != null)
				{
					this.questMarkerText.canvasGroup.alpha = 0f;
				}
				this.curQuestStatusCode = this.quest.questStatusCode;
				this.previousDiscovered = this.quest.discovered;
				this.previousPlayerSeen = this.playerSeen;
			}
		}
		else if (this.quest.questStatusCode != this.curQuestStatusCode || this.previousDiscovered != this.quest.discovered || this.previousPlayerSeen != this.playerSeen || this.specialQuestCheck || !this.gc.serverPlayer)
		{
			if (this.quest.questStatusCode == questStatusType.NotAccepted && this.giver && this.playerSeen)
			{
				this.mySprite.SetSprite(this.missionMarker);
				this.mySprite.color = this.vis;
				this.smallImage.sprite = this.missionMarkerSmall;
				this.smallImage.color = this.vis;
				this.smallImage2.sprite = this.missionMarkerSmall;
				this.smallImage2.color = this.vis;
				this.colorVis = true;
				this.colorInvis = false;
				this.curQuestStatusCode = this.quest.questStatusCode;
				this.previousDiscovered = this.quest.discovered;
				this.previousPlayerSeen = this.playerSeen;
			}
			else if (this.quest.questStatusCode == questStatusType.Completed && this.ender)
			{
				this.mySprite.SetSprite(this.missionComplete);
				this.mySprite.color = this.vis;
				this.smallImage.sprite = this.missionCompleteSmall;
				this.smallImage.color = this.vis;
				this.smallImage2.sprite = this.missionCompleteSmall;
				this.smallImage2.color = this.vis;
				this.colorVis = true;
				this.colorInvis = false;
				this.curQuestStatusCode = this.quest.questStatusCode;
				this.previousDiscovered = this.quest.discovered;
				this.previousPlayerSeen = this.playerSeen;
			}
			else if (this.quest.questStatusCode == questStatusType.Accepted && this.quest.questType == "Deliver" && this.ender)
			{
				this.mySprite.SetSprite(this.missionComplete);
				this.mySprite.color = this.vis;
				this.smallImage.sprite = this.missionCompleteSmall;
				this.smallImage.color = this.vis;
				this.smallImage2.sprite = this.missionCompleteSmall;
				this.smallImage2.color = this.vis;
				this.colorVis = true;
				this.colorInvis = false;
				this.curQuestStatusCode = this.quest.questStatusCode;
				this.previousDiscovered = this.quest.discovered;
				this.previousPlayerSeen = this.playerSeen;
			}
			else if (this.quest.questStatusCode == questStatusType.Accepted && this.quest.questType == "Escort" && this.ender)
			{
				this.mySprite.SetSprite(this.missionComplete);
				this.mySprite.color = this.vis;
				this.smallImage.sprite = this.missionCompleteSmall;
				this.smallImage.color = this.vis;
				this.smallImage2.sprite = this.missionCompleteSmall;
				this.smallImage2.color = this.vis;
				this.colorVis = true;
				this.colorInvis = false;
				this.curQuestStatusCode = this.quest.questStatusCode;
				this.previousDiscovered = this.quest.discovered;
				this.previousPlayerSeen = this.playerSeen;
			}
			else if (this.quest.questStatusCode == questStatusType.Accepted && this.quest.questType == "Rescue" && this.quest.tookRetrieveTarget && this.ender)
			{
				this.specialQuestCheck = true;
				if (Vector2.Distance(this.quest.questTarget1.transform.position, this.quest.questEnder.transform.position) < this.gc.loadLevel.halfChunkSize)
				{
					this.mySprite.SetSprite(this.missionComplete);
					this.mySprite.color = this.vis;
					this.smallImage.sprite = this.missionCompleteSmall;
					this.smallImage.color = this.vis;
					this.smallImage2.sprite = this.missionCompleteSmall;
					this.smallImage2.color = this.vis;
					this.colorVis = true;
					this.colorInvis = false;
				}
				else
				{
					this.mySprite.SetSprite(this.missionComplete);
					this.mySprite.color = this.transparent;
					this.smallImage.sprite = this.missionCompleteSmall;
					this.smallImage.color = this.transparent;
					this.smallImage2.sprite = this.missionCompleteSmall;
					this.smallImage2.color = this.transparent;
					this.colorVis = false;
					this.colorInvis = false;
				}
				this.curQuestStatusCode = this.quest.questStatusCode;
				this.previousDiscovered = this.quest.discovered;
				this.previousPlayerSeen = this.playerSeen;
			}
			else if (this.quest.questStatusCode == questStatusType.Accepted && this.target)
			{
				if (this.gc.quests.questSheet.questSlot.Length != 0)
				{
					if (this.quest == this.gc.quests.questSheet.questSlot[0].myQuest)
					{
						this.mySprite.SetSprite(this.targetSprite);
						this.smallImage.sprite = this.targetSmall;
						this.smallImage2.sprite = this.targetSmall;
					}
					else if (this.quest == this.gc.quests.questSheet.questSlot[1].myQuest)
					{
						this.mySprite.SetSprite(this.targetSpriteBlue);
						this.smallImage.sprite = this.targetSmallBlue;
						this.smallImage2.sprite = this.targetSmallBlue;
						this.questMarkerText.myText.color = Color.cyan;
					}
					else if (this.quest == this.gc.quests.questSheet.questSlot[2].myQuest)
					{
						this.mySprite.SetSprite(this.targetSpriteMagenta);
						this.smallImage.sprite = this.targetSmallMagenta;
						this.smallImage2.sprite = this.targetSmallMagenta;
						this.questMarkerText.myText.color = Color.magenta;
					}
					else
					{
						this.mySprite.SetSprite(this.targetSpriteYellow);
						this.smallImage.sprite = this.targetSmallYellow;
						this.smallImage2.sprite = this.targetSmallYellow;
						this.questMarkerText.myText.color = Color.yellow;
					}
					if (this.quest.discovered || (!this.gc.serverPlayer && this.playerSeen))
					{
						this.mySprite.color = this.vis;
						this.smallImage.color = this.vis;
						this.smallImage2.color = this.vis;
						this.colorVis = true;
						this.colorInvis = false;
					}
					else
					{
						this.mySprite.color = this.transparentMore;
						this.smallImage.color = this.transparentMore;
						this.smallImage2.color = this.transparentMore;
						this.colorVis = false;
						this.colorInvis = false;
					}
					if (this.questMarkerText != null)
					{
						this.questMarkerText.canvasGroup.alpha = 1f;
					}
				}
				this.curQuestStatusCode = this.quest.questStatusCode;
				this.previousDiscovered = this.quest.discovered;
				this.previousPlayerSeen = this.playerSeen;
			}
			else if (this.quest.questStatusCode == questStatusType.Accepted)
			{
				this.mySprite.SetSprite(this.missionMarker);
				this.mySprite.color = this.transparent;
				this.smallImage.sprite = this.missionMarkerSmall;
				this.smallImage.color = this.transparent;
				this.smallImage2.sprite = this.missionMarkerSmall;
				this.smallImage2.color = this.transparent;
				this.colorVis = false;
				this.colorInvis = false;
				this.curQuestStatusCode = this.quest.questStatusCode;
				this.previousDiscovered = this.quest.discovered;
				this.previousPlayerSeen = this.playerSeen;
			}
			else if (this.quest.questStatusCode == questStatusType.Failed)
			{
				if (this.myObject.playfieldObjectType == "Agent" && !((Agent)this.myObject).dead)
				{
					this.myObject.SpawnNewMapMarker();
				}
				this.DestroyMe();
			}
			else if (this.quest.questStatusCode == questStatusType.Completed && this.target)
			{
				if (this.myObject.playfieldObjectType == "Agent" && !((Agent)this.myObject).dead)
				{
					this.myObject.SpawnNewMapMarker();
				}
				this.DestroyMe();
			}
			else if (this.quest.questStatusCode == questStatusType.Done)
			{
				if (this.myObject.playfieldObjectType == "Agent" && !((Agent)this.myObject).dead)
				{
					this.myObject.SpawnNewMapMarker();
				}
				this.DestroyMe();
			}
			else
			{
				this.mySprite.color = this.invis;
				this.smallImage.color = this.invis;
				this.smallImage2.color = this.invis;
				this.colorVis = false;
				this.colorInvis = true;
				if (this.questMarkerText != null)
				{
					this.questMarkerText.canvasGroup.alpha = 0f;
				}
				this.curQuestStatusCode = this.quest.questStatusCode;
				this.previousDiscovered = this.quest.discovered;
				this.previousPlayerSeen = this.playerSeen;
			}
		}
		if (!this.reallyStarted)
		{
			return;
		}
		if (this.gc.questNotification.gameIsOver && this.myObject.playfieldObjectType == "Agent" && ((Agent)this.myObject).dead)
		{
			this.DestroyMe();
		}
		if (this.quest.player != null && this.quest.player.interactionHelper.interactionObject == null && (this.quest.player.mainGUI.questSheetScript.myQuest != this.quest || !this.colorVis) && (this.quest.questStatusCode != questStatusType.NotAccepted || !this.colorVis) && this.colorVis && this.questMarkerText != null)
		{
			this.questMarkerText.canvasGroup.alpha = 1f;
		}
	}

	public void NonQuestUpdate()
	{
	}

	public IEnumerator DestroyLate()
	{
		this.destroyingLate = true;
		yield return null;
		this.destroyingLate = false;
		this.DestroyMe();
		yield break;
	}

	public void DestroyStreaming(bool changeIterator)
	{
		if (this.isDestroyStreaming || this.destroyingLate)
		{
			return;
		}
		if (!this.destroyingOrDisabling)
		{
			global::UnityEngine.Object.Destroy(this.go);
			return;
		}
		if (this.gc.streamingWorld)
		{
			if (this.questMarkerSmall != null)
			{
				if (!this.gc.streamingWorldController.settingUpPools)
				{
					if (this.gc.streamingWorldController.questMarkerSmallIterator > 0 && !changeIterator)
					{
						this.gc.streamingWorldController.questMarkerSmallIterator--;
					}
					this.gc.streamingWorldController.questMarkerSmallList.Remove(this.questMarkerSmall.gameObject);
					this.gc.streamingWorldController.questMarkerSmallList.Insert(this.gc.streamingWorldController.questMarkerSmallList.Count, this.questMarkerSmall.gameObject);
					this.questMarkerSmall.RevertAllVars();
					this.questMarkerSmall.StopAllCoroutines();
				}
				this.questMarkerSmall.gameObject.SetActive(false);
			}
			if (this.questMarkerSmall2 != null)
			{
				if (!this.gc.streamingWorldController.settingUpPools)
				{
					if (this.gc.streamingWorldController.questMarkerSmallIterator > 0 && !changeIterator)
					{
						this.gc.streamingWorldController.questMarkerSmallIterator--;
					}
					this.gc.streamingWorldController.questMarkerSmallList.Remove(this.questMarkerSmall2.gameObject);
					this.gc.streamingWorldController.questMarkerSmallList.Insert(this.gc.streamingWorldController.questMarkerSmallList.Count, this.questMarkerSmall2.gameObject);
					this.questMarkerSmall2.RevertAllVars();
					this.questMarkerSmall2.StopAllCoroutines();
				}
				this.questMarkerSmall2.gameObject.SetActive(false);
			}
			if (this.questMarkerText != null)
			{
				if (!this.gc.streamingWorldController.settingUpPools)
				{
					if (this.gc.streamingWorldController.questMarkerTextIterator > 0 && !changeIterator)
					{
						this.gc.streamingWorldController.questMarkerTextIterator--;
					}
					this.gc.streamingWorldController.questMarkerTextList.Remove(this.questMarkerText.gameObject);
					this.gc.streamingWorldController.questMarkerTextList.Insert(this.gc.streamingWorldController.questMarkerTextList.Count, this.questMarkerText.gameObject);
					this.questMarkerText.RevertAllVars();
					this.questMarkerText.StopAllCoroutines();
				}
				this.questMarkerText.gameObject.SetActive(false);
			}
			if (!this.gc.streamingWorldController.settingUpPools)
			{
				if (this.gc.streamingWorldController.questMarkerIterator > 0 && !changeIterator)
				{
					this.gc.streamingWorldController.questMarkerIterator--;
				}
				this.gc.streamingWorldController.questMarkerList.Remove(base.gameObject);
				this.gc.streamingWorldController.questMarkerList.Insert(this.gc.streamingWorldController.questMarkerList.Count, base.gameObject);
				this.RevertAllVars();
				base.StopAllCoroutines();
			}
			this.isDestroyStreaming = true;
			base.gameObject.SetActive(false);
		}
	}

	private void OnDestroy()
	{
		this.destroyingOrDisabling = true;
		if (this.myObject != null && (this.giver || this.ender || this.target) && this.myObject.isAgent && this.gc.serverPlayer && this.myObject.playfieldObjectAgent.mechPilotTarget)
		{
			bool flag = false;
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				if (this.gc.playerAgentList[i].bigQuest == "MechPilot" && this.gc.playerAgentList[i].localPlayer)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				this.myObject.showBigQuestMarker = true;
				this.myObject.bigQuestMarkerAlwaysSeen = true;
				this.myObject.bigQuestMarkerMustBeDiscovered = true;
				this.myObject.SpawnNewMapMarker();
			}
			if (this.gc.multiplayerMode)
			{
				this.gc.playerAgent.objectMult.CallRpcCreateBigQuestMarker(this.myObject.objectNetID, "MechPilot", false);
			}
		}
		if (this.gc.streamingWorld)
		{
			this.DestroyStreaming(true);
		}
		else
		{
			if (this.mySprite != null)
			{
				global::UnityEngine.Object.Destroy(this.mySprite.gameObject);
			}
			if (this.questMarkerSmall != null)
			{
				global::UnityEngine.Object.Destroy(this.questMarkerSmall.gameObject);
			}
			if (this.questMarkerSmall2 != null)
			{
				global::UnityEngine.Object.Destroy(this.questMarkerSmall2.gameObject);
			}
			if (this.questMarkerText != null)
			{
				global::UnityEngine.Object.Destroy(this.questMarkerText.gameObject);
			}
		}
		this.gc.questMarkerList.Remove(this);
	}

	private void OnDisable()
	{
		this.destroyingOrDisabling = true;
		if (this.gc.streamingWorld)
		{
			this.DestroyStreaming(false);
			return;
		}
		if (this.questMarkerSmall != null)
		{
			global::UnityEngine.Object.Destroy(this.questMarkerSmall.gameObject);
		}
		if (this.questMarkerSmall2 != null)
		{
			global::UnityEngine.Object.Destroy(this.questMarkerSmall2.gameObject);
		}
		if (this.questMarkerText != null)
		{
			global::UnityEngine.Object.Destroy(this.questMarkerText.gameObject);
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	public void DestroyMe()
	{
		if (this.gc.streamingWorld)
		{
			this.DestroyStreaming(false);
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	public void LateUpdate()
	{
		if (this.reallyStarted)
		{
			bool flag = false;
			if (this.myObject != null)
			{
				flag = true;
			}
			if (flag && this.myObject.onCamera)
			{
				this.tr.rotation = Quaternion.identity;
			}
			Vector3 position = this.tr.position;
			if (this.gc.multiplayerMode && !this.gc.serverPlayer && !flag && !this.controlledByServer)
			{
				position = this.objectPos;
				for (int i = 0; i < this.gc.objectRealList.Count; i++)
				{
					if (this.gc.objectRealList[i].objectNetID == this.myObjectID && this.gc.multiplayerMode)
					{
						this.myObject = this.gc.objectRealList[i];
					}
				}
			}
			else
			{
				Transform parent = this.tr.parent;
				if (parent != this.gc.questMarkerNest)
				{
					bool flag2 = false;
					if (flag && this.myObject.isAgent)
					{
						Vector3 position2 = this.myObject.objectSprite.tr.position;
						position = new Vector3(position2.x, position2.y + 0.75f + (this.myObject.objectSprite.tr.localScale.x / 1.6f - 0.625f), -6f);
						flag2 = true;
					}
					if (!flag2)
					{
						Vector3 position3 = parent.transform.position;
						position = new Vector3(position3.x, position3.y + 0.85f + (this.myObject.objectSprite.tr.localScale.x / 1.6f - 0.625f), -6f);
					}
					this.objectPos = this.myObject.curPosition;
				}
			}
			this.tr.position = position;
			if (flag)
			{
				if (this.myObject.onCamera && !this.previouslyOnCamera)
				{
					this.animator.enabled = true;
					this.previouslyOnCamera = true;
				}
				else if (!this.myObject.onCamera && this.previouslyOnCamera)
				{
					this.animator.enabled = false;
					this.previouslyOnCamera = false;
				}
			}
			if (!this.nonQuestObject && !this.nonQuestAgent && !this.isHomeBaseMarker)
			{
				this.QuestUpdate();
			}
			else if (this.nonQuestAgent)
			{
				Agent playfieldObjectAgent = this.myObject.playfieldObjectAgent;
				if (playfieldObjectAgent.dead && !playfieldObjectAgent.teleporting && !playfieldObjectAgent.resurrect && !playfieldObjectAgent.oma.bodyGuarded)
				{
					if (this.gc.multiplayerMode && this.gc.serverPlayer && playfieldObjectAgent.nonQuestObjectMarker != null && !playfieldObjectAgent.nonQuestObjectMarker.controlledByServer)
					{
						this.gc.playerAgent.objectMult.CallRpcDestroyQuestMarker(this.myObjectID);
					}
					this.DestroyMe();
				}
				if (this.isBigQuestMarker)
				{
					if (playfieldObjectAgent.bigQuestType == "Guard" && playfieldObjectAgent.oma.guardTarget)
					{
						if (this.mySprite.color != this.transparent)
						{
							bool flag3 = false;
							for (int j = 0; j < this.gc.agentList.Count; j++)
							{
								Agent agent = this.gc.agentList[j];
								if (agent.guardTargetKill && agent != playfieldObjectAgent)
								{
									flag3 = true;
									break;
								}
							}
							if (flag3)
							{
								this.mySprite.color = this.transparent;
							}
						}
					}
					else if (playfieldObjectAgent.oma.bodyGuarded)
					{
						if (playfieldObjectAgent.disappeared)
						{
							if (this.mySprite.color == this.vis)
							{
								this.mySprite.color = this.invis;
							}
						}
						else if (!playfieldObjectAgent.disappeared && this.mySprite.color == this.invis)
						{
							this.mySprite.color = this.vis;
						}
					}
				}
			}
			if (this.gc.multiplayerMode && !this.gc.serverPlayer && flag && !this.controlledByServer && this.reallyStarted)
			{
				if (this.myObject.playfieldObjectType == "Agent")
				{
					Agent playfieldObjectAgent2 = this.myObject.playfieldObjectAgent;
					if (playfieldObjectAgent2.dead && !playfieldObjectAgent2.teleporting && (!playfieldObjectAgent2.statusEffects.hasStatusEffect("Resurrection") || playfieldObjectAgent2.zombified) && !playfieldObjectAgent2.oma.bodyGuarded)
					{
						this.gc.playerAgent.objectMult.CheckForQuestMarkerTransition(this.quest);
						this.DestroyMe();
					}
					else if (this.quest != null)
					{
						if (this.quest.questType == "PrisonBreak" && playfieldObjectAgent2.prisoner == 0 && !this.giver && !this.ender)
						{
							this.DestroyMe();
						}
						else if (this.quest.questType == "Rescue" && playfieldObjectAgent2.prisoner == 0 && !this.rescuePart2 && !this.giver && !this.ender)
						{
							this.rescuePart2 = true;
							if (this.quest.questGiver == null)
							{
								if (this.quest.extraVar == 0)
								{
									playfieldObjectAgent2.questObjectMarker.questMarkerText.SetText("RescueMarker2");
									this.gc.quests.CreateQuestMarker(this.gc.elevatorDown, this.quest, "QuestTarget");
								}
								else
								{
									playfieldObjectAgent2.questObjectMarker.questMarkerText.SetText("RescueMarker4");
									this.gc.quests.CreateQuestMarker(this.gc.elevatorUp, this.quest, "QuestTarget");
								}
							}
							else if (playfieldObjectAgent2.questObjectMarker.questMarkerText != null)
							{
								playfieldObjectAgent2.questObjectMarker.questMarkerText.SetText("RescueMarker3");
							}
						}
						else if (this.quest.questType == "MayorQuest" && !playfieldObjectAgent2.inventory.HasItem("MayorHat"))
						{
							this.DestroyMe();
						}
					}
				}
				else if (this.myObject.playfieldObjectType == "ObjectReal")
				{
					ObjectReal playfieldObjectReal = this.myObject.playfieldObjectReal;
					if (playfieldObjectReal.destroyed || playfieldObjectReal.usedObject)
					{
						this.gc.playerAgent.objectMult.CheckForQuestMarkerTransition(this.quest);
						this.DestroyMe();
					}
				}
				else if (this.myObject.playfieldObjectType == "Item" && this.myObject.playfieldObjectItem == null)
				{
					this.DestroyMe();
				}
				if (this.quest != null && this.quest.questStatus == "Done")
				{
					this.DestroyMe();
				}
			}
		}
	}

	private void UNetVersion()
	{
	}

	public int NetworkquestNum
	{
		get
		{
			return this.questNum;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.questNum, 1U);
		}
	}

	public bool Networkgiver
	{
		get
		{
			return this.giver;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.giver, 2U);
		}
	}

	public bool Networkender
	{
		get
		{
			return this.ender;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.ender, 4U);
		}
	}

	public bool Networktarget
	{
		get
		{
			return this.target;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.target, 8U);
		}
	}

	public bool NetworknonQuestObject
	{
		get
		{
			return this.nonQuestObject;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.nonQuestObject, 16U);
		}
	}

	public bool NetworknonQuestAgent
	{
		get
		{
			return this.nonQuestAgent;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.nonQuestAgent, 32U);
		}
	}

	public string NetworkhomeBaseMarkerType
	{
		get
		{
			return this.homeBaseMarkerType;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.homeBaseMarkerType, 64U);
		}
	}

	public NetworkInstanceId NetworkmyObjectID
	{
		get
		{
			return this.myObjectID;
		}
		[param: In]
		set
		{
			base.SetSyncVar<NetworkInstanceId>(value, ref this.myObjectID, 128U);
		}
	}

	public NetworkInstanceId NetworkquestMarkerSmallID
	{
		get
		{
			return this.questMarkerSmallID;
		}
		[param: In]
		set
		{
			base.SetSyncVar<NetworkInstanceId>(value, ref this.questMarkerSmallID, 256U);
		}
	}

	public NetworkInstanceId NetworkquestMarkerSmall2ID
	{
		get
		{
			return this.questMarkerSmall2ID;
		}
		[param: In]
		set
		{
			base.SetSyncVar<NetworkInstanceId>(value, ref this.questMarkerSmall2ID, 512U);
		}
	}

	public NetworkInstanceId NetworkquestMarkerTextID
	{
		get
		{
			return this.questMarkerTextID;
		}
		[param: In]
		set
		{
			base.SetSyncVar<NetworkInstanceId>(value, ref this.questMarkerTextID, 1024U);
		}
	}

	public bool NetworkcontrolledByServer
	{
		get
		{
			return this.controlledByServer;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.controlledByServer, 2048U);
		}
	}

	public override int GetNetworkChannel()
	{
		return 3;
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		if (forceAll)
		{
			writer.WritePackedUInt32((uint)this.questNum);
			writer.Write(this.giver);
			writer.Write(this.ender);
			writer.Write(this.target);
			writer.Write(this.nonQuestObject);
			writer.Write(this.nonQuestAgent);
			writer.Write(this.homeBaseMarkerType);
			writer.Write(this.myObjectID);
			writer.Write(this.questMarkerSmallID);
			writer.Write(this.questMarkerSmall2ID);
			writer.Write(this.questMarkerTextID);
			writer.Write(this.controlledByServer);
			return true;
		}
		bool flag = false;
		if ((base.syncVarDirtyBits & 1U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.WritePackedUInt32((uint)this.questNum);
		}
		if ((base.syncVarDirtyBits & 2U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.giver);
		}
		if ((base.syncVarDirtyBits & 4U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.ender);
		}
		if ((base.syncVarDirtyBits & 8U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.target);
		}
		if ((base.syncVarDirtyBits & 16U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.nonQuestObject);
		}
		if ((base.syncVarDirtyBits & 32U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.nonQuestAgent);
		}
		if ((base.syncVarDirtyBits & 64U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.homeBaseMarkerType);
		}
		if ((base.syncVarDirtyBits & 128U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.myObjectID);
		}
		if ((base.syncVarDirtyBits & 256U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.questMarkerSmallID);
		}
		if ((base.syncVarDirtyBits & 512U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.questMarkerSmall2ID);
		}
		if ((base.syncVarDirtyBits & 1024U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.questMarkerTextID);
		}
		if ((base.syncVarDirtyBits & 2048U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.controlledByServer);
		}
		if (!flag)
		{
			writer.WritePackedUInt32(base.syncVarDirtyBits);
		}
		return flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		if (initialState)
		{
			this.questNum = (int)reader.ReadPackedUInt32();
			this.giver = reader.ReadBoolean();
			this.ender = reader.ReadBoolean();
			this.target = reader.ReadBoolean();
			this.nonQuestObject = reader.ReadBoolean();
			this.nonQuestAgent = reader.ReadBoolean();
			this.homeBaseMarkerType = reader.ReadString();
			this.myObjectID = reader.ReadNetworkId();
			this.questMarkerSmallID = reader.ReadNetworkId();
			this.questMarkerSmall2ID = reader.ReadNetworkId();
			this.questMarkerTextID = reader.ReadNetworkId();
			this.controlledByServer = reader.ReadBoolean();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1) != 0)
		{
			this.questNum = (int)reader.ReadPackedUInt32();
		}
		if ((num & 2) != 0)
		{
			this.giver = reader.ReadBoolean();
		}
		if ((num & 4) != 0)
		{
			this.ender = reader.ReadBoolean();
		}
		if ((num & 8) != 0)
		{
			this.target = reader.ReadBoolean();
		}
		if ((num & 16) != 0)
		{
			this.nonQuestObject = reader.ReadBoolean();
		}
		if ((num & 32) != 0)
		{
			this.nonQuestAgent = reader.ReadBoolean();
		}
		if ((num & 64) != 0)
		{
			this.homeBaseMarkerType = reader.ReadString();
		}
		if ((num & 128) != 0)
		{
			this.myObjectID = reader.ReadNetworkId();
		}
		if ((num & 256) != 0)
		{
			this.questMarkerSmallID = reader.ReadNetworkId();
		}
		if ((num & 512) != 0)
		{
			this.questMarkerSmall2ID = reader.ReadNetworkId();
		}
		if ((num & 1024) != 0)
		{
			this.questMarkerTextID = reader.ReadNetworkId();
		}
		if ((num & 2048) != 0)
		{
			this.controlledByServer = reader.ReadBoolean();
		}
	}

	public override void PreStartClient()
	{
	}
}
