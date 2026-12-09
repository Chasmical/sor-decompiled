using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;
using UnityEngine.Networking;

public class SawBlade : ObjectReal
{
	public string movementDirection;

	public bool agentsCanMove;

	private GameObject myBlocker;

	private Vector3 pathingHelperOriginalPos;

	private Vector3 dangerHelperOriginalPos;

	private Transform sawBladeTrack;

	public bool clientCanStartMoving;

	public static List<Agent> recentlyHitAgents;

	public bool doAnimate;

	public int animateSpriteID;

	public int animateSpriteID2;

	private bool foundWall;

	private int stepCount;

	private bool startedLate;

	private float animationCountdown;

	private int animationFrame;

	public Vector3 originalPosition
	{
		get
		{
			return this.ora.vector3_1;
		}
		set
		{
			this.ora.Networkvector3_1 = value;
		}
	}

	public Vector3 sawBladeTrackOriginalPos
	{
		get
		{
			return this.ora.vector3_2;
		}
		set
		{
			this.ora.Networkvector3_2 = value;
		}
	}

	public float northLimit
	{
		get
		{
			return this.ora.floatList[0];
		}
		set
		{
			this.ora.floatList[0] = value;
		}
	}

	public float southLimit
	{
		get
		{
			return this.ora.floatList[1];
		}
		set
		{
			this.ora.floatList[1] = value;
		}
	}

	public float eastLimit
	{
		get
		{
			return this.ora.floatList[2];
		}
		set
		{
			this.ora.floatList[2] = value;
		}
	}

	public float westLimit
	{
		get
		{
			return this.ora.floatList[3];
		}
		set
		{
			this.ora.floatList[3] = value;
		}
	}

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		base.interactable = false;
		this.hazardType = "NoFlee";
		base.fireProof = true;
		base.hazardDamage = 10;
		this.damageOnTouch = true;
		base.damageThreshold = 30;
		this.noInterest = true;
		this.agentsCanMove = true;
		this.startedLate = false;
		this.movingObject = true;
		this.movementDirection = "S";
		this.usingObjectColliderChild = true;
		this.animates = true;
		SawBlade.recentlyHitAgents = new List<Agent>();
		this.specialCaseAmbient = true;
		this.ambientAudio = "SawBladeRun";
		this.hasUpdate = true;
		this.powerBoxShutDown = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.movementDirection = string.Empty;
		this.agentsCanMove = false;
		Vector3 zero = Vector3.zero;
		this.myBlocker = null;
		this.pathingHelperOriginalPos = Vector3.zero;
		this.dangerHelperOriginalPos = Vector3.zero;
		this.sawBladeTrackOriginalPos = Vector3.zero;
		this.clientCanStartMoving = false;
		this.northLimit = 0f;
		this.southLimit = 0f;
		this.eastLimit = 0f;
		this.westLimit = 0f;
		this.doAnimate = false;
		this.animateSpriteID = 0;
		this.animateSpriteID2 = 0;
		this.foundWall = false;
		this.stepCount = 0;
		this.dangerHelper.RevertAllVars();
		this.pathingHelper.RevertAllVars();
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
		this.dangerHelper = this.tr.Find("DangerHelper").GetComponent<PlayfieldObject>();
		this.pathingHelper = this.tr.Find("PathingHelper").GetComponent<PlayfieldObject>();
		this.objectCollider = this.tr.Find("ObjectColliderChild").GetComponent<BoxCollider2D>();
		this.originalBoxColliderSize = this.objectCollider.size;
		this.originalBoxColliderOffset = this.objectCollider.offset;
		this.originalBoxColliderActive = this.objectCollider.enabled;
		this.sawBladeTrack = this.tr.Find("SawBladeTrack").transform;
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
		this.dangerHelper.RecycleAwake();
		this.pathingHelper.RecycleAwake();
	}

	protected override void Start()
	{
		base.Start();
		if (this.gc.serverPlayer)
		{
			this.eastLimit = 99999f;
			this.northLimit = 99999f;
		}
		if (this.gc.levelTheme != 1)
		{
			base.objectName = "SawBlade";
			base.RemoveMe();
			return;
		}
		base.StartCoroutine(this.StartLate());
	}

	private IEnumerator StartLate()
	{
		while (!this.gc.loadLevel.startedSetupMore)
		{
			yield return null;
		}
		this.startedLate = true;
		if (this.gc.serverPlayer)
		{
			this.originalPosition = this.tr.position;
		}
		float myDir = 0f;
		string direction = base.direction;
		if (direction != null)
		{
			if (!(direction == "N"))
			{
				if (!(direction == "S"))
				{
					if (!(direction == "E"))
					{
						if (direction == "W")
						{
							myDir = 90f;
							this.dangerHelper.tr.rotation = Quaternion.Euler(0f, 0f, 90f);
						}
					}
					else
					{
						myDir = 270f;
						this.dangerHelper.tr.rotation = Quaternion.Euler(0f, 0f, 90f);
					}
				}
				else
				{
					myDir = 180f;
				}
			}
			else
			{
				myDir = 0f;
			}
		}
		this.movementDirection = base.direction;
		this.tr.rotation = Quaternion.Euler(0f, 0f, myDir);
		this.spr.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
		Vector2 pos = Vector2.zero;
		while (!this.foundWall && this.stepCount < 100)
		{
			this.stepCount++;
			pos = Vector2.zero;
			if (base.direction == "E")
			{
				pos = new Vector2(this.originalPosition.x + (float)this.stepCount * 0.64f, this.originalPosition.y);
			}
			else if (base.direction == "W")
			{
				pos = new Vector2(this.originalPosition.x - (float)this.stepCount * 0.64f, this.originalPosition.y);
			}
			else if (base.direction == "N")
			{
				pos = new Vector2(this.originalPosition.x, this.originalPosition.y + (float)this.stepCount * 0.64f + 0.08f);
			}
			else if (base.direction == "S")
			{
				pos = new Vector2(this.originalPosition.x, this.originalPosition.y - (float)this.stepCount * 0.64f);
			}
			this.myBlocker = this.gc.tileInfo.IsOverlappingBlocker(pos);
			if (this.myBlocker != null)
			{
				this.foundWall = true;
			}
		}
		if (this.stepCount > 6)
		{
			this.stepCount = 6;
		}
		if (base.direction == "E")
		{
			this.eastLimit = pos.x;
			this.westLimit = this.originalPosition.x;
			this.eastLimit -= 0.64f;
		}
		else if (base.direction == "W")
		{
			this.westLimit = pos.x;
			this.eastLimit = this.originalPosition.x;
			this.westLimit += 0.64f;
		}
		else if (base.direction == "N")
		{
			this.northLimit = pos.y;
			this.southLimit = this.originalPosition.y;
			this.northLimit -= 0.64f;
		}
		else if (base.direction == "S")
		{
			this.southLimit = pos.y;
			this.northLimit = this.originalPosition.y;
			this.southLimit += 0.64f;
		}
		this.sawBladeTrack.localScale = new Vector3(1f, (float)this.stepCount + 1f, 1f);
		this.sawBladeTrack.GetComponent<tk2dSprite>().SetSprite("SawBladeTrack");
		if (this.myBlocker == null)
		{
			Debug.LogError("Couldn't find Blocker for SawBlade");
			base.RemoveMe();
		}
		else
		{
			if (base.direction == "N")
			{
				this.sawBladeTrack.position = new Vector3(this.tr.position.x, (this.tr.position.y + this.myBlocker.transform.position.y) / 2f - 0.64f, this.sawBladeTrack.transform.position.z);
			}
			if (base.direction == "S")
			{
				this.sawBladeTrack.position = new Vector3(this.tr.position.x, (this.tr.position.y + this.myBlocker.transform.position.y) / 2f + 0.64f, this.sawBladeTrack.transform.position.z);
			}
			else if (base.direction == "E")
			{
				this.sawBladeTrack.position = new Vector3((this.tr.position.x + this.myBlocker.transform.position.x) / 2f - 0.32f, this.tr.position.y - 0.08f, this.sawBladeTrack.transform.position.z);
			}
			else if (base.direction == "W")
			{
				this.sawBladeTrack.position = new Vector3((this.tr.position.x + this.myBlocker.transform.position.x) / 2f + 0.32f, this.tr.position.y - 0.08f, this.sawBladeTrack.transform.position.z);
			}
			if (this.gc.serverPlayer)
			{
				this.sawBladeTrackOriginalPos = this.sawBladeTrack.position;
			}
			if (this.gc.serverPlayer)
			{
				try
				{
					this.SetupDanger();
				}
				catch
				{
					Debug.LogError("Couldn't set up danger: " + this);
				}
			}
			base.StartCoroutine(base.WaitToStartAmbientAudio());
			base.StartCoroutine(this.SetAnimationFrames());
		}
		yield break;
	}

	private IEnumerator SetAnimationFrames()
	{
		while (base.direction == string.Empty)
		{
			yield return null;
		}
		string dir = string.Empty;
		if (base.direction == "E" || base.direction == "W")
		{
			dir = "E";
		}
		this.animateSpriteID = this.spr.GetSpriteIdByName("SawBlade" + dir);
		this.animateSpriteID2 = this.spr.GetSpriteIdByName("SawBlade" + dir + "2");
		yield break;
	}

	public void SetupDanger()
	{
		Danger danger = this.gc.spawnerMain.SpawnDanger(this.dangerHelper, "SawBlade", "Varied");
		this.pathingHelper.GetComponent<BoxCollider2D>().size = new Vector2(1f, Vector2.Distance(this.tr.position, this.myBlocker.transform.position));
		this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2((this.tr.position.x + this.myBlocker.transform.position.x) / 2f, (this.tr.position.y + this.myBlocker.transform.position.y) / 2f);
		if (base.direction == "N")
		{
			danger.GetComponent<BoxCollider2D>().size = new Vector2(3f, Vector2.Distance(this.tr.position, this.myBlocker.transform.position) - 0.32f);
			danger.GetComponent<BoxCollider2D>().transform.position = new Vector2((this.tr.position.x + this.myBlocker.transform.position.x) / 2f, (this.tr.position.y + this.myBlocker.transform.position.y) / 2f - 0.16f);
		}
		else if (base.direction == "S")
		{
			danger.GetComponent<BoxCollider2D>().size = new Vector2(3f, Vector2.Distance(this.tr.position, this.myBlocker.transform.position) - 0.64f);
			danger.GetComponent<BoxCollider2D>().transform.position = new Vector2((this.tr.position.x + this.myBlocker.transform.position.x) / 2f, (this.tr.position.y + this.myBlocker.transform.position.y) / 2f + 0.32f);
		}
		else if (base.direction == "E")
		{
			danger.GetComponent<BoxCollider2D>().size = new Vector2(Vector2.Distance(this.tr.position, this.myBlocker.transform.position) - 0.32f, 3f);
			danger.GetComponent<BoxCollider2D>().transform.position = new Vector2((this.tr.position.x + this.myBlocker.transform.position.x) / 2f - 0.16f, (this.tr.position.y + this.myBlocker.transform.position.y) / 2f);
		}
		else if (base.direction == "W")
		{
			danger.GetComponent<BoxCollider2D>().size = new Vector2(Vector2.Distance(this.tr.position, this.myBlocker.transform.position) - 0.32f, 3f);
			danger.GetComponent<BoxCollider2D>().transform.position = new Vector2((this.tr.position.x + this.myBlocker.transform.position.x) / 2f + 0.16f, (this.tr.position.y + this.myBlocker.transform.position.y) / 2f);
		}
		if (base.direction == "N" || base.direction == "S")
		{
			danger.GetComponent<BoxCollider2D>().size = new Vector2(3f, 1.5f);
			this.objectCollider.size = new Vector2(0.1f, 0.4f);
			this.objectCollider.offset = new Vector2(0f, -0.04f);
		}
		else
		{
			danger.GetComponent<BoxCollider2D>().size = new Vector2(1.5f, 3f);
			this.objectCollider.size = new Vector2(0.1f, 0.4f);
			this.objectCollider.offset = new Vector2(0.06f, 0f);
		}
		this.UpdateDanger();
		danger.noFlee = true;
		danger.GetComponent<GraphUpdateScene>().penaltyDelta = 0;
		danger.GetComponent<GraphUpdateScene>().Apply();
		this.gc.tileInfo.RefreshPenalties(this.dangerHelper.danger.tr.position);
		danger.GetComponent<GraphUpdateScene>().setTag = 0;
		danger.GetComponent<GraphUpdateScene>().Apply();
		this.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 7;
		this.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
		this.pathingHelperOriginalPos = this.pathingHelper.transform.position;
		this.dangerHelperOriginalPos = this.dangerHelper.transform.position;
		danger.tr.position = this.tr.position;
		danger.curPosition = danger.tr.position;
		this.pathingHelper.tr.position = this.tr.position;
	}

	public void DangerOff()
	{
		if (this.gc.serverPlayer)
		{
			List<Collider2D> colliderList = this.dangerHelper.danger.colliderList;
			for (int i = 0; i < colliderList.Count; i++)
			{
				Collider2D collider2D = colliderList[i];
				if (collider2D != null && collider2D.CompareTag("AgentSprite"))
				{
					Agent agent = collider2D.GetComponent<ObjectSprite>().agent;
					agent.SetTempDontMove(false);
				}
			}
			this.dangerHelper.danger.GetComponent<GraphUpdateScene>().penaltyDelta = 0;
			this.dangerHelper.danger.GetComponent<GraphUpdateScene>().Apply();
			this.gc.tileInfo.RefreshPenalties(this.dangerHelper.danger.tr.position);
			this.dangerHelper.danger.DestroyMe(false);
		}
	}

	private void UpdateDanger()
	{
		this.dangerHelper.danger.GetComponent<GraphUpdateScene>().penaltyDelta = 100000;
		base.StartCoroutine(this.gc.spawnerMain.UpdateDangerAfterLoad(this.dangerHelper.danger));
	}

	public bool MustStop(Agent myAgent)
	{
		if (myAgent.dontStopForDanger || !base.functional || myAgent.ghost)
		{
			return false;
		}
		base.SetMustStopAgentHelperPos(myAgent, base.direction);
		Vector3 position = myAgent.agentHelperTr.position;
		Vector3 position2 = myAgent.tr.position;
		this.curPosition = this.tr.position;
		if (base.direction == "N" || base.direction == "S")
		{
			if (this.curPosition.x - position2.x > 0.5f || this.curPosition.x - position2.x < -0.5f)
			{
				if (position.x > this.curPosition.x && position2.x < this.curPosition.x)
				{
					return true;
				}
				if (position.x < this.curPosition.x && position2.x > this.curPosition.x)
				{
					return true;
				}
			}
		}
		else if (this.curPosition.y - position2.y > 0.5f || this.curPosition.y - position2.y < -0.5f)
		{
			if (position.y > this.curPosition.y && position2.y < this.curPosition.y)
			{
				return true;
			}
			if (position.y < this.curPosition.y && position2.y > this.curPosition.y)
			{
				return true;
			}
		}
		return false;
	}

	public new void ChangePathing()
	{
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			if (this.gc.agentList[i].pathing == 1)
			{
				this.gc.agentList[i].pathfindingAI.rePath = true;
			}
		}
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (myAction == "StartMoving")
			{
				if (!this.clientCanStartMoving)
				{
					this.clientCanStartMoving = true;
					this.tr.position = this.originalPosition;
				}
			}
		}
		this.noMoreObjectActions = false;
	}

	public override void ObjectCollide(PlayfieldObject collidingObject, bool isTrigger)
	{
		base.ObjectCollide(collidingObject, isTrigger);
		this.MyCollision(collidingObject);
	}

	public override void ObjectCollideWall(GameObject collidingObject, bool isTrigger)
	{
		base.ObjectCollideWall(collidingObject, isTrigger);
		this.MyCollision(null);
	}

	public void MyCollision(PlayfieldObject collidingObject)
	{
		if (!base.functional)
		{
			return;
		}
		bool flag = false;
		if (collidingObject == null)
		{
			flag = true;
		}
		else if (collidingObject.CompareTag("ObjectReal"))
		{
			ObjectReal objectReal = (ObjectReal)collidingObject;
			if (!objectReal.notRealObject && !objectReal.OnFloor)
			{
				flag = true;
			}
		}
		else if (collidingObject.CompareTag("Agent"))
		{
			Agent agent = (Agent)collidingObject;
			if (this.gc.serverPlayer && agent.isPlayer > 0 && !agent.localPlayer)
			{
				return;
			}
			if (!this.gc.serverPlayer && !agent.localPlayer)
			{
				return;
			}
			if (SawBlade.recentlyHitAgents.Contains(agent))
			{
				return;
			}
			if (!agent.objectAgent && !agent.disappeared && !agent.ghost && !agent.hologram)
			{
				agent.Damage(this);
				agent.movement.KnockBack(base.gameObject, 115f, this);
				this.gc.audioHandler.Play(agent, "SawBladeHit");
				base.StartCoroutine(this.RecentlyHit(agent));
			}
		}
		else if (collidingObject.CompareTag("Item"))
		{
			Item item = (Item)collidingObject;
			if (!this.gc.serverPlayer)
			{
				return;
			}
			item.Damage(this);
			item.movement.KnockBack(base.gameObject, 115f, this);
			this.gc.audioHandler.Play(item, "BulletHitWall");
		}
		if (flag)
		{
			if (this.movementDirection == "N")
			{
				this.movementDirection = "S";
			}
			else if (this.movementDirection == "S")
			{
				this.movementDirection = "N";
			}
			else if (this.movementDirection == "E")
			{
				this.movementDirection = "W";
			}
			else if (this.movementDirection == "W")
			{
				this.movementDirection = "E";
			}
			if (this.gc.serverPlayer && this.gc.multiplayerMode && (this.movementDirection == "N" || this.movementDirection == "E"))
			{
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "StartMoving");
			}
		}
	}

	private IEnumerator RecentlyHit(Agent myAgent)
	{
		SawBlade.recentlyHitAgents.Add(myAgent);
		yield return new WaitForSeconds(0.3f);
		SawBlade.recentlyHitAgents.Remove(myAgent);
		yield break;
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public void AnimationSequence()
	{
		if (!this.destroying && this.activeObject && this.spawnedShadow && this.onCamera)
		{
			this.animationCountdown -= Time.deltaTime;
			if (this.animationCountdown <= 0f)
			{
				if (this.animationFrame == 0 && base.functional)
				{
					base.ChangeSpriteByID(this.animateSpriteID2);
					this.animationFrame = 1;
				}
				else
				{
					base.ChangeSpriteByID(this.animateSpriteID);
					this.animationFrame = 0;
				}
				this.animationCountdown = 0.1f;
			}
		}
	}

	public void ToggleFunctional()
	{
		if (base.functional)
		{
			this.MakeNonFunctional(null);
		}
		else
		{
			this.MakeFunctional();
		}
	}

	public override void MakeFunctional()
	{
		base.MakeFunctional();
		if (!base.functional)
		{
			base.functional = true;
			this.SimulateRb(true, true);
			base.StartCoroutine(base.WaitToStartAmbientAudio());
		}
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (base.functional)
		{
			base.functional = false;
			this.gc.audioHandler.Stop(this, "SawBladeRun");
			if (this.rb != null)
			{
				this.SimulateRb(false, true);
			}
		}
	}

	public override void SimulateRb(bool isSimulated, bool changeStatus)
	{
		if (changeStatus)
		{
			this.simulatedRb = isSimulated;
		}
		if (!isSimulated && this.rb != null)
		{
			this.rb.Sleep();
		}
		if (this.activeObject && !this.destroying && !base.destroyed)
		{
			this.objectSprite.rb.simulated = true;
		}
		else
		{
			this.objectSprite.rb.simulated = false;
			this.objectSprite.rb.Sleep();
		}
	}

	public override void ObjectUpdate()
	{
		if (!this.gc.serverPlayer && !this.clientCanStartMoving)
		{
			return;
		}
		if (base.destroyed || this.destroying || !this.startedLate)
		{
			return;
		}
		if (this.activeObject)
		{
			if (base.functional)
			{
				if (!this.simulatedRb)
				{
					this.SimulateRb(true, true);
				}
				Vector3 position = this.tr.position;
				string text = this.movementDirection;
				if (text != null)
				{
					if (!(text == "N"))
					{
						if (!(text == "S"))
						{
							if (!(text == "E"))
							{
								if (text == "W")
								{
									if (position.x < this.westLimit)
									{
										this.MyCollision(null);
									}
									float num = position.x - Time.deltaTime * 3f;
									this.tr.position = new Vector3(num, position.y, -2f + position.y * 100f / 100000f);
								}
							}
							else
							{
								if (position.x > this.eastLimit)
								{
									this.MyCollision(null);
								}
								float num = position.x + Time.deltaTime * 3f;
								this.tr.position = new Vector3(num, position.y, -2f + position.y * 100f / 100000f);
							}
						}
						else
						{
							if (position.y < this.southLimit)
							{
								this.MyCollision(null);
							}
							float num = position.y - Time.deltaTime * 3f;
							this.tr.position = new Vector3(position.x, num, -2f + num * 100f / 100000f);
						}
					}
					else
					{
						if (position.y > this.northLimit)
						{
							this.MyCollision(null);
						}
						float num = position.y + Time.deltaTime * 3f;
						this.tr.position = new Vector3(position.x, num, -2f + num * 100f / 100000f);
					}
				}
			}
			this.sawBladeTrack.position = this.sawBladeTrackOriginalPos;
		}
		if (this.gc.serverPlayer && !base.destroyed && !this.destroying)
		{
			if (this.dangerHelper != null)
			{
				List<Collider2D> colliderList = this.dangerHelper.danger.colliderList;
				for (int i = 0; i < colliderList.Count; i++)
				{
					Collider2D collider2D = colliderList[i];
					if (collider2D != null && collider2D.CompareTag("AgentSprite"))
					{
						Agent agent = collider2D.GetComponent<ObjectSprite>().agent;
						if (this.MustStop(agent))
						{
							agent.SetTempDontMove(true);
						}
						else
						{
							agent.SetTempDontMove(false);
						}
					}
				}
			}
			this.agentsCanMove = false;
		}
		if (!base.destroyed && !this.destroying)
		{
			this.AnimationSequence();
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		base.DestroyMe(damagerObject);
		this.SimulateRb(false, true);
	}

	private void UNetVersion()
	{
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		bool flag2;
		return flag2 || flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
	}
}
