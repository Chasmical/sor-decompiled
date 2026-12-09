using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

[RequireComponent(typeof(CircleCollider2D))]
public class NetworkVisibilityPlayer : NetworkBehaviour
{
	[SerializeField]
	private int visRadius = 18;

	[SerializeField]
	private float visUpdateInterval = 1000f;

	private CircleCollider2D myCollider;

	private List<ObjectMultPlayfield> changedObjects = new List<ObjectMultPlayfield>();

	private List<ObjectMultPlayfield> changedObjects2 = new List<ObjectMultPlayfield>();

	private float visUpdateTime;

	public Agent agent;

	public GameController gc;

	public List<ObjectReal> currentObjects = new List<ObjectReal>();

	public List<Agent> currentAgents = new List<Agent>();

	public List<Item> currentItems = new List<Item>();

	public List<Agent> currentPlayerAgents = new List<Agent>();

	public List<int> currentObjectIDs = new List<int>();

	public List<int> currentAgentIDs = new List<int>();

	public List<int> currentItemIDs = new List<int>();

	public bool doRebuildPlayerAgents;

	public static List<NetworkConnection> primaryObserversList = new List<NetworkConnection>();

	public bool primaryObserversListDirty;

	public bool doRefresh;

	private bool checkingBadConnectionAgain;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.agent = base.GetComponent<Agent>();
		this.doRefresh = true;
	}

	public void RefreshAll()
	{
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			if (this.gc.multTesting)
			{
				this.gc.playerAgentList[i].networkVisibilityPlayer.doRefresh = true;
			}
			else
			{
				this.gc.playerAgentList[i].objectMultAgent.doRefresh = true;
			}
		}
	}

	private void Update()
	{
		if (!NetworkServer.active || !this.gc.serverPlayer || !this.gc.loadCompleteEarly)
		{
			return;
		}
		if (Time.time * 1000f - this.visUpdateTime > this.visUpdateInterval)
		{
			if ((!(this.agent == this.gc.playerAgent) || !(this.agent == base.GetComponent<Agent>())) && this.agent.readyForObjects && this.doRefresh)
			{
				this.doRefresh = false;
				List<ObjectReal> list = new List<ObjectReal>();
				List<int> list2 = new List<int>();
				for (int i = 0; i < this.gc.objectRealListWithDestroyed.Count; i++)
				{
					if (this.gc.objectRealListWithDestroyed[i] != null && this.agent.readyForObjects)
					{
						list.Add(this.gc.objectRealListWithDestroyed[i]);
						list2.Add(this.gc.objectRealListWithDestroyed[i].UID);
					}
				}
				for (int j = 0; j < list.Count; j++)
				{
					if (!this.currentObjectIDs.Contains(list[j].UID))
					{
						ObjectMultPlayfield objectMultPlayfield = list[j].objectMultPlayfield;
						if (objectMultPlayfield != null && base.connectionToClient != null)
						{
							objectMultPlayfield.playersObserving.Add(base.connectionToClient);
							this.changedObjects.Add(objectMultPlayfield);
						}
					}
				}
				for (int k = 0; k < this.currentObjects.Count; k++)
				{
					if (!list2.Contains(this.currentObjectIDs[k]) && this.currentObjects[k] != null)
					{
						ObjectMultPlayfield objectMultPlayfield2 = this.currentObjects[k].objectMultPlayfield;
						if (objectMultPlayfield2 != null && base.connectionToClient != null)
						{
							objectMultPlayfield2.playersObserving.Remove(base.connectionToClient);
						}
					}
				}
				List<Agent> list3 = new List<Agent>();
				List<int> list4 = new List<int>();
				for (int l = 0; l < this.gc.agentList.Count; l++)
				{
					if (this.gc.agentList[l] != null && this.agent.readyForObjects && !this.gc.agentList[l].objectAgent)
					{
						list3.Add(this.gc.agentList[l]);
						list4.Add(this.gc.agentList[l].UID);
					}
				}
				for (int m = 0; m < list3.Count; m++)
				{
					if (!this.currentAgentIDs.Contains(list4[m]))
					{
						ObjectMultPlayfield objectMultPlayfield3 = list3[m].objectMultPlayfield;
						if (objectMultPlayfield3 != null && base.connectionToClient != null && !objectMultPlayfield3.isPlayer)
						{
							objectMultPlayfield3.playersObserving.Add(base.connectionToClient);
							this.changedObjects.Add(objectMultPlayfield3);
						}
					}
				}
				for (int n = 0; n < this.currentAgents.Count; n++)
				{
					if (!list4.Contains(this.currentAgentIDs[n]) && this.currentAgents[n] != null && this.currentAgents[n].playerColor == 0)
					{
						ObjectMultPlayfield objectMultPlayfield4 = this.currentAgents[n].objectMultPlayfield;
						if (objectMultPlayfield4 != null && base.connectionToClient != null && !objectMultPlayfield4.isPlayer)
						{
							objectMultPlayfield4.playersObserving.Remove(base.connectionToClient);
						}
					}
				}
				List<Item> list5 = new List<Item>();
				List<int> list6 = new List<int>();
				for (int num = 0; num < this.gc.itemList.Count; num++)
				{
					list5.Add(this.gc.itemList[num]);
					list6.Add(this.gc.itemList[num].UID);
				}
				for (int num2 = 0; num2 < list5.Count; num2++)
				{
					if (!this.currentItemIDs.Contains(list6[num2]))
					{
						ObjectMultPlayfield objectMultPlayfield5 = list5[num2].objectMultPlayfield;
						if (objectMultPlayfield5 != null && base.connectionToClient != null)
						{
							objectMultPlayfield5.playersObserving.Add(base.connectionToClient);
							this.changedObjects.Add(objectMultPlayfield5);
						}
					}
				}
				for (int num3 = 0; num3 < this.currentItems.Count; num3++)
				{
					if (!list6.Contains(this.currentItemIDs[num3]) && this.currentItems[num3] != null)
					{
						ObjectMultPlayfield objectMultPlayfield6 = this.currentItems[num3].objectMultPlayfield;
						if (objectMultPlayfield6 != null && base.connectionToClient != null)
						{
							objectMultPlayfield6.playersObserving.Remove(base.connectionToClient);
						}
					}
				}
				this.currentObjects.Clear();
				this.currentObjects = list;
				this.currentObjectIDs.Clear();
				this.currentObjectIDs = list2;
				this.currentAgents.Clear();
				this.currentAgents = list3;
				this.currentAgentIDs.Clear();
				this.currentAgentIDs = list4;
				this.currentItems.Clear();
				this.currentItems = list5;
				this.currentItemIDs.Clear();
				this.currentItemIDs = list6;
				this.RebuildChangedObjects();
			}
			try
			{
				if (this.agent.networkIdentity.observers.Count > 0)
				{
					ObjectMultPlayfield objectMultPlayfield7 = this.agent.objectMultPlayfield;
					foreach (NetworkConnection networkConnection in this.agent.networkIdentity.observers)
					{
						if (!NetworkVisibilityPlayer.primaryObserversList.Contains(networkConnection))
						{
							NetworkVisibilityPlayer.primaryObserversList.Add(networkConnection);
							this.doRebuildPlayerAgents = true;
						}
						if (networkConnection.playerControllers == null)
						{
							Debug.Log("NetConnection Null");
							base.StartCoroutine(this.CheckBadConnectionAgain(objectMultPlayfield7, networkConnection));
							NetworkVisibilityPlayer.primaryObserversList.Remove(networkConnection);
							this.doRebuildPlayerAgents = true;
						}
						else
						{
							bool flag = false;
							if (networkConnection.playerControllers != null && networkConnection.playerControllers.Count == 0)
							{
								flag = true;
							}
							if (!flag && networkConnection.clientOwnedObjects != null && networkConnection.clientOwnedObjects.Count == 0)
							{
								flag = true;
							}
							if (flag)
							{
								Debug.Log("PlayerController 0 on Connection");
								base.StartCoroutine(this.CheckBadConnectionAgain(objectMultPlayfield7, networkConnection));
							}
						}
					}
					if (this.doRebuildPlayerAgents)
					{
						Debug.Log(string.Concat(new object[]
						{
							"RebuildPlayerAgent ",
							base.name,
							" - ",
							NetworkVisibilityPlayer.primaryObserversList.Count
						}));
						for (int num4 = 0; num4 < NetworkVisibilityPlayer.primaryObserversList.Count; num4++)
						{
							objectMultPlayfield7.playersObserving.Add(NetworkVisibilityPlayer.primaryObserversList[num4]);
							for (int num5 = 0; num5 < this.gc.agentList.Count; num5++)
							{
								if (this.gc.agentList[num5] != null && !this.gc.agentList[num5].objectAgent && !this.gc.agentList[num5].objectMultPlayfield.playersObserving.Contains(NetworkVisibilityPlayer.primaryObserversList[num4]))
								{
									this.gc.agentList[num5].objectMultPlayfield.playersObserving.Add(NetworkVisibilityPlayer.primaryObserversList[num4]);
								}
							}
							for (int num6 = 0; num6 < this.gc.objectRealListWithDestroyed.Count; num6++)
							{
								if (this.gc.objectRealListWithDestroyed[num6] != null && !this.gc.objectRealListWithDestroyed[num6].objectMultPlayfield.playersObserving.Contains(NetworkVisibilityPlayer.primaryObserversList[num4]))
								{
									this.gc.objectRealListWithDestroyed[num6].objectMultPlayfield.playersObserving.Add(NetworkVisibilityPlayer.primaryObserversList[num4]);
								}
							}
							for (int num7 = 0; num7 < this.gc.itemList.Count; num7++)
							{
								if (this.gc.itemList[num7] != null && !this.gc.itemList[num7].objectMultPlayfield.playersObserving.Contains(NetworkVisibilityPlayer.primaryObserversList[num4]))
								{
									this.gc.itemList[num7].objectMultPlayfield.playersObserving.Add(NetworkVisibilityPlayer.primaryObserversList[num4]);
								}
							}
						}
						for (int num8 = 0; num8 < this.gc.playerAgentList.Count; num8++)
						{
							if (this.gc.multTesting)
							{
								this.gc.playerAgentList[num8].networkVisibilityPlayer.primaryObserversListDirty = true;
							}
							else
							{
								this.gc.playerAgentList[num8].objectMultAgent.primaryObserversListDirty = true;
							}
						}
						objectMultPlayfield7.networkIdentity.RebuildObservers(false);
					}
					this.doRebuildPlayerAgents = false;
					objectMultPlayfield7.playersObserving.Clear();
					this.primaryObserversListDirty = false;
				}
			}
			catch
			{
			}
			this.visUpdateTime = Time.time * 1000f;
		}
	}

	private IEnumerator CheckBadConnectionAgain(ObjectMultPlayfield net2, NetworkConnection netConnection)
	{
		if (!this.checkingBadConnectionAgain)
		{
			this.checkingBadConnectionAgain = true;
			yield return new WaitForSeconds(1f);
			foreach (NetworkConnection networkConnection in this.agent.networkIdentity.observers)
			{
				try
				{
					if ((networkConnection.playerControllers.Count == 0 || networkConnection.clientOwnedObjects.Count == 0) && net2 != null && netConnection != null)
					{
						Debug.Log("Removed PlayerController 0 Connection");
						if (NetworkVisibilityPlayer.primaryObserversList.Contains(netConnection))
						{
							NetworkVisibilityPlayer.primaryObserversList.Remove(netConnection);
							foreach (Agent agent in this.gc.playerAgentList)
							{
								for (int i = 0; i < NetworkVisibilityPlayer.primaryObserversList.Count; i++)
								{
									agent.objectMultPlayfield.playersObserving.Add(NetworkVisibilityPlayer.primaryObserversList[i]);
								}
								agent.networkIdentity.RebuildObservers(false);
							}
						}
					}
				}
				catch
				{
					Debug.LogError("CheckBadConnectionAgain Error - " + networkConnection);
				}
			}
			this.checkingBadConnectionAgain = false;
		}
		yield break;
	}

	private void RebuildChangedObjects()
	{
		foreach (ObjectMultPlayfield objectMultPlayfield in this.changedObjects)
		{
			objectMultPlayfield.networkIdentity.RebuildObservers(false);
		}
		this.changedObjects.Clear();
	}

	public void HasEntered(Collider2D col)
	{
		if (col.transform.parent == null)
		{
			return;
		}
		ObjectMultPlayfield component = col.transform.parent.GetComponent<ObjectMultPlayfield>();
		if (component != null && base.connectionToClient != null)
		{
			component.playersObserving.Add(base.connectionToClient);
			this.changedObjects.Add(component);
		}
	}

	public void HasExited(Collider2D col)
	{
		if (col.transform.parent == null)
		{
			return;
		}
		ObjectMultPlayfield component = col.transform.parent.GetComponent<ObjectMultPlayfield>();
		if (component != null && base.connectionToClient != null)
		{
			component.playersObserving.Remove(base.connectionToClient);
		}
	}

	public void SetVisualRadius(int radius)
	{
		this.visRadius = radius;
		this.myCollider.radius = (float)radius;
	}

	public void SetUpdateInterval(float interval)
	{
		this.visUpdateInterval = interval;
	}

	private void UNetVersion()
	{
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag;
		return flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
	}
}
