using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class DartTrap : ObjectReal
{
	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.shiftAmountEW = 0.2f;
		this.shiftAmountN = 0.36f;
		this.noInterest = true;
		this.attachedToWall = true;
		this.noWreckage = true;
		base.fireProof = true;
		this.mouseable = false;
		this.bulletsCanPass = true;
		this.meleeCanPass = true;
		this.OnFloor = true;
		base.noLight = true;
		base.fireProof = true;
		base.interactable = false;
		base.damageThreshold = 15;
		base.cantMakeFollowersAttack = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		base.StopAllCoroutines();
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
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (myAction == "FireDart")
			{
				this.FireDart((int)extraFloat, causerAgent, false);
			}
		}
		this.noMoreObjectActions = false;
	}

	public override void Trap(Agent myAgent)
	{
		base.Trap(myAgent);
		this.Operate(myAgent);
	}

	private IEnumerator FireAtIntervals()
	{
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		while (base.functional)
		{
			this.Operate(null);
			yield return new WaitForSeconds(1f);
		}
		yield break;
	}

	public void FireDart(int bulletNetID, Agent myAgent, bool canSendCmd)
	{
		if (this.gc.multiplayerMode && this.gc.playerAgent == myAgent && myAgent != null)
		{
			return;
		}
		Debug.Log("FireDart");
		Bullet bullet = this.gc.spawnerMain.SpawnBullet(this.tr.position, bulletStatus.Dart, this);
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
							bullet.tr.eulerAngles = new Vector3(0f, 0f, 90f);
						}
					}
					else
					{
						bullet.tr.eulerAngles = new Vector3(0f, 0f, 270f);
					}
				}
				else
				{
					bullet.tr.eulerAngles = new Vector3(0f, 0f, 180f);
				}
			}
			else
			{
				bullet.tr.eulerAngles = new Vector3(0f, 0f, 0f);
			}
		}
		bullet.movement.MoveForwardTransform(-0.16f);
		this.gc.audioHandler.Play(this, "TranquilizerFire");
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				Debug.Log("Do RpcFireDart");
				if (bulletNetID == -1)
				{
					bullet.bulletNetID = global::UnityEngine.Random.Range(0, 10000);
				}
				if (myAgent != null)
				{
					myAgent.objectMult.ObjectAction(this.objectNetID, "FireDart", string.Empty, (float)bullet.bulletNetID, NetworkInstanceId.Invalid);
				}
				else
				{
					this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "FireDart", string.Empty, (float)bullet.bulletNetID, NetworkInstanceId.Invalid);
				}
			}
			else if (canSendCmd)
			{
				if (bulletNetID == -1)
				{
					Debug.Log("Do CmdFireDart");
					bullet.bulletNetID = global::UnityEngine.Random.Range(0, 10000);
					this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "FireDart", string.Empty, (float)bullet.bulletNetID, NetworkInstanceId.Invalid);
				}
				else
				{
					bullet.bulletNetID = bulletNetID;
				}
			}
		}
	}

	public void Operate(Agent myAgent)
	{
		if (!base.destroyed)
		{
			this.FireDart(-1, null, true);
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
