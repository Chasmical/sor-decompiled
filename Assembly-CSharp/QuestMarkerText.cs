using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

[NetworkSettings(channel = 3, sendInterval = 0.1f)]
public class QuestMarkerText : NetworkBehaviour
{
	public GameController gc;

	public Text myText;

	public CanvasGroup canvasGroup;

	public Canvas canvas;

	public PlayfieldObject playfieldObject;

	public Transform tr;

	public GameObject go;

	public Quest quest;

	public QuestMarker questMarker;

	[SyncVar]
	private NetworkInstanceId questMarkerID;

	public bool reallyStarted;

	[SyncVar]
	public bool controlledByServer;

	[SyncVar]
	public string currentText;

	public string previousText;

	public bool isBigQuest;

	public string bigQuestType;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.tr = base.transform;
		this.go = base.gameObject;
		this.myText = this.tr.Find("QuestMarkerTextReal").GetComponent<Text>();
		this.canvasGroup = this.myText.GetComponent<CanvasGroup>();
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
			if (!this.gc.streamingWorld)
			{
				this.StartReal();
			}
		}
		yield break;
	}

	public void RevertAllVars()
	{
		this.canvas = null;
		this.playfieldObject = null;
		this.quest = null;
		this.questMarker = null;
		this.NetworkquestMarkerID = NetworkInstanceId.Invalid;
		this.reallyStarted = false;
		this.NetworkcontrolledByServer = false;
		this.NetworkcurrentText = "";
		this.previousText = "";
		this.isBigQuest = false;
		this.bigQuestType = "";
	}

	private IEnumerator ClientWaitToStart()
	{
		do
		{
			if (this.questMarker == null)
			{
				GameObject gameObject = ClientScene.FindLocalObject(this.questMarkerID);
				if (gameObject != null)
				{
					this.questMarker = gameObject.GetComponent<QuestMarker>();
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
		this.playfieldObject = this.questMarker.myObject;
		this.tr.SetParent(this.gc.worldSpaceGUI.questMarkerTextNest.transform);
		this.StartReal();
		yield break;
	}

	public void StartReal()
	{
		this.reallyStarted = true;
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.NetworkquestMarkerID = this.questMarker.GetComponent<NetworkIdentity>().netId;
		}
		if (this.gc.changeFont)
		{
			this.gc.SetFont(this.myText);
		}
		this.canvas = base.GetComponent<Canvas>();
		this.canvas.overrideSorting = true;
		this.canvas.sortingOrder = -1;
		if (this.questMarker.homeBaseMarkerType != "")
		{
			this.myText.text = this.gc.nameDB.GetName(this.questMarker.homeBaseMarkerType, "Interface");
			return;
		}
		string questType = this.quest.questType;
		if (questType != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(questType);
			if (num <= 1299621093U)
			{
				if (num <= 737074361U)
				{
					if (num <= 321077238U)
					{
						if (num != 24605961U)
						{
							if (num == 321077238U)
							{
								if (questType == "DestroyAndRetrieve")
								{
									if (this.quest.triggerPoint == 0)
									{
										this.SetText("DestroyAndRetrieveMarker");
									}
									else
									{
										this.SetText("RetrieveMarker");
									}
								}
							}
						}
						else if (questType == "PlantItem")
						{
							this.SetText("PlantItemMarker");
						}
					}
					else if (num != 637477804U)
					{
						if (num == 737074361U)
						{
							if (questType == "Kill")
							{
								this.SetText("KillMarker");
							}
						}
					}
					else if (questType == "Rescue")
					{
						if (this.questMarker.myObject == this.quest.questTarget1)
						{
							this.SetText("RescueMarker");
						}
						else
						{
							this.myText.text = "";
						}
					}
				}
				else if (num <= 748805737U)
				{
					if (num != 740927535U)
					{
						if (num == 748805737U)
						{
							if (questType == "Retrieve")
							{
								this.SetText("RetrieveMarker");
							}
						}
					}
					else if (questType == "UseAll")
					{
						this.SetText("UseAllMarker");
					}
				}
				else if (num != 778721476U)
				{
					if (num == 1299621093U)
					{
						if (questType == "Destroy")
						{
							this.SetText("DestroyMarker");
						}
					}
				}
				else if (questType == "DestroyAll")
				{
					this.SetText("DestroyMarker");
				}
			}
			else if (num <= 2624426747U)
			{
				if (num <= 1758578471U)
				{
					if (num != 1593263083U)
					{
						if (num == 1758578471U)
						{
							if (questType == "FindBombs")
							{
								this.SetText("FindBombsMarker");
							}
						}
					}
					else if (questType == "MayorQuest")
					{
						if (this.quest.triggerPoint == 0 || this.quest.triggerPoint == 1)
						{
							this.SetText("MayorQuestMarker");
						}
						else
						{
							this.SetText("PodiumQuestMarker");
						}
					}
				}
				else if (num != 1968442976U)
				{
					if (num == 2624426747U)
					{
						if (questType == "GiveStatusEffect")
						{
							this.SetText("GiveStatusEffectMarker");
						}
					}
				}
				else if (questType == "KillAll")
				{
					this.SetText("KillAllMarker");
				}
			}
			else if (num <= 3858897898U)
			{
				if (num != 3145842578U)
				{
					if (num == 3858897898U)
					{
						if (questType == "KillAndRetrieve")
						{
							if (this.quest.triggerPoint == 0)
							{
								this.SetText("KillAndRetrieveMarker");
							}
							else
							{
								this.SetText("KillAndRetrieveMarker");
							}
						}
					}
				}
				else if (questType == "FreeSlave")
				{
					this.SetText("FreeSlaveMarker");
				}
			}
			else if (num != 3859108611U)
			{
				if (num == 3907636557U)
				{
					if (questType == "PrisonBreak")
					{
						this.SetText("PrisonBreakMarker");
					}
				}
			}
			else if (questType == "UseObject")
			{
				this.SetText("UseObjectMarker");
			}
		}
		if (this.isBigQuest)
		{
			this.SetText("");
			questType = this.bigQuestType;
			if (questType != null)
			{
				questType == "Gangbanger";
			}
		}
	}

	public void SetText(string newText)
	{
		if (newText == "")
		{
			this.myText.text = "";
		}
		else
		{
			this.myText.text = this.gc.nameDB.GetName(newText, "Interface");
		}
		this.NetworkcurrentText = newText;
		this.previousText = newText;
	}

	private void LateUpdate()
	{
		if (this.playfieldObject == null && !this.gc.serverPlayer)
		{
			this.canvasGroup.alpha = 0f;
			return;
		}
		if (this.reallyStarted)
		{
			if (this.canvasGroup.alpha == 0f && !this.gc.serverPlayer)
			{
				this.canvasGroup.alpha = 1f;
			}
			if (this.isBigQuest)
			{
				this.canvasGroup.alpha = 1f;
			}
			else if (this.questMarker.homeBaseMarkerType != "" && this.questMarker.homeBaseMarkerType != null)
			{
				this.canvasGroup.alpha = 1f;
			}
			else if (this.quest != null && this.quest.questStatus == "NotAccepted")
			{
				this.canvasGroup.alpha = 0f;
			}
			this.tr.position = new Vector3(this.playfieldObject.objectSprite.tr.position.x, this.playfieldObject.tr.position.y + 1.2f + (this.playfieldObject.objectSprite.tr.localScale.x / 1.6f - 0.625f), -8f);
			if (this.gc.fourPlayerMode && this.gc.splitScreen)
			{
				this.tr.localScale = new Vector3(0.8f, 0.8f, 1f);
			}
			else
			{
				this.tr.localScale = new Vector3(1f, 1f, 1f);
			}
			if (!this.gc.serverPlayer && this.currentText != this.previousText)
			{
				this.SetText(this.currentText);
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

	public bool NetworkcontrolledByServer
	{
		get
		{
			return this.controlledByServer;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.controlledByServer, 2U);
		}
	}

	public string NetworkcurrentText
	{
		get
		{
			return this.currentText;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.currentText, 4U);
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
			writer.Write(this.controlledByServer);
			writer.Write(this.currentText);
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
			writer.Write(this.controlledByServer);
		}
		if ((base.syncVarDirtyBits & 4U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.currentText);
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
			this.controlledByServer = reader.ReadBoolean();
			this.currentText = reader.ReadString();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1) != 0)
		{
			this.questMarkerID = reader.ReadNetworkId();
		}
		if ((num & 2) != 0)
		{
			this.controlledByServer = reader.ReadBoolean();
		}
		if ((num & 4) != 0)
		{
			this.currentText = reader.ReadString();
		}
	}

	public override void PreStartClient()
	{
	}
}
