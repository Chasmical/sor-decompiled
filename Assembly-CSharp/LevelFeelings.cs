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
		while (Time.timeScale == 0f)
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
		if (this.gc.loadLevel.LevelContainsMayor())
		{
			return "";
		}
		string text = "";
		bool flag = false;
		int num = 0;
		while (!flag && num < 200)
		{
			text = this.gc.rnd.RandomSelect("LevelFeelings", "Scenarios");
			DateTime.UtcNow.ToUniversalTime();
			flag = true;
			if (this.gc.challenges.Contains("NoD_" + text))
			{
				flag = false;
			}
			if (this.gc.levelTheme == 0 && !this.gc.challenges.Contains("LevelFeelingsEveryLevel") && text == "FindBombs")
			{
				flag = false;
			}
			if (this.gc.levelTheme == 2 && (text == "HarmAtIntervals" || text == "Lockdown"))
			{
				flag = false;
			}
			if (this.gc.loadLevel.hasLockdownWalls && text == "FindBombs")
			{
				flag = false;
			}
			if ((this.gc.challenges.Contains("TimeLimit") || this.gc.challenges.Contains("TimeLimit2") || this.gc.challenges.Contains("TimeLimitQuestsGiveMoreTime")) && (text == "FindBombs" || text == "HarmAtIntervals"))
			{
				flag = false;
			}
			if ((this.gc.challenges.Contains("ZombieMutator") || this.gc.challenges.Contains("ZombiesWelcome")) && text == "Zombies")
			{
				flag = false;
			}
			if (this.gc.challenges.Contains("CannibalsDontAttack") && text == "WarZone")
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
					if (agent.agentName == "Cannibal" || agent.bigQuest == "Bouncer")
					{
						flag = false;
					}
				}
				if (this.gc.multiplayerMode && this.gc.serverPlayer && (this.gc.networkManagerB.nextCharacter.Contains("Cannibal") || this.gc.networkManagerB.nextCharacter.Contains("Bouncer")))
				{
					flag = false;
				}
				if (this.gc.demoMode)
				{
					flag = false;
				}
			}
			if (text == "Lockdown")
			{
				for (int j = 0; j < this.gc.playerAgentList.Count; j++)
				{
					Agent agent2 = this.gc.playerAgentList[j];
					if (agent2.agentName == "Cop" || agent2.enforcer || agent2.agentName == "MechPilot" || agent2.statusEffects.hasTrait("MustPayCops") || agent2.statusEffects.hasSpecialAbility("MechTransform") || agent2.bigQuest == "Courier" || agent2.bigQuest == "Guard" || agent2.bigQuest == "Bouncer")
					{
						flag = false;
					}
				}
				if (this.gc.multiplayerMode && this.gc.serverPlayer && (this.gc.networkManagerB.nextCharacter.Contains("Cop") || this.gc.networkManagerB.nextCharacter.Contains("Courier") || this.gc.networkManagerB.nextCharacter.Contains("Guard") || this.gc.networkManagerB.nextCharacter.Contains("MechPilot") || this.gc.networkManagerB.nextCharacter.Contains("Bouncer")))
				{
					flag = false;
				}
			}
			if (text == "DropBombs")
			{
				for (int k = 0; k < this.gc.playerAgentList.Count; k++)
				{
					if (this.gc.playerAgentList[k].bigQuest == "Alien")
					{
						flag = false;
					}
				}
				if (this.gc.multiplayerMode && this.gc.serverPlayer && this.gc.networkManagerB.nextCharacter.Contains("Alien"))
				{
					flag = false;
				}
			}
			if (text == "Ooze")
			{
				for (int l = 0; l < this.gc.playerAgentList.Count; l++)
				{
					Agent agent3 = this.gc.playerAgentList[l];
					if (agent3.bigQuest == "Courier" || agent3.bigQuest == "Guard" || agent3.bigQuest == "Bouncer")
					{
						flag = false;
					}
				}
				if (this.gc.multiplayerMode && this.gc.serverPlayer && (this.gc.networkManagerB.nextCharacter.Contains("Courier") || this.gc.networkManagerB.nextCharacter.Contains("Guard") || this.gc.networkManagerB.nextCharacter.Contains("Bouncer")))
				{
					flag = false;
				}
			}
			if (text == "Bounty")
			{
				for (int m = 0; m < this.gc.playerAgentList.Count; m++)
				{
					Agent agent4 = this.gc.playerAgentList[m];
					if (agent4.agentName == "ShapeShifter" || agent4.agentName == "Slavemaster" || agent4.agentName == "Zombie")
					{
						flag = false;
					}
					if (agent4.statusEffects.hasTrait("EveryoneHatesZombie") || agent4.statusEffects.hasTrait("Naked") || agent4.statusEffects.hasTrait("RandomPeopleSecretHate"))
					{
						flag = false;
					}
				}
				if (this.gc.multiplayerMode && this.gc.serverPlayer && (this.gc.networkManagerB.nextCharacter.Contains("ShapeShifter") || this.gc.networkManagerB.nextCharacter.Contains("Slavemaster") || this.gc.networkManagerB.nextCharacter.Contains("Zombie")))
				{
					flag = false;
				}
			}
			text == "Zombies";
			if (text == "HarmAtIntervals")
			{
				for (int n = 0; n < this.gc.playerAgentList.Count; n++)
				{
					Agent agent5 = this.gc.playerAgentList[n];
					if (agent5.inhuman || agent5.bigQuest == "Courier")
					{
						flag = false;
					}
				}
				if (this.gc.multiplayerMode && this.gc.serverPlayer && this.gc.networkManagerB.nextCharacter.Contains("Courier"))
				{
					flag = false;
				}
			}
			if (text == "StatusEffectChange")
			{
				for (int num2 = 0; num2 < this.gc.playerAgentList.Count; num2++)
				{
					Agent agent6 = this.gc.playerAgentList[num2];
					if (agent6.inhuman || agent6.bigQuest == "Courier")
					{
						flag = false;
					}
				}
			}
			if (this.gc.audioHandler.newCraig)
			{
				if (this.gc.sessionDataBig.curLevelEndless == 2 || this.gc.sessionDataBig.curLevelEndless == 3)
				{
					text = "StatusEffectChange";
				}
				flag = true;
			}
			num++;
		}
		if (!flag)
		{
			text = "";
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
		if (this.gc.challenges.Contains("Endless"))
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
		try
		{
			if (!this.gc.challenges.Contains("NoLevelFeelings") && !this.CanceledAllLevelFeelings() && !this.gc.oneTimeVersion)
			{
				if (this.gc.customLevel)
				{
					if (this.gc.loadLevel.customLevel.levelDisaster == "None")
					{
						this.gc.levelFeeling = "";
					}
					else
					{
						this.gc.levelFeeling = this.gc.loadLevel.customLevel.levelDisaster;
					}
				}
				else if (this.gc.challenges.Contains("QuickGame") || this.gc.loadLevel.quickGame)
				{
					if (((!this.gc.sessionDataBig.challenges.Contains("Endless") && (this.gc.sessionDataBig.curLevel == 4 || this.gc.sessionDataBig.curLevel == 8 || this.gc.sessionDataBig.curLevel == 10)) || (this.gc.sessionDataBig.challenges.Contains("Endless") && this.gc.sessionDataBig.curLevelEndless % 4 == 0) || this.gc.sessionDataBig.challenges.Contains("LevelFeelingsEveryLevel")) && (this.gc.levelFeeling == "" || this.gc.levelFeeling == null))
					{
						if (this.gc.sessionData.nextLevelFeeling != "" && this.gc.sessionData.nextLevelFeeling != null)
						{
							this.gc.levelFeeling = this.gc.sessionData.nextLevelFeeling;
							this.gc.sessionData.nextLevelFeeling = "";
						}
						else
						{
							this.gc.levelFeeling = this.GetLevelFeeling();
						}
					}
				}
				else if ((this.gc.sessionDataBig.curLevel == 3 || this.gc.sessionDataBig.curLevel == 6 || this.gc.sessionDataBig.curLevel == 9 || this.gc.sessionDataBig.curLevel == 12 || this.gc.sessionDataBig.curLevel == 15 || (this.gc.sessionDataBig.challenges.Contains("Endless") && this.gc.sessionDataBig.curLevel % 3 == 0) || this.gc.sessionDataBig.challenges.Contains("LevelFeelingsEveryLevel")) && (this.gc.levelFeeling == "" || this.gc.levelFeeling == null))
				{
					if (this.gc.sessionData.nextLevelFeeling != "" && this.gc.sessionData.nextLevelFeeling != null)
					{
						this.gc.levelFeeling = this.gc.sessionData.nextLevelFeeling;
						this.gc.sessionData.nextLevelFeeling = "";
					}
					else
					{
						this.gc.levelFeeling = this.GetLevelFeeling();
					}
				}
				if (this.gc.levelFeeling == "Lockdown")
				{
					try
					{
						this.gc.policeLockdown = true;
						this.RemoveOutdoorAgents("Lockdown");
						for (int i = 0; i < this.gc.agentList.Count; i++)
						{
							Agent agent = this.gc.agentList[i];
							if (agent.ownerID > 0)
							{
								if (agent.oma.modProtectsProperty == 0)
								{
									agent.oma.modProtectsProperty = 2;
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
							if (agent.agentName == "Cop" || agent.agentName == "Cop2")
							{
								agent.oma.modProtectsProperty = 1;
							}
						}
						base.StartCoroutine(this.LockDoors());
						goto IL_0E62;
					}
					catch
					{
						Debug.LogError("Error in StartLevelFeelings: Lockdown");
						goto IL_0E62;
					}
				}
				if (this.gc.levelFeeling == "Riot")
				{
					this.Riot();
				}
				else
				{
					if (this.gc.levelFeeling == "Zombies")
					{
						try
						{
							int num = global::UnityEngine.Random.Range(25, 36);
							for (int k = 0; k < num; k++)
							{
								Vector2 vector = Vector2.zero;
								int num2 = 0;
								do
								{
									vector = this.gc.tileInfo.FindRandLocationGeneral(0.32f);
								}
								while ((vector == Vector2.zero || Vector2.Distance(vector, this.gc.playerAgent.tr.position) < 20f) && num2 < 200);
								if (vector != Vector2.zero)
								{
									string text = "Zombie";
									Agent agent3 = this.gc.spawnerMain.SpawnAgent(vector, null, text);
									agent3.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
									agent3.lowerItemChance = true;
									global::UnityEngine.Object.Destroy(agent3.nonQuestObjectMarker);
								}
							}
							goto IL_0E62;
						}
						catch
						{
							Debug.LogError("Error in StartLevelFeelings: Zombies");
							goto IL_0E62;
						}
					}
					if (this.gc.levelFeeling == "Killer")
					{
						try
						{
							Vector2 vector2 = Vector2.zero;
							int num3 = 0;
							int num4 = 40;
							do
							{
								vector2 = this.gc.tileInfo.FindRandLocationGeneral(0.32f);
								num3++;
								if (num3 > 100)
								{
									num4 = 20;
								}
							}
							while ((vector2 == Vector2.zero || Vector2.Distance(vector2, this.gc.playerAgent.tr.position) < (float)num4) && num3 < 300);
							this.gc.spawnerMain.SpawnAgent(vector2, null, "Robot");
							goto IL_0E62;
						}
						catch
						{
							Debug.LogError("Error in StartLevelFeelings: Killer");
							goto IL_0E62;
						}
					}
					if (this.gc.levelFeeling == "PlanetOfApes")
					{
						try
						{
							for (int l = 0; l < this.gc.agentList.Count; l++)
							{
								Agent agent4 = this.gc.agentList[l];
								agent4.agentHitboxScript.chooseSkinColor(agent4.agentName);
								agent4.agentHitboxScript.chooseHairType(agent4.agentName);
								agent4.agentHitboxScript.chooseHairColor(agent4.agentName, false);
								agent4.agentHitboxScript.chooseFacialHairType(agent4.agentName);
							}
							Vector2 vector3 = new Vector2(47.41f, 59.1f);
							Agent agent5 = this.gc.spawnerMain.SpawnAgent(vector3, null, "Gorilla");
							agent5.movement.RotateToAngleTransform(270f);
							agent5.statusEffects.AddTrait("ActualGiant");
							agent5.statusEffects.AddStatusEffect("Giant");
							agent5.healthMax = 1000f;
							agent5.health = 1000f;
							agent5.SetSpeed(0);
							agent5.SetDefaultGoal("Idle");
							for (int m = 0; m < this.gc.playerAgentList.Count; m++)
							{
								agent5.relationships.SetRelHate(this.gc.playerAgentList[m], 5);
								this.gc.playerAgentList[m].relationships.SetRelHate(agent5, 5);
							}
							goto IL_0E62;
						}
						catch
						{
							Debug.LogError("Error in StartLevelFeelings: PlanetOfApes");
							goto IL_0E62;
						}
					}
					if (this.gc.levelFeeling == "Bounty")
					{
						try
						{
							int num5 = (int)(16f * this.gc.loadLevel.levelSizeModifier);
							List<Agent> list = new List<Agent>();
							for (int n = 0; n < this.gc.agentList.Count; n++)
							{
								Agent agent6 = this.gc.agentList[n];
								if (agent6.isPlayer == 0 && !agent6.QuestInvolvementFull() && agent6.oma.modProtectsProperty != 1 && this.gc.tileInfo.GetTileData(agent6.tr.position).prison == 0 && !agent6.ghost && agent6.gang == 0 && agent6.agentName != "UpperCruster" && agent6.agentName != "ButlerBot" && agent6.agentName != "CopBot" && agent6.agentName != "RobotPlayer" && agent6.agentName != "Alien" && !agent6.enforcer && !agent6.cantBeBountyHunter && !agent6.arenaBattler && (!(agent6.agentName == "Slavemaster") || (!(agent6.agentName == "Slavemaster") && !agent6.statusEffects.hasSpecialAbility("Enslave") && !(agent6.agentName == "Slave"))))
								{
									bool flag = true;
									for (int num6 = 0; num6 < this.gc.playerAgentList.Count; num6++)
									{
										Agent agent7 = this.gc.playerAgentList[num6];
										if (agent6.relationships.GetRelCode(agent7) == relStatus.Hostile)
										{
											flag = false;
										}
										if (agent7.statusEffects.hasTrait("Bodyguard") && (agent6.agentName == "Shopkeeper" || agent6.agentName == "DrugDealer" || agent6.agentName == "Bartender"))
										{
											flag = false;
											for (int num7 = 0; num7 < this.gc.agentList.Count; num7++)
											{
												Agent agent8 = this.gc.agentList[num7];
												if (agent8.startingChunk == agent6.startingChunk && agent8.ownerID == agent6.ownerID && agent8.startingChunk != 0)
												{
													agent8.cantBeBountyHunter = true;
												}
											}
										}
									}
									if (flag)
									{
										list.Add(agent6);
									}
								}
							}
							bool flag2;
							do
							{
								flag2 = true;
								for (int num8 = 0; num8 < list.Count; num8++)
								{
									if (list[num8].cantBeBountyHunter)
									{
										list.Remove(list[num8]);
										flag2 = false;
										break;
									}
								}
							}
							while (!flag2);
							if (list.Count < num5)
							{
								num5 = list.Count;
							}
							for (int num9 = 0; num9 < num5; num9++)
							{
								Agent agent9 = list[global::UnityEngine.Random.Range(0, list.Count)];
								agent9.bountyHunter = true;
								list.Remove(agent9);
								agent9.inventory.DontPlayPickupSounds(true);
								InvItem invItem = agent9.inventory.AddRandWeapon();
								agent9.inventory.EquipWeapon(agent9.inventory.fist);
								agent9.inventory.DontPlayPickupSounds(false);
								if (invItem != null && invItem.itemType == "WeaponProjectile")
								{
									agent9.bountyHunterProjectileWeapon = true;
								}
								for (int num10 = 0; num10 < this.gc.playerAgentList.Count; num10++)
								{
									agent9.relationships.SetSecretHate(this.gc.playerAgentList[num10], true);
								}
							}
							goto IL_0E62;
						}
						catch
						{
							Debug.LogError("Error in StartLevelFeelings: Bounty");
							goto IL_0E62;
						}
					}
					if (this.gc.levelFeeling == "HarmAtIntervals")
					{
						this.RemoveOutdoorAgents("HarmAtIntervals");
					}
					else if (!(this.gc.levelFeeling == "DropBombs"))
					{
						if (this.gc.levelFeeling == "FindBombs")
						{
							this.gc.quests.oneQuest = "FindBombs";
						}
						else
						{
							if (this.gc.levelFeeling == "Mines")
							{
								try
								{
									int num11 = (int)((float)global::UnityEngine.Random.Range(50, 60) * this.gc.loadLevel.levelSizeModifier);
									for (int num12 = 0; num12 < num11; num12++)
									{
										Vector2 vector4 = Vector2.zero;
										int num13 = 0;
										do
										{
											vector4 = this.gc.tileInfo.FindRandLocationGeneral(1f);
											num13++;
										}
										while ((vector4 == Vector2.zero || Vector2.Distance(vector4, this.gc.playerAgent.tr.position) < 5f) && num13 < 100);
										num13 = 0;
										if (vector4 == Vector2.zero)
										{
											do
											{
												vector4 = this.gc.tileInfo.FindRandLocationGeneral();
												num13++;
											}
											while ((vector4 == Vector2.zero || Vector2.Distance(vector4, this.gc.playerAgent.tr.position) < 5f) && num13 < 50);
										}
										this.gc.spawnerMain.spawnObjectReal(vector4, null, "Mine");
									}
									goto IL_0E62;
								}
								catch
								{
									Debug.LogError("Error in StartLevelFeelings: Mines");
									goto IL_0E62;
								}
							}
							if (this.gc.levelFeeling == "WarZone")
							{
								this.RemoveOutdoorAgents("WarZone");
							}
						}
					}
				}
				IL_0E62:;
			}
		}
		catch
		{
			Debug.LogError("Error in StartLevelFeelings");
		}
	}

	private IEnumerator LockDoors()
	{
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		yield return null;
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			ObjectReal objectReal = this.gc.objectRealList[i];
			if (objectReal.objectName == "Door")
			{
				Door door = (Door)objectReal;
				if (door.outsideDoor)
				{
					door.Lock();
				}
			}
		}
		yield break;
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
				if (this.gc.tileInfo.IsIndoors(agent.tr.position, false))
				{
					flag = false;
				}
				if (removalType == "Lockdown" && agent.enforcer)
				{
					flag = false;
				}
				if (agent.agentName == "Soldier")
				{
					flag = false;
				}
				if (agent.ghost)
				{
					flag = false;
				}
				TileData tileData = this.gc.tileInfo.GetTileData(agent.tr.position);
				if (tileData.floorMaterial == floorMaterialType.Pool || tileData.floorMaterial == floorMaterialType.CityParkFloor || tileData.floorMaterial3 == floorMaterialType.Pool || tileData.floorMaterial3 == floorMaterialType.CityParkFloor)
				{
					flag = true;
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
		global::UnityEngine.Random.Range(30, 41);
		for (int i = 0; i < 35; i++)
		{
			Vector2 vector = Vector2.zero;
			int num = 0;
			do
			{
				vector = this.gc.tileInfo.FindRandLocationGeneral(0.32f);
			}
			while ((vector == Vector2.zero || Vector2.Distance(vector, this.gc.playerAgent.tr.position) < 20f) && num < 200);
			if (vector != Vector2.zero)
			{
				string text;
				do
				{
					text = this.gc.rnd.RandomSelect("SlumsAgent", "Agents");
				}
				while (text == "" || text == "OfficeDrone");
				Agent agent = this.gc.spawnerMain.SpawnAgent(vector, null, text);
				agent.movement.RotateToAngleTransform((float)global::UnityEngine.Random.Range(0, 360));
				agent.lowerItemChance = true;
				agent.oma.rioter = true;
				global::UnityEngine.Object.Destroy(agent.nonQuestObjectMarker);
			}
		}
		base.Invoke("Riot2", 0.1f);
	}

	public void Riot2()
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
					if (agent2 != agent && (rel == "Neutral" || rel == "Annoyed" || rel == "Friendly") && agent.agentName != "Slave" && (!agent2.statusEffects.hasTrait("GenericAgentsAligned") || !(agent.agentName == "Hobo")) && (!agent2.statusEffects.hasTrait("MafiaAligned") || !(agent.agentName == "Mafia")) && (!agent2.statusEffects.hasTrait("CannibalsNeutral") || !(agent.agentName == "Cannibal")))
					{
						agent.relationships.SetRel(agent2, "Hateful");
						agent.relationships.SetRelHate(agent2, 5);
						agent.relationships.SetRelInitial(agent2, "Hateful");
					}
				}
				agent.oma.rioter = true;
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
					int num = part2;
					part2 = num + 1;
					for (int i = 0; i < this.gc.agentList.Count; i++)
					{
						Agent agent = this.gc.agentList[i];
						if (!this.gc.tileInfo.IsIndoors(agent.tr.position, false) && !agent.finishedLevel && !agent.reachedExit && !agent.objectAgent && !agent.ghost && !agent.inhuman && (!agent.oma.hidden || agent.isPlayer != 0) && !agent.fellInHole && (!this.gc.mainGUI.questNotification.gameIsOver || !agent.disappeared) && (agent.isPlayer == 0 || agent.localPlayer) && (this.gc.serverPlayer || agent.localPlayer))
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
				int num = part2;
				part2 = num + 1;
			}
			byte b = (byte)(myAlpha / 1.5f);
			byte b2 = (byte)myAlpha;
			this.floorCover.color = new Color32(9, byte.MaxValue, 33, b);
			RenderSettings.ambientSkyColor = new Color32(byte.MaxValue - b2, byte.MaxValue, byte.MaxValue - b2, byte.MaxValue);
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
		try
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
		}
		catch
		{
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
		Vector2 vector = new Vector2(this.gc.startingPoint.tr.position.x, this.gc.startingPoint.tr.position.y - 1.28f);
		OozeEdge oozeEdge = new OozeEdge();
		oozeEdge.oozeEdgePosition = vector;
		this.gc.tileInfo.oozeEdges.Add(oozeEdge);
		this.gc.tileInfo.SpillOoze(vector);
		this.gc.tileInfo.tilemapLiquid.Build();
		this.gc.spawnerMain.SpawnExplosion(null, new Vector3(vector.x, vector.y, 0f), "Ooze", false, -1, false, false);
		yield return new WaitForSeconds(1f);
		for (;;)
		{
			this.gc.tileInfo.ExpandOoze();
			float num = global::UnityEngine.Random.Range(0.35f, 0.75f);
			num -= (float)this.gc.tileInfo.oozeEdges.Count * 0.02f;
			num = Mathf.Clamp(num, 0.1f, 10f);
			yield return new WaitForSeconds(num);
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
		new Vector3(this.gc.elevatorUp.tr.position.x - 0.64f, this.gc.elevatorUp.tr.position.y - 0.64f, this.gc.elevatorUp.tr.position.z);
		new Vector3(this.gc.elevatorUp.tr.position.x + 0.64f, this.gc.elevatorUp.tr.position.y - 0.64f, this.gc.elevatorUp.tr.position.z);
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
			int num = 0;
			int opponentCount = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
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
					num++;
					if (Vector2.Distance(agent.curPosition, elevatorPos2) < 14f)
					{
						num4++;
					}
				}
				else if (agent.agentName == "Cannibal" && !agent.dead && agent.warZoneAgent)
				{
					int num6 = opponentCount;
					opponentCount = num6 + 1;
					if (Vector2.Distance(agent.curPosition, elevatorPos) < 14f)
					{
						num5++;
					}
				}
				if (agent.dead && !agent.FellInHole() && !agent.disappeared && !this.gc.tileInfo.IsIndoors(agent.curPosition, false))
				{
					num2++;
				}
			}
			for (int l = 0; l < this.gc.itemList.Count; l++)
			{
				Item item = this.gc.itemList[l];
				if (item.timeSinceSpawn > 3f && !item.fellInHole && !item.pickingUp && !item.destroyedForReal && !item.invItem.questItem && item.invItem.invItemName != "Key" && item.invItem.invItemName != "SafeCombination" && !this.gc.tileInfo.IsIndoors(item.curPosition, false) && item.canCleanUp)
				{
					num3++;
				}
			}
			if (((num2 >= 10 || num3 > 10) && butlerBots == 0) || ((num2 >= 20 || num3 >= 20) && butlerBots == 1) || ((num2 >= 30 || num3 >= 30) && butlerBots == 2) || ((num2 >= 40 || num3 >= 40) && butlerBots == 3))
			{
				int num6;
				if (butlerBots == 0)
				{
					this.gc.spawnerMain.SpawnButlerBot();
					num6 = butlerBots;
					butlerBots = num6 + 1;
				}
				this.gc.spawnerMain.SpawnButlerBot();
				num6 = butlerBots;
				butlerBots = num6 + 1;
			}
			int num7 = global::UnityEngine.Random.Range(1, 4);
			if (num4 >= 2 || num5 >= 2)
			{
				num7 = 0;
			}
			int num8 = num7;
			int numOpponents = num7;
			if (num7 != 0)
			{
				if (opponentCount > num && Mathf.Abs(opponentCount - num) > 8)
				{
					num8 = 3;
				}
				if (num > opponentCount && Mathf.Abs(num - opponentCount) > 8)
				{
					numOpponents = 3;
				}
			}
			Vector3 zero = Vector3.zero;
			if (requiredQuestsExist || opponentCount > 0)
			{
				string text = "Soldier";
				Vector3 zero2 = Vector3.zero;
				if (num < 16)
				{
					Agent.gangCount++;
					for (int m = 0; m < num8; m++)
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
						Agent agent2 = this.gc.spawnerMain.SpawnAgent(vector, null, text, "WarZoneHero", null);
						agent2.warZoneAgent = true;
						agent2.warZoneHero = true;
						agent2.losCheckAtIntervals = false;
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
			if (requiredQuestsExist && opponentCount < 16)
			{
				string text = "Cannibal";
				Vector3 zero3 = Vector3.zero;
				Agent.gangCount++;
				for (int num9 = 0; num9 < numOpponents; num9++)
				{
					Manhole manhole = manholeList[global::UnityEngine.Random.Range(0, manholeList.Count)];
					Vector3 vector2 = manhole.curPosition;
					Agent agent3 = this.gc.spawnerMain.SpawnAgent(vector2, null, text, "WarZoneOpponent", null);
					agent3.warZoneAgent = true;
					agent3.warZoneOpponent = true;
					agent3.losCheckAtIntervals = false;
					agent3.oma.rioter = true;
					agent3.noEnforcerAlert = true;
					agent3.SetDefaultGoal("WanderFar");
					agent3.gang = Agent.gangCount;
					for (int num10 = 0; num10 < this.gc.agentList.Count; num10++)
					{
						if (this.gc.agentList[num10].gang == agent3.gang)
						{
							this.gc.agentList[num10].gangMembers.Add(agent3);
							if (!agent3.gangMembers.Contains(this.gc.agentList[num10]))
							{
								agent3.gangMembers.Add(this.gc.agentList[num10]);
							}
						}
					}
					agent3.inventory.DontPlayPickupSounds(true);
					agent3.inventory.AddRandWeapon();
					agent3.inventory.DontPlayPickupSounds(false);
					agent3.brainUpdate.activeNextUpdate = true;
					if (agent3.AgentOnCamera() || this.gc.multiplayerMode)
					{
						Vector2 zero4 = Vector2.zero;
						switch (global::UnityEngine.Random.Range(0, 8))
						{
						case 0:
							zero4 = new Vector2(manhole.curPosition.x + 3f, manhole.curPosition.y);
							break;
						case 1:
							zero4 = new Vector2(manhole.curPosition.x - 3f, manhole.curPosition.y);
							break;
						case 2:
							zero4 = new Vector2(manhole.curPosition.x, manhole.curPosition.y + 3f);
							break;
						case 3:
							zero4 = new Vector2(manhole.curPosition.x, manhole.curPosition.y - 3f);
							break;
						case 4:
							zero4 = new Vector2(manhole.curPosition.x + 1.5f, manhole.curPosition.y + 1.5f);
							break;
						case 5:
							zero4 = new Vector2(manhole.curPosition.x - 1.5f, manhole.curPosition.y - 1.5f);
							break;
						case 6:
							zero4 = new Vector2(manhole.curPosition.x + 1.5f, manhole.curPosition.y - 1.5f);
							break;
						case 7:
							zero4 = new Vector2(manhole.curPosition.x - 1.5f, manhole.curPosition.y + 1.5f);
							break;
						}
						agent3.jumpDirection = zero4 - manhole.curPosition;
						agent3.jumpSpeed = 8f;
						agent3.pathing = 1;
						agent3.Jump();
					}
					else
					{
						Vector2 zero5 = Vector2.zero;
						switch (global::UnityEngine.Random.Range(0, 4))
						{
						case 0:
							zero5 = new Vector2(manhole.curPosition.x + 0.64f, manhole.curPosition.y);
							break;
						case 1:
							zero5 = new Vector2(manhole.curPosition.x - 0.64f, manhole.curPosition.y);
							break;
						case 2:
							zero5 = new Vector2(manhole.curPosition.x, manhole.curPosition.y + 0.64f);
							break;
						case 3:
							zero5 = new Vector2(manhole.curPosition.x, manhole.curPosition.y - 0.64f);
							break;
						}
						agent3.tr.position = zero5;
					}
				}
			}
			yield return new WaitForSeconds((float)global::UnityEngine.Random.Range(6, 8));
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
				if (!agent.dead && !agent.ghost && !agent.disappeared && !agent.teleporting && !agent.finishedLevel && !agent.reachedExit && !agent.FellInHole() && !agent.fakeDead && !agent.objectAgent && (!agent.oma.hidden || agent.isPlayer != 0))
				{
					string text;
					if (agent.isPlayer == 0)
					{
						bool flag;
						do
						{
							flag = true;
							text = this.gc.Choose<string>("Slow", "Fast", new string[]
							{
								"Strength", "Weak", "Paralyzed", "Accurate", "RegenerateHealth", "Confused", "Shrunk", "AlwaysCrit", "Invincible", "Invisible",
								"Resurrection", "Dizzy", "BadVision", "ElectroTouch", "HearingBlocked", "Frozen"
							});
							if (agent.oma.bodyGuarded && (text == "Dizzy" || text == "Frozen" || text == "Confused" || text == "Paralyzed" || text == "Shrunk"))
							{
								flag = false;
							}
						}
						while (text == agent.previousStatusEffectChange || !flag);
					}
					else
					{
						bool flag2;
						do
						{
							flag2 = true;
							text = this.gc.Choose<string>("Slow", "Fast", new string[]
							{
								"Strength", "Weak", "Accurate", "RegenerateHealth", "Confused", "Giant", "AlwaysCrit", "Invincible", "Invisible", "Resurrection",
								"Dizzy", "ElectroTouch", "KillerThrower"
							});
							if ((agent.shapeShifter || agent.originalWerewolf) && (text == "IncreaseAllStats" || text == "DecreaseAllStats"))
							{
								flag2 = false;
							}
							if (agent.bigQuest == "Courier" && text == "Dizzy")
							{
								flag2 = false;
							}
						}
						while (text == agent.previousStatusEffectChange || !flag2);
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
		this.gc.audioHandler.Play(this.gc.playerAgent, "StatusEffectShift");
		int part2 = 0;
		do
		{
			if (part2 == 0)
			{
				myAlpha += 40f;
				if (myAlpha >= 255f)
				{
					myAlpha = 255f;
					int num = part2;
					part2 = num + 1;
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
				int num = part2;
				part2 = num + 1;
			}
			byte b = (byte)(myAlpha / 1.5f);
			byte b2 = (byte)myAlpha;
			this.floorCover.color = new Color32(byte.MaxValue, 0, byte.MaxValue, b);
			RenderSettings.ambientSkyColor = new Color32(byte.MaxValue, byte.MaxValue - b2, byte.MaxValue, byte.MaxValue);
			RenderSettings.ambientIntensity = 1f + myAlpha / 100f;
			yield return new WaitForFixedUpdate();
		}
		while (myAlpha != 0f);
		yield break;
	}

	public void EndLevelFeeling()
	{
		this.gc.levelFeeling = "";
		if (this.gc.multiplayerMode)
		{
			this.gc.playerAgent.objectMult.CallRpcEndLevelFeeling();
		}
	}
}
