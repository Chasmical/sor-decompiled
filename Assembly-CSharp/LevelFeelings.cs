using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelFeelings : MonoBehaviour
{
	private GameController gc;

	public bool startFeeling;

	public bool awoken;

	public bool giantBombsExploded;

	private void Awake()
	{
		this.gc = GameController.gameController;
		if (!this.awoken)
		{
			this.awoken = true;
			base.StartCoroutine(this.StartAfterNotification());
		}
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
		Debug.Log(this.gc.levelFeeling);
		yield break;
	}

	public string GetLevelFeeling()
	{
		if (this.gc.version == "Alpha E3")
		{
			return "PlanetOfApes";
		}
		string text = string.Empty;
		bool flag = false;
		while (!flag)
		{
			text = this.gc.rnd.RandomSelect("LevelFeelings", "Scenarios");
			DateTime dateTime = DateTime.UtcNow.ToUniversalTime();
			flag = true;
			if (this.gc.SpecialDate("HalloweenWeek") && (this.gc.sessionDataBig.specialLevelFeeling < 2 || this.gc.sessionDataBig.dailyRun) && (this.gc.sessionDataBig.curLevelEndless == 2 || this.gc.sessionDataBig.curLevelEndless == 3))
			{
				text = "Zombies";
				this.gc.sessionDataBig.specialLevelFeeling++;
			}
			if (this.gc.levelTheme == 0 && !this.gc.challenges.Contains("LevelFeelingsEveryLevel") && text == "FindBombs")
			{
				flag = false;
			}
			if (this.gc.levelTheme != 2 && text == "HarmAtIntervals")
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
		}
		return text;
	}

	public bool DoesNextLevelHaveFeeling(bool alreadyNextLevel)
	{
		int num;
		int num2;
		if (!alreadyNextLevel)
		{
			if (this.gc.challenges.Contains("Endless"))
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
		else if (this.gc.challenges.Contains("Endless"))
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
		if (this.gc.challenges.Contains("NoLevelFeelings"))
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
			this.RemoveOutdoorAgents();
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
		else if (this.gc.levelFeeling == "HarmAtIntervals")
		{
			this.RemoveOutdoorAgents();
		}
		else if (!(this.gc.levelFeeling == "DropBombs"))
		{
			if (this.gc.levelFeeling == "FindBombs")
			{
				this.gc.quests.oneQuest = "FindBombs";
			}
			else if (this.gc.levelFeeling == "Mines")
			{
				int num8 = (int)((float)global::UnityEngine.Random.Range(50, 60) * this.gc.loadLevel.levelSizeModifier);
				for (int num9 = 0; num9 < num8; num9++)
				{
					Vector2 vector5 = Vector2.zero;
					int num10 = 0;
					do
					{
						vector5 = this.gc.tileInfo.FindRandLocationGeneral(1f);
						num10++;
					}
					while ((vector5 == Vector2.zero || Vector2.Distance(vector5, this.gc.playerAgent.tr.position) < 5f) && num10 < 100);
					num10 = 0;
					if (vector5 == Vector2.zero)
					{
						do
						{
							vector5 = this.gc.tileInfo.FindRandLocationGeneral();
							num10++;
						}
						while ((vector5 == Vector2.zero || Vector2.Distance(vector5, this.gc.playerAgent.tr.position) < 5f) && num10 < 50);
					}
					ObjectReal objectReal2 = this.gc.spawnerMain.spawnObjectReal(vector5, null, "Mine");
				}
			}
		}
	}

	public void RemoveOutdoorAgents()
	{
		List<Agent> list = new List<Agent>();
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (agent.isPlayer == 0)
			{
				if (!this.gc.tileInfo.IsIndoors(agent.tr.position))
				{
					list.Add(agent);
				}
				else
				{
					bool flag = false;
					while (!flag)
					{
						flag = true;
						foreach (Interest interest in agent.interests)
						{
							if (!this.gc.tileInfo.IsIndoors(interest.playfieldObject.tr.position))
							{
								agent.interests.Remove(interest);
								flag = false;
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
			if (agent.ownerID == 0 && agent.isPlayer == 0 && !this.gc.tileInfo.IsIndoors(agent.tr.position) && agent.agentName != "Cop")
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
		tk2dSprite floorCover = GameObject.Find("FloorCover").GetComponent<tk2dSprite>();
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
						if (!this.gc.tileInfo.IsIndoors(agent.tr.position) && !agent.finishedLevel && !agent.reachedExit && !agent.ghost && !agent.objectMultExtra.hidden && (!this.gc.mainGUI.questNotification.gameIsOver || !agent.disappeared || agent.objectAgent) && (agent.isPlayer == 0 || agent.localPlayer))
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
			floorCover.color = new Color32(9, byte.MaxValue, 33, myAlpha2);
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

	public void EndLevelFeeling()
	{
		this.gc.levelFeeling = string.Empty;
		if (this.gc.multiplayerMode)
		{
			this.gc.playerAgent.objectMult.CallRpcEndLevelFeeling();
		}
	}
}
