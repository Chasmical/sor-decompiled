using System;
using System.Collections.Generic;
using UnityEngine;

public class Updater : MonoBehaviour
{
	private GameController gc;

	private int timeToStartUpdating;

	private bool strrt;

	private int onCameraFrame;

	private void Awake()
	{
		this.gc = GameController.gameController;
	}

	public void FixedUpdate()
	{
		if (this.gc.levelTransitioning)
		{
			return;
		}
		this.FixedUpdateAgents();
	}

	public void FixedUpdateAgents()
	{
		List<Agent> agentFixedUpdateList = this.gc.agentFixedUpdateList;
		for (int i = 0; i < agentFixedUpdateList.Count; i++)
		{
			Agent agent = agentFixedUpdateList[i];
			if (!agent.objectAgent)
			{
				try
				{
					agent.AgentFixedUpdate();
					agent.combat.FixedUpdateCombat();
					agent.pathfindingAI.FixedUpdatePathfindingAI();
				}
				catch
				{
					Debug.LogError("Error in FixedUpdate Agents: " + agent);
				}
			}
		}
	}

	private void Update()
	{
		if (this.gc.levelTransitioning || this.gc.offlineGameStarting)
		{
			return;
		}
		this.UpdateAgents();
		this.UpdateObjectReals();
		this.UpdateItems();
		this.UpdateOther();
		this.UpdateInterface();
	}

	public void UpdateLightObstacles()
	{
		float x = this.gc.cameraScript.tr.position.x;
		float y = this.gc.cameraScript.tr.position.y;
		for (int i = 0; i < this.gc.lightObstacles.Count; i++)
		{
			GameObject gameObject = this.gc.lightObstacles[i];
			Vector2 vector = this.gc.lightObstaclePositions[i];
			if (vector.x > x - 15f && vector.x < x + 15f && vector.y > y - 12f && vector.y < y + 12f)
			{
				if (!gameObject.activeSelf)
				{
					this.gc.lightObstacles[i].SetActive(true);
				}
			}
			else if (gameObject.activeSelf)
			{
				this.gc.lightObstacles[i].SetActive(false);
			}
		}
	}

	public void UpdateAgents()
	{
		List<Agent> agentList = this.gc.agentList;
		if (this.onCameraFrame == 0)
		{
			this.onCameraFrame = 1;
		}
		else
		{
			this.onCameraFrame = 0;
		}
		for (int i = 0; i < agentList.Count; i++)
		{
			Agent agent = agentList[i];
			if (!agent.objectAgent)
			{
				try
				{
					if (this.onCameraFrame == 1)
					{
						try
						{
							agent.AgentOnCamera();
						}
						catch
						{
							agent.onCamera = true;
						}
						if (agent.onCamera && !agent.wasOnCamera)
						{
							agent.wasOnCamera = true;
							agent.agentHitboxScript.headAnim.enabled = true;
							agent.agentHitboxScript.armsAnim.enabled = true;
							agent.agentHitboxScript.legsAnim.enabled = true;
							agent.agentHitboxScript.MustRefresh();
							if (!agent.onCameraOnce)
							{
								agent.OnCameraFirstTime();
							}
						}
						else if (!agent.onCamera && agent.wasOnCamera)
						{
							agent.wasOnCamera = false;
							agent.agentHitboxScript.headAnim.enabled = false;
							agent.agentHitboxScript.armsAnim.enabled = false;
							agent.agentHitboxScript.legsAnim.enabled = false;
							agent.reenabledRendererHead = false;
							agent.reenabledRendererArm1 = false;
							agent.reenabledRendererArm2 = false;
							agent.reenabledRendererLeg1 = false;
							agent.reenabledRendererLeg2 = false;
						}
						if (agent.onCamera && agent.agentHitboxScript.agentSpriteRendererList.Count > 0)
						{
							if (!agent.reenabledRendererHead && agent.agentHitboxScript.agentSpriteRendererList[4].isVisible)
							{
								agent.agentHitboxScript.agentSpriteRendererList[4].enabled = false;
								agent.agentHitboxScript.agentSpriteRendererList[4].enabled = true;
								agent.reenabledRendererHead = true;
							}
							if (!agent.reenabledRendererArm1 && agent.agentHitboxScript.agentSpriteRendererList[6].isVisible)
							{
								agent.agentHitboxScript.agentSpriteRendererList[6].enabled = false;
								agent.agentHitboxScript.agentSpriteRendererList[6].enabled = true;
								agent.reenabledRendererArm1 = true;
							}
							if (!agent.reenabledRendererArm2 && agent.agentHitboxScript.agentSpriteRendererList[7].isVisible)
							{
								agent.agentHitboxScript.agentSpriteRendererList[7].enabled = false;
								agent.agentHitboxScript.agentSpriteRendererList[7].enabled = true;
								agent.reenabledRendererArm2 = true;
							}
							if (!agent.reenabledRendererLeg1 && agent.agentHitboxScript.agentSpriteRendererList[10].isVisible)
							{
								agent.agentHitboxScript.agentSpriteRendererList[10].enabled = false;
								agent.agentHitboxScript.agentSpriteRendererList[10].enabled = true;
								agent.reenabledRendererLeg1 = true;
							}
							if (!agent.reenabledRendererLeg2 && agent.agentHitboxScript.agentSpriteRendererList[11].isVisible)
							{
								agent.agentHitboxScript.agentSpriteRendererList[11].enabled = false;
								agent.agentHitboxScript.agentSpriteRendererList[11].enabled = true;
								agent.reenabledRendererLeg2 = true;
							}
						}
					}
					try
					{
						agent.statusEffects.StatusEffectsUpdate();
					}
					catch
					{
						Debug.LogError("Error in StatusEffectsUpdate: " + agent);
					}
					if (agent.brain.active || agent.dead || !this.gc.serverPlayer)
					{
						try
						{
							agent.AgentUpdate();
						}
						catch
						{
							Debug.LogError("Error in AgentUpdate: " + agent);
						}
						if (this.gc.loadComplete && !agent.oma.notReadyToEnterLevel)
						{
							try
							{
								agent.melee.meleeHitbox.MeleeHitboxUpdate();
							}
							catch
							{
								Debug.LogError("Error in MeleeHitboxUpdate: " + agent);
							}
						}
					}
					if (agent.brain.active)
					{
						agent.relationships.UpdateRelationships();
						if (this.gc.loadComplete && !agent.oma.notReadyToEnterLevel)
						{
							try
							{
								agent.gun.GunUpdate();
							}
							catch
							{
								Debug.LogError("Error in GunUpdate: " + agent);
							}
						}
						if (!agent.objectAgent)
						{
							agent.pathfindingAI.UpdatePathfindingAI();
						}
						try
						{
							agent.combat.UpdateCombat();
						}
						catch
						{
							Debug.LogError("Error in UpdateCombat: " + agent);
						}
						agent.goalDetails.UpdateGoalDetails();
					}
					if (agent.agentHealthBarIsActive)
					{
						try
						{
							agent.agentHealthBar.UpdateAgentHealthBar();
						}
						catch
						{
							Debug.LogError("Error in UpdateAgentHealthBar: " + agent);
						}
					}
					if ((agent.onCamera || agent.agentHitboxScript.mustRefresh) && !agent.objectAgent)
					{
						try
						{
							agent.agentHitboxScript.UpdateAnim();
						}
						catch
						{
							Debug.LogError("Error in UpdateAnim: " + agent);
						}
					}
					if (agent.hasDanger)
					{
						this.DangerChecks(agent);
					}
					if (this.gc.multiplayerMode)
					{
						try
						{
							agent.objectMult.UpdateObjectMult();
						}
						catch
						{
							Debug.LogError("Error in UpdateObjectMult: " + agent);
						}
						try
						{
							agent.objectMultPlayfield.UpdateObjectMultPlayfield();
						}
						catch
						{
							Debug.LogError("Error in UpdateObjectMultPlayfield: " + agent);
						}
						if (agent.updateNetworkVisibilityPlayer)
						{
							agent.objectMultAgent.UpdateNetworkVisibilityPlayer();
						}
					}
				}
				catch
				{
					Debug.LogError("Error in Update Agents: " + agent);
				}
			}
		}
	}

	public void DangerChecks(Agent myAgent)
	{
		if (!myAgent.dangerWasEnabled)
		{
			if (myAgent.brain.active)
			{
				myAgent.dangerWasEnabled = true;
				return;
			}
		}
		else if (myAgent.dangerWasEnabled && !myAgent.brain.active)
		{
			myAgent.dangerWasEnabled = false;
		}
	}

	public void UpdateObjectReals()
	{
		List<ObjectReal> objectRealListUpdate = this.gc.objectRealListUpdate;
		for (int i = 0; i < objectRealListUpdate.Count; i++)
		{
			try
			{
				objectRealListUpdate[i].ObjectUpdate();
			}
			catch
			{
				Debug.LogError("Error in Update ObjectReals (1): " + objectRealListUpdate[i]);
			}
		}
		if (this.gc.multiplayerMode)
		{
			List<ObjectReal> objectRealList = this.gc.objectRealList;
			for (int j = 0; j < objectRealList.Count; j++)
			{
				ObjectReal objectReal = objectRealList[j];
				try
				{
					if (!objectReal.notRealObject)
					{
						objectReal.objectMultPlayfield.UpdateObjectMultPlayfield();
					}
				}
				catch
				{
					Debug.LogError("Error in Update ObjectReals (2): " + objectReal);
				}
			}
		}
	}

	public void UpdateItems()
	{
		if (!this.gc.loadComplete)
		{
			return;
		}
		List<Item> itemList = this.gc.itemList;
		for (int i = 0; i < itemList.Count; i++)
		{
			Item item = itemList[i];
			try
			{
				try
				{
					item.ItemOnCamera();
				}
				catch
				{
					item.onCamera = true;
				}
				item.UpdateItem();
				if (this.gc.multiplayerMode)
				{
					item.objectMultPlayfield.UpdateObjectMultPlayfield();
				}
			}
			catch
			{
				Debug.LogError("Error in Update Items: " + item);
			}
		}
		List<Item> wreckageList = this.gc.wreckageList;
		for (int j = 0; j < wreckageList.Count; j++)
		{
			Item item2 = wreckageList[j];
			try
			{
				item2.ItemOnCamera();
				item2.UpdateItem();
			}
			catch
			{
			}
		}
	}

	public void UpdateOther()
	{
		List<SoundHelper> soundHelperList = this.gc.soundHelperList;
		for (int i = 0; i < soundHelperList.Count; i++)
		{
			SoundHelper soundHelper = soundHelperList[i];
			try
			{
				soundHelper.UpdateSoundHelper();
			}
			catch
			{
				Debug.LogError("Error in Update Sound Helpers: " + soundHelper);
			}
		}
		List<Danger> dangerList = this.gc.dangerList;
		for (int j = 0; j < dangerList.Count; j++)
		{
			Danger danger = dangerList[j];
			try
			{
				danger.UpdateDanger();
			}
			catch
			{
				Debug.LogError("Error in Update Dangers: " + danger);
			}
		}
		List<Noise> noiseList = this.gc.noiseList;
		for (int k = 0; k < noiseList.Count; k++)
		{
			Noise noise = noiseList[k];
			try
			{
				noise.UpdateNoise();
			}
			catch
			{
				Debug.LogError("Error in Update Noises: " + noise);
			}
		}
		List<Fire> firesList = this.gc.firesList;
		for (int l = 0; l < firesList.Count; l++)
		{
			try
			{
				firesList[l].UpdateFire();
			}
			catch
			{
				Debug.LogError("Error in Update Fires: " + firesList[l]);
			}
		}
		List<Gas> gasesList = this.gc.gasesList;
		for (int m = 0; m < gasesList.Count; m++)
		{
			try
			{
				gasesList[m].UpdateGas();
			}
			catch
			{
				Debug.LogError("Error in Update Gases: " + gasesList[m]);
			}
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
		this.gc.timer.UpdateTimer();
	}

	private void LateUpdate()
	{
		if (this.gc.levelTransitioning)
		{
			return;
		}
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
			try
			{
				if (agent.tickEndDamage > 0)
				{
					agent.TickEndDamage();
				}
				if (agent.useQuickEscapeTeleporter)
				{
					agent.statusEffects.UseQuickEscapeTeleporter(true);
					agent.useQuickEscapeTeleporter = false;
				}
				if (agent.brain.active || agent.dead || agent.frozen || agent.oma.mindControlled || agent.agentHitboxScript.mustRefresh || !this.gc.serverPlayer)
				{
					agent.AgentLateUpdate();
				}
				if (!agent.objectAgent)
				{
					if ((agent.onCamera || this.gc.multiplayerMode) && this.gc.loadComplete && !agent.oma.notReadyToEnterLevel)
					{
						agent.melee.MeleeLateUpdate();
						agent.gun.GunLateUpdate();
					}
					if (agent.onCamera)
					{
						agent.combat.LateUpdateCombat();
						agent.objectSprite.LateUpdateObjectSprite();
					}
					if (agent.agentHealthBarIsActive)
					{
						agent.agentHealthBar.LateUpdateAgentHealthBar();
					}
					if (this.gc.streamingWorld && agent.isPlayer == 0)
					{
						agent.StreamingWanderUpdate();
					}
				}
			}
			catch
			{
				Debug.LogError("Error in LateUpdate Agents: " + agent);
			}
		}
	}

	public void LateUpdateObjectReals()
	{
		List<ObjectReal> objectRealListLateUpdate = this.gc.objectRealListLateUpdate;
		for (int i = 0; i < objectRealListLateUpdate.Count; i++)
		{
			ObjectReal objectReal = objectRealListLateUpdate[i];
			try
			{
				objectReal.ObjectLateUpdate();
			}
			catch
			{
				Debug.LogError("Error in LateUpdate ObjectReals (1): " + objectReal);
			}
		}
		List<ObjectReal> objectRealListActive = this.gc.objectRealListActive;
		for (int j = 0; j < objectRealListActive.Count; j++)
		{
			ObjectReal objectReal2 = objectRealListActive[j];
			try
			{
				try
				{
					objectReal2.ObjectRealOnCamera();
				}
				catch
				{
					objectReal2.onCamera = true;
				}
				if (objectReal2.tickEndDamage > 0 || objectReal2.shotgunHitsThisTick)
				{
					objectReal2.TickEndDamage();
				}
				if ((!objectReal2.notRealObject && objectReal2.onCamera) || objectReal2.destroying)
				{
					objectReal2.objectSprite.LateUpdateObjectSprite();
				}
			}
			catch
			{
				Debug.LogError("Error in LateUpdate ObjectReals (2):  " + objectReal2);
			}
		}
		List<ObjectSprite> extraObjectSprites = this.gc.extraObjectSprites;
		for (int k = 0; k < extraObjectSprites.Count; k++)
		{
			ObjectSprite objectSprite = extraObjectSprites[k];
			try
			{
				if (objectSprite.objectReal.onCamera)
				{
					objectSprite.LateUpdateObjectSprite();
				}
			}
			catch
			{
				Debug.LogError("Error in LateUpdate ObjectReals (3): " + objectSprite);
			}
		}
	}

	public void LateUpdateItems()
	{
		List<Item> itemList = this.gc.itemList;
		for (int i = 0; i < itemList.Count; i++)
		{
			Item item = itemList[i];
			try
			{
				item.ItemLateUpdate();
				item.movement.LateUpdateMovement();
				if (item.onCamera)
				{
					item.objectSprite.LateUpdateObjectSprite();
				}
			}
			catch
			{
				Debug.LogError("Error in LateUpdate Items: " + item);
			}
		}
		bool flag = false;
		List<Item> wreckageList = this.gc.wreckageList;
		for (int j = 0; j < wreckageList.Count; j++)
		{
			Item item2 = wreckageList[j];
			try
			{
				item2.ItemLateUpdate();
			}
			catch
			{
				flag = true;
			}
			try
			{
				item2.movement.LateUpdateMovement();
			}
			catch
			{
				flag = true;
			}
			try
			{
				if (item2.onCamera && this.gc.serverPlayer)
				{
					item2.objectSprite.LateUpdateObjectSprite();
				}
			}
			catch
			{
				flag = true;
			}
		}
		if (flag)
		{
			try
			{
				for (int k = 0; k < wreckageList.Count; k++)
				{
					if (wreckageList[k] == null)
					{
						wreckageList.Remove(wreckageList[k]);
						break;
					}
				}
			}
			catch
			{
			}
		}
	}

	public void LateUpdateOther()
	{
		List<Bullet> bulletList = this.gc.bulletList;
		for (int i = 0; i < bulletList.Count; i++)
		{
			Bullet bullet = bulletList[i];
			try
			{
				bullet.LateUpdateBullet();
			}
			catch
			{
				Debug.LogError("Error in LateUpdate Bullets: " + bullet);
			}
		}
		List<Gas> gasesList = this.gc.gasesList;
		for (int j = 0; j < gasesList.Count; j++)
		{
			try
			{
				gasesList[j].LateUpdateGas();
			}
			catch
			{
				Debug.LogError("Error in LateUpdate Gases: " + gasesList[j]);
			}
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
					if (agent.mainGUI.openedScrollingMenuPersonal && agent.mainGUI.scrollingMenuPersonalScript.moneySlot.go.activeSelf)
					{
						agent.mainGUI.scrollingMenuPersonalScript.moneySlot.LateUpdateMoneySlot();
					}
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
			try
			{
				if (weaponSelectImageList[j].worldSpaceGUIP.activeSelf)
				{
					weaponSelectImageList[j].LateUpdateWeaponSelectImage();
				}
			}
			catch
			{
				Debug.LogError("Error in LateUpdate WeaponSelectImage: " + weaponSelectImageList[j]);
			}
		}
	}
}
