using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class Bush : ObjectReal
{
	public bool canShake;

	public float shakeTime;

	public bool shakeOn;

	public float waitTime;

	public void SetVars()
	{
		base.Networkinteractable = true;
		this.chestMoneyTier = 1;
		this.bulletsCanPass = true;
		base.NetworkdamageThreshold = 5;
		this.canSpill = false;
		this.pickUppable = false;
		this.simpleObject = true;
		this.mouseable = false;
		this.noDestroyEffects = true;
		this.noDamageSound = true;
		this.specialDestroySound = "BushDestroy";
		this.noDamageNoise = true;
		this.chargeSpecialDestroy = true;
		base.NetworknoLight = true;
		this.lowInteractionPriority = true;
		this.noInterest = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.canShake = false;
		this.shakeTime = 0f;
		this.shakeOn = false;
		this.waitTime = 0f;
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
		while (!this.gc.loadComplete)
		{
			yield return null;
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
		this.gc.objectRealListUpdate.Add(this);
	}

	public void TurnOffShake()
	{
		this.gc.tileInfo.bushShakingPositions.Remove(this.tr.position);
		this.canShake = false;
		this.hasUpdate = false;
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
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		if (this.gc.serverPlayer)
		{
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (agent.objectMultExtra.hidden && Vector2.Distance(this.curPosition, agent.curPosition) < 0.64f)
				{
					agent.statusEffects.BecomeNotHidden();
					break;
				}
			}
		}
		base.DestroyMe(damagerObject);
	}

	public override void ObjectUpdate()
	{
		if (this.onCamera && this.canShake && this.gc.loadComplete)
		{
			if (this.shakeOn)
			{
				float num = 0f;
				float num2 = 0f;
				if (!this.destroyed && Time.timeScale != 0f)
				{
					num = global::UnityEngine.Random.Range(-0.06f, 0.06f);
					num2 = global::UnityEngine.Random.Range(-0.06f, 0.06f);
				}
				Vector3 vector = new Vector3(this.curPosition.x + num, this.curPosition.y + num2, this.tr.position.z);
				this.objectSprite.tr.position = vector;
				this.shakeTime += Time.deltaTime;
				if (this.shakeTime > this.waitTime)
				{
					this.shakeOn = false;
					this.shakeTime = 0f;
					this.waitTime = global::UnityEngine.Random.Range(2f, 2.5f);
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
