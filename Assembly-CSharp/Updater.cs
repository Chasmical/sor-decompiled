using System;
using System.Collections.Generic;
using UnityEngine;

public class Updater : MonoBehaviour
{
	private GameController gc;

	private void Awake()
	{
		this.gc = GameController.gameController;
	}

	public void FixedUpdate()
	{
		this.FixedUpdateAgents();
		this.FixedUpdateOther();
	}

	public void FixedUpdateAgents()
	{
		List<Agent> agentList = this.gc.agentList;
		for (int i = 0; i < agentList.Count; i++)
		{
			Agent agent = agentList[i];
			if (agent.brain.active || (agent.dead && agent.deadTime < 5f && !agent.ghost))
			{
				agent.AgentFixedUpdate();
				agent.combat.FixedUpdateCombat();
			}
		}
	}

	public void FixedUpdateOther()
	{
		List<SoundHelper> soundHelperList = this.gc.soundHelperList;
		for (int i = 0; i < soundHelperList.Count; i++)
		{
			SoundHelper soundHelper = soundHelperList[i];
			soundHelperList[i].FixedUpdateSoundHelper();
		}
	}

	private void Update()
	{
		this.UpdateAgents();
		this.UpdateObjectReals();
		this.UpdateItems();
		this.UpdateOther();
		this.UpdateInterface();
	}

	public void UpdateAgents()
	{
		List<Agent> agentList = this.gc.agentList;
		for (int i = 0; i < agentList.Count; i++)
		{
			Agent agent = agentList[i];
			agent.AgentOnCamera();
			if (agent.onCamera && !agent.wasOnCamera)
			{
				agent.wasOnCamera = true;
				agent.agentSpriteAnimator.enabled = true;
				agent.gun.gunAnim.enabled = true;
				agent.gun.gunContainerAnim.enabled = true;
				agent.melee.meleeContainerAnim.enabled = true;
				agent.agentHitboxScript.headAnim.enabled = true;
				agent.agentHitboxScript.bodyAnim.enabled = true;
				agent.agentHitboxScript.armsAnim.enabled = true;
				agent.agentHitboxScript.legsAnim.enabled = true;
				agent.agentHitboxScript.wholeBodyAnim.enabled = true;
			}
			else if (!agent.onCamera && agent.wasOnCamera)
			{
				agent.wasOnCamera = false;
				agent.agentSpriteAnimator.enabled = false;
				agent.gun.gunAnim.enabled = false;
				agent.gun.gunContainerAnim.enabled = false;
				agent.melee.meleeContainerAnim.enabled = true;
				agent.agentHitboxScript.headAnim.enabled = false;
				agent.agentHitboxScript.bodyAnim.enabled = false;
				agent.agentHitboxScript.armsAnim.enabled = false;
				agent.agentHitboxScript.legsAnim.enabled = false;
				agent.agentHitboxScript.wholeBodyAnim.enabled = false;
			}
			agent.statusEffects.StatusEffectsUpdate();
			if (agent.brain.active || agent.dead)
			{
				agent.AgentUpdate();
				if (this.gc.loadComplete && !agent.objectMultExtra.notReadyToEnterLevel)
				{
					agent.melee.meleeHitbox.MeleeHitboxUpdate();
				}
			}
			if (agent.brain.active)
			{
				agent.relationships.UpdateRelationships();
				if (this.gc.loadComplete && !agent.objectMultExtra.notReadyToEnterLevel)
				{
					agent.gun.GunUpdate();
				}
				if (agent.isPlayer == 0 && !agent.objectAgent)
				{
					agent.pathfindingAI.UpdatePathfindingAI();
				}
				agent.combat.UpdateCombat();
				agent.goalDetails.UpdateGoalDetails();
			}
			if (agent.agentHealthBarIsActive)
			{
				agent.agentHealthBar.UpdateAgentHealthBar();
			}
			if ((agent.onCamera || agent.agentHitboxScript.mustRefresh) && !agent.objectAgent)
			{
				agent.agentHitboxScript.UpdateAnim();
			}
			if (agent.hasDanger)
			{
				try
				{
					this.DangerChecks(agent);
				}
				catch
				{
					Debug.LogError("Problem Checking Danger: " + agent);
				}
			}
			if (this.gc.multiplayerMode)
			{
				agent.objectMult.UpdateObjectMult();
				agent.objectMultPlayfield.UpdateObjectMultPlayfield();
			}
		}
	}

	public void DangerChecks(Agent myAgent)
	{
		if (!myAgent.dangerWasEnabled)
		{
			if (myAgent.brain.active)
			{
				myAgent.danger.myCollider.enabled = true;
				myAgent.dangerWasEnabled = true;
			}
		}
		else if (myAgent.dangerWasEnabled && !myAgent.brain.active)
		{
			myAgent.danger.myCollider.enabled = false;
			myAgent.dangerWasEnabled = false;
		}
	}

	public void Part1(ObjectReal myObjectReal)
	{
		myObjectReal.ObjectRealOnCamera();
	}

	public void Part2(ObjectReal myObjectReal)
	{
		if (myObjectReal.hasAnimator)
		{
			if (myObjectReal.onCamera && !myObjectReal.wasOnCamera)
			{
				myObjectReal.wasOnCamera = true;
				myObjectReal.animator.enabled = true;
			}
			else if (!myObjectReal.onCamera && myObjectReal.wasOnCamera)
			{
				myObjectReal.wasOnCamera = false;
				myObjectReal.animator.enabled = false;
			}
		}
	}

	public void Part3(ObjectReal myObjectReal)
	{
		myObjectReal.ObjectUpdate();
	}

	public void Part4(ObjectReal myObjectReal)
	{
		if (this.gc.multiplayerMode && !myObjectReal.notRealObject)
		{
			myObjectReal.objectMultPlayfield.UpdateObjectMultPlayfield();
		}
	}

	public void UpdateObjectReals()
	{
		List<ObjectReal> objectRealListActive = this.gc.objectRealListActive;
		for (int i = 0; i < objectRealListActive.Count; i++)
		{
			objectRealListActive[i].ObjectRealOnCamera();
		}
		List<ObjectReal> objectRealListAnimator = this.gc.objectRealListAnimator;
		for (int j = 0; j < objectRealListAnimator.Count; j++)
		{
			ObjectReal objectReal = objectRealListAnimator[j];
			if (objectReal.hasAnimator)
			{
				if (objectReal.onCamera && !objectReal.wasOnCamera)
				{
					objectReal.wasOnCamera = true;
					objectReal.animator.enabled = true;
				}
				else if (!objectReal.onCamera && objectReal.wasOnCamera)
				{
					objectReal.wasOnCamera = false;
					objectReal.animator.enabled = false;
				}
			}
		}
		List<ObjectReal> objectRealListUpdate = this.gc.objectRealListUpdate;
		for (int k = 0; k < objectRealListUpdate.Count; k++)
		{
			objectRealListUpdate[k].ObjectUpdate();
		}
		if (this.gc.multiplayerMode)
		{
			List<ObjectReal> objectRealList = this.gc.objectRealList;
			for (int l = 0; l < objectRealList.Count; l++)
			{
				ObjectReal objectReal2 = objectRealList[l];
				if (!objectReal2.notRealObject)
				{
					objectReal2.objectMultPlayfield.UpdateObjectMultPlayfield();
				}
			}
		}
	}

	public void UpdateItems()
	{
		List<Item> itemList = this.gc.itemList;
		for (int i = 0; i < itemList.Count; i++)
		{
			Item item = itemList[i];
			item.ItemOnCamera();
			item.UpdateItem();
			if (this.gc.multiplayerMode)
			{
				item.objectMultPlayfield.UpdateObjectMultPlayfield();
			}
		}
		List<Item> wreckageList = this.gc.wreckageList;
		for (int j = 0; j < wreckageList.Count; j++)
		{
			Item item2 = wreckageList[j];
			item2.ItemOnCamera();
			item2.UpdateItem();
		}
	}

	public void UpdateOther()
	{
		List<SoundHelper> soundHelperList = this.gc.soundHelperList;
		for (int i = 0; i < soundHelperList.Count; i++)
		{
			SoundHelper soundHelper = soundHelperList[i];
			soundHelper.UpdateSoundHelper();
		}
		List<Danger> dangerList = this.gc.dangerList;
		for (int j = 0; j < dangerList.Count; j++)
		{
			Danger danger = dangerList[j];
			danger.UpdateDanger();
		}
		List<Noise> noiseList = this.gc.noiseList;
		for (int k = 0; k < noiseList.Count; k++)
		{
			Noise noise = noiseList[k];
			noise.UpdateNoise();
		}
		List<Fire> firesList = this.gc.firesList;
		for (int l = 0; l < firesList.Count; l++)
		{
			firesList[l].UpdateFire();
		}
		List<Gas> gasesList = this.gc.gasesList;
		for (int m = 0; m < gasesList.Count; m++)
		{
			gasesList[m].UpdateGas();
		}
	}

	public void UpdateInterface()
	{
		List<Agent> playerAgentList = this.gc.playerAgentList;
		for (int i = 0; i < playerAgentList.Count; i++)
		{
			Agent agent = playerAgentList[i];
			if (agent.localPlayer)
			{
				agent.worldSpaceGUI.WorldSpaceGUIUpdate();
				agent.mainGUI.MainGUIUpdate();
				agent.interactionHelper.UpdateInteractionHelper();
				agent.healthBar.UpdateHealthBar();
				agent.skillBar.UpdateSkillBar();
			}
		}
		List<WeaponSelectImage> weaponSelectImageList = this.gc.weaponSelectImageList;
		for (int j = 0; j < weaponSelectImageList.Count; j++)
		{
			weaponSelectImageList[j].UpdateWeaponSelectImage();
		}
		this.gc.stats.UpdateStats();
		this.gc.fpsCounter.UpdateFPSCounter();
		this.gc.cinematics.CinematicsUpdate();
	}

	private void LateUpdate()
	{
		this.LateUpdateInterface();
		this.LateUpdateAgents();
		this.LateUpdateObjectReals();
		this.LateUpdateItems();
		this.LateUpdateOther();
	}

	public void LateUpdateAgents()
	{
		List<Agent> agentList = this.gc.agentList;
		for (int i = 0; i < agentList.Count; i++)
		{
			Agent agent = agentList[i];
			if (agent.tickEndDamage > 0)
			{
				agent.TickEndDamage();
			}
			if (agent.brain.active || agent.dead || agent.agentHitboxScript.mustRefresh)
			{
				agent.AgentLateUpdate();
			}
			if (agent.brain.active && this.gc.loadComplete && !agent.objectMultExtra.notReadyToEnterLevel)
			{
				agent.melee.MeleeLateUpdate();
				agent.gun.GunLateUpdate();
			}
			agent.combat.LateUpdateCombat();
			if (agent.agentHealthBarIsActive)
			{
				agent.agentHealthBar.LateUpdateAgentHealthBar();
			}
			if (agent.onCamera)
			{
				agent.objectSprite.LateUpdateObjectSprite();
			}
		}
	}

	public void LateUpdateObjectReals()
	{
		List<ObjectReal> objectRealList = this.gc.objectRealList;
		for (int i = 0; i < objectRealList.Count; i++)
		{
			ObjectReal objectReal = objectRealList[i];
			objectReal.ObjectLateUpdate();
			if (objectReal.tickEndDamage > 0)
			{
				objectReal.TickEndDamage();
			}
			if ((!objectReal.notRealObject && objectReal.onCamera) || objectReal.destroying)
			{
				objectReal.objectSprite.LateUpdateObjectSprite();
			}
		}
		List<ObjectSprite> extraObjectSprites = this.gc.extraObjectSprites;
		for (int j = 0; j < extraObjectSprites.Count; j++)
		{
			ObjectSprite objectSprite = extraObjectSprites[j];
			if (objectSprite.objectReal.onCamera)
			{
				objectSprite.LateUpdateObjectSprite();
			}
		}
	}

	public void LateUpdateItems()
	{
		List<Item> itemList = this.gc.itemList;
		for (int i = 0; i < itemList.Count; i++)
		{
			Item item = itemList[i];
			item.ItemLateUpdate();
			item.movement.LateUpdateMovement();
			if (item.onCamera)
			{
				item.objectSprite.LateUpdateObjectSprite();
			}
		}
		List<Item> wreckageList = this.gc.wreckageList;
		for (int j = 0; j < wreckageList.Count; j++)
		{
			Item item2 = wreckageList[j];
			item2.ItemLateUpdate();
			item2.movement.LateUpdateMovement();
			if (item2.onCamera && this.gc.serverPlayer)
			{
				item2.objectSprite.LateUpdateObjectSprite();
			}
		}
	}

	public void LateUpdateOther()
	{
		List<Bullet> bulletList = this.gc.bulletList;
		for (int i = 0; i < bulletList.Count; i++)
		{
			Bullet bullet = bulletList[i];
			bullet.LateUpdateBullet();
		}
		List<Gas> gasesList = this.gc.gasesList;
		for (int j = 0; j < gasesList.Count; j++)
		{
			gasesList[j].LateUpdateGas();
		}
	}

	public void LateUpdateInterface()
	{
		this.gc.audioHandler.AudioHandlerLateUpdate();
		this.gc.mouseCursorSet.LateUpdatMouseCursorSet();
		List<Agent> playerAgentList = this.gc.playerAgentList;
		for (int i = 0; i < playerAgentList.Count; i++)
		{
			Agent agent = playerAgentList[i];
			if (agent.localPlayer)
			{
				agent.worldSpaceGUI.WorldSpaceGUILateUpdate();
				agent.mainGUI.MainGUILateUpdate();
				if (this.gc.loadComplete)
				{
					agent.inventory.buffDisplay.LateUpdateBuffDisplay();
					agent.inventory.buffDisplay.weaponSlot.LateUpdateEquippedItemSlot();
					agent.inventory.buffDisplay.moneySlot.LateUpdateMoneySlot();
					int count = agent.inventory.buffDisplay.myArmors.Count;
					if (count > 0)
					{
						agent.inventory.buffDisplay.myArmors[0].LateUpdateEquippedItemSlot();
					}
					if (count > 1)
					{
						agent.inventory.buffDisplay.myArmors[1].LateUpdateEquippedItemSlot();
					}
					if (agent.inventory.buffDisplay.hasSpecialAbility)
					{
						agent.inventory.buffDisplay.specialAbilitySlot.LateUpdateEquippedItemSlot();
					}
				}
			}
		}
		List<WeaponSelectImage> weaponSelectImageList = this.gc.weaponSelectImageList;
		for (int j = 0; j < weaponSelectImageList.Count; j++)
		{
			weaponSelectImageList[j].LateUpdateWeaponSelectImage();
		}
	}
}
