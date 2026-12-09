using System;
using System.Collections;
using UnityEngine;

public class Bush : ObjectReal
{
	public bool canShake;

	public float shakeTime;

	public bool shakeOn;

	public float waitTime;

	public Transform realSpriteTr;

	public void SetVars()
	{
		base.interactable = true;
		this.chestMoneyTier = 1;
		this.bulletsCanPass = true;
		base.damageThreshold = 5;
		this.canSpill = false;
		this.pickUppable = false;
		this.simpleObject = true;
		this.mouseable = false;
		this.noDestroyEffects = true;
		this.noDamageSound = true;
		this.specialDestroySound = "BushDestroy";
		this.noDamageNoise = true;
		this.chargeSpecialDestroy = true;
		base.noLight = true;
		this.lowInteractionPriority = true;
		this.noInterest = true;
		this.realSpriteTr = this.objectSprite.transform.Find("RealSprite").transform;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.canShake = false;
		this.shakeTime = 0f;
		this.shakeOn = false;
		this.waitTime = 0f;
		this.realSpriteTr.localPosition = Vector3.zero;
		this.realSpriteTr.localScale = Vector3.one;
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
	}

	protected override void Start()
	{
		base.Start();
		if (!this.gc.serverPlayer)
		{
			base.StartCoroutine(this.ShakeCheck());
		}
	}

	private IEnumerator ShakeCheck()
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
			while (!this.gc.loadComplete)
			{
				yield return null;
			}
		}
		if (this.gc.tileInfo.bushShakingPositions.Contains(this.tr.position))
		{
			this.TurnOnShake();
		}
		yield break;
	}

	public void TurnOnShake()
	{
		if (!this.gc.tileInfo.bushShakingPositions.Contains(this.tr.position))
		{
			this.gc.tileInfo.bushShakingPositions.Add(this.tr.position);
		}
		this.hasUpdate = true;
		this.canShake = true;
		base.interactable = false;
		this.gc.objectRealListUpdate.Add(this);
	}

	public void TurnOffShake()
	{
		this.gc.tileInfo.bushShakingPositions.Remove(this.tr.position);
		this.canShake = false;
		this.hasUpdate = false;
		base.interactable = true;
		this.gc.objectRealListUpdate.Remove(this);
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.gc.playerAgent.objectMult.CallRpcStopBushShaking(this.tr.position);
		}
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		this.interactingAgent.statusEffects.BecomeHidden(this);
		base.StopInteraction();
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		if (!this.destroying)
		{
			if (this.gc.serverPlayer)
			{
				for (int i = 0; i < this.gc.agentList.Count; i++)
				{
					Agent agent = this.gc.agentList[i];
					if (agent.oma.hidden && (Vector2.Distance(this.curPosition, agent.curPosition) < 0.64f || agent.hiddenInObject == this))
					{
						agent.statusEffects.BecomeNotHidden();
						break;
					}
				}
			}
			base.DestroyMe(damagerObject);
		}
	}

	public override void ObjectUpdate()
	{
		if (this.onCamera && this.canShake && this.gc.loadComplete)
		{
			if (this.shakeOn)
			{
				float num = 0f;
				float num2 = 0f;
				if (!base.destroyed && Time.timeScale != 0f)
				{
					num = global::UnityEngine.Random.Range(-0.08f, 0.08f);
					num2 = global::UnityEngine.Random.Range(-0.08f, 0.08f);
				}
				Vector3 vector = new Vector3(this.curPosition.x + num, this.curPosition.y + num2, this.tr.position.z);
				this.realSpriteTr.position = vector;
				this.shakeTime += Time.deltaTime;
				if (this.shakeTime > this.waitTime)
				{
					this.shakeOn = false;
					this.shakeTime = 0f;
					this.waitTime = global::UnityEngine.Random.Range(2f, 2.5f);
					return;
				}
			}
			else
			{
				this.shakeTime += Time.deltaTime;
				if (this.shakeTime > this.waitTime)
				{
					this.shakeOn = true;
					this.shakeTime = 0f;
					this.waitTime = global::UnityEngine.Random.Range(0.75f, 1.25f);
				}
			}
		}
	}
}
