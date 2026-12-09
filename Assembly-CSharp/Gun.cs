using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gun : MonoBehaviour
{
	public Bullet bulletPrefab;

	private GameController gc;

	public Agent agent;

	public Transform tr;

	public GameObject go;

	public Movement movement;

	public MeshRenderer meshRenderer;

	public MeshRenderer meshRendererArm1;

	public MeshRenderer meshRendererArm2;

	public tk2dSprite gunSprite;

	public tk2dSprite arm1Sprite;

	public tk2dSprite arm2Sprite;

	public Renderer gunSpriteRenderer;

	public Renderer arm1SpriteRenderer;

	public Renderer arm2SpriteRenderer;

	public Material gunOff;

	public Material arm1Off;

	public Material arm2Off;

	public Material gunLightUp;

	public Material arm1LightUp;

	public Material arm2LightUp;

	public Transform arm1Tr;

	public Transform arm2Tr;

	public MainGUI mainGUI;

	public WorldSpaceGUI worldSpaceGUI;

	public Animator gunAnim;

	public Animator gunContainerAnim;

	public Transform gunContainerTr;

	public Transform gunContainer2Tr;

	public Movement gunContainerMovement;

	public GameObject thrownItemTarget;

	public Transform thrownItemTargetTr;

	public Movement thrownItemTargetMovement;

	public float visibleTime;

	public InvItem visibleGun;

	public string mostRecentGunUsed;

	public bool justSwitchedWeapon;

	public bool holdingAttack;

	public bool holdingAttackSpecial;

	public float timeSinceLastExtendedFire;

	public float fleeingAndCanFire;

	public float timeSinceLastBulletSpawn;

	public List<int> bulletNetIDList = new List<int>();

	public bool stopHoldAttack;

	public Vector3 holdAttackAimPoint;

	public int clientNPCAngle;

	public bool dontAttackOneFrame;

	public bool firstShotCompleted;

	public bool pressedFire;

	public bool heldFire;

	public bool usingSpecialGun;

	public bool didSetArm2SpriteSpecial;

	public bool noRotate;

	public bool shootAnimPlaying;

	public void RevertAllVars()
	{
		this.visibleTime = 0f;
		this.visibleGun = null;
		this.mostRecentGunUsed = "";
		this.justSwitchedWeapon = false;
		this.holdingAttack = false;
		this.holdingAttackSpecial = false;
		this.timeSinceLastExtendedFire = 0f;
		this.timeSinceLastBulletSpawn = 0f;
		this.fleeingAndCanFire = 0f;
		this.bulletNetIDList.Clear();
		this.stopHoldAttack = false;
		this.holdAttackAimPoint = Vector3.zero;
		this.clientNPCAngle = 0;
		this.dontAttackOneFrame = false;
		this.firstShotCompleted = false;
		this.pressedFire = false;
		this.heldFire = false;
		this.shootAnimPlaying = false;
		this.usingSpecialGun = false;
		this.didSetArm2SpriteSpecial = false;
		this.noRotate = true;
		this.HideGun();
		this.noRotate = false;
	}

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.agent = base.transform.parent.transform.parent.transform.parent.transform.parent.transform.parent.GetComponent<Agent>();
		this.mainGUI = this.agent.mainGUI;
		this.worldSpaceGUI = this.agent.worldSpaceGUI;
		this.tr = base.transform;
		this.go = base.gameObject;
		this.movement = base.GetComponent<Movement>();
		this.gunAnim = base.GetComponent<Animator>();
		this.meshRenderer = this.tr.GetChild(0).GetComponent<MeshRenderer>();
		this.meshRendererArm1 = this.tr.GetChild(1).GetComponent<MeshRenderer>();
		this.meshRendererArm2 = this.tr.GetChild(2).GetComponent<MeshRenderer>();
		this.gunSprite = this.tr.GetChild(0).GetComponent<tk2dSprite>();
		this.arm1Sprite = this.tr.GetChild(1).GetComponent<tk2dSprite>();
		this.arm2Sprite = this.tr.GetChild(2).GetComponent<tk2dSprite>();
		this.gunSpriteRenderer = this.gunSprite.GetComponent<Renderer>();
		this.arm1SpriteRenderer = this.arm1Sprite.GetComponent<Renderer>();
		this.arm2SpriteRenderer = this.arm2Sprite.GetComponent<Renderer>();
		this.arm1Tr = this.arm1Sprite.transform;
		this.arm2Tr = this.arm2Sprite.transform;
		this.gunContainerAnim = this.tr.parent.transform.parent.GetComponent<Animator>();
		this.gunContainerTr = this.tr.parent.transform.parent.transform;
		this.gunContainer2Tr = this.tr.parent.transform;
		this.gunContainerMovement = this.tr.parent.transform.parent.GetComponent<Movement>();
	}

	private void Start()
	{
		this.mainGUI = this.agent.mainGUI;
		this.worldSpaceGUI = this.agent.worldSpaceGUI;
		this.arm1Sprite.color = this.agent.agentHitboxScript.skinColor;
		this.arm2Sprite.color = this.agent.agentHitboxScript.skinColor;
		this.arm2Sprite.SetSprite("Arm");
		this.noRotate = true;
		this.HideGun();
		this.noRotate = false;
		if (!this.gc.spawnerMain.setGunMaterials)
		{
			this.gc.spawnerMain.setGunMaterials = true;
			this.gc.spawnerMain.gunArm1Off = this.gc.spawnerMain.agentsMaterial;
			this.gc.spawnerMain.gunArm2Off = this.gc.spawnerMain.agentsMaterial;
			this.gc.spawnerMain.gunOff = this.gc.spawnerMain.itemsMaterial;
			this.gc.spawnerMain.gunArm1Off.shader = this.agent.defaultShader;
			this.gc.spawnerMain.gunArm2Off.shader = this.agent.defaultShader;
			this.gc.spawnerMain.gunOff.shader = this.agent.defaultShader;
			this.gc.spawnerMain.gunArm1LightUp = global::UnityEngine.Object.Instantiate<Material>(this.gc.spawnerMain.gunArm1Off);
			this.gc.spawnerMain.gunArm1LightUp.shader = this.gc.lightUpShader;
			this.gc.spawnerMain.gunArm2LightUp = global::UnityEngine.Object.Instantiate<Material>(this.gc.spawnerMain.gunArm2Off);
			this.gc.spawnerMain.gunArm2LightUp.shader = this.gc.lightUpShader;
			this.gc.spawnerMain.gunLightUp = global::UnityEngine.Object.Instantiate<Material>(this.gc.spawnerMain.gunOff);
			this.gc.spawnerMain.gunLightUp.shader = this.gc.lightUpShader;
		}
		this.arm1Off = this.gc.spawnerMain.gunArm1Off;
		this.arm2Off = this.gc.spawnerMain.gunArm2Off;
		this.gunOff = this.gc.spawnerMain.gunOff;
		this.arm1LightUp = this.gc.spawnerMain.gunArm1LightUp;
		this.arm2LightUp = this.gc.spawnerMain.gunArm2LightUp;
		this.gunLightUp = this.gc.spawnerMain.gunLightUp;
		if (this.agent.controllerTypeSpecific == "Keyboard")
		{
			this.thrownItemTarget = this.agent.worldSpaceGUI.transform.Find("Scaler").transform.Find("ThrownItemTarget").gameObject;
			this.thrownItemTargetTr = this.thrownItemTarget.transform;
			this.thrownItemTargetMovement = this.thrownItemTarget.GetComponent<Movement>();
		}
	}

	private Bullet spawnBullet(bulletStatus bulletType, InvItem myWeapon, bool specialAbility)
	{
		return this.spawnBullet(bulletType, myWeapon, -1, specialAbility, "");
	}

	public Bullet spawnBullet(bulletStatus bulletType, InvItem myWeapon, int bulletNetID, bool specialAbility)
	{
		return this.spawnBullet(bulletType, myWeapon, bulletNetID, specialAbility, "");
	}

	public Bullet spawnBullet(bulletStatus bulletType, InvItem myWeapon, int bulletNetID, bool specialAbility, string myStatusEffect)
	{
		int num;
		if (bulletType == bulletStatus.Shotgun)
		{
			num = 3;
		}
		else
		{
			num = 1;
		}
		Bullet bullet = null;
		PlayfieldObject playfieldObject = null;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		float num2 = 999f;
		float num3 = 999f;
		int num4 = this.agent.accuracyStatMod;
		if (this.agent.statusEffects.hasTrait("Withdrawal"))
		{
			num4 -= 2;
			if (num4 < 0)
			{
				num4 = 0;
			}
		}
		if (bulletType == bulletStatus.ResearchGun)
		{
			num4 = 4;
		}
		if (myWeapon != null)
		{
			if (myWeapon.contents.Contains("Silencer"))
			{
				flag4 = true;
			}
			if (myWeapon.contents.Contains("RubberBulletsMod"))
			{
				flag5 = true;
			}
		}
		List<Bullet> list = new List<Bullet>();
		int i = 0;
		while (i < num)
		{
			if (this.bulletNetIDList.Count > 0)
			{
				try
				{
					bullet = this.gc.spawnerMain.SpawnBullet(this.tr.position, bulletType, this.agent, this.bulletNetIDList[i]);
					goto IL_012B;
				}
				catch
				{
					bullet = this.gc.spawnerMain.SpawnBullet(this.tr.position, bulletType, this.agent, bulletNetID);
					goto IL_012B;
				}
				goto IL_0107;
			}
			goto IL_0107;
			IL_012B:
			bullet.gun = myWeapon;
			bullet.statusEffect = myStatusEffect;
			int num5 = 0;
			if (myWeapon != null)
			{
				if (myWeapon.contents.Contains("AccuracyMod"))
				{
					num5++;
					bullet.moreAccuracy++;
					if (!myWeapon.rapidFire)
					{
						this.agent.weaponCooldown -= 0.1f;
						this.agent.weaponCooldown = Mathf.Clamp(this.agent.weaponCooldown, 0.09f, 100f);
					}
				}
				if (this.agent.statusEffects.hasTrait("Accurate"))
				{
					num5 += 2;
					bullet.moreAccuracy += 2;
					if (!myWeapon.rapidFire)
					{
						this.agent.weaponCooldown -= 0.2f;
						this.agent.weaponCooldown = Mathf.Clamp(this.agent.weaponCooldown, 0.09f, 100f);
					}
				}
				if (myWeapon.contents.Contains("RubberBulletsMod") || flag5)
				{
					bullet.rubber = true;
				}
			}
			if (this.agent.isPlayer > 0 && !this.agent.outOfControl && this.agent.localPlayer)
			{
				this.agent.agentSpriteContainer.rotation = Quaternion.identity;
				this.agent.agentSpriteTransform.rotation = Quaternion.identity;
				if (this.agent.controllerType == "Keyboard" && !this.gc.sessionDataBig.trackpadMode)
				{
					bullet.movement.RotateToMouseTr(this.agent.agentCamera.actualCamera);
				}
				else if (this.agent.target.AttackTowardTarget())
				{
					bullet.tr.rotation = Quaternion.Euler(0f, 0f, this.agent.target.transform.eulerAngles.z);
				}
				else
				{
					bullet.tr.rotation = Quaternion.Euler(0f, 0f, this.FindWeaponAngleGamepad() - 90f);
				}
				if (!flag2 && this.gc.sessionDataBig.autoAim != "Off" && bulletType != bulletStatus.ResearchGun)
				{
					int num6 = (num4 + 1 + num5) * 25;
					if (this.gc.percentChance(num6) && i == 0)
					{
						playfieldObject = this.agent.movement.FindAimTarget(specialAbility, bulletType);
					}
					flag2 = true;
				}
				if (playfieldObject != null)
				{
					bullet.movement.AutoAim(this.agent, playfieldObject, bullet);
				}
				bool flag6 = true;
				if (myWeapon != null && myWeapon.rapidFire && (this.heldFire || this.timeSinceLastBulletSpawn < 0.4f))
				{
					flag6 = false;
				}
				if (!flag6)
				{
					if (num3 == 999f)
					{
						if (num4 + num5 <= 0)
						{
							num3 = (float)global::UnityEngine.Random.Range(-20, 20);
						}
						else if (num4 + num5 == 1)
						{
							num3 = (float)global::UnityEngine.Random.Range(-10, 10);
						}
						else if (num4 + num5 == 2)
						{
							num3 = (float)global::UnityEngine.Random.Range(-5, 5);
						}
						else
						{
							num3 = 0f;
						}
					}
					bullet.movement.RotateToAngleTransform(bullet.transform.eulerAngles.z + num3);
					if (bulletType != bulletStatus.Shotgun)
					{
						this.agent.objectMult.MultAttackProjectile(playfieldObject, bullet, specialAbility, flag4, flag5, (int)num3);
					}
					else
					{
						flag3 = true;
					}
				}
				else if (bulletType != bulletStatus.Shotgun)
				{
					this.agent.objectMult.MultAttackProjectile(playfieldObject, bullet, specialAbility, flag4, flag5, 0);
				}
				else
				{
					flag3 = true;
				}
			}
			else if ((this.agent.isPlayer > 0 && !this.agent.outOfControl && !this.agent.localPlayer) || (!this.gc.serverPlayer && !this.agent.localPlayer))
			{
				if (this.agent.melee.attackObject != null)
				{
					if (this.agent.isPlayer > 0)
					{
						bullet.movement.AutoAim(this.agent, this.agent.melee.attackObject, bullet);
					}
					else
					{
						bullet.movement.RotateToObjectOffsetTr(this.agent.melee.attackObject.go);
						if (this.clientNPCAngle != 0)
						{
							bullet.movement.AutoAim(this.agent, this.agent.melee.attackObject, bullet);
							bullet.movement.RotateToAngleTransform(bullet.transform.eulerAngles.z + (float)this.clientNPCAngle);
						}
					}
				}
				else if (this.agent.oma.mindControlled && this.agent.mindControlAgent == this.gc.playerAgent && !this.gc.serverPlayer)
				{
					int num7 = (num4 + 1 + num5) * 25;
					playfieldObject = null;
					if (this.gc.percentChance(num7) && i == 0)
					{
						playfieldObject = this.agent.movement.FindAimTarget(specialAbility, bulletType);
					}
					if (playfieldObject != null)
					{
						bullet.movement.AutoAim(this.agent, playfieldObject, bullet);
					}
					else
					{
						bullet.movement.RotateToAngleTransform(this.agent.tr.eulerAngles.z - 90f);
					}
					if (bulletType != bulletStatus.Shotgun)
					{
						this.agent.objectMult.MultAttackProjectile(playfieldObject, bullet, specialAbility, flag4, flag5, (int)num3);
					}
					else
					{
						flag3 = true;
					}
				}
				else if (bulletType == bulletStatus.Shotgun)
				{
					bullet.movement.RotateToPositionOffsetTr(this.agent.melee.attackPositionList[i]);
				}
				else
				{
					bullet.movement.RotateToPositionOffsetTr(this.agent.melee.attackPosition);
				}
			}
			else
			{
				int num8 = 25;
				if (this.agent.opponent != null && !this.agent.oma.mindControlled)
				{
					bullet.movement.RotateToObjectOffsetTr(this.agent.opponent.go);
					if (this.agent.opponent.isPlayer > 0)
					{
						if (this.agent.opponent.statusEffects.hasTrait("HardToShoot"))
						{
							num5 -= 2;
						}
						else if (this.agent.opponent.statusEffects.hasTrait("HardToShoot2"))
						{
							num5 -= 2;
							num8 = 15;
						}
					}
				}
				else if (this.agent.oma.mindControlled)
				{
					if (this.agent.melee.attackObject != null)
					{
						bullet.movement.RotateToObjectOffsetTr(this.agent.melee.attackObject.go);
						if (this.clientNPCAngle != 0)
						{
							bullet.movement.AutoAim(this.agent, this.agent.melee.attackObject, bullet);
							bullet.movement.RotateToAngleTransform(bullet.transform.eulerAngles.z + (float)this.clientNPCAngle);
						}
					}
					else
					{
						playfieldObject = null;
						int num9 = (num4 + 1 + num5) * 25;
						if (this.gc.percentChance(num9) && i == 0)
						{
							playfieldObject = this.agent.movement.FindAimTarget(specialAbility, bulletType);
						}
						if (playfieldObject != null)
						{
							bullet.movement.AutoAim(this.agent, playfieldObject, bullet);
						}
						else
						{
							bullet.movement.RotateToAngleTransform(this.agent.tr.eulerAngles.z - 90f);
						}
					}
				}
				else
				{
					bullet.movement.RotateToAngleTransform(this.agent.tr.eulerAngles.z);
				}
				if (!flag2)
				{
					if (((this.gc.percentChance(Mathf.Clamp(num4 + 1 + num5, 1, 10) * num8) && i == 0) || num4 == 90) && num4 != -90)
					{
						flag = true;
					}
					flag2 = true;
				}
				if (flag)
				{
					playfieldObject = this.agent.opponent;
					if (bulletType != bulletStatus.Shotgun)
					{
						this.agent.objectMult.MultAttackProjectile(playfieldObject, bullet, specialAbility, flag4, flag5, 0);
					}
					else
					{
						flag3 = true;
					}
				}
				else if (!flag)
				{
					if (num2 == 999f)
					{
						if (this.agent.opponent != null)
						{
							bullet.movement.AutoAim(this.agent, this.agent.opponent, bullet);
						}
						if (this.gc.percentChance(50))
						{
							num2 = (float)global::UnityEngine.Random.Range(-10, -20);
						}
						else
						{
							num2 = (float)global::UnityEngine.Random.Range(10, 20);
						}
					}
					bullet.movement.RotateToAngleTransform(bullet.transform.eulerAngles.z + num2);
					if (bulletType != bulletStatus.Shotgun)
					{
						this.agent.objectMult.MultAttackProjectile(this.agent.opponent, bullet, specialAbility, flag4, flag5, (int)num2);
					}
					else
					{
						flag3 = true;
					}
				}
			}
			float z = bullet.tr.eulerAngles.z;
			float num10 = (float)((4 - (num4 + 1 + num5)) * 4);
			global::UnityEngine.Random.Range(-num10, num10);
			if (this.agent.killerRobot || this.agent.oma.mindControlled)
			{
				Quaternion rotation = bullet.tr.rotation;
			}
			if (bulletType == bulletStatus.Shotgun)
			{
				float num11 = bullet.tr.eulerAngles.z;
				if (i == 0)
				{
					num11 += (float)global::UnityEngine.Random.Range(-2, 2);
				}
				else if (i == 1)
				{
					num11 += (float)global::UnityEngine.Random.Range(-4, -2);
				}
				else if (i == 2)
				{
					num11 += (float)global::UnityEngine.Random.Range(2, 4);
				}
				bullet.movement.RotateToAngleTransform(num11);
				list.Add(bullet);
			}
			bullet.movement.MoveForwardTransform(0.32f);
			i++;
			continue;
			IL_0107:
			bullet = this.gc.spawnerMain.SpawnBullet(this.tr.position, bulletType, this.agent, bulletNetID);
			goto IL_012B;
		}
		if (bulletType == bulletStatus.Shotgun && flag3)
		{
			this.agent.objectMult.MultAttackProjectileMore(playfieldObject, list, flag4, flag5, specialAbility);
		}
		if (this.agent.agentSpriteTransform.localScale.x < 1f)
		{
			bullet.dirHelper.localPosition = new Vector3(0f, 0.16f, 0f);
			GameObject gameObject = this.gc.tileInfo.IsOverlapping(bullet.dirHelper.position, "Wall");
			if (gameObject != null)
			{
				if (list.Count > 0)
				{
					using (List<Bullet>.Enumerator enumerator = list.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Bullet bullet2 = enumerator.Current;
							bullet2.bulletCollider.CollideWithWall(gameObject.GetComponent<BoxCollider2D>());
						}
						goto IL_0BDD;
					}
				}
				bullet.bulletCollider.myBullet = bullet;
				bullet.bulletCollider.CollideWithWall(gameObject.GetComponent<BoxCollider2D>());
			}
		}
		IL_0BDD:
		this.timeSinceLastBulletSpawn = 0f;
		return bullet;
	}

	public void SubtractBullets(int numBullets, InvItem myWeapon)
	{
		if (myWeapon.rechargeAmount > 0)
		{
			this.agent.inventory.RechargeItem(myWeapon, true);
			return;
		}
		if ((!this.gc.challenges.Contains("InfiniteAmmo") || !(myWeapon.invItemName != "WaterPistol")) && (!this.gc.challenges.Contains("InfiniteAmmoNormalWeapons") || myWeapon.Categories.Contains("NonStandardWeapons") || myWeapon.Categories.Contains("NonStandardWeapons2")) && ((!this.agent.oma.superSpecialAbility && this.agent.isPlayer != 0) || !this.agent.firefighter || !(myWeapon.invItemName == "WaterCannon")) && (this.agent.localPlayer || (this.agent.isPlayer == 0 && this.gc.serverPlayer)))
		{
			if (this.agent.isPlayer != 0 && this.agent.localPlayer)
			{
				this.gc.mainGUI.invInterface.DirtySlots();
			}
			myWeapon.invItemCount -= numBullets;
			if (myWeapon.invItemCount <= 0)
			{
				this.holdingAttack = false;
				this.holdingAttackSpecial = false;
				if (myWeapon.rechargeAmountInverse == 0)
				{
					this.gc.spawnerMain.SpawnStatusText(this.agent, "OutOfAmmo", myWeapon.invItemName, "Item");
					if (!this.gc.serverPlayer && this.agent.isPlayer > 0)
					{
						this.agent.objectMultPlayfield.SpawnStatusText("OutOfAmmo", myWeapon.invItemName, "Item", this.agent.objectNetID, "", "");
					}
				}
				if (myWeapon == this.agent.inventory.equippedSpecialAbility)
				{
					if (myWeapon.rechargeAmountInverse == 0)
					{
						this.gc.audioHandler.Play(this.agent, "AmmoOut");
					}
					else if (myWeapon.invItemName == "LaserGun")
					{
						this.gc.audioHandler.Play(this.agent, "AmmoOutLaserGun");
					}
					this.HideGun();
				}
				else if (myWeapon.invItemName == "WaterPistol")
				{
					bool flag = true;
					if (myWeapon.invItemName == "WaterPistol" && this.agent.isPlayer != 0 && this.agent.localPlayer && this.agent.underWater && this.agent.curTileData.waterReal != null && (this.agent.curTileData.waterReal.syringeContents.Count > 0 || this.agent.curTileData.waterReal.effectContents.Count > 0))
					{
						flag = false;
					}
					if (flag)
					{
						this.gc.audioHandler.Play(this.agent, "AmmoOut");
						this.agent.inventory.ChooseWeapon();
					}
				}
				else
				{
					this.gc.audioHandler.Play(this.agent, "AmmoOut");
					this.agent.inventory.ChooseWeapon();
				}
				this.agent.inventory.SpecificWeaponsOut(myWeapon);
				if (this.gc.levelType == "Tutorial")
				{
					this.gc.tutorial.OutOfBullets();
				}
			}
		}
	}

	public void SetWeaponCooldown(float cooldownTime, InvItem myWeapon)
	{
		float num = cooldownTime;
		if (!myWeapon.rapidFire)
		{
			if (this.agent.accuracyStatMod <= 0)
			{
				cooldownTime += 0.2f;
			}
			else if (this.agent.accuracyStatMod == 1)
			{
				cooldownTime += 0.1f;
			}
			else if (this.agent.accuracyStatMod == 2)
			{
				cooldownTime += 0f;
			}
			else if (this.agent.accuracyStatMod == 3)
			{
				cooldownTime -= 0.1f;
			}
			if (myWeapon.contents.Contains("RateOfFireMod"))
			{
				cooldownTime -= 0.15f;
			}
		}
		if (num == 0.05f)
		{
			cooldownTime = Mathf.Clamp(cooldownTime, 0.05f, 100f);
		}
		else
		{
			cooldownTime = Mathf.Clamp(cooldownTime, 0.09f, 100f);
		}
		this.agent.weaponCooldown = cooldownTime;
	}

	public int GetAimAngleString(float myAngle)
	{
		string text = this.movement.FindAngle8Dir(myAngle);
		int num = 0;
		if (text != null)
		{
			uint num2 = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num2 <= 1778557231U)
			{
				if (num2 <= 937851900U)
				{
					if (num2 != 702965234U)
					{
						if (num2 == 937851900U)
						{
							if (text == "NE")
							{
								num = 3;
							}
						}
					}
					else if (text == "NW")
					{
						num = 5;
					}
				}
				else if (num2 != 1543670565U)
				{
					if (num2 == 1778557231U)
					{
						if (text == "SW")
						{
							num = 7;
						}
					}
				}
				else if (text == "SE")
				{
					num = 1;
				}
			}
			else if (num2 <= 3406561745U)
			{
				if (num2 != 3222007936U)
				{
					if (num2 == 3406561745U)
					{
						if (text == "N")
						{
							num = 4;
						}
					}
				}
				else if (text == "E")
				{
					num = 2;
				}
			}
			else if (num2 != 3524005078U)
			{
				if (num2 == 3591115554U)
				{
					if (text == "S")
					{
						num = 8;
					}
				}
			}
			else if (text == "W")
			{
				num = 6;
			}
		}
		return num;
	}

	public void AimGun()
	{
		InvItem equippedWeapon = this.agent.inventory.equippedWeapon;
		float z = this.gunContainerTr.eulerAngles.z;
		if (this.agent.isPlayer > 0 && !this.agent.outOfControl && this.agent.localPlayer)
		{
			this.agent.agentSpriteContainer.rotation = Quaternion.identity;
			this.agent.agentSpriteTransform.rotation = Quaternion.identity;
			if (this.agent.controllerType == "Keyboard" && !this.gc.sessionDataBig.trackpadMode)
			{
				this.gunContainerMovement.RotateToMouseTr(this.agent.agentCamera.actualCamera);
			}
			else if (this.agent.target.AttackTowardTarget())
			{
				this.gunContainerTr.rotation = Quaternion.Euler(0f, 0f, this.agent.target.tr.eulerAngles.z);
				this.agent.rb.rotation = z + 90f;
				this.agent.agentSpriteContainer.rotation = Quaternion.identity;
				this.agent.agentSpriteTransform.rotation = Quaternion.identity;
			}
			else
			{
				this.gunContainerTr.rotation = Quaternion.Euler(0f, 0f, this.agent.tr.eulerAngles.z - 90f);
			}
			float num = this.tr.eulerAngles.z + 90f;
			if (num >= 360f)
			{
				num -= 360f;
			}
			int aimAngleString = this.GetAimAngleString(num);
			if (!this.agent.disappeared)
			{
				this.gunAnim.SetInteger("Dir", aimAngleString);
			}
			this.gunContainerTr.rotation = Quaternion.Euler(0f, 0f, num);
			this.agent.movement.RotateToAngle(z);
		}
		else if (this.agent.isPlayer > 0 && !this.agent.outOfControl && !this.agent.localPlayer)
		{
			if (!this.agent.dead)
			{
				Quaternion quaternion = Quaternion.Euler(0f, 0f, this.movement.FindAngleFromDirReverse(this.movement.FindAngleFromByte(this.agent.influenceAngle)));
				this.gunContainerTr.rotation = Quaternion.Slerp(this.gunContainerTr.rotation, quaternion, Time.deltaTime * 15f);
			}
			int aimAngleString2 = this.GetAimAngleString(this.tr.eulerAngles.z);
			if (!this.agent.disappeared)
			{
				this.gunAnim.SetInteger("Dir", aimAngleString2);
			}
		}
		else if (equippedWeapon.invItemCount <= 0)
		{
			this.gc.audioHandler.Play(this.agent, "AmmoOut");
			this.agent.inventory.ChooseWeapon();
		}
		else
		{
			if (!this.agent.dead)
			{
				if (this.agent.mostRecentGoalCode == goalType.Flee)
				{
					if (this.agent.oma.combatInGunRange && this.agent.oma.combatCanSee)
					{
						this.fleeingAndCanFire = 1f;
						if (this.agent.hasOpponent)
						{
							this.gunContainerMovement.RotateToObjectTr(this.agent.opponent.gameObject);
						}
						else if (this.agent.melee.attackObject != null && !this.gc.serverPlayer)
						{
							this.gunContainerMovement.RotateToObjectTr(this.agent.melee.attackObject);
						}
					}
					else if (this.fleeingAndCanFire <= 0f)
					{
						this.gunContainerTr.rotation = Quaternion.Slerp(this.gunContainerTr.rotation, this.agent.tr.rotation, Time.deltaTime * 15f);
					}
				}
				else
				{
					if (this.agent.hasOpponent)
					{
						try
						{
							if (this.agent.relationships.GetRelationship(this.agent.opponent).hasLOS360)
							{
								Vector3 vector = this.agent.opponent.curPosition - this.agent.curPosition;
								vector.Normalize();
								float num2 = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
								this.gunContainerTr.rotation = Quaternion.Slerp(this.gunContainerTr.rotation, Quaternion.Euler(0f, 0f, num2), Time.deltaTime * 15f);
							}
							else
							{
								this.gunContainerTr.rotation = Quaternion.Slerp(this.gunContainerTr.rotation, this.agent.tr.rotation, Time.deltaTime * 15f);
							}
							goto IL_05C9;
						}
						catch
						{
							string text = "Opponent Rel Aim Issue: ";
							Agent agent = this.agent;
							string text2 = ((agent != null) ? agent.ToString() : null);
							string text3 = " - ";
							Agent opponent = this.agent.opponent;
							Debug.LogError(text + text2 + text3 + ((opponent != null) ? opponent.ToString() : null));
							this.gunContainerTr.rotation = Quaternion.Slerp(this.gunContainerTr.rotation, this.agent.tr.rotation, Time.deltaTime * 15f);
							goto IL_05C9;
						}
					}
					this.gunContainerTr.rotation = Quaternion.Slerp(this.gunContainerTr.rotation, this.agent.tr.rotation, Time.deltaTime * 15f);
				}
			}
			IL_05C9:
			int aimAngleString3 = this.GetAimAngleString(this.tr.eulerAngles.z);
			this.gunAnim.SetInteger("Dir", aimAngleString3);
		}
		if (z > 91f && z < 271f)
		{
			this.gunContainerTr.localScale = new Vector3(1f, -1f, 1f);
		}
		else
		{
			this.gunContainerTr.localScale = Vector3.one;
		}
		if (this.agent.agentSpriteTransform.localScale.x > 0.65f && this.agent.agentSpriteTransform.localScale.x < 0.67f)
		{
			Vector3 localScale = this.gunContainerTr.localScale;
			this.gunContainerTr.localScale = new Vector3(localScale.x * this.agent.melee.diminutiveScale.x, localScale.y * this.agent.melee.diminutiveScale.y, 1f);
		}
	}

	public void Shoot(bool specialAbility, bool silenced, bool rubber)
	{
		this.Shoot(specialAbility, silenced, rubber, -1, "");
	}

	public void Shoot(bool specialAbility, bool silenced, bool rubber, int bulletNetID)
	{
		this.Shoot(specialAbility, silenced, rubber, bulletNetID, "");
	}

	public void Shoot(bool specialAbility, bool silenced, bool rubber, int bulletNetID, string bulletStatusEffect)
	{
		if (this.gc.testMe2 && this.agent.isPlayer == 0)
		{
			return;
		}
		InvItem invItem;
		if (specialAbility)
		{
			invItem = this.agent.inventory.equippedSpecialAbility;
		}
		else
		{
			invItem = this.agent.inventory.equippedWeapon;
		}
		bool flag = false;
		if (invItem.invItemName == "WaterCannon" || invItem.invItemName == "LaserGun")
		{
			if (this.mostRecentGunUsed != "WaterCannon" && this.mostRecentGunUsed != "LaserGun")
			{
				this.HideGun();
			}
		}
		else if ((this.mostRecentGunUsed == "WaterCannon" || this.mostRecentGunUsed == "LaserGun") && invItem.invItemName != "WaterCannon" && invItem.invItemName != "LaserGun")
		{
			this.HideGun();
		}
		string text = this.mostRecentGunUsed;
		this.mostRecentGunUsed = invItem.invItemName;
		if (invItem.invItemCount > 0 || (!this.agent.localPlayer && this.agent.isPlayer != 0))
		{
			flag = true;
		}
		else if (this.agent.isPlayer > 0 && invItem.rechargeAmountInverse == 0)
		{
			this.gc.audioHandler.Play(this.agent, "AmmoOut");
			this.agent.inventory.ChooseWeapon();
			Debug.Log("Out of Ammo");
		}
		if (flag)
		{
			this.ShowGun(invItem);
			Bullet bullet = null;
			string invItemName = invItem.invItemName;
			if (invItemName != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(invItemName);
				if (num <= 1183256710U)
				{
					if (num <= 626195061U)
					{
						if (num <= 383921422U)
						{
							if (num != 375072429U)
							{
								if (num == 383921422U)
								{
									if (invItemName == "FreezeRay")
									{
										bullet = this.spawnBullet(bulletStatus.FreezeRay, invItem, bulletNetID, false);
										if (this.gc.serverPlayer)
										{
											this.gc.spawnerMain.SpawnDanger(this.agent, "Minor", "Huge");
										}
										this.SetWeaponCooldown(0.39f, invItem);
										this.SubtractBullets(1, invItem);
										if (!invItem.contents.Contains("Silencer") && !silenced && this.gc.serverPlayer)
										{
											this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 2f, null, null, this.agent);
										}
										if (this.agent.isPlayer > 0 && this.agent.localPlayer)
										{
											this.gc.ScreenBump(2f, 20, this.agent);
										}
										if (invItem.contents.Contains("Silencer") || silenced)
										{
											this.gc.audioHandler.Play(this.agent, "SilencedGun");
											bullet.silenced = true;
										}
										else
										{
											this.gc.audioHandler.Play(this.agent, "FreezeRayFire");
										}
										this.gc.alienFX.FireGun(this.agent);
										this.gc.playerControl.Vibrate(this.agent.isPlayer, 0.15f, 0.2f);
									}
								}
							}
							else if (invItemName == "WaterCannon")
							{
								Bullet bullet2 = this.spawnBullet(bulletStatus.Water2, invItem, bulletNetID, true);
								bullet = bullet2;
								this.SetWeaponCooldown(0.05f, invItem);
								this.SubtractBullets(1, invItem);
								if (!invItem.contents.Contains("Silencer") && !silenced && this.gc.serverPlayer)
								{
									this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 2f, null, null, this.agent);
								}
								if (this.agent.isPlayer > 0 && this.agent.localPlayer)
								{
									this.gc.ScreenBump(2f, 10, this.agent);
								}
								float num2 = 1f;
								if (this.gc.debugMode)
								{
									num2 *= 0.8f;
								}
								else
								{
									num2 *= this.gc.SFXVolume / 100f;
								}
								if (text != invItem.invItemName)
								{
									this.StopLoopingSounds();
								}
								if (this.gc.audioHandler.IsPlaying(this.agent, "WaterCannonEnd"))
								{
									this.gc.audioHandler.Stop(this.agent, "WaterCannonEnd");
								}
								if (!this.gc.audioHandler.IsPlaying(this.agent, "WaterCannonFire") && !this.gc.audioHandler.IsPlaying(this.agent, "WaterCannonLoop"))
								{
									this.gc.audioHandler.Play(this.agent, "WaterCannonFire");
								}
								this.agent.StartCoroutine(this.agent.StartedFire(bullet2.bulletType));
								this.gc.alienFX.FireGun(this.agent);
								this.gc.playerControl.Vibrate(this.agent.isPlayer, 0.1f, 0.075f);
							}
						}
						else if (num != 557795617U)
						{
							if (num == 626195061U)
							{
								if (invItemName == "Shotgun")
								{
									bullet = this.spawnBullet(bulletStatus.Shotgun, invItem, bulletNetID, false);
									if (this.gc.serverPlayer)
									{
										this.gc.spawnerMain.SpawnDanger(this.agent, "Minor", "Huge");
									}
									this.SetWeaponCooldown(0.39f, invItem);
									this.SubtractBullets(1, invItem);
									if (!invItem.contents.Contains("Silencer") && !silenced && this.gc.serverPlayer)
									{
										this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 2f, null, null, this.agent);
									}
									if (this.agent.isPlayer > 0 && this.agent.localPlayer)
									{
										this.gc.ScreenBump(2f, 20, this.agent);
									}
									if (invItem.contents.Contains("Silencer") || silenced)
									{
										this.gc.audioHandler.Play(this.agent, "SilencedGun");
										bullet.silenced = true;
									}
									else
									{
										this.gc.audioHandler.Play(this.agent, "ShotgunFire");
									}
									if (invItem.contents.Contains("RubberBulletsMod") || rubber)
									{
										bullet.rubber = true;
									}
									this.gc.alienFX.FireGun(this.agent);
									this.gc.playerControl.Vibrate(this.agent.isPlayer, 0.15f, 0.2f);
								}
							}
						}
						else if (invItemName == "RocketLauncher")
						{
							bullet = this.spawnBullet(bulletStatus.Rocket, invItem, bulletNetID, false);
							this.gc.spawnerMain.SpawnLightTemp(this.tr.position, null, "GunFlash");
							if (this.gc.serverPlayer)
							{
								this.gc.spawnerMain.SpawnDanger(this.agent, "Minor", "Huge");
							}
							this.SetWeaponCooldown(0.39f, invItem);
							this.SubtractBullets(1, invItem);
							if (!invItem.contents.Contains("Silencer") && !silenced && this.gc.serverPlayer)
							{
								this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 2f, null, null, this.agent);
							}
							if (this.agent.isPlayer > 0 && this.agent.localPlayer)
							{
								this.gc.ScreenBump(2f, 30, this.agent);
							}
							if (invItem.contents.Contains("Silencer") || silenced)
							{
								this.gc.audioHandler.Play(this.agent, "SilencedGun");
								bullet.silenced = true;
							}
							else
							{
								this.gc.audioHandler.Play(this.agent, "RocketLauncherFire");
							}
							this.gc.alienFX.FireGun(this.agent);
							this.gc.playerControl.Vibrate(this.agent.isPlayer, 0.25f, 0.2f);
						}
					}
					else if (num <= 932707788U)
					{
						if (num != 731742070U)
						{
							if (num == 932707788U)
							{
								if (invItemName == "RocketLauncherInf")
								{
									bullet = this.spawnBullet(bulletStatus.Rocket, invItem, bulletNetID, false);
									this.gc.spawnerMain.SpawnLightTemp(this.tr.position, null, "GunFlash");
									this.SetWeaponCooldown(2.2f, invItem);
									this.SubtractBullets(1, invItem);
									if (!invItem.contents.Contains("Silencer") && !silenced && this.gc.serverPlayer)
									{
										this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 2f, null, null, this.agent);
									}
									if (this.agent.isPlayer > 0 && this.agent.localPlayer)
									{
										this.gc.ScreenBump(2f, 30, this.agent);
									}
									this.gc.alienFX.FireGun(this.agent);
									this.gc.audioHandler.Play(this.agent, "RocketLauncherFire");
								}
							}
						}
						else if (invItemName == "Pistol")
						{
							bullet = this.spawnBullet(bulletStatus.Normal, invItem, bulletNetID, false);
							if (this.gc.serverPlayer)
							{
								this.gc.spawnerMain.SpawnDanger(this.agent, "Minor", "Huge");
							}
							this.SetWeaponCooldown(0.09f, invItem);
							this.SubtractBullets(1, invItem);
							if (!invItem.contents.Contains("Silencer") && !silenced && this.gc.serverPlayer)
							{
								this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 2f, null, null, this.agent);
							}
							if (this.agent.isPlayer > 0 && this.agent.localPlayer)
							{
								this.gc.ScreenBump(2f, 10, this.agent);
							}
							if (invItem.contents.Contains("Silencer") || silenced)
							{
								this.gc.audioHandler.Play(this.agent, "SilencedGun");
								bullet.silenced = true;
							}
							else
							{
								this.gc.audioHandler.Play(this.agent, "PistolFire");
							}
							if (invItem.contents.Contains("RubberBulletsMod") || rubber)
							{
								bullet.rubber = true;
							}
							this.gc.alienFX.FireGun(this.agent);
							this.gc.playerControl.Vibrate(this.agent.isPlayer, 0.1f, 0.075f);
						}
					}
					else if (num != 950799972U)
					{
						if (num != 1073878550U)
						{
							if (num == 1183256710U)
							{
								if (invItemName == "LaserGun")
								{
									bullet = this.spawnBullet(bulletStatus.Laser, invItem, bulletNetID, true);
									if (this.gc.serverPlayer)
									{
										this.gc.spawnerMain.SpawnDanger(this.agent, "Minor", "Huge");
									}
									this.SetWeaponCooldown(0.13f, invItem);
									this.SubtractBullets(1, invItem);
									if (!invItem.contents.Contains("Silencer") && !silenced && this.gc.serverPlayer)
									{
										this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 2f, null, null, this.agent);
									}
									if (this.agent.isPlayer > 0 && this.agent.localPlayer)
									{
										this.gc.ScreenBump(2f, 10, this.agent);
									}
									if (invItem.contents.Contains("Silencer") || silenced)
									{
										this.gc.audioHandler.Play(this.agent, "SilencedGun");
										bullet.silenced = true;
									}
									else
									{
										this.gc.audioHandler.Play(this.agent, "LaserGunFire");
									}
									if (invItem.contents.Contains("RubberBulletsMod") || rubber)
									{
										bullet.rubber = true;
									}
									this.gc.alienFX.FireGun(this.agent);
									this.gc.playerControl.Vibrate(this.agent.isPlayer, 0.1f, 0.075f);
									this.agent.statusEffects.timeSinceLastShot = 0f;
								}
							}
						}
						else if (invItemName == "OilContainer")
						{
							invItem.UseItem();
							this.SetWeaponCooldown(0.05f, invItem);
						}
					}
					else if (invItemName == "Taser")
					{
						if (invItem.invItemCount > 1 && (this.agent.localPlayer || (this.gc.serverPlayer && this.agent.isPlayer == 0)))
						{
							if (this.agent.localPlayer)
							{
								this.gc.audioHandler.Play(this.agent, "TaserFireFail");
							}
							return;
						}
						bullet = this.spawnBullet(bulletStatus.Taser, invItem, bulletNetID, false);
						if (this.gc.serverPlayer)
						{
							this.gc.spawnerMain.SpawnDanger(this.agent, "Minor", "Huge");
						}
						this.SetWeaponCooldown(0.39f, invItem);
						this.SubtractBullets(1, invItem);
						if (!invItem.contents.Contains("Silencer") && !silenced && this.gc.serverPlayer)
						{
							this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 2f, null, null, this.agent);
						}
						if (this.agent.isPlayer > 0 && this.agent.localPlayer)
						{
							this.gc.ScreenBump(2f, 10, this.agent);
						}
						this.gc.audioHandler.Play(this.agent, "TaserFire");
						this.gc.alienFX.FireGun(this.agent);
						this.gc.playerControl.Vibrate(this.agent.isPlayer, 0.1f, 0.075f);
					}
				}
				else if (num <= 3185139607U)
				{
					if (num <= 2112484714U)
					{
						if (num != 1892656820U)
						{
							if (num == 2112484714U)
							{
								if (invItemName == "LeafBlower")
								{
									Bullet bullet3 = this.spawnBullet(bulletStatus.LeafBlower, invItem, bulletNetID, false);
									bullet = bullet3;
									bullet.needsOnTriggerStay = true;
									if (this.gc.serverPlayer)
									{
										this.gc.spawnerMain.SpawnDanger(this.agent, "Minor", "Huge");
									}
									this.SetWeaponCooldown(0.05f, invItem);
									this.SubtractBullets(1, invItem);
									if (!invItem.contents.Contains("Silencer") && !silenced && this.gc.serverPlayer)
									{
										this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 2f, null, null, this.agent);
									}
									if (this.agent.isPlayer > 0 && this.agent.localPlayer)
									{
										this.gc.ScreenBump(2f, 10, this.agent);
									}
									float num2 = 1f;
									if (this.gc.debugMode)
									{
										num2 *= 0.8f;
									}
									else
									{
										num2 *= this.gc.SFXVolume / 100f;
									}
									if (text != invItem.invItemName)
									{
										this.StopLoopingSounds();
									}
									if (this.gc.audioHandler.IsPlaying(this.agent, "LeafBlowerEnd"))
									{
										this.gc.audioHandler.Stop(this.agent, "LeafBlowerEnd");
									}
									if (!this.gc.audioHandler.IsPlaying(this.agent, "LeafBlowerFire") && !this.gc.audioHandler.IsPlaying(this.agent, "LeafBlowerLoop"))
									{
										this.gc.audioHandler.Play(this.agent, "LeafBlowerFire");
									}
									this.agent.StartCoroutine(this.agent.StartedFire(bullet3.bulletType));
									this.gc.alienFX.FireGun(this.agent);
									this.gc.playerControl.Vibrate(this.agent.isPlayer, 0.1f, 0.075f);
								}
							}
						}
						else if (invItemName == "ShrinkRay")
						{
							bullet = this.spawnBullet(bulletStatus.Shrink, invItem, bulletNetID, false);
							if (this.gc.serverPlayer)
							{
								this.gc.spawnerMain.SpawnDanger(this.agent, "Minor", "Huge");
							}
							this.SetWeaponCooldown(0.39f, invItem);
							this.SubtractBullets(1, invItem);
							if (!invItem.contents.Contains("Silencer") && !silenced && this.gc.serverPlayer)
							{
								this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 2f, null, null, this.agent);
							}
							if (this.agent.isPlayer > 0 && this.agent.localPlayer)
							{
								this.gc.ScreenBump(2f, 20, this.agent);
							}
							if (invItem.contents.Contains("Silencer") || silenced)
							{
								this.gc.audioHandler.Play(this.agent, "SilencedGun");
								bullet.silenced = true;
							}
							else
							{
								this.gc.audioHandler.Play(this.agent, "ShrinkRayFire");
							}
							this.gc.alienFX.FireGun(this.agent);
							this.gc.playerControl.Vibrate(this.agent.isPlayer, 0.15f, 0.2f);
						}
					}
					else if (num != 2423464380U)
					{
						if (num != 3033830214U)
						{
							if (num == 3185139607U)
							{
								if (invItemName == "WaterPistol")
								{
									string text2 = invItem.contents[0];
									if (!this.gc.serverPlayer && this.agent != this.gc.playerAgent)
									{
										text2 = bulletStatusEffect;
									}
									bullet = this.spawnBullet(bulletStatus.WaterPistol, invItem, bulletNetID, false, text2);
									if (this.gc.serverPlayer)
									{
										this.gc.spawnerMain.SpawnDanger(this.agent, "Minor", "Huge");
									}
									this.SetWeaponCooldown(0.09f, invItem);
									this.SubtractBullets(1, invItem);
									if (this.agent.isPlayer > 0 && this.agent.localPlayer)
									{
										this.gc.ScreenBump(2f, 10, this.agent);
									}
									this.gc.audioHandler.Play(this.agent, "WaterPistolFire");
									this.gc.alienFX.FireGun(this.agent);
									this.gc.playerControl.Vibrate(this.agent.isPlayer, 0.1f, 0.075f);
								}
							}
						}
						else if (invItemName == "ResearchGun")
						{
							Bullet bullet4 = this.spawnBullet(bulletStatus.ResearchGun, invItem, bulletNetID, false);
							bullet = bullet4;
							bullet.needsOnTriggerStay = true;
							this.SetWeaponCooldown(0.05f, invItem);
							float num2 = 1f;
							if (this.gc.debugMode)
							{
								num2 *= 0.8f;
							}
							else
							{
								num2 *= this.gc.SFXVolume / 100f;
							}
							if (text != invItem.invItemName)
							{
								this.StopLoopingSounds();
							}
							if (this.gc.audioHandler.IsPlaying(this.agent, "ResearchGunEnd"))
							{
								this.gc.audioHandler.Stop(this.agent, "ResearchGunEnd");
							}
							if (!this.gc.audioHandler.IsPlaying(this.agent, "ResearchGunFire") && !this.gc.audioHandler.IsPlaying(this.agent, "ResearchGunLoop"))
							{
								this.gc.audioHandler.Play(this.agent, "ResearchGunFire");
							}
							this.agent.StartCoroutine(this.agent.StartedFire(bullet4.bulletType));
							this.gc.alienFX.FireGun(this.agent);
							this.gc.playerControl.Vibrate(this.agent.isPlayer, 0.1f, 0.075f);
						}
					}
					else if (invItemName == "MachineGun")
					{
						bullet = this.spawnBullet(bulletStatus.Normal, invItem, bulletNetID, false);
						if (this.gc.serverPlayer)
						{
							this.gc.spawnerMain.SpawnDanger(this.agent, "Minor", "Huge");
						}
						this.SetWeaponCooldown(0.09f, invItem);
						this.SubtractBullets(1, invItem);
						if (!invItem.contents.Contains("Silencer") && !silenced && this.gc.serverPlayer)
						{
							this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 2f, null, null, this.agent);
						}
						if (this.agent.isPlayer > 0 && this.agent.localPlayer)
						{
							this.gc.ScreenBump(2f, 10, this.agent);
						}
						if (invItem.contents.Contains("Silencer") || silenced)
						{
							this.gc.audioHandler.Play(this.agent, "SilencedGun");
							bullet.silenced = true;
						}
						else
						{
							this.gc.audioHandler.Play(this.agent, "MachineGunFire");
						}
						if (invItem.contents.Contains("RubberBulletsMod") || rubber)
						{
							bullet.rubber = true;
						}
						this.gc.alienFX.FireGun(this.agent);
						this.gc.playerControl.Vibrate(this.agent.isPlayer, 0.1f, 0.075f);
					}
				}
				else if (num <= 3371870767U)
				{
					if (num != 3292238774U)
					{
						if (num == 3371870767U)
						{
							if (invItemName == "Flamethrower")
							{
								Bullet bullet5 = this.spawnBullet(bulletStatus.Fire, invItem, bulletNetID, false);
								bullet = bullet5;
								if (this.gc.serverPlayer)
								{
									this.gc.spawnerMain.SpawnDanger(this.agent, "Minor", "Huge");
								}
								this.SetWeaponCooldown(0.05f, invItem);
								this.SubtractBullets(1, invItem);
								if (!invItem.contents.Contains("Silencer") && !silenced && this.gc.serverPlayer)
								{
									this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 2f, null, null, this.agent);
								}
								if (this.agent.isPlayer > 0 && this.agent.localPlayer)
								{
									this.gc.ScreenBump(2f, 10, this.agent);
								}
								float num2 = 1f;
								if (this.gc.debugMode)
								{
									num2 *= 0.8f;
								}
								else
								{
									num2 *= this.gc.SFXVolume / 100f;
								}
								if (text != invItem.invItemName)
								{
									this.StopLoopingSounds();
								}
								if (this.gc.audioHandler.IsPlaying(this.agent, "FlamethrowerEnd"))
								{
									this.gc.audioHandler.Stop(this.agent, "FlamethrowerEnd");
								}
								if (!this.gc.audioHandler.IsPlaying(this.agent, "FlamethrowerFire") && !this.gc.audioHandler.IsPlaying(this.agent, "FlamethrowerLoop"))
								{
									this.gc.audioHandler.Play(this.agent, "FlamethrowerFire");
								}
								this.agent.StartCoroutine(this.agent.StartedFire(bullet5.bulletType));
								this.gc.alienFX.FireGun(this.agent);
								this.gc.playerControl.Vibrate(this.agent.isPlayer, 0.1f, 0.075f);
							}
						}
					}
					else if (invItemName == "Revolver")
					{
						bullet = this.spawnBullet(bulletStatus.Revolver, invItem, bulletNetID, false);
						if (this.gc.serverPlayer)
						{
							this.gc.spawnerMain.SpawnDanger(this.agent, "Minor", "Huge");
						}
						this.SetWeaponCooldown(0.79f, invItem);
						this.SubtractBullets(1, invItem);
						if (!invItem.contents.Contains("Silencer") && !silenced && this.gc.serverPlayer)
						{
							this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 2f, null, null, this.agent);
						}
						if (this.agent.isPlayer > 0 && this.agent.localPlayer)
						{
							this.gc.ScreenBump(2f, 10, this.agent);
						}
						if (invItem.contents.Contains("Silencer") || silenced)
						{
							this.gc.audioHandler.Play(this.agent, "SilencedGun");
							bullet.silenced = true;
						}
						else
						{
							this.gc.audioHandler.Play(this.agent, "RevolverFire");
						}
						if (invItem.contents.Contains("RubberBulletsMod") || rubber)
						{
							bullet.rubber = true;
						}
						this.gc.alienFX.FireGun(this.agent);
						this.gc.playerControl.Vibrate(this.agent.isPlayer, 0.1f, 0.075f);
					}
				}
				else if (num != 3956415794U)
				{
					if (num != 4072388139U)
					{
						if (num == 4171928941U)
						{
							if (invItemName == "GhostBlaster")
							{
								Bullet bullet6 = null;
								for (int i = 0; i < this.gc.bulletList.Count; i++)
								{
									if (this.gc.bulletList[i].bulletType == bulletStatus.GhostBlaster && this.gc.bulletList[i].agent == this.agent)
									{
										this.gc.bulletList[i].timeSinceLaunch = 0f;
										bullet6 = this.gc.bulletList[i];
										break;
									}
								}
								if (bullet6 == null)
								{
									bullet6 = this.spawnBullet(bulletStatus.GhostBlaster, invItem, bulletNetID, false);
									this.stopHoldAttack = false;
								}
								bullet6.bulletsSpent++;
								if (this.gc.serverPlayer)
								{
									this.gc.spawnerMain.SpawnDanger(this.agent, "Minor", "Huge");
								}
								this.SetWeaponCooldown(0.05f, invItem);
								this.SubtractBullets(1, invItem);
								if (!invItem.contents.Contains("Silencer") && !silenced && this.gc.serverPlayer)
								{
									this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 2f, null, null, this.agent);
								}
								if (this.agent.isPlayer > 0 && this.agent.localPlayer)
								{
									this.gc.ScreenBump(2f, 10, this.agent);
								}
								if (text != invItem.invItemName)
								{
									this.StopLoopingSounds();
								}
								if (this.gc.audioHandler.IsPlaying(this.agent, "GhostGibberEnd"))
								{
									this.gc.audioHandler.Stop(this.agent, "GhostGibberEnd");
								}
								if (!this.gc.audioHandler.IsPlaying(this.agent, "GhostGibberFire") && !this.gc.audioHandler.IsPlaying(this.agent, "GhostGibberLoop"))
								{
									this.gc.audioHandler.Play(this.agent, "GhostGibberFire");
								}
								this.agent.StartCoroutine(this.agent.StartedFire(bullet6.bulletType));
								if (this.gc.multiplayerMode && this.gc.serverPlayer && this.agent.localPlayer)
								{
									this.agent.objectMult.CallRpcStartedFireGhostBlaster();
								}
								this.gc.alienFX.FireGun(this.agent);
								this.gc.playerControl.Vibrate(this.agent.isPlayer, 0.1f, 0.075f);
							}
						}
					}
					else if (invItemName == "TranquilizerGun")
					{
						bullet = this.spawnBullet(bulletStatus.Tranquilizer, invItem, bulletNetID, false);
						this.SetWeaponCooldown(0.39f, invItem);
						this.SubtractBullets(1, invItem);
						if (this.agent.isPlayer > 0 && this.agent.localPlayer)
						{
							this.gc.ScreenBump(2f, 10, this.agent);
						}
						this.gc.audioHandler.Play(this.agent, "TranquilizerFire");
						this.gc.alienFX.FireGun(this.agent);
						this.gc.playerControl.Vibrate(this.agent.isPlayer, 0.1f, 0.075f);
					}
				}
				else if (invItemName == "FireExtinguisher")
				{
					Bullet bullet7 = this.spawnBullet(bulletStatus.FireExtinguisher, invItem, bulletNetID, false);
					bullet = bullet7;
					this.SetWeaponCooldown(0.05f, invItem);
					this.SubtractBullets(1, invItem);
					if (!invItem.contents.Contains("Silencer") && !silenced && this.gc.serverPlayer)
					{
						this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 2f, null, null, this.agent);
					}
					if (this.agent.isPlayer > 0 && this.agent.localPlayer)
					{
						this.gc.ScreenBump(2f, 10, this.agent);
					}
					float num2 = 1f;
					if (this.gc.debugMode)
					{
						num2 *= 0.8f;
					}
					else
					{
						num2 *= this.gc.SFXVolume / 100f;
					}
					if (text != invItem.invItemName)
					{
						this.StopLoopingSounds();
					}
					if (this.gc.audioHandler.IsPlaying(this.agent, "FireExtinguisherEnd"))
					{
						this.gc.audioHandler.Stop(this.agent, "FireExtinguisherEnd");
					}
					if (!this.gc.audioHandler.IsPlaying(this.agent, "FireExtinguisherFire") && !this.gc.audioHandler.IsPlaying(this.agent, "FireExtinguisherLoop"))
					{
						this.gc.audioHandler.Play(this.agent, "FireExtinguisherFire");
					}
					this.agent.StartCoroutine(this.agent.StartedFire(bullet7.bulletType));
					this.gc.alienFX.FireGun(this.agent);
					this.gc.playerControl.Vibrate(this.agent.isPlayer, 0.1f, 0.075f);
				}
			}
			if (invItem.gunKnockback != 0 && bullet != null && (this.agent.statusEffects.hasTrait("KnockbackMore") || invItem.gunKnockback >= 30) && !this.agent.statusEffects.hasTrait("KnockbackLess") && !this.agent.statusEffects.hasTrait("KnockbackLess2"))
			{
				Quaternion quaternion = default(Quaternion);
				quaternion.eulerAngles = new Vector3(bullet.tr.eulerAngles.x, bullet.tr.eulerAngles.y, bullet.tr.eulerAngles.z + 270f);
				this.agent.movement.KnockBackBullet(quaternion, (float)invItem.gunKnockback, true, null);
			}
			this.gunContainerAnim.Play("", -1, 0f);
			if (invItem.invItemName == "OilContainer")
			{
				if (!this.firstShotCompleted)
				{
					this.gunContainerAnim.Play("Item-Push");
				}
				else
				{
					this.gunContainerAnim.Play("Item-Push-2");
				}
			}
			else if (invItem.invItemName == "WaterCannon")
			{
				if (!this.firstShotCompleted)
				{
					this.gunContainerAnim.Play("GunForward-1");
				}
				else
				{
					this.gunContainerAnim.Play("GunForward-2");
				}
			}
			else if (invItem.invItemName == "LaserGun")
			{
				this.gunContainerAnim.Play("Gun-Shoot-Forward");
			}
			else
			{
				this.gunContainerAnim.Play("Gun-Shoot", -1, 0f);
			}
			this.shootAnimPlaying = true;
			if (this.agent.statusEffects.hasTrait("GunKnockback"))
			{
				this.agent.movement.KnockBack(this.go, 300f, null);
			}
			if (this.agent.isPlayer > 0 && this.agent.localPlayer && !invItem.Categories.Contains("NotRealWeapons"))
			{
				this.gc.stats.AddToStat(this.agent, "GunsUsed", true);
			}
		}
		if (!this.firstShotCompleted)
		{
			this.firstShotCompleted = true;
		}
	}

	public void StopLoopingSounds()
	{
		this.gc.audioHandler.Fade(this.agent, "FlamethrowerFire");
		this.gc.audioHandler.Fade(this.agent, "FlamethrowerLoop");
		this.gc.audioHandler.Fade(this.agent, "GhostGibberFire");
		this.gc.audioHandler.Fade(this.agent, "GhostGibberLoop");
		this.gc.audioHandler.Fade(this.agent, "LeafBlowerFire");
		this.gc.audioHandler.Fade(this.agent, "LeafBlowerLoop");
		this.gc.audioHandler.Fade(this.agent, "FireExtinguisherFire");
		this.gc.audioHandler.Fade(this.agent, "FireExtinguisherLoop");
		this.gc.audioHandler.Fade(this.agent, "WaterCannonFire");
		this.gc.audioHandler.Fade(this.agent, "WaterCannonLoop");
		this.gc.audioHandler.Fade(this.agent, "ResearchGunFire");
		this.gc.audioHandler.Fade(this.agent, "ResearchGunLoop");
	}

	public void stopShootAnim()
	{
		this.shootAnimPlaying = false;
	}

	public void ShowGun(InvItem myGun)
	{
		if (!this.meshRenderer.enabled)
		{
			bool flag = false;
			bool flag2 = false;
			if (this.agent.inventory.equippedSpecialAbility != null && this.agent.inventory.equippedSpecialAbility.specialMeleeTexture)
			{
				if (!this.didSetArm2SpriteSpecial)
				{
					this.arm2Sprite.SetSprite(this.arm2Sprite.GetSpriteIdByName(this.agent.inventory.equippedSpecialAbility.invItemName + "Melee2"));
					this.didSetArm2SpriteSpecial = true;
				}
				if (this.arm2Sprite.color != Color.white)
				{
					this.arm2Sprite.color = Color.white;
				}
			}
			if (myGun.invItemName == "WaterCannon")
			{
				this.meshRenderer.enabled = true;
				this.meshRendererArm1.enabled = false;
				this.meshRendererArm2.enabled = true;
				flag = true;
				this.usingSpecialGun = true;
			}
			else if (myGun.invItemName == "LaserGun")
			{
				this.meshRenderer.enabled = true;
				this.meshRendererArm1.enabled = false;
				this.meshRendererArm2.enabled = true;
				flag2 = true;
				this.usingSpecialGun = true;
			}
			else
			{
				this.meshRenderer.enabled = true;
				this.meshRendererArm1.enabled = true;
				this.meshRendererArm2.enabled = true;
			}
			this.gunAnim.enabled = true;
			this.gunContainerAnim.enabled = true;
			Color32 color = this.agent.agentHitboxScript.arm1.color;
			if (!flag && !flag2)
			{
				this.agent.agentHitboxScript.arm1.color = new Color32(color.r, color.g, color.b, 0);
			}
			color = this.agent.agentHitboxScript.arm2.color;
			this.agent.agentHitboxScript.arm2.color = new Color32(color.r, color.g, color.b, 0);
			if (flag || flag2)
			{
				this.gunSprite.SetSprite(this.gunSprite.GetSpriteIdByName("Clear"));
			}
			else
			{
				this.gunSprite.SetSprite(this.gunSprite.GetSpriteIdByName(this.agent.inventory.equippedWeapon.invItemName));
			}
		}
		this.visibleTime = 4f;
		this.visibleGun = this.agent.inventory.equippedWeapon;
	}

	public void HideGun()
	{
		if (this.meshRenderer.enabled)
		{
			this.meshRenderer.enabled = false;
			this.meshRendererArm1.enabled = false;
			this.meshRendererArm2.enabled = false;
			this.gunAnim.enabled = false;
			this.gunContainerAnim.enabled = false;
			this.usingSpecialGun = false;
			if (this.agent.invisible || this.agent.rogueVisionInvisible)
			{
				Color32 color = this.agent.agentHitboxScript.arm1.color;
				Color32 color2 = this.agent.agentHitboxScript.leg1.color;
				this.agent.agentHitboxScript.arm1.color = new Color32(color.r, color.g, color.b, color2.a);
				color = this.agent.agentHitboxScript.arm2.color;
				this.agent.agentHitboxScript.arm2.color = new Color32(color.r, color.g, color.b, color2.a);
			}
			else
			{
				Color32 color3 = this.agent.agentHitboxScript.arm1.color;
				this.agent.agentHitboxScript.arm1.color = new Color32(color3.r, color3.g, color3.b, byte.MaxValue);
				color3 = this.agent.agentHitboxScript.arm2.color;
				this.agent.agentHitboxScript.arm2.color = new Color32(color3.r, color3.g, color3.b, byte.MaxValue);
			}
			if (this.agent.isPlayer > 0 && this.gc.loadCompleteReally && !this.agent.outOfControl && !this.agent.frozen && !this.agent.underBox && !this.noRotate)
			{
				this.agent.tr.rotation = Quaternion.Euler(0f, 0f, this.gunContainerTr.eulerAngles.z);
			}
		}
		this.visibleTime = 0f;
		this.visibleGun = null;
	}

	public float FindWeaponAngleGamepad()
	{
		float num = 0.19f;
		if (this.gc.switchVersion)
		{
			num = 0.22f;
		}
		float num2 = this.gc.playerControl.heldAxisX[this.agent.isPlayer - 1];
		float num3 = this.gc.playerControl.heldAxisY[this.agent.isPlayer - 1];
		Vector2 vector = new Vector2(num2, num3);
		if (vector.magnitude < num)
		{
			vector = Vector2.zero;
		}
		else
		{
			vector = vector.normalized * ((vector.magnitude - num) / (1f - num));
		}
		if (this.agent.statusEffects.hasStatusEffect("Confused"))
		{
			vector = new Vector2(-vector.x, -vector.y);
		}
		float num4 = Mathf.Atan2(vector.x, vector.y);
		if (vector.magnitude >= num)
		{
			return -num4 * 57.29578f + 90f;
		}
		return this.agent.tr.eulerAngles.z;
	}

	public IEnumerator CheckAttackDelay()
	{
		yield return new WaitForSeconds(0.3f);
		this.CheckAttack(false);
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
			if (((this.mainGUI.overInterface || this.worldSpaceGUI.overInterface) && this.agent.controllerType == "Keyboard") || this.mainGUI.showingTarget || this.worldSpaceGUI.openedObjectButtons || this.worldSpaceGUI.preventClicks || this.mainGUI.showingInterface || this.mainGUI.preventClicks || this.mainGUI.invInterface.thrownItem != null || this.mainGUI.invInterface.draggedInvItem != null || this.agent.isOperating)
			{
				flag = false;
			}
		}
		else if (this.agent.oma.mindControlled && this.agent.mindControlAgent.localPlayer)
		{
			Agent mindControlAgent = this.agent.mindControlAgent;
			if (((mindControlAgent.mainGUI.overInterface || mindControlAgent.worldSpaceGUI.overInterface) && mindControlAgent.controllerType == "Keyboard") || mindControlAgent.mainGUI.showingTarget || mindControlAgent.worldSpaceGUI.openedObjectButtons || this.worldSpaceGUI.preventClicks || mindControlAgent.mainGUI.showingInterface || mindControlAgent.mainGUI.preventClicks || mindControlAgent.mainGUI.invInterface.thrownItem != null || mindControlAgent.mainGUI.invInterface.draggedInvItem != null || mindControlAgent.isOperating)
			{
				flag = false;
			}
		}
		if (flag && invItem != null && !this.agent.dead && this.agent.weaponCooldown <= 0f && (!this.gc.mainGUI.menuGUI.onMenu || this.gc.multiplayerMode) && !((Time.timeScale == 0f) & (this.gc.freezeFrame == -1f)) && !this.agent.melee.meshRendererMelee.enabled)
		{
			if (invItem.itemType == "WeaponProjectile")
			{
				this.Shoot(specialAbility, false, false);
				if (!this.agent.oma.superSpecialAbility && !this.agent.statusEffects.hasTrait("FailedAttacksDontEndCamouflage"))
				{
					this.agent.statusEffects.RemoveInvisibleLimited();
				}
			}
			else if (invItem.itemType == "WeaponThrown")
			{
				try
				{
					this.agent.inventory.ThrowWeapon(true, specialAbility, 0f, "");
				}
				catch
				{
					this.agent.inventory.EquipWeapon(this.agent.inventory.fist, false);
				}
				if (!this.agent.oma.superSpecialAbility && !this.agent.statusEffects.hasTrait("FailedAttacksDontEndCamouflage"))
				{
					this.agent.statusEffects.RemoveInvisibleLimited();
				}
			}
			this.agent.statusEffects.ExitBox(false);
		}
		if (this.gc.mainGUI.menuGUI.onMenu || ((Time.timeScale == 0f) & (this.gc.freezeFrame == -1f)) || (this.agent.isPlayer > 0 && this.agent.mainGUI.showingTarget) || this.agent.dead)
		{
			flag = false;
		}
		return flag;
	}

	public void ThrowItem()
	{
		if (this.mainGUI.invInterface.thrownItem != null && !this.mainGUI.overInterface && !this.worldSpaceGUI.overInterface && !this.mainGUI.showingTarget && !this.worldSpaceGUI.openedObjectButtons && !this.worldSpaceGUI.preventClicks && !this.mainGUI.showingInterface && !this.mainGUI.preventClicks && !this.agent.dead && this.agent.weaponCooldown <= 0f && (!this.gc.mainGUI.menuGUI.onMenu || this.gc.multiplayerMode) && !((Time.timeScale == 0f) & (this.gc.freezeFrame == -1f)) && !this.agent.melee.meshRendererMelee.enabled && !this.agent.isOperating)
		{
			InvItem thrownItem = this.mainGUI.invInterface.thrownItem;
			if ((!thrownItem.stackable && !thrownItem.stackableContents) || thrownItem.itemType == "WeaponProjectile" || thrownItem.itemType == "WeaponMelee")
			{
				this.agent.inventory.ThrowItem(thrownItem, false);
				this.agent.inventory.DestroyItem(thrownItem);
			}
			else
			{
				this.agent.inventory.ThrowItem(thrownItem, true);
			}
			this.mainGUI.invInterface.justThrewItem = true;
		}
	}

	public void TargetObject()
	{
		if (this.agent.localPlayer && this.mainGUI.showingTarget)
		{
			try
			{
				string[] array = new string[26];
				array[0] = "TargetObject: ";
				int num = 1;
				Agent agent = this.agent;
				array[num] = ((agent != null) ? agent.ToString() : null);
				array[2] = " - ";
				array[3] = this.mainGUI.overInterface.ToString();
				array[4] = " - ";
				array[5] = this.worldSpaceGUI.overInterface.ToString();
				array[6] = " - ";
				array[7] = this.worldSpaceGUI.openedObjectButtons.ToString();
				array[8] = " - ";
				array[9] = this.worldSpaceGUI.preventClicks.ToString();
				array[10] = " - ";
				array[11] = this.mainGUI.showingInterface.ToString();
				array[12] = " - ";
				array[13] = this.mainGUI.preventClicks.ToString();
				array[14] = " - ";
				array[15] = this.agent.weaponCooldown.ToString();
				array[16] = " - ";
				array[17] = this.agent.melee.meshRendererMelee.enabled.ToString();
				array[18] = " - ";
				array[19] = this.agent.isOperating.ToString();
				array[20] = " - ";
				int num2 = 21;
				PlayfieldObject playfieldObject = this.agent.target.playfieldObject;
				array[num2] = ((playfieldObject != null) ? playfieldObject.ToString() : null);
				array[22] = " - ";
				int num3 = 23;
				PlayfieldObject targetObject = this.mainGUI.targetObject;
				array[num3] = ((targetObject != null) ? targetObject.ToString() : null);
				array[24] = " - ";
				int num4 = 25;
				InvItem targetItem = this.mainGUI.targetItem;
				array[num4] = ((targetItem != null) ? targetItem.ToString() : null);
				Debug.Log(string.Concat(array));
			}
			catch
			{
			}
		}
		bool flag = false;
		if (this.agent.controllerType == "Keyboard" && (this.mainGUI.overInterface || this.worldSpaceGUI.overInterface || this.mainGUI.showingInterface || this.mainGUI.preventClicks || this.worldSpaceGUI.openedObjectButtons || this.worldSpaceGUI.preventClicks))
		{
			flag = true;
		}
		if (this.mainGUI.showingTarget && !flag && !this.agent.dead && this.agent.weaponCooldown <= 0f && !this.gc.mainGUI.menuGUI.onMenu && !((Time.timeScale == 0f) & (this.gc.freezeFrame == -1f)) && !this.agent.melee.meshRendererMelee.enabled && !this.agent.isOperating)
		{
			if (this.agent.target != null)
			{
				if (this.agent.target.playfieldObject != null)
				{
					if (this.mainGUI.targetObject != null)
					{
						if (!this.mainGUI.targetObject.TargetObject(this.agent.target.playfieldObject, "Combine"))
						{
							this.gc.audioHandler.Play(this.agent, "CantDo");
							return;
						}
					}
					else if (this.mainGUI.targetItem != null && !this.mainGUI.targetItem.TargetObject(this.agent.target.playfieldObject, "Combine"))
					{
						this.gc.audioHandler.Play(this.agent, "CantDo");
						return;
					}
				}
				else if (this.agent.mainGUI.invInterface.cursorTextBackgroundImage2.color != this.agent.mainGUI.invInterface.backgroundColorGreen)
				{
					this.gc.audioHandler.Play(this.agent, "CantDo");
					return;
				}
			}
			else
			{
				this.gc.audioHandler.Play(this.agent, "CantDo");
			}
		}
	}

	public void GunUpdate()
	{
		bool flag = false;
		bool flag2 = false;
		this.pressedFire = false;
		this.heldFire = false;
		bool flag3 = this.agent.oma._dead;
		if (!this.gc.serverPlayer)
		{
			flag3 = this.agent.dead;
		}
		if (this.agent.isPlayer > 0 && this.agent.localPlayer)
		{
			if (this.gc.playerControl.keyCheck(buttonType.Attack, this.agent) && !this.agent.ghost)
			{
				flag = true;
				this.holdingAttack = false;
				this.pressedFire = true;
				if (this.agent.inventory.equippedWeapon.rapidFire && this.mainGUI.invInterface.thrownItem == null && !this.mainGUI.invInterface.justThrewItem)
				{
					this.holdingAttack = true;
				}
			}
			else if (this.gc.playerControl.releasedAttack[this.agent.isPlayer - 1])
			{
				this.holdingAttack = false;
				this.mainGUI.invInterface.justThrewItem = false;
			}
			else if (this.agent.inventory.equippedWeapon != null && this.agent.inventory.equippedWeapon.rapidFire && this.holdingAttack && !this.mainGUI.showingTarget && this.gc.playerControl.keyCheckHeld(buttonType.Attack, this.agent))
			{
				this.heldFire = true;
				flag = true;
			}
			if (this.agent.agentInvDatabase.equippedSpecialAbility != null && this.agent.agentInvDatabase.equippedSpecialAbility.isWeapon)
			{
				if (this.gc.playerControl.keyCheck(buttonType.SpecialAbility, this.agent) && !this.agent.ghost)
				{
					if (this.agent.agentInvDatabase.equippedSpecialAbility.invItemCount == 0 && this.agent.agentInvDatabase.equippedSpecialAbility.weaponCode == weaponType.WeaponProjectile)
					{
						if (((!this.mainGUI.overInterface && !this.worldSpaceGUI.overInterface) || !(this.agent.controllerType == "Keyboard")) && !this.mainGUI.showingTarget && !this.worldSpaceGUI.openedObjectButtons && !this.worldSpaceGUI.preventClicks && !this.mainGUI.showingInterface && !this.mainGUI.preventClicks && this.mainGUI.invInterface.thrownItem == null && this.mainGUI.invInterface.draggedInvItem == null && !this.agent.isOperating && !this.agent.dead && (!this.gc.mainGUI.menuGUI.onMenu || this.gc.multiplayerMode) && !((Time.timeScale == 0f) & (this.gc.freezeFrame == -1f)))
						{
							this.gc.audioHandler.Play(this.agent, "LaserGunFireEmpty");
						}
					}
					else
					{
						flag = true;
						this.holdingAttackSpecial = false;
						flag2 = true;
						if (this.agent.agentInvDatabase.equippedSpecialAbility.rapidFire)
						{
							this.holdingAttackSpecial = true;
						}
					}
				}
				else if (this.gc.playerControl.releasedSpecialAbility[this.agent.isPlayer - 1])
				{
					if (this.holdingAttackSpecial)
					{
						this.holdingAttackSpecial = false;
						if (this.mostRecentGunUsed != "LaserGun")
						{
							this.HideGun();
						}
					}
				}
				else if (this.agent.agentInvDatabase.equippedSpecialAbility.rapidFire && this.holdingAttackSpecial && !this.mainGUI.showingTarget && this.agent.agentInvDatabase.equippedSpecialAbility.invItemCount > 0 && this.gc.playerControl.keyCheckHeld(buttonType.SpecialAbility, this.agent))
				{
					this.heldFire = true;
					flag2 = true;
					flag = true;
				}
			}
			if (this.thrownItemTarget != null)
			{
				if (this.agent.inventory.equippedWeapon.weaponCode == weaponType.WeaponThrown && !this.agent.mainGUI.showingTarget && this.agent.controllerType == "Keyboard" && !flag3 && !this.gc.cinematic && !this.gc.menuGUI.onMenu && Time.timeScale != 0f)
				{
					if (!this.agent.mainGUI.showingInterface && (float)this.agent.inventory.equippedWeapon.throwDistance < Vector2.Distance(this.agent.tr.position, this.mainGUI.agent.agentCamera.actualCamera.ScreenCamera.ScreenToWorldPoint(Input.mousePosition)))
					{
						this.thrownItemTarget.SetActive(true);
						this.thrownItemTargetTr.position = this.agent.tr.position;
						this.thrownItemTargetMovement.RotateToMouseTr(this.mainGUI.agent.agentCamera.actualCamera);
						this.thrownItemTargetMovement.MoveForwardTransform((float)this.agent.inventory.equippedWeapon.throwDistance);
						this.thrownItemTargetTr.eulerAngles = Vector3.zero;
					}
					else if (this.thrownItemTarget.activeSelf)
					{
						this.thrownItemTarget.SetActive(false);
					}
				}
				else if (this.thrownItemTarget.activeSelf)
				{
					this.thrownItemTarget.SetActive(false);
				}
			}
			if (this.agent.stomping || this.agent.stomping2)
			{
				flag = false;
			}
		}
		if (this.gc.multiplayerMode && !this.agent.localPlayer && this.visibleTime < 3.94f && this.gunAnim.enabled && this.usingSpecialGun && this.mostRecentGunUsed != "LaserGun")
		{
			this.HideGun();
		}
		if (this.dontAttackOneFrame)
		{
			flag = false;
		}
		if (this.agent.mindControlling && this.agent.localPlayer)
		{
			bool flag4 = false;
			bool flag5 = false;
			bool flag6 = false;
			if (this.gc.playerControl.keyCheck(buttonType.Attack, this.agent))
			{
				flag4 = true;
				flag5 = true;
			}
			else if (this.gc.playerControl.keyCheckHeld(buttonType.Attack, this.agent))
			{
				flag4 = true;
				flag6 = true;
			}
			if (flag4)
			{
				for (int i = 0; i < this.gc.agentList.Count; i++)
				{
					Agent agent = this.gc.agentList[i];
					if (agent.oma.mindControlled && agent.mindControlAgent == this.agent && !agent.relationships.MindControlPause())
					{
						InvItem equippedWeapon = agent.inventory.equippedWeapon;
						if (flag5 || (flag6 && agent.inventory.equippedWeapon.rapidFire))
						{
							if (equippedWeapon.weaponCode == weaponType.WeaponMelee)
							{
								agent.melee.CheckAttack(false);
							}
							else if (equippedWeapon.weaponCode == weaponType.WeaponProjectile)
							{
								agent.gun.CheckAttack(false);
							}
							else if (equippedWeapon.weaponCode == weaponType.WeaponThrown)
							{
								agent.gun.CheckAttack(false);
							}
						}
					}
				}
			}
		}
		if (flag)
		{
			if (!flag2)
			{
				if (!this.agent.mindControlling)
				{
					this.CheckAttack(false);
					if (!this.justSwitchedWeapon)
					{
						this.agent.melee.CheckAttack(false);
					}
				}
			}
			else
			{
				this.CheckAttack(true);
				if (!this.justSwitchedWeapon && this.agent.statusEffects.CanSpecialAttack(true) != null)
				{
					this.agent.melee.CheckAttack(true);
				}
			}
			this.justSwitchedWeapon = false;
			if (this.mainGUI.invInterface.thrownItem != null)
			{
				this.ThrowItem();
			}
			if (this.agent.target != null)
			{
				this.TargetObject();
			}
		}
		if (this.agent.weaponCooldown > 0f)
		{
			this.agent.weaponCooldown -= Time.deltaTime;
		}
		if ((this.agent.isPlayer == 0 || this.agent.outOfControl) && this.visibleGun == null && !flag3)
		{
			InvItem equippedWeapon2 = this.agent.inventory.equippedWeapon;
		}
		if (this.visibleTime > 0f)
		{
			this.visibleTime -= Time.deltaTime;
			if (this.visibleTime <= 0f || this.agent.inventory.equippedWeapon != this.visibleGun || ((this.agent.isPlayer == 0 || this.agent.outOfControl) && this.agent.mostRecentGoalCode != goalType.Battle && this.agent.mostRecentGoalCode != goalType.Flee && this.agent.mostRecentGoalCode != goalType.RobotFollow && !this.agent.oma.mindControlled))
			{
				this.HideGun();
			}
		}
		if (this.agent.target != null && this.agent.controllerType != "Keyboard")
		{
			this.mainGUI.invInterface.TargetAnywhere(this.agent.target.tr.position, flag);
		}
		if (!this.agent.ghost && this.agent.controllerType != "Keyboard" && !this.mainGUI.showingInterface)
		{
			if (this.mainGUI.invInterface.thrownItem != null && this.gc.playerControl.keyCheck(buttonType.Interact, this.agent))
			{
				this.ThrowItem();
			}
			if (this.agent.target != null && !this.agent.mainGUI.showingInterface && this.gc.playerControl.keyCheck(buttonType.Interact, this.agent) && !this.agent.mainGUI.justClosedInventory && !this.agent.worldSpaceGUI.justClosedObjectButtons)
			{
				this.TargetObject();
				this.mainGUI.invInterface.TargetAnywhere(this.agent.target.tr.position, true);
			}
		}
		if (this.timeSinceLastExtendedFire < 5f)
		{
			this.timeSinceLastExtendedFire += Time.deltaTime;
		}
		if (this.timeSinceLastBulletSpawn < 1f)
		{
			this.timeSinceLastBulletSpawn += Time.deltaTime;
		}
		if (this.fleeingAndCanFire > 0f)
		{
			this.fleeingAndCanFire -= Time.deltaTime;
		}
	}

	public void GunLateUpdate()
	{
		if (this.agent.objectMultAgent._dead)
		{
			base.enabled = false;
		}
		else if (this.agent.brain.active && this.meshRenderer.enabled && Time.timeScale != 0f)
		{
			this.AimGun();
			Vector3 eulerAngles = this.tr.eulerAngles;
			Vector3 position = this.tr.position;
			if (eulerAngles.z >= 22.5f && eulerAngles.z < 157.5f)
			{
				this.tr.position = new Vector3(position.x, position.y, this.agent.objectSprite.tr.position.z + 0.0001f);
			}
			else
			{
				this.tr.position = new Vector3(position.x, position.y, this.agent.objectSprite.tr.position.z - 0.0001f);
			}
		}
		this.dontAttackOneFrame = false;
	}
}
