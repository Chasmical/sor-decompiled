using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractionHelper : MonoBehaviour
{
	private GameController gc;

	private Agent agent;

	public Transform tr;

	public GameObject go;

	public GameObject interactionObject;

	public GameObject previousInteractionObject;

	public Agent interactionAgent;

	public ObjectReal interactionObjectReal;

	public Item interactionItem;

	public bool interactingFar;

	public bool interactingCounter;

	public BoxCollider2D boxCollider2D;

	public bool justThrewItem;

	public Vector2 previousAgentPos;

	public GameObject highlightedObject;

	public bool clientInteracting;

	public float interactingLimbo;

	public List<ObjectReal> doorStuckList = new List<ObjectReal>();

	public ObjectReal doorStuck;

	public float doorStuckDist;

	public bool justStartedInteracting;

	private Coroutine refreshMeCoroutine;

	public List<GameObject> TriggerList = new List<GameObject>();

	public List<GameObject> UpdatedTriggerList = new List<GameObject>();

	private float highestDistanceObject = 1000f;

	public GameObject closestObject;

	private float highestDistanceItem = 1000f;

	public GameObject closestItem;

	private bool doRefresh;

	private List<GameObject> triggerListRemovals = new List<GameObject>();

	private Vector2 previousFixedPos;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.tr = base.transform;
		this.go = base.gameObject;
		this.boxCollider2D = base.GetComponent<BoxCollider2D>();
		this.agent = base.transform.parent.GetComponent<Agent>();
		this.doorStuckDist = 9999f;
	}

	public void RevertAllVars()
	{
		this.TriggerList.Clear();
		this.UpdatedTriggerList.Clear();
		this.interactionObject = null;
		this.previousInteractionObject = null;
		this.interactionAgent = null;
		this.interactionObjectReal = null;
		this.interactionItem = null;
		this.interactingFar = false;
		this.interactingCounter = false;
		this.justThrewItem = false;
		this.previousAgentPos = Vector2.zero;
		this.highlightedObject = null;
		this.clientInteracting = false;
		this.interactingLimbo = 0f;
		this.highestDistanceObject = 1000f;
		this.closestObject = null;
		this.highestDistanceItem = 1000f;
		this.closestItem = null;
		this.doRefresh = false;
		this.doorStuck = null;
		this.doorStuckDist = 9999f;
		this.doorStuckList.Clear();
	}

	public void EnterRange(GameObject myObject)
	{
		if (!this.gc.loadComplete)
		{
			return;
		}
		if (myObject.CompareTag("AgentSprite"))
		{
			myObject = myObject.GetComponent<AgentColliderBox>().objectSprite.go;
		}
		for (int i = 0; i < this.TriggerList.Count; i++)
		{
			if (this.TriggerList[i] == myObject)
			{
				return;
			}
		}
		if (myObject.CompareTag("ObjectRealSprite") || myObject.CompareTag("AgentSprite") || myObject.CompareTag("ItemImage"))
		{
			bool flag = true;
			if (myObject.CompareTag("AgentSprite"))
			{
				if (this.tr.parent.gameObject == myObject.GetComponent<ObjectSprite>().agent.go)
				{
					flag = false;
				}
				else if (myObject.GetComponent<ObjectSprite>().agent.inCombat)
				{
					flag = false;
				}
			}
			if (flag)
			{
				this.TriggerList.Add(myObject);
				if (this.agent.bigCollider && !this.agent.shrunk && myObject.CompareTag("ObjectRealSprite"))
				{
					try
					{
						ObjectReal objectReal = myObject.GetComponent<ObjectSprite>().objectReal;
						if (objectReal.isDoor || objectReal.isWindow)
						{
							float num = Vector2.Distance(this.tr.position, objectReal.tr.position);
							this.doorStuckList.Add(objectReal);
							if (num < this.doorStuckDist)
							{
								this.doorStuck = objectReal;
								this.doorStuckDist = num;
							}
						}
					}
					catch
					{
					}
				}
			}
		}
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		if (this.doRefresh)
		{
			this.EnterDetails(other);
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		this.EnterDetails(other);
	}

	private void EnterDetails(Collider2D other)
	{
		this.EnterRange(other.gameObject);
		if (this.agent.isPlayer > 0 && !this.agent.dead && this.TriggerList.Count > 0 && !this.agent.ghost && !this.agent.chargingForward && !this.agent.frozen && !this.agent.disappeared && this.agent.challengedToFight == 0 && this.gc.loadComplete)
		{
			this.closestObject = null;
			this.closestItem = null;
			this.highestDistanceItem = 1000f;
			this.highestDistanceObject = 1000f;
			bool flag = false;
			bool flag2 = false;
			for (int i = 0; i < this.TriggerList.Count; i++)
			{
				GameObject gameObject = this.TriggerList[i];
				if (gameObject != null)
				{
					if (gameObject.CompareTag("AgentSprite") || gameObject.CompareTag("ObjectRealSprite"))
					{
						float num = Vector2.Distance(this.agent.tr.position, gameObject.transform.position);
						ObjectReal objectReal = null;
						Agent agent = null;
						bool flag3 = false;
						try
						{
							if (gameObject.CompareTag("ObjectRealSprite"))
							{
								if (this.interactionObject == gameObject && this.interactionObjectReal != null)
								{
									objectReal = this.interactionObjectReal;
								}
								else
								{
									objectReal = gameObject.transform.parent.GetComponent<ObjectReal>();
									if (objectReal == null)
									{
										objectReal = gameObject.transform.parent.transform.parent.GetComponent<ObjectReal>();
									}
								}
								if (!flag && !objectReal.lowInteractionPriority)
								{
									flag3 = true;
									if (objectReal.interactable && !this.agent.mindControlling)
									{
										flag = true;
										try
										{
											if (objectReal.objectName == "Counter" || objectReal.objectName == "Bars")
											{
												flag = this.canInteractCounter(objectReal);
												flag3 = flag;
												if (!flag)
												{
													num = 1000f;
												}
											}
										}
										catch
										{
											string text = "InteractionHelper Error 8-x ";
											GameObject gameObject2 = gameObject;
											string text2 = ((gameObject2 != null) ? gameObject2.ToString() : null);
											string text3 = " - ";
											ObjectReal objectReal2 = objectReal;
											Debug.LogError(text + text2 + text3 + ((objectReal2 != null) ? objectReal2.ToString() : null));
										}
									}
								}
							}
						}
						catch
						{
						}
						try
						{
							if (gameObject.CompareTag("AgentSprite"))
							{
								if (this.interactionAgent == gameObject && this.interactionAgent != null)
								{
									agent = this.interactionAgent;
								}
								else
								{
									agent = gameObject.GetComponent<ObjectSprite>().agent;
								}
								if ((agent.isPlayer != 0 || agent.employer == this.agent) && !agent.ghost && (!agent.oma.bodyGuarded || !this.agent.statusEffects.hasTrait("Bodyguard")) && agent.jobCode != jobType.GoHere)
								{
									agent.lowInteractionPriority = true;
								}
								else
								{
									agent.lowInteractionPriority = false;
								}
								if (agent.dead && (!agent.oma.bodyGuarded || !this.agent.statusEffects.hasTrait("Bodyguard")))
								{
									agent.lowInteractionPriority = true;
								}
								if (!flag && !agent.lowInteractionPriority)
								{
									flag3 = true;
									flag = true;
								}
							}
						}
						catch
						{
							Debug.LogError("InteractionHelper Error 2");
						}
						if (num >= this.highestDistanceObject && !flag3 && !flag2)
						{
							goto IL_068F;
						}
						bool flag4 = true;
						try
						{
							if (gameObject.CompareTag("ObjectRealSprite") && objectReal != null)
							{
								if (!objectReal.interactable || objectReal.fire != null || objectReal.tempNoInteractions)
								{
									flag4 = false;
								}
								if (this.agent.oma.hidden)
								{
									flag4 = false;
								}
								if (!objectReal.objectMeshRenderer.enabled)
								{
									num = 1000f;
									if (this.closestObject != null)
									{
										flag4 = false;
									}
								}
								if ((objectReal.isWindow || objectReal.isDoor) && objectReal.destroyed)
								{
									flag4 = false;
								}
								if (flag && objectReal.lowInteractionPriority)
								{
									flag4 = false;
								}
								if (flag4)
								{
									if (this.interactionObject != gameObject && !this.agent.movement.HasLOSObject360(objectReal) && objectReal.objectName != "Door" && objectReal.objectName != "Counter")
									{
										flag4 = false;
									}
									flag3 = false;
									if (objectReal.objectName == "Counter")
									{
										flag2 = false;
									}
									if (flag2)
									{
										this.closestItem = null;
										flag2 = false;
									}
								}
							}
						}
						catch
						{
							Debug.LogError("InteractionHelper Error 3");
						}
						try
						{
							if ((gameObject.CompareTag("AgentSprite") || flag2) && agent != null)
							{
								if (agent.dead && (!agent.oma.bodyGuarded || !this.agent.statusEffects.hasTrait("Bodyguard")))
								{
									flag4 = false;
								}
								else if (this.interactionAgent != agent && !this.agent.movement.HasLOSObject360(agent) && !agent.ghost)
								{
									flag4 = false;
								}
								if (flag && agent.lowInteractionPriority)
								{
									flag4 = false;
								}
							}
							if (flag4)
							{
								this.highestDistanceObject = num;
								this.closestObject = gameObject;
								if (flag2)
								{
									this.closestItem = null;
									flag2 = false;
								}
							}
							goto IL_068F;
						}
						catch
						{
							Debug.LogError("InteractionHelper Error 4");
							goto IL_068F;
						}
					}
					if (gameObject.CompareTag("ItemImage"))
					{
						try
						{
							Item component;
							if (this.interactionObject == gameObject && this.interactionItem != null)
							{
								component = this.interactionItem;
							}
							else
							{
								component = gameObject.transform.parent.GetComponent<Item>();
							}
							float num2 = Vector2.Distance(this.agent.tr.position, component.tr.position);
							if (this.agent.inventory.QuestItemCheck(component.itemName))
							{
								num2 = 0f;
							}
							if (num2 < this.highestDistanceItem && component.interactable && component.invItem.itemType != "NonItem")
							{
								bool flag5 = true;
								if (this.interactionItem != component && !this.agent.movement.HasLOSItemInteract(component))
								{
									flag5 = false;
								}
								if (!this.agent.inventory.hasEmptySlotForItem(component.invItem))
								{
									if (this.closestItem != null || flag)
									{
										flag5 = false;
									}
									else
									{
										flag2 = true;
									}
								}
								else
								{
									flag2 = false;
								}
								if (flag5)
								{
									this.highestDistanceItem = num2;
									this.closestItem = gameObject;
								}
							}
						}
						catch
						{
							Debug.LogError("InteractionHelper Error 5");
						}
					}
				}
				IL_068F:;
			}
			for (int j = 0; j < this.TriggerList.Count; j++)
			{
				GameObject gameObject3 = this.TriggerList[j];
				if (gameObject3 != null)
				{
					if (gameObject3 == this.closestItem)
					{
						try
						{
							if (this.interactionItem != null)
							{
								if (this.agent.localPlayer && !this.interactionItem.cantPickUp && this.interactionItem.objectSprite.curShader[this.agent.isPlayer - 1] != "Normal")
								{
									if (!this.gc.cinematic)
									{
										this.interactionItem.objectSprite.SetHighlight("Normal", this.agent);
									}
									this.highlightedObject = this.interactionItem.go;
								}
							}
							else
							{
								bool flag6 = true;
								ObjectSprite component2 = gameObject3.GetComponent<ObjectSprite>();
								Item item = component2.item;
								if (item != null && item.cantPickUp)
								{
									flag6 = false;
								}
								if (flag6)
								{
									if (!this.gc.cinematic)
									{
										component2.SetHighlight("Normal", this.agent);
									}
									this.highlightedObject = gameObject3;
								}
							}
							goto IL_0D35;
						}
						catch
						{
							Debug.LogError("InteractionHelper Error 6");
							goto IL_0D35;
						}
					}
					bool flag7 = true;
					if (gameObject3.CompareTag("AgentSprite"))
					{
						try
						{
							Agent agent2;
							if (this.interactionAgent != null)
							{
								agent2 = this.interactionAgent;
							}
							else
							{
								agent2 = gameObject3.GetComponent<ObjectSprite>().agent;
							}
							if (!agent2.dead || !agent2.oma.bodyGuarded || !this.agent.statusEffects.hasTrait("Bodyguard"))
							{
								if (agent2.brain.Goals.Count > 0 || agent2.oma.mindControlled)
								{
									relStatus relCode = agent2.relationships.GetRelCode(this.agent);
									if (agent2.dead || (agent2.mostRecentGoalCode == goalType.Battle && agent2.questGiverQuest == null) || (agent2.mostRecentGoalCode == goalType.Flee && agent2.questGiverQuest == null && relCode != relStatus.Aligned) || (agent2.mostRecentGoalCode == goalType.FleeDanger && agent2.questGiverQuest == null && relCode != relStatus.Aligned) || (agent2.mostRecentGoalCode == goalType.WalkToExit || (relCode == relStatus.Hostile && agent2.isPlayer == 0 && !agent2.mechEmpty)) || (agent2.canWarn != null && !agent2.gangLeader && !agent2.copBot && !agent2.oma.mindControlled && !this.agent.statusEffects.hasTrait("Mugger") && !this.agent.statusEffects.hasTrait("Mugger2")) || agent2.frozen || agent2.dizzy || agent2.electrocuted || agent2.listeningToAgentsJoke != null || agent2.isOperating || agent2.disappeared || agent2.oma.hidden || agent2.challengedToFight != 0)
									{
										flag7 = false;
									}
								}
								else
								{
									flag7 = false;
								}
							}
						}
						catch
						{
							Debug.LogError("InteractionHelper Error 7");
						}
					}
					if (gameObject3 == this.closestObject && this.closestItem == null && flag7)
					{
						PlayfieldObject playfieldObject = null;
						try
						{
							if (this.interactionAgent != null)
							{
								playfieldObject = this.interactionAgent;
							}
							else if (this.interactionObjectReal != null)
							{
								playfieldObject = this.interactionObjectReal;
							}
							else if (this.interactionItem != null)
							{
								playfieldObject = this.interactionItem;
							}
							else
							{
								playfieldObject = gameObject3.transform.parent.GetComponent<PlayfieldObject>();
							}
							if (playfieldObject == null)
							{
								playfieldObject = gameObject3.GetComponent<ObjectSprite>().playFieldObject;
							}
						}
						catch
						{
							string text4 = "InteractionHelper Error 8-1 ";
							GameObject gameObject4 = gameObject3;
							string text5 = ((gameObject4 != null) ? gameObject4.ToString() : null);
							string text6 = " - ";
							PlayfieldObject playfieldObject2 = playfieldObject;
							Debug.LogError(text4 + text5 + text6 + ((playfieldObject2 != null) ? playfieldObject2.ToString() : null));
						}
						bool flag8 = true;
						try
						{
							if (playfieldObject.objectName == "Counter" || playfieldObject.objectName == "Bars")
							{
								flag8 = this.canInteractCounter(playfieldObject);
							}
						}
						catch
						{
							string text7 = "InteractionHelper Error 8-2 ";
							GameObject gameObject5 = gameObject3;
							string text8 = ((gameObject5 != null) ? gameObject5.ToString() : null);
							string text9 = " - ";
							PlayfieldObject playfieldObject3 = playfieldObject;
							Debug.LogError(text7 + text8 + text9 + ((playfieldObject3 != null) ? playfieldObject3.ToString() : null));
						}
						try
						{
							if (this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode)
							{
								Agent agent3 = null;
								if (this.interactionAgent != null)
								{
									agent3 = this.interactionAgent;
								}
								else
								{
									try
									{
										agent3 = gameObject3.GetComponent<ObjectSprite>().agent;
									}
									catch
									{
									}
								}
								if (agent3 != null && agent3.isPlayer > 0 && !agent3.ghost)
								{
									flag8 = false;
								}
							}
						}
						catch
						{
							string text10 = "InteractionHelper Error 8-3 ";
							GameObject gameObject6 = gameObject3;
							string text11 = ((gameObject6 != null) ? gameObject6.ToString() : null);
							string text12 = " - ";
							PlayfieldObject playfieldObject4 = playfieldObject;
							Debug.LogError(text10 + text11 + text12 + ((playfieldObject4 != null) ? playfieldObject4.ToString() : null));
						}
						try
						{
							if (this.agent.localPlayer && (playfieldObject.interactable && !playfieldObject.tempNoInteractions && flag8) && playfieldObject.interactingAgent == null && playfieldObject.objectSprite.curShader[this.agent.isPlayer - 1] != "Normal" && playfieldObject.commander == null && !playfieldObject.someoneInteracting)
							{
								if (!this.gc.cinematic)
								{
									playfieldObject.objectSprite.SetHighlight("Normal", this.agent);
								}
								this.highlightedObject = playfieldObject.go;
							}
							goto IL_0D35;
						}
						catch
						{
							string text13 = "InteractionHelper Error 8-4 ";
							GameObject gameObject7 = gameObject3;
							string text14 = ((gameObject7 != null) ? gameObject7.ToString() : null);
							string text15 = " - ";
							PlayfieldObject playfieldObject5 = playfieldObject;
							Debug.LogError(text13 + text14 + text15 + ((playfieldObject5 != null) ? playfieldObject5.ToString() : null));
							goto IL_0D35;
						}
					}
					try
					{
						PlayfieldObject playfieldObject6;
						if (this.interactionAgent != null)
						{
							playfieldObject6 = this.interactionAgent;
						}
						else if (this.interactionObjectReal != null)
						{
							playfieldObject6 = this.interactionObjectReal;
						}
						else if (this.interactionItem != null)
						{
							playfieldObject6 = this.interactionItem;
						}
						else
						{
							playfieldObject6 = gameObject3.transform.parent.GetComponent<PlayfieldObject>();
						}
						if (playfieldObject6 == null)
						{
							playfieldObject6 = gameObject3.GetComponent<ObjectSprite>().playFieldObject;
						}
						if (playfieldObject6.interactable)
						{
							playfieldObject6.objectSprite.SetHighlight("Off", this.agent);
						}
					}
					catch
					{
						Debug.LogError("InteractionHelper Error 9");
					}
				}
				IL_0D35:;
			}
		}
	}

	public bool canInteractCounter(PlayfieldObject myPlayfieldObject)
	{
		bool flag = true;
		if (myPlayfieldObject.counterAgent != null)
		{
			Agent counterAgent = myPlayfieldObject.counterAgent;
			if (Vector2.Distance(myPlayfieldObject.tr.position, counterAgent.tr.position) < 0.84f)
			{
				if (counterAgent.dead)
				{
					flag = false;
				}
				else
				{
					relStatus relCode = counterAgent.relationships.GetRelCode(this.agent);
					if ((counterAgent.mostRecentGoalCode == goalType.Battle && counterAgent.questGiverQuest == null) || (counterAgent.mostRecentGoalCode == goalType.Flee && counterAgent.questGiverQuest == null && relCode != relStatus.Aligned) || (counterAgent.mostRecentGoalCode == goalType.FleeDanger && counterAgent.questGiverQuest == null && relCode != relStatus.Aligned) || (counterAgent.mostRecentGoalCode == goalType.WalkToExit || (relCode == relStatus.Hostile && counterAgent.isPlayer == 0 && !counterAgent.mechEmpty)) || (counterAgent.jobCode == jobType.Ruckus || (counterAgent.canWarn != null && !counterAgent.gangLeader && !counterAgent.copBot && !counterAgent.oma.mindControlled && !this.agent.statusEffects.hasTrait("Mugger") && !this.agent.statusEffects.hasTrait("Mugger2"))) || counterAgent.frozen || counterAgent.dizzy || counterAgent.electrocuted || counterAgent.listeningToAgentsJoke != null || counterAgent.isOperating || counterAgent.disappeared || counterAgent.interactingAgent != null || counterAgent.isPlayer > 0 || counterAgent.challengedToFight != 0)
					{
						flag = false;
					}
				}
			}
			else
			{
				flag = false;
			}
		}
		else
		{
			flag = false;
		}
		return flag;
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		GameObject gameObject = other.gameObject;
		if (other.gameObject.CompareTag("AgentSprite"))
		{
			gameObject = other.GetComponent<AgentColliderBox>().objectSprite.go;
		}
		this.ExitRange(gameObject);
		if (!this.agent.disappeared && this.go.activeSelf && !this.agent.revertingAgent)
		{
			if (this.refreshMeCoroutine != null)
			{
				base.StopCoroutine(this.refreshMeCoroutine);
				this.refreshMeCoroutine = null;
			}
			this.refreshMeCoroutine = base.StartCoroutine(this.RefreshMe());
		}
	}

	public IEnumerator RefreshMe()
	{
		int num;
		for (int i = 0; i < 8; i = num + 1)
		{
			this.doRefresh = true;
			yield return null;
			num = i;
		}
		this.doRefresh = false;
		yield break;
	}

	public void ExitRange(GameObject myObject)
	{
		if (myObject == null)
		{
			this.TriggerList.Remove(myObject);
			return;
		}
		if (myObject.CompareTag("ObjectRealSprite") || myObject.CompareTag("AgentSprite") || myObject.CompareTag("ItemImage"))
		{
			if (this.justStartedInteracting)
			{
				bool flag = true;
				if (myObject.CompareTag("ObjectRealSprite"))
				{
					try
					{
						if (myObject.GetComponent<ObjectSprite>().objectReal.isDoor)
						{
							flag = false;
						}
					}
					catch
					{
					}
				}
				if (flag)
				{
					return;
				}
			}
			this.TriggerList.Remove(myObject);
			if (this.agent.bigCollider && !this.agent.shrunk && myObject.CompareTag("ObjectRealSprite"))
			{
				try
				{
					ObjectReal objectReal = myObject.GetComponent<ObjectSprite>().objectReal;
					if (objectReal.isDoor || objectReal.isWindow)
					{
						this.doorStuckList.Remove(objectReal);
						if (this.doorStuck == objectReal)
						{
							this.doorStuck = null;
							this.doorStuckDist = 9999f;
							if (this.agent.agentSpriteTransform.localScale.x <= 1f)
							{
								this.agent.agentCollider.radius = 0.24f;
							}
							this.agent.doorStuck = 0;
							if (this.doorStuckList.Count > 0)
							{
								float num = 9999f;
								ObjectReal objectReal2 = null;
								for (int i = 0; i < this.doorStuckList.Count; i++)
								{
									float num2 = Vector2.Distance(this.tr.position, this.doorStuckList[i].tr.position);
									if (num2 < num)
									{
										objectReal2 = this.doorStuckList[i];
										num = num2;
									}
								}
								if (objectReal2 != null)
								{
									this.doorStuck = objectReal2;
									this.doorStuckDist = num;
								}
							}
						}
					}
				}
				catch
				{
				}
			}
			try
			{
				myObject.GetComponent<ObjectSprite>().SetHighlight("Off", this.agent);
			}
			catch
			{
			}
			try
			{
				if (myObject.GetComponent<ObjectSprite>().playFieldObject.go == this.highlightedObject)
				{
					this.highlightedObject = null;
				}
			}
			catch
			{
				this.highlightedObject = null;
			}
			if (this.interactionObject != null && (this.gc.serverPlayer || !myObject.CompareTag("AgentSprite")) && myObject == this.interactionObject)
			{
				this.ExitRangeStopInteract();
			}
			if (this.closestItem == myObject)
			{
				this.closestItem = null;
				return;
			}
			if (this.closestObject == myObject)
			{
				this.closestObject = null;
			}
		}
	}

	public void ExitRangeStopInteract()
	{
		if (!this.interactingFar)
		{
			if (this.interactionObject.CompareTag("ObjectRealSprite"))
			{
				PlayfieldObject component = this.interactionObject.transform.parent.GetComponent<PlayfieldObject>();
				component.exitingRange = true;
				component.interactingAgent = this.agent;
				component.StopInteraction();
				component.exitingRange = false;
				return;
			}
			if (this.interactionObject.CompareTag("AgentSprite"))
			{
				PlayfieldObject playFieldObject = this.interactionObject.GetComponent<ObjectSprite>().playFieldObject;
				playFieldObject.exitingRange = true;
				playFieldObject.interactingAgent = this.agent;
				playFieldObject.StopInteraction();
				playFieldObject.exitingRange = false;
			}
		}
	}

	public void ExitRangeAll()
	{
		int num = 0;
		while (this.TriggerList.Count > 0 && num < 50)
		{
			using (List<GameObject>.Enumerator enumerator = this.TriggerList.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					GameObject gameObject = enumerator.Current;
					this.ExitRange(gameObject);
				}
			}
			num++;
		}
	}

	public bool CanInteractWithAgent(Agent otherAgent)
	{
		relStatus relCode = otherAgent.relationships.GetRelCode(this.agent);
		if (otherAgent.isPlayer != 0 && otherAgent.ghost && otherAgent.interactingAgent == null)
		{
			return true;
		}
		if (otherAgent.oma.bodyGuarded && this.agent.statusEffects.hasTrait("Bodyguard") && otherAgent.dead)
		{
			return true;
		}
		if (otherAgent.dead)
		{
			return false;
		}
		if (otherAgent.brain.Goals.Count == 0 && !otherAgent.oma.mindControlled)
		{
			return false;
		}
		if ((otherAgent.mostRecentGoalCode == goalType.Battle && otherAgent.questGiverQuest == null) || (otherAgent.mostRecentGoalCode == goalType.Flee && otherAgent.questGiverQuest == null && relCode != relStatus.Aligned) || (otherAgent.mostRecentGoalCode == goalType.FleeDanger && otherAgent.questGiverQuest == null && relCode != relStatus.Aligned) || (otherAgent.mostRecentGoalCode == goalType.WalkToExit || (relCode == relStatus.Hostile && otherAgent.isPlayer == 0 && !otherAgent.mechEmpty)) || (otherAgent.jobCode == jobType.Ruckus || (otherAgent.canWarn != null && !otherAgent.gangLeader && !otherAgent.copBot && !otherAgent.oma.mindControlled && !this.agent.statusEffects.hasTrait("Mugger") && !this.agent.statusEffects.hasTrait("Mugger2"))) || (otherAgent.frozen || otherAgent.dizzy || otherAgent.electrocuted || otherAgent.listeningToAgentsJoke != null || otherAgent.isOperating || otherAgent.disappeared || otherAgent.oma.hidden || otherAgent.interactingAgent != null || (otherAgent.commander != null && otherAgent.commander != this.agent)) || (otherAgent.isPlayer > 0 && !otherAgent.ghost) || otherAgent.challengedToFight != 0)
		{
			return false;
		}
		if (!this.agent.CanUnderstandEachOther(otherAgent, true, true))
		{
			this.agent.SayDialogue("CantSpeakEnglish");
			return false;
		}
		return true;
	}

	public void ClientInteract(PlayfieldObject myObject)
	{
		string text = "ClientInteract: ";
		Agent agent = this.agent;
		Debug.Log(text + ((agent != null) ? agent.ToString() : null) + " - " + ((myObject != null) ? myObject.ToString() : null));
		if (myObject.interactingAgent == null && !myObject.someoneInteracting && myObject.go.activeSelf)
		{
			if (myObject.playfieldObjectType == "Item")
			{
				Item item = (Item)myObject;
				if (!item.pickingUp)
				{
					item.Interact(this.agent);
					return;
				}
			}
			else if (myObject.playfieldObjectType == "ObjectReal")
			{
				ObjectReal objectReal = (ObjectReal)myObject;
				if (!objectReal.destroyed && !objectReal.destroying)
				{
					if (objectReal.counterAgent != null)
					{
						if (myObject.counterAgent.someoneInteracting || !this.canInteractCounter(myObject))
						{
							this.agent.objectMult.InteractFail(myObject);
							return;
						}
						objectReal.counterAgent.interactingAgent = this.agent;
						objectReal.counterAgent.someoneInteracting = true;
					}
					this.agent.objectMult.InteractSuccess(objectReal);
					myObject.interactingAgent = this.agent;
					myObject.someoneInteracting = true;
					this.gc.playerAgent.SetCheckUseWithItemsAgain(objectReal);
					this.boxCollider2D.size = new Vector2(1.7f, 1.7f);
					return;
				}
				this.agent.objectMult.InteractFail(myObject);
				return;
			}
			else if (myObject.playfieldObjectType == "Agent")
			{
				Agent agent2 = (Agent)myObject;
				if ((!agent2.dead || (agent2.oma.bodyGuarded && this.agent.statusEffects.hasTrait("Bodyguard"))) && agent2.gettingArrestedByAgent == null && agent2.objectMult.gettingBitByAgent == null)
				{
					this.agent.objectMult.InteractSuccess(agent2);
					agent2.interactingAgent = this.agent;
					agent2.someoneInteracting = true;
					this.boxCollider2D.size = new Vector2(1.7f, 1.7f);
					return;
				}
				this.agent.objectMult.InteractFail(myObject);
				return;
			}
		}
		else
		{
			this.agent.objectMult.InteractFail(myObject);
		}
	}

	public void AfterInteract(PlayfieldObject otherObject)
	{
		if (this.interactionObject != null && this.interactionAgent == null && this.interactionObjectReal == null && this.interactionItem == null)
		{
			if (this.interactionObject.CompareTag("ObjectRealSprite"))
			{
				this.interactionObjectReal = this.interactionObject.transform.parent.GetComponent<ObjectReal>();
				if (this.interactionObjectReal == null)
				{
					this.interactionObjectReal = this.interactionObject.transform.parent.transform.parent.GetComponent<ObjectReal>();
				}
			}
			else if (this.interactionObject.CompareTag("ItemImage"))
			{
				this.interactionItem = this.interactionObject.transform.parent.GetComponent<Item>();
			}
			else if (this.interactionObject.CompareTag("AgentSprite"))
			{
				this.interactionAgent = this.interactionObject.GetComponent<ObjectSprite>().agent;
			}
		}
		if (this.interactionObjectReal != null)
		{
			this.agent.worldSpaceGUI.ShowObjectNameDisplay();
			this.interactionObjectReal.SetObjectNameDisplay(this.agent);
			this.interactionObjectReal.objectSprite.SetHighlight("Off", this.agent);
			this.highlightedObject = null;
		}
		else if (this.interactionAgent != null)
		{
			this.agent.worldSpaceGUI.ShowObjectNameDisplay();
			this.agent.worldSpaceGUI.objectNameDisplayText.text = this.interactionAgent.agentRealName;
			this.interactionAgent.objectSprite.SetHighlight("Off", this.agent);
			this.highlightedObject = null;
			ObjectReal objectReal = null;
			if (otherObject != null)
			{
				objectReal = otherObject.GetComponent<ObjectReal>();
			}
			if (objectReal != null && (objectReal.objectName == "Counter" || objectReal.objectName == "Bars"))
			{
				objectReal.objectSprite.SetHighlight("Off", this.agent);
			}
		}
		base.StartCoroutine(this.JustInteracted());
	}

	private IEnumerator JustInteracted()
	{
		this.justStartedInteracting = true;
		yield return null;
		this.justStartedInteracting = false;
		yield break;
	}

	public void UpdateInteractionHelper()
	{
		bool flag = false;
		if (this.interactionObject != null && Vector2.Distance(this.agent.tr.position, this.interactionObject.transform.position) > 2f)
		{
			this.ExitRangeStopInteract();
		}
		for (int i = 0; i < this.TriggerList.Count; i++)
		{
			if (this.TriggerList[i] == null)
			{
				this.TriggerList.Remove(this.TriggerList[i]);
			}
			else if (Vector2.Distance(this.agent.tr.position, this.TriggerList[i].transform.position) > 2f)
			{
				this.triggerListRemovals.Add(this.TriggerList[i]);
			}
		}
		for (int j = 0; j < this.triggerListRemovals.Count; j++)
		{
			this.TriggerList.Remove(this.triggerListRemovals[j]);
		}
		if (this.triggerListRemovals.Count > 0)
		{
			this.triggerListRemovals.Clear();
		}
		bool flag2 = false;
		if (!this.gc.mainGUI.openedCharacterSelect && !this.agent.mainGUI.openedScrollingMenu && !this.agent.mainGUI.openedScrollingMenuPersonal && !this.agent.mainGUI.openedCharacterCreation && !this.agent.mainGUI.openedQuestSheet && (!(this.agent.controllerType != "Keyboard") || this.agent.mainGUI.invInterface.transparentInventory || !this.agent.mainGUI.openedInventory) && !this.agent.mainGUI.invInterface.justClosedInterface && !this.agent.mainGUI.invInterface.justPressedInteract && !this.agent.mainGUI.invInterface.justClosedMainMenu && this.agent.mainGUI.invInterface.thrownItem == null && !this.agent.mainGUI.showingTarget && !this.justThrewItem && !this.gc.menuGUI.onMenu && this.interactionObject == null && !this.agent.wasInteractingFar && this.agent.mainGUI.interfaceAnimsPlaying == 0 && !this.agent.melee.attackAnimPlaying && (this.TriggerList.Count > 0 || this.agent.mindControlling) && !this.agent.dead && this.gc.playerControl.keyCheck(buttonType.Interact, this.agent))
		{
			flag2 = true;
			bool flag3 = false;
			if (this.agent.mindControlling)
			{
				for (int k = 0; k < this.gc.agentList.Count; k++)
				{
					Agent agent = this.gc.agentList[k];
					if (agent.oma.mindControlled && agent.mindControlAgent == this.agent && !agent.melee.attackAnimPlaying)
					{
						for (int l = 0; l < this.gc.objectRealList.Count; l++)
						{
							if (this.gc.objectRealList[l].isDoor && agent.prisoner == 0)
							{
								Door component = this.gc.objectRealList[l].GetComponent<Door>();
								if (Vector2.Distance(component.tr.position, agent.tr.position) < 0.48f || (!component.open && component.objectCollider.IsTouching(agent.agentCollider)))
								{
									flag3 = component.MindControlInteract(this.agent, agent);
									break;
								}
							}
						}
					}
				}
			}
			if (this.closestItem != null && !flag3 && !this.agent.mindControlling && this.TriggerList.Count > 0)
			{
				PlayfieldObject component2 = this.closestItem.transform.parent.GetComponent<PlayfieldObject>();
				if (component2.interactingAgent == null && !component2.someoneInteracting)
				{
					if (this.gc.multiplayerMode && !this.gc.serverPlayer)
					{
						Item item = (Item)component2;
						if (this.agent.inventory.hasEmptySlotForItem(item.invItem))
						{
							Debug.Log("CmdInteract Item");
							this.agent.objectMult.CallCmdInteract(component2.objectNetID);
						}
						else
						{
							this.agent.inventory.PlayerFullResponse(this.agent);
						}
					}
					else
					{
						component2.Interact(this.agent);
					}
					flag = true;
					if (this.refreshMeCoroutine != null)
					{
						base.StopCoroutine(this.refreshMeCoroutine);
						this.refreshMeCoroutine = null;
					}
					this.refreshMeCoroutine = base.StartCoroutine(this.RefreshMe());
				}
			}
			else if (this.closestObject != null && !flag3 && this.TriggerList.Count > 0)
			{
				ObjectReal objectReal = null;
				if ((this.closestObject.CompareTag("ObjectRealSprite") && !this.agent.mindControlling) || this.closestObject.CompareTag("AgentSprite"))
				{
					bool flag4 = false;
					if (!(this.interactionObject != null) || !(this.closestObject == this.interactionObject))
					{
						if (this.closestObject.CompareTag("AgentSprite"))
						{
							if (this.closestObject.GetComponent<ObjectSprite>().playFieldObject.interactable)
							{
								flag4 = true;
							}
						}
						else if (this.closestObject.transform.parent.GetComponent<PlayfieldObject>().interactable)
						{
							flag4 = true;
						}
					}
					if (flag4)
					{
						bool flag5 = true;
						if (this.closestObject.CompareTag("AgentSprite"))
						{
							Agent agent2 = this.closestObject.GetComponent<ObjectSprite>().agent;
							flag5 = this.CanInteractWithAgent(agent2);
						}
						else if (this.closestObject.CompareTag("ObjectRealSprite"))
						{
							objectReal = this.closestObject.transform.parent.GetComponent<ObjectReal>();
							if (objectReal == null)
							{
								objectReal = this.closestObject.transform.parent.transform.parent.GetComponent<ObjectReal>();
							}
							if (objectReal.someoneInteracting || objectReal.interactingAgent != null || objectReal.tempNoInteractions || (objectReal.commander != null && objectReal.commander != this.agent) || (this.interactionObject != null && (objectReal.objectName == "Counter" || objectReal.objectName == "Bars")))
							{
								flag5 = false;
							}
						}
						if (Vector2.Distance(this.agent.tr.position, this.closestObject.transform.position) > 1.5f)
						{
							flag5 = false;
						}
						if (this.agent.isHoisting)
						{
							flag5 = false;
							if (objectReal != null && objectReal.objectName == "Door")
							{
								Door door = (Door)objectReal;
								flag5 = true;
							}
						}
						if (this.agent.statusEffects.hasTrait("CantInteract"))
						{
							if (objectReal != null)
							{
								if (objectReal.objectName != "Elevator" && objectReal.objectName != "Podium")
								{
									this.agent.SayDialogue("CantInteract");
									flag5 = false;
								}
							}
							else
							{
								this.agent.SayDialogue("CantInteract");
								flag5 = false;
							}
						}
						if (flag5 && objectReal != null && (objectReal.objectName == "Counter" || objectReal.objectName == "Bars"))
						{
							flag5 = this.canInteractCounter(objectReal);
						}
						if (flag5)
						{
							if (this.interactionObject != null && this.closestObject != this.interactionObject)
							{
								if (this.interactionObject.CompareTag("AgentSprite"))
								{
									this.interactionObject.GetComponent<ObjectSprite>().playFieldObject.StopInteraction();
								}
								else
								{
									this.interactionObject.transform.parent.GetComponent<PlayfieldObject>().StopInteraction();
								}
							}
							this.interactionObject = this.closestObject;
							this.previousInteractionObject = this.closestObject;
							if (this.agent.gun.visibleGun != null)
							{
								this.agent.gun.HideGun();
							}
							PlayfieldObject playfieldObject;
							if (this.closestObject.CompareTag("AgentSprite"))
							{
								playfieldObject = this.closestObject.GetComponent<ObjectSprite>().playFieldObject;
							}
							else
							{
								playfieldObject = this.closestObject.transform.parent.GetComponent<PlayfieldObject>();
							}
							if (this.gc.multiplayerMode && !this.gc.serverPlayer && playfieldObject.immediateInteractions && !this.gc.clientControlling)
							{
								playfieldObject.InteractImmediate(this.agent);
								this.interactingLimbo = 0.1f;
								if (playfieldObject.simpleObject)
								{
									this.agent.objectMult.CallCmdInteractSimpleObject(playfieldObject.tr.position);
								}
								else
								{
									this.agent.objectMult.CallCmdInteract(playfieldObject.objectNetID);
								}
							}
							else if (this.gc.multiplayerMode && !this.gc.serverPlayer && !this.gc.clientControlling)
							{
								this.interactingLimbo = 0.1f;
								if (playfieldObject.simpleObject)
								{
									this.agent.objectMult.CallCmdInteractSimpleObject(playfieldObject.tr.position);
									return;
								}
								this.agent.objectMult.CallCmdInteract(playfieldObject.objectNetID);
								return;
							}
							else
							{
								playfieldObject.Interact(this.agent);
							}
							flag = true;
							this.AfterInteract(objectReal);
						}
					}
				}
			}
		}
		if (!flag && this.agent.controllerType != "Keyboard" && this.agent.mainGUI.invInterface.transparentInventory && this.agent.mainGUI.openedInventory)
		{
			bool flag6 = false;
			if (flag2)
			{
				flag6 = true;
			}
			else if (this.gc.playerControl.keyCheck(buttonType.Interact, this.agent))
			{
				flag6 = true;
			}
			if (flag6)
			{
				this.agent.mainGUI.invInterface.transparentInventory = false;
				this.agent.mainGUI.invInterface.justPressedInteract = true;
			}
		}
		if (this.interactionObject != null)
		{
			if (this.interactingCounter && (this.agent.tr.position.x > this.interactionObject.transform.position.x + 1.6f || this.agent.tr.position.x < this.interactionObject.transform.position.x - 1.6f || this.agent.tr.position.y > this.interactionObject.transform.position.y + 1.6f || this.agent.tr.position.y < this.interactionObject.transform.position.y - 1.6f))
			{
				if (this.interactionObject.CompareTag("AgentSprite"))
				{
					this.interactionObject.GetComponent<ObjectSprite>().playFieldObject.StopInteraction();
				}
				else
				{
					this.interactionObject.transform.parent.GetComponent<PlayfieldObject>().StopInteraction();
				}
			}
			if (this.interactingFar && (this.agent.tr.position.x > this.interactionObject.transform.position.x + 30f || this.agent.tr.position.x < this.interactionObject.transform.position.x - 30f || this.agent.tr.position.y > this.interactionObject.transform.position.y + 30f || this.agent.tr.position.y < this.interactionObject.transform.position.y - 30f))
			{
				if (this.interactionObject.CompareTag("AgentSprite"))
				{
					this.interactionObject.GetComponent<ObjectSprite>().playFieldObject.StopInteraction();
				}
				else
				{
					this.interactionObject.transform.parent.GetComponent<PlayfieldObject>().StopInteraction();
				}
			}
		}
		this.justThrewItem = false;
		this.previousAgentPos = this.agent.tr.position;
		if (this.interactingLimbo > 0f)
		{
			this.interactingLimbo += Time.deltaTime;
			if (this.interactingLimbo > 5f)
			{
				this.interactingLimbo = 0f;
				this.interactionObject != null;
			}
		}
	}

	private void FixedUpdate()
	{
		if (this.agent.bigCollider && !this.agent.shrunk)
		{
			if (this.doorStuck != null && this.agent.agentSpriteTransform.localScale.x <= 1f)
			{
				this.doorStuckDist = Vector2.Distance(this.tr.position, this.doorStuck.tr.position);
				bool flag = true;
				if (!this.doorStuck.isDoor && this.doorStuck.isWindow && !this.doorStuck.destroyed)
				{
					flag = false;
				}
				if (flag)
				{
					if (this.doorStuck.direction == "N" || this.doorStuck.direction == "S")
					{
						Vector3 vector = new Vector3(this.doorStuck.tr.position.x + 0.64f, this.doorStuck.tr.position.y, this.doorStuck.tr.position.z);
						Vector3 vector2 = new Vector3(this.doorStuck.tr.position.x - 0.64f, this.doorStuck.tr.position.y, this.doorStuck.tr.position.z);
						if (!this.gc.tileInfo.IsOverlapping(vector, "Wall") || !this.gc.tileInfo.IsOverlapping(vector2, "Wall"))
						{
							flag = false;
						}
					}
					else
					{
						Vector3 vector3 = new Vector3(this.doorStuck.tr.position.x, this.doorStuck.tr.position.y + 0.64f, this.doorStuck.tr.position.z);
						Vector3 vector4 = new Vector3(this.doorStuck.tr.position.x, this.doorStuck.tr.position.y - 0.64f, this.doorStuck.tr.position.z);
						if (!this.gc.tileInfo.IsOverlapping(vector3, "Wall") || !this.gc.tileInfo.IsOverlapping(vector4, "Wall"))
						{
							flag = false;
						}
					}
				}
				if (flag)
				{
					if (this.doorStuck.direction == "N" || this.doorStuck.direction == "S")
					{
						if (this.agent.tr.position.y > this.doorStuck.tr.position.y)
						{
							this.agent.doorStuck = 1;
							if (this.previousFixedPos.y > this.agent.tr.position.y && this.agent.tr.position.y - this.doorStuck.tr.position.y < 0.4f)
							{
								this.agent.tr.position = new Vector2(this.agent.tr.position.x, this.previousFixedPos.y);
							}
						}
						else
						{
							this.agent.doorStuck = 2;
							if (this.previousFixedPos.y < this.agent.tr.position.y && this.doorStuck.tr.position.y - this.agent.tr.position.y < 0.32f)
							{
								this.agent.tr.position = new Vector2(this.agent.tr.position.x, this.previousFixedPos.y);
							}
						}
					}
					else if (this.doorStuck.direction == "E" || this.doorStuck.direction == "W")
					{
						if (this.agent.tr.position.x > this.doorStuck.tr.position.x)
						{
							this.agent.doorStuck = 3;
							if (this.previousFixedPos.x > this.agent.tr.position.x && this.agent.tr.position.x - this.doorStuck.tr.position.x < 0.32f)
							{
								this.agent.tr.position = new Vector2(this.previousFixedPos.x, this.agent.tr.position.y);
							}
						}
						else
						{
							this.agent.doorStuck = 4;
							if (this.previousFixedPos.x < this.agent.tr.position.x && this.doorStuck.tr.position.x - this.agent.tr.position.x < 0.32f)
							{
								this.agent.tr.position = new Vector2(this.previousFixedPos.x, this.agent.tr.position.y);
							}
						}
					}
					float num = 0.44f;
					if (this.doorStuckDist <= num && this.agent.doorStuck == 0)
					{
						this.agent.doorStuck = 0;
						if (this.agent.melee.attackAnimPlaying)
						{
							this.agent.tr.position = this.agent.previousPosition;
						}
					}
					else if (this.doorStuckDist > num && this.agent.doorStuck != 0)
					{
						this.agent.doorStuck = 0;
					}
				}
				else if (this.agent.agentCollider.radius != 0.24f || this.agent.doorStuck != 0)
				{
					this.agent.doorStuck = 0;
				}
				if (this.doorStuckDist > 1.56f)
				{
					this.agent.doorStuck = 0;
					this.doorStuck = null;
					this.doorStuckDist = 9999f;
				}
			}
			else
			{
				this.agent.doorStuck = 0;
				this.doorStuckDist = 9999f;
			}
			this.previousFixedPos = this.agent.tr.position;
			return;
		}
		this.agent.doorStuck = 0;
	}
}
