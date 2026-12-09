using System;
using System.Collections;
using Pathfinding;
using UnityEngine;

public class SlimePuddle : ObjectReal
{
	public void SetVars()
	{
		this.OnFloor = true;
		base.interactable = false;
		this.bulletsCanPass = true;
		this.meleeCanPass = true;
		base.damageAccumulates = false;
		this.noInterest = true;
		base.noLight = true;
		base.fireProof = true;
		base.damageAccumulates = false;
		this.noShadow = true;
		this.onShadowLayer = true;
		this.usingObjectColliderChild = true;
		base.StartCoroutine(this.WaitForLoadCompleteEarly());
		base.SetSDangerousToWalk(true);
		this.dontRecycleOrDestroy = true;
		this.notRealObject = true;
		this.colliderSize = "InPrefab";
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		base.StopAllCoroutines();
		this.pathingHelper.RevertAllVars();
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
		this.pathingHelper = this.tr.Find("PathingHelper").GetComponent<PlayfieldObject>();
		this.objectCollider = this.tr.Find("ObjectColliderChild").GetComponent<BoxCollider2D>();
		this.originalBoxColliderSize = this.objectCollider.size;
		this.originalBoxColliderOffset = this.objectCollider.offset;
		this.originalBoxColliderActive = this.objectCollider.enabled;
		base.objectName = "SlimePuddle";
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
		this.objectCollider.enabled = true;
		this.pathingHelper.oga = this.pathingHelper.GetComponent<ObjectMultGeneric>();
		this.pathingHelper.RecycleAwake();
	}

	protected override void Start()
	{
		base.Start();
		bool serverPlayer = this.gc.serverPlayer;
		if (!this.gc.streamingWorld)
		{
			this.objectCollider.offset = new Vector2(0f, 0f);
			this.objectCollider.size = new Vector2(0.8f, 0.8f);
		}
	}

	private IEnumerator WaitForLoadCompleteEarly()
	{
		if (this.gc.streamingWorld)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else
		{
			if (this.gc.loadCompleteEarly)
			{
				yield return null;
			}
			while (!this.gc.loadCompleteEarly)
			{
				yield return null;
			}
		}
		this.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 11;
		this.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
		yield break;
	}

	public override void ObjectCollideStay(PlayfieldObject collidingObject, bool isTrigger)
	{
		base.ObjectCollideStay(collidingObject, isTrigger);
		if (collidingObject.isAgent && collidingObject.playfieldObjectAgent.justLandedFrame)
		{
			this.ObjectCollide(collidingObject, isTrigger);
		}
	}

	public override void ObjectCollide(PlayfieldObject collidingObject, bool isTrigger)
	{
		base.ObjectCollide(collidingObject, isTrigger);
		if (collidingObject.playfieldObjectType == "Agent")
		{
			Agent agent = (Agent)collidingObject;
			if (!agent.dead && !agent.ghost && !agent.objectAgent && !agent.hologram && agent.brain.active && !agent.statusEffects.hasStatusEffect("Poisoned"))
			{
				this.gc.audioHandler.Play(agent, "Poisoned");
				agent.statusEffects.AddStatusEffect("Poisoned");
			}
		}
	}
}
