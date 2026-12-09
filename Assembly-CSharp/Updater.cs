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
					string text = "Error in FixedUpdate Agents: ";
					Agent agent2 = agent;
					Debug.LogError(text + ((agent2 != null) ? agent2.ToString() : null));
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
						string text = "Error in StatusEffectsUpdate: ";
						Agent agent2 = agent;
						Debug.LogError(text + ((agent2 != null) ? agent2.ToString() : null));
					}
					if (agent.brain.active || agent.dead || !this.gc.serverPlayer)
					{
						try
						{
							agent.AgentUpdate();
						}
						catch
						{
							string text2 = "Error in AgentUpdate: ";
							Agent agent3 = agent;
							Debug.LogError(text2 + ((agent3 != null) ? agent3.ToString() : null));
						}
						if (this.gc.loadComplete && !agent.oma.notReadyToEnterLevel)
						{
							try
							{
								agent.melee.meleeHitbox.MeleeHitboxUpdate();
							}
							catch
							{
								string text3 = "Error in MeleeHitboxUpdate: ";
								Agent agent4 = agent;
								Debug.LogError(text3 + ((agent4 != null) ? agent4.ToString() : null));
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
								string text4 = "Error in GunUpdate: ";
								Agent agent5 = agent;
								Debug.LogError(text4 + ((agent5 != null) ? agent5.ToString() : null));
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
							string text5 = "Error in UpdateCombat: ";
							Agent agent6 = agent;
							Debug.LogError(text5 + ((agent6 != null) ? agent6.ToString() : null));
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
							string text6 = "Error in UpdateAgentHealthBar: ";
							Agent agent7 = agent;
							Debug.LogError(text6 + ((agent7 != null) ? agent7.ToString() : null));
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
							string text7 = "Error in UpdateAnim: ";
							Agent agent8 = agent;
							Debug.LogError(text7 + ((agent8 != null) ? agent8.ToString() : null));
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
							string text8 = "Error in UpdateObjectMult: ";
							Agent agent9 = agent;
							Debug.LogError(text8 + ((agent9 != null) ? agent9.ToString() : null));
						}
						try
						{
							agent.objectMultPlayfield.UpdateObjectMultPlayfield();
						}
						catch
						{
							string text9 = "Error in UpdateObjectMultPlayfield: ";
							Agent agent10 = agent;
							Debug.LogError(text9 + ((agent10 != null) ? agent10.ToString() : null));
						}
						if (agent.updateNetworkVisibilityPlayer)
						{
							agent.objectMultAgent.UpdateNetworkVisibilityPlayer();
						}
					}
				}
				catch
				{
					string text10 = "Error in Update Agents: ";
					Agent agent11 = agent;
					Debug.LogError(text10 + ((agent11 != null) ? agent11.ToString() : null));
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
				string text = "Error in Update ObjectReals (1): ";
				ObjectReal objectReal = objectRealListUpdate[i];
				Debug.LogError(text + ((objectReal != null) ? objectReal.ToString() : null));
			}
		}
		if (this.gc.multiplayerMode)
		{
			List<ObjectReal> objectRealList = this.gc.objectRealList;
			for (int j = 0; j < objectRealList.Count; j++)
			{
				ObjectReal objectReal2 = objectRealList[j];
				try
				{
					if (!objectReal2.notRealObject)
					{
						objectReal2.objectMultPlayfield.UpdateObjectMultPlayfield();
					}
				}
				catch
				{
					string text2 = "Error in Update ObjectReals (2): ";
					ObjectReal objectReal3 = objectReal2;
					Debug.LogError(text2 + ((objectReal3 != null) ? objectReal3.ToString() : null));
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
				string text = "Error in Update Items: ";
				Item item2 = item;
				Debug.LogError(text + ((item2 != null) ? item2.ToString() : null));
			}
		}
		List<Item> wreckageList = this.gc.wreckageList;
		for (int j = 0; j < wreckageList.Count; j++)
		{
			Item item3 = wreckageList[j];
			try
			{
				item3.ItemOnCamera();
				item3.UpdateItem();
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
				string text = "Error in Update Sound Helpers: ";
				SoundHelper soundHelper2 = soundHelper;
				Debug.LogError(text + ((soundHelper2 != null) ? soundHelper2.ToString() : null));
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
				string text2 = "Error in Update Dangers: ";
				Danger danger2 = danger;
				Debug.LogError(text2 + ((danger2 != null) ? danger2.ToString() : null));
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
				string text3 = "Error in Update Noises: ";
				Noise noise2 = noise;
				Debug.LogError(text3 + ((noise2 != null) ? noise2.ToString() : null));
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
				string text4 = "Error in Update Fires: ";
				Fire fire = firesList[l];
				Debug.LogError(text4 + ((fire != null) ? fire.ToString() : null));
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
				string text5 = "Error in Update Gases: ";
				Gas gas = gasesList[m];
				Debug.LogError(text5 + ((gas != null) ? gas.ToString() : null));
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
				string text = "Error in LateUpdate Agents: ";
				Agent agent2 = agent;
				Debug.LogError(text + ((agent2 != null) ? agent2.ToString() : null));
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
				string text = "Error in LateUpdate ObjectReals (1): ";
				ObjectReal objectReal2 = objectReal;
				Debug.LogError(text + ((objectReal2 != null) ? objectReal2.ToString() : null));
			}
		}
		List<ObjectReal> objectRealListActive = this.gc.objectRealListActive;
		for (int j = 0; j < objectRealListActive.Count; j++)
		{
			ObjectReal objectReal3 = objectRealListActive[j];
			try
			{
				try
				{
					objectReal3.ObjectRealOnCamera();
				}
				catch
				{
					objectReal3.onCamera = true;
				}
				if (objectReal3.tickEndDamage > 0 || objectReal3.shotgunHitsThisTick)
				{
					objectReal3.TickEndDamage();
				}
				if ((!objectReal3.notRealObject && objectReal3.onCamera) || objectReal3.destroying)
				{
					objectReal3.objectSprite.LateUpdateObjectSprite();
				}
			}
			catch
			{
				string text2 = "Error in LateUpdate ObjectReals (2):  ";
				ObjectReal objectReal4 = objectReal3;
				Debug.LogError(text2 + ((objectReal4 != null) ? objectReal4.ToString() : null));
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
				string text3 = "Error in LateUpdate ObjectReals (3): ";
				ObjectSprite objectSprite2 = objectSprite;
				Debug.LogError(text3 + ((objectSprite2 != null) ? objectSprite2.ToString() : null));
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
				string text = "Error in LateUpdate Items: ";
				Item item2 = item;
				Debug.LogError(text + ((item2 != null) ? item2.ToString() : null));
			}
		}
		bool flag = false;
		List<Item> wreckageList = this.gc.wreckageList;
		for (int j = 0; j < wreckageList.Count; j++)
		{
			Item item3 = wreckageList[j];
			try
			{
				item3.ItemLateUpdate();
			}
			catch
			{
				flag = true;
			}
			try
			{
				item3.movement.LateUpdateMovement();
			}
			catch
			{
				flag = true;
			}
			try
			{
				if (item3.onCamera && this.gc.serverPlayer)
				{
					item3.objectSprite.LateUpdateObjectSprite();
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
				string text = "Error in LateUpdate Bullets: ";
				Bullet bullet2 = bullet;
				Debug.LogError(text + ((bullet2 != null) ? bullet2.ToString() : null));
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
				string text2 = "Error in LateUpdate Gases: ";
				Gas gas = gasesList[j];
				Debug.LogError(text2 + ((gas != null) ? gas.ToString() : null));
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
				string text = "Error in LateUpdate WeaponSelectImage: ";
				WeaponSelectImage weaponSelectImage = weaponSelectImageList[j];
				Debug.LogError(text + ((weaponSelectImage != null) ? weaponSelectImage.ToString() : null));
			}
		}
	}
}
