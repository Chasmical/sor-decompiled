using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
	private GameController gc;

	private Vector2 target;

	private Vector3 target2;

	private Vector2 prevPosition;

	public PhysicsMaterial2D normalPhysics;

	public PhysicsMaterial2D bouncyPhysics;

	public PhysicsMaterial2D bouncyLightPhysics;

	private GameObject objectTarget;

	private PlayfieldObject playfieldObject;

	public bool isPlayfieldObject;

	private Agent agent;

	private PathfindingAI pathfindingAI;

	private Rigidbody2D rb;

	private Transform tr;

	private CircleCollider2D myCircleCollider;

	public LayerMask myLayerMask;

	public LayerMask myLayerMaskItemsCanPass;

	public LayerMask myLayerMaskEfficient;

	public LayerMask myLayerMaskShotLine;

	public LayerMask myLayerMaskAimTarget;

	public LayerMask myLayerMaskAllObjects;

	public LayerMask myLayerMaskAllObjectsAndDoors;

	public LayerMask myLayerMaskGlassWall;

	private string tagWall = "Wall";

	private string tagObjectReal = "ObjectReal";

	private string tagAgentSprite = "AgentSprite";

	private string tagDangerDetector = "DangerDetector";

	private string tagFire = "Fire";

	private RaycastHit2D[] hitsAlloc;

	private Collider2D myCollider;

	public bool isAgent;

	public static List<int> recentlySpilledAngles = new List<int>();

	public bool knockBackBumpedRecently;

	public bool continueBumping;

	public Coroutine knockBackBumpWait2Coroutine;

	public Coroutine knockBackAfterCoroutine;

	public Coroutine stunLockCoroutine;

	public string curPhysicsType;

	public Coroutine stopChargingFailSafeCoroutine;

	public float dizzyCountdown;

	public float EWDizzyDir;

	public float NSDizzyDir;

	public float chargingForwardInPlaceTime;

	public Vector3 prevChargePos;

	public float mostRecentTargetRot;

	public bool wasWalking;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.rb = base.GetComponent<Rigidbody2D>();
		this.tr = base.transform;
		this.myCircleCollider = base.GetComponent<CircleCollider2D>();
		this.hitsAlloc = new RaycastHit2D[15];
		this.playfieldObject = base.GetComponent<PlayfieldObject>();
		if (this.playfieldObject != null)
		{
			this.isPlayfieldObject = true;
		}
		this.agent = base.GetComponent<Agent>();
		if (this.agent != null)
		{
			this.isAgent = true;
		}
	}

	private void Start()
	{
	}

	public void RevertAllVars()
	{
		this.SetPhysics("ReallyNormal");
		this.knockBackBumpedRecently = false;
		this.continueBumping = false;
		this.knockBackBumpWait2Coroutine = null;
		this.knockBackAfterCoroutine = null;
		this.stunLockCoroutine = null;
		this.stopChargingFailSafeCoroutine = null;
		this.dizzyCountdown = 0f;
		this.EWDizzyDir = 0f;
		this.NSDizzyDir = 0f;
		this.chargingForwardInPlaceTime = 0f;
		this.prevChargePos = Vector3.zero;
		this.mostRecentTargetRot = 0f;
		this.wasWalking = false;
	}

	public void MoveNormal(int speed, tk2dCamera myCamera)
	{
		this.RotateToObject(this.objectTarget);
		this.MoveForwardAtSpeed(30);
	}

	public void Teleport(float x, float y)
	{
		this.Teleport(new Vector2(x, y));
	}

	public void Teleport(Vector2 newPosition)
	{
		this.tr.position = newPosition;
		this.MultiplayerTeleport();
	}

	public void Teleport(Vector3 newPosition)
	{
		this.tr.position = newPosition;
		this.MultiplayerTeleport();
	}

	public void MultiplayerTeleport()
	{
		if (this.gc.multiplayerMode && this.isPlayfieldObject)
		{
			if (this.gc.serverPlayer)
			{
				this.playfieldObject.networkRigidbody.ServerTeleport(this.tr.position, this.tr.rotation);
				return;
			}
			if (this.isAgent && this.agent.localPlayer)
			{
				this.agent.objectMult.CmdMovementTeleport(this.tr.position, this.tr.rotation);
			}
		}
	}

	public void SetPositionTransform(int x, int y)
	{
		Vector2 vector = new Vector2((float)x, (float)y);
		this.tr.position = vector;
		this.MultiplayerTeleport();
	}

	public void SetPositionRigidBody(int x, int y)
	{
		Vector2 vector = new Vector2((float)x, (float)y);
		this.rb.MovePosition(vector);
		this.MultiplayerTeleport();
	}

	public void SetPositionToObject(GameObject otherObject)
	{
		this.tr.position = new Vector3(otherObject.transform.position.x, otherObject.transform.position.y, this.tr.position.z);
		this.MultiplayerTeleport();
	}

	public void SetPositionToMouse(tk2dCamera myCamera)
	{
		try
		{
			this.tr.position = myCamera.ScreenCamera.ScreenToWorldPoint(Input.mousePosition);
			Vector3 vector = new Vector3(this.tr.position.x, this.tr.position.y, -1f);
			this.Teleport(vector);
		}
		catch
		{
		}
	}

	public float GetDistance(GameObject object1, GameObject object2)
	{
		return Vector2.Distance(object1.transform.position, object2.transform.position);
	}

	public float GetDistanceMouse(GameObject object1, tk2dCamera myCamera)
	{
		return Vector2.Distance(object1.transform.position, myCamera.ScreenCamera.ScreenToWorldPoint(Input.mousePosition));
	}

	public void MoveForwardRBExact(float distance)
	{
		Vector2 vector = (Quaternion.AngleAxis(this.tr.eulerAngles.z, Vector3.forward) * Vector3.up).normalized * distance;
		this.rb.MovePosition(this.rb.position + vector);
	}

	public void MoveForwardRBExactOffset(float distance)
	{
		Vector2 vector = (Quaternion.AngleAxis(this.tr.eulerAngles.z, Vector3.forward) * Vector3.right).normalized * distance;
		this.rb.MovePosition(this.rb.position + vector);
	}

	public void MoveForwardTransform(float distance)
	{
		this.tr.Translate(Vector2.up * distance, Space.Self);
	}

	public void MoveForwardAtSpeed(int speed)
	{
		Vector2 vector = (Quaternion.AngleAxis(this.tr.eulerAngles.z, Vector3.forward) * Vector3.up).normalized * (float)speed;
		this.rb.MovePosition(this.rb.position + vector * Time.deltaTime);
	}

	public void RotateToObject(GameObject otherObject)
	{
		this.RotateToObject(otherObject.transform);
	}

	public void RotateToObjectTr(GameObject otherObject)
	{
		this.RotateToObjectTr(otherObject.transform);
	}

	public void RotateToObject(PlayfieldObject otherObject)
	{
		if (!(otherObject == null))
		{
			this.RotateToObject(otherObject.tr);
		}
	}

	public void RotateToObjectTr(PlayfieldObject otherObject)
	{
		if (!(otherObject == null))
		{
			this.RotateToObjectTr(otherObject.tr);
		}
	}

	public void RotateToObject(Transform otherObjectTr)
	{
		Vector3 vector = otherObjectTr.position - this.tr.position;
		vector.Normalize();
		float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
		this.rb.rotation = num;
	}

	public void RotateToObjectTr(Transform otherObjectTr)
	{
		Vector3 vector = otherObjectTr.position - this.tr.position;
		vector.Normalize();
		float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
		this.tr.rotation = Quaternion.Euler(0f, 0f, num);
	}

	public void RotateToObjectOffset(GameObject otherObject)
	{
		Vector3 vector = otherObject.transform.position - this.tr.position;
		vector.Normalize();
		float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
		this.rb.rotation = num - 90f;
	}

	public void RotateToObjectOffsetTr(GameObject otherObject)
	{
		Vector3 vector = otherObject.transform.position - this.tr.position;
		vector.Normalize();
		float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
		this.tr.rotation = Quaternion.Euler(0f, 0f, num - 90f);
	}

	public void RotateToAgent(Agent otherAgent)
	{
		Vector3 vector = otherAgent.curPosLateUpdate - this.agent.curPosLateUpdate;
		vector.Normalize();
		float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
		this.rb.rotation = num;
	}

	public void RotateToAgentTr(Agent otherAgent)
	{
		Vector3 vector = otherAgent.curPosLateUpdate - this.agent.curPosLateUpdate;
		vector.Normalize();
		float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
		this.tr.rotation = Quaternion.Euler(0f, 0f, num);
	}

	public void RotateAwayObjectOffset(GameObject otherObject)
	{
		Vector3 vector = otherObject.transform.position - this.tr.position;
		vector.Normalize();
		float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
		this.rb.rotation = num - 270f;
	}

	public void RotateAwayObjectOffsetTr(GameObject otherObject)
	{
		Vector3 vector = otherObject.transform.position - this.tr.position;
		vector.Normalize();
		float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
		this.tr.rotation = Quaternion.Euler(0f, 0f, num - 270f);
	}

	public void RotateToPosition(Vector3 pos)
	{
		Vector3 vector = pos - this.tr.position;
		vector.Normalize();
		float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
		this.rb.rotation = num;
	}

	public void RotateToPositionTr(Vector3 pos)
	{
		Vector3 vector = pos - this.tr.position;
		vector.Normalize();
		float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
		this.tr.rotation = Quaternion.Euler(0f, 0f, num);
	}

	public void RotateToPositionOffset(Vector3 pos)
	{
		Vector3 vector = pos - this.tr.position;
		vector.Normalize();
		float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
		this.rb.rotation = num - 90f;
	}

	public void RotateToPositionOffsetTr(Vector3 pos)
	{
		Vector3 vector = pos - this.tr.position;
		vector.Normalize();
		float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
		this.tr.rotation = Quaternion.Euler(0f, 0f, num - 90f);
	}

	public void RotateToMouse(tk2dCamera myCamera)
	{
		Vector3 vector = myCamera.ScreenCamera.ScreenToWorldPoint(Input.mousePosition) - this.tr.position;
		vector.Normalize();
		float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
		this.rb.rotation = num - 90f;
	}

	public void RotateToMouseTr(tk2dCamera myCamera)
	{
		Vector3 vector = myCamera.ScreenCamera.ScreenToWorldPoint(Input.mousePosition) - this.tr.position;
		vector.Normalize();
		float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
		this.tr.rotation = Quaternion.Euler(0f, 0f, num - 90f);
	}

	public void RotateToMouseOffset(tk2dCamera myCamera)
	{
		Vector3 vector = myCamera.ScreenCamera.ScreenToWorldPoint(Input.mousePosition) - this.tr.position;
		vector.Normalize();
		float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
		this.rb.rotation = num;
	}

	public void RotateToMouseTrOffset(tk2dCamera myCamera)
	{
		Vector3 vector = myCamera.ScreenCamera.ScreenToWorldPoint(Input.mousePosition) - this.tr.position;
		vector.Normalize();
		float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
		this.tr.rotation = Quaternion.Euler(0f, 0f, num);
	}

	public void RotateToAngle(float angle)
	{
		this.rb.MoveRotation(angle);
	}

	public void RotateToAngleTransform(float angle)
	{
		this.tr.rotation = Quaternion.Euler(0f, 0f, angle);
	}

	public void AutoAim(Agent myAgent, PlayfieldObject target, Bullet bullet)
	{
		Vector2 zero;
		if (target.CompareTag("Agent"))
		{
			float x = target.rb.velocity.x;
			float y = target.rb.velocity.y;
			float num = (float)bullet.speed;
			float num2 = x * x;
			if (float.IsNaN(num2))
			{
				num2 = 0f;
			}
			float num3 = y * y;
			if (float.IsNaN(num3))
			{
				num3 = 0f;
			}
			float num4 = num * num;
			if (float.IsNaN(num4))
			{
				num4 = 0f;
			}
			float num5 = num2 + num3 - num4;
			float num6 = 2f * (x * (target.tr.position.x - myAgent.tr.position.x) + y * (target.tr.position.y - myAgent.tr.position.y));
			float num7 = (target.tr.position.x - myAgent.tr.position.x) * (target.tr.position.x - myAgent.tr.position.x);
			if (float.IsNaN(num7))
			{
				num7 = 0f;
			}
			float num8 = (target.tr.position.y - myAgent.tr.position.y) * (target.tr.position.y - myAgent.tr.position.y);
			if (float.IsNaN(num8))
			{
				num8 = 0f;
			}
			float num9 = num7 + num8;
			float num10 = num6 * num6;
			if (float.IsNaN(num10))
			{
				num10 = 0f;
			}
			float num11 = num10 - 4f * num5 * num9;
			if (num11 >= 0f)
			{
				float num12 = Mathf.Sqrt(num11);
				if (float.IsNaN(num12))
				{
					num12 = 0f;
				}
				float num13 = (-num6 + num12) / (2f * num5);
				float num14 = (-num6 - num12) / (2f * num5);
				float num15 = 0f;
				if (num13 < num14 && num13 > 0f)
				{
					num15 = num13;
				}
				else if (num14 < num13 && num14 > 0f)
				{
					num15 = num14;
				}
				else if (num13 > 0f)
				{
					num15 = num13;
				}
				else if (num14 > 0f)
				{
					num15 = num14;
				}
				float num16 = num15 * x + target.tr.position.x;
				float num17 = num15 * y + target.tr.position.y;
				zero = new Vector2(num16, num17);
				Vector3 vector = new Vector3(zero.x, zero.y, this.tr.position.z) - this.tr.position;
				vector.Normalize();
				if (myAgent.movement.HasLOSPosition(zero, "Normal", myAgent, target) || (!this.gc.serverPlayer && !myAgent.localPlayer))
				{
					float num18 = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
					this.tr.rotation = Quaternion.Euler(0f, 0f, num18 - 90f);
				}
			}
		}
		else
		{
			zero = new Vector2(target.tr.position.x, target.tr.position.y);
			Vector3 vector2 = new Vector3(zero.x, zero.y, this.tr.position.z) - this.tr.position;
			vector2.Normalize();
			if (myAgent.movement.HasLOSPosition(zero, "Normal", myAgent, target))
			{
				float num19 = Mathf.Atan2(vector2.y, vector2.x) * 57.29578f;
				this.tr.rotation = Quaternion.Euler(0f, 0f, num19 - 90f);
			}
		}
		zero = Vector2.zero;
	}

	public PlayfieldObject FindAimTarget(bool mustUseProjectileSpecialAbility, bulletStatus bulletType)
	{
		List<PlayfieldObject> list = new List<PlayfieldObject>();
		float num = 45f;
		float num2 = 0f;
		Vector3 vector = Vector3.zero;
		bool flag = false;
		if (this.agent.agentInvDatabase.equippedWeapon.itemType != "WeaponProjectile" && !mustUseProjectileSpecialAbility)
		{
			flag = true;
			num2 = 4f;
			if (this.agent.melee.specialLunge)
			{
				num += 45f;
				num2 += 2f;
			}
		}
		if (!flag)
		{
			num2 = 13.44f;
		}
		if (this.agent.isPlayer == 0)
		{
			this.agent.agentHelperTr.localPosition = new Vector3(0.32f, 0f, 0f);
			vector = this.agent.agentHelperTr.position - this.tr.position;
			vector.Normalize();
			this.agent.agentHelperTr.localPosition = Vector3.zero;
		}
		else if (this.agent.controllerType == "Keyboard")
		{
			if (!this.gc.sessionDataBig.trackpadMode)
			{
				vector = this.agent.agentCamera.actualCamera.ScreenCamera.ScreenToWorldPoint(Input.mousePosition) - this.tr.position;
				vector.Normalize();
			}
			else
			{
				this.agent.agentHelperTr.localPosition = new Vector3(0.32f, 0f, 0f);
				vector = this.agent.agentHelperTr.position - this.tr.position;
				vector.Normalize();
				this.agent.agentHelperTr.localPosition = Vector3.zero;
			}
		}
		else if (this.agent.target.AttackTowardTarget())
		{
			vector = this.agent.target.tr.position - this.tr.position;
			vector.Normalize();
		}
		else
		{
			this.agent.agentHelperTr.localPosition = new Vector3(0.32f, 0f, 0f);
			vector = this.agent.agentHelperTr.position - this.tr.position;
			vector.Normalize();
			this.agent.agentHelperTr.localPosition = Vector3.zero;
		}
		List<Agent> activeBrainAgentList = this.gc.activeBrainAgentList;
		for (int i = 0; i < activeBrainAgentList.Count; i++)
		{
			Agent agent = activeBrainAgentList[i];
			relStatus relCode = agent.relationships.GetRelCode(this.agent);
			bool flag2 = false;
			if (agent.oma.hidden && !agent.objectAgent && !agent.agentColliderNormal.enabled)
			{
				flag2 = true;
			}
			if (agent != this.agent && agent.brain.active && !agent.dead && !flag2 && !agent.butlerBot && !agent.mechEmpty && (relCode == relStatus.Hostile || relCode == relStatus.Annoyed || relCode == relStatus.Neutral) && !agent.ghost && !agent.hologram && !agent.invisible && !agent.disappeared)
			{
				float num3 = Vector2.Distance(this.agent.tr.position, agent.tr.position);
				if (num3 < num2)
				{
					GameObject gameObject = agent.go;
					if (this.gc.multiplayerMode && gameObject.CompareTag("Agent"))
					{
						PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
						if ((this.gc.serverPlayer && component.playfieldObjectAgent.isPlayer != 0 && !component.playfieldObjectAgent.localPlayer) || (!this.gc.serverPlayer && !component.playfieldObjectAgent.localPlayer))
						{
							gameObject = gameObject.transform.GetChild(0).transform.GetChild(0).gameObject;
						}
					}
					Vector2 vector2 = agent.tr.position - this.tr.position;
					float num4 = Vector2.Angle(vector2, vector);
					float num5 = Mathf.Clamp(1f / num3 * 60f, 0f, 40f);
					if (num4 < (num + num5) * 0.5f)
					{
						int num6 = Physics2D.RaycastNonAlloc(this.tr.position, vector2.normalized, this.hitsAlloc, this.agent.LOSRange, this.myLayerMask);
						float num7 = 1000000f;
						for (int j = 0; j < num6; j++)
						{
							RaycastHit2D raycastHit2D = this.hitsAlloc[j];
							this.myCollider = raycastHit2D.collider;
							if (this.myCollider.CompareTag(this.tagWall))
							{
								if (Vector2.Distance(this.tr.position, raycastHit2D.collider.transform.position) < num7)
								{
									num7 = Vector2.Distance(this.tr.position, raycastHit2D.collider.transform.position);
								}
							}
							else if (this.myCollider.CompareTag(this.tagObjectReal))
							{
								ObjectReal component2 = raycastHit2D.collider.GetComponent<ObjectReal>();
								if ((component2.objectName == "Door" || component2.blocksView || (component2.damageThreshold >= 15 && !component2.bulletsCanPass)) && Vector2.Distance(this.tr.position, raycastHit2D.collider.transform.position) < num7)
								{
									num7 = Vector2.Distance(this.tr.position, raycastHit2D.collider.transform.position);
								}
							}
							else if (this.myCollider.CompareTag(this.tagAgentSprite))
							{
								Agent agent2 = raycastHit2D.collider.transform.GetComponent<AgentColliderBox>().objectSprite.agent;
								if (agent2.relationships.GetRelCode(this.agent) != relStatus.Hostile && this.agent != agent2 && agent2 != agent && !agent2.dead && Vector2.Distance(this.tr.position, raycastHit2D.collider.transform.position) < num7)
								{
									num7 = Vector2.Distance(this.tr.position, raycastHit2D.collider.transform.position);
								}
							}
						}
						for (int k = 0; k < num6; k++)
						{
							RaycastHit2D raycastHit2D2 = this.hitsAlloc[k];
							GameObject gameObject2 = raycastHit2D2.collider.gameObject;
							if (raycastHit2D2.collider.CompareTag(this.tagAgentSprite))
							{
								gameObject2 = raycastHit2D2.collider.GetComponent<AgentColliderBox>().objectSprite.go;
							}
							if (gameObject2 == gameObject && Vector2.Distance(this.tr.position, raycastHit2D2.collider.transform.position) < num7 && (!flag || relCode == relStatus.Hostile || relCode == relStatus.Annoyed || relCode == relStatus.Neutral))
							{
								list.Add(agent);
								agent.aimAtAngle = num4;
								agent.aimAtDistance = num3;
							}
						}
					}
				}
			}
		}
		if ((!this.agent.agentInvDatabase.equippedWeapon.doesNoDamage && !mustUseProjectileSpecialAbility) || bulletType == bulletStatus.Laser)
		{
			List<ObjectReal> objectRealList = this.gc.objectRealList;
			for (int l = 0; l < objectRealList.Count; l++)
			{
				ObjectReal objectReal = objectRealList[l];
				if ((objectReal.destroyForQuest != null || objectReal.attractAutoAim) && objectReal.functional && this.isAgent && (!flag || !objectReal.dontAttractMelee))
				{
					float num8 = Vector2.Distance(this.agent.tr.position, objectReal.tr.position);
					if (num8 < 13.44f)
					{
						GameObject go = objectReal.go;
						Vector2 vector3 = objectReal.transform.position - this.tr.position;
						float num9 = Vector2.Angle(vector3, vector);
						float num10 = Mathf.Clamp(1f / num8 * 60f, 0f, 40f);
						if (num9 < (num + num10) * 0.5f)
						{
							int num11 = Physics2D.RaycastNonAlloc(this.tr.position, vector3.normalized, this.hitsAlloc, this.agent.LOSRange, this.myLayerMask);
							float num12 = 1000000f;
							for (int m = 0; m < num11; m++)
							{
								RaycastHit2D raycastHit2D3 = this.hitsAlloc[m];
								this.myCollider = raycastHit2D3.collider;
								if (this.myCollider.CompareTag(this.tagWall))
								{
									if (Vector2.Distance(this.tr.position, raycastHit2D3.collider.transform.position) < num12)
									{
										num12 = Vector2.Distance(this.tr.position, raycastHit2D3.collider.transform.position);
									}
								}
								else if (this.myCollider.CompareTag(this.tagObjectReal))
								{
									ObjectReal component3 = raycastHit2D3.collider.GetComponent<ObjectReal>();
									if ((component3.objectName == "Door" || component3.blocksView || (component3.damageThreshold >= 15 && !component3.bulletsCanPass)) && component3 != objectReal && Vector2.Distance(this.tr.position, raycastHit2D3.collider.transform.position) < num12)
									{
										num12 = Vector2.Distance(this.tr.position, raycastHit2D3.collider.transform.position);
									}
								}
								else if (this.myCollider.CompareTag(this.tagAgentSprite))
								{
									Agent agent3 = raycastHit2D3.collider.transform.GetComponent<AgentColliderBox>().objectSprite.agent;
									if (agent3.relationships.GetRelCode(this.agent) != relStatus.Hostile && this.agent != agent3 && !agent3.dead && Vector2.Distance(this.tr.position, raycastHit2D3.collider.transform.position) < num12)
									{
										num12 = Vector2.Distance(this.tr.position, raycastHit2D3.collider.transform.position);
									}
								}
							}
							for (int n = 0; n < num11; n++)
							{
								RaycastHit2D raycastHit2D4 = this.hitsAlloc[n];
								GameObject gameObject3 = raycastHit2D4.collider.gameObject;
								if (raycastHit2D4.collider.CompareTag(this.tagAgentSprite))
								{
									gameObject3 = raycastHit2D4.collider.GetComponent<AgentColliderBox>().objectSprite.go;
								}
								if (gameObject3 == go && Vector2.Distance(this.tr.position, raycastHit2D4.collider.transform.position) < num12)
								{
									list.Add(objectReal);
									objectReal.aimAtAngle = num9;
									objectReal.aimAtDistance = num8;
								}
							}
						}
					}
				}
			}
		}
		if (list.Count > 0)
		{
			relStatus relStatus = relStatus.Neutral;
			float num13 = 10000f;
			float num14 = 10000f;
			float num15 = 10000f;
			bool flag3 = false;
			PlayfieldObject playfieldObject = null;
			for (int num16 = list.Count - 1; num16 >= 0; num16--)
			{
				PlayfieldObject playfieldObject2 = list[num16];
				if (playfieldObject2.CompareTag("Agent"))
				{
					Agent agent4 = (Agent)playfieldObject2;
					relStatus relStatus2 = agent4.relationships.GetRelCode(this.agent);
					if (relStatus2 == relStatus.Hostile)
					{
						relStatus = relStatus.Hostile;
					}
					else if (agent4.killForQuest != null)
					{
						relStatus = relStatus.Hostile;
						relStatus2 = relStatus.Hostile;
					}
					else if (relStatus2 == relStatus.Annoyed && relStatus == relStatus.Neutral)
					{
						relStatus = relStatus.Annoyed;
					}
					if (relStatus2 == relStatus.Hostile)
					{
						if (playfieldObject2.aimAtAngle < num14)
						{
							num14 = agent4.aimAtAngle;
							playfieldObject = agent4;
							flag3 = false;
						}
					}
					else if (relStatus2 != relStatus.Hostile && relStatus != relStatus.Hostile && !flag3 && playfieldObject2.aimAtAngle < num15)
					{
						num15 = agent4.aimAtAngle;
						playfieldObject = agent4;
						flag3 = false;
					}
				}
				else if (playfieldObject2.CompareTag("ObjectReal"))
				{
					ObjectReal objectReal2 = (ObjectReal)playfieldObject2;
					if ((relStatus != relStatus.Hostile || objectReal2.destroyForQuest != null || objectReal2.objectAgent != null || objectReal2.aimAtObject) && playfieldObject2.aimAtAngle < num13)
					{
						num13 = playfieldObject2.aimAtAngle;
						playfieldObject = playfieldObject2;
						flag3 = true;
					}
				}
			}
			return playfieldObject;
		}
		return null;
	}

	public void Throw(float strength)
	{
		Vector2 vector = (Quaternion.AngleAxis(this.tr.eulerAngles.z, Vector3.forward) * Vector3.up).normalized;
		this.rb.AddForce(vector * Mathf.Clamp(strength * 5f, 5f, 50f), ForceMode2D.Impulse);
		base.StartCoroutine(this.Testtt());
	}

	private IEnumerator Testtt()
	{
		yield return null;
		yield break;
	}

	public void Spill(float strength, GameObject towardObject, GameObject awayObject)
	{
		Quaternion rotation = this.tr.rotation;
		int num;
		do
		{
			num = Random.Range(0, 360);
		}
		while (Movement.recentlySpilledAngles.Contains(num));
		Movement.recentlySpilledAngles.Add(num);
		if (Movement.recentlySpilledAngles.Count > 5)
		{
			Movement.recentlySpilledAngles.RemoveAt(0);
		}
		if (towardObject == null && awayObject == null)
		{
			this.RotateToAngleTransform((float)num);
		}
		else if (towardObject != null)
		{
			this.RotateToObjectOffset(towardObject);
			this.MoveForwardTransform(0.16f);
		}
		else if (awayObject != null)
		{
			if (awayObject.name.Contains("Melee"))
			{
				this.tr.rotation = awayObject.GetComponent<Melee>().meleeContainerTr.rotation;
				this.tr.eulerAngles = new Vector3(this.tr.eulerAngles.x, this.tr.eulerAngles.y, this.tr.eulerAngles.z - 90f);
			}
			else if (awayObject.name.Contains("Bullet") && awayObject != null)
			{
				this.tr.rotation = awayObject.transform.rotation;
			}
			else if (awayObject.CompareTag("Item"))
			{
				this.tr.rotation = awayObject.transform.rotation;
			}
			else
			{
				this.RotateToAngleTransform((float)num);
			}
			this.RotateToAngleTransform(Random.Range(this.tr.eulerAngles.z - 90f, this.tr.eulerAngles.z + 90f));
			this.MoveForwardTransform(0.16f);
			strength = (float)Random.Range(50, 120);
		}
		Vector2 vector = (Quaternion.AngleAxis(this.tr.eulerAngles.z, Vector3.forward) * Vector3.up).normalized;
		this.rb.AddForce(vector * strength * 5f * 0.01f, ForceMode2D.Impulse);
		this.tr.rotation = rotation;
	}

	public float FindKnockBackStrength(float strength)
	{
		int num = 360;
		if (this.agent == null)
		{
			return Mathf.Clamp(strength, 0f, (float)num);
		}
		bool flag = false;
		if (this.agent.dead && !this.agent.justDied)
		{
			flag = true;
		}
		float num2;
		if (this.agent.statusEffects.hasTrait("KnockbackMore") && !flag)
		{
			num2 = Mathf.Clamp(strength * 1.5f, 0f, (float)num);
		}
		else if (this.agent.statusEffects.hasTrait("KnockbackLess") && !flag)
		{
			num2 = Mathf.Clamp(strength / 1.5f, 0f, (float)num);
		}
		else if (this.agent.statusEffects.hasTrait("KnockbackLess2") && !flag)
		{
			num2 = Mathf.Clamp(strength / 2f, 0f, (float)num);
		}
		else
		{
			num2 = Mathf.Clamp(strength, 0f, (float)num);
		}
		if (this.gc.challenges.Contains("BigKnockbackForAll"))
		{
			num2 = Mathf.Clamp(num2 * 1.5f, 0f, (float)num);
		}
		if (this.agent.disappeared)
		{
			num2 = 0f;
		}
		if (this.agent.mechEmpty)
		{
			num2 = 0f;
		}
		if (this.agent.oma.bodyGuarded && this.agent.dead && !this.agent.fellInHole && !this.agent.justDied)
		{
			num2 = 0f;
		}
		return num2;
	}

	public void SetRecentlyKnockedBack(PlayfieldObject knockerObject)
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				if (!(knockerObject != null))
				{
					this.playfieldObject.recentlyKnockedBack = 2f;
					return;
				}
				if (knockerObject.playfieldObjectType == "Agent")
				{
					Agent agent = (Agent)knockerObject;
					if (agent != null && agent.isPlayer != 0 && !agent.localPlayer)
					{
						this.playfieldObject.recentlyKnockedBack = 2f;
						return;
					}
				}
				else
				{
					if (knockerObject.playfieldObjectType == "Bullet")
					{
						this.playfieldObject.recentlyKnockedBack = 2f;
						return;
					}
					if (knockerObject.playfieldObjectType == "Explosion")
					{
						this.playfieldObject.recentlyKnockedBack = 2f;
						return;
					}
				}
			}
			else
			{
				this.playfieldObject.recentlyKnockedBack = 2f;
			}
		}
	}

	public void KnockBack(GameObject otherObject, float strength, PlayfieldObject knockerObject)
	{
		if (this.isAgent)
		{
			if (this.agent.disappeared)
			{
				return;
			}
			this.agent.knockBackFrom = this.agent.tr.position;
		}
		this.SetRecentlyKnockedBack(knockerObject);
		this.playfieldObject.knockedByObject = knockerObject;
		strength = this.FindKnockBackStrength(strength);
		float rotation = this.rb.rotation;
		this.RotateToObject(otherObject);
		Vector3 vector = Quaternion.AngleAxis(this.tr.eulerAngles.z, Vector3.forward) * Vector3.right;
		try
		{
			vector = Quaternion.AngleAxis(this.rb.rotation, Vector3.forward) * Vector3.right;
		}
		catch
		{
		}
		Vector2 vector2 = -vector.normalized;
		this.SetPhysics("Normal");
		this.rb.AddForce(vector2 * Mathf.Clamp(strength * 5f * 0.01f, 0f, 15f), ForceMode2D.Impulse);
		this.rb.rotation = rotation;
		this.TurnOnCollisionMult(false);
		this.BouncyPhysics(strength);
	}

	public void KnockBackSameForEveryone(GameObject otherObject, float strength, PlayfieldObject knockerObject)
	{
		if (this.isAgent)
		{
			if (this.agent.disappeared)
			{
				return;
			}
			this.agent.knockBackFrom = this.agent.tr.position;
		}
		this.SetRecentlyKnockedBack(knockerObject);
		this.playfieldObject.knockedByObject = knockerObject;
		float rotation = this.rb.rotation;
		this.RotateToObject(otherObject);
		Vector3 vector = Quaternion.AngleAxis(this.tr.eulerAngles.z, Vector3.forward) * Vector3.right;
		try
		{
			vector = Quaternion.AngleAxis(this.rb.rotation, Vector3.forward) * Vector3.right;
		}
		catch
		{
		}
		Vector2 vector2 = -vector.normalized;
		this.SetPhysics("Normal");
		this.rb.AddForce(vector2 * Mathf.Clamp(strength * 5f * 0.01f, 0f, 15f), ForceMode2D.Impulse);
		this.rb.rotation = rotation;
		this.TurnOnCollisionMult(false);
		this.BouncyPhysics(strength);
	}

	public void KnockBackCharge(GameObject otherObject, float strength, PlayfieldObject knockerObject)
	{
		if (this.isAgent)
		{
			if (this.agent.disappeared)
			{
				return;
			}
			this.agent.knockBackFrom = this.agent.tr.position;
		}
		this.SetRecentlyKnockedBack(knockerObject);
		this.playfieldObject.knockedByObject = knockerObject;
		strength = this.FindKnockBackStrength(strength);
		Quaternion rotation = this.tr.rotation;
		this.RotateToObject(otherObject);
		Vector2 vector = -(Quaternion.AngleAxis(this.rb.rotation, Vector3.forward) * Vector3.right).normalized;
		this.rb.AddForce(vector * Mathf.Clamp(strength * 5f * 0.01f, 0f, 15f), ForceMode2D.Impulse);
		this.tr.rotation = rotation;
		this.TurnOnCollisionMult(false);
	}

	public void KnockBackRocket(Vector3 rot, float strength, PlayfieldObject knockerObject)
	{
		if (this.isAgent)
		{
			if (this.agent.disappeared)
			{
				return;
			}
			this.agent.knockBackFrom = this.agent.tr.position;
		}
		this.SetRecentlyKnockedBack(knockerObject);
		this.playfieldObject.knockedByObject = knockerObject;
		strength = this.FindKnockBackStrength(strength);
		Quaternion rotation = this.tr.rotation;
		this.tr.rotation = Quaternion.Euler(rot.x, rot.y, rot.z - 90f);
		Vector2 vector = -(Quaternion.AngleAxis(this.tr.eulerAngles.z, Vector3.forward) * Vector3.right).normalized;
		this.SetPhysics("Normal");
		this.rb.AddForce(vector * Mathf.Clamp(strength * 5f * 0.01f, 0f, 15f), ForceMode2D.Impulse);
		this.tr.rotation = rotation;
		this.TurnOnCollisionMult(false);
		this.BouncyPhysics(strength);
	}

	public void KnockBackItem(GameObject otherObject, float strength, PlayfieldObject knockerObject)
	{
		if (this.isAgent)
		{
			if (this.agent.disappeared)
			{
				return;
			}
			this.agent.knockBackFrom = this.agent.tr.position;
		}
		this.SetRecentlyKnockedBack(knockerObject);
		this.playfieldObject.knockedByObject = knockerObject;
		strength = this.FindKnockBackStrength(strength);
		Movement component = otherObject.GetComponent<Movement>();
		Vector2 vector = new Vector2(-(component.prevPosition.x - this.tr.position.x) * strength, -(component.prevPosition.y - this.tr.position.y) * strength);
		this.SetPhysics("Normal");
		this.rb.AddForce(vector, ForceMode2D.Impulse);
		this.BouncyPhysics(strength);
	}

	public void KnockBackBump(PlayfieldObject otherObject, float strength, PlayfieldObject knockerObject)
	{
		if (this.isAgent && this.agent.disappeared)
		{
			return;
		}
		this.knockBackBumpedRecently = true;
		this.playfieldObject.knockedByObject = knockerObject;
		strength = this.FindKnockBackStrength(strength);
		float rotation = this.rb.rotation;
		this.RotateToObject(otherObject);
		Vector2 vector = -(Quaternion.AngleAxis(this.rb.rotation, Vector3.forward) * Vector3.right).normalized * strength * 5f * 0.01f;
		this.rb.AddForce(vector, ForceMode2D.Impulse);
		this.rb.rotation = rotation;
		base.StartCoroutine(this.KnockBackBumpWait());
		if (this.knockBackBumpWait2Coroutine != null)
		{
			base.StopCoroutine(this.knockBackBumpWait2Coroutine);
		}
		this.knockBackBumpWait2Coroutine = base.StartCoroutine(this.KnockBackBumpWait2(vector));
		this.continueBumping = false;
	}

	public void ContinueBumping()
	{
		this.continueBumping = true;
	}

	private IEnumerator KnockBackBumpWait()
	{
		yield return new WaitForSeconds(0.2f);
		this.knockBackBumpedRecently = false;
		yield break;
	}

	private IEnumerator KnockBackBumpWait2(Vector2 myForce)
	{
		while (this.knockBackBumpedRecently && this.continueBumping)
		{
			this.rb.AddForce(myForce, ForceMode2D.Impulse);
			yield return new WaitForFixedUpdate();
		}
		yield break;
	}

	public void KnockBackBullet(GameObject otherObject, float strength, bool offset, PlayfieldObject knockerObject)
	{
		Quaternion rotation = otherObject.transform.rotation;
		this.KnockBackBullet(rotation, strength, offset, knockerObject);
	}

	public void KnockBackBullet(Quaternion rot, float strength, bool offset, PlayfieldObject knockerObject)
	{
		if (this.isAgent)
		{
			if (this.agent.testingNewClientLerps)
			{
				string[] array = new string[21];
				int num = 0;
				Agent agent = this.agent;
				array[num] = ((agent != null) ? agent.ToString() : null);
				array[1] = " - ";
				int num2 = 2;
				Quaternion quaternion = rot;
				array[num2] = quaternion.ToString();
				array[3] = " - ";
				array[4] = rot.x.ToString();
				array[5] = ", ";
				array[6] = rot.y.ToString();
				array[7] = ", ";
				array[8] = rot.z.ToString();
				array[9] = " - ";
				array[10] = strength.ToString();
				array[11] = " - ";
				array[12] = offset.ToString();
				array[13] = " - ";
				array[14] = ((knockerObject != null) ? knockerObject.ToString() : null);
				array[15] = " - ";
				array[16] = this.tr.position.ToString();
				array[17] = " - ";
				array[18] = this.agent.dead.ToString();
				array[19] = " - ";
				array[20] = this.agent.objectMult.clientHasControl.ToString();
				Debug.LogError(string.Concat(array));
			}
			else if (this.gc.multiplayerMode && this.gc.serverPlayer && this.agent.dead && this.agent.objectMult.clientHasControl)
			{
				return;
			}
			if (this.agent.disappeared)
			{
				return;
			}
			this.agent.knockBackFrom = this.agent.tr.position;
		}
		this.SetRecentlyKnockedBack(knockerObject);
		this.playfieldObject.knockedByObject = knockerObject;
		strength = this.FindKnockBackStrength(strength);
		Quaternion rotation = this.tr.rotation;
		this.tr.rotation = rot;
		float num3;
		if (!offset)
		{
			num3 = this.tr.eulerAngles.z;
		}
		else
		{
			num3 = this.tr.eulerAngles.z - 90f;
		}
		Vector2 vector = (Quaternion.AngleAxis(num3, Vector3.forward) * Vector3.up).normalized;
		if (this.isAgent)
		{
			this.SetPhysics("Normal");
		}
		else
		{
			this.SetPhysics("Normal");
			if (this.knockBackAfterCoroutine != null)
			{
				base.StopCoroutine(this.knockBackAfterCoroutine);
			}
			this.knockBackAfterCoroutine = base.StartCoroutine(this.KnockBackAfter(strength));
		}
		if (this.isAgent && this.agent.testingNewClientLerps)
		{
			string[] array2 = new string[11];
			int num4 = 0;
			Agent agent2 = this.agent;
			array2[num4] = ((agent2 != null) ? agent2.ToString() : null);
			array2[1] = " - ";
			array2[2] = strength.ToString();
			array2[3] = " - ";
			array2[4] = num3.ToString();
			array2[5] = " - ";
			array2[6] = (vector * Mathf.Clamp(strength * 5f * 0.01f, 0f, 15f)).ToString();
			array2[7] = " - ";
			array2[8] = this.agent.rb.velocity.ToString();
			array2[9] = " - ";
			array2[10] = Time.timeSinceLevelLoad.ToString();
			Debug.LogError(string.Concat(array2));
		}
		this.rb.AddForce(vector * Mathf.Clamp(strength * 5f * 0.01f, 0f, 15f), ForceMode2D.Impulse);
		this.tr.rotation = rotation;
		this.TurnOnCollisionMult(false);
		this.BouncyPhysics(strength);
		if (this.isAgent && this.gc.multiplayerMode && this.gc.serverPlayer && this.agent.oma.mindControlled && !this.agent.localPlayer && knockerObject != null)
		{
			this.agent.objectMult.RpcKnockBack(rot, strength, offset, knockerObject.objectNetID, this.agent.rb.velocity);
		}
	}

	public void KnockbackSpecificVelocity(Vector2 myVelocity, float strength, PlayfieldObject knockerObject)
	{
		if (this.isAgent)
		{
			if (this.gc.multiplayerMode && this.gc.serverPlayer && this.agent.dead && this.agent.objectMult.clientHasControl)
			{
				return;
			}
			if (this.agent.disappeared)
			{
				return;
			}
			this.agent.knockBackFrom = this.agent.tr.position;
		}
		this.SetRecentlyKnockedBack(knockerObject);
		this.playfieldObject.knockedByObject = knockerObject;
		strength = this.FindKnockBackStrength(strength);
		if (this.isAgent)
		{
			this.SetPhysics("Normal");
		}
		else
		{
			this.SetPhysics("Normal");
			if (this.knockBackAfterCoroutine != null)
			{
				base.StopCoroutine(this.knockBackAfterCoroutine);
			}
			this.knockBackAfterCoroutine = base.StartCoroutine(this.KnockBackAfter(strength));
		}
		this.rb.velocity = myVelocity;
		this.TurnOnCollisionMult(false);
		this.BouncyPhysics(strength);
	}

	public void KnockBackSpecificAngleFromPoint(GameObject otherObject, float strength, float specificAngle, PlayfieldObject knockerObject)
	{
		Quaternion rotation = otherObject.transform.rotation;
		this.KnockBackSpecificAngleFromPoint(rotation, strength, specificAngle, knockerObject);
	}

	public void KnockBackSpecificAngleFromPoint(Quaternion rot, float strength, float specificAngle, PlayfieldObject knockerObject)
	{
		if (this.isAgent)
		{
			if (this.agent.disappeared)
			{
				return;
			}
			this.agent.knockBackFrom = this.agent.tr.position;
		}
		this.SetRecentlyKnockedBack(knockerObject);
		this.playfieldObject.knockedByObject = knockerObject;
		strength = this.FindKnockBackStrength(strength);
		Quaternion rotation = this.tr.rotation;
		this.tr.rotation = rot;
		Vector2 vector = (Quaternion.AngleAxis(this.tr.eulerAngles.z + specificAngle, Vector3.forward) * Vector3.up).normalized;
		this.SetPhysics("Normal");
		this.rb.AddForce(vector * Mathf.Clamp(strength * 5f * 0.01f, 0f, 15f), ForceMode2D.Impulse);
		this.tr.rotation = rotation;
		this.TurnOnCollisionMult(false);
		this.BouncyPhysics(strength);
	}

	public void KnockForward(Quaternion rot, float strength, bool offset)
	{
		if (this.isAgent)
		{
			if (this.agent.disappeared)
			{
				return;
			}
			this.agent.knockBackFrom = this.agent.tr.position;
			if (this.agent.hasMindControl)
			{
				for (int i = 0; i < this.gc.agentList.Count; i++)
				{
					if (this.gc.agentList[i].oma.mindControlled && this.gc.agentList[i].mindControlAgent == this.agent)
					{
						return;
					}
				}
			}
		}
		Quaternion rotation = this.tr.rotation;
		this.tr.rotation = rot;
		float num;
		if (!offset)
		{
			num = this.tr.eulerAngles.z;
		}
		else
		{
			num = this.tr.eulerAngles.z - 90f;
		}
		Vector2 vector = (Quaternion.AngleAxis(num, Vector3.forward) * Vector3.up).normalized;
		int num2 = 15;
		if (this.agent.melee.specialLunge)
		{
			num2 = 30;
			this.SetPhysics("Lunge");
			base.StartCoroutine(this.LungeAfter());
		}
		this.rb.AddForce(vector * Mathf.Clamp(strength * 5f * 0.01f, 0f, (float)num2), ForceMode2D.Impulse);
		this.tr.rotation = rotation;
		this.TurnOnCollisionMult(true);
	}

	public void TurnOnCollisionMult(bool knockingForward)
	{
		if (this.gc.multiplayerMode && this.isAgent && this.agent.isPlayer == 0 && (!knockingForward || this.agent.combat.clientBattle))
		{
			this.agent.agentCollider.enabled = true;
			if (!this.gc.serverPlayer)
			{
				if (this.agent.turnOnCollisionMult2Running)
				{
					this.agent.turnOnCollisionMult2RunAgain = true;
					return;
				}
				base.StartCoroutine(this.TurnOnCollisionMult2());
			}
		}
	}

	private IEnumerator TurnOnCollisionMult2()
	{
		this.agent.turnOnCollisionMult2Running = true;
		do
		{
			this.agent.turnOnCollisionMult2RunAgain = false;
			yield return new WaitForSeconds(1f);
		}
		while (this.agent.turnOnCollisionMult2RunAgain);
		this.agent.turnOnCollisionMult2Running = false;
		if (!this.agent.combat.clientBattle)
		{
			this.agent.agentCollider.enabled = false;
		}
		yield break;
	}

	private IEnumerator LungeAfter()
	{
		yield return new WaitForSeconds(0.1f);
		if (this.agent.onIce)
		{
			this.SetPhysics("Ice");
		}
		else
		{
			this.SetPhysics("Normal");
		}
		yield break;
	}

	public void BouncyPhysics(float strength)
	{
		if (base.CompareTag("Agent"))
		{
			this.agent.bouncy = true;
			if (!this.agent.statusEffects.hasTrait("RollerSkates") && !this.agent.statusEffects.hasTrait("RollerSkates2") && !this.agent.statusEffects.hasStatusEffect("Slow") && !this.agent.underWater)
			{
				this.myCircleCollider.sharedMaterial = this.bouncyPhysics;
			}
			this.myCircleCollider.enabled = false;
			if (!this.agent.disappeared)
			{
				this.myCircleCollider.enabled = true;
			}
			this.SetPhysics("Bouncy");
			if (this.knockBackAfterCoroutine != null)
			{
				base.StopCoroutine(this.knockBackAfterCoroutine);
			}
			this.knockBackAfterCoroutine = base.StartCoroutine(this.KnockBackAfter(strength));
			if (this.agent.stunLocked == 0)
			{
				this.stunLockCoroutine = base.StartCoroutine(this.StunLockAfter(strength));
			}
		}
	}

	private IEnumerator KnockBackAfter(float strength)
	{
		if (this.playfieldObject.playfieldObjectItem != null)
		{
			yield return null;
			if (this.playfieldObject.playfieldObjectItem.onIce)
			{
				this.SetPhysics("Ice");
			}
			else
			{
				this.SetPhysics("Normal");
			}
			this.knockBackAfterCoroutine = null;
		}
		else
		{
			yield return new WaitForSeconds(Mathf.Clamp(strength / 300f, 0.2f, 0.5f));
			this.agent.bouncy = false;
			this.agent.pathfindingAI.rePath = true;
			if (!this.agent.arenaFighting)
			{
				this.agent.rb.collisionDetectionMode = CollisionDetectionMode2D.None;
			}
			if (!this.agent.statusEffects.hasTrait("RollerSkates") && !this.agent.statusEffects.hasTrait("RollerSkates2") && !this.agent.statusEffects.hasStatusEffect("Slow") && !this.agent.underWater)
			{
				this.myCircleCollider.sharedMaterial = this.normalPhysics;
			}
			if (this.agent.onIce)
			{
				this.SetPhysics("Ice");
			}
			else
			{
				this.SetPhysics("Normal");
			}
			this.knockBackAfterCoroutine = null;
			if ((this.gc.serverPlayer && !this.agent.localPlayer && this.agent.isPlayer != 0) || (!this.gc.serverPlayer && !this.agent.localPlayer))
			{
				yield return new WaitForSeconds(0.3f);
				this.myCircleCollider.enabled = false;
			}
			else
			{
				this.myCircleCollider.enabled = false;
				if (!this.agent.disappeared)
				{
					this.myCircleCollider.enabled = true;
				}
			}
		}
		yield break;
	}

	private IEnumerator StunLockAfter(float strength)
	{
		this.agent.stunLocked = 1;
		yield return new WaitForSeconds(0.2f);
		this.agent.stunLocked = 2;
		yield return new WaitForSeconds(0.2f);
		this.agent.stunLocked = 0;
		yield break;
	}

	public void SetPhysics(string physicsType)
	{
		this.curPhysicsType = physicsType;
		if (!(physicsType == "ReallyNormal"))
		{
			if (!(physicsType == "Normal"))
			{
				if (!(physicsType == "Bouncy"))
				{
					if (!(physicsType == "Lunge"))
					{
						if (!(physicsType == "Ice"))
						{
							return;
						}
						if (this.playfieldObject.playfieldObjectAgent != null)
						{
							if (this.playfieldObject.playfieldObjectAgent.statusEffects.hasTrait("RollerSkates") && (!this.agent.statusEffects.hasStatusEffect("Slow") || this.agent.statusEffects.hasStatusEffect("Fast")) && !this.playfieldObject.playfieldObjectAgent.underWater && (!this.playfieldObject.playfieldObjectAgent.dead || this.playfieldObject.playfieldObjectAgent.teleporting))
							{
								this.rb.mass = 0.75f;
								this.rb.drag = 1.75f;
								return;
							}
							if ((this.playfieldObject.playfieldObjectAgent.statusEffects.hasTrait("RollerSkates2") || (this.agent.agentName == "Courier" && this.agent.oma.superSpecialAbility)) && (!this.agent.statusEffects.hasStatusEffect("Slow") || this.agent.statusEffects.hasStatusEffect("Fast")) && !this.playfieldObject.playfieldObjectAgent.underWater && (!this.playfieldObject.playfieldObjectAgent.dead || this.playfieldObject.playfieldObjectAgent.teleporting))
							{
								this.rb.mass = 0.75f;
								this.rb.drag = 1.25f;
								return;
							}
							this.rb.mass = 2.5f;
							this.rb.drag = 0.7f;
							return;
						}
						else if (this.playfieldObject.playfieldObjectItem != null)
						{
							this.rb.mass = 5f;
							this.rb.drag = 0.35f;
						}
					}
					else
					{
						if (this.playfieldObject.playfieldObjectAgent.statusEffects.hasTrait("RollerSkates") && (!this.agent.statusEffects.hasStatusEffect("Slow") || this.agent.statusEffects.hasStatusEffect("Fast")) && !this.playfieldObject.playfieldObjectAgent.underWater && (!this.playfieldObject.playfieldObjectAgent.dead || this.playfieldObject.playfieldObjectAgent.teleporting))
						{
							this.rb.mass = 0.75f;
							this.rb.drag = 1.75f;
							return;
						}
						if ((this.playfieldObject.playfieldObjectAgent.statusEffects.hasTrait("RollerSkates2") || (this.agent.agentName == "Courier" && this.agent.oma.superSpecialAbility)) && (!this.agent.statusEffects.hasStatusEffect("Slow") || this.agent.statusEffects.hasStatusEffect("Fast")) && !this.playfieldObject.playfieldObjectAgent.underWater && (!this.playfieldObject.playfieldObjectAgent.dead || this.playfieldObject.playfieldObjectAgent.teleporting))
						{
							this.rb.mass = 0.75f;
							this.rb.drag = 1.25f;
							return;
						}
						this.rb.mass = 1.25f;
						this.rb.drag = 3.75f;
						return;
					}
				}
				else
				{
					if (this.playfieldObject.playfieldObjectAgent.statusEffects.hasTrait("RollerSkates") && (!this.agent.statusEffects.hasStatusEffect("Slow") || this.agent.statusEffects.hasStatusEffect("Fast")) && !this.playfieldObject.playfieldObjectAgent.underWater && (!this.playfieldObject.playfieldObjectAgent.dead || this.playfieldObject.playfieldObjectAgent.teleporting))
					{
						this.rb.mass = 0.75f;
						this.rb.drag = 1.75f;
						return;
					}
					if ((this.playfieldObject.playfieldObjectAgent.statusEffects.hasTrait("RollerSkates2") || (this.agent.agentName == "Courier" && this.agent.oma.superSpecialAbility)) && (!this.agent.statusEffects.hasStatusEffect("Slow") || this.agent.statusEffects.hasStatusEffect("Fast")) && !this.playfieldObject.playfieldObjectAgent.underWater && (!this.playfieldObject.playfieldObjectAgent.dead || this.playfieldObject.playfieldObjectAgent.teleporting))
					{
						this.rb.mass = 0.75f;
						this.rb.drag = 1.25f;
						return;
					}
					this.rb.mass = 1.25f;
					this.rb.drag = 3.75f;
					return;
				}
			}
			else if (this.playfieldObject.playfieldObjectAgent != null)
			{
				if (this.playfieldObject.playfieldObjectAgent.statusEffects.hasTrait("RollerSkates") && (!(this.agent.agentName == "Courier") || !this.agent.oma.superSpecialAbility) && (!this.agent.statusEffects.hasStatusEffect("Slow") || this.agent.statusEffects.hasStatusEffect("Fast")) && !this.playfieldObject.playfieldObjectAgent.underWater && !this.playfieldObject.playfieldObjectAgent.fellInHole && (!this.playfieldObject.playfieldObjectAgent.dead || this.playfieldObject.playfieldObjectAgent.teleporting))
				{
					this.rb.mass = 0.75f;
					this.rb.drag = 1.75f;
					return;
				}
				if ((this.playfieldObject.playfieldObjectAgent.statusEffects.hasTrait("RollerSkates2") || (this.agent.agentName == "Courier" && this.agent.oma.superSpecialAbility)) && (!this.agent.statusEffects.hasStatusEffect("Slow") || this.agent.statusEffects.hasStatusEffect("Fast")) && !this.playfieldObject.playfieldObjectAgent.underWater && !this.playfieldObject.playfieldObjectAgent.fellInHole && (!this.playfieldObject.playfieldObjectAgent.dead || this.playfieldObject.playfieldObjectAgent.teleporting))
				{
					this.rb.mass = 0.75f;
					this.rb.drag = 1.25f;
					return;
				}
				this.rb.mass = 0.5f;
				this.rb.drag = 10f;
				return;
			}
			else if (this.playfieldObject.playfieldObjectItem != null)
			{
				this.rb.mass = 1f;
				this.rb.drag = 5f;
				return;
			}
		}
		else
		{
			if (this.playfieldObject.playfieldObjectAgent != null)
			{
				this.rb.mass = 0.5f;
				this.rb.drag = 10f;
				return;
			}
			if (this.playfieldObject.playfieldObjectItem != null)
			{
				this.rb.mass = 1f;
				this.rb.drag = 5f;
				return;
			}
		}
	}

	public bool HasLOSPosition(Vector3 otherPos, string LOSType)
	{
		return this.HasLOSPosition(otherPos, LOSType, null, null);
	}

	public bool HasLOSPosition(Vector3 otherPos, string LOSType, Agent originalAgent, PlayfieldObject aimAtObject)
	{
		float num = this.agent.LOSCone;
		if (LOSType == "Normal")
		{
			num = this.agent.LOSCone;
		}
		else if (LOSType == "360")
		{
			num = 360f;
		}
		Vector2 vector = otherPos - this.tr.position;
		if (Vector2.Angle(vector, this.tr.right) < num * 0.5f || num == 360f || originalAgent != null)
		{
			int num2 = Physics2D.RaycastNonAlloc(this.tr.position, vector.normalized, this.hitsAlloc, this.agent.LOSRange, this.myLayerMask);
			float num3 = 1000000f;
			for (int i = 0; i < num2; i++)
			{
				RaycastHit2D raycastHit2D = this.hitsAlloc[i];
				this.myCollider = raycastHit2D.collider;
				if (this.myCollider.CompareTag(this.tagWall))
				{
					if (Vector2.Distance(this.tr.position, raycastHit2D.collider.transform.position) < num3)
					{
						num3 = Vector2.Distance(this.tr.position, raycastHit2D.collider.transform.position);
					}
				}
				else if (this.myCollider.CompareTag(this.tagObjectReal))
				{
					ObjectReal component = raycastHit2D.collider.GetComponent<ObjectReal>();
					if ((component.objectName == "Door" || component.blocksView) && Vector2.Distance(this.tr.position, raycastHit2D.collider.transform.position) < num3)
					{
						num3 = Vector2.Distance(this.tr.position, raycastHit2D.collider.transform.position);
					}
				}
				if (aimAtObject != null && this.myCollider.CompareTag(this.tagAgentSprite))
				{
					Agent agent = raycastHit2D.collider.transform.GetComponent<AgentColliderBox>().objectSprite.agent;
					if (agent.relationships.GetRel(this.agent) != "Hateful" && originalAgent != agent && agent != aimAtObject && !agent.dead && Vector2.Distance(this.tr.position, raycastHit2D.collider.transform.position) < num3)
					{
						num3 = Vector2.Distance(this.tr.position, raycastHit2D.collider.transform.position);
					}
				}
			}
			if (Vector2.Distance(this.tr.position, otherPos) < num3)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasLOSObject(PlayfieldObject myPlayfieldObject, string LOSType)
	{
		return this.HasLOSObject(myPlayfieldObject, LOSType, false, false);
	}

	public bool HasLOSObject(PlayfieldObject myPlayfieldObject, string LOSType, bool includeItemsCanPass)
	{
		return this.HasLOSObject(myPlayfieldObject, LOSType, includeItemsCanPass, false);
	}

	public bool HasLOSObject(PlayfieldObject myPlayfieldObject, string LOSType, bool includeItemsCanPass, bool includeSolidWindows)
	{
		GameObject gameObject = myPlayfieldObject.gameObject;
		if (this.gc.multiplayerMode && gameObject.CompareTag("Agent") && ((this.gc.serverPlayer && myPlayfieldObject.playfieldObjectAgent.isPlayer != 0 && !myPlayfieldObject.playfieldObjectAgent.localPlayer) || (!this.gc.serverPlayer && !myPlayfieldObject.playfieldObjectAgent.localPlayer)))
		{
			gameObject = gameObject.transform.GetChild(0).transform.GetChild(0).gameObject;
		}
		float num = this.agent.LOSCone;
		if (LOSType == "360")
		{
			num = 360f;
		}
		else if (LOSType == "Normal")
		{
			num = this.agent.LOSCone;
		}
		else if (LOSType == "Behind")
		{
			num = 225f;
		}
		Vector2 vector = myPlayfieldObject.tr.position - this.tr.position;
		if (Vector2.Angle(vector, this.tr.right) < num * 0.5f || num == 360f)
		{
			int num2;
			if (!includeItemsCanPass)
			{
				num2 = Physics2D.RaycastNonAlloc(this.tr.position, vector.normalized, this.hitsAlloc, this.agent.LOSRange, this.myLayerMask);
			}
			else
			{
				num2 = Physics2D.RaycastNonAlloc(this.tr.position, vector.normalized, this.hitsAlloc, this.agent.LOSRange, this.myLayerMaskItemsCanPass);
			}
			float num3 = 1000000f;
			for (int i = 0; i < num2; i++)
			{
				RaycastHit2D raycastHit2D = this.hitsAlloc[i];
				this.myCollider = raycastHit2D.collider;
				if (this.myCollider.CompareTag(this.tagWall))
				{
					if (Vector2.Distance(this.tr.position, this.myCollider.transform.position) < num3)
					{
						num3 = Vector2.Distance(this.tr.position, this.myCollider.transform.position);
					}
				}
				else if (this.myCollider.CompareTag(this.tagObjectReal))
				{
					ObjectReal component = this.myCollider.GetComponent<ObjectReal>();
					if (((component.objectName == "Door" && component.objectAgent == null) || (component.blocksView && component.objectAgent == null) || includeItemsCanPass) && Vector2.Distance(this.tr.position, this.myCollider.transform.position) < num3)
					{
						num3 = Vector2.Distance(this.tr.position, this.myCollider.transform.position);
					}
					if (includeSolidWindows && component.objectName == "Window" && !((Window)component).broken && Vector2.Distance(this.tr.position, this.myCollider.transform.position) < num3)
					{
						num3 = Vector2.Distance(this.tr.position, this.myCollider.transform.position);
					}
				}
			}
			for (int j = 0; j < num2; j++)
			{
				RaycastHit2D raycastHit2D2 = this.hitsAlloc[j];
				GameObject gameObject2 = raycastHit2D2.collider.gameObject;
				if (raycastHit2D2.collider.CompareTag(this.tagAgentSprite))
				{
					gameObject2 = raycastHit2D2.collider.GetComponent<AgentColliderBox>().objectSprite.go;
				}
				if (gameObject2 == gameObject && Vector2.Distance(this.tr.position, raycastHit2D2.collider.transform.position) < num3)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool HasLOSObjectInteract(GameObject otherGameObject)
	{
		PlayfieldObject component = otherGameObject.GetComponent<PlayfieldObject>();
		Vector2 vector = otherGameObject.transform.position - this.tr.position;
		if (this.gc.multiplayerMode && otherGameObject.CompareTag("Agent") && ((this.gc.serverPlayer && component.playfieldObjectAgent.isPlayer != 0 && !component.playfieldObjectAgent.localPlayer) || (!this.gc.serverPlayer && !component.playfieldObjectAgent.localPlayer)))
		{
			otherGameObject = otherGameObject.transform.GetChild(0).transform.GetChild(0).gameObject;
		}
		Vector2.Angle(vector, this.tr.right);
		int num = Physics2D.RaycastNonAlloc(this.tr.position, vector.normalized, this.hitsAlloc, this.agent.LOSRange, this.myLayerMaskAllObjects);
		float num2 = 1000000f;
		for (int i = 0; i < num; i++)
		{
			RaycastHit2D raycastHit2D = this.hitsAlloc[i];
			this.myCollider = raycastHit2D.collider;
			if (this.myCollider.CompareTag(this.tagWall) && this.myCollider.GetComponent<ObjectReal>() == null && Vector2.Distance(this.tr.position, this.myCollider.transform.position) < num2)
			{
				num2 = Vector2.Distance(this.tr.position, this.myCollider.transform.position);
			}
		}
		for (int j = 0; j < num; j++)
		{
			RaycastHit2D raycastHit2D2 = this.hitsAlloc[j];
			GameObject gameObject = raycastHit2D2.collider.gameObject;
			if (raycastHit2D2.collider.CompareTag(this.tagAgentSprite))
			{
				gameObject = raycastHit2D2.collider.GetComponent<AgentColliderBox>().objectSprite.go;
			}
			if (gameObject == otherGameObject && Vector2.Distance(this.tr.position, raycastHit2D2.collider.transform.position) < num2)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasLOSItemInteract(Item myItem)
	{
		Vector2 vector = this.tr.position;
		Vector2 vector2 = myItem.tr.position;
		Vector2 vector3 = vector2 - vector;
		Vector2.Angle(vector3, this.tr.right);
		int num = 0;
		num = Physics2D.RaycastNonAlloc(vector, vector3.normalized, this.hitsAlloc, this.agent.LOSRange, this.myLayerMaskAllObjectsAndDoors);
		float num2 = 1000000f;
		int i = 0;
		while (i < num)
		{
			RaycastHit2D raycastHit2D = this.hitsAlloc[i];
			this.myCollider = raycastHit2D.collider;
			if (this.myCollider.CompareTag(this.tagWall) && Vector2.Distance(vector, this.myCollider.transform.position) < num2)
			{
				num2 = Vector2.Distance(vector, this.myCollider.transform.position);
			}
			ObjectReal objectReal = null;
			if (this.myCollider.CompareTag("ObjectRealSprite"))
			{
				try
				{
					ObjectReal objectReal2 = raycastHit2D.collider.GetComponent<ObjectSprite>().objectReal;
					if (objectReal2.objectName == "Laser" && !this.agent.statusEffects.hasTrait("IgnoreLasers") && !this.agent.statusEffects.hasTrait("DontTriggerFloorHazards"))
					{
						if (objectReal2.GetComponent<Laser>().laserEmitter.securityType == "MetalDetector")
						{
							if (myItem.invItem.IsRealWeapon(this.agent))
							{
								objectReal = raycastHit2D.collider.GetComponent<ObjectSprite>().objectReal;
							}
						}
						else
						{
							objectReal = raycastHit2D.collider.GetComponent<ObjectSprite>().objectReal;
						}
					}
					goto IL_01D4;
				}
				catch
				{
					goto IL_01D4;
				}
				goto IL_01B3;
			}
			goto IL_01B3;
			IL_01D4:
			if (objectReal != null && (objectReal.objectName == "Door" || objectReal.objectName == "Laser" || objectReal.objectName == "LaserEmitter" || objectReal.objectName == "Window" || objectReal.objectWall || objectReal.blocksView))
			{
				float num3 = Vector2.Distance(vector, raycastHit2D.point);
				if (num3 < num2)
				{
					num2 = num3;
				}
			}
			i++;
			continue;
			IL_01B3:
			if (this.myCollider.CompareTag(this.tagObjectReal))
			{
				objectReal = raycastHit2D.collider.GetComponent<ObjectReal>();
				goto IL_01D4;
			}
			goto IL_01D4;
		}
		return Vector2.Distance(vector, vector2) < num2;
	}

	public bool HasLOSObject360(PlayfieldObject myPlayfieldObject)
	{
		return !Physics2D.Linecast(this.tr.position, myPlayfieldObject.tr.position, this.myLayerMaskEfficient);
	}

	public bool HasLOSAgent360(Agent otherAgent)
	{
		otherAgent.tr.position - this.tr.position;
		return !Physics2D.Linecast(this.agent.curPosition, otherAgent.curPosition, this.myLayerMaskEfficient);
	}

	public bool HasLOSObjectNormal(PlayfieldObject otherObject)
	{
		return Vector2.Angle(otherObject.tr.position - this.tr.position, this.agent.curRightAngle) < this.agent.LOSCone * 0.5f && !Physics2D.Linecast(this.tr.position, otherObject.tr.position, this.myLayerMaskEfficient);
	}

	public bool HasLOSAgent(Agent otherAgent)
	{
		return Vector2.Angle(otherAgent.curPosition - this.agent.curPosition, this.agent.curRightAngle) < this.agent.LOSCone * 0.5f && !Physics2D.Linecast(this.agent.curPosition, otherAgent.curPosition, this.myLayerMaskEfficient);
	}

	public bool HasLOSObject360IncludingObjects(PlayfieldObject myPlayfieldObject)
	{
		return !Physics2D.Linecast(this.tr.position, myPlayfieldObject.tr.position, this.myLayerMaskAllObjectsAndDoors);
	}

	public bool HasLOSObjectBehind(PlayfieldObject myPlayfieldObject)
	{
		return Vector2.Angle(myPlayfieldObject.tr.position - this.tr.position, this.tr.right) < 112.5f && !Physics2D.Linecast(this.tr.position, myPlayfieldObject.tr.position, this.myLayerMaskEfficient);
	}

	public bool HasLOSCombat(PlayfieldObject myPlayfieldObject)
	{
		return Vector2.Angle(myPlayfieldObject.tr.position - this.tr.position, this.tr.right) < this.agent.LOSCone * 0.5f && !Physics2D.Linecast(this.tr.position, myPlayfieldObject.tr.position, this.myLayerMaskItemsCanPass);
	}

	public bool HasLOSPosition360(Vector3 otherPos)
	{
		return !Physics2D.Linecast(this.tr.position, otherPos, this.myLayerMaskEfficient);
	}

	public bool HasLOSPosition360IncludingObjects(Vector3 otherPos)
	{
		return !Physics2D.Linecast(this.tr.position, otherPos, this.myLayerMaskAllObjectsAndDoors);
	}

	public bool HasLOSPositionNormal(Vector3 otherPos)
	{
		return Vector2.Angle(otherPos - this.tr.position, this.tr.right) < this.agent.LOSCone * 0.5f && !Physics2D.Linecast(this.tr.position, otherPos, this.myLayerMaskEfficient);
	}

	public bool HasLOSPosition360FourDirection(Vector3 otherPos)
	{
		return !Physics2D.Linecast(this.tr.position, new Vector3(otherPos.x + 0.32f, otherPos.y, 0f), this.myLayerMaskEfficient) || !Physics2D.Linecast(this.tr.position, new Vector3(otherPos.x - 0.32f, otherPos.y, 0f), this.myLayerMaskEfficient) || !Physics2D.Linecast(this.tr.position, new Vector3(otherPos.x, otherPos.y + 0.4f, 0f), this.myLayerMaskEfficient) || !Physics2D.Linecast(this.tr.position, new Vector3(otherPos.x, otherPos.y - 0.32f, 0f), this.myLayerMaskEfficient);
	}

	public bool HasShotLine(PlayfieldObject myPlayfieldObject)
	{
		GameObject gameObject = myPlayfieldObject.gameObject;
		if (this.gc.multiplayerMode && gameObject.CompareTag("Agent") && ((this.gc.serverPlayer && myPlayfieldObject.playfieldObjectAgent.isPlayer != 0 && !myPlayfieldObject.playfieldObjectAgent.localPlayer) || (!this.gc.serverPlayer && !myPlayfieldObject.playfieldObjectAgent.localPlayer)))
		{
			gameObject = gameObject.transform.GetChild(0).transform.GetChild(0).gameObject;
		}
		Vector2 vector = this.tr.position;
		int num = Physics2D.RaycastNonAlloc(vector, (myPlayfieldObject.curPosition - vector).normalized, this.hitsAlloc, this.agent.LOSRange, this.myLayerMask);
		float num2 = 1000000f;
		for (int i = 0; i < num; i++)
		{
			RaycastHit2D raycastHit2D = this.hitsAlloc[i];
			this.myCollider = raycastHit2D.collider;
			if (this.myCollider.CompareTag(this.tagWall))
			{
				float num3 = Vector2.Distance(vector, raycastHit2D.collider.transform.position);
				if (num3 < num2)
				{
					num2 = num3;
				}
			}
			else if (this.myCollider.CompareTag(this.tagObjectReal))
			{
				ObjectReal component = raycastHit2D.collider.GetComponent<ObjectReal>();
				if (((component.objectName == "Door" || component.blocksView) && !component.hasObjectAgent) || (component.damageThreshold >= 15 && !component.hasObjectAgent && !component.bulletsCanPass))
				{
					float num4 = Vector2.Distance(vector, raycastHit2D.collider.transform.position);
					if (num4 < num2)
					{
						num2 = num4;
					}
				}
			}
			else if (this.myCollider.CompareTag(this.tagAgentSprite))
			{
				Agent agent = raycastHit2D.collider.transform.GetComponent<AgentColliderBox>().objectSprite.agent;
				if (this.agent.relationships.GetRelCode(agent) != relStatus.Hostile && this.agent.agentID != agent.agentID && Vector2.Distance(vector, raycastHit2D.collider.transform.position) < num2)
				{
					num2 = Vector2.Distance(vector, raycastHit2D.collider.transform.position);
				}
			}
			else if (this.myCollider.CompareTag(this.tagDangerDetector))
			{
				Agent component2 = raycastHit2D.collider.transform.parent.GetComponent<Agent>();
				if (this.agent.relationships.GetRelCode(component2) != relStatus.Hostile && this.agent.agentID != component2.agentID && !component2.dead)
				{
					float num5 = Vector2.Distance(vector, raycastHit2D.collider.transform.position);
					if (num5 < num2 && this.agent.DontHitAlignedCheck(component2))
					{
						num2 = num5;
					}
				}
			}
			else if (this.myCollider.CompareTag(this.tagFire))
			{
				Fire component3 = raycastHit2D.collider.GetComponent<Fire>();
				if (component3.objectReal != null)
				{
					ObjectReal objectReal = component3.objectReal;
					if (Vector2.Distance(vector, raycastHit2D.collider.transform.position) < num2 && objectReal.gameObject == gameObject)
					{
						gameObject = component3.gameObject;
					}
				}
			}
		}
		for (int j = 0; j < num; j++)
		{
			RaycastHit2D raycastHit2D2 = this.hitsAlloc[j];
			GameObject gameObject2 = raycastHit2D2.collider.gameObject;
			if (raycastHit2D2.collider.CompareTag(this.tagAgentSprite))
			{
				gameObject2 = raycastHit2D2.collider.GetComponent<AgentColliderBox>().objectSprite.go;
			}
			if (gameObject2 == gameObject && Vector2.Distance(vector, raycastHit2D2.collider.transform.position) < num2)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasShotLineGlassWall(PlayfieldObject myPlayfieldObject)
	{
		return this.HasShotLineGlassWall(myPlayfieldObject, 0f);
	}

	public bool HasShotLineGlassWall(PlayfieldObject myPlayfieldObject, float yOffset)
	{
		GameObject gameObject = myPlayfieldObject.gameObject;
		if (this.gc.multiplayerMode && gameObject.CompareTag("Agent") && ((this.gc.serverPlayer && myPlayfieldObject.playfieldObjectAgent.isPlayer != 0 && !myPlayfieldObject.playfieldObjectAgent.localPlayer) || (!this.gc.serverPlayer && !myPlayfieldObject.playfieldObjectAgent.localPlayer)))
		{
			gameObject = gameObject.transform.GetChild(0).transform.GetChild(0).gameObject;
		}
		Vector2 vector = this.tr.position;
		Vector2 vector2 = myPlayfieldObject.curPosition - vector;
		float num = 10f;
		if (this.isAgent)
		{
			num = this.agent.LOSRange;
		}
		int num2 = Physics2D.RaycastNonAlloc(vector, vector2.normalized, this.hitsAlloc, num, this.myLayerMaskGlassWall);
		float num3;
		if (this.gc.multiplayerMode)
		{
			num3 = Vector2.Distance(vector, gameObject.transform.position);
		}
		else
		{
			num3 = Vector2.Distance(vector, myPlayfieldObject.curPosition);
		}
		for (int i = 0; i < num2; i++)
		{
			RaycastHit2D raycastHit2D = this.hitsAlloc[i];
			this.myCollider = raycastHit2D.collider;
			if (this.myCollider.CompareTag(this.tagWall) && Vector2.Distance(vector, raycastHit2D.collider.transform.position) < num3 && this.myCollider.name.Contains("Glass"))
			{
				num3 = Vector2.Distance(vector, raycastHit2D.collider.transform.position);
				return false;
			}
		}
		return true;
	}

	public bool InVisionBounds(PlayfieldObject myPlayfieldObject)
	{
		Vector2 vector = this.tr.position;
		Vector2 vector2 = myPlayfieldObject.tr.position;
		return vector.x - 12f < vector2.x && vector.x + 12f > vector2.x && vector.y - 7.5f < vector2.y && vector.y + 7.5f > vector2.y;
	}

	public bool InVisionBoundsAgent(Agent otherAgent)
	{
		return this.agent.curPosX - 13.44f < otherAgent.curPosX && this.agent.curPosX + 13.44f > otherAgent.curPosX && this.agent.curPosY - 13.44f < otherAgent.curPosY && this.agent.curPosY + 13.44f > otherAgent.curPosY;
	}

	public bool InVisionBoundsPos(Vector3 myPos)
	{
		return this.agent.curPosX - 13.44f < myPos.x && this.agent.curPosX + 13.44f > myPos.x && this.agent.curPosY - 13.44f < myPos.y && this.agent.curPosY + 13.44f > myPos.y;
	}

	public void PathStop()
	{
		this.agent.finalDestPosition = Vector3.zero;
		this.agent.previousFinalDestPosition = Vector3.zero;
		this.agent.finalDestObject = null;
		this.agent.blockedByDoor = null;
		this.agent.isBlockedByDoor = false;
		this.agent.hasFinalDestPosition = false;
		this.agent.hasFinalDestObject = false;
	}

	public void StartChargingForward()
	{
		if (this.agent.isPlayer == 0 && this.gc.serverPlayer)
		{
			if (this.agent.brain.Goals.Count > 0)
			{
				this.agent.brain.RemoveAllSubgoals(this.agent.brain.Goals[0]);
			}
			if (this.agent.brain.Goals.Count > 0)
			{
				this.agent.brain.Goals[0].Terminate();
			}
			this.agent.brain.Goals.Clear();
		}
		if (this.stopChargingFailSafeCoroutine != null)
		{
			base.StopCoroutine(this.stopChargingFailSafeCoroutine);
			this.stopChargingFailSafeCoroutine = null;
		}
		this.agent.chargingForward = true;
		this.chargingForwardInPlaceTime = 0f;
		this.prevChargePos = Vector3.zero;
		this.agent.wallDestroyDetector.transform.localPosition = new Vector3(0.24f, 0f, 0f);
		this.agent.wallDestroyDetector.circleCollider.radius = 0.24f;
		if (this.agent.agentSpriteTransform.localScale.x == 3f)
		{
			this.agent.wallDestroyDetector.circleCollider.radius = 0.64f;
		}
		bool flag = false;
		if (this.agent.isPlayer != 0 && this.agent.target.AttackTowardTarget())
		{
			flag = true;
		}
		if (this.agent.controllerType == "Keyboard" && !this.gc.sessionDataBig.trackpadMode)
		{
			this.agent.movement.RotateToMouseOffset(this.agent.agentCamera.actualCamera);
		}
		else if (flag)
		{
			this.agent.rb.rotation = this.agent.target.transform.eulerAngles.z + 90f;
		}
		else
		{
			int num = 0;
			string playerDir = this.agent.playerDir;
			uint num2 = <PrivateImplementationDetails>.ComputeStringHash(playerDir);
			if (num2 <= 1778557231U)
			{
				if (num2 <= 937851900U)
				{
					if (num2 != 702965234U)
					{
						if (num2 == 937851900U)
						{
							if (playerDir == "NE")
							{
								num = 45;
							}
						}
					}
					else if (playerDir == "NW")
					{
						num = 135;
					}
				}
				else if (num2 != 1543670565U)
				{
					if (num2 == 1778557231U)
					{
						if (playerDir == "SW")
						{
							num = 225;
						}
					}
				}
				else if (playerDir == "SE")
				{
					num = 315;
				}
			}
			else if (num2 <= 3406561745U)
			{
				if (num2 != 3222007936U)
				{
					if (num2 == 3406561745U)
					{
						if (playerDir == "N")
						{
							num = 90;
						}
					}
				}
				else if (playerDir == "E")
				{
					num = 0;
				}
			}
			else if (num2 != 3524005078U)
			{
				if (num2 == 3591115554U)
				{
					if (playerDir == "S")
					{
						num = 270;
					}
				}
			}
			else if (playerDir == "W")
			{
				num = 180;
			}
			this.agent.rb.rotation = (float)num;
		}
		if (this.agent.isPlayer > 0 && this.agent.localPlayer)
		{
			this.gc.playerControl.SetCantPressGameplayButtons("Charge", 1, this.agent.isPlayer - 1);
		}
	}

	public void StopChargingForward()
	{
		if (this.agent.chargingForward)
		{
			this.agent.chargingForward = false;
			this.agent.wallDestroyDetector.transform.localPosition = new Vector3(0f, 0f, 0f);
			this.agent.wallDestroyDetector.circleCollider.radius = 0.96f;
			this.agent.wallDestroyDetector.destroyedObjects.Clear();
			if (this.agent.agentSpriteTransform.localScale.x == 3f)
			{
				this.agent.wallDestroyDetector.circleCollider.radius = 0.64f;
			}
			if (this.agent.isPlayer > 0 && this.agent.localPlayer)
			{
				this.gc.playerControl.SetCantPressGameplayButtons("Charge", 0, this.agent.isPlayer - 1);
			}
			this.gc.audioHandler.StopOnClients(this.agent, "ChargePrepare");
			this.agent.go.layer = 20;
			this.agent.wallDestroyDetector.DisableIfPossible();
			base.StartCoroutine(this.agent.wallDestroyDetector.RevertWallDestroyDetector(true));
			if (this.agent.isPlayer > 0 && this.agent.localPlayer)
			{
				this.stopChargingFailSafeCoroutine = base.StartCoroutine(this.StopChargingFailSafe());
			}
		}
		if (this.agent.isPlayer > 0 && this.agent.localPlayer && this.gc.playerControl.cantPressGameplayButtonsCharge[this.agent.isPlayer - 1] != 0)
		{
			this.gc.playerControl.SetCantPressGameplayButtons("Charge", 0, this.agent.isPlayer - 1);
		}
	}

	private IEnumerator StopChargingFailSafe()
	{
		yield return new WaitForSeconds(1f);
		if (!this.agent.chargingForward)
		{
			this.gc.playerControl.SetCantPressGameplayButtons("Trip", 0, this.agent.isPlayer - 1);
		}
		this.gc.playerControl.SetCantPressGameplayButtons("Charge", 0, this.agent.isPlayer - 1);
		yield break;
	}

	public void DizzyMovement()
	{
		Vector2 vector = new Vector2(0f, 0f);
		this.dizzyCountdown -= 1f;
		if (this.dizzyCountdown <= 0f)
		{
			this.dizzyCountdown = (float)Random.Range(30, 90);
			this.EWDizzyDir = this.gc.Choose<float>(0f, 1f, new float[] { -1f });
			this.NSDizzyDir = this.gc.Choose<float>(0f, 1f, new float[] { -1f });
		}
		vector = new Vector2(this.EWDizzyDir, this.NSDizzyDir);
		if (!this.agent.walking)
		{
			this.agent.walking = true;
		}
		this.rb.AddForce(vector.normalized * this.agent.GetCurSpeed());
		float num = Mathf.Atan2(vector.normalized.y, vector.normalized.x) * 57.29578f;
		Quaternion quaternion = Quaternion.Euler(0f, 0f, num);
		this.tr.rotation = Quaternion.Slerp(this.tr.rotation, quaternion, Time.deltaTime * 15f);
	}

	public void PlayerMovement()
	{
		Vector2 vector = Vector2.zero;
		if (!this.agent.jumped && !this.agent.stomping2)
		{
			this.wasWalking = this.agent.walking;
		}
		if (this.agent.walking)
		{
			this.agent.walking = false;
		}
		if (this.agent.chargingForward)
		{
			Vector2 vector2 = (Quaternion.AngleAxis(this.tr.eulerAngles.z - 90f, Vector3.forward) * Vector3.up).normalized;
			if (!this.agent.oma.superSpecialAbility && !this.agent.statusEffects.hasTrait("FasterCharge"))
			{
				this.rb.AddForce(vector2 * 54f);
			}
			else
			{
				this.rb.AddForce(vector2 * 84f);
			}
			Vector3 position = this.agent.tr.position;
			this.agent.chargeDirection = vector2;
			if (Vector2.Distance(position, this.prevChargePos) < 0.04f)
			{
				this.chargingForwardInPlaceTime += Time.deltaTime;
			}
			if (this.chargingForwardInPlaceTime > 2f)
			{
				this.StopChargingForward();
			}
			this.prevChargePos = position;
		}
		if (this.agent.jumped && (!this.agent.stomping || this.wasWalking))
		{
			if (this.agent.bouncy || this.agent.melee.attackAnimPlaying)
			{
				this.agent.jumpSpeed = 0f;
			}
			Vector2 vector3 = this.agent.jumpDirection * this.agent.jumpSpeed;
			this.rb.AddForce(vector3);
			this.MindControlWalk(vector3, Vector2.zero, this.mostRecentTargetRot, false);
			return;
		}
		if (this.agent.stomping || this.agent.stomping2)
		{
			return;
		}
		if (this.agent.controllerType != "Keyboard")
		{
			if (!this.agent.mainGUI.openedInventory && !this.agent.worldSpaceGUI.openedObjectButtons && !this.agent.worldSpaceGUI.openedUseOn && !this.agent.mainGUI.openedQuestSheet && !this.agent.mainGUI.openedCharacterSheet && !this.agent.mainGUI.openedBigImage && !this.gc.mainGUI.openedCharacterSelect && !this.agent.mainGUI.openedScrollingMenu && !this.agent.mainGUI.openedScrollingMenuPersonal && !this.agent.mainGUI.openedCharacterCreation && !this.agent.mainGUI.openedSetSeed)
			{
				float num = this.gc.playerControl.heldAxisX[this.agent.isPlayer - 1];
				float num2 = this.gc.playerControl.heldAxisY[this.agent.isPlayer - 1];
				float num3 = 0.18f;
				if (this.gc.switchVersion)
				{
					num3 = 0.22f;
				}
				if (Mathf.Abs(num) < num3)
				{
					num = 0f;
				}
				if (Mathf.Abs(num2) < num3)
				{
					num2 = 0f;
				}
				if (!this.gc.playerControl.cantPressButtons && this.gc.playerControl.cantPressGameplayButtonsP[this.agent.isPlayer - 1] == 0 && this.gc.playerControl.cantPressGameplayButtonsPB[this.agent.isPlayer - 1] == 0)
				{
					vector = new Vector2(num, num2);
				}
				else
				{
					vector = Vector2.zero;
				}
				if (vector != Vector2.zero && !this.agent.walking)
				{
					this.agent.walking = true;
				}
				if (vector != Vector2.zero)
				{
					Vector2 normalized = vector.normalized;
					float num4 = Mathf.Atan2(normalized.y, normalized.x) * 57.29578f;
					if (num4 >= 75f && num4 <= 105f)
					{
						vector = new Vector2(0f, 1f);
					}
					else if (num4 >= -105f && num4 <= -75f)
					{
						vector = new Vector2(0f, -1f);
					}
					else if (num4 >= -15f && num4 <= 15f)
					{
						vector = new Vector2(1f, 0f);
					}
					else if (num4 >= 165f || num4 <= -165f)
					{
						vector = new Vector2(-1f, 0f);
					}
					if (this.agent.doorStuck == 4 && vector.x > 0f)
					{
						vector = new Vector2(0.01f, vector.y);
					}
					else if (this.agent.doorStuck == 3 && vector.x < 0f)
					{
						vector = new Vector2(-0.01f, vector.y);
					}
					else if (this.agent.doorStuck == 2 && vector.y > 0f)
					{
						vector = new Vector2(vector.x, 0.01f);
					}
					else if (this.agent.doorStuck == 1 && vector.y < 0f)
					{
						vector = new Vector2(vector.x, -0.01f);
					}
				}
			}
		}
		else if (this.agent.controllerType == "Keyboard" && !this.agent.worldSpaceGUI.openedObjectButtons && !this.gc.mainGUI.openedCharacterSelect && !this.agent.mainGUI.openedScrollingMenu && !this.agent.mainGUI.openedScrollingMenuPersonal && !this.agent.mainGUI.openedCharacterCreation && !this.agent.mainGUI.openedInventory && !this.agent.worldSpaceGUI.openedObjectButtons && !this.agent.worldSpaceGUI.openedUseOn && !this.agent.mainGUI.openedQuestSheet && !this.agent.mainGUI.openedCharacterSheet && !this.agent.mainGUI.openedBigImage && !this.gc.mainGUI.openedCharacterSelect && !this.agent.mainGUI.openedScrollingMenu && !this.agent.mainGUI.openedScrollingMenuPersonal && !this.agent.mainGUI.openedCharacterCreation && !this.agent.mainGUI.openedSetSeed && !this.gc.playerControl.cantPressButtons && this.gc.playerControl.cantPressGameplayButtonsP[this.agent.isPlayer - 1] == 0 && this.gc.playerControl.cantPressGameplayButtonsPB[this.agent.isPlayer - 1] == 0)
		{
			int num5 = 0;
			int num6 = 0;
			if (this.gc.playerControl.heldLeftK[0])
			{
				vector -= Vector2.right;
				num5++;
			}
			if (this.gc.playerControl.heldRightK[0])
			{
				vector += Vector2.right;
				num5++;
			}
			if (this.gc.playerControl.heldUpK[0])
			{
				vector += Vector2.up;
				num6++;
			}
			if (this.gc.playerControl.heldDownK[0])
			{
				vector -= Vector2.up;
				num6++;
			}
			if (this.agent.doorStuck == 4 && vector.x > 0f)
			{
				vector = new Vector2(0.01f, vector.y);
			}
			else if (this.agent.doorStuck == 3 && vector.x < 0f)
			{
				vector = new Vector2(-0.01f, vector.y);
			}
			else if (this.agent.doorStuck == 2 && vector.y > 0f)
			{
				vector = new Vector2(vector.x, 0.01f);
			}
			else if (this.agent.doorStuck == 1 && vector.y < 0f)
			{
				vector = new Vector2(vector.x, -0.01f);
			}
			if ((num5 == 1 || num6 == 1) && !this.agent.walking)
			{
				this.agent.walking = true;
			}
		}
		if (this.agent.confused)
		{
			vector = new Vector2(-vector.x, -vector.y);
		}
		if (this.agent.chargingForward && !this.agent.jumped)
		{
			this.agent.jumpSpeed = 54f;
			this.agent.jumpDirection = this.agent.chargeDirection;
			this.agent.jumpEuler = this.agent.tr.eulerAngles;
		}
		else if (this.agent.walking && !this.agent.jumped)
		{
			this.agent.jumpDirection = vector;
			if (this.agent.bouncy || this.agent.melee.attackAnimPlaying)
			{
				this.agent.jumpSpeed = 0f;
			}
			else
			{
				this.agent.jumpSpeed = this.agent.GetCurSpeed(true);
			}
			this.agent.jumpEuler = this.agent.tr.eulerAngles;
		}
		Vector2 vector4 = vector.normalized;
		if (this.agent.doorStuck != 0)
		{
			vector4 = vector;
		}
		Vector2 vector5 = Vector2.zero;
		float num7 = 0f;
		bool flag = true;
		if (this.agent.melee.canMove && vector4 != Vector2.zero && !this.agent.blockWalking)
		{
			vector5 = vector4 * this.agent.GetCurSpeed();
			if (this.agent.mindControlling)
			{
				flag = false;
			}
			if (flag)
			{
				this.rb.AddForce(vector5);
			}
		}
		if (this.agent.walking)
		{
			if (!this.agent.blockWalking)
			{
				this.StopChargingForward();
				float num8 = Mathf.Atan2(vector4.y, vector4.x) * 57.29578f;
				Quaternion.Euler(0f, 0f, num8);
				num7 = num8;
				if (!this.agent.target.AttackTowardTarget() || !this.agent.gun.meshRenderer.enabled)
				{
					float num9 = Mathf.LerpAngle(this.rb.rotation, num8, Time.deltaTime * 15f);
					this.rb.rotation = num9;
				}
			}
			else
			{
				this.agent.walking = false;
			}
		}
		else
		{
			this.agent.blockWalking = false;
		}
		this.MindControlWalk(vector5, vector4, num7, true);
		if (!flag)
		{
			this.agent.walking = false;
		}
	}

	private void MindControlWalk(Vector2 playerForce, Vector2 dirNormalized, float targetRot, bool useDirNormalized)
	{
		if (this.agent.hasMindControl)
		{
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (agent.oma.mindControlled && agent.mindControlAgent == this.agent)
				{
					if ((this.agent.walking || this.agent.jumped || agent.jumped) && !this.agent.relationships.MindControlPause() && !agent.relationships.MindControlPause())
					{
						if (!agent.jumped)
						{
							agent.walking = true;
							if (useDirNormalized)
							{
								agent.rb.AddForce(dirNormalized * agent.GetCurSpeed());
							}
							else
							{
								agent.rb.AddForce(playerForce);
							}
							if (!this.agent.jumped)
							{
								agent.movement.mostRecentTargetRot = targetRot;
								agent.rb.rotation = targetRot;
							}
							else
							{
								agent.rb.rotation = agent.movement.mostRecentTargetRot;
							}
						}
						else
						{
							agent.rb.AddForce(this.agent.jumpDirection * this.agent.jumpSpeed);
							agent.rb.rotation = agent.movement.mostRecentTargetRot;
						}
					}
					else
					{
						agent.walking = false;
					}
				}
			}
		}
	}

	public string FindAngle8Dir(float myAngle)
	{
		string text = "";
		if (myAngle < 22.5f || myAngle >= 337.5f)
		{
			text = "E";
		}
		else if (myAngle >= 22.5f && myAngle < 67.5f)
		{
			text = "NE";
		}
		else if (myAngle >= 67.5f && myAngle < 112.5f)
		{
			text = "N";
		}
		else if (myAngle >= 112.5f && myAngle < 157.5f)
		{
			text = "NW";
		}
		else if (myAngle >= 157.5f && myAngle < 202.5f)
		{
			text = "W";
		}
		else if (myAngle >= 202.5f && myAngle < 247.5f)
		{
			text = "SW";
		}
		else if (myAngle >= 247.5f && myAngle < 292.5f)
		{
			text = "S";
		}
		else if (myAngle >= 292.5f && myAngle < 337.5f)
		{
			text = "SE";
		}
		return text;
	}

	public string FindAngleFromByte(int myAngle)
	{
		string text = "";
		switch (myAngle)
		{
		case 1:
			text = "N";
			break;
		case 2:
			text = "NE";
			break;
		case 3:
			text = "E";
			break;
		case 4:
			text = "SE";
			break;
		case 5:
			text = "S";
			break;
		case 6:
			text = "SW";
			break;
		case 7:
			text = "W";
			break;
		case 8:
			text = "NW";
			break;
		}
		return text;
	}

	public float FindRotationFromByte(int myAngle)
	{
		float num = 0f;
		switch (myAngle)
		{
		case 1:
			num = 90f;
			break;
		case 2:
			num = 45f;
			break;
		case 3:
			num = 0f;
			break;
		case 4:
			num = 315f;
			break;
		case 5:
			num = 270f;
			break;
		case 6:
			num = 225f;
			break;
		case 7:
			num = 180f;
			break;
		case 8:
			num = 135f;
			break;
		}
		return num;
	}

	public byte FindByteFromPlayerDir(string playerDir)
	{
		byte b = 0;
		uint num = <PrivateImplementationDetails>.ComputeStringHash(playerDir);
		if (num <= 1778557231U)
		{
			if (num <= 937851900U)
			{
				if (num != 702965234U)
				{
					if (num == 937851900U)
					{
						if (playerDir == "NE")
						{
							b = 2;
						}
					}
				}
				else if (playerDir == "NW")
				{
					b = 8;
				}
			}
			else if (num != 1543670565U)
			{
				if (num == 1778557231U)
				{
					if (playerDir == "SW")
					{
						b = 6;
					}
				}
			}
			else if (playerDir == "SE")
			{
				b = 4;
			}
		}
		else if (num <= 3406561745U)
		{
			if (num != 3222007936U)
			{
				if (num == 3406561745U)
				{
					if (playerDir == "N")
					{
						b = 1;
					}
				}
			}
			else if (playerDir == "E")
			{
				b = 3;
			}
		}
		else if (num != 3524005078U)
		{
			if (num == 3591115554U)
			{
				if (playerDir == "S")
				{
					b = 5;
				}
			}
		}
		else if (playerDir == "W")
		{
			b = 7;
		}
		return b;
	}

	public float FindAngleFromDirReverse(string myDir)
	{
		float num = 0f;
		uint num2 = <PrivateImplementationDetails>.ComputeStringHash(myDir);
		if (num2 <= 1778557231U)
		{
			if (num2 <= 937851900U)
			{
				if (num2 != 702965234U)
				{
					if (num2 == 937851900U)
					{
						if (myDir == "NE")
						{
							num = 45f;
						}
					}
				}
				else if (myDir == "NW")
				{
					num = 135f;
				}
			}
			else if (num2 != 1543670565U)
			{
				if (num2 == 1778557231U)
				{
					if (myDir == "SW")
					{
						num = 225f;
					}
				}
			}
			else if (myDir == "SE")
			{
				num = 315f;
			}
		}
		else if (num2 <= 3406561745U)
		{
			if (num2 != 3222007936U)
			{
				if (num2 == 3406561745U)
				{
					if (myDir == "N")
					{
						num = 90f;
					}
				}
			}
			else if (myDir == "E")
			{
				num = 0f;
			}
		}
		else if (num2 != 3524005078U)
		{
			if (num2 == 3591115554U)
			{
				if (myDir == "S")
				{
					num = 270f;
				}
			}
		}
		else if (myDir == "W")
		{
			num = 180f;
		}
		return num;
	}

	public float RotateToAngle8Dir(float myAngle)
	{
		float num = 0f;
		if (myAngle < 22.5f || myAngle >= 337.5f)
		{
			num = 0f;
		}
		else if (myAngle >= 22.5f && myAngle < 67.5f)
		{
			num = 45f;
		}
		else if (myAngle >= 67.5f && myAngle < 112.5f)
		{
			num = 90f;
		}
		else if (myAngle >= 112.5f && myAngle < 157.5f)
		{
			num = 135f;
		}
		else if (myAngle >= 157.5f && myAngle < 202.5f)
		{
			num = 180f;
		}
		else if (myAngle >= 202.5f && myAngle < 247.5f)
		{
			num = 225f;
		}
		else if (myAngle >= 247.5f && myAngle < 292.5f)
		{
			num = 270f;
		}
		else if (myAngle >= 292.5f && myAngle < 337.5f)
		{
			num = 315f;
		}
		this.rb.rotation = num;
		return num;
	}

	public void LateUpdateMovement()
	{
		this.prevPosition = this.tr.position;
	}
}
