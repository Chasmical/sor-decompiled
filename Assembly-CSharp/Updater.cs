using System;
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
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (agent.brain.active || (agent.dead && agent.deadTime < 5f && !agent.ghost))
			{
				agent.AgentFixedUpdate();
				agent.combat.FixedUpdateCombat();
			}
		}
	}

	public void FixedUpdateOther()
	{
		for (int i = 0; i < this.gc.soundHelperList.Count; i++)
		{
			if (this.gc.soundHelperList[i].fakeActive)
			{
				this.gc.soundHelperList[i].FixedUpdateSoundHelper();
			}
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
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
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

	public void UpdateObjectReals()
	{
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			ObjectReal objectReal = this.gc.objectRealList[i];
			objectReal.ObjectRealOnCamera();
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
			objectReal.ObjectUpdate();
			if (this.gc.multiplayerMode && !objectReal.notRealObject)
			{
				objectReal.objectMultPlayfield.UpdateObjectMultPlayfield();
			}
		}
	}

	public void UpdateItems()
	{
		for (int i = 0; i < this.gc.itemList.Count; i++)
		{
			Item item = this.gc.itemList[i];
			item.ItemOnCamera();
			item.UpdateItem();
			if (this.gc.multiplayerMode)
			{
				item.objectMultPlayfield.UpdateObjectMultPlayfield();
			}
		}
		for (int j = 0; j < this.gc.wreckageList.Count; j++)
		{
			Item item2 = this.gc.wreckageList[j];
			item2.ItemOnCamera();
			item2.UpdateItem();
		}
	}

	public void UpdateOther()
	{
		for (int i = 0; i < this.gc.particleEffectsList.Count; i++)
		{
			if (this.gc.particleEffectsList[i].fakeActive)
			{
				this.gc.particleEffectsList[i].UpdateParticleEffect();
			}
		}
		for (int j = 0; j < this.gc.soundHelperList.Count; j++)
		{
			if (this.gc.soundHelperList[j].fakeActive)
			{
				this.gc.soundHelperList[j].UpdateSoundHelper();
			}
		}
		for (int k = 0; k < this.gc.dangerList.Count; k++)
		{
			if (this.gc.dangerList[k].fakeActive)
			{
				this.gc.dangerList[k].UpdateDanger();
			}
		}
		for (int l = 0; l < this.gc.noiseList.Count; l++)
		{
			if (this.gc.noiseList[l].fakeActive)
			{
				this.gc.noiseList[l].UpdateNoise();
			}
		}
		for (int m = 0; m < this.gc.firesList.Count; m++)
		{
			this.gc.firesList[m].UpdateFire();
		}
		for (int n = 0; n < this.gc.gasesList.Count; n++)
		{
			this.gc.gasesList[n].UpdateGas();
		}
	}

	public void UpdateInterface()
	{
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			Agent agent = this.gc.playerAgentList[i];
			if (agent.localPlayer)
			{
				agent.worldSpaceGUI.WorldSpaceGUIUpdate();
				agent.mainGUI.MainGUIUpdate();
				agent.interactionHelper.UpdateInteractionHelper();
				agent.healthBar.UpdateHealthBar();
				agent.skillBar.UpdateSkillBar();
			}
		}
		for (int j = 0; j < this.gc.weaponSelectImageList.Count; j++)
		{
			this.gc.weaponSelectImageList[j].UpdateWeaponSelectImage();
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
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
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
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			ObjectReal objectReal = this.gc.objectRealList[i];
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
		for (int j = 0; j < this.gc.extraObjectSprites.Count; j++)
		{
			if (this.gc.extraObjectSprites[j].objectReal.onCamera)
			{
				this.gc.extraObjectSprites[j].LateUpdateObjectSprite();
			}
		}
	}

	public void LateUpdateItems()
	{
		for (int i = 0; i < this.gc.itemList.Count; i++)
		{
			Item item = this.gc.itemList[i];
			item.ItemLateUpdate();
			item.movement.LateUpdateMovement();
			if (item.onCamera)
			{
				item.objectSprite.LateUpdateObjectSprite();
			}
		}
		for (int j = 0; j < this.gc.wreckageList.Count; j++)
		{
			Item item2 = this.gc.wreckageList[j];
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
		for (int i = 0; i < this.gc.bulletList.Count; i++)
		{
			if (this.gc.bulletList[i].fakeActive)
			{
				this.gc.bulletList[i].LateUpdateBullet();
			}
		}
		for (int j = 0; j < this.gc.gasesList.Count; j++)
		{
			this.gc.gasesList[j].LateUpdateGas();
		}
	}

	public void LateUpdateInterface()
	{
		this.gc.audioHandler.AudioHandlerLateUpdate();
		this.gc.mouseCursorSet.LateUpdatMouseCursorSet();
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			Agent agent = this.gc.playerAgentList[i];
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
		for (int j = 0; j < this.gc.weaponSelectImageList.Count; j++)
		{
			this.gc.weaponSelectImageList[j].LateUpdateWeaponSelectImage();
		}
	}
}
