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

	private List<NetworkVisibility> changedObjects = new List<NetworkVisibility>();

	private List<NetworkVisibility2> changedObjects2 = new List<NetworkVisibility2>();

	private float visUpdateTime;

	public Agent agent;

	public GameController gc;

	public List<ObjectReal> currentObjects = new List<ObjectReal>();

	public List<Agent> currentAgents = new List<Agent>();

	public List<Item> currentItems = new List<Item>();

	public List<Agent> currentPlayerAgents = new List<Agent>();

	public bool doRebuildPlayerAgents;

	public static List<NetworkConnection> primaryObserversList = new List<NetworkConnection>();

	public bool primaryObserversListDirty;

	private bool checkingBadConnectionAgain;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.agent = base.GetComponent<Agent>();
	}

	private void Update()
	{
		if (!NetworkServer.active || !this.gc.serverPlayer)
		{
			return;
		}
		if (Time.time * 1000f - this.visUpdateTime > this.visUpdateInterval)
		{
			if (!(this.agent == this.gc.playerAgent) || !(this.agent == base.GetComponent<Agent>()))
			{
				List<ObjectReal> list = new List<ObjectReal>();
				for (int i = 0; i < this.gc.objectRealListWithDestroyed.Count; i++)
				{
					if (this.gc.objectRealListWithDestroyed[i] != null && this.agent.readyForObjects && (Vector2.Distance(this.agent.tr.position, this.gc.objectRealListWithDestroyed[i].tr.position) < (float)this.visRadius || this.gc.objectRealListWithDestroyed[i].questObjectMarker != null || this.gc.objectRealListWithDestroyed[i].questChest || this.gc.objectRealListWithDestroyed[i].destroyableForQuest || this.gc.objectRealListWithDestroyed[i].importantToClient))
					{
						list.Add(this.gc.objectRealListWithDestroyed[i]);
					}
				}
				for (int j = 0; j < list.Count; j++)
				{
					if (!this.currentObjects.Contains(list[j]))
					{
						NetworkVisibility networkVisibility = list[j].networkVisibility;
						if (networkVisibility != null && base.connectionToClient != null)
						{
							networkVisibility.playersObserving.Add(base.connectionToClient);
							this.changedObjects.Add(networkVisibility);
						}
					}
				}
				for (int k = 0; k < this.currentObjects.Count; k++)
				{
					if (!list.Contains(this.currentObjects[k]) && this.currentObjects[k] != null)
					{
						NetworkVisibility networkVisibility2 = this.currentObjects[k].networkVisibility;
						if (networkVisibility2 != null && base.connectionToClient != null)
						{
							networkVisibility2.playersObserving.Remove(base.connectionToClient);
							this.changedObjects.Add(networkVisibility2);
						}
					}
				}
				List<Agent> list2 = new List<Agent>();
				for (int l = 0; l < this.gc.agentList.Count; l++)
				{
					if (this.gc.agentList[l] != null && this.agent.readyForObjects && (Vector2.Distance(this.agent.tr.position, this.gc.agentList[l].tr.position) < (float)this.visRadius || this.gc.agentList[l].questObjectMarker != null || this.gc.agentList[l].objectMult.hasQuestItem || this.gc.agentList[l].playerColor > 0 || this.gc.agentList[l].rescueForQuest != null || this.gc.agentList[l].killForQuest != null || this.gc.agentList[l].questGiverQuest != null || this.gc.agentList[l].questEnderQuest != null || this.gc.agentList[l].importantToClient))
					{
						list2.Add(this.gc.agentList[l]);
					}
				}
				for (int m = 0; m < list2.Count; m++)
				{
					if (!this.currentAgents.Contains(list2[m]))
					{
						NetworkVisibility networkVisibility3 = list2[m].networkVisibility;
						if (networkVisibility3 != null && base.connectionToClient != null && !networkVisibility3.isPlayer)
						{
							networkVisibility3.playersObserving.Add(base.connectionToClient);
							this.changedObjects.Add(networkVisibility3);
						}
					}
				}
				for (int n = 0; n < this.currentAgents.Count; n++)
				{
					if (!list2.Contains(this.currentAgents[n]) && this.currentAgents[n] != null && this.gc.agentList[n].playerColor == 0)
					{
						NetworkVisibility networkVisibility4 = this.currentAgents[n].networkVisibility;
						if (networkVisibility4 != null && base.connectionToClient != null && !networkVisibility4.isPlayer)
						{
							networkVisibility4.playersObserving.Remove(base.connectionToClient);
							this.changedObjects.Add(networkVisibility4);
						}
					}
				}
				List<Item> list3 = new List<Item>();
				for (int num = 0; num < this.gc.itemList.Count; num++)
				{
					if (this.gc.itemList[num] != null && this.agent.readyForObjects && (Vector2.Distance(this.agent.tr.position, this.gc.itemList[num].tr.position) < (float)this.visRadius || this.gc.itemList[num].questObjectMarker != null))
					{
						list3.Add(this.gc.itemList[num]);
					}
				}
				for (int num2 = 0; num2 < list3.Count; num2++)
				{
					if (!this.currentItems.Contains(list3[num2]))
					{
						NetworkVisibility networkVisibility5 = list3[num2].networkVisibility;
						if (networkVisibility5 != null && base.connectionToClient != null)
						{
							networkVisibility5.playersObserving.Add(base.connectionToClient);
							this.changedObjects.Add(networkVisibility5);
						}
					}
				}
				for (int num3 = 0; num3 < this.currentItems.Count; num3++)
				{
					if (!list3.Contains(this.currentItems[num3]) && this.currentItems[num3] != null)
					{
						NetworkVisibility networkVisibility6 = this.currentItems[num3].networkVisibility;
						if (networkVisibility6 != null && base.connectionToClient != null)
						{
							networkVisibility6.playersObserving.Remove(base.connectionToClient);
							this.changedObjects.Add(networkVisibility6);
						}
					}
				}
				this.currentObjects.Clear();
				this.currentObjects = list;
				this.currentAgents.Clear();
				this.currentAgents = list2;
				this.currentItems.Clear();
				this.currentItems = list3;
				this.RebuildChangedObjects();
			}
			if (this.agent.networkIdentity.observers.Count > 0)
			{
				NetworkVisibility networkVisibility7 = this.agent.networkVisibility;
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
						base.StartCoroutine(this.CheckBadConnectionAgain(networkVisibility7, networkConnection));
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
							base.StartCoroutine(this.CheckBadConnectionAgain(networkVisibility7, networkConnection));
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
						networkVisibility7.playersObserving.Add(NetworkVisibilityPlayer.primaryObserversList[num4]);
					}
					for (int num5 = 0; num5 < this.gc.playerAgentList.Count; num5++)
					{
						this.gc.playerAgentList[num5].networkVisibilityPlayer.primaryObserversListDirty = true;
					}
					networkVisibility7.networkIdentity.RebuildObservers(false);
				}
				this.doRebuildPlayerAgents = false;
				networkVisibility7.playersObserving.Clear();
				this.primaryObserversListDirty = false;
			}
			this.visUpdateTime = Time.time * 1000f;
		}
	}

	private IEnumerator CheckBadConnectionAgain(NetworkVisibility net2, NetworkConnection netConnection)
	{
		if (!this.checkingBadConnectionAgain)
		{
			this.checkingBadConnectionAgain = true;
			yield return new WaitForSeconds(1f);
			foreach (NetworkConnection networkConnection in this.agent.networkIdentity.observers)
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
								agent.networkVisibility.playersObserving.Add(NetworkVisibilityPlayer.primaryObserversList[i]);
							}
							agent.networkIdentity.RebuildObservers(false);
						}
					}
				}
			}
			this.checkingBadConnectionAgain = false;
		}
		yield break;
	}

	private void RebuildChangedObjects()
	{
		foreach (NetworkVisibility networkVisibility in this.changedObjects)
		{
			networkVisibility.networkIdentity.RebuildObservers(false);
		}
		this.changedObjects.Clear();
	}

	public void HasEntered(Collider2D col)
	{
		if (col.transform.parent == null)
		{
			return;
		}
		NetworkVisibility component = col.transform.parent.GetComponent<NetworkVisibility>();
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
		NetworkVisibility component = col.transform.parent.GetComponent<NetworkVisibility>();
		if (component != null && base.connectionToClient != null)
		{
			component.playersObserving.Remove(base.connectionToClient);
			this.changedObjects.Add(component);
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
