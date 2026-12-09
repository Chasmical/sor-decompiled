using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

[NetworkSettings(channel = 0, sendInterval = 0.1f)]
public class ObjectMultPlayfield : NetworkBehaviour
{
	public GameController gc;

	public GameResources gr;

	public PlayfieldObject playfieldObject;

	public ObjectReal objectReal;

	public Agent agent;

	public ObjectMult objectMult;

	public ObjectMultObject objectMultObject;

	public ObjectMultItem objectMultItem;

	public ObjectMultExtra objectMultExtra;

	public ObjectMultExtraVars objectMultExtraVars;

	public ObjectMultUnreliable objectMultUnreliable;

	public Item item;

	public ObjectMultAgent oma;

	public ObjectMultObject ora;

	public NetworkIdentity networkIdentity;

	public bool usingNetworkTransform;

	public bool usingNetworkTransformMod;

	public bool isAgent;

	public bool isObjectReal;

	public bool isItem;

	public float justGotKnockedBackTimer;

	public bool lerpingPosition;

	private int lerpingA;

	private int lerpingB;

	private bool deadSetPosOn;

	private List<int> stoppingLerp = new List<int>();

	private int currentLerp;

	private List<int> stoppingGiveClientControl = new List<int>();

	public bool clientHasControl;

	private Agent clientWithControl;

	public Coroutine giveClientControlCoroutine;

	public bool givingClientControl;

	public List<NetworkConnection> playersObserving = new List<NetworkConnection>();

	public bool isPlayer;

	public bool clearObservers;

	private static int kRpcRpcDestroy;

	private static int kRpcRpcDestroyAtPosition;

	private static int kRpcRpcDisappearWarZoneSpecial;

	private static int kCmdCmdDestroyKeyItem = -1832702801;

	private static int kRpcRpcDestroyKeyItem;

	private static int kCmdCmdDestroySlaveHelmetRemote;

	private static int kRpcRpcDestroySlaveHelmetRemote;

	private static int kCmdCmdPlayAudioPlayer;

	private static int kRpcRpcPlayAudioPlayer;

	private static int kRpcRpcPlayAudioObject;

	private static int kCmdCmdStopAudio;

	private static int kRpcRpcStopAudio;

	private static int kCmdCmdFadeAudio;

	private static int kRpcRpcFadeAudio;

	private static int kCmdCmdSpawnParticleEffect;

	private static int kRpcRpcSpawnParticleEffect;

	private static int kRpcRpcSpawnStateIndicator;

	private static int kRpcRpcStateIndicatorOff;

	private static int kCmdCmdSpawnStatusText;

	private static int kRpcRpcSpawnStatusText;

	private static int kCmdCmdSetMultPos;

	private static int kCmdCmdSetMultPosAndAngle;

	private static int kCmdCmdStopCombat;

	protected virtual void Awake()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.playfieldObject = base.GetComponent<PlayfieldObject>();
		this.objectReal = this.playfieldObject.playfieldObjectReal;
		this.agent = this.playfieldObject.playfieldObjectAgent;
		this.item = this.playfieldObject.playfieldObjectItem;
		if (this.agent != null)
		{
			this.isAgent = true;
		}
		else if (this.objectReal != null)
		{
			this.isObjectReal = true;
		}
		else if (this.item != null)
		{
			this.isItem = true;
		}
		this.objectMult = this.playfieldObject.objectMult;
		this.objectMultObject = this.playfieldObject.objectMultObject;
		this.objectMultItem = this.playfieldObject.objectMultItem;
		this.objectMultExtra = this.playfieldObject.objectMultExtra;
		this.objectMultExtraVars = base.GetComponent<ObjectMultExtraVars>();
		this.objectMultUnreliable = this.playfieldObject.objectMultUnreliable;
		this.oma = base.GetComponent<ObjectMultAgent>();
		this.ora = base.GetComponent<ObjectMultObject>();
		this.networkIdentity = base.GetComponent<NetworkIdentity>();
		if (this.oma != null)
		{
			this.oma.facialHairType = this.oma.convertFacialHairTypeToInt("None");
		}
		this.usingNetworkTransform = true;
		this.usingNetworkTransformMod = false;
		this.givingClientControl = false;
		this.giveClientControlCoroutine = null;
	}

	protected virtual void Start()
	{
		this.objectReal = this.playfieldObject.playfieldObjectReal;
		this.agent = this.playfieldObject.playfieldObjectAgent;
		this.item = this.playfieldObject.playfieldObjectItem;
		this.objectMult = this.playfieldObject.objectMult;
		this.objectMultObject = this.playfieldObject.objectMultObject;
		this.objectMultItem = this.playfieldObject.objectMultItem;
		this.objectMultExtra = this.playfieldObject.objectMultExtra;
		this.objectMultUnreliable = this.playfieldObject.objectMultUnreliable;
		this.usingNetworkTransform = true;
		this.usingNetworkTransformMod = false;
	}

	public void RevertAllVars()
	{
		this.justGotKnockedBackTimer = 0f;
		this.lerpingPosition = false;
		this.lerpingA = 0;
		this.lerpingB = 0;
		this.stoppingLerp.Clear();
		this.currentLerp = 0;
		this.stoppingGiveClientControl.Clear();
		this.clientHasControl = false;
		this.clientWithControl = null;
		this.deadSetPosOn = false;
		base.StopAllCoroutines();
		if (this.gc.multiplayerMode)
		{
			try
			{
				if (this.usingNetworkTransform)
				{
					base.GetComponent<NetworkTransform>().enabled = true;
				}
				else if (this.usingNetworkTransformMod)
				{
					base.GetComponent<NetworkTransformMod>().enabled = true;
				}
				if (this.playfieldObject.isAgent)
				{
					this.playfieldObject.playfieldObjectAgent.oma.networkTransformOff = false;
				}
			}
			catch
			{
			}
		}
	}

	public void TempDisableNetworkTransform(PlayfieldObject myObject)
	{
		if (this.gc.multiplayerMode && !this.gc.serverPlayer && !this.agent.combat.clientBattle)
		{
			float num = 0.3f;
			if (myObject.playfieldObjectType == "Agent")
			{
				Agent agent = (Agent)myObject;
				if (agent.localPlayer)
				{
					return;
				}
				if (agent.dead)
				{
					num = 0.3f;
				}
			}
			else if (myObject.playfieldObjectType == "Item")
			{
				num = 0.3f;
			}
			num += (float)this.gc.playerAgent.clientPing / 800f;
			myObject.objectMultPlayfield.justGotKnockedBackTimer = num;
			if (this.usingNetworkTransform)
			{
				myObject.GetComponent<NetworkTransform>().enabled = false;
			}
			else if (this.usingNetworkTransformMod)
			{
				myObject.GetComponent<NetworkTransformMod>().enabled = false;
			}
			myObject.objectMultPlayfield.StopLerpingPosition();
			myObject.objectMultPlayfield.lerpingPosition = false;
		}
	}

	private IEnumerator TempDisableNetworkTransform2(PlayfieldObject myObject)
	{
		yield return new WaitForSeconds(0.3f);
		myObject.objectMultPlayfield.lerpingPosition = true;
		myObject.objectMultPlayfield.lerpingA = 10;
		myObject.objectMultPlayfield.lerpingB = 0;
		do
		{
			myObject.objectMultPlayfield.lerpingA--;
			myObject.objectMultPlayfield.lerpingB++;
			yield return new WaitForSeconds(0.1f);
		}
		while (myObject.objectMultPlayfield.lerpingA > 0);
		myObject.objectMultPlayfield.lerpingPosition = false;
		if (this.usingNetworkTransform)
		{
			myObject.GetComponent<NetworkTransform>().enabled = true;
		}
		else if (this.usingNetworkTransformMod)
		{
			myObject.GetComponent<NetworkTransformMod>().enabled = true;
		}
		yield break;
	}

	public void StopLerpingPosition()
	{
		this.stoppingLerp.Add(this.currentLerp);
	}

	public IEnumerator StartLerpingPosition(bool shortTime)
	{
		bool flag = true;
		if (this.playfieldObject.isAgent)
		{
			if ((this.agent.oma.combatMeleeOpponentNum == this.gc.playerAgent.playerColor || this.agent.oma.combatMeleeOpponentNum == -1) && !shortTime && this.agent.mostRecentGoalCode == goalType.Battle && !this.agent.dead)
			{
				flag = false;
			}
			else if (!this.agent.dead)
			{
				this.lerpingPosition = true;
			}
		}
		if (flag)
		{
			this.lerpingA = 10;
			this.lerpingB = 0;
			int myLerp = 0;
			if (this.gc.loadComplete)
			{
				myLerp = global::UnityEngine.Random.Range(0, 10000);
			}
			this.currentLerp = myLerp;
			bool stopEarly = false;
			float myTime = 0.1f;
			if (shortTime)
			{
				myTime = 0.02f;
			}
			if (this.playfieldObject.isAgent && this.agent.dead)
			{
				base.StartCoroutine(this.DeadSetPos());
			}
			bool flag2 = false;
			if (this.agent != null && this.agent.mindControlAgent == this.gc.playerAgent)
			{
				flag2 = true;
			}
			if (!flag2)
			{
				do
				{
					if (!this.stoppingLerp.Contains(myLerp))
					{
						this.lerpingA--;
						this.lerpingB++;
						if (this.lerpingA > 0)
						{
							float num = 0f;
							yield return new WaitForSeconds(myTime + num);
						}
					}
					else
					{
						stopEarly = true;
						this.stoppingLerp.Remove(myLerp);
					}
				}
				while (this.lerpingA > 0 && !stopEarly);
			}
			this.deadSetPosOn = false;
			if (!stopEarly)
			{
				this.lerpingPosition = false;
				bool flag3 = true;
				if (this.agent != null && (this.agent.combat.clientBattle || this.agent.mindControlAgent == this.gc.playerAgent) && !this.agent.dead)
				{
					flag3 = false;
				}
				if (flag3)
				{
					if (this.isAgent && this.agent.testingNewClientLerps)
					{
						while (this.agent.dead && this.agent.deadTime < 2f)
						{
							yield return null;
						}
					}
					if (this.usingNetworkTransform)
					{
						base.GetComponent<NetworkTransform>().enabled = true;
					}
					else if (this.usingNetworkTransformMod)
					{
						base.GetComponent<NetworkTransformMod>().enabled = true;
					}
				}
			}
		}
		yield break;
	}

	private IEnumerator DeadSetPos()
	{
		this.deadSetPosOn = true;
		float timeToUpdate = 0f;
		float timeTotal = 0f;
		while (this.deadSetPosOn)
		{
			timeToUpdate += Time.deltaTime;
			timeTotal += Time.deltaTime;
			if (timeToUpdate >= 0.1f)
			{
				timeToUpdate = 0f;
				if (!this.gc.serverPlayer)
				{
					if (this.agent.isPlayer != 0 && !this.agent.localPlayer)
					{
						this.deadSetPosOn = false;
						base.StopCoroutine("StartLerpingPosition");
						string text = "DeadSetPos Error: ";
						Agent agent = this.agent;
						Debug.LogError(text + ((agent != null) ? agent.ToString() : null));
					}
					else
					{
						this.gc.playerAgent.objectMultPlayfield.CallCmdSetMultPos(this.agent.objectNetID, this.agent.tr.position);
					}
				}
			}
			yield return null;
		}
		yield break;
	}

	public void StopGiveClientControl(bool givingControl)
	{
		string[] array = new string[6];
		array[0] = "StopGiveClientControl: ";
		int num = 1;
		Agent agent = this.agent;
		array[num] = ((agent != null) ? agent.ToString() : null);
		array[2] = " - ";
		int num2 = 3;
		Agent opponent = this.agent.opponent;
		array[num2] = ((opponent != null) ? opponent.ToString() : null);
		array[4] = " - ";
		array[5] = Time.timeSinceLevelLoad.ToString();
		Debug.Log(string.Concat(array));
		this.clientHasControl = false;
		this.stoppingGiveClientControl.Add(this.currentLerp);
		if (!givingControl && this.giveClientControlCoroutine != null)
		{
			base.StopCoroutine(this.giveClientControlCoroutine);
			this.giveClientControlCoroutine = null;
		}
	}

	public IEnumerator GiveClientControl(Agent myClient)
	{
		this.givingClientControl = true;
		this.StopGiveClientControl(true);
		string[] array = new string[8];
		array[0] = "GiveClientControl: ";
		int num = 1;
		Agent agent = this.agent;
		array[num] = ((agent != null) ? agent.ToString() : null);
		array[2] = " - ";
		array[3] = ((myClient != null) ? myClient.ToString() : null);
		array[4] = " - ";
		int num2 = 5;
		Agent opponent = this.agent.opponent;
		array[num2] = ((opponent != null) ? opponent.ToString() : null);
		array[6] = " - ";
		array[7] = Time.timeSinceLevelLoad.ToString();
		Debug.Log(string.Concat(array));
		while (Vector2.Distance(this.agent.oma.multPos, this.agent.tr.position) > 8f)
		{
			yield return null;
		}
		this.givingClientControl = false;
		this.giveClientControlCoroutine = null;
		this.clientHasControl = true;
		this.clientWithControl = myClient;
		this.lerpingA = 10;
		this.lerpingB = 0;
		int myLerp = 0;
		if (this.gc.loadComplete)
		{
			myLerp = global::UnityEngine.Random.Range(0, 10000);
		}
		this.currentLerp = myLerp;
		bool stopEarly = false;
		do
		{
			if (!this.stoppingGiveClientControl.Contains(myLerp))
			{
				this.lerpingA--;
				this.lerpingB++;
				if (this.lerpingA > 0)
				{
					float num3 = 0f;
					yield return new WaitForSeconds(0.1f + num3);
				}
			}
			else
			{
				stopEarly = true;
				this.stoppingGiveClientControl.Remove(myLerp);
			}
		}
		while (this.lerpingA > 0 && !stopEarly);
		yield break;
	}

	[ClientRpc]
	public void RpcDestroy(bool destroyingDisappear)
	{
		if (!this.gc.serverPlayer)
		{
			string text = "Destroying: ";
			PlayfieldObject playfieldObject = this.playfieldObject;
			Debug.Log(text + ((playfieldObject != null) ? playfieldObject.ToString() : null));
			if (this.playfieldObject.isObjectReal && destroyingDisappear)
			{
				this.playfieldObject.playfieldObjectReal.destroyingDisappear = true;
			}
			this.playfieldObject.DestroyMe();
		}
	}

	[ClientRpc]
	public void RpcDestroyAtPosition(Vector3 myPos, bool destroyingDisappear)
	{
		if (!this.gc.serverPlayer)
		{
			this.playfieldObject.tr.position = myPos;
			if (this.playfieldObject.isObjectReal && destroyingDisappear)
			{
				this.playfieldObject.playfieldObjectReal.destroyingDisappear = true;
			}
			this.playfieldObject.DestroyMe();
		}
	}

	[ClientRpc]
	public void RpcDisappearWarZoneSpecial()
	{
		if (!this.gc.serverPlayer)
		{
			base.gameObject.SetActive(false);
		}
	}

	public void DestroyKeyItem(PlayfieldObject myPlayfieldObject, string myItemType)
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				Debug.Log("RpcDestroyKeyItem (Origin) " + myItemType + " - " + ((myPlayfieldObject != null) ? myPlayfieldObject.ToString() : null));
				this.CallRpcDestroyKeyItem(myPlayfieldObject.objectNetID, myItemType);
				return;
			}
			Debug.Log("CmdDestroyKeyItem (Origin) " + myItemType + " - " + ((myPlayfieldObject != null) ? myPlayfieldObject.ToString() : null));
			this.CallCmdDestroyKeyItem(myPlayfieldObject.objectNetID, myItemType);
		}
	}

	[Command]
	public void CmdDestroyKeyItem(NetworkInstanceId myPlayfieldObjectID, string myItemType)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(myPlayfieldObjectID);
		if (gameObject != null)
		{
			PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
			string text = "CmdDestroyKeyItem ";
			string text2 = " - ";
			PlayfieldObject playfieldObject = component;
			Debug.Log(text + myItemType + text2 + ((playfieldObject != null) ? playfieldObject.ToString() : null));
			component.DestroyKeyItem(myItemType, false);
		}
	}

	[ClientRpc]
	public void RpcDestroyKeyItem(NetworkInstanceId myPlayfieldObjectID, string myItemType)
	{
		if (!this.gc.serverPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(myPlayfieldObjectID);
			if (gameObject != null)
			{
				PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
				string text = "RpcDestroyKeyItem ";
				string text2 = " - ";
				PlayfieldObject playfieldObject = component;
				Debug.Log(text + myItemType + text2 + ((playfieldObject != null) ? playfieldObject.ToString() : null));
				component.DestroyKeyItem(myItemType, false);
			}
		}
	}

	public void DestroySlaveHelmetRemote(PlayfieldObject myPlayfieldObject, int helmetItemCode)
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				Debug.Log("RpcDestroySlaveHelmetRemote (Origin) " + helmetItemCode.ToString() + " - " + ((myPlayfieldObject != null) ? myPlayfieldObject.ToString() : null));
				this.CallRpcDestroySlaveHelmetRemote(myPlayfieldObject.objectNetID, helmetItemCode);
				return;
			}
			Debug.Log("CmdDestroySlaveHelmetRemote (Origin) " + helmetItemCode.ToString() + " - " + ((myPlayfieldObject != null) ? myPlayfieldObject.ToString() : null));
			this.CallCmdDestroySlaveHelmetRemote(myPlayfieldObject.objectNetID, helmetItemCode);
		}
	}

	[Command]
	public void CmdDestroySlaveHelmetRemote(NetworkInstanceId myPlayfieldObjectID, int helmetItemCode)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(myPlayfieldObjectID);
		if (gameObject != null)
		{
			PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
			string text = "CmdDestroySlaveHelmetRemote ";
			string text2 = helmetItemCode.ToString();
			string text3 = " - ";
			PlayfieldObject playfieldObject = component;
			Debug.Log(text + text2 + text3 + ((playfieldObject != null) ? playfieldObject.ToString() : null));
			component.DestroySlaveHelmetRemote(helmetItemCode, false);
		}
	}

	[ClientRpc]
	public void RpcDestroySlaveHelmetRemote(NetworkInstanceId myPlayfieldObjectID, int helmetItemCode)
	{
		if (!this.gc.serverPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(myPlayfieldObjectID);
			if (gameObject != null)
			{
				PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
				string text = "RpcDestroySlaveHelmetRemote ";
				string text2 = helmetItemCode.ToString();
				string text3 = " - ";
				PlayfieldObject playfieldObject = component;
				Debug.Log(text + text2 + text3 + ((playfieldObject != null) ? playfieldObject.ToString() : null));
				component.DestroySlaveHelmetRemote(helmetItemCode, false);
			}
		}
	}

	[Command]
	public void CmdPlayAudioPlayer(int clipNum, NetworkInstanceId cameFromClient)
	{
		this.gc.audioHandler.Play(this.agent, this.gc.audioHandler.FindClipName(clipNum), cameFromClient);
	}

	[ClientRpc]
	public void RpcPlayAudioPlayer(int clipNum, NetworkInstanceId cameFromClient)
	{
		Agent agent = null;
		if (cameFromClient != NetworkInstanceId.Invalid)
		{
			GameObject gameObject = ClientScene.FindLocalObject(cameFromClient);
			if (gameObject != null)
			{
				agent = gameObject.GetComponent<Agent>();
			}
		}
		bool flag = false;
		if (agent != null && agent.localPlayer)
		{
			flag = true;
		}
		if (!this.gc.serverPlayer && !flag)
		{
			this.gc.audioHandler.Play(this.agent, this.gc.audioHandler.FindClipName(clipNum), NetworkInstanceId.Invalid, true);
		}
	}

	[ClientRpc]
	public void RpcPlayAudioObject(NetworkInstanceId playfieldObjectID, int clipNum, NetworkInstanceId cameFromClient)
	{
		Agent agent = null;
		if (cameFromClient != NetworkInstanceId.Invalid)
		{
			GameObject gameObject = ClientScene.FindLocalObject(cameFromClient);
			if (gameObject != null)
			{
				agent = gameObject.GetComponent<Agent>();
			}
		}
		bool flag = false;
		if (agent != null && agent.localPlayer)
		{
			flag = true;
		}
		if (!this.gc.serverPlayer && !flag)
		{
			GameObject gameObject2 = ClientScene.FindLocalObject(playfieldObjectID);
			if (gameObject2 != null)
			{
				PlayfieldObject component = gameObject2.GetComponent<PlayfieldObject>();
				if (!component.dontPlayMultAudio)
				{
					this.gc.audioHandler.Play(component, this.gc.audioHandler.FindClipName(clipNum), NetworkInstanceId.Invalid, true);
				}
			}
		}
	}

	[Command]
	public void CmdStopAudio(NetworkInstanceId playfieldObjectID, int clipNum)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(playfieldObjectID);
		if (gameObject != null)
		{
			PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
			this.gc.audioHandler.StopOnClients(component, this.gc.audioHandler.FindClipName(clipNum));
		}
	}

	[ClientRpc]
	public void RpcStopAudio(NetworkInstanceId playfieldObjectID, int clipNum)
	{
		if (!this.gc.serverPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(playfieldObjectID);
			if (gameObject != null)
			{
				PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
				this.gc.audioHandler.Stop(component, this.gc.audioHandler.FindClipName(clipNum));
			}
		}
	}

	[Command]
	public void CmdFadeAudio(NetworkInstanceId playfieldObjectID, int clipNum)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(playfieldObjectID);
		if (gameObject != null)
		{
			PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
			this.gc.audioHandler.FadeOnClients(component, this.gc.audioHandler.FindClipName(clipNum));
		}
	}

	[ClientRpc]
	public void RpcFadeAudio(NetworkInstanceId playfieldObjectID, int clipNum)
	{
		if (!this.gc.serverPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(playfieldObjectID);
			if (gameObject != null)
			{
				PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
				this.gc.audioHandler.Fade(component, this.gc.audioHandler.FindClipName(clipNum));
			}
		}
	}

	public void SpawnParticleEffect(string effectType, Vector2 particlePosition, float myAngle, bool doParent, PlayfieldObject myObject)
	{
		if (this.gc.multiplayerMode)
		{
			byte b = 0;
			if (effectType != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(effectType);
				if (num <= 1985464176U)
				{
					if (num <= 96576166U)
					{
						if (num != 43094083U)
						{
							if (num == 96576166U)
							{
								if (effectType == "Smoke")
								{
									b = 2;
								}
							}
						}
						else if (effectType == "NoAnim")
						{
							b = 1;
						}
					}
					else if (num != 1808458280U)
					{
						if (num == 1985464176U)
						{
							if (effectType == "BloodHitYellow")
							{
								b = 7;
							}
						}
					}
					else if (effectType == "Hack")
					{
						b = 3;
					}
				}
				else if (num <= 2932357720U)
				{
					if (num != 2247580618U)
					{
						if (num == 2932357720U)
						{
							if (effectType == "BloodHit")
							{
								b = 6;
							}
						}
					}
					else if (effectType == "SmokePuffs")
					{
						b = 8;
					}
				}
				else if (num != 3331497272U)
				{
					if (num == 3395415790U)
					{
						if (effectType == "Hack2")
						{
							b = 4;
						}
					}
				}
				else if (effectType == "Spawn")
				{
					b = 5;
				}
			}
			if (this.gc.serverPlayer)
			{
				NetworkInstanceId networkInstanceId = NetworkInstanceId.Invalid;
				if (myObject != null)
				{
					networkInstanceId = myObject.objectNetID;
				}
				this.CallRpcSpawnParticleEffect(b, particlePosition, (int)myAngle, doParent, networkInstanceId);
				return;
			}
			this.CallCmdSpawnParticleEffect(b, particlePosition, (int)myAngle, doParent);
		}
	}

	public string GetParticleEffect(byte effectTypeByte)
	{
		string text = "";
		switch (effectTypeByte)
		{
		case 1:
			text = "NoAnim";
			break;
		case 2:
			text = "Smoke";
			break;
		case 3:
			text = "Hack";
			break;
		case 4:
			text = "Hack2";
			break;
		case 5:
			text = "Spawn";
			break;
		case 6:
			text = "BloodHit";
			break;
		case 7:
			text = "BloodHitYellow";
			break;
		case 8:
			text = "SmokePuffs";
			break;
		}
		return text;
	}

	[Command]
	public void CmdSpawnParticleEffect(byte effectTypeByte, Vector2 particlePosition, int myAngle, bool doParent)
	{
		string particleEffect = this.GetParticleEffect(effectTypeByte);
		if (particleEffect != "")
		{
			if (doParent)
			{
				particlePosition = this.agent.tr.position;
			}
			this.agent.SpawnParticleEffect(particleEffect, particlePosition, (float)myAngle, doParent);
		}
	}

	[ClientRpc]
	public void RpcSpawnParticleEffect(byte effectTypeByte, Vector2 particlePosition, int myAngle, bool doParent, NetworkInstanceId cameFromClient)
	{
		bool flag = false;
		if (this.agent != null && this.agent.localPlayer)
		{
			flag = true;
		}
		if (!this.gc.serverPlayer && !flag)
		{
			string particleEffect = this.GetParticleEffect(effectTypeByte);
			Vector2 vector = particlePosition;
			if (cameFromClient != NetworkInstanceId.Invalid && particlePosition == Vector2.zero)
			{
				GameObject gameObject = ClientScene.FindLocalObject(cameFromClient);
				if (gameObject != null)
				{
					vector = gameObject.transform.position;
				}
			}
			if (this.objectReal != null && particleEffect != "")
			{
				this.objectReal.SpawnParticleEffect(particleEffect, vector);
				return;
			}
			if (this.agent != null && particleEffect != "")
			{
				if (doParent)
				{
					vector = this.agent.tr.position;
				}
				this.agent.SpawnParticleEffect(particleEffect, vector, (float)myAngle, doParent);
			}
		}
	}

	public void SpawnStateIndicator(string indicatorType)
	{
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			byte b = 0;
			if (indicatorType != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(indicatorType);
				if (num <= 2054821890U)
				{
					if (num <= 799419560U)
					{
						if (num != 43094083U)
						{
							if (num != 240024604U)
							{
								if (num == 799419560U)
								{
									if (indicatorType == "Sleep")
									{
										b = 9;
									}
								}
							}
							else if (indicatorType == "Electrocuted")
							{
								b = 15;
							}
						}
						else if (indicatorType == "NoAnim")
						{
							b = 1;
						}
					}
					else if (num <= 1694210425U)
					{
						if (num != 1611542561U)
						{
							if (num == 1694210425U)
							{
								if (indicatorType == "WerewolfAwareness")
								{
									b = 14;
								}
							}
						}
						else if (indicatorType == "Flee")
						{
							b = 3;
						}
					}
					else if (num != 2051501906U)
					{
						if (num == 2054821890U)
						{
							if (indicatorType == "DizzyStars")
							{
								b = 10;
							}
						}
					}
					else if (indicatorType == "DizzyBStarsHigh")
					{
						b = 13;
					}
				}
				else if (num <= 3326517961U)
				{
					if (num <= 2625765247U)
					{
						if (num != 2215021944U)
						{
							if (num == 2625765247U)
							{
								if (indicatorType == "SearchStatic")
								{
									b = 8;
								}
							}
						}
						else if (indicatorType == "HighVolumeRepeating")
						{
							b = 6;
						}
					}
					else if (num != 2989652141U)
					{
						if (num == 3326517961U)
						{
							if (indicatorType == "Search")
							{
								b = 7;
							}
						}
					}
					else if (indicatorType == "StartBattle")
					{
						b = 2;
					}
				}
				else if (num <= 3554834743U)
				{
					if (num != 3492573993U)
					{
						if (num == 3554834743U)
						{
							if (indicatorType == "HighVolume")
							{
								b = 5;
							}
						}
					}
					else if (indicatorType == "MusicNotes")
					{
						b = 4;
					}
				}
				else if (num != 3796119898U)
				{
					if (num == 4037205450U)
					{
						if (indicatorType == "DizzyBStars")
						{
							b = 12;
						}
					}
				}
				else if (indicatorType == "DizzyStarsHigh")
				{
					b = 11;
				}
			}
			this.CallRpcSpawnStateIndicator(b);
		}
	}

	[ClientRpc]
	public void RpcSpawnStateIndicator(byte indicatorTypeByte)
	{
		if (!this.gc.loadComplete)
		{
			return;
		}
		bool flag = false;
		if (this.agent != null && this.agent.localPlayer)
		{
			flag = true;
		}
		if (!this.gc.serverPlayer && !flag)
		{
			string text = "";
			switch (indicatorTypeByte)
			{
			case 1:
				text = "NoAnim";
				break;
			case 2:
				text = "StartBattle";
				break;
			case 3:
				text = "Flee";
				break;
			case 4:
				text = "MusicNotes";
				break;
			case 5:
				text = "HighVolume";
				break;
			case 6:
				text = "HighVolumeRepeating";
				break;
			case 7:
				text = "Search";
				break;
			case 8:
				text = "SearchStatic";
				break;
			case 9:
				text = "Sleep";
				break;
			case 10:
				text = "DizzyStars";
				break;
			case 11:
				text = "DizzyStarsHigh";
				break;
			case 12:
				text = "DizzyBStars";
				break;
			case 13:
				text = "DizzyBStarsHigh";
				break;
			case 14:
				text = "WerewolfAwareness";
				break;
			case 15:
				text = "Electrocuted";
				break;
			}
			this.gc.spawnerMain.SpawnStateIndicator(this.playfieldObject, text);
		}
	}

	public void StateIndicatorOff()
	{
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.CallRpcStateIndicatorOff();
		}
	}

	[ClientRpc]
	public void RpcStateIndicatorOff()
	{
		bool flag = false;
		if (this.agent != null && this.agent.localPlayer)
		{
			flag = true;
		}
		if (!this.gc.serverPlayer && !flag && this.playfieldObject.stateIndicator != null)
		{
			this.playfieldObject.stateIndicator.StateIndicatorOff();
		}
	}

	public void SpawnStatusText(string textType, string myText, string textDB, NetworkInstanceId cameFromClient, string extraText1, string extraText2)
	{
		if (!this.gc.serverPlayer)
		{
			this.CallCmdSpawnStatusText(textType, myText, textDB, cameFromClient, extraText1, extraText2);
		}
	}

	[Command]
	public void CmdSpawnStatusText(string textType, string myText, string textDB, NetworkInstanceId cameFromClient, string extraText1, string extraText2)
	{
		this.gc.spawnerMain.SpawnStatusText(this.playfieldObject, textType, myText, textDB, cameFromClient, extraText1, extraText2);
	}

	[ClientRpc]
	public void RpcSpawnStatusText(string textType, string myText, string textDB, NetworkInstanceId cameFromClient, string extraText1, string extraText2)
	{
		Agent agent = null;
		if (cameFromClient != NetworkInstanceId.Invalid)
		{
			GameObject gameObject = ClientScene.FindLocalObject(cameFromClient);
			if (gameObject != null)
			{
				agent = gameObject.GetComponent<Agent>();
			}
		}
		bool flag = false;
		if (agent != null && (agent.localPlayer || agent.mindControlAgent == this.gc.playerAgent || (this.agent.mindControlAgent == this.gc.playerAgent && (textType == "NPCHealthDown" || textType == "NPCHealthDownCrit"))))
		{
			flag = true;
		}
		if (!this.gc.serverPlayer && !flag)
		{
			this.gc.spawnerMain.SpawnStatusText(this.playfieldObject, textType, myText, textDB, extraText1, extraText2);
		}
	}

	[Command]
	public void CmdSetMultPos(NetworkInstanceId myAgentID, Vector2 agentPos)
	{
		GameObject gameObject = ClientScene.FindLocalObject(myAgentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			if (component.isPlayer == 0 || !component.localPlayer)
			{
				if (component.testingNewClientLerps)
				{
					if (!component.dead)
					{
						component.oma.NetworkmultPos = agentPos;
						return;
					}
				}
				else
				{
					component.oma.NetworkmultPos = agentPos;
				}
			}
		}
	}

	[Command]
	public void CmdSetMultPosAndAngle(NetworkInstanceId myAgentID, Vector2 agentPos, float rot)
	{
		GameObject gameObject = ClientScene.FindLocalObject(myAgentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			if (component.testingNewClientLerps)
			{
				if (!component.dead)
				{
					component.oma.NetworkmultPos = agentPos;
					component.tr.rotation = Quaternion.Euler(0f, 0f, rot);
					return;
				}
			}
			else
			{
				component.oma.NetworkmultPos = agentPos;
				component.tr.rotation = Quaternion.Euler(0f, 0f, rot);
			}
		}
	}

	[Command]
	public void CmdStopCombat(NetworkInstanceId myAgentID)
	{
		GameObject gameObject = ClientScene.FindLocalObject(myAgentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			if (component.mostRecentGoal == "Battle")
			{
				component.combat.clientSaysStop = true;
			}
		}
	}

	public void UpdateObjectMultPlayfield()
	{
		if (this.gc.multiplayerMode && (this.agent != null || this.item != null))
		{
			if (this.gc.serverPlayer && (this.usingNetworkTransform || this.usingNetworkTransformMod))
			{
				bool flag = false;
				if (this.agent != null)
				{
					if (this.agent.opponent != null && (this.agent.opponent.isPlayer != 0 || (this.agent.opponent.mindControlAgent != null && this.agent.opponent.mindControlAgent != this.gc.playerAgent) || (this.agent.mindControlAgent != null && this.agent.mindControlAgent != this.gc.playerAgent)) && !this.agent.localPlayer)
					{
						flag = true;
					}
					if (this.agent.recentlyKnockedBack > 0f && this.agent.isPlayer == 0)
					{
						flag = true;
					}
					if (this.clientHasControl)
					{
						flag = false;
					}
				}
				if (this.item != null && this.item.recentlyKnockedBack > 0f)
				{
					flag = true;
				}
				if (flag)
				{
					Vector2 zero = Vector2.zero;
					if (this.agent != null)
					{
						this.oma.NetworkmultPos = this.playfieldObject.tr.position;
					}
					else if (this.item != null)
					{
						this.objectMultItem.NetworkmultPos = this.playfieldObject.tr.position;
					}
				}
				if (this.clientHasControl)
				{
					Vector2 vector = Vector3.zero;
					for (int i = 0; i < this.lerpingA; i++)
					{
						vector += new Vector2(this.playfieldObject.tr.position.x, this.playfieldObject.tr.position.y);
					}
					Vector2 vector2 = Vector2.zero;
					vector2 = this.oma.multPos;
					for (int j = 0; j < this.lerpingB; j++)
					{
						vector += vector2;
					}
					vector /= 10f;
					float num = 0.3f;
					if (this.lerpingA <= 0)
					{
						num = 0.1f;
					}
					if (this.playfieldObject.isAgent && this.agent.dead)
					{
						num = 0.1f;
					}
					if (this.agent.oma.mindControlled)
					{
						this.agent.previousPositionMindControlled = this.playfieldObject.tr.position;
					}
					if (!this.isAgent)
					{
						this.playfieldObject.tr.position = Vector3.Lerp(this.playfieldObject.tr.position, new Vector3(vector.x, vector.y, this.playfieldObject.tr.position.z), num);
						return;
					}
					if (!this.agent.testingNewClientLerps)
					{
						this.playfieldObject.tr.position = Vector3.Lerp(this.playfieldObject.tr.position, new Vector3(vector.x, vector.y, this.playfieldObject.tr.position.z), num);
						return;
					}
					if (!this.agent.dead)
					{
						this.playfieldObject.tr.position = Vector3.Lerp(this.playfieldObject.tr.position, new Vector3(vector.x, vector.y, this.playfieldObject.tr.position.z), num);
						return;
					}
				}
			}
			else
			{
				if (this.justGotKnockedBackTimer > 0f)
				{
					this.justGotKnockedBackTimer -= Time.deltaTime;
					if (this.justGotKnockedBackTimer <= 0f && base.gameObject.activeSelf)
					{
						base.StartCoroutine(this.StartLerpingPosition(false));
					}
				}
				if (this.lerpingPosition)
				{
					Vector2 vector3 = Vector3.zero;
					for (int k = 0; k < this.lerpingA; k++)
					{
						vector3 += new Vector2(this.playfieldObject.tr.position.x, this.playfieldObject.tr.position.y);
					}
					Vector2 vector4 = Vector2.zero;
					if (this.agent != null)
					{
						vector4 = this.oma.multPos;
					}
					else if (this.item != null)
					{
						vector4 = this.objectMultItem.multPos;
					}
					if (Vector2.Distance(vector4, this.playfieldObject.tr.position) > 8f)
					{
						vector4 = this.playfieldObject.tr.position;
						bool flag2 = true;
						if (this.agent != null && this.agent.combat.clientBattle)
						{
							flag2 = false;
						}
						if (flag2)
						{
							if (this.usingNetworkTransform)
							{
								base.GetComponent<NetworkTransform>().enabled = true;
							}
							else if (this.usingNetworkTransformMod)
							{
								base.GetComponent<NetworkTransformMod>().enabled = true;
							}
						}
						base.StopCoroutine("StartLerpingPosition");
						this.lerpingPosition = false;
						return;
					}
					for (int l = 0; l < this.lerpingB; l++)
					{
						vector3 += vector4;
					}
					vector3 /= 10f;
					if (this.isAgent)
					{
						if (!this.agent.testingNewClientLerps)
						{
							this.playfieldObject.tr.position = Vector3.Lerp(this.playfieldObject.tr.position, new Vector3(vector3.x, vector3.y, this.playfieldObject.tr.position.z), 0.3f);
							return;
						}
						if (!this.agent.dead)
						{
							this.playfieldObject.tr.position = Vector3.Lerp(this.playfieldObject.tr.position, new Vector3(vector3.x, vector3.y, this.playfieldObject.tr.position.z), 0.3f);
							return;
						}
					}
					else
					{
						this.playfieldObject.tr.position = Vector3.Lerp(this.playfieldObject.tr.position, new Vector3(vector3.x, vector3.y, this.playfieldObject.tr.position.z), 0.3f);
					}
				}
			}
		}
	}

	public bool DoRebuildObservers(HashSet<NetworkConnection> observers, bool initial)
	{
		observers.Clear();
		if (!this.clearObservers)
		{
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				observers.Add(this.gc.playerAgentList[i].GetComponent<ObjectMultPlayfield>().connectionToClient);
			}
		}
		return true;
	}

	public bool DoCheckObserver(NetworkConnection newObserver)
	{
		if (base.name.Contains("Playerr"))
		{
			this.isPlayer = true;
			return true;
		}
		return false;
	}

	private void UNetVersion()
	{
	}

	protected static void InvokeCmdCmdDestroyKeyItem(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdDestroyKeyItem called on client.");
			return;
		}
		((ObjectMultPlayfield)obj).CmdDestroyKeyItem(reader.ReadNetworkId(), reader.ReadString());
	}

	protected static void InvokeCmdCmdDestroySlaveHelmetRemote(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdDestroySlaveHelmetRemote called on client.");
			return;
		}
		((ObjectMultPlayfield)obj).CmdDestroySlaveHelmetRemote(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdPlayAudioPlayer(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdPlayAudioPlayer called on client.");
			return;
		}
		((ObjectMultPlayfield)obj).CmdPlayAudioPlayer((int)reader.ReadPackedUInt32(), reader.ReadNetworkId());
	}

	protected static void InvokeCmdCmdStopAudio(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdStopAudio called on client.");
			return;
		}
		((ObjectMultPlayfield)obj).CmdStopAudio(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdFadeAudio(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdFadeAudio called on client.");
			return;
		}
		((ObjectMultPlayfield)obj).CmdFadeAudio(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdSpawnParticleEffect(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSpawnParticleEffect called on client.");
			return;
		}
		((ObjectMultPlayfield)obj).CmdSpawnParticleEffect((byte)reader.ReadPackedUInt32(), reader.ReadVector2(), (int)reader.ReadPackedUInt32(), reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdSpawnStatusText(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSpawnStatusText called on client.");
			return;
		}
		((ObjectMultPlayfield)obj).CmdSpawnStatusText(reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadNetworkId(), reader.ReadString(), reader.ReadString());
	}

	protected static void InvokeCmdCmdSetMultPos(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSetMultPos called on client.");
			return;
		}
		((ObjectMultPlayfield)obj).CmdSetMultPos(reader.ReadNetworkId(), reader.ReadVector2());
	}

	protected static void InvokeCmdCmdSetMultPosAndAngle(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSetMultPosAndAngle called on client.");
			return;
		}
		((ObjectMultPlayfield)obj).CmdSetMultPosAndAngle(reader.ReadNetworkId(), reader.ReadVector2(), reader.ReadSingle());
	}

	protected static void InvokeCmdCmdStopCombat(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdStopCombat called on client.");
			return;
		}
		((ObjectMultPlayfield)obj).CmdStopCombat(reader.ReadNetworkId());
	}

	public void CallCmdDestroyKeyItem(NetworkInstanceId myPlayfieldObjectID, string myItemType)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdDestroyKeyItem called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdDestroyKeyItem(myPlayfieldObjectID, myItemType);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMultPlayfield.kCmdCmdDestroyKeyItem);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myPlayfieldObjectID);
		networkWriter.Write(myItemType);
		base.SendCommandInternal(networkWriter, 0, "CmdDestroyKeyItem");
	}

	public void CallCmdDestroySlaveHelmetRemote(NetworkInstanceId myPlayfieldObjectID, int helmetItemCode)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdDestroySlaveHelmetRemote called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdDestroySlaveHelmetRemote(myPlayfieldObjectID, helmetItemCode);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMultPlayfield.kCmdCmdDestroySlaveHelmetRemote);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myPlayfieldObjectID);
		networkWriter.WritePackedUInt32((uint)helmetItemCode);
		base.SendCommandInternal(networkWriter, 0, "CmdDestroySlaveHelmetRemote");
	}

	public void CallCmdPlayAudioPlayer(int clipNum, NetworkInstanceId cameFromClient)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdPlayAudioPlayer called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdPlayAudioPlayer(clipNum, cameFromClient);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMultPlayfield.kCmdCmdPlayAudioPlayer);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)clipNum);
		networkWriter.Write(cameFromClient);
		base.SendCommandInternal(networkWriter, 0, "CmdPlayAudioPlayer");
	}

	public void CallCmdStopAudio(NetworkInstanceId playfieldObjectID, int clipNum)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdStopAudio called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdStopAudio(playfieldObjectID, clipNum);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMultPlayfield.kCmdCmdStopAudio);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(playfieldObjectID);
		networkWriter.WritePackedUInt32((uint)clipNum);
		base.SendCommandInternal(networkWriter, 0, "CmdStopAudio");
	}

	public void CallCmdFadeAudio(NetworkInstanceId playfieldObjectID, int clipNum)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdFadeAudio called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdFadeAudio(playfieldObjectID, clipNum);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMultPlayfield.kCmdCmdFadeAudio);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(playfieldObjectID);
		networkWriter.WritePackedUInt32((uint)clipNum);
		base.SendCommandInternal(networkWriter, 0, "CmdFadeAudio");
	}

	public void CallCmdSpawnParticleEffect(byte effectTypeByte, Vector2 particlePosition, int myAngle, bool doParent)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSpawnParticleEffect called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSpawnParticleEffect(effectTypeByte, particlePosition, myAngle, doParent);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMultPlayfield.kCmdCmdSpawnParticleEffect);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)effectTypeByte);
		networkWriter.Write(particlePosition);
		networkWriter.WritePackedUInt32((uint)myAngle);
		networkWriter.Write(doParent);
		base.SendCommandInternal(networkWriter, 0, "CmdSpawnParticleEffect");
	}

	public void CallCmdSpawnStatusText(string textType, string myText, string textDB, NetworkInstanceId cameFromClient, string extraText1, string extraText2)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSpawnStatusText called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSpawnStatusText(textType, myText, textDB, cameFromClient, extraText1, extraText2);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMultPlayfield.kCmdCmdSpawnStatusText);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(textType);
		networkWriter.Write(myText);
		networkWriter.Write(textDB);
		networkWriter.Write(cameFromClient);
		networkWriter.Write(extraText1);
		networkWriter.Write(extraText2);
		base.SendCommandInternal(networkWriter, 0, "CmdSpawnStatusText");
	}

	public void CallCmdSetMultPos(NetworkInstanceId myAgentID, Vector2 agentPos)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSetMultPos called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSetMultPos(myAgentID, agentPos);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMultPlayfield.kCmdCmdSetMultPos);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentID);
		networkWriter.Write(agentPos);
		base.SendCommandInternal(networkWriter, 0, "CmdSetMultPos");
	}

	public void CallCmdSetMultPosAndAngle(NetworkInstanceId myAgentID, Vector2 agentPos, float rot)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSetMultPosAndAngle called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSetMultPosAndAngle(myAgentID, agentPos, rot);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMultPlayfield.kCmdCmdSetMultPosAndAngle);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentID);
		networkWriter.Write(agentPos);
		networkWriter.Write(rot);
		base.SendCommandInternal(networkWriter, 0, "CmdSetMultPosAndAngle");
	}

	public void CallCmdStopCombat(NetworkInstanceId myAgentID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdStopCombat called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdStopCombat(myAgentID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMultPlayfield.kCmdCmdStopCombat);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentID);
		base.SendCommandInternal(networkWriter, 0, "CmdStopCombat");
	}

	protected static void InvokeRpcRpcDestroy(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcDestroy called on server.");
			return;
		}
		((ObjectMultPlayfield)obj).RpcDestroy(reader.ReadBoolean());
	}

	protected static void InvokeRpcRpcDestroyAtPosition(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcDestroyAtPosition called on server.");
			return;
		}
		((ObjectMultPlayfield)obj).RpcDestroyAtPosition(reader.ReadVector3(), reader.ReadBoolean());
	}

	protected static void InvokeRpcRpcDisappearWarZoneSpecial(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcDisappearWarZoneSpecial called on server.");
			return;
		}
		((ObjectMultPlayfield)obj).RpcDisappearWarZoneSpecial();
	}

	protected static void InvokeRpcRpcDestroyKeyItem(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcDestroyKeyItem called on server.");
			return;
		}
		((ObjectMultPlayfield)obj).RpcDestroyKeyItem(reader.ReadNetworkId(), reader.ReadString());
	}

	protected static void InvokeRpcRpcDestroySlaveHelmetRemote(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcDestroySlaveHelmetRemote called on server.");
			return;
		}
		((ObjectMultPlayfield)obj).RpcDestroySlaveHelmetRemote(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcPlayAudioPlayer(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcPlayAudioPlayer called on server.");
			return;
		}
		((ObjectMultPlayfield)obj).RpcPlayAudioPlayer((int)reader.ReadPackedUInt32(), reader.ReadNetworkId());
	}

	protected static void InvokeRpcRpcPlayAudioObject(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcPlayAudioObject called on server.");
			return;
		}
		((ObjectMultPlayfield)obj).RpcPlayAudioObject(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32(), reader.ReadNetworkId());
	}

	protected static void InvokeRpcRpcStopAudio(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcStopAudio called on server.");
			return;
		}
		((ObjectMultPlayfield)obj).RpcStopAudio(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcFadeAudio(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcFadeAudio called on server.");
			return;
		}
		((ObjectMultPlayfield)obj).RpcFadeAudio(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcSpawnParticleEffect(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSpawnParticleEffect called on server.");
			return;
		}
		((ObjectMultPlayfield)obj).RpcSpawnParticleEffect((byte)reader.ReadPackedUInt32(), reader.ReadVector2(), (int)reader.ReadPackedUInt32(), reader.ReadBoolean(), reader.ReadNetworkId());
	}

	protected static void InvokeRpcRpcSpawnStateIndicator(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSpawnStateIndicator called on server.");
			return;
		}
		((ObjectMultPlayfield)obj).RpcSpawnStateIndicator((byte)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcStateIndicatorOff(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcStateIndicatorOff called on server.");
			return;
		}
		((ObjectMultPlayfield)obj).RpcStateIndicatorOff();
	}

	protected static void InvokeRpcRpcSpawnStatusText(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSpawnStatusText called on server.");
			return;
		}
		((ObjectMultPlayfield)obj).RpcSpawnStatusText(reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadNetworkId(), reader.ReadString(), reader.ReadString());
	}

	public void CallRpcDestroy(bool destroyingDisappear)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcDestroy called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultPlayfield.kRpcRpcDestroy);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(destroyingDisappear);
		this.SendRPCInternal(networkWriter, 0, "RpcDestroy");
	}

	public void CallRpcDestroyAtPosition(Vector3 myPos, bool destroyingDisappear)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcDestroyAtPosition called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultPlayfield.kRpcRpcDestroyAtPosition);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myPos);
		networkWriter.Write(destroyingDisappear);
		this.SendRPCInternal(networkWriter, 0, "RpcDestroyAtPosition");
	}

	public void CallRpcDisappearWarZoneSpecial()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcDisappearWarZoneSpecial called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultPlayfield.kRpcRpcDisappearWarZoneSpecial);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcDisappearWarZoneSpecial");
	}

	public void CallRpcDestroyKeyItem(NetworkInstanceId myPlayfieldObjectID, string myItemType)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcDestroyKeyItem called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultPlayfield.kRpcRpcDestroyKeyItem);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myPlayfieldObjectID);
		networkWriter.Write(myItemType);
		this.SendRPCInternal(networkWriter, 0, "RpcDestroyKeyItem");
	}

	public void CallRpcDestroySlaveHelmetRemote(NetworkInstanceId myPlayfieldObjectID, int helmetItemCode)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcDestroySlaveHelmetRemote called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultPlayfield.kRpcRpcDestroySlaveHelmetRemote);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myPlayfieldObjectID);
		networkWriter.WritePackedUInt32((uint)helmetItemCode);
		this.SendRPCInternal(networkWriter, 0, "RpcDestroySlaveHelmetRemote");
	}

	public void CallRpcPlayAudioPlayer(int clipNum, NetworkInstanceId cameFromClient)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcPlayAudioPlayer called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultPlayfield.kRpcRpcPlayAudioPlayer);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)clipNum);
		networkWriter.Write(cameFromClient);
		this.SendRPCInternal(networkWriter, 0, "RpcPlayAudioPlayer");
	}

	public void CallRpcPlayAudioObject(NetworkInstanceId playfieldObjectID, int clipNum, NetworkInstanceId cameFromClient)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcPlayAudioObject called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultPlayfield.kRpcRpcPlayAudioObject);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(playfieldObjectID);
		networkWriter.WritePackedUInt32((uint)clipNum);
		networkWriter.Write(cameFromClient);
		this.SendRPCInternal(networkWriter, 0, "RpcPlayAudioObject");
	}

	public void CallRpcStopAudio(NetworkInstanceId playfieldObjectID, int clipNum)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcStopAudio called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultPlayfield.kRpcRpcStopAudio);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(playfieldObjectID);
		networkWriter.WritePackedUInt32((uint)clipNum);
		this.SendRPCInternal(networkWriter, 0, "RpcStopAudio");
	}

	public void CallRpcFadeAudio(NetworkInstanceId playfieldObjectID, int clipNum)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcFadeAudio called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultPlayfield.kRpcRpcFadeAudio);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(playfieldObjectID);
		networkWriter.WritePackedUInt32((uint)clipNum);
		this.SendRPCInternal(networkWriter, 0, "RpcFadeAudio");
	}

	public void CallRpcSpawnParticleEffect(byte effectTypeByte, Vector2 particlePosition, int myAngle, bool doParent, NetworkInstanceId cameFromClient)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSpawnParticleEffect called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultPlayfield.kRpcRpcSpawnParticleEffect);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)effectTypeByte);
		networkWriter.Write(particlePosition);
		networkWriter.WritePackedUInt32((uint)myAngle);
		networkWriter.Write(doParent);
		networkWriter.Write(cameFromClient);
		this.SendRPCInternal(networkWriter, 0, "RpcSpawnParticleEffect");
	}

	public void CallRpcSpawnStateIndicator(byte indicatorTypeByte)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSpawnStateIndicator called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultPlayfield.kRpcRpcSpawnStateIndicator);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)indicatorTypeByte);
		this.SendRPCInternal(networkWriter, 0, "RpcSpawnStateIndicator");
	}

	public void CallRpcStateIndicatorOff()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcStateIndicatorOff called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultPlayfield.kRpcRpcStateIndicatorOff);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcStateIndicatorOff");
	}

	public void CallRpcSpawnStatusText(string textType, string myText, string textDB, NetworkInstanceId cameFromClient, string extraText1, string extraText2)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSpawnStatusText called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultPlayfield.kRpcRpcSpawnStatusText);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(textType);
		networkWriter.Write(myText);
		networkWriter.Write(textDB);
		networkWriter.Write(cameFromClient);
		networkWriter.Write(extraText1);
		networkWriter.Write(extraText2);
		this.SendRPCInternal(networkWriter, 0, "RpcSpawnStatusText");
	}

	static ObjectMultPlayfield()
	{
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMultPlayfield), ObjectMultPlayfield.kCmdCmdDestroyKeyItem, new NetworkBehaviour.CmdDelegate(ObjectMultPlayfield.InvokeCmdCmdDestroyKeyItem));
		ObjectMultPlayfield.kCmdCmdDestroySlaveHelmetRemote = 2144244967;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMultPlayfield), ObjectMultPlayfield.kCmdCmdDestroySlaveHelmetRemote, new NetworkBehaviour.CmdDelegate(ObjectMultPlayfield.InvokeCmdCmdDestroySlaveHelmetRemote));
		ObjectMultPlayfield.kCmdCmdPlayAudioPlayer = -1813855892;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMultPlayfield), ObjectMultPlayfield.kCmdCmdPlayAudioPlayer, new NetworkBehaviour.CmdDelegate(ObjectMultPlayfield.InvokeCmdCmdPlayAudioPlayer));
		ObjectMultPlayfield.kCmdCmdStopAudio = 456948381;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMultPlayfield), ObjectMultPlayfield.kCmdCmdStopAudio, new NetworkBehaviour.CmdDelegate(ObjectMultPlayfield.InvokeCmdCmdStopAudio));
		ObjectMultPlayfield.kCmdCmdFadeAudio = -2057131933;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMultPlayfield), ObjectMultPlayfield.kCmdCmdFadeAudio, new NetworkBehaviour.CmdDelegate(ObjectMultPlayfield.InvokeCmdCmdFadeAudio));
		ObjectMultPlayfield.kCmdCmdSpawnParticleEffect = 2076183163;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMultPlayfield), ObjectMultPlayfield.kCmdCmdSpawnParticleEffect, new NetworkBehaviour.CmdDelegate(ObjectMultPlayfield.InvokeCmdCmdSpawnParticleEffect));
		ObjectMultPlayfield.kCmdCmdSpawnStatusText = 557298947;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMultPlayfield), ObjectMultPlayfield.kCmdCmdSpawnStatusText, new NetworkBehaviour.CmdDelegate(ObjectMultPlayfield.InvokeCmdCmdSpawnStatusText));
		ObjectMultPlayfield.kCmdCmdSetMultPos = -1065339975;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMultPlayfield), ObjectMultPlayfield.kCmdCmdSetMultPos, new NetworkBehaviour.CmdDelegate(ObjectMultPlayfield.InvokeCmdCmdSetMultPos));
		ObjectMultPlayfield.kCmdCmdSetMultPosAndAngle = -778605547;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMultPlayfield), ObjectMultPlayfield.kCmdCmdSetMultPosAndAngle, new NetworkBehaviour.CmdDelegate(ObjectMultPlayfield.InvokeCmdCmdSetMultPosAndAngle));
		ObjectMultPlayfield.kCmdCmdStopCombat = 1332476173;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMultPlayfield), ObjectMultPlayfield.kCmdCmdStopCombat, new NetworkBehaviour.CmdDelegate(ObjectMultPlayfield.InvokeCmdCmdStopCombat));
		ObjectMultPlayfield.kRpcRpcDestroy = 365697869;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultPlayfield), ObjectMultPlayfield.kRpcRpcDestroy, new NetworkBehaviour.CmdDelegate(ObjectMultPlayfield.InvokeRpcRpcDestroy));
		ObjectMultPlayfield.kRpcRpcDestroyAtPosition = -1803214423;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultPlayfield), ObjectMultPlayfield.kRpcRpcDestroyAtPosition, new NetworkBehaviour.CmdDelegate(ObjectMultPlayfield.InvokeRpcRpcDestroyAtPosition));
		ObjectMultPlayfield.kRpcRpcDisappearWarZoneSpecial = -596390085;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultPlayfield), ObjectMultPlayfield.kRpcRpcDisappearWarZoneSpecial, new NetworkBehaviour.CmdDelegate(ObjectMultPlayfield.InvokeRpcRpcDisappearWarZoneSpecial));
		ObjectMultPlayfield.kRpcRpcDestroyKeyItem = 1036182021;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultPlayfield), ObjectMultPlayfield.kRpcRpcDestroyKeyItem, new NetworkBehaviour.CmdDelegate(ObjectMultPlayfield.InvokeRpcRpcDestroyKeyItem));
		ObjectMultPlayfield.kRpcRpcDestroySlaveHelmetRemote = 1866733245;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultPlayfield), ObjectMultPlayfield.kRpcRpcDestroySlaveHelmetRemote, new NetworkBehaviour.CmdDelegate(ObjectMultPlayfield.InvokeRpcRpcDestroySlaveHelmetRemote));
		ObjectMultPlayfield.kRpcRpcPlayAudioPlayer = 1222227670;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultPlayfield), ObjectMultPlayfield.kRpcRpcPlayAudioPlayer, new NetworkBehaviour.CmdDelegate(ObjectMultPlayfield.InvokeRpcRpcPlayAudioPlayer));
		ObjectMultPlayfield.kRpcRpcPlayAudioObject = 1184612148;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultPlayfield), ObjectMultPlayfield.kRpcRpcPlayAudioObject, new NetworkBehaviour.CmdDelegate(ObjectMultPlayfield.InvokeRpcRpcPlayAudioObject));
		ObjectMultPlayfield.kRpcRpcStopAudio = -1135982713;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultPlayfield), ObjectMultPlayfield.kRpcRpcStopAudio, new NetworkBehaviour.CmdDelegate(ObjectMultPlayfield.InvokeRpcRpcStopAudio));
		ObjectMultPlayfield.kRpcRpcFadeAudio = 644904269;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultPlayfield), ObjectMultPlayfield.kRpcRpcFadeAudio, new NetworkBehaviour.CmdDelegate(ObjectMultPlayfield.InvokeRpcRpcFadeAudio));
		ObjectMultPlayfield.kRpcRpcSpawnParticleEffect = 1208629989;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultPlayfield), ObjectMultPlayfield.kRpcRpcSpawnParticleEffect, new NetworkBehaviour.CmdDelegate(ObjectMultPlayfield.InvokeRpcRpcSpawnParticleEffect));
		ObjectMultPlayfield.kRpcRpcSpawnStateIndicator = 378949548;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultPlayfield), ObjectMultPlayfield.kRpcRpcSpawnStateIndicator, new NetworkBehaviour.CmdDelegate(ObjectMultPlayfield.InvokeRpcRpcSpawnStateIndicator));
		ObjectMultPlayfield.kRpcRpcStateIndicatorOff = 1744764836;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultPlayfield), ObjectMultPlayfield.kRpcRpcStateIndicatorOff, new NetworkBehaviour.CmdDelegate(ObjectMultPlayfield.InvokeRpcRpcStateIndicatorOff));
		ObjectMultPlayfield.kRpcRpcSpawnStatusText = -701584787;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultPlayfield), ObjectMultPlayfield.kRpcRpcSpawnStatusText, new NetworkBehaviour.CmdDelegate(ObjectMultPlayfield.InvokeRpcRpcSpawnStatusText));
		NetworkCRC.RegisterBehaviour("ObjectMultPlayfield", 0);
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag;
		return flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
	}

	public override void PreStartClient()
	{
	}
}
