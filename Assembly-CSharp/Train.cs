using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Pathfinding;
using UnityEngine;
using UnityEngine.Networking;

public class Train : ObjectReal
{
	private string movementDirection;

	public bool agentsCanMove;

	[SyncVar]
	private Vector3 originalPosition;

	private GameObject myBlocker;

	private Vector3 pathingHelperOriginalPos;

	private Vector3 dangerHelperOriginalPos;

	public static List<Agent> recentlyHitAgents;

	private LightReal light1;

	private LightReal light2;

	private LightReal light3;

	private PlayfieldObject savedDamagerObject;

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		base.Networkinteractable = false;
		this.hazardType = "NoFlee";
		base.NetworkfireProof = true;
		this.fireDoesntDestroy = true;
		base.NetworkhazardDamage = 30;
		this.damageOnTouch = true;
		base.NetworkdamageThreshold = 50;
		base.NetworkdamageAccumulates = false;
		this.noInterest = true;
		this.agentsCanMove = true;
		this.collidersDontDisappear = true;
		this.importantToClient = true;
		this.movingObject = true;
		this.usingObjectColliderChild = true;
		Train.recentlyHitAgents = new List<Agent>();
		this.ambientAudio = "Train";
		this.specialCaseAmbient = true;
		this.hasUpdate = true;
		this.mustDestroyNotRecycle = true;
		if (this.gc.lightingType != "None")
		{
			base.StartCoroutine(this.SetLightingLater());
		}
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		string empty = string.Empty;
		this.NetworkoriginalPosition = Vector3.zero;
		this.myBlocker = null;
		this.pathingHelperOriginalPos = Vector3.zero;
		this.dangerHelperOriginalPos = Vector3.zero;
		base.StopAllCoroutines();
		this.dangerHelper.RevertAllVars();
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
		this.dangerHelper = this.tr.Find("DangerHelper").GetComponent<PlayfieldObject>();
		this.objectCollider = this.tr.Find("ObjectColliderChild").GetComponent<BoxCollider2D>();
		this.originalBoxColliderSize = this.objectCollider.size;
		this.originalBoxColliderOffset = this.objectCollider.offset;
		this.originalBoxColliderActive = this.objectCollider.enabled;
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
		this.objectCollider.enabled = true;
		this.dangerHelper.RecycleAwake();
	}

	private IEnumerator SetLightingLater()
	{
		yield return null;
		yield return null;
		if (!this.gc.serverPlayer)
		{
			while (this.tr.Find("LightReal(Clone)") == null)
			{
				yield return null;
			}
			this.lightReal = this.tr.Find("LightReal(Clone)").GetComponent<LightReal>();
		}
		this.lightReal.tr.localPosition = new Vector3(-0.24f, 0.24f);
		this.light1 = this.lightReal;
		this.light2 = this.gc.spawnerMain.SpawnLightReal(new Vector3(this.tr.position.x + 1.68f, this.tr.position.y + 0.24f), this, 1);
		this.light3 = this.gc.spawnerMain.SpawnLightReal(new Vector3(this.tr.position.x - 1.86f, this.tr.position.y + 0.24f), this, 1);
		yield break;
	}

	protected override void Start()
	{
		base.Start();
		if (this.gc.serverPlayer)
		{
			this.NetworkoriginalPosition = this.tr.position;
		}
		this.movementDirection = this.direction;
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
		this.objectCollider.offset = new Vector2(0f, 0.05f);
		this.objectCollider.size = new Vector2(5.12f, 0.42f);
		base.StartCoroutine(base.WaitToStartAmbientAudio());
		base.StartCoroutine(this.WaitToChangeSprite());
		if (!this.gc.serverPlayer)
		{
			base.StartCoroutine(this.RecalibratePositionAfterLoad());
		}
	}

	private IEnumerator RecalibratePositionAfterLoad()
	{
		while (!this.gc.loadCompleteReally)
		{
			yield return null;
		}
		this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "RecalibratePosition");
		yield break;
	}

	public void RecalibratePosition()
	{
		if (this.gc.serverPlayer)
		{
			this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "RecalibratePositionBack", this.tr.position.x);
		}
	}

	public void RecalibratePositionBack(float newPos)
	{
		if (!this.gc.serverPlayer)
		{
			this.tr.position = new Vector3(newPos, this.tr.position.y, this.tr.position.z);
		}
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (!(myAction == "RecalibratePosition"))
			{
				if (myAction == "RecalibratePositionBack")
				{
					this.RecalibratePositionBack(extraFloat);
				}
			}
			else
			{
				this.RecalibratePosition();
			}
		}
		this.noMoreObjectActions = false;
	}

	private IEnumerator WaitToChangeSprite()
	{
		if (this.movementDirection == "E")
		{
			while (this.objectShadow == null)
			{
				yield return null;
			}
			this.spr.scale = new Vector3(-1f, 1f, 1f);
			this.objectShadow.scale = new Vector3(-1f, 1f, 1f);
		}
		yield break;
	}

	public void SetupDanger()
	{
		Danger danger = this.gc.spawnerMain.SpawnDanger(this.dangerHelper, "FireSpewer", "Varied");
		float num = 35f;
		float num2 = 2f;
		if (!(this.direction == "N"))
		{
			if (!(this.direction == "S"))
			{
				if (this.direction == "E")
				{
					danger.GetComponent<BoxCollider2D>().size = new Vector2(num, num2);
					this.dangerHelper.tr.localPosition = new Vector3(this.dangerHelper.tr.localPosition.x + num / 2f - 0.64f, this.dangerHelper.tr.localPosition.y, this.dangerHelper.tr.localPosition.z);
				}
				else if (this.direction == "W")
				{
					danger.GetComponent<BoxCollider2D>().size = new Vector2(num, num2);
					this.dangerHelper.tr.localPosition = new Vector3(this.dangerHelper.tr.localPosition.x - num / 2f + 0.64f, this.dangerHelper.tr.localPosition.y, this.dangerHelper.tr.localPosition.z);
				}
			}
		}
		this.objectCollider.offset = new Vector2(0f, -0.06f);
		this.UpdateDanger();
		danger.noFlee = true;
		danger.GetComponent<GraphUpdateScene>().penaltyDelta = 0;
		this.gc.tileInfo.RefreshPenalties(this.dangerHelper.danger.tr.position);
		danger.GetComponent<GraphUpdateScene>().setTag = 0;
		this.dangerHelperOriginalPos = this.dangerHelper.transform.position;
		danger.tr.position = this.dangerHelper.tr.position;
		danger.curPosition = danger.tr.position;
	}

	public void DangerOff()
	{
		if (this.gc.serverPlayer)
		{
			for (int i = 0; i < this.dangerHelper.danger.colliderList.Count; i++)
			{
				if (this.dangerHelper.danger.colliderList[i] != null && this.dangerHelper.danger.colliderList[i].CompareTag("AgentSprite"))
				{
					Agent component = this.dangerHelper.danger.colliderList[i].transform.parent.transform.parent.GetComponent<Agent>();
					component.SetTempDontMove(false);
					component.SetTempRun(false, 0f);
				}
			}
			this.dangerHelper.danger.GetComponent<GraphUpdateScene>().penaltyDelta = 0;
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
		if (myAgent.mostRecentGoal == "Flee" || myAgent.mostRecentGoal == "FleeDanger" || myAgent.ghost)
		{
			return false;
		}
		base.SetMustStopAgentHelperPos(myAgent, this.direction);
		Vector3 position = myAgent.agentHelperTr.position;
		Vector3 position2 = myAgent.tr.position;
		this.curPosition = this.tr.position;
		if (this.direction == "N" || this.direction == "S")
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
		bool flag = false;
		if (!(collidingObject == null))
		{
			if (collidingObject.CompareTag("ObjectReal"))
			{
				bool flag2 = true;
				ObjectReal objectReal = (ObjectReal)collidingObject;
				if (!this.gc.serverPlayer)
				{
					return;
				}
				if (!objectReal.notRealObject)
				{
					if (objectReal.OnFloor)
					{
						objectReal.ObjectCollide(this, false);
					}
					else
					{
						if (objectReal.cantBeDestroyed)
						{
							flag2 = false;
						}
						else if (objectReal.damageThreshold >= 30 && !objectReal.damageAccumulates && collidingObject.objectName != "Window")
						{
							flag2 = false;
						}
						if (flag2)
						{
							objectReal.DestroyMeGeneric(this, null);
						}
						else
						{
							base.DestroyMeGeneric(this, null);
						}
					}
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
				if (Train.recentlyHitAgents.Contains(agent))
				{
					return;
				}
				if (!agent.objectAgent && !agent.disappeared && !agent.ghost && !agent.hologram)
				{
					agent.Damage(this);
					agent.movement.KnockBack(base.gameObject, 200f, this);
					this.gc.audioHandler.Play(agent, "MeleeHitAgentLarge");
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
				item.movement.KnockBack(base.gameObject, 200f, this);
				this.gc.audioHandler.Play(item, "BulletHitWall");
			}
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
		}
	}

	private IEnumerator RecentlyHit(Agent myAgent)
	{
		Train.recentlyHitAgents.Add(myAgent);
		yield return new WaitForSeconds(1f);
		Train.recentlyHitAgents.Remove(myAgent);
		yield break;
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.savedDamagerObject = damagerObject;
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		base.DestroyMe(damagerObject);
		global::UnityEngine.Object.Destroy(this.light1.gameObject);
		global::UnityEngine.Object.Destroy(this.light2.gameObject);
		global::UnityEngine.Object.Destroy(this.light3.gameObject);
	}

	public override void DestroyMe3()
	{
		if (this.gc.serverPlayer)
		{
			this.gc.spawnerMain.SpawnExplosion(this.savedDamagerObject, this.tr.position, "Big", false, -1, false, base.FindMustSpawnExplosionOnClients(this.savedDamagerObject));
		}
	}

	public override void ObjectUpdate()
	{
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
							float num = position.x - Time.deltaTime * 15f;
							this.tr.position = new Vector3(num, position.y, -2f + position.y * 100f / 100000f);
						}
					}
					else
					{
						float num = position.x + Time.deltaTime * 15f;
						this.tr.position = new Vector3(num, position.y, -2f + position.y * 100f / 100000f);
					}
				}
				else
				{
					float num = position.y - Time.deltaTime * 15f;
					this.tr.position = new Vector3(position.x, num, -2f + num * 100f / 100000f);
				}
			}
			else
			{
				float num = position.y + Time.deltaTime * 15f;
				this.tr.position = new Vector3(position.x, num, -2f + num * 100f / 100000f);
			}
		}
		if (this.movementDirection == "E")
		{
			if (this.tr.position.x >= 115.2f)
			{
				this.tr.position = this.originalPosition;
				if (this.fire != null)
				{
					this.fire.DestroyMe();
				}
			}
		}
		else if (this.movementDirection == "W" && this.tr.position.x <= -12.799999f)
		{
			this.tr.position = this.originalPosition;
			if (this.fire != null)
			{
				this.fire.DestroyMe();
			}
		}
		if (this.gc.serverPlayer && !this.destroyed && !this.destroying && this.dangerHelper.danger != null)
		{
			for (int i = 0; i < this.dangerHelper.danger.colliderList.Count; i++)
			{
				if (this.dangerHelper != null && this.dangerHelper.danger.colliderList[i] != null && this.dangerHelper.danger.colliderList[i].CompareTag("AgentSprite"))
				{
					Agent component = this.dangerHelper.danger.colliderList[i].transform.parent.transform.parent.GetComponent<Agent>();
					if (this.MustStop(component))
					{
						component.SetTempDontMove(true);
					}
					else
					{
						component.SetTempDontMove(false);
					}
				}
			}
			this.agentsCanMove = false;
		}
	}

	private void UNetVersion()
	{
	}

	public Vector3 NetworkoriginalPosition
	{
		get
		{
			return this.originalPosition;
		}
		[param: In]
		set
		{
			base.SetSyncVar<Vector3>(value, ref this.originalPosition, 1048576U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.originalPosition);
			return true;
		}
		bool flag2 = false;
		if ((base.syncVarDirtyBits & 1048576U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.originalPosition);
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
			this.originalPosition = reader.ReadVector3();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.originalPosition = reader.ReadVector3();
		}
	}
}
