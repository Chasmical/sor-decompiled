using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelFeelings : MonoBehaviour
{
	private GameController gc;

	public bool startFeeling;

	public bool awoken;

	public tk2dSprite floorCover;

	public bool giantBombsExploded;

	private void Awake()
	{
		this.gc = GameController.gameController;
		if (!this.awoken)
		{
			this.awoken = true;
			base.StartCoroutine(this.StartAfterNotification());
		}
		this.floorCover = GameObject.Find("FloorCover").GetComponent<tk2dSprite>();
	}

	public void RealAwakeB()
	{
		if (!this.awoken)
		{
			this.awoken = true;
			base.StartCoroutine(this.StartAfterNotification());
		}
	}

	private IEnumerator StartAfterNotification()
	{
		while (!this.startFeeling)
		{
			yield return null;
		}
		this.awoken = false;
		if (this.gc.levelFeeling == "HarmAtIntervals")
		{
			this.gc.clock.countingDown = true;
		}
		else if (this.gc.levelFeeling == "DropBombs" && this.gc.serverPlayer)
		{
			base.InvokeRepeating("DropBomb", 2f, 5f);
		}
		else if (this.gc.levelFeeling == "FindBombs")
		{
			this.gc.clock.countingDown = true;
		}
		else if (this.gc.levelFeeling == "Ooze" && this.gc.serverPlayer)
		{
			base.StartCoroutine(this.Ooze());
		}
		else if (this.gc.levelFeeling == "WarZone" && this.gc.serverPlayer)
		{
			base.StartCoroutine(this.WarZone());
		}
		else if (this.gc.levelFeeling == "StatusEffectChange" && this.gc.serverPlayer)
		{
			base.StartCoroutine(this.StatusEffectChange());
		}
		Debug.Log(this.gc.levelFeeling);
		yield break;
	}

	public string GetLevelFeeling()
	{
		if (this.gc.version == "Alpha E3")
		{
			return "PlanetOfApes";
		}
		if (this.gc.levelTheme == 5)
		{
			return string.Empty;
		}
		string text = string.Empty;
		bool flag = false;
		int num = 0;
		while (!flag && num < 200)
		{
			text = this.gc.rnd.RandomSelect("LevelFeelings", "Scenarios");
			DateTime dateTime = DateTime.UtcNow.ToUniversalTime();
			flag = true;
			if (this.gc.challenges.Contains("NoD_" + text))
			{
				flag = false;
			}
			if (this.gc.SpecialDate("HalloweenWeek") && (this.gc.sessionDataBig.specialLevelFeeling < 2 || this.gc.sessionDataBig.dailyRun) && (this.gc.sessionDataBig.curLevelEndless == 2 || this.gc.sessionDataBig.curLevelEndless == 3))
			{
				text = "Zombies";
				this.gc.sessionDataBig.specialLevelFeeling++;
			}
			if (this.gc.levelTheme == 0 && !this.gc.challenges.Contains("LevelFeelingsEveryLevel") && text == "FindBombs")
			{
				flag = false;
			}
			if (this.gc.levelTheme == 2 && (text == "HarmAtIntervals" || text == "Lockdown"))
			{
				flag = false;
			}
			if ((this.gc.challenges.Contains("TimeLimit") || this.gc.challenges.Contains("TimeLimit2") || this.gc.challenges.Contains("TimeLimitQuestsGiveMoreTime")) && (text == "FindBombs" || text == "HarmAtIntervals"))
			{
				flag = false;
			}
			if (this.gc.challenges.Contains("ZombieMutator") && text == "Zombies")
			{
				flag = false;
			}
			if (this.gc.challenges.Contains("Sandbox") && text == "FindBombs")
			{
				flag = false;
			}
			if (text == "WarZone")
			{
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					Agent agent = this.gc.playerAgentList[i];
					if (agent.agentName == "Cannibal")
					{
						flag = false;
					}
				}
				if (this.gc.multiplayerMode && this.gc.serverPlayer && this.gc.networkManagerExtra.nextCharacter.Contains("Cannibal"))
				{
					flag = false;
				}
			}
			if (text == "Lockdown")
			{
				for (int j = 0; j < this.gc.playerAgentList.Count; j++)
				{
					Agent agent2 = this.gc.playerAgentList[j];
					if (agent2.agentName == "Cop" || agent2.enforcer)
					{
						flag = false;
					}
				}
				if (this.gc.multiplayerMode && this.gc.serverPlayer && this.gc.networkManagerExtra.nextCharacter.Contains("Cop"))
				{
					flag = false;
				}
			}
			if (this.gc.audioHandler.newCraig)
			{
				if (this.gc.sessionDataBig.curLevelEndless == 2 || this.gc.sessionDataBig.curLevelEndless == 3)
				{
					text = "Killer";
				}
				else if (this.gc.sessionDataBig.curLevelEndless == 5 || this.gc.sessionDataBig.curLevelEndless == 6)
				{
					text = "HarmAtIntervals";
				}
				else if (this.gc.sessionDataBig.curLevelEndless == 8 || this.gc.sessionDataBig.curLevelEndless == 9)
				{
					text = "FindBombs";
				}
				flag = true;
			}
			num++;
		}
		if (!flag)
		{
			text = string.Empty;
		}
		return text;
	}

	public bool CanceledAllLevelFeelings()
	{
		int num = 0;
		for (int i = 0; i < this.gc.challenges.Count; i++)
		{
			if (this.gc.challenges[i].Contains("NoD_"))
			{
				num++;
			}
		}
		return num == this.gc.rnd.randomListTableStatic["LevelFeelings"].elementList.Count;
	}

	public bool DoesNextLevelHaveFeeling(bool alreadyNextLevel)
	{
		int num;
		int num2;
		if (!alreadyNextLevel)
		{
			if (this.gc.challenges.Contains("Endless") || this.gc.challenges.Contains("Sandbox"))
			{
				num = this.gc.sessionDataBig.curLevelEndless + 1;
				num2 = this.gc.sessionDataBig.curLevelEndless;
			}
			else
			{
				num = this.gc.sessionDataBig.curLevel + 1;
				num2 = this.gc.sessionDataBig.curLevel;
			}
		}
		else if (this.gc.challenges.Contains("Endless") || this.gc.challenges.Contains("Sandbox"))
		{
			num = this.gc.sessionDataBig.curLevelEndless;
			num2 = this.gc.sessionDataBig.curLevelEndless - 1;
		}
		else
		{
			num = this.gc.sessionDataBig.curLevel;
			num2 = this.gc.sessionDataBig.curLevel - 1;
		}
		if (this.gc.challenges.Contains("LevelFeelingsEveryLevel"))
		{
			return true;
		}
		if (this.gc.challenges.Contains("Endless") || this.gc.challenges.Contains("Sandbox"))
		{
			if (this.gc.challenges.Contains("QuickGame") || this.gc.loadLevel.quickGame)
			{
				return num % 4 == 0;
			}
			return num % 3 == 0;
		}
		else
		{
			if (this.gc.challenges.Contains("QuickGame") || this.gc.loadLevel.quickGame)
			{
				return num2 == 4 || num2 == 8;
			}
			return num2 == 2 || num2 == 5 || num2 == 8 || num2 == 11 || num2 == 14;
		}
	}

	public void StartLevelFeelings()
	{
		if (this.gc.challenges.Contains("NoLevelFeelings") || this.CanceledAllLevelFeelings())
		{
			return;
		}
		if (this.gc.challenges.Contains("QuickGame") || this.gc.loadLevel.quickGame)
		{
			if (((!this.gc.sessionDataBig.challenges.Contains("Endless") && (this.gc.sessionDataBig.curLevel == 4 || this.gc.sessionDataBig.curLevel == 8 || this.gc.sessionDataBig.curLevel == 10)) || ((this.gc.sessionDataBig.challenges.Contains("Endless") || this.gc.sessionDataBig.challenges.Contains("Sandbox")) && this.gc.sessionDataBig.curLevelEndless % 4 == 0) || this.gc.sessionDataBig.challenges.Contains("LevelFeelingsEveryLevel")) && (this.gc.levelFeeling == string.Empty || this.gc.levelFeeling == null))
			{
				if (this.gc.sessionData.nextLevelFeeling != string.Empty && this.gc.sessionData.nextLevelFeeling != null)
				{
					this.gc.levelFeeling = this.gc.sessionData.nextLevelFeeling;
					this.gc.sessionData.nextLevelFeeling = string.Empty;
				}
				else
				{
					this.gc.levelFeeling = this.GetLevelFeeling();
				}
			}
		}
		else if ((this.gc.sessionDataBig.curLevel == 3 || this.gc.sessionDataBig.curLevel == 6 || this.gc.sessionDataBig.curLevel == 9 || this.gc.sessionDataBig.curLevel == 12 || this.gc.sessionDataBig.curLevel == 15 || ((this.gc.sessionDataBig.challenges.Contains("Endless") || this.gc.sessionDataBig.challenges.Contains("Sandbox")) && this.gc.sessionDataBig.curLevel % 3 == 0) || this.gc.sessionDataBig.challenges.Contains("LevelFeelingsEveryLevel")) && (this.gc.levelFeeling == string.Empty || this.gc.levelFeeling == null))
		{
			if (this.gc.sessionData.nextLevelFeeling != string.Empty && this.gc.sessionData.nextLevelFeeling != null)
			{
				this.gc.levelFeeling = this.gc.sessionData.nextLevelFeeling;
				this.gc.sessionData.nextLevelFeeling = string.Empty;
			}
			else
			{
				this.gc.levelFeeling = this.GetLevelFeeling();
			}
		}
		if (this.gc.levelFeeling == "Lockdown")
		{
			this.RemoveOutdoorAgents("Lockdown");
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (agent.ownerID > 0)
				{
					if (agent.objectMult.modProtectsProperty == 0)
					{
						agent.objectMult.NetworkmodProtectsProperty = 2;
					}
					if (agent.modVigilant == 1)
					{
						agent.modVigilant = 2;
					}
					for (int j = 0; j < this.gc.agentList.Count; j++)
					{
						Agent agent2 = this.gc.agentList[j];
						string rel = agent.relationships.GetRel(agent2);
						if (agent.startingChunk == agent2.startingChunk && this.gc.tileInfo.IsIndoors(agent2.tr.position) && agent2.ownerID == 0 && (rel == "Neutral" || rel == "Annoyed"))
						{
							agent.relationships.SetRel(agent2, "Friendly");
						}
					}
				}
			}
			for (int k = 0; k < this.gc.objectRealList.Count; k++)
			{
				ObjectReal objectReal = this.gc.objectRealList[k];
				if (objectReal.objectName == "Door")
				{
					Door door = (Door)objectReal;
					if (door.outsideDoor)
					{
						door.Lock();
					}
				}
			}
		}
		else if (this.gc.levelFeeling == "Riot")
		{
			int num = global::UnityEngine.Random.Range(30, 41);
			for (int l = 0; l < 35; l++)
			{
				Vector2 vector = Vector2.zero;
				int num2 = 0;
				do
				{
					vector = this.gc.tileInfo.FindRandLocationGeneral();
				}
				while ((vector == Vector2.zero || Vector2.Distance(vector, this.gc.playerAgent.tr.position) < 20f) && num2 < 200);
				string text = this.gc.rnd.RandomSelect("SlumsAgent", "Agents");
				Agent agent3 = this.gc.spawnerMain.SpawnAgent(vector, null, text);
				agent3.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
				agent3.lowerItemChance = true;
				agent3.objectMult.Networkrioter = true;
				global::UnityEngine.Object.Destroy(agent3.nonQuestObjectMarker);
			}
			base.Invoke("Riot", 0.1f);
		}
		else if (this.gc.levelFeeling == "Zombies")
		{
			int num3 = global::UnityEngine.Random.Range(25, 36);
			for (int m = 0; m < num3; m++)
			{
				Vector2 vector2 = Vector2.zero;
				int num4 = 0;
				do
				{
					vector2 = this.gc.tileInfo.FindRandLocationGeneral();
				}
				while ((vector2 == Vector2.zero || Vector2.Distance(vector2, this.gc.playerAgent.tr.position) < 20f) && num4 < 200);
				string text2 = "Zombie";
				Agent agent4 = this.gc.spawnerMain.SpawnAgent(vector2, null, text2);
				agent4.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
				agent4.lowerItemChance = true;
				global::UnityEngine.Object.Destroy(agent4.nonQuestObjectMarker);
			}
		}
		else if (this.gc.levelFeeling == "Killer")
		{
			Vector2 vector3 = Vector2.zero;
			int num5 = 0;
			int num6 = 40;
			do
			{
				vector3 = this.gc.tileInfo.FindRandLocationGeneral();
				num5++;
				if (num5 > 100)
				{
					num6 = 20;
				}
			}
			while ((vector3 == Vector2.zero || Vector2.Distance(vector3, this.gc.playerAgent.tr.position) < (float)num6) && num5 < 200);
			this.gc.spawnerMain.SpawnAgent(vector3, null, "Robot");
		}
		else if (this.gc.levelFeeling == "PlanetOfApes")
		{
			for (int n = 0; n < this.gc.agentList.Count; n++)
			{
				Agent agent5 = this.gc.agentList[n];
				agent5.agentHitboxScript.chooseSkinColor(agent5.agentName);
				agent5.agentHitboxScript.chooseHairType(agent5.agentName);
				agent5.agentHitboxScript.chooseHairColor(agent5.agentName, false);
				agent5.agentHitboxScript.chooseFacialHairType(agent5.agentName);
			}
			Vector2 vector4 = new Vector2(47.41f, 59.1f);
			Agent agent6 = this.gc.spawnerMain.SpawnAgent(vector4, null, "Gorilla");
			agent6.movement.RotateToAngleTransform(270f);
			agent6.statusEffects.AddTrait("ActualGiant");
			agent6.statusEffects.AddStatusEffect("Giant");
			agent6.healthMax = 1000f;
			agent6.health = 1000f;
			agent6.SetSpeed(0);
			agent6.SetDefaultGoal("Idle");
			for (int num7 = 0; num7 < this.gc.playerAgentList.Count; num7++)
			{
				agent6.relationships.SetRelHate(this.gc.playerAgentList[num7], 5);
				this.gc.playerAgentList[num7].relationships.SetRelHate(agent6, 5);
			}
		}
		else if (this.gc.levelFeeling == "Bounty")
		{
			int num8 = (int)(12f * this.gc.loadLevel.levelSizeModifier);
			List<Agent> list = new List<Agent>();
			for (int num9 = 0; num9 < this.gc.agentList.Count; num9++)
			{
				Agent agent7 = this.gc.agentList[num9];
				if (agent7.isPlayer == 0 && !agent7.QuestInvolvementFull() && agent7.objectMult.modProtectsProperty != 1 && this.gc.tileInfo.GetTileData(agent7.tr.position).prison == 0 && !agent7.ghost && agent7.gang == 0 && agent7.agentName != "UpperCruster" && agent7.agentName != "ButlerBot" && agent7.agentName != "CopBot" && agent7.agentName != "Alien" && !agent7.enforcer && !agent7.arenaBattler && (!(agent7.agentName == "Slavemaster") || (!(agent7.agentName == "Slavemaster") && !agent7.statusEffects.hasSpecialAbility("Enslave") && !(agent7.agentName == "Slave"))))
				{
					bool flag = true;
					for (int num10 = 0; num10 < this.gc.playerAgentList.Count; num10++)
					{
						Agent agent8 = this.gc.playerAgentList[num10];
						relStatus relCode = agent7.relationships.GetRelCode(agent8);
						if (relCode == relStatus.Hostile)
						{
							flag = false;
						}
					}
					if (flag)
					{
						list.Add(agent7);
					}
				}
			}
			if (list.Count < num8)
			{
				num8 = list.Count;
			}
			for (int num11 = 0; num11 < num8; num11++)
			{
				Agent agent9 = list[global::UnityEngine.Random.Range(0, list.Count)];
				agent9.bountyHunter = true;
				list.Remove(agent9);
				agent9.inventory.DontPlayPickupSounds(true);
				InvItem invItem = agent9.inventory.AddRandWeapon();
				agent9.inventory.EquipWeapon(agent9.inventory.fist);
				agent9.inventory.DontPlayPickupSounds(false);
				if (invItem.itemType == "WeaponProjectile")
				{
					agent9.bountyHunterProjectileWeapon = true;
				}
				for (int num12 = 0; num12 < this.gc.playerAgentList.Count; num12++)
				{
					agent9.relationships.SetSecretHate(this.gc.playerAgentList[num12]);
				}
			}
		}
		else if (this.gc.levelFeeling == "HarmAtIntervals")
		{
			this.RemoveOutdoorAgents("HarmAtIntervals");
		}
		else if (!(this.gc.levelFeeling == "DropBombs"))
		{
			if (this.gc.levelFeeling == "FindBombs")
			{
				this.gc.quests.oneQuest = "FindBombs";
			}
			else if (this.gc.levelFeeling == "Mines")
			{
				int num13 = (int)((float)global::UnityEngine.Random.Range(50, 60) * this.gc.loadLevel.levelSizeModifier);
				for (int num14 = 0; num14 < num13; num14++)
				{
					Vector2 vector5 = Vector2.zero;
					int num15 = 0;
					do
					{
						vector5 = this.gc.tileInfo.FindRandLocationGeneral(1f);
						num15++;
					}
					while ((vector5 == Vector2.zero || Vector2.Distance(vector5, this.gc.playerAgent.tr.position) < 5f) && num15 < 100);
					num15 = 0;
					if (vector5 == Vector2.zero)
					{
						do
						{
							vector5 = this.gc.tileInfo.FindRandLocationGeneral();
							num15++;
						}
						while ((vector5 == Vector2.zero || Vector2.Distance(vector5, this.gc.playerAgent.tr.position) < 5f) && num15 < 50);
					}
					ObjectReal objectReal2 = this.gc.spawnerMain.spawnObjectReal(vector5, null, "Mine");
				}
			}
			else if (this.gc.levelFeeling == "WarZone")
			{
				this.RemoveOutdoorAgents("WarZone");
			}
		}
	}

	public void RemoveOutdoorAgents(string removalType)
	{
		List<Agent> list = new List<Agent>();
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (agent.isPlayer == 0)
			{
				bool flag = true;
				if (this.gc.tileInfo.IsIndoors(agent.tr.position))
				{
					flag = false;
				}
				if (removalType == "Lockdown" && agent.enforcer)
				{
					flag = false;
				}
				if (flag)
				{
					list.Add(agent);
				}
				else
				{
					bool flag2 = false;
					while (!flag2)
					{
						flag2 = true;
						foreach (Interest interest in agent.interests)
						{
							if (!this.gc.tileInfo.IsIndoors(interest.playfieldObject.tr.position))
							{
								agent.interests.Remove(interest);
								flag2 = false;
								break;
							}
						}
					}
				}
			}
		}
		do
		{
			using (List<Agent>.Enumerator enumerator2 = list.GetEnumerator())
			{
				if (enumerator2.MoveNext())
				{
					Agent agent2 = enumerator2.Current;
					list.Remove(agent2);
					agent2.DestroyMe();
				}
			}
		}
		while (list.Count > 0);
	}

	public void Riot()
	{
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (agent.ownerID == 0 && agent.isPlayer == 0 && !this.gc.tileInfo.IsIndoors(agent.tr.position) && !agent.enforcer)
			{
				for (int j = 0; j < this.gc.agentList.Count; j++)
				{
					Agent agent2 = this.gc.agentList[j];
					string rel = agent.relationships.GetRel(agent2);
					if (agent2 != agent && (rel == "Neutral" || rel == "Annoyed" || rel == "Friendly") && agent.agentName != "Slave" && (!agent2.statusEffects.hasStatusEffect("GenericAgentsAligned") || !(agent.agentName == "Hobo")))
					{
						agent.relationships.SetRel(agent2, "Hateful");
						agent.relationships.SetRelHate(agent2, 5);
					}
				}
				agent.objectMult.Networkrioter = true;
				global::UnityEngine.Object.Destroy(agent.nonQuestObjectMarker);
			}
			if (!this.gc.tileInfo.IsIndoors(agent.tr.position))
			{
				agent.alwaysRun = true;
			}
		}
	}

	public void HarmAtInterval()
	{
		this.gc.playerAgent.objectMult.LevelFeelingEvent(0);
		base.StartCoroutine(this.HarmAtIntervalEffect());
	}

	public IEnumerator HarmAtIntervalEffect()
	{
		this.floorCover.GetComponent<tk2dSprite>().SortingOrder = -5;
		float myAlpha = 0f;
		byte myAlpha2 = 0;
		byte myAlpha3 = 0;
		this.gc.audioHandler.Play(this.gc.playerAgent, "RadiationBlast");
		int part2 = 0;
		do
		{
			if (part2 == 0)
			{
				myAlpha += 40f;
				if (myAlpha >= 255f)
				{
					myAlpha = 255f;
					part2++;
					for (int i = 0; i < this.gc.agentList.Count; i++)
					{
						Agent agent = this.gc.agentList[i];
						if (!this.gc.tileInfo.IsIndoors(agent.tr.position, false) && !agent.finishedLevel && !agent.reachedExit && !agent.objectAgent && !agent.ghost && (!agent.objectMultExtra.hidden || agent.isPlayer != 0) && (!this.gc.mainGUI.questNotification.gameIsOver || !agent.disappeared) && (agent.isPlayer == 0 || agent.localPlayer))
						{
							agent.deathMethod = "RadiationBlast";
							agent.deathKiller = "Nature";
							agent.statusEffects.ChangeHealth(-20f);
						}
					}
				}
			}
			else if (part2 == 1)
			{
				myAlpha -= 6f;
				if (myAlpha < 0f)
				{
					myAlpha = 0f;
				}
			}
			else
			{
				part2++;
			}
			myAlpha2 = (byte)(myAlpha / 1.5f);
			myAlpha3 = (byte)myAlpha;
			this.floorCover.color = new Color32(9, byte.MaxValue, 33, myAlpha2);
			RenderSettings.ambientSkyColor = new Color32(byte.MaxValue - myAlpha3, byte.MaxValue, byte.MaxValue - myAlpha3, byte.MaxValue);
			RenderSettings.ambientIntensity = 1f + myAlpha / 100f;
			yield return new WaitForFixedUpdate();
		}
		while (myAlpha != 0f);
		yield break;
	}

	public void DropBomb()
	{
		Agent agent = null;
		bool flag = true;
		List<Agent> list = new List<Agent>();
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			if ((!this.gc.playerAgentList[i].dead || this.gc.playerAgentList[i].fakeDead) && !this.gc.playerAgentList[i].ghost && !this.gc.playerAgentList[i].finishedLevel)
			{
				list.Add(this.gc.playerAgentList[i]);
			}
		}
		if (list.Count > 0)
		{
			int num = global::UnityEngine.Random.Range(0, list.Count);
			agent = list[num];
			flag = false;
		}
		if (!flag)
		{
			Vector3 vector = this.gc.tileInfo.FindLocationNearLocation(agent.tr.position, agent, 0.32f, 3.84f, false, false);
			BombFalling bombFalling = this.gc.spawnerMain.SpawnBombFalling(vector, "Normal");
			base.StartCoroutine(bombFalling.DropBomb());
		}
	}

	public void FindBombsExplode()
	{
		if (this.gc.playerAgent.myQuests[0].questTarget1 != null && this.gc.playerAgent.myQuests[0].questTarget1.objectInvDatabase.HasItem("BigBomb"))
		{
			this.gc.spawnerMain.SpawnExplosion(this.gc.playerAgent.myQuests[0].questTarget1, this.gc.playerAgent.myQuests[0].questTarget1.tr.position, "Ridiculous");
		}
		if (this.gc.playerAgent.myQuests[0].questTarget2 != null && this.gc.playerAgent.myQuests[0].questTarget2.objectInvDatabase.HasItem("BigBomb"))
		{
			this.gc.spawnerMain.SpawnExplosion(this.gc.playerAgent.myQuests[0].questTarget2, this.gc.playerAgent.myQuests[0].questTarget2.tr.position, "Ridiculous");
		}
		if (this.gc.playerAgent.myQuests[0].questTarget3 != null && this.gc.playerAgent.myQuests[0].questTarget3.objectInvDatabase.HasItem("BigBomb"))
		{
			this.gc.spawnerMain.SpawnExplosion(this.gc.playerAgent.myQuests[0].questTarget3, this.gc.playerAgent.myQuests[0].questTarget3.tr.position, "Ridiculous");
		}
		this.PlayGiantBombAnimation();
		this.gc.playerAgent.objectMult.SpawnScreenEffect("GiantExplosion");
	}

	public void PlayGiantBombAnimation()
	{
		this.giantBombsExploded = true;
		this.gc.mainGUI.fader2.GetComponent<Fader>().GiantExplosionFade();
		this.gc.audioHandler.StopAllSounds();
		this.gc.stopThreeDSounds = true;
	}

	private IEnumerator Ooze()
	{
		Vector2 oozePos = new Vector2(this.gc.startingPoint.tr.position.x, this.gc.startingPoint.tr.position.y - 1.28f);
		OozeEdge myEdge = new OozeEdge();
		myEdge.oozeEdgePosition = oozePos;
		this.gc.tileInfo.oozeEdges.Add(myEdge);
		this.gc.tileInfo.SpillOoze(oozePos);
		this.gc.tileInfo.tilemapLiquid.Build();
		this.gc.spawnerMain.SpawnExplosion(null, new Vector3(oozePos.x, oozePos.y, 0f), "Ooze", false, -1, false, false);
		yield return new WaitForSeconds(1f);
		for (;;)
		{
			this.gc.tileInfo.ExpandOoze();
			float secondsToExpansion = global::UnityEngine.Random.Range(0.35f, 0.75f);
			secondsToExpansion -= (float)this.gc.tileInfo.oozeEdges.Count * 0.02f;
			secondsToExpansion = Mathf.Clamp(secondsToExpansion, 0.1f, 10f);
			yield return new WaitForSeconds(secondsToExpansion);
		}
		yield break;
	}

	private IEnumerator WarZone()
	{
		int butlerBots = 0;
		Vector3 elevatorPos = new Vector3(this.gc.elevatorDown.tr.position.x, this.gc.elevatorDown.tr.position.y - 0.64f, this.gc.elevatorDown.tr.position.z);
		Vector3 elevatorPos1_2 = new Vector3(this.gc.elevatorDown.tr.position.x - 0.64f, this.gc.elevatorDown.tr.position.y - 0.64f, this.gc.elevatorDown.tr.position.z);
		Vector3 elevatorPos1_3 = new Vector3(this.gc.elevatorDown.tr.position.x + 0.64f, this.gc.elevatorDown.tr.position.y - 0.64f, this.gc.elevatorDown.tr.position.z);
		Vector3 elevatorPos2 = new Vector3(this.gc.elevatorUp.tr.position.x, this.gc.elevatorUp.tr.position.y - 0.64f, this.gc.elevatorUp.tr.position.z);
		Vector3 elevatorPos2_2 = new Vector3(this.gc.elevatorUp.tr.position.x - 0.64f, this.gc.elevatorUp.tr.position.y - 0.64f, this.gc.elevatorUp.tr.position.z);
		Vector3 elevatorPos2_3 = new Vector3(this.gc.elevatorUp.tr.position.x + 0.64f, this.gc.elevatorUp.tr.position.y - 0.64f, this.gc.elevatorUp.tr.position.z);
		List<Manhole> manholeList = new List<Manhole>();
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			if (this.gc.objectRealList[i].objectName == "Manhole")
			{
				manholeList.Add(this.gc.objectRealList[i].GetComponent<Manhole>());
			}
		}
		for (;;)
		{
			int soldierCount = 0;
			int opponentCount = 0;
			int deadList = 0;
			int itemList = 0;
			int soldiersNearElevator = 0;
			int opponentsNearElevator = 0;
			bool requiredQuestsExist = false;
			for (int j = 0; j < this.gc.quests.mainQuestList.Count; j++)
			{
				Quest quest = this.gc.quests.mainQuestList[j];
				if (quest.questGiver == null && quest.questStatus != "Done" && quest.questStatus != "Failed")
				{
					requiredQuestsExist = true;
				}
			}
			requiredQuestsExist = true;
			for (int k = 0; k < this.gc.agentList.Count; k++)
			{
				Agent agent = this.gc.agentList[k];
				if (agent.agentName == "Soldier" && !agent.dead && agent.warZoneAgent)
				{
					soldierCount++;
					if (Vector2.Distance(agent.curPosition, elevatorPos2) < 14f)
					{
						soldiersNearElevator++;
					}
				}
				else if (agent.agentName == "Cannibal" && !agent.dead && agent.warZoneAgent)
				{
					opponentCount++;
					if (Vector2.Distance(agent.curPosition, elevatorPos) < 14f)
					{
						opponentsNearElevator++;
					}
				}
				if (agent.dead && !agent.fellInHole && !agent.disappeared && !this.gc.tileInfo.IsIndoors(agent.curPosition, false))
				{
					deadList++;
				}
			}
			for (int l = 0; l < this.gc.itemList.Count; l++)
			{
				Item item = this.gc.itemList[l];
				if (item.timeSinceSpawn > 3f && !item.fellInHole && !item.pickingUp && !item.destroyedForReal && !item.invItem.questItem && item.invItem.invItemName != "Key" && item.invItem.invItemName != "SafeCombination" && !this.gc.tileInfo.IsIndoors(item.curPosition, false) && item.canCleanUp)
				{
					itemList++;
				}
			}
			if (((deadList >= 10 || itemList > 10) && butlerBots == 0) || ((deadList >= 20 || itemList >= 20) && butlerBots == 1) || ((deadList >= 30 || itemList >= 30) && butlerBots == 2) || ((deadList >= 40 || itemList >= 40) && butlerBots == 3))
			{
				this.gc.spawnerMain.SpawnButlerBot();
				butlerBots++;
			}
			int numAgents = global::UnityEngine.Random.Range(1, 4);
			if (soldiersNearElevator >= 2 || opponentsNearElevator >= 2)
			{
				numAgents = 0;
			}
			int numSoldiers = numAgents;
			int numOpponents = numAgents;
			if (numAgents != 0)
			{
				if (opponentCount > soldierCount && Mathf.Abs(opponentCount - soldierCount) > 8)
				{
					numSoldiers = 3;
				}
				if (soldierCount > opponentCount && Mathf.Abs(soldierCount - opponentCount) > 8)
				{
					numOpponents = 3;
				}
			}
			string agentType = string.Empty;
			Vector3 investigatePos = Vector3.zero;
			if (requiredQuestsExist || opponentCount > 0)
			{
				agentType = "Soldier";
				investigatePos = Vector3.zero;
				if (soldierCount < 20)
				{
					Agent.gangCount++;
					for (int m = 0; m < numSoldiers; m++)
					{
						Vector3 vector = elevatorPos;
						if (m == 0)
						{
							vector = elevatorPos;
						}
						if (m == 1)
						{
							vector = elevatorPos1_2;
						}
						if (m == 2)
						{
							vector = elevatorPos1_3;
						}
						Agent agent2 = this.gc.spawnerMain.SpawnAgent(vector, null, agentType, "WarZoneHero", null);
						agent2.warZoneAgent = true;
						agent2.SetDefaultGoal("WanderFar");
						agent2.gang = Agent.gangCount;
						for (int n = 0; n < this.gc.agentList.Count; n++)
						{
							if (this.gc.agentList[n].gang == agent2.gang)
							{
								this.gc.agentList[n].gangMembers.Add(agent2);
								if (!agent2.gangMembers.Contains(this.gc.agentList[n]))
								{
									agent2.gangMembers.Add(this.gc.agentList[n]);
								}
							}
						}
						agent2.inventory.DontPlayPickupSounds(true);
						agent2.inventory.AddRandWeapon();
						agent2.inventory.DontPlayPickupSounds(false);
						agent2.brainUpdate.activeNextUpdate = true;
					}
				}
			}
			yield return null;
			if (requiredQuestsExist && opponentCount < 20)
			{
				agentType = "Cannibal";
				investigatePos = Vector3.zero;
				Agent.gangCount++;
				for (int num = 0; num < numOpponents; num++)
				{
					Manhole manhole = manholeList[global::UnityEngine.Random.Range(0, manholeList.Count)];
					Vector3 vector2 = manhole.curPosition;
					Agent agent3 = this.gc.spawnerMain.SpawnAgent(vector2, null, agentType, "WarZoneOpponent", null);
					agent3.warZoneAgent = true;
					agent3.objectMult.Networkrioter = true;
					agent3.noEnforcerAlert = true;
					agent3.SetDefaultGoal("WanderFar");
					agent3.gang = Agent.gangCount;
					for (int num2 = 0; num2 < this.gc.agentList.Count; num2++)
					{
						if (this.gc.agentList[num2].gang == agent3.gang)
						{
							this.gc.agentList[num2].gangMembers.Add(agent3);
							if (!agent3.gangMembers.Contains(this.gc.agentList[num2]))
							{
								agent3.gangMembers.Add(this.gc.agentList[num2]);
							}
						}
					}
					agent3.inventory.DontPlayPickupSounds(true);
					agent3.inventory.AddRandWeapon();
					agent3.inventory.DontPlayPickupSounds(false);
					agent3.brainUpdate.activeNextUpdate = true;
					Vector2 zero = Vector2.zero;
					switch (global::UnityEngine.Random.Range(0, 8))
					{
					case 0:
						zero = new Vector2(manhole.curPosition.x + 3f, manhole.curPosition.y);
						break;
					case 1:
						zero = new Vector2(manhole.curPosition.x - 3f, manhole.curPosition.y);
						break;
					case 2:
						zero = new Vector2(manhole.curPosition.x, manhole.curPosition.y + 3f);
						break;
					case 3:
						zero = new Vector2(manhole.curPosition.x, manhole.curPosition.y - 3f);
						break;
					case 4:
						zero = new Vector2(manhole.curPosition.x + 1.5f, manhole.curPosition.y + 1.5f);
						break;
					case 5:
						zero = new Vector2(manhole.curPosition.x - 1.5f, manhole.curPosition.y - 1.5f);
						break;
					case 6:
						zero = new Vector2(manhole.curPosition.x + 1.5f, manhole.curPosition.y - 1.5f);
						break;
					case 7:
						zero = new Vector2(manhole.curPosition.x - 1.5f, manhole.curPosition.y + 1.5f);
						break;
					}
					agent3.jumpDirection = zero - manhole.curPosition;
					agent3.jumpSpeed = 8f;
					agent3.pathing = 1;
					agent3.Jump();
				}
			}
			yield return new WaitForSeconds((float)global::UnityEngine.Random.Range(4, 6));
		}
		yield break;
	}

	private IEnumerator StatusEffectChange()
	{
		for (;;)
		{
			this.gc.playerAgent.objectMult.LevelFeelingEvent(1);
			base.StartCoroutine(this.StatusEffectChangeEffect());
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (!agent.dead && !agent.ghost && !agent.disappeared && !agent.teleporting && !agent.finishedLevel && !agent.reachedExit && !agent.fellInHole && !agent.objectAgent && (!agent.objectMultExtra.hidden || agent.isPlayer != 0))
				{
					string text = string.Empty;
					if (agent.isPlayer == 0)
					{
						do
						{
							text = this.gc.Choose<string>("Slow", "Fast", new string[]
							{
								"Strength", "Weak", "Paralyzed", "Accurate", "RegenerateHealth", "Confused", "Shrunk", "AlwaysCrit", "Invincible", "Invisible",
								"Resurrection", "Dizzy", "BadVision", "ElectroTouch", "HearingBlocked", "Frozen"
							});
						}
						while (text == agent.previousStatusEffectChange);
					}
					else
					{
						do
						{
							text = this.gc.Choose<string>("Slow", "Fast", new string[]
							{
								"Strength", "Weak", "Accurate", "RegenerateHealth", "IncreaseAllStats", "DecreaseAllStats", "Confused", "Giant", "AlwaysCrit", "Invincible",
								"Invisible", "Resurrection", "Dizzy", "ElectroTouch", "KillerThrower"
							});
						}
						while (text == agent.previousStatusEffectChange);
					}
					agent.statusEffects.AddStatusEffect(text, 10);
					agent.previousStatusEffectChange = text;
				}
			}
			yield return new WaitForSeconds(10f);
		}
		yield break;
	}

	public IEnumerator StatusEffectChangeEffect()
	{
		this.floorCover.GetComponent<tk2dSprite>().SortingOrder = 0;
		float myAlpha = 0f;
		byte myAlpha2 = 0;
		byte myAlpha3 = 0;
		this.gc.audioHandler.Play(this.gc.playerAgent, "RadiationBlast");
		int part2 = 0;
		do
		{
			if (part2 == 0)
			{
				myAlpha += 40f;
				if (myAlpha >= 255f)
				{
					myAlpha = 255f;
					part2++;
				}
			}
			else if (part2 == 1)
			{
				myAlpha -= 6f;
				if (myAlpha < 0f)
				{
					myAlpha = 0f;
				}
			}
			else
			{
				part2++;
			}
			myAlpha2 = (byte)(myAlpha / 1.5f);
			myAlpha3 = (byte)myAlpha;
			this.floorCover.color = new Color32(byte.MaxValue, 0, byte.MaxValue, myAlpha2);
			RenderSettings.ambientSkyColor = new Color32(byte.MaxValue, byte.MaxValue - myAlpha3, byte.MaxValue, byte.MaxValue);
			RenderSettings.ambientIntensity = 1f + myAlpha / 100f;
			yield return new WaitForFixedUpdate();
		}
		while (myAlpha != 0f);
		yield break;
	}

	public void EndLevelFeeling()
	{
		this.gc.levelFeeling = string.Empty;
		if (this.gc.multiplayerMode)
		{
			this.gc.playerAgent.objectMult.CallRpcEndLevelFeeling();
		}
	}
}
