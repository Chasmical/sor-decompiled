using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;
using UnityEngine.Networking;

public class KillerPlant : ObjectReal
{
	public static List<Agent> recentlyHitAgents;

	public bool snapping;

	public Transform plantHeadContainer;

	public tk2dSprite plantHeadSprite;

	public Rigidbody2D plantHeadRb;

	private Animator plantHeadAnimator;

	private Movement movement;

	public bool justBit;

	public Agent snappingAtAgent;

	public bool didBiteAgent;

	public void SetVars()
	{
		base.Networkinteractable = false;
		this.noInterest = true;
		base.NetworkdamageThreshold = 30;
		base.NetworkhazardDamage = 10;
		this.pickUppable = false;
		this.customShadow = true;
		KillerPlant.recentlyHitAgents = new List<Agent>();
		this.usingObjectColliderChild = true;
		this.dangerousAttackable = true;
		this.specialDamageSound = "BulletHitAgent";
		this.needsObjectCollideStay = true;
		this.gc.extraObjectSprites.Add(this.plantHeadContainer.Find("ExtraSprite").GetComponent<ObjectSprite>());
		base.InvokeRepeating("PlantUpdate", 0.01f, 0.1f);
		base.StartCoroutine(this.WaitForLoadCompleteEarly());
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.snapping = false;
		this.justBit = false;
		this.snappingAtAgent = null;
		base.CancelInvoke();
		base.StopAllCoroutines();
		this.plantHeadSprite.SetSprite("KillerPlantHead");
		this.plantHeadContainer.localEulerAngles = Vector3.zero;
		this.plantHeadAnimator.speed = 1f;
		this.plantHeadContainer.transform.rotation = Quaternion.identity;
		this.plantHeadAnimator.Play("PlantNormal");
		this.pathingHelper.RevertAllVars();
	}

	protected override void Awake()
	{
		base.Awake();
		this.pathingHelper = this.tr.Find("PathingHelper").GetComponent<PlayfieldObject>();
		this.plantHeadContainer = this.tr.Find("ExtraSpriteContainer").transform;
		this.objectCollider = this.plantHeadContainer.Find("ExtraSprite").GetComponent<BoxCollider2D>();
		this.originalBoxColliderSize = this.objectCollider.size;
		this.originalBoxColliderOffset = this.objectCollider.offset;
		this.originalBoxColliderActive = this.objectCollider.enabled;
		this.plantHeadSprite = this.objectCollider.transform.Find("ExtraSpriteReal").GetComponent<tk2dSprite>();
		this.plantHeadAnimator = this.plantHeadContainer.GetComponent<Animator>();
		this.plantHeadRb = this.objectCollider.GetComponent<Rigidbody2D>();
		this.rb = this.plantHeadRb;
		this.movement = this.tr.Find("VisionHelper").GetComponent<Movement>();
		this.extraSprites.Add(this.objectSprite);
		this.extraSprites.Add(this.plantHeadContainer.Find("ExtraSprite").GetComponent<ObjectSprite>());
		this.SetVars();
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.extraSprites.Add(this.objectSprite);
		this.extraSprites.Add(this.plantHeadContainer.Find("ExtraSprite").GetComponent<ObjectSprite>());
		this.SetVars();
		this.pathingHelper.RecycleAwake();
	}

	private IEnumerator WaitForLoadCompleteEarly()
	{
		while (!this.gc.loadCompleteEarly)
		{
			yield return null;
		}
		this.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 11;
		this.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
		yield break;
	}

	public void PlantUpdate()
	{
		if (this.gc.loadComplete && this.activeObject && !this.snapping && !this.destroying && !this.destroyed)
		{
			float num = 9999f;
			Agent agent = null;
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent2 = this.gc.agentList[i];
				if (agent2.brain.active && !agent2.disappeared && !agent2.objectAgent && !agent2.ghost && (!this.gc.serverPlayer || agent2.isPlayer == 0 || agent2.localPlayer) && (this.gc.serverPlayer || agent2.localPlayer))
				{
					float num2 = Vector2.Distance(agent2.tr.position, this.tr.position);
					if (num2 < 1.5f && num2 < num && this.movement.HasLOSObject360(agent2) && this.movement.HasShotLineGlassWall(agent2, 0f))
					{
						num = num2;
						agent = agent2;
					}
				}
			}
			if (agent != null)
			{
				this.snappingAtAgent = agent;
				this.Snap(agent, true);
			}
		}
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		Debug.Log(extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (myAction == "Snap")
			{
				this.Snap(extraObject, false);
			}
		}
		this.noMoreObjectActions = false;
	}

	public void Snap(PlayfieldObject snappingAtObject, bool isLocal)
	{
		if (isLocal && this.gc.multiplayerMode)
		{
			this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "Snap", snappingAtObject.objectNetID);
		}
		this.snapping = true;
		Vector3 vector = snappingAtObject.tr.position - this.tr.position;
		vector.Normalize();
		float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
		this.plantHeadContainer.rotation = Quaternion.Euler(0f, 0f, num);
		this.plantHeadSprite.SetSprite("KillerPlantHeadBite");
		this.plantHeadAnimator.speed = 2f;
		this.plantHeadAnimator.Play("PlantSnap", 0, 0f);
	}

	public void StopSnap()
	{
		this.plantHeadContainer.transform.rotation = Quaternion.identity;
		this.snapping = false;
		if (!this.destroyed && !this.destroying)
		{
			this.plantHeadSprite.SetSprite("KillerPlantHead");
		}
		this.plantHeadAnimator.speed = 1f;
		this.plantHeadAnimator.Play("PlantNormal");
		this.snappingAtAgent = null;
	}

	public void Bite()
	{
		if (!this.destroyed && !this.destroying)
		{
			this.plantHeadSprite.SetSprite("KillerPlantHeadBite2");
			base.StartCoroutine(this.JustBit());
		}
	}

	public IEnumerator JustBit()
	{
		this.justBit = true;
		yield return null;
		yield return null;
		if (!this.didBiteAgent)
		{
			bool flag = false;
			if (this.snappingAtAgent != null && this.snappingAtAgent.isPlayer != 0)
			{
				flag = true;
			}
			if (flag)
			{
				this.gc.audioHandler.Play(this, "KillerPlantSnap");
			}
			else
			{
				this.gc.audioHandler.Play(this, "KillerPlantSnapOther");
			}
		}
		this.justBit = false;
		this.didBiteAgent = false;
		yield break;
	}

	public override void ObjectCollideStay(PlayfieldObject collidingObject, bool isTrigger)
	{
		base.ObjectCollide(collidingObject, isTrigger);
		if (this.justBit)
		{
			this.MyCollision(collidingObject);
		}
	}

	public void MyCollision(PlayfieldObject collidingObject)
	{
		if (collidingObject.CompareTag("Agent"))
		{
			Agent agent = (Agent)collidingObject;
			if (KillerPlant.recentlyHitAgents.Contains(agent))
			{
				return;
			}
			if (this.gc.serverPlayer && agent.isPlayer > 0 && !agent.localPlayer)
			{
				return;
			}
			if (!this.gc.serverPlayer && !agent.localPlayer)
			{
				return;
			}
			if (!agent.objectAgent && !agent.disappeared && !agent.ghost)
			{
				agent.Damage(this);
				if (!agent.bouncy)
				{
					agent.movement.KnockBackSameForEveryone(base.gameObject, 100f, this);
				}
				this.gc.audioHandler.Play(agent, "KillerPlantBite");
				this.didBiteAgent = true;
				base.StartCoroutine(this.RecentlyHit(agent));
			}
		}
	}

	private IEnumerator RecentlyHit(Agent myAgent)
	{
		KillerPlant.recentlyHitAgents.Add(myAgent);
		yield return new WaitForSeconds(0.1f);
		KillerPlant.recentlyHitAgents.Remove(myAgent);
		yield break;
	}

	public override void SimulateRb(bool isSimulated, bool changeStatus)
	{
		if (changeStatus)
		{
			this.simulatedRb = isSimulated;
		}
		if (this.activeObject && !this.destroying && !this.destroyed)
		{
			this.plantHeadRb.simulated = true;
		}
		else
		{
			this.plantHeadRb.simulated = false;
			this.plantHeadRb.Sleep();
		}
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
		else if (this.snapping)
		{
			this.plantHeadSprite.SetSprite("KillerPlantHeadBite");
			this.plantHeadAnimator.speed = 2f;
			this.plantHeadAnimator.Play("PlantSnap", 0, 0f);
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		base.DestroyMe(damagerObject);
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
