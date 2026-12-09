using System;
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

	public List<GameObject> TriggerList = new List<GameObject>();

	public List<GameObject> UpdatedTriggerList = new List<GameObject>();

	private float highestDistanceObject = 1000f;

	public GameObject closestObject;

	private float highestDistanceItem = 1000f;

	public GameObject closestItem;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.tr = base.transform;
		this.go = base.gameObject;
		this.boxCollider2D = base.GetComponent<BoxCollider2D>();
	}

	private void Start()
	{
		this.agent = base.transform.parent.GetComponent<Agent>();
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		this.EnterRange(other.gameObject);
	}

	public void EnterRange(GameObject myObject)
	{
		if (!this.TriggerList.Contains(myObject) && (myObject.CompareTag("ObjectRealSprite") || myObject.CompareTag("AgentSprite") || myObject.CompareTag("ItemImage")))
		{
			bool flag = true;
			if (myObject.CompareTag("AgentSprite") && this.tr.parent.gameObject == myObject.transform.parent.transform.parent.gameObject)
			{
				flag = false;
			}
			if (flag)
			{
				this.TriggerList.Add(myObject);
			}
		}
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		this.EnterRange(other.gameObject);
		if (this.agent.isPlayer > 0 && !this.agent.dead && this.TriggerList.Count > 0 && !this.agent.ghost && !this.agent.chargingForward && !this.agent.frozen && !this.agent.disappeared)
		{
			this.closestObject = null;
			this.closestItem = null;
			this.highestDistanceItem = 1000f;
			this.highestDistanceObject = 1000f;
			for (int i = 0; i < this.TriggerList.Count; i++)
			{
				GameObject gameObject = this.TriggerList[i];
				if (gameObject != null)
				{
					if (gameObject.CompareTag("AgentSprite") || gameObject.CompareTag("ObjectRealSprite"))
					{
						float num = Vector2.Distance(this.agent.tr.position, gameObject.transform.position);
						if (num < this.highestDistanceObject)
						{
							bool flag = true;
							if (gameObject.CompareTag("ObjectRealSprite"))
							{
								ObjectReal objectReal;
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
								if (!objectReal.interactable || objectReal.fire != null || objectReal.tempNoInteractions)
								{
									flag = false;
								}
								if (this.agent.objectMultExtra.hidden)
								{
									flag = false;
								}
								if (!objectReal.objectMeshRenderer.enabled)
								{
									num = 1000f;
									if (this.closestObject != null)
									{
										flag = false;
									}
								}
								if (flag && this.interactionObject != gameObject && !this.agent.movement.HasLOSObject360(objectReal) && objectReal.objectName != "Door")
								{
									flag = false;
								}
							}
							if (gameObject.CompareTag("AgentSprite"))
							{
								Agent component;
								if (this.interactionAgent == gameObject && this.interactionAgent != null)
								{
									component = this.interactionAgent;
								}
								else
								{
									component = gameObject.transform.parent.transform.parent.GetComponent<Agent>();
								}
								if (component.dead)
								{
									flag = false;
								}
								else if (this.interactionAgent != component && !this.agent.movement.HasLOSObject360(component) && !component.ghost)
								{
									flag = false;
								}
							}
							if (flag)
							{
								this.highestDistanceObject = num;
								this.closestObject = gameObject;
							}
						}
					}
					else if (gameObject.CompareTag("ItemImage"))
					{
						Item component2;
						if (this.interactionObject == gameObject && this.interactionItem != null)
						{
							component2 = this.interactionItem;
						}
						else
						{
							component2 = gameObject.transform.parent.GetComponent<Item>();
						}
						float num2 = Vector2.Distance(this.agent.tr.position, component2.tr.position);
						if (num2 < this.highestDistanceItem && component2.interactable && component2.invItem.itemType != "NonItem")
						{
							bool flag2 = true;
							if (this.interactionItem != component2 && !this.agent.movement.HasLOSObject360(component2))
							{
								flag2 = false;
							}
							if (flag2)
							{
								this.highestDistanceItem = num2;
								this.closestItem = gameObject;
							}
						}
					}
				}
			}
			for (int j = 0; j < this.TriggerList.Count; j++)
			{
				GameObject gameObject2 = this.TriggerList[j];
				if (gameObject2 != null)
				{
					if (gameObject2 == this.closestItem)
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
							bool flag3 = true;
							ObjectSprite component3 = gameObject2.GetComponent<ObjectSprite>();
							Item item = component3.item;
							if (item != null && item.cantPickUp)
							{
								flag3 = false;
							}
							if (flag3)
							{
								if (!this.gc.cinematic)
								{
									component3.SetHighlight("Normal", this.agent);
								}
								this.highlightedObject = gameObject2;
							}
						}
					}
					else
					{
						bool flag4 = true;
						if (gameObject2.CompareTag("AgentSprite"))
						{
							Agent component4;
							if (this.interactionAgent != null)
							{
								component4 = this.interactionAgent;
							}
							else
							{
								component4 = gameObject2.transform.parent.transform.parent.GetComponent<Agent>();
							}
							if (component4.brain.Goals.Count > 0)
							{
								string rel = component4.relationships.GetRel(this.agent);
								if (component4.dead || (component4.mostRecentGoal == "Battle" && component4.questGiverQuest == null) || (component4.mostRecentGoal == "Flee" && component4.questGiverQuest == null && rel != "Aligned") || (component4.mostRecentGoal == "FleeDanger" && component4.questGiverQuest == null && rel != "Aligned") || (rel == "Hateful" && component4.isPlayer == 0) || component4.canWarn != null || component4.frozen)
								{
									flag4 = false;
								}
							}
							else
							{
								flag4 = false;
							}
						}
						if (gameObject2 == this.closestObject && this.closestItem == null && flag4)
						{
							PlayfieldObject playfieldObject;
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
								playfieldObject = gameObject2.transform.parent.GetComponent<PlayfieldObject>();
							}
							if (playfieldObject == null)
							{
								playfieldObject = gameObject2.transform.parent.transform.parent.GetComponent<PlayfieldObject>();
							}
							bool flag5 = true;
							if (playfieldObject.objectName == "Counter" || playfieldObject.objectName == "Bars")
							{
								flag5 = this.canInteractCounter(playfieldObject);
							}
							if (this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode)
							{
								Agent component5;
								if (this.interactionAgent != null)
								{
									component5 = this.interactionAgent;
								}
								else
								{
									component5 = gameObject2.transform.parent.transform.parent.GetComponent<Agent>();
								}
								if (component5 != null && component5.isPlayer > 0 && !component5.ghost)
								{
									flag5 = false;
								}
							}
							if (this.agent.localPlayer && playfieldObject.interactable && !playfieldObject.tempNoInteractions && flag5 && playfieldObject.interactingAgent == null && playfieldObject.objectSprite.curShader[this.agent.isPlayer - 1] != "Normal" && playfieldObject.commander == null && !playfieldObject.someoneInteracting)
							{
								if (!this.gc.cinematic)
								{
									playfieldObject.objectSprite.SetHighlight("Normal", this.agent);
								}
								this.highlightedObject = playfieldObject.go;
							}
						}
						else
						{
							PlayfieldObject playfieldObject2;
							if (this.interactionAgent != null)
							{
								playfieldObject2 = this.interactionAgent;
							}
							else if (this.interactionObjectReal != null)
							{
								playfieldObject2 = this.interactionObjectReal;
							}
							else if (this.interactionItem != null)
							{
								playfieldObject2 = this.interactionItem;
							}
							else
							{
								playfieldObject2 = gameObject2.transform.parent.GetComponent<PlayfieldObject>();
							}
							if (playfieldObject2 == null)
							{
								playfieldObject2 = gameObject2.transform.parent.transform.parent.GetComponent<PlayfieldObject>();
							}
							if (playfieldObject2.interactable)
							{
								playfieldObject2.objectSprite.SetHighlight("Off", this.agent);
								this.highlightedObject = playfieldObject2.go;
							}
						}
					}
				}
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
					string rel = counterAgent.relationships.GetRel(this.agent);
					if ((counterAgent.mostRecentGoal == "Battle" && counterAgent.questGiverQuest == null) || (counterAgent.mostRecentGoal == "Flee" && counterAgent.questGiverQuest == null && rel != "Aligned") || (counterAgent.mostRecentGoal == "FleeDanger" && counterAgent.questGiverQuest == null && rel != "Aligned") || (rel == "Hateful" && counterAgent.isPlayer == 0) || counterAgent.job == "Ruckus" || counterAgent.canWarn != null || counterAgent.frozen || counterAgent.interactingAgent != null || counterAgent.isPlayer > 0)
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
		this.ExitRange(other.gameObject);
	}

	public void ExitRange(GameObject myObject)
	{
		if (myObject == null)
		{
			this.TriggerList.Remove(myObject);
		}
		else if (myObject.CompareTag("ObjectRealSprite") || myObject.CompareTag("AgentSprite") || myObject.CompareTag("ItemImage"))
		{
			this.TriggerList.Remove(myObject);
			try
			{
				myObject.GetComponent<ObjectSprite>().SetHighlight("Off", this.agent);
			}
			catch
			{
			}
			this.highlightedObject = null;
			if (this.interactionObject != null && myObject == this.interactionObject)
			{
				this.ExitRangeStopInteract();
			}
			if (this.closestItem == myObject)
			{
				this.closestItem = null;
			}
			else if (this.closestObject == myObject)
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
				this.interactionObject.transform.parent.GetComponent<PlayfieldObject>().interactingAgent = this.agent;
				this.interactionObject.transform.parent.GetComponent<PlayfieldObject>().StopInteraction();
			}
			else if (this.interactionObject.CompareTag("AgentSprite"))
			{
				this.interactionObject.transform.parent.transform.parent.GetComponent<PlayfieldObject>().interactingAgent = this.agent;
				this.interactionObject.transform.parent.transform.parent.GetComponent<PlayfieldObject>().StopInteraction();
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
		string rel = otherAgent.relationships.GetRel(this.agent);
		if (otherAgent.dead)
		{
			return false;
		}
		if (otherAgent.brain.Goals.Count == 0)
		{
			return false;
		}
		if ((otherAgent.mostRecentGoal == "Battle" && otherAgent.questGiverQuest == null) || (otherAgent.mostRecentGoal == "Flee" && otherAgent.questGiverQuest == null && rel != "Aligned") || (otherAgent.mostRecentGoal == "FleeDanger" && otherAgent.questGiverQuest == null && rel != "Aligned") || (rel == "Hateful" && otherAgent.isPlayer == 0) || (otherAgent.job == "Ruckus" || otherAgent.canWarn != null || otherAgent.frozen || otherAgent.interactingAgent != null || (otherAgent.commander != null && otherAgent.commander != this.agent)) || (otherAgent.isPlayer > 0 && !otherAgent.ghost))
		{
			return false;
		}
		if (!this.agent.CanUnderstandEachOther(otherAgent, true))
		{
			this.agent.SayDialogue("CantSpeakEnglish");
			return false;
		}
		return true;
	}

	public void ClientInteract(PlayfieldObject myObject)
	{
		Debug.Log(string.Concat(new object[] { "ClientInteract: ", this.agent, " - ", myObject }));
		if (myObject.interactingAgent == null && !myObject.someoneInteracting)
		{
			if (myObject.playfieldObjectType == "Item")
			{
				Item item = (Item)myObject;
				if (!item.pickingUp)
				{
					item.Interact(this.agent);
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
						objectReal.counterAgent.NetworksomeoneInteracting = true;
					}
					this.agent.objectMult.InteractSuccess(objectReal);
					myObject.interactingAgent = this.agent;
					myObject.NetworksomeoneInteracting = true;
					this.gc.playerAgent.checkUseWithItemsAgain = true;
					this.boxCollider2D.size = new Vector2(1.7f, 1.7f);
				}
				else
				{
					this.agent.objectMult.InteractFail(myObject);
				}
			}
			else if (myObject.playfieldObjectType == "Agent")
			{
				Agent agent = (Agent)myObject;
				if (!agent.dead && agent.gettingArrestedByAgent == null && agent.objectMult.gettingBitByAgent == null)
				{
					this.agent.objectMult.InteractSuccess(agent);
					agent.interactingAgent = this.agent;
					agent.NetworksomeoneInteracting = true;
					this.gc.playerAgent.checkUseWithItemsAgain = true;
					this.boxCollider2D.size = new Vector2(1.7f, 1.7f);
				}
				else
				{
					this.agent.objectMult.InteractFail(myObject);
				}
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
			else
			{
				this.interactionAgent = this.interactionObject.transform.parent.transform.parent.GetComponent<Agent>();
			}
		}
		if (this.interactionObjectReal != null)
		{
			this.agent.worldSpaceGUI.ShowObjectNameDisplay();
			this.agent.worldSpaceGUI.objectNameDisplayText.text = this.interactionObjectReal.objectRealRealName;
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
	}

	private void Update()
	{
		bool flag = false;
		if (this.interactionObject != null && Vector2.Distance(this.agent.tr.position, this.interactionObject.transform.position) > 3f)
		{
			this.ExitRangeStopInteract();
		}
		for (int i = 0; i < this.TriggerList.Count; i++)
		{
			if (this.TriggerList[i] == null)
			{
				this.TriggerList.Remove(this.TriggerList[i]);
			}
		}
		if (this.gc.playerControl.keyCheck("Interact", this.agent) && !this.gc.mainGUI.openedCharacterSelect && !this.agent.mainGUI.openedScrollingMenu && !this.agent.mainGUI.openedScrollingMenuPersonal && (!(this.agent.controllerType != "Keyboard") || this.agent.mainGUI.invInterface.transparentInventory || !this.agent.mainGUI.openedInventory) && !this.agent.mainGUI.invInterface.justClosedInterface && !this.agent.mainGUI.invInterface.justPressedInteract && !this.agent.mainGUI.invInterface.justClosedMainMenu && this.agent.mainGUI.invInterface.thrownItem == null && !this.agent.mainGUI.showingTarget && !this.justThrewItem && !this.gc.menuGUI.onMenu && this.interactionObject == null && !this.agent.wasInteractingFar && this.agent.mainGUI.interfaceAnimsPlaying == 0 && !this.agent.melee.attackAnimPlaying && this.TriggerList.Count > 0 && !this.agent.dead)
		{
			if (this.closestItem != null)
			{
				PlayfieldObject component = this.closestItem.transform.parent.GetComponent<PlayfieldObject>();
				if (component.interactingAgent == null && !component.someoneInteracting)
				{
					if (this.gc.multiplayerMode && !this.gc.serverPlayer)
					{
						Item item = (Item)component;
						if (this.agent.inventory.hasEmptySlotForItem(item.invItem))
						{
							Debug.Log("CmdInteract Item");
							this.agent.objectMult.CallCmdInteract(component.objectNetID);
						}
						else
						{
							this.agent.inventory.PlayerFullResponse(this.agent);
						}
					}
					else
					{
						component.Interact(this.agent);
					}
					flag = true;
				}
			}
			else if (this.closestObject != null)
			{
				ObjectReal objectReal = null;
				if (this.closestObject.CompareTag("ObjectRealSprite") || this.closestObject.CompareTag("AgentSprite"))
				{
					bool flag2 = false;
					if (!(this.interactionObject != null) || !(this.closestObject == this.interactionObject))
					{
						if (this.closestObject.CompareTag("AgentSprite"))
						{
							if (this.closestObject.transform.parent.transform.parent.GetComponent<PlayfieldObject>().interactable)
							{
								flag2 = true;
							}
						}
						else if (this.closestObject.transform.parent.GetComponent<PlayfieldObject>().interactable)
						{
							flag2 = true;
						}
					}
					if (flag2)
					{
						bool flag3 = true;
						if (this.closestObject.CompareTag("AgentSprite"))
						{
							Agent component2 = this.closestObject.transform.parent.transform.parent.GetComponent<Agent>();
							flag3 = this.CanInteractWithAgent(component2);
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
								flag3 = false;
							}
						}
						if (Vector2.Distance(this.agent.tr.position, this.closestObject.transform.position) > 1.5f)
						{
							flag3 = false;
						}
						if (this.agent.isHoisting)
						{
							flag3 = false;
							if (objectReal != null && objectReal.objectName == "Door")
							{
								Door door = (Door)objectReal;
								if (!door.locked && !door.hasDetonator)
								{
									flag3 = true;
								}
							}
						}
						if (this.agent.statusEffects.hasTrait("CantInteract"))
						{
							if (objectReal != null)
							{
								if (objectReal.objectName != "Elevator")
								{
									this.agent.SayDialogue("CantInteract");
									flag3 = false;
								}
							}
							else
							{
								this.agent.SayDialogue("CantInteract");
								flag3 = false;
							}
						}
						if (flag3 && objectReal != null && (objectReal.objectName == "Counter" || objectReal.objectName == "Bars"))
						{
							flag3 = this.canInteractCounter(objectReal);
						}
						if (flag3)
						{
							if (this.interactionObject != null && this.closestObject != this.interactionObject)
							{
								if (this.interactionObject.CompareTag("AgentSprite"))
								{
									this.interactionObject.transform.parent.transform.parent.GetComponent<PlayfieldObject>().StopInteraction();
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
								playfieldObject = this.closestObject.transform.parent.transform.parent.GetComponent<PlayfieldObject>();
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
							else
							{
								if (this.gc.multiplayerMode && !this.gc.serverPlayer && !this.gc.clientControlling)
								{
									this.interactingLimbo = 0.1f;
									if (playfieldObject.simpleObject)
									{
										this.agent.objectMult.CallCmdInteractSimpleObject(playfieldObject.tr.position);
									}
									else
									{
										this.agent.objectMult.CallCmdInteract(playfieldObject.objectNetID);
									}
									return;
								}
								playfieldObject.Interact(this.agent);
							}
							flag = true;
							this.AfterInteract(objectReal);
						}
					}
				}
			}
		}
		if (!flag && this.gc.playerControl.keyCheck("Interact", this.agent) && this.agent.controllerType != "Keyboard" && this.agent.mainGUI.invInterface.transparentInventory && this.agent.mainGUI.openedInventory)
		{
			this.agent.mainGUI.invInterface.transparentInventory = false;
			this.agent.mainGUI.invInterface.justPressedInteract = true;
		}
		if (this.interactionObject != null)
		{
			if (this.interactingCounter && (this.agent.tr.position.x > this.interactionObject.transform.position.x + 1.6f || this.agent.tr.position.x < this.interactionObject.transform.position.x - 1.6f || this.agent.tr.position.y > this.interactionObject.transform.position.y + 1.6f || this.agent.tr.position.y < this.interactionObject.transform.position.y - 1.6f))
			{
				if (this.interactionObject.CompareTag("AgentSprite"))
				{
					this.interactionObject.transform.parent.transform.parent.GetComponent<PlayfieldObject>().StopInteraction();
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
					this.interactionObject.transform.parent.transform.parent.GetComponent<PlayfieldObject>().StopInteraction();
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
				if (this.interactionObject != null)
				{
				}
			}
		}
	}
}
