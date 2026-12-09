using System;
using System.Collections;
using System.Collections.Generic;
using Mirror;
using Mirror.RemoteCalls;
using UnityEngine;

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

	public bool clientHadControl;

	public Agent clientWithControl;

	public Coroutine giveClientControlCoroutine;

	public bool givingClientControl;

	public List<NetworkConnection> playersObserving = new List<NetworkConnection>();

	public bool isPlayer;

	public bool clearObservers;

	protected virtual void Awake()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.syncInterval = 0f;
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
		this.clientHadControl = false;
		this.clientWithControl = null;
		this.deadSetPosOn = false;
		base.StopAllCoroutines();
		if (this.gc.multiplayerMode)
		{
			try
			{
				if (this.usingNetworkTransform)
				{
					this.playfieldObject.EnableNetworkTransform(true, null);
				}
				if (!this.playfieldObject.isAgent || this.playfieldObject.playfieldObjectAgent.isPlayer == 0)
				{
					this.playfieldObject.networkRigidbody.syncDirection = SyncDirection.ServerToClient;
					if (this.gc.serverPlayer && this.networkIdentity.connectionToClient != null)
					{
						this.networkIdentity.RemoveClientAuthority();
					}
					if (this.gc.multiplayerLogs)
					{
						string[] array = new string[8];
						array[0] = "CC-RevertAllVars-B: ";
						int num = 1;
						PlayfieldObject playfieldObject = this.playfieldObject;
						array[num] = ((playfieldObject != null) ? playfieldObject.ToString() : null);
						array[2] = " - ";
						array[3] = this.playfieldObject.networkRigidbody.syncDirection.ToString();
						array[4] = " - ";
						array[5] = this.playfieldObject.rb.isKinematic.ToString();
						array[6] = " - ";
						array[7] = this.playfieldObject.networkRigidbody.isOwned.ToString();
						Debug.LogError(string.Concat(array));
					}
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
				myObject.EnableNetworkTransform(false, this.agent);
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
			myObject.EnableNetworkTransform(true, this.agent);
		}
		yield break;
	}

	public void StopLerpingPosition()
	{
		this.stoppingLerp.Add(this.currentLerp);
	}

	public IEnumerator StartLerpingPosition(bool shortTime)
	{
		if (this.gc.multiplayerLogs)
		{
			string[] array = new string[8];
			array[0] = "CC-StartLerpingPosition-A: ";
			int num = 1;
			PlayfieldObject playfieldObject = this.playfieldObject;
			array[num] = ((playfieldObject != null) ? playfieldObject.ToString() : null);
			array[2] = " - ";
			array[3] = shortTime.ToString();
			array[4] = " - ";
			array[5] = this.playfieldObject.rb.isKinematic.ToString();
			array[6] = " - ";
			array[7] = this.playfieldObject.networkRigidbody.isOwned.ToString();
			Debug.LogError(string.Concat(array));
		}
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
			if (this.gc.multiplayerLogs)
			{
				string[] array2 = new string[8];
				array2[0] = "CC-StartLerpingPosition-B: ";
				int num2 = 1;
				PlayfieldObject playfieldObject2 = this.playfieldObject;
				array2[num2] = ((playfieldObject2 != null) ? playfieldObject2.ToString() : null);
				array2[2] = " - ";
				array2[3] = shortTime.ToString();
				array2[4] = " - ";
				array2[5] = this.playfieldObject.rb.isKinematic.ToString();
				array2[6] = " - ";
				array2[7] = this.playfieldObject.networkRigidbody.isOwned.ToString();
				Debug.LogError(string.Concat(array2));
			}
			this.lerpingA = 10;
			this.lerpingB = 0;
			int myLerp = 0;
			if (this.gc.loadComplete)
			{
				myLerp = Random.Range(0, 10000);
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
						if (this.gc.multiplayerLogs)
						{
							string[] array3 = new string[12];
							array3[0] = "CC-StartLerpingPosition-C: ";
							int num3 = 1;
							PlayfieldObject playfieldObject3 = this.playfieldObject;
							array3[num3] = ((playfieldObject3 != null) ? playfieldObject3.ToString() : null);
							array3[2] = " - ";
							array3[3] = shortTime.ToString();
							array3[4] = " - ";
							array3[5] = this.lerpingA.ToString();
							array3[6] = " - ";
							array3[7] = this.lerpingB.ToString();
							array3[8] = " - ";
							array3[9] = this.playfieldObject.rb.isKinematic.ToString();
							array3[10] = " - ";
							array3[11] = this.playfieldObject.networkRigidbody.isOwned.ToString();
							Debug.LogError(string.Concat(array3));
						}
						if (this.lerpingA > 0)
						{
							float num4 = 0f;
							yield return new WaitForSeconds(myTime + num4);
						}
					}
					else
					{
						if (this.gc.multiplayerLogs)
						{
							string[] array4 = new string[12];
							array4[0] = "CC-StartLerpingPosition-D: ";
							int num5 = 1;
							PlayfieldObject playfieldObject4 = this.playfieldObject;
							array4[num5] = ((playfieldObject4 != null) ? playfieldObject4.ToString() : null);
							array4[2] = " - ";
							array4[3] = shortTime.ToString();
							array4[4] = " - ";
							array4[5] = this.lerpingA.ToString();
							array4[6] = " - ";
							array4[7] = this.lerpingB.ToString();
							array4[8] = " - ";
							array4[9] = this.playfieldObject.rb.isKinematic.ToString();
							array4[10] = " - ";
							array4[11] = this.playfieldObject.networkRigidbody.isOwned.ToString();
							Debug.LogError(string.Concat(array4));
						}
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
				if (this.gc.multiplayerLogs)
				{
					try
					{
						string[] array5 = new string[16];
						array5[0] = "CC-StartLerpingPosition-E: ";
						int num6 = 1;
						PlayfieldObject playfieldObject5 = this.playfieldObject;
						array5[num6] = ((playfieldObject5 != null) ? playfieldObject5.ToString() : null);
						array5[2] = " - ";
						array5[3] = shortTime.ToString();
						array5[4] = " - ";
						array5[5] = flag3.ToString();
						array5[6] = " - ";
						array5[7] = this.agent.testingNewClientLerps.ToString();
						array5[8] = " - ";
						array5[9] = this.agent.dead.ToString();
						array5[10] = " - ";
						array5[11] = this.agent.deadTime.ToString();
						array5[12] = " - ";
						array5[13] = this.playfieldObject.rb.isKinematic.ToString();
						array5[14] = " - ";
						array5[15] = this.playfieldObject.networkRigidbody.isOwned.ToString();
						Debug.LogError(string.Concat(array5));
					}
					catch
					{
						string[] array6 = new string[6];
						array6[0] = "CC-StartLerpingPosition-E2: ";
						int num7 = 1;
						PlayfieldObject playfieldObject6 = this.playfieldObject;
						array6[num7] = ((playfieldObject6 != null) ? playfieldObject6.ToString() : null);
						array6[2] = " - ";
						array6[3] = shortTime.ToString();
						array6[4] = " - ";
						array6[5] = flag3.ToString();
						Debug.LogError(string.Concat(array6));
					}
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
						this.playfieldObject.EnableNetworkTransform(true, null);
					}
				}
			}
		}
		yield break;
	}

	private IEnumerator DeadSetPos()
	{
		if (this.gc.multiplayerLogs)
		{
			string text = "CC-DeadSetPos-A: ";
			Agent agent = this.agent;
			Debug.LogError(text + ((agent != null) ? agent.ToString() : null) + " - " + this.agent.rb.isKinematic.ToString());
		}
		int numYields = 0;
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
						string text2 = "DeadSetPos Error: ";
						Agent agent2 = this.agent;
						Debug.LogError(text2 + ((agent2 != null) ? agent2.ToString() : null));
						if (this.gc.multiplayerLogs)
						{
							string[] array = new string[10];
							array[0] = "CC-DeadSetPos-B: ";
							int num = 1;
							Agent agent3 = this.agent;
							array[num] = ((agent3 != null) ? agent3.ToString() : null);
							array[2] = " - ";
							array[3] = numYields.ToString();
							array[4] = " - ";
							array[5] = timeTotal.ToString();
							array[6] = " - ";
							array[7] = this.agent.rb.isKinematic.ToString();
							array[8] = " - ";
							array[9] = this.agent.networkRigidbody.isOwned.ToString();
							Debug.LogError(string.Concat(array));
						}
					}
					else
					{
						if (this.gc.multiplayerLogs)
						{
							string[] array2 = new string[10];
							array2[0] = "CC-DeadSetPos-C: ";
							int num2 = 1;
							Agent agent4 = this.agent;
							array2[num2] = ((agent4 != null) ? agent4.ToString() : null);
							array2[2] = " - ";
							array2[3] = numYields.ToString();
							array2[4] = " - ";
							array2[5] = timeTotal.ToString();
							array2[6] = " - ";
							array2[7] = this.agent.rb.isKinematic.ToString();
							array2[8] = " - ";
							array2[9] = this.agent.networkRigidbody.isOwned.ToString();
							Debug.LogError(string.Concat(array2));
						}
						this.gc.playerAgent.objectMultPlayfield.CmdSetMultPos(this.agent.objectNetID, this.agent.tr.position);
					}
				}
			}
			int num3 = numYields;
			numYields = num3 + 1;
			yield return null;
		}
		yield break;
	}

	public void StopAllGiveClientControl()
	{
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (agent.objectMultPlayfield.clientWithControl == this.agent)
			{
				agent.objectMultPlayfield.StopGiveClientControl(false);
			}
		}
	}

	public void StopGiveClientControl(bool givingControl)
	{
		string[] array = new string[10];
		array[0] = "StopGiveClientControl Agent: ";
		int num = 1;
		Agent agent = this.agent;
		array[num] = ((agent != null) ? agent.ToString() : null);
		array[2] = " - ";
		int num2 = 3;
		Agent opponent = this.agent.opponent;
		array[num2] = ((opponent != null) ? opponent.ToString() : null);
		array[4] = " - ";
		array[5] = Time.timeSinceLevelLoad.ToString();
		array[6] = " - ";
		int num3 = 7;
		Vector2 multPos = this.agent.oma.multPos;
		array[num3] = multPos.ToString();
		array[8] = " - ";
		array[9] = this.agent.tr.position.ToString();
		Debug.Log(string.Concat(array));
		this.clientHasControl = false;
		this.playfieldObject.networkRigidbody.syncDirection = SyncDirection.ServerToClient;
		if (this.gc.serverPlayer && this.networkIdentity.connectionToClient != null)
		{
			this.networkIdentity.RemoveClientAuthority();
		}
		this.playfieldObject.rb.isKinematic = false;
		if (this.gc.multiplayerLogs)
		{
			string[] array2 = new string[8];
			array2[0] = "CC-StopGiveClientControl-B: ";
			int num4 = 1;
			PlayfieldObject playfieldObject = this.playfieldObject;
			array2[num4] = ((playfieldObject != null) ? playfieldObject.ToString() : null);
			array2[2] = " - ";
			array2[3] = this.playfieldObject.networkRigidbody.syncDirection.ToString();
			array2[4] = " - ";
			array2[5] = this.playfieldObject.rb.isKinematic.ToString();
			array2[6] = " - ";
			array2[7] = this.playfieldObject.networkRigidbody.isOwned.ToString();
			Debug.LogError(string.Concat(array2));
		}
		this.clientWithControl = null;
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
		string[] array = new string[14];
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
		array[8] = " - ";
		int num3 = 9;
		Vector2 multPos = this.agent.oma.multPos;
		array[num3] = multPos.ToString();
		array[10] = " - ";
		array[11] = this.agent.tr.position.ToString();
		array[12] = " - ";
		array[13] = Vector2.Distance(this.agent.oma.multPos, this.agent.tr.position).ToString();
		Debug.Log(string.Concat(array));
		while (Vector2.Distance(this.agent.oma.multPos, this.agent.tr.position) > 8f)
		{
			yield return null;
		}
		this.givingClientControl = false;
		this.giveClientControlCoroutine = null;
		this.clientHasControl = true;
		this.clientHadControl = true;
		this.playfieldObject.networkRigidbody.syncDirection = SyncDirection.ClientToServer;
		if (this.gc.serverPlayer)
		{
			this.networkIdentity.AssignClientAuthority(myClient.networkIdentity.connectionToClient);
		}
		if (this.gc.multiplayerLogs)
		{
			string[] array2 = new string[8];
			array2[0] = "CC-GiveClientControl: ";
			int num4 = 1;
			PlayfieldObject playfieldObject = this.playfieldObject;
			array2[num4] = ((playfieldObject != null) ? playfieldObject.ToString() : null);
			array2[2] = " - ";
			array2[3] = this.playfieldObject.networkRigidbody.syncDirection.ToString();
			array2[4] = " - ";
			array2[5] = this.playfieldObject.rb.isKinematic.ToString();
			array2[6] = " - ";
			array2[7] = this.playfieldObject.networkRigidbody.isOwned.ToString();
			Debug.LogError(string.Concat(array2));
		}
		this.clientWithControl = myClient;
		this.lerpingA = 10;
		this.lerpingB = 0;
		int myLerp = 0;
		if (this.gc.loadComplete)
		{
			myLerp = Random.Range(0, 10000);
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
					float num5 = 0f;
					yield return new WaitForSeconds(0.1f + num5);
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
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		networkWriterPooled.WriteBool(destroyingDisappear);
		this.SendRPCInternal("System.Void ObjectMultPlayfield::RpcDestroy(System.Boolean)", -1158571184, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	[ClientRpc]
	public void RpcDestroyAtPosition(Vector3 myPos, bool destroyingDisappear)
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		networkWriterPooled.WriteVector3(myPos);
		networkWriterPooled.WriteBool(destroyingDisappear);
		this.SendRPCInternal("System.Void ObjectMultPlayfield::RpcDestroyAtPosition(UnityEngine.Vector3,System.Boolean)", -1790356673, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	[ClientRpc]
	public void RpcDisappearWarZoneSpecial()
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		this.SendRPCInternal("System.Void ObjectMultPlayfield::RpcDisappearWarZoneSpecial()", -1294433559, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	public void DestroyKeyItem(PlayfieldObject myPlayfieldObject, string myItemType)
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				Debug.Log("RpcDestroyKeyItem (Origin) " + myItemType + " - " + ((myPlayfieldObject != null) ? myPlayfieldObject.ToString() : null));
				this.RpcDestroyKeyItem(myPlayfieldObject.objectNetID, myItemType);
				return;
			}
			Debug.Log("CmdDestroyKeyItem (Origin) " + myItemType + " - " + ((myPlayfieldObject != null) ? myPlayfieldObject.ToString() : null));
			this.CmdDestroyKeyItem(myPlayfieldObject.objectNetID, myItemType);
		}
	}

	[Command]
	public void CmdDestroyKeyItem(uint myPlayfieldObjectID, string myItemType)
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		networkWriterPooled.WriteVarUInt(myPlayfieldObjectID);
		networkWriterPooled.WriteString(myItemType);
		base.SendCommandInternal("System.Void ObjectMultPlayfield::CmdDestroyKeyItem(System.UInt32,System.String)", 613640776, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	[ClientRpc]
	public void RpcDestroyKeyItem(uint myPlayfieldObjectID, string myItemType)
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		networkWriterPooled.WriteVarUInt(myPlayfieldObjectID);
		networkWriterPooled.WriteString(myItemType);
		this.SendRPCInternal("System.Void ObjectMultPlayfield::RpcDestroyKeyItem(System.UInt32,System.String)", -1754482739, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	public void DestroySlaveHelmetRemote(PlayfieldObject myPlayfieldObject, int helmetItemCode)
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				Debug.Log("RpcDestroySlaveHelmetRemote (Origin) " + helmetItemCode.ToString() + " - " + ((myPlayfieldObject != null) ? myPlayfieldObject.ToString() : null));
				this.RpcDestroySlaveHelmetRemote(myPlayfieldObject.objectNetID, helmetItemCode);
				return;
			}
			Debug.Log("CmdDestroySlaveHelmetRemote (Origin) " + helmetItemCode.ToString() + " - " + ((myPlayfieldObject != null) ? myPlayfieldObject.ToString() : null));
			this.CmdDestroySlaveHelmetRemote(myPlayfieldObject.objectNetID, helmetItemCode);
		}
	}

	[Command]
	public void CmdDestroySlaveHelmetRemote(uint myPlayfieldObjectID, int helmetItemCode)
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		networkWriterPooled.WriteVarUInt(myPlayfieldObjectID);
		networkWriterPooled.WriteVarInt(helmetItemCode);
		base.SendCommandInternal("System.Void ObjectMultPlayfield::CmdDestroySlaveHelmetRemote(System.UInt32,System.Int32)", 1104092691, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	[ClientRpc]
	public void RpcDestroySlaveHelmetRemote(uint myPlayfieldObjectID, int helmetItemCode)
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		networkWriterPooled.WriteVarUInt(myPlayfieldObjectID);
		networkWriterPooled.WriteVarInt(helmetItemCode);
		this.SendRPCInternal("System.Void ObjectMultPlayfield::RpcDestroySlaveHelmetRemote(System.UInt32,System.Int32)", -1560401964, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	[Command]
	public void CmdPlayAudioPlayer(int clipNum, uint cameFromClient)
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		networkWriterPooled.WriteVarInt(clipNum);
		networkWriterPooled.WriteVarUInt(cameFromClient);
		base.SendCommandInternal("System.Void ObjectMultPlayfield::CmdPlayAudioPlayer(System.Int32,System.UInt32)", 1831451078, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	[ClientRpc]
	public void RpcPlayAudioPlayer(int clipNum, uint cameFromClient)
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		networkWriterPooled.WriteVarInt(clipNum);
		networkWriterPooled.WriteVarUInt(cameFromClient);
		this.SendRPCInternal("System.Void ObjectMultPlayfield::RpcPlayAudioPlayer(System.Int32,System.UInt32)", 205740267, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	[ClientRpc]
	public void RpcPlayAudioObject(uint playfieldObjectID, int clipNum, uint cameFromClient)
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		networkWriterPooled.WriteVarUInt(playfieldObjectID);
		networkWriterPooled.WriteVarInt(clipNum);
		networkWriterPooled.WriteVarUInt(cameFromClient);
		this.SendRPCInternal("System.Void ObjectMultPlayfield::RpcPlayAudioObject(System.UInt32,System.Int32,System.UInt32)", 1913628717, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	[Command]
	public void CmdStopAudio(uint playfieldObjectID, int clipNum)
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		networkWriterPooled.WriteVarUInt(playfieldObjectID);
		networkWriterPooled.WriteVarInt(clipNum);
		base.SendCommandInternal("System.Void ObjectMultPlayfield::CmdStopAudio(System.UInt32,System.Int32)", 1606353925, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	[ClientRpc]
	public void RpcStopAudio(uint playfieldObjectID, int clipNum)
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		networkWriterPooled.WriteVarUInt(playfieldObjectID);
		networkWriterPooled.WriteVarInt(clipNum);
		this.SendRPCInternal("System.Void ObjectMultPlayfield::RpcStopAudio(System.UInt32,System.Int32)", 1109707172, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	[Command]
	public void CmdFadeAudio(uint playfieldObjectID, int clipNum)
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		networkWriterPooled.WriteVarUInt(playfieldObjectID);
		networkWriterPooled.WriteVarInt(clipNum);
		base.SendCommandInternal("System.Void ObjectMultPlayfield::CmdFadeAudio(System.UInt32,System.Int32)", -693485305, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	[ClientRpc]
	public void RpcFadeAudio(uint playfieldObjectID, int clipNum)
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		networkWriterPooled.WriteVarUInt(playfieldObjectID);
		networkWriterPooled.WriteVarInt(clipNum);
		this.SendRPCInternal("System.Void ObjectMultPlayfield::RpcFadeAudio(System.UInt32,System.Int32)", -463003206, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	public void SpawnParticleEffect(string effectType, Vector2 particlePosition, float myAngle, bool doParent, PlayfieldObject myObject)
	{
		if (this.gc.multiplayerMode)
		{
			byte b = 0;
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
			if (this.gc.serverPlayer)
			{
				uint num2 = 0U;
				if (myObject != null)
				{
					num2 = myObject.objectNetID;
				}
				this.RpcSpawnParticleEffect(b, particlePosition, (int)myAngle, doParent, num2);
				return;
			}
			this.CmdSpawnParticleEffect(b, particlePosition, (int)myAngle, doParent);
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
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		networkWriterPooled.WriteByte(effectTypeByte);
		networkWriterPooled.WriteVector2(particlePosition);
		networkWriterPooled.WriteVarInt(myAngle);
		networkWriterPooled.WriteBool(doParent);
		base.SendCommandInternal("System.Void ObjectMultPlayfield::CmdSpawnParticleEffect(System.Byte,UnityEngine.Vector2,System.Int32,System.Boolean)", -741224115, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	[ClientRpc]
	public void RpcSpawnParticleEffect(byte effectTypeByte, Vector2 particlePosition, int myAngle, bool doParent, uint cameFromClient)
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		networkWriterPooled.WriteByte(effectTypeByte);
		networkWriterPooled.WriteVector2(particlePosition);
		networkWriterPooled.WriteVarInt(myAngle);
		networkWriterPooled.WriteBool(doParent);
		networkWriterPooled.WriteVarUInt(cameFromClient);
		this.SendRPCInternal("System.Void ObjectMultPlayfield::RpcSpawnParticleEffect(System.Byte,UnityEngine.Vector2,System.Int32,System.Boolean,System.UInt32)", -260941306, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	public void SpawnStateIndicator(string indicatorType)
	{
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			byte b = 0;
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
			this.RpcSpawnStateIndicator(b);
		}
	}

	[ClientRpc]
	public void RpcSpawnStateIndicator(byte indicatorTypeByte)
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		networkWriterPooled.WriteByte(indicatorTypeByte);
		this.SendRPCInternal("System.Void ObjectMultPlayfield::RpcSpawnStateIndicator(System.Byte)", -949985115, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	public void StateIndicatorOff()
	{
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.RpcStateIndicatorOff();
		}
	}

	[ClientRpc]
	public void RpcStateIndicatorOff()
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		this.SendRPCInternal("System.Void ObjectMultPlayfield::RpcStateIndicatorOff()", 1140462880, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	public void SpawnStatusText(string textType, string myText, string textDB, uint cameFromClient, string extraText1, string extraText2)
	{
		if (!this.gc.serverPlayer)
		{
			this.CmdSpawnStatusText(textType, myText, textDB, cameFromClient, extraText1, extraText2);
		}
	}

	[Command]
	public void CmdSpawnStatusText(string textType, string myText, string textDB, uint cameFromClient, string extraText1, string extraText2)
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		networkWriterPooled.WriteString(textType);
		networkWriterPooled.WriteString(myText);
		networkWriterPooled.WriteString(textDB);
		networkWriterPooled.WriteVarUInt(cameFromClient);
		networkWriterPooled.WriteString(extraText1);
		networkWriterPooled.WriteString(extraText2);
		base.SendCommandInternal("System.Void ObjectMultPlayfield::CmdSpawnStatusText(System.String,System.String,System.String,System.UInt32,System.String,System.String)", 1222180742, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	[ClientRpc]
	public void RpcSpawnStatusText(string textType, string myText, string textDB, uint cameFromClient, string extraText1, string extraText2)
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		networkWriterPooled.WriteString(textType);
		networkWriterPooled.WriteString(myText);
		networkWriterPooled.WriteString(textDB);
		networkWriterPooled.WriteVarUInt(cameFromClient);
		networkWriterPooled.WriteString(extraText1);
		networkWriterPooled.WriteString(extraText2);
		this.SendRPCInternal("System.Void ObjectMultPlayfield::RpcSpawnStatusText(System.String,System.String,System.String,System.UInt32,System.String,System.String)", -1239840931, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	[Command]
	public void CmdSetMultPos(uint myAgentID, Vector2 agentPos)
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		networkWriterPooled.WriteVarUInt(myAgentID);
		networkWriterPooled.WriteVector2(agentPos);
		base.SendCommandInternal("System.Void ObjectMultPlayfield::CmdSetMultPos(System.UInt32,UnityEngine.Vector2)", 1834554952, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	[Command]
	public void CmdSetMultPosAndAngle(uint myAgentID, Vector2 agentPos, float rot)
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		networkWriterPooled.WriteVarUInt(myAgentID);
		networkWriterPooled.WriteVector2(agentPos);
		networkWriterPooled.WriteFloat(rot);
		base.SendCommandInternal("System.Void ObjectMultPlayfield::CmdSetMultPosAndAngle(System.UInt32,UnityEngine.Vector2,System.Single)", -712595045, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	[Command]
	public void CmdStopCombat(uint myAgentID)
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		networkWriterPooled.WriteVarUInt(myAgentID);
		base.SendCommandInternal("System.Void ObjectMultPlayfield::CmdStopCombat(System.UInt32)", 1149638494, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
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
						if (flag2 && this.usingNetworkTransform)
						{
							this.playfieldObject.EnableNetworkTransform(true, null);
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

	public bool DoRebuildObservers(HashSet<NetworkConnectionToClient> observers)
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

	public override bool Weaved()
	{
		return true;
	}

	protected void UserCode_RpcDestroy__Boolean(bool destroyingDisappear)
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

	protected static void InvokeUserCode_RpcDestroy__Boolean(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcDestroy called on server.");
			return;
		}
		((ObjectMultPlayfield)obj).UserCode_RpcDestroy__Boolean(reader.ReadBool());
	}

	protected void UserCode_RpcDestroyAtPosition__Vector3__Boolean(Vector3 myPos, bool destroyingDisappear)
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

	protected static void InvokeUserCode_RpcDestroyAtPosition__Vector3__Boolean(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcDestroyAtPosition called on server.");
			return;
		}
		((ObjectMultPlayfield)obj).UserCode_RpcDestroyAtPosition__Vector3__Boolean(reader.ReadVector3(), reader.ReadBool());
	}

	protected void UserCode_RpcDisappearWarZoneSpecial()
	{
		if (!this.gc.serverPlayer)
		{
			base.gameObject.SetActive(false);
		}
	}

	protected static void InvokeUserCode_RpcDisappearWarZoneSpecial(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcDisappearWarZoneSpecial called on server.");
			return;
		}
		((ObjectMultPlayfield)obj).UserCode_RpcDisappearWarZoneSpecial();
	}

	protected void UserCode_CmdDestroyKeyItem__UInt32__String(uint myPlayfieldObjectID, string myItemType)
	{
		GameObject objectFromNetID = this.gc.GetObjectFromNetID(myPlayfieldObjectID);
		if (objectFromNetID != null)
		{
			PlayfieldObject component = objectFromNetID.GetComponent<PlayfieldObject>();
			string text = "CmdDestroyKeyItem ";
			string text2 = " - ";
			PlayfieldObject playfieldObject = component;
			Debug.Log(text + myItemType + text2 + ((playfieldObject != null) ? playfieldObject.ToString() : null));
			component.DestroyKeyItem(myItemType, false);
		}
	}

	protected static void InvokeUserCode_CmdDestroyKeyItem__UInt32__String(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdDestroyKeyItem called on client.");
			return;
		}
		((ObjectMultPlayfield)obj).UserCode_CmdDestroyKeyItem__UInt32__String(reader.ReadVarUInt(), reader.ReadString());
	}

	protected void UserCode_RpcDestroyKeyItem__UInt32__String(uint myPlayfieldObjectID, string myItemType)
	{
		if (!this.gc.serverPlayer)
		{
			GameObject objectFromNetID = this.gc.GetObjectFromNetID(myPlayfieldObjectID);
			if (objectFromNetID != null)
			{
				PlayfieldObject component = objectFromNetID.GetComponent<PlayfieldObject>();
				string text = "RpcDestroyKeyItem ";
				string text2 = " - ";
				PlayfieldObject playfieldObject = component;
				Debug.Log(text + myItemType + text2 + ((playfieldObject != null) ? playfieldObject.ToString() : null));
				component.DestroyKeyItem(myItemType, false);
			}
		}
	}

	protected static void InvokeUserCode_RpcDestroyKeyItem__UInt32__String(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcDestroyKeyItem called on server.");
			return;
		}
		((ObjectMultPlayfield)obj).UserCode_RpcDestroyKeyItem__UInt32__String(reader.ReadVarUInt(), reader.ReadString());
	}

	protected void UserCode_CmdDestroySlaveHelmetRemote__UInt32__Int32(uint myPlayfieldObjectID, int helmetItemCode)
	{
		GameObject objectFromNetID = this.gc.GetObjectFromNetID(myPlayfieldObjectID);
		if (objectFromNetID != null)
		{
			PlayfieldObject component = objectFromNetID.GetComponent<PlayfieldObject>();
			string text = "CmdDestroySlaveHelmetRemote ";
			string text2 = helmetItemCode.ToString();
			string text3 = " - ";
			PlayfieldObject playfieldObject = component;
			Debug.Log(text + text2 + text3 + ((playfieldObject != null) ? playfieldObject.ToString() : null));
			component.DestroySlaveHelmetRemote(helmetItemCode, false);
		}
	}

	protected static void InvokeUserCode_CmdDestroySlaveHelmetRemote__UInt32__Int32(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdDestroySlaveHelmetRemote called on client.");
			return;
		}
		((ObjectMultPlayfield)obj).UserCode_CmdDestroySlaveHelmetRemote__UInt32__Int32(reader.ReadVarUInt(), reader.ReadVarInt());
	}

	protected void UserCode_RpcDestroySlaveHelmetRemote__UInt32__Int32(uint myPlayfieldObjectID, int helmetItemCode)
	{
		if (!this.gc.serverPlayer)
		{
			GameObject objectFromNetID = this.gc.GetObjectFromNetID(myPlayfieldObjectID);
			if (objectFromNetID != null)
			{
				PlayfieldObject component = objectFromNetID.GetComponent<PlayfieldObject>();
				string text = "RpcDestroySlaveHelmetRemote ";
				string text2 = helmetItemCode.ToString();
				string text3 = " - ";
				PlayfieldObject playfieldObject = component;
				Debug.Log(text + text2 + text3 + ((playfieldObject != null) ? playfieldObject.ToString() : null));
				component.DestroySlaveHelmetRemote(helmetItemCode, false);
			}
		}
	}

	protected static void InvokeUserCode_RpcDestroySlaveHelmetRemote__UInt32__Int32(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcDestroySlaveHelmetRemote called on server.");
			return;
		}
		((ObjectMultPlayfield)obj).UserCode_RpcDestroySlaveHelmetRemote__UInt32__Int32(reader.ReadVarUInt(), reader.ReadVarInt());
	}

	protected void UserCode_CmdPlayAudioPlayer__Int32__UInt32(int clipNum, uint cameFromClient)
	{
		this.gc.audioHandler.Play(this.agent, this.gc.audioHandler.FindClipName(clipNum), cameFromClient);
	}

	protected static void InvokeUserCode_CmdPlayAudioPlayer__Int32__UInt32(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdPlayAudioPlayer called on client.");
			return;
		}
		((ObjectMultPlayfield)obj).UserCode_CmdPlayAudioPlayer__Int32__UInt32(reader.ReadVarInt(), reader.ReadVarUInt());
	}

	protected void UserCode_RpcPlayAudioPlayer__Int32__UInt32(int clipNum, uint cameFromClient)
	{
		Agent agent = null;
		if (cameFromClient != 0U)
		{
			GameObject objectFromNetID = this.gc.GetObjectFromNetID(cameFromClient);
			if (objectFromNetID != null)
			{
				agent = objectFromNetID.GetComponent<Agent>();
			}
		}
		bool flag = false;
		if (agent != null && agent.localPlayer)
		{
			flag = true;
		}
		if (!this.gc.serverPlayer && !flag)
		{
			this.gc.audioHandler.Play(this.agent, this.gc.audioHandler.FindClipName(clipNum), 0U, true);
		}
	}

	protected static void InvokeUserCode_RpcPlayAudioPlayer__Int32__UInt32(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcPlayAudioPlayer called on server.");
			return;
		}
		((ObjectMultPlayfield)obj).UserCode_RpcPlayAudioPlayer__Int32__UInt32(reader.ReadVarInt(), reader.ReadVarUInt());
	}

	protected void UserCode_RpcPlayAudioObject__UInt32__Int32__UInt32(uint playfieldObjectID, int clipNum, uint cameFromClient)
	{
		Agent agent = null;
		if (cameFromClient != 0U)
		{
			GameObject objectFromNetID = this.gc.GetObjectFromNetID(cameFromClient);
			if (objectFromNetID != null)
			{
				agent = objectFromNetID.GetComponent<Agent>();
			}
		}
		bool flag = false;
		if (agent != null && agent.localPlayer)
		{
			flag = true;
		}
		if (!this.gc.serverPlayer && !flag)
		{
			GameObject objectFromNetID2 = this.gc.GetObjectFromNetID(playfieldObjectID);
			if (objectFromNetID2 != null)
			{
				PlayfieldObject component = objectFromNetID2.GetComponent<PlayfieldObject>();
				if (!component.dontPlayMultAudio)
				{
					this.gc.audioHandler.Play(component, this.gc.audioHandler.FindClipName(clipNum), 0U, true);
				}
			}
		}
	}

	protected static void InvokeUserCode_RpcPlayAudioObject__UInt32__Int32__UInt32(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcPlayAudioObject called on server.");
			return;
		}
		((ObjectMultPlayfield)obj).UserCode_RpcPlayAudioObject__UInt32__Int32__UInt32(reader.ReadVarUInt(), reader.ReadVarInt(), reader.ReadVarUInt());
	}

	protected void UserCode_CmdStopAudio__UInt32__Int32(uint playfieldObjectID, int clipNum)
	{
		GameObject objectFromNetID = this.gc.GetObjectFromNetID(playfieldObjectID);
		if (objectFromNetID != null)
		{
			PlayfieldObject component = objectFromNetID.GetComponent<PlayfieldObject>();
			this.gc.audioHandler.StopOnClients(component, this.gc.audioHandler.FindClipName(clipNum));
		}
	}

	protected static void InvokeUserCode_CmdStopAudio__UInt32__Int32(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdStopAudio called on client.");
			return;
		}
		((ObjectMultPlayfield)obj).UserCode_CmdStopAudio__UInt32__Int32(reader.ReadVarUInt(), reader.ReadVarInt());
	}

	protected void UserCode_RpcStopAudio__UInt32__Int32(uint playfieldObjectID, int clipNum)
	{
		if (!this.gc.serverPlayer)
		{
			GameObject objectFromNetID = this.gc.GetObjectFromNetID(playfieldObjectID);
			if (objectFromNetID != null)
			{
				PlayfieldObject component = objectFromNetID.GetComponent<PlayfieldObject>();
				this.gc.audioHandler.Stop(component, this.gc.audioHandler.FindClipName(clipNum));
			}
		}
	}

	protected static void InvokeUserCode_RpcStopAudio__UInt32__Int32(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcStopAudio called on server.");
			return;
		}
		((ObjectMultPlayfield)obj).UserCode_RpcStopAudio__UInt32__Int32(reader.ReadVarUInt(), reader.ReadVarInt());
	}

	protected void UserCode_CmdFadeAudio__UInt32__Int32(uint playfieldObjectID, int clipNum)
	{
		GameObject objectFromNetID = this.gc.GetObjectFromNetID(playfieldObjectID);
		if (objectFromNetID != null)
		{
			PlayfieldObject component = objectFromNetID.GetComponent<PlayfieldObject>();
			this.gc.audioHandler.FadeOnClients(component, this.gc.audioHandler.FindClipName(clipNum));
		}
	}

	protected static void InvokeUserCode_CmdFadeAudio__UInt32__Int32(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdFadeAudio called on client.");
			return;
		}
		((ObjectMultPlayfield)obj).UserCode_CmdFadeAudio__UInt32__Int32(reader.ReadVarUInt(), reader.ReadVarInt());
	}

	protected void UserCode_RpcFadeAudio__UInt32__Int32(uint playfieldObjectID, int clipNum)
	{
		if (!this.gc.serverPlayer)
		{
			GameObject objectFromNetID = this.gc.GetObjectFromNetID(playfieldObjectID);
			if (objectFromNetID != null)
			{
				PlayfieldObject component = objectFromNetID.GetComponent<PlayfieldObject>();
				this.gc.audioHandler.Fade(component, this.gc.audioHandler.FindClipName(clipNum));
			}
		}
	}

	protected static void InvokeUserCode_RpcFadeAudio__UInt32__Int32(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcFadeAudio called on server.");
			return;
		}
		((ObjectMultPlayfield)obj).UserCode_RpcFadeAudio__UInt32__Int32(reader.ReadVarUInt(), reader.ReadVarInt());
	}

	protected void UserCode_CmdSpawnParticleEffect__Byte__Vector2__Int32__Boolean(byte effectTypeByte, Vector2 particlePosition, int myAngle, bool doParent)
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

	protected static void InvokeUserCode_CmdSpawnParticleEffect__Byte__Vector2__Int32__Boolean(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSpawnParticleEffect called on client.");
			return;
		}
		((ObjectMultPlayfield)obj).UserCode_CmdSpawnParticleEffect__Byte__Vector2__Int32__Boolean(reader.ReadByte(), reader.ReadVector2(), reader.ReadVarInt(), reader.ReadBool());
	}

	protected void UserCode_RpcSpawnParticleEffect__Byte__Vector2__Int32__Boolean__UInt32(byte effectTypeByte, Vector2 particlePosition, int myAngle, bool doParent, uint cameFromClient)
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
			if (cameFromClient != 0U && particlePosition == Vector2.zero)
			{
				GameObject objectFromNetID = this.gc.GetObjectFromNetID(cameFromClient);
				if (objectFromNetID != null)
				{
					vector = objectFromNetID.transform.position;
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

	protected static void InvokeUserCode_RpcSpawnParticleEffect__Byte__Vector2__Int32__Boolean__UInt32(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSpawnParticleEffect called on server.");
			return;
		}
		((ObjectMultPlayfield)obj).UserCode_RpcSpawnParticleEffect__Byte__Vector2__Int32__Boolean__UInt32(reader.ReadByte(), reader.ReadVector2(), reader.ReadVarInt(), reader.ReadBool(), reader.ReadVarUInt());
	}

	protected void UserCode_RpcSpawnStateIndicator__Byte(byte indicatorTypeByte)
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

	protected static void InvokeUserCode_RpcSpawnStateIndicator__Byte(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSpawnStateIndicator called on server.");
			return;
		}
		((ObjectMultPlayfield)obj).UserCode_RpcSpawnStateIndicator__Byte(reader.ReadByte());
	}

	protected void UserCode_RpcStateIndicatorOff()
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

	protected static void InvokeUserCode_RpcStateIndicatorOff(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcStateIndicatorOff called on server.");
			return;
		}
		((ObjectMultPlayfield)obj).UserCode_RpcStateIndicatorOff();
	}

	protected void UserCode_CmdSpawnStatusText__String__String__String__UInt32__String__String(string textType, string myText, string textDB, uint cameFromClient, string extraText1, string extraText2)
	{
		this.gc.spawnerMain.SpawnStatusText(this.playfieldObject, textType, myText, textDB, cameFromClient, extraText1, extraText2);
	}

	protected static void InvokeUserCode_CmdSpawnStatusText__String__String__String__UInt32__String__String(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSpawnStatusText called on client.");
			return;
		}
		((ObjectMultPlayfield)obj).UserCode_CmdSpawnStatusText__String__String__String__UInt32__String__String(reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadVarUInt(), reader.ReadString(), reader.ReadString());
	}

	protected void UserCode_RpcSpawnStatusText__String__String__String__UInt32__String__String(string textType, string myText, string textDB, uint cameFromClient, string extraText1, string extraText2)
	{
		Agent agent = null;
		if (cameFromClient != 0U)
		{
			GameObject objectFromNetID = this.gc.GetObjectFromNetID(cameFromClient);
			if (objectFromNetID != null)
			{
				agent = objectFromNetID.GetComponent<Agent>();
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

	protected static void InvokeUserCode_RpcSpawnStatusText__String__String__String__UInt32__String__String(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSpawnStatusText called on server.");
			return;
		}
		((ObjectMultPlayfield)obj).UserCode_RpcSpawnStatusText__String__String__String__UInt32__String__String(reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadVarUInt(), reader.ReadString(), reader.ReadString());
	}

	protected void UserCode_CmdSetMultPos__UInt32__Vector2(uint myAgentID, Vector2 agentPos)
	{
		GameObject objectFromNetID = this.gc.GetObjectFromNetID(myAgentID);
		if (objectFromNetID != null)
		{
			Agent component = objectFromNetID.GetComponent<Agent>();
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

	protected static void InvokeUserCode_CmdSetMultPos__UInt32__Vector2(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSetMultPos called on client.");
			return;
		}
		((ObjectMultPlayfield)obj).UserCode_CmdSetMultPos__UInt32__Vector2(reader.ReadVarUInt(), reader.ReadVector2());
	}

	protected void UserCode_CmdSetMultPosAndAngle__UInt32__Vector2__Single(uint myAgentID, Vector2 agentPos, float rot)
	{
		GameObject objectFromNetID = this.gc.GetObjectFromNetID(myAgentID);
		if (objectFromNetID != null)
		{
			Agent component = objectFromNetID.GetComponent<Agent>();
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

	protected static void InvokeUserCode_CmdSetMultPosAndAngle__UInt32__Vector2__Single(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSetMultPosAndAngle called on client.");
			return;
		}
		((ObjectMultPlayfield)obj).UserCode_CmdSetMultPosAndAngle__UInt32__Vector2__Single(reader.ReadVarUInt(), reader.ReadVector2(), reader.ReadFloat());
	}

	protected void UserCode_CmdStopCombat__UInt32(uint myAgentID)
	{
		GameObject objectFromNetID = this.gc.GetObjectFromNetID(myAgentID);
		if (objectFromNetID != null)
		{
			Agent component = objectFromNetID.GetComponent<Agent>();
			if (component.mostRecentGoal == "Battle")
			{
				component.combat.clientSaysStop = true;
			}
		}
	}

	protected static void InvokeUserCode_CmdStopCombat__UInt32(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdStopCombat called on client.");
			return;
		}
		((ObjectMultPlayfield)obj).UserCode_CmdStopCombat__UInt32(reader.ReadVarUInt());
	}

	static ObjectMultPlayfield()
	{
		RemoteProcedureCalls.RegisterCommand(typeof(ObjectMultPlayfield), "System.Void ObjectMultPlayfield::CmdDestroyKeyItem(System.UInt32,System.String)", new RemoteCallDelegate(ObjectMultPlayfield.InvokeUserCode_CmdDestroyKeyItem__UInt32__String), true);
		RemoteProcedureCalls.RegisterCommand(typeof(ObjectMultPlayfield), "System.Void ObjectMultPlayfield::CmdDestroySlaveHelmetRemote(System.UInt32,System.Int32)", new RemoteCallDelegate(ObjectMultPlayfield.InvokeUserCode_CmdDestroySlaveHelmetRemote__UInt32__Int32), true);
		RemoteProcedureCalls.RegisterCommand(typeof(ObjectMultPlayfield), "System.Void ObjectMultPlayfield::CmdPlayAudioPlayer(System.Int32,System.UInt32)", new RemoteCallDelegate(ObjectMultPlayfield.InvokeUserCode_CmdPlayAudioPlayer__Int32__UInt32), true);
		RemoteProcedureCalls.RegisterCommand(typeof(ObjectMultPlayfield), "System.Void ObjectMultPlayfield::CmdStopAudio(System.UInt32,System.Int32)", new RemoteCallDelegate(ObjectMultPlayfield.InvokeUserCode_CmdStopAudio__UInt32__Int32), true);
		RemoteProcedureCalls.RegisterCommand(typeof(ObjectMultPlayfield), "System.Void ObjectMultPlayfield::CmdFadeAudio(System.UInt32,System.Int32)", new RemoteCallDelegate(ObjectMultPlayfield.InvokeUserCode_CmdFadeAudio__UInt32__Int32), true);
		RemoteProcedureCalls.RegisterCommand(typeof(ObjectMultPlayfield), "System.Void ObjectMultPlayfield::CmdSpawnParticleEffect(System.Byte,UnityEngine.Vector2,System.Int32,System.Boolean)", new RemoteCallDelegate(ObjectMultPlayfield.InvokeUserCode_CmdSpawnParticleEffect__Byte__Vector2__Int32__Boolean), true);
		RemoteProcedureCalls.RegisterCommand(typeof(ObjectMultPlayfield), "System.Void ObjectMultPlayfield::CmdSpawnStatusText(System.String,System.String,System.String,System.UInt32,System.String,System.String)", new RemoteCallDelegate(ObjectMultPlayfield.InvokeUserCode_CmdSpawnStatusText__String__String__String__UInt32__String__String), true);
		RemoteProcedureCalls.RegisterCommand(typeof(ObjectMultPlayfield), "System.Void ObjectMultPlayfield::CmdSetMultPos(System.UInt32,UnityEngine.Vector2)", new RemoteCallDelegate(ObjectMultPlayfield.InvokeUserCode_CmdSetMultPos__UInt32__Vector2), true);
		RemoteProcedureCalls.RegisterCommand(typeof(ObjectMultPlayfield), "System.Void ObjectMultPlayfield::CmdSetMultPosAndAngle(System.UInt32,UnityEngine.Vector2,System.Single)", new RemoteCallDelegate(ObjectMultPlayfield.InvokeUserCode_CmdSetMultPosAndAngle__UInt32__Vector2__Single), true);
		RemoteProcedureCalls.RegisterCommand(typeof(ObjectMultPlayfield), "System.Void ObjectMultPlayfield::CmdStopCombat(System.UInt32)", new RemoteCallDelegate(ObjectMultPlayfield.InvokeUserCode_CmdStopCombat__UInt32), true);
		RemoteProcedureCalls.RegisterRpc(typeof(ObjectMultPlayfield), "System.Void ObjectMultPlayfield::RpcDestroy(System.Boolean)", new RemoteCallDelegate(ObjectMultPlayfield.InvokeUserCode_RpcDestroy__Boolean));
		RemoteProcedureCalls.RegisterRpc(typeof(ObjectMultPlayfield), "System.Void ObjectMultPlayfield::RpcDestroyAtPosition(UnityEngine.Vector3,System.Boolean)", new RemoteCallDelegate(ObjectMultPlayfield.InvokeUserCode_RpcDestroyAtPosition__Vector3__Boolean));
		RemoteProcedureCalls.RegisterRpc(typeof(ObjectMultPlayfield), "System.Void ObjectMultPlayfield::RpcDisappearWarZoneSpecial()", new RemoteCallDelegate(ObjectMultPlayfield.InvokeUserCode_RpcDisappearWarZoneSpecial));
		RemoteProcedureCalls.RegisterRpc(typeof(ObjectMultPlayfield), "System.Void ObjectMultPlayfield::RpcDestroyKeyItem(System.UInt32,System.String)", new RemoteCallDelegate(ObjectMultPlayfield.InvokeUserCode_RpcDestroyKeyItem__UInt32__String));
		RemoteProcedureCalls.RegisterRpc(typeof(ObjectMultPlayfield), "System.Void ObjectMultPlayfield::RpcDestroySlaveHelmetRemote(System.UInt32,System.Int32)", new RemoteCallDelegate(ObjectMultPlayfield.InvokeUserCode_RpcDestroySlaveHelmetRemote__UInt32__Int32));
		RemoteProcedureCalls.RegisterRpc(typeof(ObjectMultPlayfield), "System.Void ObjectMultPlayfield::RpcPlayAudioPlayer(System.Int32,System.UInt32)", new RemoteCallDelegate(ObjectMultPlayfield.InvokeUserCode_RpcPlayAudioPlayer__Int32__UInt32));
		RemoteProcedureCalls.RegisterRpc(typeof(ObjectMultPlayfield), "System.Void ObjectMultPlayfield::RpcPlayAudioObject(System.UInt32,System.Int32,System.UInt32)", new RemoteCallDelegate(ObjectMultPlayfield.InvokeUserCode_RpcPlayAudioObject__UInt32__Int32__UInt32));
		RemoteProcedureCalls.RegisterRpc(typeof(ObjectMultPlayfield), "System.Void ObjectMultPlayfield::RpcStopAudio(System.UInt32,System.Int32)", new RemoteCallDelegate(ObjectMultPlayfield.InvokeUserCode_RpcStopAudio__UInt32__Int32));
		RemoteProcedureCalls.RegisterRpc(typeof(ObjectMultPlayfield), "System.Void ObjectMultPlayfield::RpcFadeAudio(System.UInt32,System.Int32)", new RemoteCallDelegate(ObjectMultPlayfield.InvokeUserCode_RpcFadeAudio__UInt32__Int32));
		RemoteProcedureCalls.RegisterRpc(typeof(ObjectMultPlayfield), "System.Void ObjectMultPlayfield::RpcSpawnParticleEffect(System.Byte,UnityEngine.Vector2,System.Int32,System.Boolean,System.UInt32)", new RemoteCallDelegate(ObjectMultPlayfield.InvokeUserCode_RpcSpawnParticleEffect__Byte__Vector2__Int32__Boolean__UInt32));
		RemoteProcedureCalls.RegisterRpc(typeof(ObjectMultPlayfield), "System.Void ObjectMultPlayfield::RpcSpawnStateIndicator(System.Byte)", new RemoteCallDelegate(ObjectMultPlayfield.InvokeUserCode_RpcSpawnStateIndicator__Byte));
		RemoteProcedureCalls.RegisterRpc(typeof(ObjectMultPlayfield), "System.Void ObjectMultPlayfield::RpcStateIndicatorOff()", new RemoteCallDelegate(ObjectMultPlayfield.InvokeUserCode_RpcStateIndicatorOff));
		RemoteProcedureCalls.RegisterRpc(typeof(ObjectMultPlayfield), "System.Void ObjectMultPlayfield::RpcSpawnStatusText(System.String,System.String,System.String,System.UInt32,System.String,System.String)", new RemoteCallDelegate(ObjectMultPlayfield.InvokeUserCode_RpcSpawnStatusText__String__String__String__UInt32__String__String));
	}
}
