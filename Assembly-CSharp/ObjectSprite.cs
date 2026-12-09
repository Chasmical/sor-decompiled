using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectSprite : MonoBehaviour
{
	public GameController gc;

	public MainGUI mainGUI;

	public InvInterface invInterface;

	public WorldSpaceGUI worldSpaceGUI;

	public PlayfieldObject playFieldObject;

	public ObjectReal objectReal;

	public Agent agent;

	public AgentHitbox agentHitbox;

	public BoxCollider2D objectHitbox;

	public CircleCollider2D itemHitbox;

	public Item item;

	public tk2dSprite spr;

	public tk2dSprite sprH;

	public GameObject sprGo;

	public GameObject sprGoH;

	public Transform sprTr;

	public Transform sprTrH;

	public Renderer objectRenderer;

	public Renderer objectRendererH;

	public Material objectOff;

	public Material objectLightUp;

	public Material itemOff;

	public Material itemLightUp;

	public Transform tr;

	public Rigidbody2D rb;

	public GameObject go;

	public bool player1Highlight;

	public bool player2Highlight;

	public bool player3Highlight;

	public bool player4Highlight;

	public string[] curHighlight;

	public string[] curShader;

	public string[] bigHighlight;

	public float flashTime = -1f;

	public bool flashingRepeatedly;

	public bool flashRepeatedlyOn;

	public int flashRepeatedlySequence;

	public string flashType;

	public bool burnt;

	public bool frozen;

	public bool dangerous;

	public bool dangerousOn;

	public float dangerousTime;

	public bool flashedOrDangerousThisFrame;

	public bool[] useWithItem;

	public bool[] useWithItemB;

	public bool[] useWithItemBrightening;

	public float[] useWithItemBrightness;

	public bool[] useWithItem2;

	public bool[] targetOver;

	public MeshRenderer meshRenderer;

	public static bool setColors;

	public static Color32 ghostColor;

	public static Color32 hologramColor;

	public static Color32 highlightColor;

	public static Color32 redHighlightColor;

	public static Color32 greenHighlightColor;

	public static Color32 clearColor;

	public string playerText;

	public string player1Text;

	public string player2Text;

	public string player3Text;

	public string player4Text;

	public bool extraSprite;

	public spriteColor mySpriteColor;

	public bool spriteRendererDirty;

	public bool agentColorDirty;

	public bool mustRefreshColor;

	public bool didSetRendererOffInitial;

	public string originalSprite;

	public bool didSetMaterials;

	public bool hasObjectMouseBox;

	public ObjectMouseBox objectMouseBox;

	public bool isAgent;

	public bool isObject;

	public bool isItem;

	private bool awoken;

	public bool agentColorDirtyInitial;

	private string cursorObjectRealRealName = "";

	public void RevertAllVars()
	{
		if (base.CompareTag("ObjectRealSprite"))
		{
			if (this.originalSprite != this.spr.CurrentSprite.name)
			{
				this.spr.SetSprite(this.originalSprite);
			}
			if (this.spr.color != Color.white)
			{
				this.spr.color = Color.white;
			}
		}
		this.objectOff = null;
		this.objectLightUp = null;
		this.itemOff = null;
		this.itemLightUp = null;
		this.player1Highlight = false;
		this.player2Highlight = false;
		this.player3Highlight = false;
		this.player4Highlight = false;
		this.curHighlight[0] = "Off";
		this.curHighlight[1] = "Off";
		this.curHighlight[2] = "Off";
		this.curHighlight[3] = "Off";
		this.curShader[0] = "Off";
		this.curShader[1] = "Off";
		this.curShader[2] = "Off";
		this.curShader[3] = "Off";
		this.bigHighlight[0] = "BigHighlightOff";
		this.bigHighlight[1] = "BigHighlightOff";
		this.bigHighlight[2] = "BigHighlightOff";
		this.bigHighlight[3] = "BigHighlightOff";
		this.flashTime = -1f;
		this.flashingRepeatedly = false;
		this.flashRepeatedlyOn = false;
		this.flashRepeatedlySequence = 0;
		this.flashType = "";
		this.burnt = false;
		this.frozen = false;
		this.dangerous = false;
		this.dangerousOn = false;
		this.dangerousTime = 0f;
		this.flashedOrDangerousThisFrame = false;
		for (int i = 0; i < 4; i++)
		{
			this.useWithItem[i] = false;
			this.useWithItemB[i] = false;
			this.useWithItemBrightening[i] = false;
			this.useWithItemBrightness[i] = 0f;
			this.useWithItem2[i] = false;
			this.targetOver[i] = false;
		}
		this.playerText = "";
		this.player1Text = "";
		this.player2Text = "";
		this.player3Text = "";
		this.player4Text = "";
		this.extraSprite = false;
		this.mySpriteColor = spriteColor.None;
		this.spriteRendererDirty = false;
		this.agentColorDirty = false;
		this.mustRefreshColor = false;
		this.didSetRendererOffInitial = false;
		this.agentColorDirtyInitial = false;
	}

	public void Awake()
	{
		if (!this.awoken)
		{
			this.gc = GameController.gameController;
			this.mainGUI = GameController.gameController.mainGUI;
			this.worldSpaceGUI = GameController.gameController.worldSpaceGUI;
			this.go = base.gameObject;
			this.tr = base.transform;
			this.rb = base.GetComponent<Rigidbody2D>();
			this.meshRenderer = base.GetComponent<MeshRenderer>();
			this.playFieldObject = this.tr.parent.GetComponent<PlayfieldObject>();
			if (this.playFieldObject == null)
			{
				this.playFieldObject = this.tr.parent.transform.parent.GetComponent<PlayfieldObject>();
			}
		}
		if (!this.go.activeSelf)
		{
			this.go.SetActive(true);
		}
		this.curHighlight = new string[4];
		this.curHighlight[0] = "Off";
		this.curHighlight[1] = "Off";
		this.curHighlight[2] = "Off";
		this.curHighlight[3] = "Off";
		this.curShader = new string[4];
		this.curShader[0] = "Off";
		this.curShader[1] = "Off";
		this.curShader[2] = "Off";
		this.curShader[3] = "Off";
		this.bigHighlight = new string[4];
		this.bigHighlight[0] = "BigHighlightOff";
		this.bigHighlight[1] = "BigHighlightOff";
		this.bigHighlight[2] = "BigHighlightOff";
		this.bigHighlight[3] = "BigHighlightOff";
		this.useWithItem = new bool[4];
		this.useWithItemB = new bool[4];
		this.useWithItemBrightening = new bool[4];
		this.useWithItemBrightness = new float[4];
		this.useWithItem2 = new bool[4];
		this.targetOver = new bool[4];
		if (!ObjectSprite.setColors)
		{
			ObjectSprite.ghostColor = new Color32(188, 252, byte.MaxValue, byte.MaxValue);
			ObjectSprite.hologramColor = new Color32(0, 218, 30, byte.MaxValue);
			ObjectSprite.highlightColor = new Color32(byte.MaxValue, 226, 0, 128);
			ObjectSprite.redHighlightColor = new Color32(199, 75, 75, byte.MaxValue);
			ObjectSprite.greenHighlightColor = new Color32(0, byte.MaxValue, 0, 128);
			ObjectSprite.clearColor = new Color32(0, 0, 0, 0);
			ObjectSprite.setColors = true;
		}
		if (base.CompareTag("ItemImage"))
		{
			if (!this.awoken)
			{
				this.spr = this.tr.GetChild(0).GetComponent<tk2dSprite>();
				this.objectRenderer = this.spr.GetComponent<Renderer>();
				this.sprGo = this.spr.gameObject;
				this.sprTr = this.spr.transform;
			}
			if (this.tr.Find("Highlight"))
			{
				if (!this.awoken)
				{
					this.sprH = this.tr.Find("Highlight").GetComponent<tk2dSprite>();
					this.objectRendererH = this.sprH.GetComponent<Renderer>();
					this.sprGoH = this.sprH.gameObject;
					this.sprTrH = this.sprH.transform;
				}
				this.sprGoH.SetActive(true);
				this.sprH.color = ObjectSprite.clearColor;
			}
		}
		else if (base.CompareTag("ObjectRealSprite"))
		{
			this.spr = base.GetComponent<tk2dSprite>();
			if (this.spr == null)
			{
				this.spr = this.tr.GetChild(0).GetComponent<tk2dSprite>();
			}
			this.objectRenderer = this.spr.GetComponent<Renderer>();
			this.sprGo = this.spr.gameObject;
			this.sprTr = this.spr.transform;
			if (this.tr.Find("Highlight"))
			{
				this.sprH = this.tr.Find("Highlight").GetComponent<tk2dSprite>();
			}
			else if (this.tr.parent.transform.Find("Highlight"))
			{
				this.sprH = this.tr.parent.transform.Find("Highlight").GetComponent<tk2dSprite>();
			}
			else
			{
				this.sprH = this.spr;
			}
			this.objectRendererH = this.sprH.GetComponent<Renderer>();
			this.sprGoH = this.sprH.gameObject;
			this.sprTrH = this.sprH.transform;
			this.sprGoH.SetActive(true);
			this.sprH.color = ObjectSprite.clearColor;
			this.originalSprite = this.spr.CurrentSprite.name;
			if (this.objectMouseBox != null && !this.gc.consoleVersion)
			{
				this.objectMouseBox.gameObject.SetActive(true);
			}
		}
		else if (!this.awoken)
		{
			this.spr = base.GetComponent<tk2dSprite>();
			if (this.spr != null)
			{
				this.objectRenderer = this.spr.GetComponent<Renderer>();
			}
		}
		if (base.CompareTag("ObjectRealSprite"))
		{
			if (!this.awoken)
			{
				this.objectReal = this.tr.parent.GetComponent<ObjectReal>();
				this.objectHitbox = base.GetComponent<BoxCollider2D>();
				if (this.objectReal == null && this.tr.parent.transform.parent != null)
				{
					this.objectReal = this.tr.parent.transform.parent.GetComponent<ObjectReal>();
				}
			}
			this.isObject = true;
			this.sprH.SetSprite(this.spr.GetSpriteIdByName("Clear"));
			this.sprH.SetSprite(this.spr.spriteId);
		}
		else if (base.CompareTag("AgentSprite"))
		{
			if (!this.awoken)
			{
				this.agent = this.tr.parent.transform.parent.GetComponent<Agent>();
				this.agentHitbox = base.GetComponent<AgentHitbox>();
			}
			this.isAgent = true;
			base.StartCoroutine(this.AgentColorDirtyInitial());
		}
		else if (base.CompareTag("ItemImage"))
		{
			if (!this.awoken)
			{
				this.item = this.tr.parent.GetComponent<Item>();
				this.itemHitbox = base.GetComponent<CircleCollider2D>();
			}
			this.isItem = true;
		}
		if (!this.awoken)
		{
			this.playerText = this.gc.nameDB.GetName("PlayerMarker", "Interface");
			this.player1Text = this.gc.nameDB.GetName("PlayerMarker1", "Interface");
			this.player2Text = this.gc.nameDB.GetName("PlayerMarker2", "Interface");
			this.player3Text = this.gc.nameDB.GetName("PlayerMarker3", "Interface");
			this.player4Text = this.gc.nameDB.GetName("PlayerMarker4", "Interface");
			if (base.name.Contains("ExtraSprite"))
			{
				this.extraSprite = true;
			}
		}
		this.awoken = true;
	}

	private void Start()
	{
		try
		{
			this.invInterface = this.mainGUI.invInterface;
		}
		catch
		{
		}
		if (this.tr.parent.gameObject.activeSelf && base.gameObject.activeSelf)
		{
			base.StartCoroutine(this.SetThingsDelay());
			base.StartCoroutine(this.SetMaterials());
		}
	}

	public void StartLater()
	{
		base.StartCoroutine(this.SetThingsDelay());
		base.StartCoroutine(this.SetMaterials());
	}

	public void RecycleAwake()
	{
		this.Awake();
	}

	public void RecycleStart()
	{
		this.Start();
	}

	private IEnumerator AgentColorDirtyInitial()
	{
		this.agentColorDirtyInitial = true;
		yield return new WaitForSeconds(0.1f);
		this.agentColorDirtyInitial = false;
		yield break;
	}

	private IEnumerator SetMaterials()
	{
		if (!this.gc.serverPlayer)
		{
			while (!this.gc.loadComplete)
			{
				yield return null;
			}
		}
		if (this.isItem)
		{
			if (!this.gc.spawnerMain.setItemMaterials)
			{
				this.gc.spawnerMain.itemOff = this.gc.spawnerMain.itemsMaterial;
				this.gc.spawnerMain.itemOff.shader = this.playFieldObject.defaultShader;
				this.gc.spawnerMain.itemLightUp = global::UnityEngine.Object.Instantiate<Material>(this.gc.spawnerMain.itemOff);
				this.gc.spawnerMain.itemLightUp.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.setItemMaterials = true;
			}
		}
		else if (this.isObject)
		{
			if (!this.gc.spawnerMain.setObjectRealMaterials)
			{
				this.gc.spawnerMain.objectOff = this.gc.spawnerMain.objectRealsMaterial;
				this.gc.spawnerMain.objectOff.shader = this.playFieldObject.defaultShader;
				this.gc.spawnerMain.objectLightUp = global::UnityEngine.Object.Instantiate<Material>(this.gc.spawnerMain.objectOff);
				this.gc.spawnerMain.objectLightUp.shader = this.gc.lightUpShader;
				if (this.gc.spawnerMain.objectOff != null)
				{
					this.gc.spawnerMain.setObjectRealMaterials = true;
				}
			}
			if (this.objectReal.notRealObject)
			{
				this.sprGoH = null;
			}
		}
		this.itemOff = this.gc.spawnerMain.itemOff;
		this.itemLightUp = this.gc.spawnerMain.itemLightUp;
		this.objectOff = this.gc.spawnerMain.objectOff;
		this.objectLightUp = this.gc.spawnerMain.objectLightUp;
		this.didSetMaterials = true;
		yield break;
	}

	private IEnumerator SetThingsDelay()
	{
		yield return null;
		if (this.gc.playerControl.keyboardPlayer != null)
		{
			this.mainGUI = this.gc.playerControl.keyboardPlayer.mainGUI;
			this.invInterface = this.mainGUI.invInterface;
			this.worldSpaceGUI = this.gc.playerControl.keyboardPlayer.worldSpaceGUI;
		}
		else if (this.mainGUI == null)
		{
			this.mainGUI = this.gc.mainGUI;
			this.invInterface = this.mainGUI.invInterface;
			this.worldSpaceGUI = this.gc.worldSpaceGUI;
		}
		else
		{
			this.invInterface = this.mainGUI.invInterface;
		}
		yield break;
	}

	public void AnimationEvent(string eventName)
	{
		if (eventName != null)
		{
			if (eventName == "PlantSnapClose")
			{
				this.objectReal.GetComponent<KillerPlant>().Bite();
				return;
			}
			if (!(eventName == "PlantStopSnap"))
			{
				return;
			}
			this.objectReal.GetComponent<KillerPlant>().StopSnap();
		}
	}

	public void CursorHighlight(MainGUI myMainGUI, bool highlightOn)
	{
		if (highlightOn)
		{
			if (myMainGUI.showingTarget)
			{
				if (myMainGUI.targetObject != null)
				{
					if (myMainGUI.targetObject.TargetObject(this.playFieldObject, ""))
					{
						myMainGUI.invInterface.cursorHighlight = true;
						return;
					}
				}
				else if (myMainGUI.targetItem != null && myMainGUI.targetItem.TargetObject(this.playFieldObject, ""))
				{
					myMainGUI.invInterface.cursorHighlight = true;
					return;
				}
			}
		}
		else if (!myMainGUI.invInterface.cursorHighlightTargetAnywhere)
		{
			myMainGUI.invInterface.cursorHighlight = false;
		}
	}

	private void OnMouseEnter()
	{
	}

	public void MouseOrTargetOver(Agent myAgent)
	{
		if (this.gc.loadComplete && !this.gc.menuGUI.onMenu)
		{
			MainGUI mainGUI = this.mainGUI;
			WorldSpaceGUI worldSpaceGUI = this.worldSpaceGUI;
			InvInterface invInterface = this.invInterface;
			if (myAgent != null)
			{
				mainGUI = myAgent.mainGUI;
				worldSpaceGUI = myAgent.worldSpaceGUI;
				invInterface = myAgent.mainGUI.invInterface;
				if (myAgent.isPlayer == 1)
				{
					this.player1Highlight = true;
				}
				else if (myAgent.isPlayer == 2)
				{
					this.player2Highlight = true;
				}
				else if (myAgent.isPlayer == 3)
				{
					this.player3Highlight = true;
				}
				else if (myAgent.isPlayer == 4)
				{
					this.player4Highlight = true;
				}
			}
			if (invInterface == null)
			{
				return;
			}
			if (invInterface.cursorTextString == null)
			{
				return;
			}
			if ((Cursor.visible || this.targetOver[myAgent.isPlayer - 1]) && !this.gc.cinematic && !this.gc.levelFeelingsScript.giantBombsExploded)
			{
				this.CursorHighlight(mainGUI, true);
				bool flag = false;
				if (myAgent.controllerType == "Keyboard" && (mainGUI.overInterface || worldSpaceGUI.overInterface || mainGUI.overNonClickableGUI))
				{
					flag = true;
				}
				if (!flag && this.playFieldObject.mouseable)
				{
					if (this.isObject)
					{
						if (!this.objectReal.rogueVisionInvisible && !this.objectReal.destroyed)
						{
							if (this.objectReal.extraSprites.Count > 0)
							{
								for (int i = 0; i < this.objectReal.extraSprites.Count; i++)
								{
									this.objectReal.extraSprites[i].SetHighlight("Normal", myAgent);
								}
							}
							else
							{
								this.SetHighlight("Normal", myAgent);
							}
							if (this.objectReal.objectRealRealName2 == null)
							{
								invInterface.ShowCursorText(this.objectReal.objectRealRealName, "", this.objectReal);
								this.cursorObjectRealRealName = this.objectReal.objectRealRealName;
								return;
							}
							invInterface.ShowCursorText(this.objectReal.objectRealRealName2, "", this.objectReal);
							this.cursorObjectRealRealName = this.objectReal.objectRealRealName2;
							return;
						}
					}
					else if (this.isItem && this.item.invItem.itemType != "NonItem" && !this.item.rogueVisionInvisible)
					{
						this.SetHighlight("Normal", myAgent);
						invInterface.ShowCursorText(this.item.invItem.invItemRealName + invInterface.AddSyringeText(this.item.invItem, true), "", this.item);
						return;
					}
				}
				else
				{
					if (this.isObject && invInterface.cursorTextString.text.Contains(this.cursorObjectRealRealName))
					{
						this.SetHighlight("Off", myAgent);
						invInterface.HideCursorText();
						return;
					}
					if (this.isItem && invInterface.cursorTextString.text.Contains(this.item.invItem.invItemRealName))
					{
						this.SetHighlight("Off", myAgent);
						invInterface.HideCursorText();
					}
				}
			}
		}
	}

	public void OnMouseOver()
	{
		if (!this.gc.mainGUI.openedQuestSheet && !this.gc.menuGUI.onMenu && !this.hasObjectMouseBox)
		{
			this.MouseOrTargetOver(this.gc.playerAgent);
		}
	}

	public void MouseOrTargetExit(Agent myAgent)
	{
		if (this.gc.loadComplete)
		{
			MainGUI mainGUI = this.mainGUI;
			InvInterface invInterface = this.invInterface;
			if (myAgent != null)
			{
				mainGUI = myAgent.mainGUI;
				invInterface = myAgent.mainGUI.invInterface;
				if (myAgent.isPlayer == 1)
				{
					this.player1Highlight = false;
				}
				else if (myAgent.isPlayer == 2)
				{
					this.player2Highlight = false;
				}
				else if (myAgent.isPlayer == 3)
				{
					this.player3Highlight = false;
				}
				else if (myAgent.isPlayer == 4)
				{
					this.player4Highlight = false;
				}
			}
			this.CursorHighlight(mainGUI, false);
			if (this.isObject && invInterface.cursorTextString.text.Contains(this.cursorObjectRealRealName))
			{
				bool flag = false;
				if (this.objectReal != null)
				{
					for (int i = 0; i < this.gc.playerAgentList.Count; i++)
					{
						if (this.gc.playerAgentList[i].localPlayer && this.gc.playerAgentList[i].interactionHelper.closestObject == this.go && this.gc.playerAgentList[i].interactionHelper.closestItem == null && this.gc.playerAgentList[i].interactionHelper.highlightedObject == this.objectReal.go)
						{
							flag = true;
						}
					}
				}
				if (!flag)
				{
					if (this.objectReal.extraSprites.Count > 0)
					{
						for (int j = 0; j < this.objectReal.extraSprites.Count; j++)
						{
							this.objectReal.extraSprites[j].SetHighlight("Off", myAgent);
						}
					}
					else
					{
						this.SetHighlight("Off", myAgent);
					}
				}
				invInterface.HideCursorText();
				if (!flag && this.curShader[myAgent.isPlayer - 1] == "Normal")
				{
					this.curShader[myAgent.isPlayer - 1] = "Off";
					return;
				}
			}
			else if (this.isItem && invInterface.cursorTextString.text.Contains(this.item.invItem.invItemRealName))
			{
				bool flag2 = false;
				for (int k = 0; k < this.gc.playerAgentList.Count; k++)
				{
					if (this.gc.playerAgentList[k].localPlayer && this.gc.playerAgentList[k].interactionHelper.closestItem == this.go)
					{
						flag2 = true;
					}
				}
				if (!flag2)
				{
					this.SetHighlight("Off", myAgent);
				}
				invInterface.HideCursorText();
				if (!flag2 && this.curShader[myAgent.isPlayer - 1] == "Normal")
				{
					this.curShader[myAgent.isPlayer - 1] = "Off";
				}
			}
		}
	}

	public void OnMouseExit()
	{
		if (!this.gc.mainGUI.openedQuestSheet && !this.gc.menuGUI.onMenu && !this.hasObjectMouseBox)
		{
			this.MouseOrTargetExit(this.gc.playerAgent);
		}
	}

	public void MouseOverAgent()
	{
		if (!this.gc.mainGUI.openedQuestSheet && !this.gc.menuGUI.onMenu)
		{
			this.MouseOverAgent(this.gc.playerAgent);
		}
	}

	public void MouseOverAgent(Agent myAgent)
	{
		if (this.gc.loadComplete)
		{
			MainGUI mainGUI = this.mainGUI;
			WorldSpaceGUI worldSpaceGUI = this.worldSpaceGUI;
			InvInterface invInterface = this.invInterface;
			if (myAgent != null)
			{
				mainGUI = myAgent.mainGUI;
				worldSpaceGUI = myAgent.worldSpaceGUI;
				invInterface = myAgent.mainGUI.invInterface;
				if (myAgent.isPlayer == 1)
				{
					this.player1Highlight = true;
				}
				else if (myAgent.isPlayer == 2)
				{
					this.player2Highlight = true;
				}
				else if (myAgent.isPlayer == 3)
				{
					this.player3Highlight = true;
				}
				else if (myAgent.isPlayer == 4)
				{
					this.player4Highlight = true;
				}
			}
			else
			{
				myAgent = this.gc.playerControl.keyboardPlayer;
			}
			if ((Cursor.visible || this.targetOver[myAgent.isPlayer - 1]) && !this.gc.cinematic && myAgent != null && !this.gc.levelFeelingsScript.giantBombsExploded)
			{
				this.CursorHighlight(mainGUI, true);
				bool flag = false;
				if (myAgent.controllerType == "Keyboard" && (mainGUI.overInterface || worldSpaceGUI.overInterface || mainGUI.overNonClickableGUI))
				{
					flag = true;
				}
				if (!flag && this.playFieldObject.mouseable && ((!this.agent.invisible && !this.agent.rogueVisionInvisible) || this.agent.isPlayer != 0))
				{
					if (this.agent.isPlayer != 0)
					{
						if (!this.gc.multiplayerMode)
						{
							if (!this.gc.coopMode && !this.gc.fourPlayerMode)
							{
								invInterface.ShowCursorText(this.playerText, "\n(" + this.agent.agentRealName + ")", this.agent);
							}
							else if (this.agent.isPlayer == 1)
							{
								invInterface.ShowCursorText(this.player1Text, "\n(" + this.agent.agentRealName + ")", this.agent);
							}
							else if (this.agent.isPlayer == 2)
							{
								invInterface.ShowCursorText(this.player2Text, "\n(" + this.agent.agentRealName + ")", this.agent);
							}
							else if (this.agent.isPlayer == 3)
							{
								invInterface.ShowCursorText(this.player3Text, "\n(" + this.agent.agentRealName + ")", this.agent);
							}
							else if (this.agent.isPlayer == 4)
							{
								invInterface.ShowCursorText(this.player4Text, "\n(" + this.agent.agentRealName + ")", this.agent);
							}
						}
						else
						{
							invInterface.ShowCursorText(this.agent.playerUniqueID, "\n(" + this.agent.agentRealName + ")", this.agent);
						}
					}
					else if (!this.agent.dead)
					{
						invInterface.ShowCursorText(this.agent.agentRealName, "\n(" + this.agent.relationships.GetRel(myAgent) + ")", this.agent);
					}
					else
					{
						invInterface.ShowCursorText(this.agent.agentRealName, "", this.agent);
					}
					this.SetHighlight("Normal", myAgent);
					return;
				}
				if (invInterface.cursorTextString.text.Contains(this.agent.agentRealName))
				{
					invInterface.HideCursorText();
				}
			}
		}
	}

	public void MouseExitAgent()
	{
		if (!this.gc.mainGUI.openedQuestSheet && !this.gc.menuGUI.onMenu)
		{
			this.MouseExitAgent(this.gc.playerAgent);
		}
	}

	public void MouseExitAgent(Agent myAgent)
	{
		if (this.gc.loadComplete)
		{
			MainGUI mainGUI = this.mainGUI;
			InvInterface invInterface = this.invInterface;
			if (myAgent != null)
			{
				mainGUI = myAgent.mainGUI;
				invInterface = myAgent.mainGUI.invInterface;
				if (myAgent.isPlayer == 1)
				{
					this.player1Highlight = false;
				}
				else if (myAgent.isPlayer == 2)
				{
					this.player2Highlight = false;
				}
				else if (myAgent.isPlayer == 3)
				{
					this.player3Highlight = false;
				}
				else if (myAgent.isPlayer == 4)
				{
					this.player4Highlight = false;
				}
			}
			this.CursorHighlight(mainGUI, false);
			bool flag = false;
			if (this.agent != null)
			{
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					if (this.gc.playerAgentList[i].localPlayer && this.gc.playerAgentList[i].interactionHelper.closestObject == this.go && this.gc.playerAgentList[i].interactionHelper.closestItem == null && this.gc.playerAgentList[i].interactionHelper.highlightedObject == this.agent.go)
					{
						flag = true;
					}
				}
			}
			if (!flag)
			{
				this.SetHighlight("Off", myAgent);
			}
			if (invInterface != null && invInterface.cursorTextString != null)
			{
				if (this.agent.isPlayer != 0)
				{
					if (invInterface.cursorTextString2.text.Contains(this.agent.agentRealName))
					{
						invInterface.HideCursorText();
					}
				}
				else if (invInterface.cursorTextString.text.Contains(this.agent.agentRealName))
				{
					invInterface.HideCursorText();
				}
			}
			if (!flag && this.curShader[myAgent.isPlayer - 1] == "Normal")
			{
				this.curShader[myAgent.isPlayer - 1] = "Off";
			}
		}
	}

	public void SetHighlight(string newhighlight)
	{
		this.SetHighlight(newhighlight, this.gc.playerAgent);
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			this.SetHighlight(newhighlight, this.gc.playerAgent2);
			if (this.gc.fourPlayerMode)
			{
				this.SetHighlight(newhighlight, this.gc.playerAgent3);
				this.SetHighlight(newhighlight, this.gc.playerAgent4);
			}
		}
	}

	public void SetHighlight(string newhighlight, Agent myAgent)
	{
		if (newhighlight == "Off")
		{
			if (!this.flashingRepeatedly)
			{
				if (myAgent != null)
				{
					if (myAgent.isPlayer == 1)
					{
						this.player1Highlight = false;
						this.curShader[0] = "Off";
					}
					else if (myAgent.isPlayer == 2)
					{
						this.player2Highlight = false;
						this.curShader[1] = "Off";
					}
					else if (myAgent.isPlayer == 3)
					{
						this.player3Highlight = false;
						this.curShader[2] = "Off";
					}
					else if (myAgent.isPlayer == 4)
					{
						this.player4Highlight = false;
						this.curShader[3] = "Off";
					}
				}
				else
				{
					this.player1Highlight = false;
					this.player2Highlight = false;
					this.player3Highlight = false;
					this.player4Highlight = false;
					this.curShader[0] = "Off";
					this.curShader[1] = "Off";
					this.curShader[2] = "Off";
					this.curShader[3] = "Off";
				}
			}
		}
		else if (!this.playFieldObject.noHighlighting && myAgent != null)
		{
			if (myAgent.isPlayer == 1)
			{
				this.player1Highlight = true;
			}
			else if (myAgent.isPlayer == 2)
			{
				this.player2Highlight = true;
			}
			else if (myAgent.isPlayer == 3)
			{
				this.player3Highlight = true;
			}
			else if (myAgent.isPlayer == 4)
			{
				this.player4Highlight = true;
			}
		}
		if (!this.playFieldObject.noHighlighting)
		{
			if (this.isItem && !this.item.canHitOwner)
			{
				newhighlight = "Off";
			}
			if (this.flashTime > 0f)
			{
				newhighlight = "Off";
			}
			if (myAgent != null && myAgent.isPlayer - 1 >= 0 && myAgent.localPlayer)
			{
				if (newhighlight == "Target" || newhighlight == "BigHighlightOff")
				{
					this.bigHighlight[myAgent.isPlayer - 1] = newhighlight;
				}
				if (newhighlight == "Normal")
				{
					this.SetRenderer("Normal", myAgent.isPlayer - 1);
					this.curHighlight[myAgent.isPlayer - 1] = "Normal";
				}
				else if (newhighlight == "Off" && this.curHighlight[myAgent.isPlayer - 1] != "Off")
				{
					if (this.bigHighlight[myAgent.isPlayer - 1] == "BigHighlightOff")
					{
						this.SetRenderer("Off", myAgent.isPlayer - 1);
						this.curHighlight[myAgent.isPlayer - 1] = "Off";
					}
					else
					{
						this.curHighlight[myAgent.isPlayer - 1] = "Off";
						newhighlight = this.bigHighlight[myAgent.isPlayer - 1];
					}
				}
				if (newhighlight == "Target")
				{
					this.useWithItem2[myAgent.isPlayer - 1] = true;
				}
				if (newhighlight == "Target" && this.curHighlight[myAgent.isPlayer - 1] == "Off")
				{
					this.SetRenderer("UseWithItem2", myAgent.isPlayer - 1);
					this.curHighlight[myAgent.isPlayer - 1] = "Off";
					return;
				}
				if (newhighlight == "BigHighlightOff" && this.curHighlight[myAgent.isPlayer - 1] == "Off")
				{
					this.SetRenderer("Off", myAgent.isPlayer - 1);
					this.curHighlight[myAgent.isPlayer - 1] = "Off";
				}
			}
		}
	}

	public void SetAgentHighlight(int i, int agentNum)
	{
		Renderer renderer = this.agentHitbox.agentSpriteRendererListH[i];
		if (this.agentHitbox.agentSpriteRendererList[i].enabled)
		{
			renderer.enabled = true;
			if (this.agentHitbox.agentSpriteList[i].color.a == 0f)
			{
				renderer.enabled = false;
			}
			else
			{
				if (i != 6 && i != 7 && i != 10 && i != 11 && i != 18 && i != 20 && i != 21 && this.spriteRendererDirty)
				{
					this.agentHitbox.agentSpriteListH[i].SetSprite(this.agentHitbox.agentSpriteList[i].spriteId);
				}
				renderer.sharedMaterial = this.agentHitbox.lightUpMaterials[i];
			}
		}
		else
		{
			renderer.enabled = false;
		}
		if (this.agent.agentSpriteTransform.localScale.x > 1f)
		{
			if (!this.gc.splitScreen)
			{
				this.agentHitbox.agentSpriteGoListH[i].layer = 0;
				return;
			}
			if (this.player1Highlight && !this.player2Highlight && !this.player3Highlight && !this.player4Highlight)
			{
				this.agentHitbox.agentSpriteGoListH[i].layer = 1;
				return;
			}
			if (!this.player1Highlight && this.player2Highlight && !this.player3Highlight && !this.player4Highlight)
			{
				this.agentHitbox.agentSpriteGoListH[i].layer = 2;
				return;
			}
			if (!this.player1Highlight && !this.player2Highlight && this.player3Highlight && !this.player4Highlight)
			{
				this.agentHitbox.agentSpriteGoListH[i].layer = 8;
				return;
			}
			if (!this.player1Highlight && !this.player2Highlight && !this.player3Highlight && this.player4Highlight)
			{
				this.agentHitbox.agentSpriteGoListH[i].layer = 9;
				return;
			}
			this.agentHitbox.agentSpriteGoListH[i].layer = 0;
			return;
		}
		else
		{
			if (!this.gc.splitScreen)
			{
				this.agentHitbox.agentSpriteGoListH[i].layer = 0;
				return;
			}
			if (this.player1Highlight && !this.player2Highlight && !this.player3Highlight && !this.player4Highlight)
			{
				this.agentHitbox.agentSpriteGoListH[i].layer = 1;
				return;
			}
			if (!this.player1Highlight && this.player2Highlight && !this.player3Highlight && !this.player4Highlight)
			{
				this.agentHitbox.agentSpriteGoListH[i].layer = 2;
				return;
			}
			if (!this.player1Highlight && !this.player2Highlight && this.player3Highlight && !this.player4Highlight)
			{
				this.agentHitbox.agentSpriteGoListH[i].layer = 8;
				return;
			}
			if (!this.player1Highlight && !this.player2Highlight && !this.player3Highlight && this.player4Highlight)
			{
				this.agentHitbox.agentSpriteGoListH[i].layer = 9;
				return;
			}
			this.agentHitbox.agentSpriteGoListH[i].layer = 0;
			return;
		}
	}

	public void SetObjectHighlight(int agentNum)
	{
		if (!this.gc.serverPlayer && !this.gc.loadCompleteReally)
		{
			this.sprH.SetSprite(this.spr.GetSpriteIdByName("Clear"));
		}
		this.sprH.SetSprite(this.spr.spriteId);
		if (this.isItem)
		{
			this.objectRendererH.sharedMaterial = this.itemLightUp;
		}
		else
		{
			this.objectRendererH.sharedMaterial = this.objectLightUp;
		}
		if (this.extraSprite)
		{
			this.sprTrH.position = new Vector3(this.sprTr.position.x, this.sprTr.position.y, this.sprTr.position.z - 1E-05f);
			this.sprTrH.rotation = this.sprTr.rotation;
			this.sprTrH.localScale = this.sprTr.localScale;
			this.sprH.scale = this.spr.scale;
		}
		else
		{
			this.sprTrH.localPosition = new Vector3(this.sprTr.localPosition.x, this.sprTr.localPosition.y, this.sprTr.localPosition.z - 1E-05f);
			this.sprTrH.localRotation = this.sprTr.localRotation;
			this.sprTrH.localScale = this.sprTr.localScale;
			this.sprH.scale = this.spr.scale;
		}
		if (this.objectRenderer.enabled)
		{
			this.objectRendererH.enabled = true;
		}
		else
		{
			this.objectRendererH.enabled = false;
		}
		if (this.sprGoH != null)
		{
			if (!this.sprGo.activeSelf)
			{
				this.sprH.color = ObjectSprite.clearColor;
			}
			if (!this.gc.splitScreen)
			{
				this.sprGoH.layer = 0;
				return;
			}
			if (this.player1Highlight && !this.player2Highlight && !this.player3Highlight && !this.player4Highlight)
			{
				this.sprGoH.layer = 1;
				return;
			}
			if (!this.player1Highlight && this.player2Highlight && !this.player3Highlight && !this.player4Highlight)
			{
				this.sprGoH.layer = 2;
				return;
			}
			if (!this.player1Highlight && !this.player2Highlight && this.player3Highlight && !this.player4Highlight)
			{
				this.sprGoH.layer = 8;
				return;
			}
			if (!this.player1Highlight && !this.player2Highlight && !this.player3Highlight && this.player4Highlight)
			{
				this.sprGoH.layer = 9;
				return;
			}
			this.sprGoH.layer = 0;
		}
	}

	public void SetAgentOff(int agentNum)
	{
		List<Renderer> agentSpriteRendererListH = this.agentHitbox.agentSpriteRendererListH;
		if (!this.agentColorDirty && this.gc.loadCompleteReally && this.didSetRendererOffInitial)
		{
			int count = agentSpriteRendererListH.Count;
			for (int i = 0; i < agentSpriteRendererListH.Count; i++)
			{
				agentSpriteRendererListH[i].enabled = false;
				this.agentHitbox.agentSpriteRendererList[i].sharedMaterial = this.agentHitbox.offMaterials[i];
			}
			this.curShader[agentNum] = "Off";
			return;
		}
		if (!this.agentColorDirtyInitial)
		{
			this.agentColorDirty = false;
		}
		bool flag = false;
		if (this.agent.hologram)
		{
			flag = true;
		}
		List<tk2dSprite> agentSpriteList = this.agentHitbox.agentSpriteList;
		List<Renderer> agentSpriteRendererList = this.agentHitbox.agentSpriteRendererList;
		int count2 = agentSpriteRendererListH.Count;
		for (int j = 0; j < agentSpriteList.Count; j++)
		{
			tk2dSprite tk2dSprite = agentSpriteList[j];
			Renderer renderer = agentSpriteRendererList[j];
			if (this.agent.ghost)
			{
				tk2dSprite.color = ObjectSprite.ghostColor;
			}
			else if (flag)
			{
				tk2dSprite.color = ObjectSprite.hologramColor;
			}
			else
			{
				string name = tk2dSprite.name;
				if (name != null)
				{
					uint num = <PrivateImplementationDetails>.ComputeStringHash(name);
					if (num <= 2865582955U)
					{
						if (num <= 1424250329U)
						{
							if (num != 1116344469U)
							{
								if (num == 1424250329U)
								{
									if (name == "Hair")
									{
										tk2dSprite.color = this.agentHitbox.hairColor;
										if (this.agent.zombified && (this.agent.agentOriginalName == "Gorilla" || (this.gc.challenges.Contains("GorillaTown") && this.gc.levelType != "HomeBase" && this.agent.isPlayer == 0)))
										{
											tk2dSprite.color = this.agentHitbox.skinColor;
											goto IL_06B7;
										}
										goto IL_06B7;
									}
								}
							}
							else if (name == "Body")
							{
								if (this.agent.shirtless)
								{
									tk2dSprite.color = this.agentHitbox.skinColor;
									goto IL_06B7;
								}
								tk2dSprite.color = this.agentHitbox.bodyColor;
								goto IL_06B7;
							}
						}
						else if (num != 1570943852U)
						{
							if (num != 1621276709U)
							{
								if (num == 2865582955U)
								{
									if (name == "Eyes")
									{
										if (this.agent.usesNewHead)
										{
											tk2dSprite.color = AgentHitbox.skinClear;
											goto IL_06B7;
										}
										tk2dSprite.color = this.agentHitbox.eyesColor;
										goto IL_06B7;
									}
								}
							}
							else if (name == "Arm2")
							{
								if (this.agent.hasSpecialAbilityArm2 || this.agent.mechEmpty)
								{
									tk2dSprite.color = Color.white;
									goto IL_06B7;
								}
								if (this.agent.gun.meshRenderer.enabled && j <= 11)
								{
									tk2dSprite.color = new Color32(this.agentHitbox.skinColor.r, this.agentHitbox.skinColor.g, this.agentHitbox.skinColor.b, 0);
									goto IL_06B7;
								}
								if (this.agent.mechEmpty || this.agent.mechFilled)
								{
									tk2dSprite.color = AgentHitbox.skinMech;
									goto IL_06B7;
								}
								tk2dSprite.color = this.agentHitbox.skinColor;
								goto IL_06B7;
							}
						}
						else if (name == "Arm1")
						{
							if (this.agent.gun.meshRenderer.enabled && j <= 11 && !this.agent.mechEmpty && !this.agent.mechFilled)
							{
								tk2dSprite.color = new Color32(this.agentHitbox.skinColor.r, this.agentHitbox.skinColor.g, this.agentHitbox.skinColor.b, 0);
								goto IL_06B7;
							}
							if (this.agent.mechEmpty || this.agent.mechFilled)
							{
								tk2dSprite.color = AgentHitbox.skinMech;
								goto IL_06B7;
							}
							tk2dSprite.color = this.agentHitbox.skinColor;
							goto IL_06B7;
						}
					}
					else if (num <= 3444500064U)
					{
						if (num != 2996251363U)
						{
							if (num != 3248520825U)
							{
								if (num == 3444500064U)
								{
									if (name == "Footwear2")
									{
										tk2dSprite.color = this.agentHitbox.footwearColor;
										goto IL_06B7;
									}
								}
							}
							else if (name == "FacialHair")
							{
								tk2dSprite.color = this.agentHitbox.facialHairColor;
								goto IL_06B7;
							}
						}
						else if (name == "Head")
						{
							if (this.agent.usesNewHead)
							{
								tk2dSprite.color = AgentHitbox.skinClear;
								goto IL_06B7;
							}
							tk2dSprite.color = this.agentHitbox.skinColor;
							goto IL_06B7;
						}
					}
					else if (num != 3494832921U)
					{
						if (num != 3665422463U)
						{
							if (num == 3682200082U)
							{
								if (name == "Leg1")
								{
									if (this.agent.pantsless)
									{
										tk2dSprite.color = this.agentHitbox.skinColor;
										goto IL_06B7;
									}
									tk2dSprite.color = this.agentHitbox.legsColor;
									goto IL_06B7;
								}
							}
						}
						else if (name == "Leg2")
						{
							if (this.agent.pantsless)
							{
								tk2dSprite.color = this.agentHitbox.skinColor;
								goto IL_06B7;
							}
							tk2dSprite.color = this.agentHitbox.legsColor;
							goto IL_06B7;
						}
					}
					else if (name == "Footwear1")
					{
						tk2dSprite.color = this.agentHitbox.footwearColor;
						goto IL_06B7;
					}
				}
				tk2dSprite.color = this.playFieldObject.gc.normalColor;
			}
			IL_06B7:
			agentSpriteRendererListH[j].enabled = false;
			this.agentHitbox.agentSpriteRendererList[j].sharedMaterial = this.agentHitbox.offMaterials[j];
			this.curShader[agentNum] = "Off";
			if (this.agent.invisible || this.agent.rogueVisionInvisible || this.agent.ghost || this.agent.hologram)
			{
				float num2 = 0.5f;
				if (this.agent.ghost || this.agent.hologram)
				{
					num2 = 0.8f;
				}
				if ((this.agent.invisible || this.agent.rogueVisionInvisible) && this.agent.isPlayer == 0 && !this.agent.hasEmployer && !this.agent.oma.mindControlled)
				{
					num2 = 0f;
				}
				if (this.agent.ghost && this.agent.usesNewHead && (tk2dSprite.name == "Head" || tk2dSprite.name == "Eyes"))
				{
					num2 = 0f;
				}
				if ((!(tk2dSprite.name == "Arm1") && !(tk2dSprite.name == "Arm2")) || !this.agent.gun.meshRenderer.enabled)
				{
					tk2dSprite.color = new Color(tk2dSprite.color.r, tk2dSprite.color.g, tk2dSprite.color.b, num2);
				}
			}
		}
		if (this.agent.ghost)
		{
			this.agent.melee.arm1Sprite.color = ObjectSprite.ghostColor;
			this.agent.melee.arm2Sprite.color = ObjectSprite.ghostColor;
			this.agent.melee.meleeSprite.color = ObjectSprite.ghostColor;
			this.agent.gun.arm1Sprite.color = ObjectSprite.ghostColor;
			this.agent.gun.arm2Sprite.color = ObjectSprite.ghostColor;
			this.agent.gun.gunSprite.color = ObjectSprite.ghostColor;
		}
		else if (this.agent.hologram)
		{
			this.agent.melee.arm1Sprite.color = ObjectSprite.hologramColor;
			this.agent.melee.arm2Sprite.color = ObjectSprite.hologramColor;
			this.agent.melee.meleeSprite.color = ObjectSprite.hologramColor;
			this.agent.gun.arm1Sprite.color = ObjectSprite.hologramColor;
			this.agent.gun.arm2Sprite.color = ObjectSprite.hologramColor;
			this.agent.gun.gunSprite.color = ObjectSprite.hologramColor;
		}
		else if (this.agent.mechFilled || this.agent.mechEmpty)
		{
			this.agent.melee.arm1Sprite.color = AgentHitbox.skinMech;
			this.agent.melee.arm2Sprite.color = AgentHitbox.skinMech;
			this.agent.melee.meleeSprite.color = Color.white;
			this.agent.gun.arm1Sprite.color = AgentHitbox.skinMech;
			this.agent.gun.arm2Sprite.color = Color.white;
			this.agent.gun.gunSprite.color = Color.white;
		}
		else
		{
			this.agent.melee.arm1Sprite.color = this.agentHitbox.skinColor;
			this.agent.melee.arm2Sprite.color = this.agentHitbox.skinColor;
			this.agent.melee.meleeSprite.color = Color.white;
			this.agent.gun.arm1Sprite.color = this.agentHitbox.skinColor;
			this.agent.gun.arm2Sprite.color = this.agentHitbox.skinColor;
			this.agent.gun.gunSprite.color = Color.white;
		}
		this.agent.melee.arm1SpriteRenderer.sharedMaterial = this.agent.melee.arm1Off;
		this.agent.melee.arm2SpriteRenderer.sharedMaterial = this.agent.melee.arm2Off;
		this.agent.melee.meleeSpriteRenderer.sharedMaterial = this.agent.melee.meleeOff;
		this.agent.gun.arm1SpriteRenderer.sharedMaterial = this.agent.gun.arm1Off;
		this.agent.gun.arm2SpriteRenderer.sharedMaterial = this.agent.gun.arm2Off;
		this.agent.gun.gunSpriteRenderer.sharedMaterial = this.agent.gun.gunOff;
		if (this.agent.invisible || this.agent.rogueVisionInvisible || this.agent.ghost || this.agent.hologram)
		{
			float num3 = 0.5f;
			if (this.agent.ghost || this.agent.hologram)
			{
				num3 = 0.3f;
			}
			if ((this.agent.invisible || this.agent.rogueVisionInvisible) && this.agent.isPlayer == 0 && !this.agent.hasEmployer && !this.agent.oma.mindControlled)
			{
				num3 = 0f;
			}
			this.agent.melee.arm1Sprite.color = new Color(this.agent.melee.arm1Sprite.color.r, this.agent.melee.arm1Sprite.color.g, this.agent.melee.arm1Sprite.color.b, num3);
			this.agent.melee.arm2Sprite.color = new Color(this.agent.melee.arm2Sprite.color.r, this.agent.melee.arm2Sprite.color.g, this.agent.melee.arm2Sprite.color.b, num3);
			this.agent.melee.meleeSprite.color = new Color(this.agent.melee.meleeSprite.color.r, this.agent.melee.meleeSprite.color.g, this.agent.melee.meleeSprite.color.b, num3);
			this.agent.gun.arm1Sprite.color = new Color(this.agent.gun.arm1Sprite.color.r, this.agent.gun.arm1Sprite.color.g, this.agent.gun.arm1Sprite.color.b, num3);
			this.agent.gun.arm2Sprite.color = new Color(this.agent.gun.arm2Sprite.color.r, this.agent.gun.arm2Sprite.color.g, this.agent.gun.arm2Sprite.color.b, num3);
			this.agent.gun.gunSprite.color = new Color(this.agent.gun.gunSprite.color.r, this.agent.gun.gunSprite.color.g, this.agent.gun.gunSprite.color.b, num3);
		}
		if (!this.didSetRendererOffInitial)
		{
			if (this.gc.multiplayerMode && !this.gc.serverPlayer)
			{
				bool loadCompleteReally = this.gc.loadCompleteReally;
			}
			if (this.agentHitbox.head.color != AgentHitbox.initialColor)
			{
				this.didSetRendererOffInitial = true;
			}
		}
	}

	public void SetRenderer(string renderType)
	{
		this.SetRenderer(renderType, 0);
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			this.SetRenderer(renderType, 1);
			if (this.gc.fourPlayerMode)
			{
				this.SetRenderer(renderType, 2);
				this.SetRenderer(renderType, 3);
			}
		}
	}

	public void SetRenderer(string renderType, int agentNum)
	{
		if (renderType == "Flash")
		{
			if (this.isAgent)
			{
				List<tk2dSprite> agentSpriteList = this.agentHitbox.agentSpriteList;
				List<tk2dSprite> agentSpriteListH = this.agentHitbox.agentSpriteListH;
				List<Renderer> agentSpriteRendererList = this.agentHitbox.agentSpriteRendererList;
				List<Renderer> agentSpriteRendererListH = this.agentHitbox.agentSpriteRendererListH;
				bool flag = false;
				for (int i = 0; i < agentSpriteList.Count; i++)
				{
					if (this.flashType == "GhostBlaster")
					{
						bool flag2 = true;
						if (this.agent.usesNewHead && (i == 3 || i == 4 || i == 15 || i == 16))
						{
							flag2 = false;
						}
						if (flag2)
						{
							this.SetAgentHighlight(i, agentNum);
							if (this.mySpriteColor != spriteColor.RedHighlight || flag || this.mustRefreshColor)
							{
								agentSpriteListH[i].color = ObjectSprite.redHighlightColor;
								this.mySpriteColor = spriteColor.RedHighlight;
								flag = true;
							}
						}
					}
					else
					{
						bool flag3 = true;
						if (this.agent.usesNewHead && (i == 3 || i == 4 || i == 15 || i == 16))
						{
							flag3 = false;
						}
						if (flag3)
						{
							this.SetAgentHighlight(i, agentNum);
							if (this.mySpriteColor != spriteColor.Flash || flag || this.mustRefreshColor)
							{
								agentSpriteListH[i].color = this.playFieldObject.gc.flashColor;
								this.mySpriteColor = spriteColor.Flash;
								flag = true;
							}
						}
					}
				}
				this.spriteRendererDirty = false;
				this.curShader[agentNum] = "Flash";
			}
			else
			{
				if (this.flashType == "GhostBlaster")
				{
					this.SetObjectHighlight(agentNum);
					if (this.mySpriteColor != spriteColor.RedHighlight || this.mustRefreshColor)
					{
						this.sprH.color = ObjectSprite.redHighlightColor;
						this.mySpriteColor = spriteColor.RedHighlight;
					}
				}
				else
				{
					this.SetObjectHighlight(agentNum);
					this.sprH.color = this.playFieldObject.gc.flashColor;
					if (this.mySpriteColor != spriteColor.Flash || this.mustRefreshColor)
					{
						this.sprH.color = this.playFieldObject.gc.flashColor;
						this.mySpriteColor = spriteColor.Flash;
					}
				}
				this.player1Highlight = true;
				this.player2Highlight = true;
				this.player3Highlight = true;
				this.player4Highlight = true;
			}
		}
		if (this.flashTime <= 0f && renderType != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(renderType);
			if (num <= 2304141939U)
			{
				if (num <= 1430331081U)
				{
					if (num != 231126186U)
					{
						if (num != 1430331081U)
						{
							return;
						}
						renderType == "Flash";
						return;
					}
					else
					{
						if (!(renderType == "Off"))
						{
							return;
						}
						if (this.isAgent)
						{
							this.SetAgentOff(agentNum);
							return;
						}
						if (this.isItem)
						{
							this.curShader[agentNum] = "Off";
							if (this.mySpriteColor != spriteColor.None || this.mustRefreshColor)
							{
								this.sprH.color = ObjectSprite.clearColor;
								this.mySpriteColor = spriteColor.None;
								return;
							}
						}
						else
						{
							this.curShader[agentNum] = "Off";
							if (this.mySpriteColor != spriteColor.None || this.mustRefreshColor)
							{
								this.sprH.color = ObjectSprite.clearColor;
								this.mySpriteColor = spriteColor.None;
								return;
							}
						}
					}
				}
				else if (num != 1490954098U)
				{
					if (num != 1583058952U)
					{
						if (num != 2304141939U)
						{
							return;
						}
						if (!(renderType == "UseWithItemB"))
						{
							return;
						}
						if (this.isObject || this.isItem)
						{
							this.curShader[agentNum] = "UseWithItemB";
							if (this.useWithItemBrightness[agentNum] <= 0f && !this.useWithItemBrightening[agentNum])
							{
								this.useWithItemBrightening[agentNum] = true;
							}
							else if (this.useWithItemBrightness[agentNum] > 0.25f && this.useWithItemBrightening[agentNum])
							{
								this.useWithItemBrightening[agentNum] = false;
							}
							if (this.useWithItemBrightening[agentNum] && Time.timeScale != 0f)
							{
								this.useWithItemBrightness[agentNum] = this.useWithItemBrightness[agentNum] + Time.deltaTime * (1f / Time.timeScale) / 2f;
							}
							else if (Time.timeScale != 0f)
							{
								this.useWithItemBrightness[agentNum] = this.useWithItemBrightness[agentNum] - Time.deltaTime * (1f / Time.timeScale) / 2f;
							}
							if (this.useWithItemBrightness[agentNum] < 0f)
							{
								this.useWithItemBrightness[agentNum] = 0f;
							}
							this.SetObjectHighlight(agentNum);
							this.sprH.color = new Color32(ObjectSprite.highlightColor.r, ObjectSprite.highlightColor.g, ObjectSprite.highlightColor.b, (byte)(this.useWithItemBrightness[agentNum] * 500f));
							this.mySpriteColor = spriteColor.ItemHighlight;
							return;
						}
					}
					else
					{
						if (!(renderType == "FlashRepeatedly"))
						{
							return;
						}
						if (!this.flashedOrDangerousThisFrame)
						{
							if (this.isAgent)
							{
								if (!this.agent.rogueVisionInvisible)
								{
									bool flag4 = false;
									List<tk2dSprite> agentSpriteList2 = this.agentHitbox.agentSpriteList;
									List<tk2dSprite> agentSpriteListH2 = this.agentHitbox.agentSpriteListH;
									if (this.flashRepeatedlyOn)
									{
										this.flashRepeatedlyOn = false;
									}
									else
									{
										this.flashRepeatedlyOn = true;
									}
									for (int j = 0; j < agentSpriteList2.Count; j++)
									{
										if (this.flashRepeatedlyOn)
										{
											this.SetAgentOff(agentNum);
										}
										else
										{
											bool flag5 = true;
											if (this.agent.usesNewHead && (j == 3 || j == 4 || j == 15 || j == 16))
											{
												flag5 = false;
											}
											if (flag5)
											{
												this.SetAgentHighlight(j, agentNum);
												if (this.mySpriteColor != spriteColor.RedHighlight || flag4 || this.mustRefreshColor)
												{
													agentSpriteListH2[j].color = Color.red;
													this.mySpriteColor = spriteColor.RedHighlight;
													flag4 = true;
												}
											}
										}
									}
									this.spriteRendererDirty = false;
									this.curShader[agentNum] = "FlashRepeatedly";
									this.flashRepeatedlySequence++;
									if (this.flashRepeatedlySequence == 4)
									{
										this.flashRepeatedlySequence = 0;
									}
								}
							}
							else
							{
								if (this.flashRepeatedlyOn && this.flashRepeatedlySequence == 0)
								{
									this.flashRepeatedlyOn = false;
									if (this.sprGoH != null)
									{
										this.sprH.color = ObjectSprite.clearColor;
									}
								}
								else if (this.flashRepeatedlySequence == 2)
								{
									this.flashRepeatedlyOn = true;
									this.SetObjectHighlight(agentNum);
									this.sprH.color = Color.red;
								}
								this.curShader[agentNum] = "FlashRepeatedly";
								this.flashRepeatedlySequence++;
								if (this.flashRepeatedlySequence == 4)
								{
									this.flashRepeatedlySequence = 0;
								}
							}
						}
						this.flashedOrDangerousThisFrame = true;
						return;
					}
				}
				else
				{
					if (!(renderType == "Normal"))
					{
						return;
					}
					if (agentNum == 0)
					{
						this.player1Highlight = true;
						this.player2Highlight = false;
						this.player3Highlight = false;
						this.player4Highlight = false;
					}
					else if (agentNum == 1)
					{
						this.player1Highlight = false;
						this.player2Highlight = true;
						this.player3Highlight = false;
						this.player4Highlight = false;
					}
					else if (agentNum == 2)
					{
						this.player1Highlight = false;
						this.player2Highlight = false;
						this.player3Highlight = true;
						this.player4Highlight = false;
					}
					else if (agentNum == 3)
					{
						this.player1Highlight = false;
						this.player2Highlight = false;
						this.player3Highlight = false;
						this.player4Highlight = true;
					}
					if (this.isAgent)
					{
						bool flag6 = false;
						List<tk2dSprite> agentSpriteList3 = this.agentHitbox.agentSpriteList;
						List<tk2dSprite> agentSpriteListH3 = this.agentHitbox.agentSpriteListH;
						for (int k = 0; k < agentSpriteList3.Count; k++)
						{
							bool flag7 = true;
							if (this.agent.usesNewHead && (k == 3 || k == 4 || k == 15 || k == 16))
							{
								flag7 = false;
							}
							if (flag7)
							{
								this.SetAgentHighlight(k, agentNum);
								if (this.mySpriteColor != spriteColor.Highlight || flag6 || this.mustRefreshColor)
								{
									agentSpriteListH3[k].color = ObjectSprite.highlightColor;
									this.mySpriteColor = spriteColor.Highlight;
									flag6 = true;
								}
							}
						}
						this.spriteRendererDirty = false;
						this.curShader[agentNum] = "Normal";
						return;
					}
					this.SetObjectHighlight(agentNum);
					if (this.mySpriteColor != spriteColor.Highlight || this.mustRefreshColor)
					{
						this.sprH.color = ObjectSprite.highlightColor;
						this.mySpriteColor = spriteColor.Highlight;
					}
					this.curShader[agentNum] = "Normal";
					return;
				}
			}
			else if (num <= 3109467651U)
			{
				if (num != 2596344995U)
				{
					if (num != 3109467651U)
					{
						return;
					}
					if (!(renderType == "UseWithItem2"))
					{
						return;
					}
					if (this.curShader[0] != "Normal" && this.curShader[1] != "Normal" && this.curShader[2] != "Normal" && this.curShader[3] != "Normal")
					{
						if (this.useWithItemBrightness[agentNum] <= 0f && !this.useWithItemBrightening[agentNum])
						{
							this.useWithItemBrightening[agentNum] = true;
						}
						else if (this.useWithItemBrightness[agentNum] > 0.25f && this.useWithItemBrightening[agentNum])
						{
							this.useWithItemBrightening[agentNum] = false;
						}
						if (this.useWithItemBrightening[agentNum] && Time.timeScale != 0f)
						{
							this.useWithItemBrightness[agentNum] = this.useWithItemBrightness[agentNum] + Time.deltaTime * (1f / Time.timeScale);
						}
						else if (Time.timeScale != 0f)
						{
							this.useWithItemBrightness[agentNum] = this.useWithItemBrightness[agentNum] - Time.deltaTime * (1f / Time.timeScale);
						}
						if (this.useWithItemBrightness[agentNum] < 0f)
						{
							this.useWithItemBrightness[agentNum] = 0f;
						}
						if (this.isAgent)
						{
							if ((this.agent.brain.active || this.agent.dead) && !this.agent.rogueVisionInvisible)
							{
								List<tk2dSprite> agentSpriteList4 = this.agentHitbox.agentSpriteList;
								List<tk2dSprite> agentSpriteListH4 = this.agentHitbox.agentSpriteListH;
								for (int l = 0; l < agentSpriteList4.Count; l++)
								{
									bool flag8 = true;
									if (this.agent.usesNewHead && (l == 3 || l == 4 || l == 15 || l == 16))
									{
										flag8 = false;
									}
									if (flag8)
									{
										this.SetAgentHighlight(l, agentNum);
										tk2dBaseSprite tk2dBaseSprite = agentSpriteListH4[l];
										this.curShader[agentNum] = "UseWithItem2";
										this.mySpriteColor = spriteColor.ItemHighlight;
										tk2dBaseSprite.color = new Color32(ObjectSprite.highlightColor.r, ObjectSprite.highlightColor.g, ObjectSprite.highlightColor.b, (byte)(this.useWithItemBrightness[agentNum] * 500f));
									}
								}
								this.spriteRendererDirty = false;
								return;
							}
						}
						else if (this.isObject)
						{
							this.SetObjectHighlight(agentNum);
							this.mySpriteColor = spriteColor.ItemHighlight;
							this.sprH.color = new Color32(ObjectSprite.highlightColor.r, ObjectSprite.highlightColor.g, ObjectSprite.highlightColor.b, (byte)(this.useWithItemBrightness[agentNum] * 500f));
							this.curShader[agentNum] = "UseWithItem2";
						}
					}
				}
				else
				{
					if (!(renderType == "Frozen"))
					{
						return;
					}
					if (!this.isAgent)
					{
						this.SetObjectHighlight(agentNum);
						this.sprH.color = this.playFieldObject.gc.frozenColor;
						this.curShader[agentNum] = "Frozen";
						return;
					}
					if (this.agentColorDirty && !this.agent.rogueVisionInvisible)
					{
						this.agentColorDirty = false;
						List<tk2dSprite> agentSpriteList5 = this.agentHitbox.agentSpriteList;
						for (int m = 0; m < agentSpriteList5.Count; m++)
						{
							agentSpriteList5[m].color = this.playFieldObject.gc.frozenColor;
							this.curShader[agentNum] = "Frozen";
						}
						return;
					}
				}
			}
			else if (num != 3366780899U)
			{
				if (num != 3414855460U)
				{
					if (num != 3421510547U)
					{
						return;
					}
					if (!(renderType == "Dangerous"))
					{
						return;
					}
					if (!this.flashedOrDangerousThisFrame)
					{
						if (this.isAgent)
						{
							if (!this.agent.rogueVisionInvisible)
							{
								bool flag9 = false;
								List<tk2dSprite> agentSpriteList6 = this.agentHitbox.agentSpriteList;
								List<tk2dSprite> agentSpriteListH5 = this.agentHitbox.agentSpriteListH;
								for (int n = 0; n < agentSpriteList6.Count; n++)
								{
									bool flag10 = true;
									if (this.agent.usesNewHead && (n == 3 || n == 4 || n == 15 || n == 16))
									{
										flag10 = false;
									}
									if (flag10)
									{
										this.SetAgentHighlight(n, agentNum);
										if (this.mySpriteColor != spriteColor.Flash || flag9 || this.mustRefreshColor)
										{
											agentSpriteListH5[n].color = this.playFieldObject.gc.flashColor;
											this.mySpriteColor = spriteColor.Flash;
											flag9 = true;
										}
									}
									this.curShader[agentNum] = "Dangerous";
								}
								this.spriteRendererDirty = false;
							}
						}
						else
						{
							if (this.dangerousOn)
							{
								this.dangerousTime += Time.deltaTime;
								if (this.dangerousTime >= 0.5f)
								{
									this.dangerousOn = false;
									this.dangerousTime = 0f;
								}
								if (this.sprGoH != null && (this.mySpriteColor != spriteColor.None || this.mustRefreshColor))
								{
									this.sprH.color = ObjectSprite.clearColor;
									this.mySpriteColor = spriteColor.None;
								}
							}
							else
							{
								this.dangerousTime += Time.deltaTime;
								if (this.dangerousTime >= 0.5f)
								{
									this.dangerousOn = true;
									this.dangerousTime = 0f;
								}
								this.SetObjectHighlight(agentNum);
								if (this.mySpriteColor != spriteColor.RedHighlight || this.mustRefreshColor)
								{
									this.sprH.color = Color.red;
									this.mySpriteColor = spriteColor.RedHighlight;
								}
							}
							this.curShader[agentNum] = "Dangerous";
						}
					}
					this.flashedOrDangerousThisFrame = true;
					return;
				}
				else
				{
					if (!(renderType == "Burnt"))
					{
						return;
					}
					if (!this.isAgent)
					{
						this.SetObjectHighlight(agentNum);
						this.sprH.color = this.playFieldObject.gc.burntColor;
						this.curShader[agentNum] = "Burnt";
						return;
					}
					if (this.agentColorDirty && !this.agent.rogueVisionInvisible)
					{
						this.agentColorDirty = false;
						List<tk2dSprite> agentSpriteList7 = this.agentHitbox.agentSpriteList;
						for (int num2 = 0; num2 < agentSpriteList7.Count; num2++)
						{
							if (num2 == 3 || num2 == 15)
							{
								if (!this.agent.usesNewHead)
								{
									if (this.agent.zombified)
									{
										agentSpriteList7[num2].color = Color.yellow;
									}
									else if (this.agent.shapeShifter)
									{
										agentSpriteList7[num2].color = Color.red;
									}
									else
									{
										agentSpriteList7[num2].color = this.playFieldObject.gc.normalColor;
									}
								}
							}
							else
							{
								agentSpriteList7[num2].color = this.playFieldObject.gc.burntColor;
							}
							this.curShader[agentNum] = "Burnt";
						}
						return;
					}
				}
			}
			else
			{
				if (!(renderType == "UseWithItem"))
				{
					return;
				}
				if (this.isObject)
				{
					this.curShader[agentNum] = "UseWithItem";
					if (this.useWithItemBrightness[agentNum] <= 0f && !this.useWithItemBrightening[agentNum])
					{
						this.useWithItemBrightening[agentNum] = true;
					}
					else if (this.useWithItemBrightness[agentNum] > 0.25f && this.useWithItemBrightening[agentNum])
					{
						this.useWithItemBrightening[agentNum] = false;
					}
					if (this.useWithItemBrightening[agentNum] && Time.timeScale != 0f)
					{
						this.useWithItemBrightness[agentNum] = this.useWithItemBrightness[agentNum] + Time.deltaTime * (1f / Time.timeScale) / 2f;
					}
					else if (Time.timeScale != 0f)
					{
						this.useWithItemBrightness[agentNum] = this.useWithItemBrightness[agentNum] - Time.deltaTime * (1f / Time.timeScale) / 2f;
					}
					if (this.useWithItemBrightness[agentNum] < 0f)
					{
						this.useWithItemBrightness[agentNum] = 0f;
					}
					this.SetObjectHighlight(agentNum);
					this.sprH.color = new Color32(ObjectSprite.greenHighlightColor.r, ObjectSprite.greenHighlightColor.g, ObjectSprite.greenHighlightColor.b, (byte)(this.useWithItemBrightness[agentNum] * 500f));
					this.mySpriteColor = spriteColor.ItemHighlight;
					return;
				}
			}
		}
	}

	public void RefreshRenderer()
	{
		this.RefreshRenderer(0);
		if ((this.gc.coopMode || this.gc.fourPlayerMode) && this.curShader[0] != "Normal")
		{
			this.RefreshRenderer(1);
			if (this.gc.fourPlayerMode)
			{
				this.RefreshRenderer(2);
				this.RefreshRenderer(3);
			}
		}
	}

	public void RefreshRenderer(int agentNum)
	{
		bool flag = true;
		if (this.isObject && !this.gc.loadComplete)
		{
			flag = false;
		}
		if (flag)
		{
			string text = this.curShader[agentNum];
			if (text != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
				if (num <= 2304141939U)
				{
					if (num <= 1430331081U)
					{
						if (num != 231126186U)
						{
							if (num != 1430331081U)
							{
								return;
							}
							if (!(text == "Flash"))
							{
								return;
							}
							this.SetRenderer("Flash", agentNum);
							return;
						}
						else
						{
							if (!(text == "Off"))
							{
								return;
							}
							this.SetRenderer("Off", agentNum);
							return;
						}
					}
					else if (num != 1490954098U)
					{
						if (num != 1583058952U)
						{
							if (num != 2304141939U)
							{
								return;
							}
							if (!(text == "UseWithItemB"))
							{
								return;
							}
							this.SetRenderer("UseWithItemB", agentNum);
							return;
						}
						else
						{
							if (!(text == "FlashRepeatedly"))
							{
								return;
							}
							this.SetRenderer("FlashRepeatedly", agentNum);
							return;
						}
					}
					else
					{
						if (!(text == "Normal"))
						{
							return;
						}
						this.SetRenderer("Normal", agentNum);
						this.curHighlight[agentNum] = "Normal";
						return;
					}
				}
				else if (num <= 3109467651U)
				{
					if (num != 2596344995U)
					{
						if (num != 3109467651U)
						{
							return;
						}
						if (!(text == "UseWithItem2"))
						{
							return;
						}
						this.SetRenderer("UseWithItem2", agentNum);
						return;
					}
					else
					{
						if (!(text == "Frozen"))
						{
							return;
						}
						this.SetRenderer("Frozen", agentNum);
					}
				}
				else if (num != 3366780899U)
				{
					if (num != 3414855460U)
					{
						if (num != 3421510547U)
						{
							return;
						}
						if (!(text == "Dangerous"))
						{
							return;
						}
						this.SetRenderer("Dangerous", agentNum);
						return;
					}
					else
					{
						if (!(text == "Burnt"))
						{
							return;
						}
						this.SetRenderer("Burnt", agentNum);
						return;
					}
				}
				else
				{
					if (!(text == "UseWithItem"))
					{
						return;
					}
					this.SetRenderer("UseWithItem", agentNum);
					return;
				}
			}
		}
	}

	public void Flash()
	{
		this.Flash("");
	}

	public void Flash(string type)
	{
		bool flag = true;
		if (this.agent != null && this.agent.justDied)
		{
			flag = false;
		}
		if (flag && this.playFieldObject.onCamera)
		{
			this.flashType = type;
			this.SetRenderer("Flash");
			if (this.isAgent)
			{
				this.flashTime = 0.075f;
			}
			else
			{
				this.flashTime = 0.05f;
			}
			if (this.objectReal != null && this.objectReal.extraSprites.Count > 0)
			{
				for (int i = 0; i < this.objectReal.extraSprites.Count; i++)
				{
					if (this.objectReal.extraSprites[i] != this && this.objectReal.extraSprites[i].flashTime != this.flashTime)
					{
						this.objectReal.extraSprites[i].Flash(type);
					}
				}
			}
		}
	}

	public virtual void OnMouseDown()
	{
		if (this.gc.playerControl.keyboardPlayer != null)
		{
			MainGUI mainGUI = this.gc.playerControl.keyboardPlayer.mainGUI;
			if (mainGUI.showingTarget)
			{
				if (mainGUI.targetObject != null)
				{
					if (!mainGUI.targetObject.TargetObject(this.playFieldObject, "Combine"))
					{
						this.gc.audioHandler.Play(this.gc.playerControl.keyboardPlayer, "CantDo");
					}
					this.gc.playerControl.keyboardPlayer.mainGUI.preventClicks = true;
					return;
				}
				if (mainGUI.targetItem != null)
				{
					if (!mainGUI.targetItem.TargetObject(this.playFieldObject, "Combine"))
					{
						this.gc.audioHandler.Play(this.gc.playerControl.keyboardPlayer, "CantDo");
					}
					this.gc.playerControl.keyboardPlayer.mainGUI.preventClicks = true;
				}
			}
		}
	}

	public void MouseDownAgent()
	{
		this.OnMouseDown();
	}

	public void LateUpdateObjectSprite()
	{
		if ((this.player1Highlight || this.player2Highlight || this.player3Highlight || this.player4Highlight) && Time.timeScale != 0f && !this.gc.multiplayerMode)
		{
			if (this.gc.menuGUI.onMenu)
			{
				this.MouseOrTargetExit(this.gc.playerAgent);
			}
			else if (this.gc.mainGUI.openedQuestSheet)
			{
				this.MouseOrTargetExit(this.gc.playerAgent);
			}
		}
		if (this.gc.menuGUI.onMenu || this.gc.mainGUI.openedQuestSheet)
		{
			this.SetRenderer("Off");
		}
		if (!this.gc.coopMode && !this.gc.fourPlayerMode)
		{
			if (this.flashTime >= 0f && Time.timeScale > 0f)
			{
				this.flashTime -= Time.deltaTime * (1f / Time.timeScale);
				if (this.flashTime < 0f)
				{
					if (this.curHighlight[0] != "Normal")
					{
						this.SetRenderer("Off");
						if (this.frozen)
						{
							this.agentColorDirty = true;
						}
					}
					else if (this.agent != null && (this.curHighlight[0] == "Normal" || this.agent.hasGettingBitByAgent))
					{
						this.SetRenderer("Off");
					}
				}
				else
				{
					this.SetRenderer("Flash");
				}
			}
			else if (this.flashingRepeatedly)
			{
				this.SetRenderer("FlashRepeatedly");
			}
			else if (this.dangerous)
			{
				this.SetRenderer("Dangerous");
			}
			else if (this.useWithItem2[0] && this.curShader[0] != "Normal")
			{
				this.SetRenderer("UseWithItem2", 0);
			}
			else if (this.useWithItemB[0] && this.curShader[0] != "Normal")
			{
				this.SetRenderer("UseWithItemB", 0);
			}
			else if (this.useWithItem[0] && this.curShader[0] != "Normal")
			{
				this.SetRenderer("UseWithItem", 0);
			}
			else if (this.curShader[0] == "Normal")
			{
				this.RefreshRenderer(0);
			}
			else if (this.burnt && this.curShader[0] != "Burnt")
			{
				this.agentColorDirty = true;
				this.SetRenderer("Burnt");
			}
			else if (this.frozen && this.curShader[0] != "Frozen")
			{
				this.agentColorDirty = true;
				this.SetRenderer("Frozen");
			}
			else if (!this.didSetRendererOffInitial)
			{
				this.SetRenderer("Off");
				this.didSetRendererOffInitial = true;
			}
		}
		else if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			bool flag = false;
			if (this.flashTime >= 0f && Time.timeScale > 0f)
			{
				this.flashTime -= Time.deltaTime * (1f / Time.timeScale);
				if (this.flashTime < 0f)
				{
					this.SetRenderer("Off");
					if (this.frozen)
					{
						this.agentColorDirty = true;
					}
				}
				else
				{
					this.SetRenderer("Flash");
				}
			}
			else if (this.flashingRepeatedly)
			{
				this.SetRenderer("FlashRepeatedly");
				flag = true;
			}
			else if (this.dangerous)
			{
				this.SetRenderer("Dangerous");
				flag = true;
			}
			else if (!this.gc.fourPlayerMode)
			{
				if (this.useWithItem2[0] && !this.useWithItem2[1] && this.curShader[0] != "Normal" && this.curShader[1] != "Normal")
				{
					this.player1Highlight = true;
					this.player2Highlight = false;
					this.SetRenderer("UseWithItem2", 0);
					flag = true;
				}
				else if (!this.useWithItem2[0] && this.useWithItem2[1] && this.curShader[0] != "Normal" && this.curShader[1] != "Normal")
				{
					this.player1Highlight = false;
					this.player2Highlight = true;
					this.SetRenderer("UseWithItem2", 1);
					flag = true;
				}
				else if (this.useWithItem2[0] && this.useWithItem2[1] && this.curShader[0] != "Normal" && this.curShader[1] != "Normal")
				{
					this.player1Highlight = true;
					this.player2Highlight = true;
					this.SetRenderer("UseWithItem2", 0);
					this.SetRenderer("UseWithItem2", 1);
					flag = true;
				}
				else if (this.useWithItemB[0] && this.curShader[0] != "Normal" && !this.useWithItemB[1] && this.curShader[1] != "Normal")
				{
					this.player1Highlight = true;
					this.player2Highlight = false;
					this.SetRenderer("UseWithItemB", 0);
					flag = true;
				}
				else if (this.useWithItemB[1] && this.curShader[1] != "Normal" && !this.useWithItemB[0] && this.curShader[0] != "Normal")
				{
					this.player1Highlight = false;
					this.player2Highlight = true;
					this.SetRenderer("UseWithItemB", 1);
					flag = true;
				}
				else if (this.useWithItemB[0] && this.curShader[0] != "Normal" && this.useWithItemB[1] && this.curShader[1] != "Normal")
				{
					this.player1Highlight = true;
					this.player2Highlight = true;
					this.SetRenderer("UseWithItemB", 0);
					this.SetRenderer("UseWithItemB", 1);
					flag = true;
				}
				else if (this.useWithItem[0] && this.curShader[0] != "Normal" && !this.useWithItem[1] && this.curShader[1] != "Normal")
				{
					this.player1Highlight = true;
					this.player2Highlight = false;
					this.SetRenderer("UseWithItem", 0);
					flag = true;
				}
				else if (this.useWithItem[1] && this.curShader[1] != "Normal" && !this.useWithItem[0] && this.curShader[0] != "Normal")
				{
					this.player1Highlight = false;
					this.player2Highlight = true;
					this.SetRenderer("UseWithItem", 1);
					flag = true;
				}
				else if (this.useWithItem[0] && this.curShader[0] != "Normal" && this.useWithItem[1] && this.curShader[1] != "Normal")
				{
					this.player1Highlight = true;
					this.player2Highlight = true;
					this.SetRenderer("UseWithItem", 0);
					this.SetRenderer("UseWithItem", 1);
					flag = true;
				}
				else if (this.curShader[0] == "Normal" && this.curShader[1] != "Normal")
				{
					this.player1Highlight = true;
					this.player2Highlight = false;
					this.RefreshRenderer(0);
					flag = true;
				}
				else if (this.curShader[0] != "Normal" && this.curShader[1] == "Normal")
				{
					this.player1Highlight = false;
					this.player2Highlight = true;
					this.RefreshRenderer(1);
					flag = true;
				}
				else if (this.curShader[0] == "Normal" && this.curShader[1] == "Normal")
				{
					this.player1Highlight = true;
					this.player2Highlight = true;
					this.RefreshRenderer(0);
					this.RefreshRenderer(1);
					flag = true;
				}
			}
			else
			{
				if (this.curShader[0] == "Normal")
				{
					this.player1Highlight = true;
					this.RefreshRenderer(0);
					flag = true;
				}
				if (this.curShader[1] == "Normal")
				{
					this.player2Highlight = true;
					this.RefreshRenderer(1);
					flag = true;
				}
				if (this.curShader[2] == "Normal")
				{
					this.player3Highlight = true;
					this.RefreshRenderer(2);
					flag = true;
				}
				if (this.curShader[3] == "Normal")
				{
					this.player4Highlight = true;
					this.RefreshRenderer(3);
					flag = true;
				}
			}
			if (!flag)
			{
				if (this.burnt && this.curShader[0] != "Burnt")
				{
					this.agentColorDirty = true;
					this.SetRenderer("Burnt");
				}
				else if (this.frozen && this.curShader[0] != "Frozen")
				{
					this.agentColorDirty = true;
					this.SetRenderer("Frozen");
				}
				else if (!this.didSetRendererOffInitial)
				{
					this.SetRenderer("Off");
					this.didSetRendererOffInitial = true;
				}
			}
		}
		this.flashedOrDangerousThisFrame = false;
	}
}
