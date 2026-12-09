using System;
using System.Collections;
using System.Runtime.InteropServices;
using Pathfinding;
using UnityEngine;
using UnityEngine.Networking;

public class Hole : PlayfieldObject
{
	public TileInfo tileInfo;

	public PlayfieldObject playfieldObject;

	public int agentsInHole;

	public BoxCollider2D noWalkZone;

	public BoxCollider2D boxCollider;

	public bool holeJustOpened;

	public bool smallHole;

	public Vector3 holePos;

	public TrapDoor trapDoor;

	[SyncVar]
	public string objectHoleType;

	protected override void Awake()
	{
		base.Awake();
		this.holePos = base.transform.position;
		this.boxCollider = base.GetComponent<BoxCollider2D>();
		try
		{
			this.noWalkZone = base.transform.Find("HoleNoWalkZone").GetComponent<BoxCollider2D>();
		}
		catch
		{
		}
		if (base.name.Contains("EdgeCollider"))
		{
			this.dontDestroyOnLevelEnd = true;
		}
		else
		{
			this.gc.holeList.Add(this);
		}
	}

	private void Start()
	{
		this.originalLocation = this.tr.position;
		this.curPosition = this.tr.position;
		this.tileInfo = this.gc.scriptObject.GetComponent<TileInfo>();
		base.NetworkobjectName = "Hole";
		if (this.gc.multiplayerMode)
		{
			try
			{
				this.objectNetID = base.GetComponent<NetworkIdentity>().netId;
			}
			catch
			{
			}
		}
		if (this.objectHoleType != string.Empty && this.objectHoleType != null)
		{
			this.ObjectHoleAppear(this.objectHoleType);
		}
		this.holePos = base.transform.position;
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (!(myAction == "ObjectHoleAppearWell"))
			{
				if (myAction == "ObjectHoleAppearManhole")
				{
					this.ObjectHoleAppear("Manhole");
				}
			}
			else
			{
				this.ObjectHoleAppear("Well");
			}
		}
		this.noMoreObjectActions = false;
	}

	public void ObjectHoleAppear(string holeType)
	{
		base.StartCoroutine(this.ObjectHoleAppear2(holeType));
	}

	private IEnumerator ObjectHoleAppear2(string holeType)
	{
		base.gameObject.SetActive(true);
		if (holeType == "Well")
		{
			this.spr.SetSprite("WellHole");
			this.smallHole = true;
			this.noWalkZone.size = new Vector2(1.12f, 1.12f);
			this.noWalkZone.GetComponent<MeshRenderer>().enabled = true;
			this.noWalkZone.transform.localPosition = new Vector3(0f, 0f, 1f);
			base.GetComponent<BoxCollider2D>().offset = new Vector2(0f, -0.08f);
			base.GetComponent<BoxCollider2D>().size = new Vector2(0.32f, 0.16f);
		}
		else if (holeType == "Manhole")
		{
			this.spr.SetSprite("ManholeHole");
			this.smallHole = true;
			this.noWalkZone.size = new Vector2(1.12f, 1.12f);
			this.noWalkZone.GetComponent<MeshRenderer>().enabled = true;
			this.noWalkZone.transform.localPosition = new Vector3(0f, 0f, 1f);
			base.GetComponent<BoxCollider2D>().offset = new Vector2(0f, 0f);
			base.GetComponent<BoxCollider2D>().size = new Vector2(0.32f, 0.16f);
			base.GetComponent<BoxCollider2D>().enabled = false;
			yield return new WaitForSeconds(0.1f);
			base.GetComponent<BoxCollider2D>().enabled = true;
		}
		this.gc.spawnerMain.SpawnDanger(this, "Hole", "HoleSize");
		this.danger.playfieldObject = this;
		this.danger.dangerType = "Hole";
		this.danger.dangerTypeCode = dangerStatus.Hole;
		this.danger.dangerSize = "HoleSize";
		this.danger.dangerSizeCode = dangerSizeType.HoleSize;
		this.noWalkZone.GetComponent<GraphUpdateScene>().setTag = 1;
		this.noWalkZone.GetComponent<GraphUpdateScene>().Apply();
		base.StartCoroutine(this.HoleJustOpened());
		this.graphUpdateScene.Apply();
		this.ChangePathing();
		this.NetworkobjectHoleType = holeType;
		yield break;
	}

	public void ChangePathing()
	{
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			if (this.gc.agentList[i].pathing == 1)
			{
				this.gc.agentList[i].pathfindingAI.rePath = true;
			}
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		this.EnterRange(other.gameObject);
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		this.EnterRange(other.gameObject);
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		this.ExitRange(other.gameObject);
	}

	public void EnterRange(GameObject myObject)
	{
		if (this.gc.loadComplete)
		{
			if (myObject.CompareTag("Agent"))
			{
				Agent component = myObject.GetComponent<Agent>();
				if (this.gc.multiplayerMode)
				{
					if (this.gc.serverPlayer && component.isPlayer != 0 && !component.localPlayer)
					{
						return;
					}
					if (!this.gc.serverPlayer && !component.localPlayer)
					{
						return;
					}
				}
				if (component.isPlayer == 0 && !component.bouncy && !component.dead && !this.holeJustOpened)
				{
					Vector3 position = component.tr.position;
					if (position.y > this.holePos.y && position.x > this.holePos.x - this.boxCollider.size.x / 2f + 0.08f && position.x < this.holePos.x + this.boxCollider.size.x / 2f - 0.08f)
					{
						component.tr.position = new Vector3(position.x, component.previousPositionTick.y, position.z);
					}
					if (position.y < this.holePos.y && position.x > this.holePos.x - this.boxCollider.size.x / 2f + 0.08f && position.x < this.holePos.x + this.boxCollider.size.x / 2f - 0.08f)
					{
						component.tr.position = new Vector3(position.x, component.previousPositionTick.y, position.z);
					}
					if (position.x > this.holePos.x && position.y > this.holePos.y - this.boxCollider.size.y / 2f + 0.08f && position.y < this.holePos.y + this.boxCollider.size.y / 2f - 0.08f)
					{
						component.tr.position = new Vector3(component.previousPositionTick.x, position.y, position.z);
					}
					if (position.x < this.holePos.x && position.y > this.holePos.y - this.boxCollider.size.y / 2f + 0.08f && position.y < this.holePos.y + this.boxCollider.size.y / 2f - 0.08f)
					{
						component.tr.position = new Vector3(component.previousPositionTick.x, position.y, position.z);
					}
					return;
				}
				component.SetOverHole(true);
				if ((component.rb.velocity.magnitude < 8f || !component.bouncy) && !component.ghost && !component.fellInHole && !component.jumped && (component.agentSpriteTransform.localScale.x <= 1f || !this.smallHole))
				{
					if (component.isPlayer > 0 && component.localPlayer)
					{
						component.mainGUI.HideEverything();
					}
					if (!component.dead && (component.isPlayer == 0 || component.outOfControl))
					{
						component.pathing = 0;
						component.movement.PathStop();
						component.SetBrainActive(false);
						component.brainUpdate.slowAIWait = 0;
						if (component.brain.Goals.Count > 0)
						{
							component.brain.RemoveAllSubgoals(component.brain.Goals[0]);
						}
						if (this.gc.serverPlayer)
						{
							component.brain.Goals.Clear();
						}
						component.inCombat = false;
						component.inFleeCombat = false;
					}
					component.statusEffects.RemoveStatusEffect("Frozen");
					component.statusEffects.RemoveStatusEffect("Dizzy");
					component.statusEffects.RemoveStatusEffect("DizzyB");
					this.agentsInHole++;
					this.gc.audioHandler.Play(component, "FallInHole");
					component.Say(string.Empty);
					component.NetworkfellInHole = true;
					component.Networktripped = false;
					component.jumped = false;
					if (component.isPlayer > 0 && component.localPlayer)
					{
						this.gc.playerControl.SetCantPressGameplayButtons("FellInHole", 0, component.isPlayer - 1);
						component.mainGUI.invInterface.HideTarget();
					}
					component.agentHitboxScript.wholeBodyMode = 0;
					component.GetComponent<CircleCollider2D>().enabled = false;
					component.statusEffects.Disappear();
					component.GetComponent<Rigidbody2D>().isKinematic = false;
					component.mainGUI.invInterface.PutDraggedItemBack();
					this.gc.spawnerMain.SpawnStateIndicator(component, "NoAnim");
					if ((this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode) && component.isPlayer > 0 && component.playerIdentifier != null)
					{
						component.playerIdentifier.SetActive(false);
					}
					component.justDied = true;
					component.justDied2 = true;
					component.statusEffects.StartCoroutine(component.statusEffects.JustDiedChange());
					component.gun.gunContainerTr.transform.Find("GunContainer2").transform.localPosition = Vector3.zero;
					component.gun.HideGun();
					component.statusEffects.ExitBox(false);
					component.statusEffects.RemoveInvisibleLimited();
					component.melee.meleeHitbox.SetDisabled();
					component.bulletsCanPass = true;
					component.meleeCanPass = true;
					component.fakeDead = true;
					component.agentSprite.gameObject.SetActive(true);
					if (component.fire != null)
					{
						component.fire.DestroyMe();
					}
					component.objectMult.FellInHole();
					this.gc.audioHandler.Fade(component, "FlamethrowerFire");
					this.gc.audioHandler.Fade(component, "FlamethrowerLoop");
					this.gc.audioHandler.Fade(component, "GhostGibberFire");
					this.gc.audioHandler.Fade(component, "GhostGibberLoop");
					this.gc.audioHandler.Fade(component, "LeafBlowerFire");
					this.gc.audioHandler.Fade(component, "LeafBlowerLoop");
					this.gc.audioHandler.Fade(component, "FireExtinguisherFire");
					this.gc.audioHandler.Fade(component, "FireExtinguisherLoop");
					if (this.gc.audioHandler.newCraig)
					{
						this.gc.audioHandler.Fade(component, "ResearchGunFire");
						this.gc.audioHandler.Fade(component, "ResearchGunLoop");
					}
					Vector2 vector = new Vector2(0f, 0f);
					if (this.smallHole)
					{
						component.tr.position = new Vector2(this.tr.position.x, this.tr.position.y - 0.28f);
						component.rb.velocity = Vector2.zero;
					}
					else if (component.tr.position.y > this.tr.position.y + (base.GetComponent<BoxCollider2D>().size.y / 2f - 0.16f))
					{
						vector -= Vector2.up;
						component.rb.AddForce(vector.normalized * 250f * component.agentSpriteTransform.localScale.x);
					}
					else if (component.tr.position.y < this.tr.position.y - (base.GetComponent<BoxCollider2D>().size.y / 2f - 0.16f))
					{
						vector += Vector2.up;
						component.rb.AddForce(vector.normalized * 20f * component.agentSpriteTransform.localScale.x);
					}
					else if (component.tr.position.x > this.tr.position.x + (base.GetComponent<BoxCollider2D>().size.x / 2f - 0.16f))
					{
						vector -= Vector2.right;
						component.rb.AddForce(vector.normalized * 50f * component.agentSpriteTransform.localScale.x);
					}
					else if (component.tr.position.x < this.tr.position.x - (base.GetComponent<BoxCollider2D>().size.x / 2f - 0.16f))
					{
						vector += Vector2.right;
						component.rb.AddForce(vector.normalized * 50f * component.agentSpriteTransform.localScale.x);
					}
					if (base.name.Contains("EdgeCollider") && component.isPlayer != 0 && component.localPlayer)
					{
						this.gc.unlocks.DoUnlockEarly("FallOffLevelEdge", "Extra");
					}
					base.StartCoroutine(this.AgentFell(component));
				}
			}
			else if (myObject.CompareTag("Item"))
			{
				Item component2 = myObject.GetComponent<Item>();
				if (this.gc.multiplayerMode && !this.gc.serverPlayer)
				{
					return;
				}
				component2.overHole = true;
				if (!component2.fellInHole)
				{
					if (component2.hasItemObject && component2.rb.velocity.magnitude <= 8f)
					{
						component2.FallInHole(this);
					}
					if (component2.rb.velocity.magnitude <= 4f)
					{
						component2.FallInHole(this);
					}
				}
			}
		}
	}

	public void ExitRange(GameObject myObject)
	{
		if (myObject.CompareTag("Agent"))
		{
			Agent component = myObject.GetComponent<Agent>();
			if (!component.fellInHole)
			{
				component.SetOverHole(false);
				TileData tileData = this.gc.tileInfo.GetTileData(component.tr.position);
				if (!tileData.prisonOpened)
				{
					component.prisoner = tileData.prison;
				}
				else
				{
					component.prisoner = 0;
				}
			}
		}
		else if (myObject.CompareTag("Item"))
		{
			Item component2 = myObject.GetComponent<Item>();
			if (!component2.fellInHole)
			{
				component2.overHole = false;
			}
		}
	}

	public IEnumerator HoleJustOpened()
	{
		this.holeJustOpened = true;
		yield return new WaitForSeconds(0.1f);
		this.holeJustOpened = false;
		yield break;
	}

	public IEnumerator AgentFell(Agent myAgent)
	{
		bool canTakeHealth = true;
		if (myAgent.health <= 0f && myAgent.resurrect)
		{
			canTakeHealth = false;
		}
		yield return new WaitForSeconds(1.5f);
		this.agentsInHole--;
		if (myAgent.isPlayer > 0)
		{
			if (myAgent.health > 0f)
			{
				myAgent.deathMethod = "FellInHole";
				myAgent.deathKiller = "Self";
			}
			if (canTakeHealth)
			{
				if (this.gc.challenges.Contains("LowHealth"))
				{
					myAgent.statusEffects.ChangeHealth(-15f);
				}
				else
				{
					myAgent.statusEffects.ChangeHealth(-30f);
				}
			}
			myAgent.fakeDead = false;
			if (myAgent.ghost)
			{
				myAgent.SetOverHole(false);
				myAgent.NetworkfellInHole = false;
			}
			if (myAgent.health > 0f && !this.gc.mainGUI.questNotification.gameIsOver)
			{
				myAgent.bulletsCanPass = false;
				myAgent.meleeCanPass = false;
				myAgent.GetComponent<Rigidbody2D>().isKinematic = false;
				myAgent.EnableColliderIfPossible();
				myAgent.spr.GetComponent<BoxCollider2D>().enabled = true;
				myAgent.agentItemColliderTr.GetComponent<BoxCollider2D>().enabled = true;
				myAgent.agentMouseBox.GetComponent<BoxCollider2D>().enabled = true;
				myAgent.Networkdisappeared = false;
				myAgent.agentSprite.gameObject.SetActive(true);
				myAgent.agentHitboxScript.wholeBodyAnim.gameObject.SetActive(false);
				myAgent.agentHitboxScript.shadowGO.SetActive(true);
				if ((this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode) && myAgent.isPlayer > 0 && myAgent.playerIdentifier != null)
				{
					myAgent.playerIdentifier.SetActive(true);
				}
				if (myAgent.lightReal != null)
				{
					myAgent.lightReal.gameObject.SetActive(true);
				}
				myAgent.gun.enabled = true;
				myAgent.melee.enabled = true;
				myAgent.Networkdead = false;
				myAgent.bodyVanished = false;
				myAgent.wholeBody.transform.Find("WholeBodyContainer").transform.localScale = Vector3.one;
				myAgent.SetOverHole(false);
				myAgent.NetworkfellInHole = false;
				if (this.trapDoor != null)
				{
					if (this.gc.serverPlayer)
					{
						for (int i = 0; i < this.trapDoor.switchFloor.myTraps.Count; i++)
						{
							TrapDoor trapDoor = (TrapDoor)this.trapDoor.switchFloor.myTraps[i];
							if (trapDoor.opened && this.agentsInHole == 0)
							{
								trapDoor.CloseTrapDoor();
							}
						}
					}
					else
					{
						for (int j = 0; j < this.gc.objectRealList.Count; j++)
						{
							if (this.gc.objectRealList[j].objectName == "TrapDoor")
							{
								TrapDoor trapDoor2 = (TrapDoor)this.gc.objectRealList[j];
								if (trapDoor2.opened && this.agentsInHole == 0)
								{
									trapDoor2.CloseTrapDoor();
								}
							}
						}
					}
				}
				if (this.gc.tileInfo.GetTileData(myAgent.mostRecentLandPos2).hole || this.gc.tileInfo.IsOverlapping(myAgent.mostRecentLandPos2, "Hole"))
				{
					myAgent.tr.position = this.gc.tileInfo.FindLocationNearLocation(myAgent.mostRecentLandPos2, myAgent, 2f, 5f, true, false);
				}
				else
				{
					myAgent.tr.position = myAgent.mostRecentLandPos2;
				}
				if (canTakeHealth)
				{
					this.gc.spawnerMain.SpawnParticleEffect("Spawn", myAgent.tr.position, 0f);
					this.gc.audioHandler.Play(myAgent, "Spawn");
				}
			}
		}
		else if (myAgent.go != null && myAgent.go.activeSelf)
		{
			if (myAgent.health > 0f)
			{
				myAgent.deathMethod = "FellInHole";
				myAgent.deathKiller = "Self";
			}
			myAgent.justHitByAgent2 = myAgent.lastHitByAgent;
			if (myAgent.health > 0f)
			{
				myAgent.statusEffects.ChangeHealth(-2000f);
			}
			myAgent.fakeDead = false;
			if (myAgent.butlerBot)
			{
				this.gc.butlerBotList.Remove(myAgent);
				this.gc.spawnerMain.SpawnButlerBot();
			}
			for (int k = 0; k < myAgent.inventory.InvItemList.Count; k++)
			{
				InvItem invItem = myAgent.inventory.InvItemList[k];
				if (invItem.invItemName == "Key" || invItem.invItemName == "KeyCard" || invItem.invItemName == "SafeCombination")
				{
					float num = 1000000f;
					Agent agent = this.gc.playerAgent;
					for (int l = 0; l < this.gc.playerAgentList.Count; l++)
					{
						if (Vector2.Distance(this.gc.playerAgentList[l].tr.position, this.tr.position) < num && !this.gc.playerAgentList[l].dead && !this.gc.playerAgentList[l].ghost)
						{
							agent = this.gc.playerAgentList[l];
							num = Vector2.Distance(agent.tr.position, this.tr.position);
						}
					}
					Item item = this.gc.spawnerMain.SpawnItem(this.gc.tileInfo.FindLocationNearLocation(agent.tr.position, agent, 0.32f, 0.96f, true, false), invItem);
					item.SetCantPickUp(false);
					this.gc.spawnerMain.SpawnParticleEffect("Spawn", item.tr.position, 0f);
					this.gc.audioHandler.Play(item, "Spawn");
				}
			}
		}
		yield break;
	}

	private void UNetVersion()
	{
	}

	public string NetworkobjectHoleType
	{
		get
		{
			return this.objectHoleType;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.objectHoleType, 2048U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.objectHoleType);
			return true;
		}
		bool flag2 = false;
		if ((base.syncVarDirtyBits & 2048U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.objectHoleType);
		}
		if (!flag2)
		{
			writer.WritePackedUInt32(base.syncVarDirtyBits);
		}
		return flag2 || flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
		if (initialState)
		{
			this.objectHoleType = reader.ReadString();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 2048) != 0)
		{
			this.objectHoleType = reader.ReadString();
		}
	}
}
