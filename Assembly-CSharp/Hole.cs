using System;
using System.Collections;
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

	public ObjectMultHole objectMultHole;

	public string objectHoleType
	{
		get
		{
			return this.objectMultHole.objectHoleType;
		}
		set
		{
			this.objectMultHole.NetworkobjectHoleType = value;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		this.isHole = true;
		this.holePos = base.transform.position;
		this.boxCollider = base.GetComponent<BoxCollider2D>();
		this.objectMultHole = base.GetComponent<ObjectMultHole>();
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
			return;
		}
		this.gc.holeList.Add(this);
	}

	private void Start()
	{
		this.originalLocation = this.tr.position;
		this.curPosition = this.tr.position;
		this.tileInfo = this.gc.scriptObject.GetComponent<TileInfo>();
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
		try
		{
			if (this.objectHoleType != "" && this.objectHoleType != null)
			{
				this.ObjectHoleAppear(this.objectHoleType);
			}
		}
		catch
		{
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
		if (!this.gc.serverPlayer)
		{
			while (!this.gc.loadCompleteEarly)
			{
				yield return null;
			}
		}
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
			if (this.gc.levelFeeling == "WarZone")
			{
				if (this.gc.levelTheme == 0)
				{
					this.spr.SetSprite("HoleDug1");
				}
				else if (this.gc.levelTheme == 1)
				{
					this.spr.SetSprite("HoleDug2");
				}
				else if (this.gc.levelTheme == 2)
				{
					this.spr.SetSprite("HoleDug3");
				}
				else if (this.gc.levelTheme == 3)
				{
					this.spr.SetSprite("HoleDug4");
				}
				else if (this.gc.levelTheme == 4)
				{
					this.spr.SetSprite("HoleDug5");
				}
			}
			else
			{
				this.spr.SetSprite("ManholeHole");
			}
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
		this.objectHoleType = holeType;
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
				if (component.dead && component.disappeared)
				{
					return;
				}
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
				if (component.isPlayer == 0 && !component.bouncy && !component.dead && !component.frozen && !component.dizzy && !component.oma.mindControlled && !component.statusEffects.hasStatusEffect("Paralyzed") && !component.electrocuted && !this.holeJustOpened)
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
				if ((component.rb.velocity.magnitude < 8f || !component.bouncy) && !component.ghost && !component.FellInHole() && !component.jumped && (component.agentSpriteTransform.localScale.x <= 1f || !this.smallHole))
				{
					if (component.isPlayer > 0 && component.localPlayer)
					{
						component.mainGUI.HideEverything();
						component.mainGUI.invInterface.HideTarget();
						component.worldSpaceGUI.HideEverything();
						component.mainGUI.invInterface.HideDraggedItem();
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
						if (component.brain.Goals.Count > 0)
						{
							component.brain.Goals[0].Terminate();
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
					component.statusEffects.RemoveStatusEffect("Electrocuted");
					this.agentsInHole++;
					this.gc.audioHandler.Play(component, "FallInHole");
					string text = "Fell In Hole: ";
					Agent agent = component;
					Debug.Log(text + ((agent != null) ? agent.ToString() : null));
					component.Say("");
					component.fellInHole = true;
					component.fellInHoleLocal = true;
					if (component.dead)
					{
						component.fellInHoleWhileDead = true;
					}
					component.UnTrip();
					component.UnJump();
					if (component.isPlayer > 0 && component.localPlayer)
					{
						this.gc.playerControl.SetCantPressGameplayButtons("FellInHole", 0, component.isPlayer - 1);
						component.mainGUI.invInterface.HideTarget();
					}
					component.agentHitboxScript.wholeBodyMode = 0;
					component.movement.SetPhysics("Normal");
					component.GetComponent<CircleCollider2D>().enabled = false;
					component.statusEffects.Disappear();
					component.GetComponent<Rigidbody2D>().isKinematic = false;
					if (component.isPlayer != 0 && component.localPlayer)
					{
						component.mainGUI.invInterface.PutDraggedItemBack();
					}
					this.gc.spawnerMain.SpawnStateIndicator(component, "NoAnim");
					if ((this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode) && component.isPlayer > 0 && component.playerIdentifier != null)
					{
						component.playerIdentifier.SetActive(false);
					}
					component.justDied = true;
					component.justDied2 = true;
					component.statusEffects.StartCoroutine(component.statusEffects.JustDiedChange());
					component.gun.gunContainerTr.transform.Find("GunContainer2").transform.localPosition = Vector3.zero;
					if (component.gun.visibleGun != null)
					{
						component.gun.HideGun();
					}
					component.statusEffects.ExitBox(false);
					component.statusEffects.RemoveInvisibleLimited();
					component.melee.meleeHitbox.SetDisabled();
					component.bulletsCanPass = true;
					component.meleeCanPass = true;
					component.fakeDead = true;
					component.agentHitboxScript.MustRefresh();
					component.agentSpriteTransform.gameObject.SetActive(true);
					component.relationships.StopAgentsUnderMindControl();
					component.relationships.StopMindControl();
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
					this.gc.audioHandler.Fade(component, "WaterCannonFire");
					this.gc.audioHandler.Fade(component, "WaterCannonLoop");
					this.gc.audioHandler.Fade(component, "ResearchGunFire");
					this.gc.audioHandler.Fade(component, "ResearchGunLoop");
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
					component.StartCoroutine(component.AgentFell(this, this.trapDoor));
					return;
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
			if (!component.FellInHole())
			{
				component.SetOverHole(false);
				TileData tileData = this.gc.tileInfo.GetTileData(component.tr.position);
				if (!tileData.prisonOpened)
				{
					component.prisoner = tileData.prison;
					return;
				}
				component.prisoner = 0;
				return;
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
}
