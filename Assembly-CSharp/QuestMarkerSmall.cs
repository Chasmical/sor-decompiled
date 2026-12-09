using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking;
using UnityEngine.UI;
using Vectrosity;

[NetworkSettings(channel = 3, sendInterval = 0.1f)]
public class QuestMarkerSmall : NetworkBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IEventSystemHandler
{
	public GameController gc;

	public Quest quest;

	public QuestMarker questMarker;

	[SyncVar]
	private NetworkInstanceId questMarkerID;

	public Image myImage;

	public Image myImageH;

	public InvInterface invInterface;

	[SyncVar]
	public string markerName;

	[SyncVar]
	public bool minimapBig;

	public Transform tr;

	public bool lineExists;

	public bool showingLine;

	public VectorLine myLine;

	public Transform questColorIndicatorTr;

	public QuestSlot questSlot;

	public QuestSlotBig questSlotBig;

	public Text myText;

	public GameObject myTextGo;

	public QuestSheet questSheet;

	public bool simpleMarker;

	public PlayfieldObject simpleMarkerObject;

	public CircleCollider2D circleCollider2D;

	public bool highlighted;

	public bool reallyStarted;

	public Minimap minimap;

	[SyncVar]
	public bool controlledByServer;

	public bool isBigQuest;

	public string bigQuest;

	public Color orange;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.invInterface = this.gc.mainGUI.transform.Find("Inventory").GetComponent<InvInterface>();
		this.myImage = base.GetComponent<Image>();
		this.tr = base.transform;
		this.circleCollider2D = base.GetComponent<CircleCollider2D>();
		this.myText = this.tr.GetChild(0).GetComponent<Text>();
		this.myTextGo = this.myText.gameObject;
		this.questSheet = this.gc.mainGUI.transform.Find("QuestSheet").GetComponent<QuestSheet>();
		if (base.name.Contains("PlayerMarker") || base.name.Contains("StartingChunk") || base.name.Contains("EndingChunk"))
		{
			this.simpleMarker = true;
			if (this.tr.parent.name == "MinimapBig")
			{
				this.NetworkminimapBig = true;
			}
		}
		if (base.name.Contains("PlayerMarker") && !this.gc.multiplayerMode)
		{
			if ((this.gc.coopMode || this.gc.fourPlayerMode) && base.name == "PlayerMarker")
			{
				this.NetworkmarkerName = this.gc.nameDB.GetName("PlayerMarker1", "Interface");
			}
			else
			{
				this.NetworkmarkerName = this.gc.nameDB.GetName(base.name, "Interface");
			}
		}
		this.orange = new Color32(253, 112, 0, byte.MaxValue);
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
			while (this.questMarker == null)
			{
				yield return null;
			}
			this.StartReal();
		}
		yield break;
	}

	private IEnumerator ClientWaitToStart()
	{
		GameObject myGo = null;
		do
		{
			if (this.questMarker == null)
			{
				myGo = ClientScene.FindLocalObject(this.questMarkerID);
				if (myGo != null)
				{
					this.questMarker = myGo.GetComponent<QuestMarker>();
				}
			}
			yield return new WaitForSeconds(0.1f);
		}
		while (this.questMarker == null);
		while (!this.questMarker.reallyStarted)
		{
			yield return null;
		}
		this.quest = this.questMarker.quest;
		if (this.minimapBig)
		{
			this.tr.SetParent(this.gc.minimapBig.transform);
			this.tr.localScale = new Vector3(1.5f, 1.5f, 1f);
		}
		else
		{
			this.tr.SetParent(this.gc.minimap.transform);
			this.tr.localScale = new Vector3(1f, 1f, 1f);
		}
		this.StartReal();
		yield break;
	}

	public void StartReal()
	{
		this.reallyStarted = true;
		if (this.gc.multiplayerMode && this.gc.serverPlayer && !this.simpleMarker)
		{
			this.NetworkquestMarkerID = this.questMarker.GetComponent<NetworkIdentity>().netId;
		}
		if (base.name.Contains("PlayerMarker") || base.name.Contains("StartingChunk") || base.name.Contains("EndingChunk"))
		{
			this.simpleMarker = true;
			if (!base.name.Contains("PlayerMarker"))
			{
				this.NetworkmarkerName = this.gc.nameDB.GetName(base.name, "Interface");
			}
		}
		if (this.minimapBig)
		{
			this.myImageH = base.transform.Find("ImageH").GetComponent<Image>();
		}
		this.minimap = this.tr.parent.GetComponent<Minimap>();
	}

	public void OnPointerEnter(PointerEventData data)
	{
		if (!this.gc.mainGUI.interfaceAnimPlaying || !this.minimapBig)
		{
			if (!this.minimapBig)
			{
				if (this.questMarker != null)
				{
					if (this.myImage.color != this.questMarker.invis)
					{
						this.invInterface.ShowCursorText(this.markerName);
					}
				}
				else
				{
					this.invInterface.ShowCursorText(this.markerName);
				}
			}
			else if (this.gc.mainGUI.questSheetScript.lastOpenedByPlayer != null && this.gc.mainGUI.questSheetScript.lastOpenedByPlayer.controllerType == "Keyboard")
			{
				bool flag = true;
				if (this.questMarker != null && this.myImage.color == this.questMarker.invis)
				{
					flag = false;
				}
				if (flag)
				{
					this.invInterface.ShowCursorText(this.markerName);
					if (this.gc.mainGUI.questSheetScript.teleportMessage == "Yes")
					{
						string text = this.TeleportToMarker(this.gc.mainGUI.questSheetScript.lastOpenedByPlayer, true);
						if (!(text == "Yes"))
						{
							this.invInterface.ShowCursorText(this.markerName, text);
						}
					}
				}
			}
		}
	}

	public void OnPointerExit(PointerEventData data)
	{
		this.invInterface.HideCursorText();
	}

	public void OnPointerDown(PointerEventData data)
	{
		if (data.button == PointerEventData.InputButton.Left && this.minimapBig && this.gc.mainGUI.questSheetScript.lastOpenedByPlayer.controllerType == "Keyboard")
		{
			if (this.gc.mainGUI.questSheetScript.teleportMessage == "Yes")
			{
				string text = this.TeleportToMarker(this.gc.mainGUI.questSheetScript.lastOpenedByPlayer, true);
				if (text == "Yes")
				{
					this.TeleportToMarker(this.gc.playerAgent, false);
				}
				else
				{
					this.gc.audioHandler.Play(this.gc.playerAgent, "CantDo");
				}
			}
			else
			{
				this.gc.mainGUI.questSheetScript.FlashTeleportMessage();
				this.gc.audioHandler.Play(this.gc.playerAgent, "CantDo");
			}
		}
	}

	public string TeleportToMarker(Agent myAgent, bool testing)
	{
		if (!testing)
		{
			myAgent.mainGUI.HideQuestSheet();
		}
		if (this.quest != null && base.name != "StartingChunk" && base.name != "EndingChunk" && !base.name.Contains("PlayerMarker"))
		{
			if (this.quest.discovered)
			{
				if (testing)
				{
					return myAgent.CanTeleportToObject(this.questMarker.myObject, false);
				}
				if (this.questMarker.myObject != null)
				{
					myAgent.TeleportToObject(this.questMarker.myObject);
				}
				else
				{
					myAgent.Teleport(myAgent.FindTeleportLocation(this.questMarker.objectPos));
				}
			}
			else
			{
				if (testing)
				{
					return "CantTeleportNoDiscoveries";
				}
				myAgent.SayDialogue("CantTeleportNoDiscoveries");
			}
		}
		else if (this.questMarker != null)
		{
			if (!this.questMarker.playerSeen)
			{
				if (testing)
				{
					return "CantTeleportNoDiscoveries";
				}
				myAgent.SayDialogue("CantTeleportNoDiscoveries");
			}
			else
			{
				if (testing)
				{
					return myAgent.CanTeleportToObject(this.questMarker.myObject, false);
				}
				if (this.questMarker.myObject != null)
				{
					myAgent.TeleportToObject(this.questMarker.myObject);
				}
				else
				{
					myAgent.Teleport(myAgent.FindTeleportLocation(this.questMarker.objectPos));
				}
			}
		}
		else
		{
			if (this.minimap == null)
			{
				this.minimap = this.tr.parent.GetComponent<Minimap>();
			}
			string name = base.name;
			switch (name)
			{
			case "PlayerMarker":
				if (this.gc.multiplayerMode)
				{
					this.simpleMarkerObject = this.minimap.playerMarkerAgent;
				}
				else
				{
					this.simpleMarkerObject = this.gc.playerAgent;
				}
				break;
			case "PlayerMarker2":
				if (this.gc.multiplayerMode)
				{
					this.simpleMarkerObject = this.minimap.playerMarker2Agent;
				}
				else
				{
					this.simpleMarkerObject = this.gc.playerAgent2;
				}
				break;
			case "PlayerMarker3":
				if (this.gc.multiplayerMode)
				{
					this.simpleMarkerObject = this.minimap.playerMarker3Agent;
				}
				else
				{
					this.simpleMarkerObject = this.gc.playerAgent3;
				}
				break;
			case "PlayerMarker4":
				if (this.gc.multiplayerMode)
				{
					this.simpleMarkerObject = this.minimap.playerMarker4Agent;
				}
				else
				{
					this.simpleMarkerObject = this.gc.playerAgent4;
				}
				break;
			case "PlayerMarker5":
				this.simpleMarkerObject = this.minimap.playerMarker5Agent;
				break;
			case "StartingChunk":
				this.simpleMarkerObject = this.gc.startingPoint;
				break;
			case "EndingChunk":
				this.simpleMarkerObject = this.gc.exitPoint;
				break;
			}
			if (testing)
			{
				return myAgent.CanTeleportToObject(this.simpleMarkerObject, false);
			}
			myAgent.TeleportToObject(this.simpleMarkerObject);
		}
		return "Yes";
	}

	public void SetupLine()
	{
		if (this.gc.consoleVersion)
		{
			return;
		}
		List<Vector2> list = new List<Vector2>();
		if (this.quest != null)
		{
			this.questSlot = this.quest.questSlot;
		}
		if (this.questSlot == null)
		{
			if (this.isBigQuest)
			{
				this.questSlotBig = this.questSheet.questSlotBig;
			}
			else
			{
				this.questSlot = this.questSheet.questSlot[3];
			}
		}
		if (!(this.questSheet.otherAgent != null) || !(this.questSlot != this.questSheet.questSlot[3]))
		{
			if (!this.isBigQuest || !(this.questSheet.lastOpenedByPlayer.bigQuest != this.bigQuest))
			{
				if (this.isBigQuest)
				{
					this.questColorIndicatorTr = this.questSlotBig.questColorIndicatorTr;
					this.myLine = new VectorLine("Test", list, this.questSlotBig.lineTexture, 5f);
					this.myLine.SetCanvas(this.questSheet.canvas);
					this.myLine.material = this.questSlotBig.lineMaterial;
					this.questSlotBig.questLines.Add(this.myLine);
				}
				else
				{
					this.questColorIndicatorTr = this.questSlot.questColorIndicatorTr;
					this.myLine = new VectorLine("Test", list, this.questSlot.lineTexture, 5f);
					this.myLine.SetCanvas(this.questSheet.canvas);
					this.myLine.material = this.questSlot.lineMaterial;
					this.questSlot.questLines.Add(this.myLine);
				}
				this.lineExists = true;
			}
		}
	}

	public void ModifyLine()
	{
		if (this.gc.consoleVersion)
		{
			return;
		}
		if (this.isBigQuest)
		{
			this.myLine.color = this.orange;
			this.questSlotBig.questColorIndicatorTr.localPosition = new Vector3(-205f, this.questSlotBig.questColorIndicatorTr.localPosition.y, this.questSlotBig.questColorIndicatorTr.localPosition.z);
		}
		else
		{
			string slotColor = this.questSlot.slotColor;
			if (slotColor != null)
			{
				if (!(slotColor == "Red"))
				{
					if (!(slotColor == "Blue"))
					{
						if (!(slotColor == "Magenta"))
						{
							if (slotColor == "Yellow")
							{
								this.myLine.color = Color.yellow;
								this.questSlot.questColorIndicatorTr.localPosition = new Vector3(-205f, this.questSlot.questColorIndicatorTr.localPosition.y, this.questSlot.questColorIndicatorTr.localPosition.z);
							}
						}
						else
						{
							this.myLine.color = Color.magenta;
						}
					}
					else
					{
						this.myLine.color = Color.cyan;
					}
				}
				else
				{
					this.myLine.color = Color.red;
				}
			}
		}
		this.myLine.points2.Clear();
		this.myLine.points2.Add(new Vector2(this.questColorIndicatorTr.position.x, this.questColorIndicatorTr.position.y));
		this.myLine.points2.Add(new Vector2(this.tr.position.x, this.tr.position.y));
		this.myLine.Draw();
	}

	public void RemoveLine()
	{
		if (this.gc.consoleVersion)
		{
			return;
		}
		if (this.isBigQuest)
		{
			if (this.myLine != null && this.lineExists)
			{
				try
				{
					if (this.myLine.points2.Count != 0)
					{
						this.myLine.points2.Clear();
						this.myLine.Draw();
						this.lineExists = false;
					}
				}
				catch
				{
				}
			}
		}
		else if (this.questSlot != null && this.myLine != null && this.lineExists)
		{
			try
			{
				if (this.myLine.points2.Count != 0)
				{
					this.myLine.points2.Clear();
					this.myLine.Draw();
					this.lineExists = false;
				}
			}
			catch
			{
			}
		}
	}

	private void OnDestroy()
	{
		this.RemoveLine();
	}

	public void Update()
	{
		if (this.reallyStarted && (this.gc.mainGUI.questSheetScript.canvas.enabled || !this.minimapBig))
		{
			if (!this.simpleMarker)
			{
				float num = 1.5f;
				if (this.minimapBig)
				{
					num = 5f;
				}
				if (this.myImage != null && this.questMarker != null)
				{
					if (this.questMarker.colorInvis)
					{
						this.myImage.rectTransform.anchoredPosition = new Vector2(9000f, 9000f);
					}
					else if (this.gc.multiplayerMode && !this.gc.serverPlayer && this.questMarker.myObject == null && !this.controlledByServer)
					{
						this.myImage.rectTransform.anchoredPosition = new Vector2(this.questMarker.objectPos.x / 0.64f * num, this.questMarker.objectPos.y / 0.64f * num);
					}
					else
					{
						Vector2 vector = this.questMarker.transform.position;
						this.myImage.rectTransform.anchoredPosition = new Vector2(vector.x / 0.64f * num, vector.y / 0.64f * num);
					}
				}
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					if (this.gc.mainGUI2.interfaceAnimsPlaying > 0)
					{
						flag = true;
					}
					if (this.gc.fourPlayerMode)
					{
						if (this.gc.mainGUI3.interfaceAnimsPlaying > 0)
						{
							flag2 = true;
						}
						if (this.gc.mainGUI4.interfaceAnimsPlaying > 0)
						{
							flag3 = true;
						}
					}
				}
				if (this.minimapBig && this.questMarker.target && this.quest != null && this.gc.loadComplete && this.gc.mainGUI.interfaceAnimsPlaying == 0 && !flag && !flag2 && !flag3)
				{
					if (!this.lineExists)
					{
						this.SetupLine();
					}
					if (this.lineExists)
					{
						if (this.isBigQuest)
						{
							if (this.showingLine)
							{
								this.ModifyLine();
							}
							if (this.questSlotBig.questSheet.canvasGroup.alpha != 1f || this.questMarker.colorInvis)
							{
								if (this.showingLine)
								{
									this.RemoveLine();
									this.showingLine = false;
								}
							}
							else
							{
								this.showingLine = true;
							}
						}
						else
						{
							if (this.showingLine && this.questSlot.quest != null && this.questSlot.questBackground.enabled)
							{
								this.ModifyLine();
							}
							if (this.questSlot.questSheet.canvasGroup.alpha != 1f || this.questMarker.colorInvis)
							{
								if (this.showingLine)
								{
									this.RemoveLine();
									this.showingLine = false;
								}
							}
							else
							{
								this.showingLine = true;
							}
						}
					}
				}
				else if (this.gc.mainGUI.interfaceAnimsPlaying > 0)
				{
					this.RemoveLine();
				}
				else if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					if (this.gc.mainGUI2.interfaceAnimsPlaying > 0)
					{
						this.RemoveLine();
					}
					else if (this.gc.fourPlayerMode)
					{
						if (this.gc.mainGUI3.interfaceAnimsPlaying > 0)
						{
							this.RemoveLine();
						}
						else if (this.gc.mainGUI4.interfaceAnimsPlaying > 0)
						{
							this.RemoveLine();
						}
					}
				}
				if (this.minimapBig)
				{
					if (this.myText.text != string.Empty && this.gc.mainGUI.questSheetScript.showIconText && this.gc.mainGUI.questSheetScript.openedByPlayer != null)
					{
						if (this.gc.mainGUI.questSheetScript.openedByPlayer.controllerType != "Keyboard")
						{
							this.myTextGo.SetActive(true);
						}
						else
						{
							this.myTextGo.SetActive(false);
						}
					}
					else
					{
						this.myTextGo.SetActive(false);
					}
				}
			}
			if (this.minimapBig)
			{
				this.highlighted = false;
			}
		}
	}

	private void UNetVersion()
	{
	}

	public NetworkInstanceId NetworkquestMarkerID
	{
		get
		{
			return this.questMarkerID;
		}
		[param: In]
		set
		{
			base.SetSyncVar<NetworkInstanceId>(value, ref this.questMarkerID, 1U);
		}
	}

	public string NetworkmarkerName
	{
		get
		{
			return this.markerName;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.markerName, 2U);
		}
	}

	public bool NetworkminimapBig
	{
		get
		{
			return this.minimapBig;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.minimapBig, 4U);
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
			base.SetSyncVar<bool>(value, ref this.controlledByServer, 8U);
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
			writer.Write(this.questMarkerID);
			writer.Write(this.markerName);
			writer.Write(this.minimapBig);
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
			writer.Write(this.questMarkerID);
		}
		if ((base.syncVarDirtyBits & 2U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.markerName);
		}
		if ((base.syncVarDirtyBits & 4U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.minimapBig);
		}
		if ((base.syncVarDirtyBits & 8U) != 0U)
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
			this.questMarkerID = reader.ReadNetworkId();
			this.markerName = reader.ReadString();
			this.minimapBig = reader.ReadBoolean();
			this.controlledByServer = reader.ReadBoolean();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1) != 0)
		{
			this.questMarkerID = reader.ReadNetworkId();
		}
		if ((num & 2) != 0)
		{
			this.markerName = reader.ReadString();
		}
		if ((num & 4) != 0)
		{
			this.minimapBig = reader.ReadBoolean();
		}
		if ((num & 8) != 0)
		{
			this.controlledByServer = reader.ReadBoolean();
		}
	}
}
