using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Melee : PlayfieldObject
{
	public int defaultDamage = 10;

	public string meleeType;

	public InvItem invItem;

	public Agent agent;

	public bool canDamage;

	public PlayfieldObject attackObject;

	public Vector3 attackPosition;

	public List<Vector2> attackPositionList = new List<Vector2>();

	public int meleeState;

	public BoxCollider2D boxCollider2D;

	public Movement movement;

	public MeshRenderer meshRendererMelee;

	public MeshRenderer meshRendererMeleeH;

	public MeshRenderer meshRendererArm1;

	public MeshRenderer meshRendererArm2;

	public tk2dSprite meleeSprite;

	public tk2dSprite arm1Sprite;

	public tk2dSprite arm2Sprite;

	public Renderer meleeSpriteRenderer;

	public Renderer arm1SpriteRenderer;

	public Renderer arm2SpriteRenderer;

	public Renderer realArm1;

	public Renderer realArm2;

	public tk2dSprite realArm2Sprite;

	public tk2dSprite realArm2HSprite;

	public Material meleeOff;

	public Material arm1Off;

	public Material arm2Off;

	public Material meleeLightUp;

	public Material arm1LightUp;

	public Material arm2LightUp;

	public Transform meleeTr;

	public Transform arm1Tr;

	public Transform arm2Tr;

	public Animator meleeContainerAnim;

	public Transform meleeContainerTr;

	public Transform meleeContainer2Tr;

	public Movement meleeContainerMovement;

	public MeleeContainer meleeContainer;

	public MeleeColliders meleeColliders;

	public float visibleTime;

	public InvItem visibleMelee;

	public MeleeHitbox meleeHitbox;

	public bool canAttackAgain;

	public bool didAttackAgain;

	public bool didAttackAgainSpecial;

	public bool canMove;

	public bool throwing;

	public bool depletedDuringThisAttack;

	public int depletedDuringThisAttackAmount;

	public bool successfullyBackstabbed;

	public bool successfullySleepKilled;

	public bool mustDoBackstab;

	public GameObject particles;

	public GameObject hitParticles;

	public Transform hitParticlesTr;

	public bool twoHandSwing;

	public Vector3 heldItemScale;

	public Vector3 diminutiveScale;

	public Vector3 meleeScale;

	public bool fakeHitAgent;

	public List<GameObject> recentFakeHitObjects = new List<GameObject>();

	public List<float> recentFakeHitObjectTimers = new List<float>();

	public Transform meleeHelperTr;

	public string animClass;

	public string specialEquippedName;

	public string specialAbilityName;

	public string equippedItemName;

	public bool specialLunge;

	public bool attackAnimPlaying;

	private Coroutine disableFailSafeCoroutine;

	private int failSafeCount;

	public bool refreshWeapon;

	public new void RevertAllVars()
	{
		this.canDamage = false;
		this.attackObject = null;
		this.attackPosition = Vector3.zero;
		this.attackPositionList.Clear();
		this.meleeState = 0;
		this.visibleTime = 0f;
		this.visibleMelee = null;
		this.canAttackAgain = true;
		this.didAttackAgain = false;
		this.didAttackAgainSpecial = false;
		this.canMove = true;
		this.throwing = false;
		this.depletedDuringThisAttack = false;
		this.depletedDuringThisAttackAmount = 0;
		this.successfullyBackstabbed = false;
		this.successfullySleepKilled = false;
		this.mustDoBackstab = false;
		this.twoHandSwing = false;
		this.heldItemScale = new Vector3(0.7f, 0.7f, 1f);
		this.diminutiveScale = new Vector3(1.5f, 1.5f, 1f);
		this.meleeScale = new Vector3(1.3f, 1.3f, 1f);
		this.fakeHitAgent = false;
		this.recentFakeHitObjects.Clear();
		this.recentFakeHitObjectTimers.Clear();
		this.arm1Sprite.color = this.agent.agentHitboxScript.skinColor;
		this.arm2Sprite.color = this.agent.agentHitboxScript.skinColor;
		this.specialLunge = false;
		this.attackAnimPlaying = false;
		this.refreshWeapon = false;
		this.meleeHitbox.SetDisabled();
		this.agent.agentHitboxScript.heldItem.GetComponent<Renderer>().enabled = false;
		this.agent.agentHitboxScript.heldItem2.GetComponent<Renderer>().enabled = false;
		this.specialEquippedName = "";
		this.equippedItemName = "";
		this.specialAbilityName = "";
		this.disableFailSafeCoroutine = null;
		this.failSafeCount = 0;
	}

	protected override void Awake()
	{
		base.Awake();
		this.agent = base.transform.parent.transform.parent.transform.parent.transform.parent.transform.parent.GetComponent<Agent>();
		this.movement = base.GetComponent<Movement>();
		this.boxCollider2D = base.GetComponentInChildren<BoxCollider2D>();
		this.meshRendererArm1 = base.transform.GetChild(0).GetComponent<MeshRenderer>();
		this.meshRendererArm2 = base.transform.GetChild(1).GetComponent<MeshRenderer>();
		this.realArm1 = this.agent.transform.GetChild(0).transform.GetChild(0).GetComponent<AgentHitbox>().arm1.GetComponent<Renderer>();
		this.realArm2 = this.agent.transform.GetChild(0).transform.GetChild(0).GetComponent<AgentHitbox>().arm2.GetComponent<Renderer>();
		this.realArm2Sprite = this.realArm2.GetComponent<tk2dSprite>();
		this.realArm2HSprite = this.realArm2.transform.Find("Arm2H").GetComponent<tk2dSprite>();
		this.meshRendererMelee = this.meshRendererArm1.transform.GetChild(0).GetComponent<MeshRenderer>();
		this.meshRendererMeleeH = this.meshRendererMelee.transform.GetChild(0).GetComponent<MeshRenderer>();
		this.arm1Sprite = base.transform.GetChild(0).GetComponent<tk2dSprite>();
		this.arm2Sprite = base.transform.GetChild(1).GetComponent<tk2dSprite>();
		this.meleeSprite = this.arm1Sprite.transform.GetChild(0).GetComponent<tk2dSprite>();
		this.arm1SpriteRenderer = this.arm1Sprite.GetComponent<Renderer>();
		this.arm2SpriteRenderer = this.arm2Sprite.GetComponent<Renderer>();
		this.meleeSpriteRenderer = this.meleeSprite.GetComponent<Renderer>();
		this.meleeTr = this.arm1Sprite.transform.GetChild(0).transform;
		this.arm1Tr = this.arm1Sprite.transform;
		this.arm2Tr = this.arm2Sprite.transform;
		this.meleeContainerAnim = base.transform.parent.transform.parent.GetComponent<Animator>();
		this.meleeContainerTr = base.transform.parent.transform.parent.transform;
		this.meleeContainer2Tr = base.transform.parent.transform;
		this.meleeContainerMovement = base.transform.parent.transform.parent.GetComponent<Movement>();
		this.meleeContainer = this.meleeContainerTr.GetComponent<MeleeContainer>();
		this.meleeHelperTr = base.transform.parent.transform.parent.transform.GetChild(0).transform;
		this.meleeColliders = this.meleeContainer2Tr.GetChild(1).GetComponent<MeleeColliders>();
		this.meleeColliders.go = this.meleeColliders.gameObject;
		this.meleeHitbox = base.GetComponentInChildren<MeleeHitbox>();
		this.hitParticles = this.arm1Sprite.transform.Find("HitParticles").gameObject;
		this.hitParticlesTr = this.hitParticles.transform;
		this.heldItemScale = new Vector3(0.7f, 0.7f, 1f);
		this.diminutiveScale = new Vector3(1.5f, 1.5f, 1f);
		this.meleeScale = new Vector3(1.3f, 1.3f, 1f);
		base.objectName = "Melee";
		this.playfieldObjectType = "Melee";
		this.meleeContainerAnim.enabled = false;
		this.playfieldObjectMelee = this;
		this.isMelee = true;
	}

	private void Start()
	{
		this.canAttackAgain = true;
		this.mainGUI = this.agent.mainGUI;
		this.worldSpaceGUI = this.agent.worldSpaceGUI;
		this.arm1Sprite.color = this.agent.agentHitboxScript.skinColor;
		this.arm2Sprite.color = this.agent.agentHitboxScript.skinColor;
		this.HideMelee();
		this.agent.agentHitboxScript.heldItem.GetComponent<Renderer>().enabled = false;
		this.agent.agentHitboxScript.heldItem2.GetComponent<Renderer>().enabled = false;
		this.canMove = true;
		if (!this.gc.spawnerMain.setMeleeMaterials)
		{
			this.gc.spawnerMain.setMeleeMaterials = true;
			this.gc.spawnerMain.meleeArm1Off = this.gc.spawnerMain.agentsMaterial;
			this.gc.spawnerMain.meleeArm2Off = this.gc.spawnerMain.agentsMaterial;
			this.gc.spawnerMain.meleeOff = this.gc.spawnerMain.itemsMaterial;
			this.gc.spawnerMain.meleeArm1Off.shader = this.agent.defaultShader;
			this.gc.spawnerMain.meleeArm2Off.shader = this.agent.defaultShader;
			this.gc.spawnerMain.meleeOff.shader = this.agent.defaultShader;
			this.gc.spawnerMain.meleeArm1LightUp = global::UnityEngine.Object.Instantiate<Material>(this.gc.spawnerMain.meleeArm1Off);
			this.gc.spawnerMain.meleeArm1LightUp.shader = this.gc.lightUpShader;
			this.gc.spawnerMain.meleeArm2LightUp = global::UnityEngine.Object.Instantiate<Material>(this.gc.spawnerMain.meleeArm2Off);
			this.gc.spawnerMain.meleeArm2LightUp.shader = this.gc.lightUpShader;
			this.gc.spawnerMain.meleeLightUp = global::UnityEngine.Object.Instantiate<Material>(this.gc.spawnerMain.meleeOff);
			this.gc.spawnerMain.meleeLightUp.shader = this.gc.lightUpShader;
		}
		this.arm1Off = this.gc.spawnerMain.meleeArm1Off;
		this.arm2Off = this.gc.spawnerMain.meleeArm2Off;
		this.meleeOff = this.gc.spawnerMain.meleeOff;
		this.arm1LightUp = this.gc.spawnerMain.meleeArm1LightUp;
		this.arm2LightUp = this.gc.spawnerMain.meleeArm2LightUp;
		this.meleeLightUp = this.gc.spawnerMain.meleeLightUp;
	}

	public void SetWeaponCooldown(float cooldownTime)
	{
		this.agent.weaponCooldown = cooldownTime;
	}

	public void Attack(PlayfieldObject myAttackObject)
	{
		this.attackObject = myAttackObject;
		this.CheckAttack(false);
	}

	public void AttackSpecial(PlayfieldObject myAttackObject)
	{
		this.attackObject = myAttackObject;
		this.CheckAttack(true);
	}

	public void Throw()
	{
		this.Throw(false, null);
	}

	public void Throw(bool noMoreLeft, InvItem myItem)
	{
		this.throwing = true;
		this.ShowMelee(false);
		this.canAttackAgain = false;
		this.didAttackAgain = false;
		if (this.agent.gun.visibleGun != null)
		{
			this.agent.gun.HideGun();
		}
		bool flag = false;
		if (this.agent.inventory.equippedSpecialAbility != null && this.agent.inventory.equippedSpecialAbility.specialMeleeTexture)
		{
			flag = true;
		}
		if (flag)
		{
			this.realArm1.enabled = false;
		}
		else
		{
			this.realArm2.enabled = false;
		}
		if (this.agent.isPlayer > 0 && !this.agent.outOfControl && this.agent.localPlayer)
		{
			this.agent.agentSpriteContainer.rotation = Quaternion.identity;
			this.agent.agentSpriteTransform.rotation = Quaternion.identity;
			if (this.agent.controllerType == "Keyboard" && !this.gc.sessionDataBig.trackpadMode)
			{
				this.meleeContainerMovement.RotateToMouseTrOffset(this.agent.agentCamera.actualCamera);
			}
			else if (this.agent.mainGUI.invInterface.thrownItem == null)
			{
				if (this.agent.target.AttackTowardTarget())
				{
					this.meleeContainerTr.rotation = Quaternion.Euler(0f, 0f, this.agent.target.transform.eulerAngles.z + 90f);
				}
				else
				{
					this.meleeContainerTr.rotation = Quaternion.Euler(0f, 0f, this.agent.gun.FindWeaponAngleGamepad());
				}
			}
			else
			{
				this.meleeContainerMovement.RotateToObjectTr(this.agent.target.gameObject);
				this.agent.mainGUI.invInterface.HideThrownItem();
			}
			this.agent.objectMult.ThrowItem(null, noMoreLeft, myItem);
			this.agent.movement.RotateToAngle(this.meleeContainerTr.eulerAngles.z);
		}
		else if ((this.agent.isPlayer > 0 && !this.agent.outOfControl && !this.agent.localPlayer) || (!this.gc.serverPlayer && !this.agent.localPlayer))
		{
			if (this.agent.oma.mindControlled && this.agent.mindControlAgent == this.gc.playerAgent && !this.gc.serverPlayer)
			{
				this.agent.agentSpriteContainer.rotation = Quaternion.identity;
				this.agent.agentSpriteTransform.rotation = Quaternion.identity;
				PlayfieldObject playfieldObject = this.agent.movement.FindAimTarget(false, bulletStatus.None);
				if (playfieldObject != null)
				{
					this.meleeContainerMovement.RotateToObjectTr(playfieldObject.gameObject);
				}
				else
				{
					this.meleeContainerTr.rotation = Quaternion.Euler(0f, 0f, this.agent.tr.eulerAngles.z);
				}
				this.agent.tr.eulerAngles = this.meleeContainerTr.eulerAngles;
				this.agent.objectMult.ThrowItem(null, noMoreLeft, myItem);
			}
			else if (this.attackObject != null)
			{
				this.meleeContainerMovement.RotateToObjectTr(this.attackObject.gameObject);
				this.agent.tr.eulerAngles = this.meleeContainerTr.eulerAngles;
			}
			else
			{
				this.meleeContainerMovement.RotateToPositionTr(this.attackPosition);
				this.agent.tr.eulerAngles = this.meleeContainerTr.eulerAngles;
			}
		}
		else if (this.agent.oma.mindControlled)
		{
			this.agent.agentSpriteContainer.rotation = Quaternion.identity;
			this.agent.agentSpriteTransform.rotation = Quaternion.identity;
			PlayfieldObject playfieldObject2 = this.agent.movement.FindAimTarget(false, bulletStatus.None);
			if (playfieldObject2 != null)
			{
				this.meleeContainerMovement.RotateToObjectTr(playfieldObject2.gameObject);
			}
			else
			{
				this.meleeContainerTr.rotation = Quaternion.Euler(0f, 0f, this.agent.tr.eulerAngles.z);
			}
			this.agent.tr.eulerAngles = this.meleeContainerTr.eulerAngles;
			this.agent.objectMult.ThrowItem(null, noMoreLeft, myItem);
		}
		else
		{
			this.agent.agentSpriteContainer.rotation = Quaternion.identity;
			this.agent.agentSpriteTransform.rotation = Quaternion.identity;
			this.meleeContainerMovement.RotateToObjectTr(this.agent.opponent.gameObject);
			this.movement.RotateToObjectTr(this.agent.opponent.gameObject);
			this.agent.objectMult.ThrowItem(this.agent.opponent, noMoreLeft, myItem);
		}
		this.SetWeaponCooldown(1f);
		this.meleeContainerAnim.speed = 5f;
		this.meleeContainerAnim.Play("Melee-Punch", -1, 0f);
		this.gc.audioHandler.Play(this.agent, "ThrowItem");
		this.agent.statusEffects.ExitBox(false);
		if (!this.agent.oma.superSpecialAbility || this.agent.statusEffects.hasTrait("FailedAttacksDontEndCamouflage"))
		{
			this.agent.statusEffects.RemoveInvisibleLimited();
		}
	}

	public void Attack(bool specialAbility)
	{
		int isPlayer = this.agent.isPlayer;
		if (this.gc.testMe2 && this.agent.isPlayer == 0)
		{
			return;
		}
		bool flag = false;
		InvItem invItem = null;
		try
		{
			this.agent.statusEffects.ExitBox(false);
		}
		catch
		{
			string text = "Attack Error 1 ";
			Agent agent = this.agent;
			Debug.LogError(text + ((agent != null) ? agent.ToString() : null));
		}
		bool flag2 = false;
		if (this.specialLunge)
		{
			flag2 = true;
		}
		try
		{
			if (specialAbility)
			{
				invItem = this.agent.inventory.equippedSpecialAbility;
			}
			else
			{
				invItem = this.agent.inventory.equippedWeapon;
			}
		}
		catch
		{
			if (this.gc.loadComplete)
			{
				string[] array = new string[6];
				array[0] = "Attack Error 2 ";
				int num = 1;
				Agent agent2 = this.agent;
				array[num] = ((agent2 != null) ? agent2.ToString() : null);
				array[2] = " - ";
				int num2 = 3;
				InvDatabase inventory = this.agent.inventory;
				array[num2] = ((inventory != null) ? inventory.ToString() : null);
				array[4] = " - ";
				array[5] = specialAbility.ToString();
				Debug.LogError(string.Concat(array));
			}
		}
		if (invItem == null)
		{
			if (this.gc.loadComplete)
			{
				string text2 = "Attack Error 3 ";
				Agent agent3 = this.agent;
				Debug.LogError(text2 + ((agent3 != null) ? agent3.ToString() : null) + " - " + specialAbility.ToString());
			}
			invItem = this.agent.inventory.fist;
			if (!specialAbility)
			{
				this.agent.inventory.equippedWeapon = invItem;
			}
		}
		if (invItem.invItemCount > 0 || specialAbility || invItem.invItemName == "Fist")
		{
			flag = true;
		}
		else if (this.agent.isPlayer > 0)
		{
			this.agent.inventory.ChooseWeapon();
			Debug.Log("Melee Broken");
		}
		if (flag)
		{
			try
			{
				this.ShowMelee(specialAbility);
			}
			catch
			{
				string text3 = "Attack Error 4 ";
				Agent agent4 = this.agent;
				Debug.LogError(text3 + ((agent4 != null) ? agent4.ToString() : null) + " - " + specialAbility.ToString());
			}
			if (specialAbility)
			{
				this.invItem = this.agent.inventory.equippedSpecialAbility;
			}
			else
			{
				this.invItem = this.agent.inventory.equippedWeapon;
			}
			this.canAttackAgain = false;
			this.didAttackAgain = false;
			PlayfieldObject playfieldObject = null;
			if (this.agent.isPlayer > 0 && !this.agent.outOfControl && this.agent.localPlayer)
			{
				try
				{
					this.agent.agentSpriteContainer.rotation = Quaternion.identity;
					this.agent.agentSpriteTransform.rotation = Quaternion.identity;
					playfieldObject = this.agent.movement.FindAimTarget(false, bulletStatus.None);
					if (specialAbility && this.agent.statusEffects.specialAttackAimObject != this.agent)
					{
						playfieldObject = this.agent.statusEffects.specialAttackAimObject;
					}
					if (this.agent.controllerType == "Keyboard" && !this.gc.sessionDataBig.trackpadMode)
					{
						if (playfieldObject != null)
						{
							this.meleeContainerMovement.RotateToObjectTr(playfieldObject.gameObject);
						}
						else
						{
							this.meleeContainerMovement.RotateToMouseTrOffset(this.agent.agentCamera.actualCamera);
						}
					}
					else if (this.agent.target.AttackTowardTarget())
					{
						if (playfieldObject != null)
						{
							this.meleeContainerMovement.RotateToObjectTr(playfieldObject.gameObject);
						}
						else
						{
							this.meleeContainerTr.rotation = Quaternion.Euler(0f, 0f, this.agent.target.transform.eulerAngles.z + 90f);
						}
					}
					else if (playfieldObject != null)
					{
						this.meleeContainerMovement.RotateToObjectTr(playfieldObject.gameObject);
					}
					else
					{
						this.meleeContainerTr.rotation = Quaternion.Euler(0f, 0f, this.agent.gun.FindWeaponAngleGamepad());
					}
					this.agent.objectMult.MultAttackMelee(playfieldObject, specialAbility, flag2);
					this.agent.tr.eulerAngles = this.meleeContainerTr.eulerAngles;
					goto IL_0881;
				}
				catch
				{
					string[] array2 = new string[6];
					array2[0] = "Attack Error 5 ";
					int num3 = 1;
					Agent agent5 = this.agent;
					array2[num3] = ((agent5 != null) ? agent5.ToString() : null);
					array2[2] = " - ";
					array2[3] = specialAbility.ToString();
					array2[4] = " - ";
					int num4 = 5;
					CameraScript agentCamera = this.agent.agentCamera;
					array2[num4] = ((agentCamera != null) ? agentCamera.ToString() : null);
					Debug.LogError(string.Concat(array2));
					goto IL_0881;
				}
			}
			if ((this.agent.isPlayer > 0 && !this.agent.outOfControl && !this.agent.localPlayer) || (!this.gc.serverPlayer && !this.agent.localPlayer))
			{
				try
				{
					if (this.agent.oma.mindControlled && this.agent.mindControlAgent == this.gc.playerAgent && !this.gc.serverPlayer)
					{
						this.agent.agentSpriteContainer.rotation = Quaternion.identity;
						this.agent.agentSpriteTransform.rotation = Quaternion.identity;
						playfieldObject = this.agent.movement.FindAimTarget(false, bulletStatus.None);
						if (playfieldObject != null)
						{
							this.meleeContainerMovement.RotateToObjectTr(playfieldObject.gameObject);
						}
						else
						{
							this.meleeContainerTr.rotation = Quaternion.Euler(0f, 0f, this.agent.tr.eulerAngles.z);
						}
						this.agent.tr.eulerAngles = this.meleeContainerTr.eulerAngles;
						this.agent.objectMult.MultAttackMelee(this.attackObject, specialAbility, flag2);
					}
					else if (this.attackObject != null)
					{
						this.meleeContainerMovement.RotateToObjectTr(this.attackObject.gameObject);
						this.agent.tr.eulerAngles = this.meleeContainerTr.eulerAngles;
					}
					else
					{
						this.meleeContainerMovement.RotateToPositionTr(this.attackPosition);
						this.agent.tr.eulerAngles = this.meleeContainerTr.eulerAngles;
					}
					if (this.agent.combat.clientMelee)
					{
						this.agent.objectMult.MultAttackMelee(this.attackObject, specialAbility, flag2);
					}
					goto IL_0881;
				}
				catch
				{
					string[] array3 = new string[6];
					array3[0] = "Attack Error 6 ";
					int num5 = 1;
					Agent agent6 = this.agent;
					array3[num5] = ((agent6 != null) ? agent6.ToString() : null);
					array3[2] = " - ";
					array3[3] = specialAbility.ToString();
					array3[4] = " - ";
					int num6 = 5;
					CameraScript agentCamera2 = this.agent.agentCamera;
					array3[num6] = ((agentCamera2 != null) ? agentCamera2.ToString() : null);
					Debug.LogError(string.Concat(array3));
					goto IL_0881;
				}
			}
			try
			{
				if (this.attackObject != null)
				{
					if (flag2)
					{
						this.meleeContainerMovement.RotateToAngleTransform(this.agent.combat.chargingAngle);
						this.agent.movement.RotateToAngleTransform(this.agent.combat.chargingAngle);
					}
					else
					{
						this.meleeContainerMovement.RotateToObjectTr(this.attackObject.gameObject);
					}
					this.agent.objectMult.MultAttackMelee(this.attackObject, specialAbility, flag2);
				}
				else
				{
					this.agent.agentSpriteContainer.rotation = Quaternion.identity;
					this.agent.agentSpriteTransform.rotation = Quaternion.identity;
					playfieldObject = this.agent.movement.FindAimTarget(false, bulletStatus.None);
					if (playfieldObject != null)
					{
						this.meleeContainerMovement.RotateToObjectTr(playfieldObject.gameObject);
					}
					else
					{
						this.meleeContainerTr.rotation = Quaternion.Euler(0f, 0f, this.agent.tr.eulerAngles.z);
					}
					if (this.agent.oma.mindControlled && this.agent.mindControlAgent.localPlayer)
					{
						this.agent.objectMult.MultAttackMelee(null, specialAbility, flag2);
					}
				}
			}
			catch
			{
				string[] array4 = new string[6];
				array4[0] = "Attack Error 7 ";
				int num7 = 1;
				Agent agent7 = this.agent;
				array4[num7] = ((agent7 != null) ? agent7.ToString() : null);
				array4[2] = " - ";
				array4[3] = specialAbility.ToString();
				array4[4] = " - ";
				int num8 = 5;
				CameraScript agentCamera3 = this.agent.agentCamera;
				array4[num8] = ((agentCamera3 != null) ? agentCamera3.ToString() : null);
				Debug.LogError(string.Concat(array4));
			}
			IL_0881:
			float num9 = 20f;
			float num10 = 20f;
			float num11 = 40f;
			float num12 = 80f;
			try
			{
				if (flag2)
				{
					num10 = 400f;
					num11 = 400f;
					num12 = 400f;
				}
				else if (this.agent.statusEffects.hasTrait("LongLunge2"))
				{
					num10 *= 1.8f;
					num11 *= 1.8f;
					num12 *= 1.8f;
				}
				else if (this.agent.statusEffects.hasTrait("LongLunge"))
				{
					num10 *= 1.5f;
					num11 *= 1.5f;
					num12 *= 1.5f;
				}
				if (this.agent.statusEffects.hasTrait("Paralyzed"))
				{
					num10 = 0f;
					num11 = 0f;
					num12 = 0f;
					num9 = 0f;
				}
				if (this.agent.statusEffects.hasTrait("MeleeMobility"))
				{
					if (num10 != 0f)
					{
						num10 /= 2f;
					}
					if (num11 != 0f)
					{
						num11 /= 2f;
					}
					if (num12 != 0f)
					{
						num12 /= 2f;
					}
					if (num9 != 0f)
					{
						num9 /= 2f;
					}
				}
				this.meleeContainerTr.localScale = this.meleeScale;
				if (this.agent.agentSpriteTransform.localScale.x > 0.65f && this.agent.agentSpriteTransform.localScale.x < 0.67f)
				{
					this.meleeContainerTr.localScale = new Vector3(this.meleeContainerTr.localScale.x * this.diminutiveScale.x, this.meleeContainerTr.localScale.y * this.diminutiveScale.y, 1f);
				}
			}
			catch
			{
				string text4 = "Attack Error 8 ";
				Agent agent8 = this.agent;
				Debug.LogError(text4 + ((agent8 != null) ? agent8.ToString() : null) + " - " + specialAbility.ToString());
			}
			if (this.agent.isPlayer != 0 && this.agent.localPlayer && playfieldObject != null && playfieldObject.playfieldObjectAgent != null)
			{
				Agent playfieldObjectAgent = playfieldObject.playfieldObjectAgent;
				if (this.agent.statusEffects.hasTrait("Backstabber") && ((playfieldObjectAgent.mostRecentGoalCode != goalType.Battle && playfieldObjectAgent.mostRecentGoalCode != goalType.Flee) || playfieldObjectAgent.frozen || this.agent.invisible) && !playfieldObjectAgent.movement.HasLOSObjectBehind(this.agent) && !playfieldObjectAgent.sleeping && !playfieldObjectAgent.dead)
				{
					playfieldObjectAgent.agentHelperTr.localPosition = new Vector3(-0.64f, 0f, 0f);
					if (!this.gc.tileInfo.IsOverlapping(playfieldObjectAgent.agentHelperTr.position, "Wall"))
					{
						playfieldObjectAgent.agentHelperTr.localPosition = Vector3.zero;
						this.mustDoBackstab = true;
					}
				}
			}
			bool flag3 = false;
			try
			{
				string invItemName = invItem.invItemName;
				if (invItemName != null)
				{
					uint num13 = <PrivateImplementationDetails>.ComputeStringHash(invItemName);
					if (num13 <= 1933255657U)
					{
						if (num13 <= 1009727958U)
						{
							if (num13 <= 213595888U)
							{
								if (num13 != 3636164U)
								{
									if (num13 == 213595888U)
									{
										if (invItemName == "ChloroformHankie")
										{
											this.SetWeaponCooldown(1f);
											this.meleeContainerAnim.speed = 5f;
											this.meleeContainerAnim.Play("Melee-Punch", -1, 0f);
											this.meleeHitbox.boxColliderDefaultSizeX = 0.16f;
											this.meleeHitbox.boxColliderDefaultSizeY = 0.16f;
											this.meleeHitbox.boxColliderDefaultOffsetX = 0f;
											this.meleeHitbox.boxColliderDefaultOffsetY = 0f;
											this.agent.movement.KnockForward(this.agent.tr.rotation, num9, true);
											this.canMove = false;
											this.realArm2.enabled = false;
											if (!flag2)
											{
												this.gc.audioHandler.Play(this.agent, "SwingWeaponSmall");
											}
											this.hitParticlesTr.localPosition = Vector3.zero;
											this.animClass = "Fist";
											goto IL_20C1;
										}
									}
								}
								else if (invItemName == "FlamingHook")
								{
									goto IL_20C1;
								}
							}
							else if (num13 != 264454281U)
							{
								if (num13 != 735694647U)
								{
									if (num13 == 1009727958U)
									{
										if (invItemName == "Duster")
										{
											this.SetWeaponCooldown(0f);
											this.meleeContainerAnim.speed = 2f;
											this.meleeContainerAnim.Play("Melee-Dust", -1, 0f);
											this.meleeHitbox.boxColliderDefaultSizeX = 0f;
											this.meleeHitbox.boxColliderDefaultSizeY = 0f;
											this.meleeHitbox.boxColliderDefaultOffsetX = 0f;
											this.meleeHitbox.boxColliderDefaultOffsetY = 0f;
											this.canMove = false;
											this.realArm1.enabled = false;
											this.gc.audioHandler.Play(this.agent, "ButlerBotClean");
											this.animClass = "Swing";
											goto IL_20C1;
										}
									}
								}
								else if (invItemName == "Fist")
								{
									bool flag4 = true;
									this.SetWeaponCooldown(1f);
									this.meleeContainerAnim.speed = 5f;
									if (this.agent.agentName == "WerewolfB" || this.agent.statusEffects.hasTrait("FleshFeast") || this.agent.statusEffects.hasTrait("FleshFeast2"))
									{
										this.agent.inventory.fist.hitSoundType = "WerewolfSlash";
										if (!flag2)
										{
											if (this.agent.agentName == "WerewolfB")
											{
												this.meleeContainerAnim.Play("Melee-SwingClawBig", -1, 0f);
											}
											else if (this.agent.statusEffects.hasTrait("FleshFeast") || this.agent.statusEffects.hasTrait("FleshFeast2"))
											{
												this.meleeContainerAnim.Play("Melee-SwingClawMed", -1, 0f);
											}
											this.realArm1.enabled = false;
											flag4 = false;
											this.meleeHitbox.boxColliderDefaultSizeX = 0.08f;
											this.meleeHitbox.boxColliderDefaultSizeY = 0.08f;
											this.meleeHitbox.boxColliderDefaultOffsetX = 0f;
											this.meleeHitbox.boxColliderDefaultOffsetY = 0f;
											this.animClass = "Claw";
										}
										else
										{
											this.meleeContainerAnim.Play("Melee-PunchBig", -1, 0f);
											this.meleeHitbox.boxColliderDefaultSizeX = 0.16f;
											this.meleeHitbox.boxColliderDefaultSizeY = 0.16f;
											this.meleeHitbox.boxColliderDefaultOffsetX = 0f;
											this.meleeHitbox.boxColliderDefaultOffsetY = 0f;
											this.animClass = "Fist";
										}
									}
									else
									{
										this.agent.inventory.fist.hitSoundType = "Normal";
										this.meleeContainerAnim.Play("Melee-Punch", -1, 0f);
										this.meleeHitbox.boxColliderDefaultSizeX = 0.16f;
										this.meleeHitbox.boxColliderDefaultSizeY = 0.16f;
										this.meleeHitbox.boxColliderDefaultOffsetX = 0f;
										this.meleeHitbox.boxColliderDefaultOffsetY = 0f;
										this.animClass = "Fist";
									}
									if (this.agent.killerRobot)
									{
										this.agent.movement.KnockForward(this.agent.tr.rotation, num12, true);
									}
									else
									{
										this.agent.movement.KnockForward(this.agent.tr.rotation, num11, true);
									}
									this.canMove = false;
									if (this.agent.inventory.equippedSpecialAbility != null && this.agent.inventory.equippedSpecialAbility.specialMeleeTexture)
									{
										this.realArm1.enabled = false;
										flag4 = false;
									}
									if (flag4 && this.gc.loadComplete)
									{
										if (global::UnityEngine.Random.Range(0, 2) == 0)
										{
											this.realArm1.enabled = false;
										}
										else
										{
											this.realArm2.enabled = false;
										}
									}
									if (!flag2)
									{
										this.gc.audioHandler.Play(this.agent, "SwingWeaponFist");
									}
									this.hitParticlesTr.localPosition = Vector3.zero;
									goto IL_20C1;
								}
							}
							else if (invItemName == "Sledgehammer")
							{
								this.SetWeaponCooldown(1f);
								this.meleeContainerAnim.speed = 4f;
								flag3 = true;
								this.meleeHitbox.boxColliderDefaultSizeX = 0.16f;
								this.meleeHitbox.boxColliderDefaultSizeY = 0.36f;
								this.meleeHitbox.boxColliderDefaultOffsetX = 0f;
								this.meleeHitbox.boxColliderDefaultOffsetY = -0.03f;
								this.agent.movement.KnockForward(this.agent.tr.rotation, num12, true);
								this.canMove = false;
								this.realArm1.enabled = false;
								this.realArm2.enabled = false;
								this.twoHandSwing = true;
								if (!flag2)
								{
									this.gc.audioHandler.Play(this.agent, "SwingWeaponLarge");
								}
								this.animClass = "Swing";
								goto IL_20C1;
							}
						}
						else if (num13 <= 1132362106U)
						{
							if (num13 != 1011320423U)
							{
								if (num13 == 1132362106U)
								{
									if (invItemName == "Knife")
									{
										this.SetWeaponCooldown(1f);
										this.meleeContainerAnim.speed = 5f;
										this.meleeContainerAnim.Play("Melee-Knife", -1, 0f);
										this.meleeHitbox.boxColliderDefaultSizeX = 0.16f;
										this.meleeHitbox.boxColliderDefaultSizeY = 0.36f;
										this.meleeHitbox.boxColliderDefaultOffsetX = 0f;
										this.meleeHitbox.boxColliderDefaultOffsetY = -0.02f;
										this.agent.movement.KnockForward(this.agent.tr.rotation, num11, true);
										this.canMove = false;
										this.realArm1.enabled = false;
										if (!flag2)
										{
											this.gc.audioHandler.Play(this.agent, "SwingWeaponSmall");
										}
										this.hitParticlesTr.localPosition = new Vector3(0.3f, 0f, 0f);
										this.animClass = "Stab";
										goto IL_20C1;
									}
								}
							}
							else if (invItemName == "Crowbar")
							{
								this.SetWeaponCooldown(1f);
								this.meleeContainerAnim.speed = 4f;
								flag3 = true;
								this.meleeHitbox.boxColliderDefaultSizeX = 0.16f;
								this.meleeHitbox.boxColliderDefaultSizeY = 0.36f;
								this.meleeHitbox.boxColliderDefaultOffsetX = 0f;
								this.meleeHitbox.boxColliderDefaultOffsetY = -0.03f;
								this.agent.movement.KnockForward(this.agent.tr.rotation, num12, true);
								this.canMove = false;
								this.realArm1.enabled = false;
								this.realArm2.enabled = false;
								this.twoHandSwing = true;
								if (!flag2)
								{
									this.gc.audioHandler.Play(this.agent, "SwingWeaponLarge");
								}
								this.animClass = "Swing";
								goto IL_20C1;
							}
						}
						else if (num13 != 1382629684U)
						{
							if (num13 != 1859950373U)
							{
								if (num13 == 1933255657U)
								{
									if (invItemName == "Handcuffs")
									{
										this.SetWeaponCooldown(1f);
										this.meleeContainerAnim.speed = 5f;
										this.meleeContainerAnim.Play("Melee-Punch", -1, 0f);
										this.meleeHitbox.boxColliderDefaultSizeX = 0.16f;
										this.meleeHitbox.boxColliderDefaultSizeY = 0.16f;
										this.meleeHitbox.boxColliderDefaultOffsetX = 0f;
										this.meleeHitbox.boxColliderDefaultOffsetY = 0f;
										this.agent.movement.KnockForward(this.agent.tr.rotation, num11, true);
										this.canMove = false;
										this.realArm2.enabled = false;
										if (!flag2)
										{
											this.gc.audioHandler.Play(this.agent, "SwingWeaponSmall");
										}
										this.hitParticlesTr.localPosition = Vector3.zero;
										goto IL_20C1;
									}
								}
							}
							else if (invItemName == "Blowtorch")
							{
								this.SetWeaponCooldown(1f);
								this.meleeContainerAnim.speed = 4f;
								this.meleeContainerAnim.Play("Melee-SwingShort", -1, 0f);
								this.meleeHitbox.boxColliderDefaultSizeX = 0.16f;
								this.meleeHitbox.boxColliderDefaultSizeY = 0.24f;
								this.meleeHitbox.boxColliderDefaultOffsetX = 0f;
								this.meleeHitbox.boxColliderDefaultOffsetY = 0f;
								this.realArm1.enabled = false;
								this.realArm2.enabled = false;
								this.twoHandSwing = true;
								goto IL_20C1;
							}
						}
						else if (invItemName == "Jackhammer")
						{
							goto IL_20C1;
						}
					}
					else if (num13 <= 2805208460U)
					{
						if (num13 <= 2472490016U)
						{
							if (num13 != 2037134567U)
							{
								if (num13 == 2472490016U)
								{
									if (invItemName == "KnockerMelee")
									{
										goto IL_20C1;
									}
								}
							}
							else if (invItemName == "PoliceBaton")
							{
								this.SetWeaponCooldown(1f);
								this.meleeContainerAnim.speed = 5f;
								flag3 = true;
								this.meleeHitbox.boxColliderDefaultSizeX = 0.16f;
								this.meleeHitbox.boxColliderDefaultSizeY = 0.36f;
								this.meleeHitbox.boxColliderDefaultOffsetX = 0f;
								this.meleeHitbox.boxColliderDefaultOffsetY = -0.03f;
								this.agent.movement.KnockForward(this.agent.tr.rotation, num12, true);
								this.canMove = false;
								this.realArm1.enabled = false;
								if (!flag2)
								{
									this.gc.audioHandler.Play(this.agent, "SwingWeaponLarge");
								}
								this.animClass = "Swing";
								goto IL_20C1;
							}
						}
						else if (num13 != 2587637399U)
						{
							if (num13 != 2665595067U)
							{
								if (num13 == 2805208460U)
								{
									if (invItemName == "PlasmaSword")
									{
										this.SetWeaponCooldown(1f);
										this.meleeContainerAnim.speed = 4f;
										flag3 = true;
										this.meleeHitbox.boxColliderDefaultSizeX = 0.16f;
										this.meleeHitbox.boxColliderDefaultSizeY = 0.36f;
										this.meleeHitbox.boxColliderDefaultOffsetX = 0f;
										this.meleeHitbox.boxColliderDefaultOffsetY = -0.03f;
										this.agent.movement.KnockForward(this.agent.tr.rotation, num12, true);
										this.canMove = false;
										this.realArm1.enabled = false;
										this.realArm2.enabled = false;
										this.twoHandSwing = true;
										if (!flag2)
										{
											this.gc.audioHandler.Play(this.agent, "SwingWeaponLarge");
										}
										this.animClass = "Swing";
										goto IL_20C1;
									}
								}
							}
							else if (invItemName == "Axe")
							{
								this.SetWeaponCooldown(1f);
								this.meleeContainerAnim.speed = 4f;
								flag3 = true;
								this.meleeHitbox.boxColliderDefaultSizeX = 0.16f;
								this.meleeHitbox.boxColliderDefaultSizeY = 0.36f;
								this.meleeHitbox.boxColliderDefaultOffsetX = 0f;
								this.meleeHitbox.boxColliderDefaultOffsetY = -0.03f;
								this.agent.movement.KnockForward(this.agent.tr.rotation, num12, true);
								this.canMove = false;
								this.realArm1.enabled = false;
								this.realArm2.enabled = false;
								this.twoHandSwing = true;
								if (!flag2)
								{
									this.gc.audioHandler.Play(this.agent, "SwingWeaponLarge");
								}
								this.animClass = "Swing";
								goto IL_20C1;
							}
						}
						else if (invItemName == "Chainsaw")
						{
							this.SetWeaponCooldown(1f);
							this.meleeContainerAnim.speed = 4f;
							flag3 = true;
							this.meleeHitbox.boxColliderDefaultSizeX = 0.16f;
							this.meleeHitbox.boxColliderDefaultSizeY = 0.36f;
							this.meleeHitbox.boxColliderDefaultOffsetX = 0f;
							this.meleeHitbox.boxColliderDefaultOffsetY = -0.03f;
							this.realArm1.enabled = false;
							this.realArm2.enabled = false;
							this.twoHandSwing = true;
							this.gc.audioHandler.Play(this.agent, "ChainsawSwing");
							this.hitParticlesTr.localPosition = new Vector3(0f, 0.3f, 0f);
							this.animClass = "Swing";
							goto IL_20C1;
						}
					}
					else if (num13 <= 3329130761U)
					{
						if (num13 != 3076743958U)
						{
							if (num13 != 3175587640U)
							{
								if (num13 == 3329130761U)
								{
									if (invItemName == "StealingGlove")
									{
										this.SetWeaponCooldown(1f);
										this.meleeContainerAnim.speed = 5f;
										this.meleeContainerAnim.Play("Melee-Punch", -1, 0f);
										this.meleeHitbox.boxColliderDefaultSizeX = 0.16f;
										this.meleeHitbox.boxColliderDefaultSizeY = 0.16f;
										this.meleeHitbox.boxColliderDefaultOffsetX = 0f;
										this.meleeHitbox.boxColliderDefaultOffsetY = 0f;
										this.agent.movement.KnockForward(this.agent.tr.rotation, num9, true);
										this.canMove = false;
										this.realArm2.enabled = false;
										if (!flag2)
										{
											this.gc.audioHandler.Play(this.agent, "SwingWeaponSmall");
										}
										this.hitParticlesTr.localPosition = Vector3.zero;
										this.animClass = "Fist";
										goto IL_20C1;
									}
								}
							}
							else if (invItemName == "FlamingSword")
							{
								this.SetWeaponCooldown(1f);
								this.meleeContainerAnim.speed = 4f;
								flag3 = true;
								this.meleeHitbox.boxColliderDefaultSizeX = 0.16f;
								this.meleeHitbox.boxColliderDefaultSizeY = 0.36f;
								this.meleeHitbox.boxColliderDefaultOffsetX = 0f;
								this.meleeHitbox.boxColliderDefaultOffsetY = -0.03f;
								this.agent.movement.KnockForward(this.agent.tr.rotation, num12, true);
								this.canMove = false;
								this.realArm1.enabled = false;
								this.realArm2.enabled = false;
								this.twoHandSwing = true;
								if (!flag2)
								{
									this.gc.audioHandler.Play(this.agent, "SwingWeaponLarge");
								}
								this.animClass = "Swing";
								goto IL_20C1;
							}
						}
						else if (invItemName == "Shovel")
						{
							this.SetWeaponCooldown(1f);
							this.meleeContainerAnim.speed = 4f;
							flag3 = true;
							this.meleeHitbox.boxColliderDefaultSizeX = 0.16f;
							this.meleeHitbox.boxColliderDefaultSizeY = 0.36f;
							this.meleeHitbox.boxColliderDefaultOffsetX = 0f;
							this.meleeHitbox.boxColliderDefaultOffsetY = -0.03f;
							this.agent.movement.KnockForward(this.agent.tr.rotation, num12, true);
							this.canMove = false;
							this.realArm1.enabled = false;
							this.realArm2.enabled = false;
							this.twoHandSwing = true;
							if (!flag2)
							{
								this.gc.audioHandler.Play(this.agent, "SwingWeaponLarge");
							}
							this.animClass = "Swing";
							goto IL_20C1;
						}
					}
					else if (num13 != 3440297014U)
					{
						if (num13 != 3777641808U)
						{
							if (num13 == 3899362068U)
							{
								if (invItemName == "Wrench")
								{
									this.SetWeaponCooldown(1f);
									this.meleeContainerAnim.speed = 5f;
									flag3 = true;
									this.meleeHitbox.boxColliderDefaultSizeX = 0.16f;
									this.meleeHitbox.boxColliderDefaultSizeY = 0.32f;
									this.meleeHitbox.boxColliderDefaultOffsetX = 0f;
									this.meleeHitbox.boxColliderDefaultOffsetY = -0.04f;
									this.agent.movement.KnockForward(this.agent.tr.rotation, num12, true);
									this.canMove = false;
									this.realArm1.enabled = false;
									if (!flag2)
									{
										this.gc.audioHandler.Play(this.agent, "SwingWeaponLarge");
									}
									this.animClass = "Swing";
									goto IL_20C1;
								}
							}
						}
						else if (invItemName == "BaseballBat")
						{
							this.SetWeaponCooldown(1f);
							this.meleeContainerAnim.speed = 4f;
							flag3 = true;
							this.meleeHitbox.boxColliderDefaultSizeX = 0.16f;
							this.meleeHitbox.boxColliderDefaultSizeY = 0.36f;
							this.meleeHitbox.boxColliderDefaultOffsetX = 0f;
							this.meleeHitbox.boxColliderDefaultOffsetY = -0.03f;
							this.agent.movement.KnockForward(this.agent.tr.rotation, num12, true);
							this.canMove = false;
							this.realArm1.enabled = false;
							this.realArm2.enabled = false;
							this.twoHandSwing = true;
							if (!flag2)
							{
								this.gc.audioHandler.Play(this.agent, "SwingWeaponLarge");
							}
							this.animClass = "Swing";
							goto IL_20C1;
						}
					}
					else if (invItemName == "Sword")
					{
						this.SetWeaponCooldown(1f);
						this.meleeContainerAnim.speed = 4f;
						flag3 = true;
						this.meleeHitbox.boxColliderDefaultSizeX = 0.16f;
						this.meleeHitbox.boxColliderDefaultSizeY = 0.36f;
						this.meleeHitbox.boxColliderDefaultOffsetX = 0f;
						this.meleeHitbox.boxColliderDefaultOffsetY = -0.03f;
						this.agent.movement.KnockForward(this.agent.tr.rotation, num12, true);
						this.canMove = false;
						this.realArm1.enabled = false;
						this.realArm2.enabled = false;
						this.twoHandSwing = true;
						if (!flag2)
						{
							this.gc.audioHandler.Play(this.agent, "SwingWeaponLarge");
						}
						this.animClass = "Swing";
						goto IL_20C1;
					}
				}
				this.SetWeaponCooldown(1f);
				this.meleeContainerAnim.speed = 5f;
				this.meleeContainerAnim.Play("Melee-Punch", -1, 0f);
				this.meleeHitbox.boxColliderDefaultSizeX = 0.16f;
				this.meleeHitbox.boxColliderDefaultSizeY = 0.16f;
				this.meleeHitbox.boxColliderDefaultOffsetX = 0f;
				this.meleeHitbox.boxColliderDefaultOffsetY = 0f;
				this.agent.movement.KnockForward(this.agent.tr.rotation, num11, true);
				this.canMove = false;
				this.realArm1.enabled = false;
				if (!flag2)
				{
					this.gc.audioHandler.Play(this.agent, "SwingWeaponFist");
				}
				this.hitParticlesTr.localPosition = Vector3.zero;
				this.animClass = "Fist";
				IL_20C1:
				if (flag2)
				{
					this.animClass += "Lunge";
				}
			}
			catch
			{
				string text5 = "Attack Error 9 ";
				Agent agent9 = this.agent;
				Debug.LogError(text5 + ((agent9 != null) ? agent9.ToString() : null) + " - " + invItem.invItemName);
			}
			if (flag3)
			{
				if (this.mustDoBackstab)
				{
					this.meleeContainerAnim.Play("Melee-Knife", -1, 0f);
					this.hitParticlesTr.localPosition = new Vector3(0.3f, 0f, 0f);
				}
				else
				{
					this.meleeContainerAnim.Play("Melee-SwingShort", -1, 0f);
					this.particles = this.gc.spawnerMain.SpawnParticleEffect("MeleeTrail", this.meleeHitbox.tr.position, 0f);
					this.particles.transform.SetParent(this.meleeHitbox.tr);
					this.particles.transform.localPosition = new Vector3(-0.12f, 0.12f, 0f);
					this.hitParticlesTr.localPosition = new Vector3(0f, 0.3f, 0f);
				}
			}
			if (this.agent.statusEffects.hasTrait("MeleeMobility") || this.agent.statusEffects.hasTrait("MeleeMobility2"))
			{
				this.canMove = true;
			}
			if (this.particles != null)
			{
				float x = this.agent.sprTr.localScale.x;
				this.particles.transform.localScale = new Vector3(x, x, x);
			}
			this.nonLethal = invItem.nonLethal;
			if (flag2)
			{
				this.meleeContainerAnim.speed *= 0.8f;
			}
			else if (this.agent.statusEffects.hasTrait("FastMelee2"))
			{
				this.meleeContainerAnim.speed *= 1.5f;
			}
			else if (this.agent.statusEffects.hasTrait("FastMelee"))
			{
				this.meleeContainerAnim.speed *= 1.25f;
			}
			if (this.agent.isPlayer > 0 && this.agent.localPlayer && invItem.invItemName != "Fist")
			{
				this.gc.stats.AddToStat(this.agent, "MeleeUsed", true);
			}
		}
	}

	public void ShowMelee(bool specialAbility)
	{
		this.meleeHitbox.objectList.Clear();
		bool flag = false;
		InvItem invItem;
		if (specialAbility)
		{
			invItem = this.agent.inventory.equippedSpecialAbility;
			if (this.agent.inventory.equippedSpecialAbility.weaponCode == weaponType.WeaponProjectile)
			{
				flag = true;
			}
		}
		else
		{
			invItem = this.agent.inventory.equippedWeapon;
		}
		this.refreshWeapon = true;
		this.attackAnimPlaying = true;
		this.meshRendererMelee.enabled = true;
		this.meshRendererArm1.enabled = true;
		this.meshRendererArm2.enabled = true;
		this.meleeContainerAnim.enabled = true;
		if (!specialAbility)
		{
			this.agent.agentHitboxScript.heldItem.GetComponent<Renderer>().enabled = false;
		}
		if (invItem.weaponCode != weaponType.WeaponMelee && !flag && !this.throwing)
		{
			this.meleeSprite.SetSprite(this.meleeSprite.GetSpriteIdByName("Clear"));
			this.meleeSprite.transform.localScale = new Vector3(1f, 1f, 1f);
		}
		else if (invItem.specialMeleeTexture)
		{
			this.meleeSprite.SetSprite(this.meleeSprite.GetSpriteIdByName(invItem.invItemName + "Melee"));
			this.meshRendererArm1.enabled = false;
			this.meshRendererArm2.enabled = false;
			this.meleeSprite.transform.localScale = new Vector3(1.5f, 1.5f, 1f);
		}
		else if (invItem.invItemName != "Fist" && !this.throwing && (!this.specialLunge || (!(invItem.itemType == "WeaponThrown") && !(invItem.itemType == "WeaponProjectile"))))
		{
			this.meleeSprite.SetSprite(this.meleeSprite.GetSpriteIdByName(invItem.invItemName));
			this.meleeSprite.transform.localScale = new Vector3(1f, 1f, 1f);
		}
		else
		{
			this.meshRendererMelee.enabled = false;
			this.meshRendererMeleeH.enabled = false;
			this.meleeSprite.transform.localScale = new Vector3(1f, 1f, 1f);
		}
		this.visibleTime = 100f;
		this.visibleMelee = invItem;
		if (this.disableFailSafeCoroutine != null)
		{
			base.StopCoroutine(this.disableFailSafeCoroutine);
			this.disableFailSafeCoroutine = null;
		}
		this.failSafeCount++;
		this.disableFailSafeCoroutine = base.StartCoroutine(this.DisableFailsafe());
	}

	public void HideMelee()
	{
		this.meshRendererMelee.enabled = false;
		this.meshRendererMeleeH.enabled = false;
		this.meshRendererArm1.enabled = false;
		this.meshRendererArm2.enabled = false;
		if (this.agent.inventory.equippedWeapon != null && this.agent.inventory.equippedWeapon.itemType == "WeaponProjectile")
		{
			bool flag = this.throwing;
		}
		this.realArm1.enabled = true;
		bool flag2 = false;
		InvItem equippedSpecialAbility = this.agent.inventory.equippedSpecialAbility;
		if (!flag2)
		{
			this.realArm2.enabled = true;
		}
		else
		{
			this.realArm2.enabled = false;
		}
		this.twoHandSwing = false;
		this.visibleTime = 0f;
		this.visibleMelee = null;
		this.throwing = false;
		this.mustDoBackstab = false;
		this.canDamage = false;
		this.meleeContainerAnim.enabled = false;
		if (!this.agent.bouncy && !this.agent.arenaFighting)
		{
			this.agent.rb.collisionDetectionMode = CollisionDetectionMode2D.None;
		}
	}

	private IEnumerator DisableFailsafe()
	{
		int myFailSafeCount = this.failSafeCount;
		yield return new WaitForSeconds(1f);
		if (myFailSafeCount == this.failSafeCount && (this.canDamage || !this.canMove || this.meleeColliders.go.activeSelf || this.meshRendererMelee.enabled))
		{
			string[] array = new string[8];
			array[0] = "Melee Failsafe Trigger Error: ";
			int num = 1;
			Agent agent = this.agent;
			array[num] = ((agent != null) ? agent.ToString() : null);
			array[2] = " - ";
			array[3] = this.canDamage.ToString();
			array[4] = " - ";
			array[5] = this.canMove.ToString();
			array[6] = " - ";
			array[7] = this.meshRendererMelee.enabled.ToString();
			Debug.LogError(string.Concat(array));
			this.meleeHitbox.SetDisabled();
		}
		yield break;
	}

	public bool CheckAttack(bool specialAbility)
	{
		bool flag = true;
		InvItem invItem;
		if (specialAbility)
		{
			invItem = this.agent.inventory.equippedSpecialAbility;
		}
		else
		{
			invItem = this.agent.inventory.equippedWeapon;
		}
		if (this.agent.isPlayer > 0 && !this.agent.outOfControl && this.agent.localPlayer)
		{
			if (((this.mainGUI.overInterface || this.worldSpaceGUI.overInterface) && !this.specialLunge && this.agent.controllerType == "Keyboard") || this.mainGUI.showingTarget || this.worldSpaceGUI.openedObjectButtons || this.worldSpaceGUI.preventClicks || this.mainGUI.showingInterface || this.mainGUI.preventClicks || this.mainGUI.invInterface.thrownItem != null || this.mainGUI.invInterface.draggedInvItem != null || this.agent.isOperating || !(this.gc.levelType != "HomeBase"))
			{
				flag = false;
			}
		}
		else if (this.agent.oma.mindControlled && this.agent.mindControlAgent.localPlayer)
		{
			Agent mindControlAgent = this.agent.mindControlAgent;
			if (((mindControlAgent.mainGUI.overInterface || mindControlAgent.worldSpaceGUI.overInterface) && !this.specialLunge && mindControlAgent.controllerType == "Keyboard") || mindControlAgent.mainGUI.showingTarget || mindControlAgent.worldSpaceGUI.openedObjectButtons || mindControlAgent.worldSpaceGUI.preventClicks || mindControlAgent.mainGUI.showingInterface || mindControlAgent.mainGUI.preventClicks || mindControlAgent.mainGUI.invInterface.thrownItem != null || mindControlAgent.mainGUI.invInterface.draggedInvItem != null || mindControlAgent.isOperating || !(this.gc.levelType != "HomeBase"))
			{
				flag = false;
			}
		}
		if (flag && invItem != null && !this.agent.dead && this.agent.weaponCooldown <= 0f && this.agent.melee.canAttackAgain && (!this.gc.mainGUI.menuGUI.onMenu || this.gc.multiplayerMode) && !((Time.timeScale == 0f) & (this.gc.freezeFrame == -1f)) && (this.agent.isPlayer <= 0 || !this.agent.mainGUI.showingTarget) && (invItem.itemType == "WeaponMelee" || this.specialLunge))
		{
			if (this.attackAnimPlaying)
			{
				this.didAttackAgain = true;
				this.didAttackAgainSpecial = specialAbility;
			}
			else
			{
				this.agent.melee.Attack(specialAbility);
			}
		}
		if (this.gc.mainGUI.menuGUI.onMenu || ((Time.timeScale == 0f) & (this.gc.freezeFrame == -1f)) || (this.agent.isPlayer > 0 && this.agent.mainGUI.showingTarget) || this.agent.dead)
		{
			flag = false;
		}
		return flag;
	}

	public void MeleeLateUpdate()
	{
		if (this.agent.dead)
		{
			base.enabled = false;
			this.agent.agentHitboxScript.heldItemWBRenderer.enabled = false;
			return;
		}
		if ((this.agent.brain.active && (this.agent.inCombat || this.agent.inFleeCombat || this.agent.onCamera)) || !this.gc.loadCompleteReally)
		{
			bool flag = false;
			if (this.agent.inventory.equippedWeapon != this.agent.inventory.fist || this.refreshWeapon)
			{
				Vector3 eulerAngles = this.meleeContainerTr.eulerAngles;
				Vector3 position = this.meleeContainerTr.position;
				if (eulerAngles.z >= 22.5f && eulerAngles.z < 202.5f)
				{
					this.meleeContainerTr.position = new Vector3(position.x, position.y, this.agent.objectSprite.tr.position.z + 0.0001f);
				}
				else
				{
					this.meleeContainerTr.position = new Vector3(this.meleeContainerTr.position.x, this.meleeContainerTr.position.y, this.agent.objectSprite.tr.position.z - 0.0001f);
				}
				flag = true;
				if ((this.agent.inventory.equippedWeapon.weaponCode == weaponType.WeaponThrown && !this.attackAnimPlaying && !this.throwing) || (this.agent.inventory.equippedWeapon.weaponCode != weaponType.WeaponMelee && this.specialLunge))
				{
					if (!this.specialLunge)
					{
						this.realArm1.enabled = true;
					}
					else if (this.agent.inventory.equippedWeapon.weaponCode != weaponType.WeaponThrown)
					{
						this.realArm2.enabled = false;
					}
					if (this.specialLunge && this.agent.inventory.equippedWeapon.weaponCode != weaponType.WeaponThrown)
					{
						this.agent.agentHitboxScript.heldItem2Renderer.enabled = false;
					}
					else
					{
						this.agent.agentHitboxScript.heldItem2Renderer.enabled = true;
					}
					if (this.agent.inventory.equippedWeapon.invItemName == "TossItem")
					{
						this.agent.agentHitboxScript.heldItem2Renderer.sharedMaterial = this.gc.spawnerMain.objectRealsMaterial;
						this.agent.agentHitboxScript.heldItem2.scale = Vector3.one;
					}
					else
					{
						this.agent.agentHitboxScript.heldItem2Renderer.sharedMaterial = this.gc.spawnerMain.itemsMaterial;
						this.agent.agentHitboxScript.heldItem2.scale = this.heldItemScale;
					}
					try
					{
						if (this.agent.inventory.equippedWeapon.invItemName == "TossItem")
						{
							if (this.agent.inventory.equippedWeapon.spriteName != "" && this.agent.inventory.equippedWeapon.spriteName != null)
							{
								this.agent.agentHitboxScript.heldItem2.SetSprite(this.gc.spawnerMain.objectSprites, this.agent.inventory.equippedWeapon.spriteName);
							}
						}
						else
						{
							this.agent.agentHitboxScript.heldItem2.SetSprite(this.gc.spawnerMain.itemSprites, this.agent.inventory.equippedWeapon.spriteName);
						}
						goto IL_03F1;
					}
					catch
					{
						Debug.LogError("Couldn't SetSprite for " + this.agent.inventory.equippedWeapon.spriteName);
						goto IL_03F1;
					}
				}
				this.agent.agentHitboxScript.heldItem2Renderer.enabled = false;
				IL_03F1:
				if ((this.agent.inventory.equippedWeapon.weaponCode == weaponType.WeaponMelee && (!this.attackAnimPlaying || this.throwing)) || (this.agent.inventory.equippedWeapon.weaponCode == weaponType.WeaponProjectile && (this.agent.gun.visibleGun == null || this.agent.gun.usingSpecialGun)))
				{
					if (this.agent.inventory.equippedWeapon.invItemName != "Fist")
					{
						this.agent.agentHitboxScript.heldItemRenderer.enabled = true;
						if (this.agent.agentHitboxScript.wholeBodyMode == 1 && !this.agent.dead)
						{
							this.agent.agentHitboxScript.heldItemWBRenderer.enabled = true;
						}
						if (this.agent.inventory.equippedWeapon.specialMeleeTexture)
						{
							if (this.agent.inventory.equippedWeapon.invItemName != this.specialEquippedName)
							{
								this.specialEquippedName = this.agent.inventory.equippedWeapon.invItemName;
								this.realArm2Sprite.color = Color.white;
								this.realArm2Sprite.SetSprite(this.realArm2Sprite.GetSpriteIdByName(this.agent.inventory.equippedWeapon.invItemName + "Melee"));
								this.realArm2HSprite.SetSprite(this.realArm2HSprite.GetSpriteIdByName(this.agent.inventory.equippedWeapon.invItemName + "Melee"));
								if (this.agent.agentHitboxScript.wholeBodyMode == 1 && !this.agent.dead)
								{
									this.agent.agentHitboxScript.heldItemWB.SetSprite(this.meleeSprite.GetSpriteIdByName(this.agent.inventory.equippedWeapon.invItemName + "Melee"));
								}
							}
							this.realArm1.enabled = false;
						}
						else
						{
							if (this.agent.inventory.equippedWeapon.invItemName != this.specialEquippedName)
							{
								this.specialEquippedName = this.agent.inventory.equippedWeapon.invItemName;
								this.agent.agentHitboxScript.heldItem.SetSprite(this.meleeSprite.GetSpriteIdByName(this.agent.inventory.equippedWeapon.invItemName));
								if (this.agent.agentHitboxScript.wholeBodyMode == 1)
								{
									this.agent.agentHitboxScript.heldItemWB.SetSprite(this.meleeSprite.GetSpriteIdByName(this.agent.inventory.equippedWeapon.invItemName));
								}
							}
							this.realArm1.enabled = true;
						}
						Transform heldItemTR = this.agent.agentHitboxScript.heldItemTR;
						if (this.agent.inventory.equippedWeapon.weaponCode == weaponType.WeaponProjectile)
						{
							string invItemName = this.agent.inventory.equippedWeapon.invItemName;
							float num;
							float num2;
							if (invItemName != null)
							{
								if (invItemName == "Pistol")
								{
									num = 0.12f;
									num2 = 0.02f;
									goto IL_076B;
								}
								if (invItemName == "MachineGun")
								{
									num = 0.08f;
									num2 = 0.02f;
									goto IL_076B;
								}
							}
							num = 0.16f;
							num2 = 0.08f;
							IL_076B:
							if (this.agent.playerDir == "SW" || this.agent.playerDir == "W")
							{
								heldItemTR.localPosition = new Vector3(-num, -num2, this.arm1Tr.localPosition.z + 5E-05f);
								heldItemTR.localEulerAngles = new Vector3(0f, 0f, 65f);
								heldItemTR.localScale = new Vector3(-1f, 1f, 1f);
							}
							else
							{
								heldItemTR.localPosition = new Vector3(num, -num2, this.arm1Tr.localPosition.z + 5E-05f);
								heldItemTR.localEulerAngles = new Vector3(0f, 0f, 295f);
								heldItemTR.localScale = Vector3.one;
							}
						}
						else
						{
							heldItemTR.eulerAngles = new Vector3(0f, 0f, 0f);
							if (this.agent.inventory.equippedWeapon.specialMeleeTexture)
							{
								heldItemTR.localPosition = new Vector3(0f, 0f, this.arm1Tr.localPosition.z + 5E-05f);
								heldItemTR.localScale = new Vector3(1.5f, 1.5f, 1f);
							}
							else
							{
								Vector3 localPosition = this.arm1Tr.localPosition;
								heldItemTR.localPosition = new Vector3(0.12f, 0.08f, localPosition.z + 5E-05f);
								heldItemTR.localPosition = new Vector3(0f, 0.16f, localPosition.z + 5E-05f);
								heldItemTR.localScale = Vector3.one;
							}
						}
						Vector3 localScale = this.agent.agentSpriteTransform.localScale;
						if (localScale.x > 0.65f && localScale.x < 0.67f)
						{
							Vector3 localScale2 = heldItemTR.localScale;
							heldItemTR.localScale = new Vector3(localScale2.x * this.diminutiveScale.x, localScale2.y * this.diminutiveScale.y, 1f);
							if (this.agent.inventory.equippedWeapon.weaponCode != weaponType.WeaponProjectile)
							{
								Vector3 localPosition2 = heldItemTR.localPosition;
								heldItemTR.localPosition = new Vector3(localPosition2.x, localPosition2.y + 0.08f, localPosition2.z);
							}
						}
					}
					else
					{
						this.agent.agentHitboxScript.heldItemRenderer.enabled = false;
						this.realArm1.enabled = true;
					}
				}
				else
				{
					if (this.invItem != this.agent.inventory.equippedSpecialAbility && this.invItem != null)
					{
						this.agent.agentHitboxScript.heldItemRenderer.enabled = false;
					}
					if (this.agent.inventory.equippedWeapon != null && this.agent.inventory.equippedWeapon.weaponCode == weaponType.WeaponProjectile)
					{
						this.agent.agentHitboxScript.heldItemRenderer.enabled = false;
					}
				}
			}
			if (this.agent.inventory.equippedWeapon.weaponCode == weaponType.WeaponThrown)
			{
				Transform heldItem2TR = this.agent.agentHitboxScript.heldItem2TR;
				Vector3 localPosition3 = this.arm2Tr.localPosition;
				heldItem2TR.localPosition = new Vector3(0.12f, 0.08f, localPosition3.z + 5E-05f);
				if (this.agent.inventory.equippedWeapon.invItemName == "TossItem")
				{
					heldItem2TR.localPosition = new Vector3(0f, 0.32f, localPosition3.z + 5E-05f);
				}
				else
				{
					heldItem2TR.localPosition = new Vector3(0f, 0.16f, localPosition3.z + 5E-05f);
				}
				heldItem2TR.localScale = Vector3.one;
				Vector3 localScale3 = this.agent.agentSpriteTransform.localScale;
				if (localScale3.x > 0.65f && localScale3.x < 0.67f)
				{
					heldItem2TR.localScale = new Vector3(this.diminutiveScale.x, this.diminutiveScale.y, 1f);
				}
				this.agent.agentHitboxScript.heldItemRenderer.enabled = false;
			}
			if (this.agent.inventory.equippedSpecialAbility != null)
			{
				if (!flag)
				{
					Vector3 eulerAngles2 = this.meleeContainerTr.eulerAngles;
					Vector3 position2 = this.meleeContainerTr.position;
					if (eulerAngles2.z >= 22.5f && eulerAngles2.z < 202.5f)
					{
						this.meleeContainerTr.position = new Vector3(position2.x, position2.y, this.agent.objectSprite.tr.position.z + 0.0001f);
					}
					else
					{
						this.meleeContainerTr.position = new Vector3(this.meleeContainerTr.position.x, this.meleeContainerTr.position.y, this.agent.objectSprite.tr.position.z - 0.0001f);
					}
				}
				if (this.agent.inventory.equippedSpecialAbility.specialMeleeTexture)
				{
					if ((this.agent.inventory.equippedSpecialAbility.weaponCode == weaponType.WeaponMelee || this.agent.inventory.equippedSpecialAbility.weaponCode == weaponType.WeaponProjectile) && (!this.attackAnimPlaying || (this.invItem != this.agent.inventory.equippedSpecialAbility && !this.twoHandSwing) || this.throwing) && (this.agent.inventory.equippedWeapon.weaponCode != weaponType.WeaponProjectile || this.agent.gun.visibleGun == null) && !this.agent.gun.usingSpecialGun)
					{
						if (this.agent.inventory.equippedSpecialAbility.specialMeleeTexture)
						{
							if (this.agent.inventory.equippedWeapon.invItemName != this.equippedItemName)
							{
								this.equippedItemName = this.agent.inventory.equippedWeapon.invItemName;
								this.specialAbilityName = this.agent.inventory.equippedSpecialAbility.invItemName;
								if (this.agent.inventory.equippedWeapon.weaponCode != weaponType.WeaponThrown)
								{
									this.realArm2Sprite.SetSprite(this.realArm2Sprite.GetSpriteIdByName(this.agent.inventory.equippedSpecialAbility.invItemName + "Melee"));
									this.realArm2HSprite.SetSprite(this.realArm2HSprite.GetSpriteIdByName(this.agent.inventory.equippedSpecialAbility.invItemName + "Melee"));
								}
								else
								{
									this.realArm2Sprite.SetSprite(this.realArm2Sprite.GetSpriteIdByName(this.agent.inventory.equippedSpecialAbility.invItemName + "Melee2"));
									this.realArm2HSprite.SetSprite(this.realArm2HSprite.GetSpriteIdByName(this.agent.inventory.equippedSpecialAbility.invItemName + "Melee2"));
								}
							}
							this.realArm2.enabled = true;
						}
						else
						{
							if (this.agent.inventory.equippedWeapon.invItemName != this.equippedItemName)
							{
								this.equippedItemName = this.agent.inventory.equippedWeapon.invItemName;
								this.specialAbilityName = this.agent.inventory.equippedSpecialAbility.invItemName;
								this.realArm2Sprite.SetSprite(this.meleeSprite.GetSpriteIdByName(this.agent.inventory.equippedSpecialAbility.invItemName));
								this.realArm2HSprite.SetSprite(this.meleeSprite.GetSpriteIdByName(this.agent.inventory.equippedSpecialAbility.invItemName));
							}
							this.realArm2.enabled = true;
						}
						if (this.agent.inventory.equippedWeapon.weaponCode != weaponType.WeaponThrown)
						{
							Transform heldItem2TR2 = this.agent.agentHitboxScript.heldItem2TR;
							heldItem2TR2.eulerAngles = Vector3.zero;
							if (this.agent.inventory.equippedSpecialAbility.specialMeleeTexture)
							{
								heldItem2TR2.localPosition = new Vector3(0f, 0f, this.arm2Tr.localPosition.z + 5E-05f);
								heldItem2TR2.localScale = new Vector3(1.5f, 1.5f, 1f);
							}
							else
							{
								Vector3 localPosition4 = this.arm2Tr.localPosition;
								heldItem2TR2.localPosition = new Vector3(0.12f, 0.08f, localPosition4.z + 5E-05f);
								heldItem2TR2.localPosition = new Vector3(0f, 0.16f, localPosition4.z + 5E-05f);
								heldItem2TR2.localScale = new Vector3(1f, 1f, 1f);
							}
						}
					}
					else
					{
						this.agent.agentHitboxScript.heldItem2Renderer.enabled = false;
						this.realArm2.enabled = false;
					}
				}
				if (this.agent.gun.gunAnim.enabled)
				{
					this.agent.agentHitboxScript.heldItem2Renderer.enabled = false;
				}
				else if (this.agent.inventory.equippedSpecialAbility.specialMeleeTexture)
				{
					bool flag2 = this.throwing;
				}
			}
			this.refreshWeapon = false;
		}
	}
}
