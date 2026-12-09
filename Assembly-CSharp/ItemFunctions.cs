using System;
using System.Collections.Generic;
using UnityEngine;

public class ItemFunctions
{
	private GameController gc;

	public void MyStart()
	{
		if (this.gc == null)
		{
			this.gc = GameController.gameController;
		}
	}

	public void UseItem(InvItem item, Agent agent)
	{
		this.MyStart();
		if (agent.ghost)
		{
			this.gc.audioHandler.Play(agent, "CantDo");
			return;
		}
		if (agent.statusEffects.hasTrait("CantInteract") && item.itemType != "Food")
		{
			agent.SayDialogue("CantInteract");
			this.gc.audioHandler.Play(agent, "CantDo");
			return;
		}
		if (agent.localPlayer)
		{
			if (!agent.inventory.HasItem(item.invItemName))
			{
				if (agent.inventory.equippedSpecialAbility == null)
				{
					return;
				}
				if (agent.inventory.equippedSpecialAbility.invItemName != item.invItemName)
				{
					return;
				}
			}
			if ((item.Categories.Contains("Usable") || item.itemType == "Consumable") && !item.used)
			{
				item.used = true;
				if (agent.isPlayer > 0)
				{
					this.gc.sessionData.endStats[agent.isPlayer].itemsUsed++;
				}
			}
		}
		string invItemName = item.invItemName;
		switch (invItemName)
		{
		case "AmmoStealer":
			item.invInterface.ShowOrHideTarget(item);
			break;
		case "BaconCheeseburger":
			if (agent.statusEffects.hasTrait("BloodRestoresHealth"))
			{
				agent.SayDialogue("OnlyBloodGivesHealth");
				this.gc.audioHandler.Play(agent, "CantDo");
			}
			else if (agent.statusEffects.hasTrait("CannibalizeRestoresHealth"))
			{
				agent.SayDialogue("OnlyCannibalizeGivesHealth");
				this.gc.audioHandler.Play(agent, "CantDo");
			}
			else if (agent.health == agent.healthMax)
			{
				agent.SayDialogue("HealthFullCantUseItem");
				this.gc.audioHandler.Play(agent, "CantDo");
			}
			else
			{
				int num2 = this.DetermineHealthChange(item, agent);
				agent.statusEffects.ChangeHealth((float)num2);
				if (agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth") || agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth2"))
				{
					this.GiveFollowersHealth(agent, num2);
				}
				item.database.SubtractFromItemCount(item, 1);
				this.gc.audioHandler.Play(agent, "UseFood");
				this.UseItemAnim(item, agent);
				if (this.gc.levelType == "Tutorial")
				{
					this.gc.tutorial.QuickHealth();
				}
			}
			break;
		case "Banana":
			if (agent.statusEffects.hasTrait("BloodRestoresHealth"))
			{
				agent.SayDialogue("OnlyBloodGivesHealth");
				this.gc.audioHandler.Play(agent, "CantDo");
			}
			else if (agent.statusEffects.hasTrait("CannibalizeRestoresHealth"))
			{
				agent.SayDialogue("OnlyCannibalizeGivesHealth");
				this.gc.audioHandler.Play(agent, "CantDo");
			}
			else if (agent.health == agent.healthMax)
			{
				agent.SayDialogue("HealthFullCantUseItem");
				this.gc.audioHandler.Play(agent, "CantDo");
			}
			else
			{
				int num3 = this.DetermineHealthChange(item, agent);
				agent.statusEffects.ChangeHealth((float)num3);
				if (agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth") || agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth2"))
				{
					this.GiveFollowersHealth(agent, num3);
				}
				item.database.SubtractFromItemCount(item, 1);
				item.database.AddItemOrDrop("BananaPeel", 1);
				this.gc.audioHandler.Play(agent, "UseFood");
				this.UseItemAnim(item, agent);
				if (this.gc.levelType == "Tutorial")
				{
					this.gc.tutorial.QuickHealth();
				}
			}
			break;
		case "Beer":
			if (agent.statusEffects.hasTrait("BloodRestoresHealth"))
			{
				agent.SayDialogue("OnlyBloodGivesHealth");
				this.gc.audioHandler.Play(agent, "CantDo");
			}
			else if (agent.health == agent.healthMax)
			{
				agent.SayDialogue("HealthFullCantUseItem");
				this.gc.audioHandler.Play(agent, "CantDo");
			}
			else
			{
				int num4 = this.DetermineHealthChange(item, agent);
				agent.statusEffects.ChangeHealth((float)num4);
				if (agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth") || agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth2"))
				{
					this.GiveFollowersHealth(agent, num4);
				}
				item.database.SubtractFromItemCount(item, 1);
				this.gc.audioHandler.Play(agent, "UseDrink");
				this.UseItemAnim(item, agent);
				this.gc.sessionData.drankAlcoholicBeverages[agent.isPlayer]++;
				if (agent.localPlayer && this.gc.sessionData.drankAlcoholicBeverages[agent.isPlayer] >= this.gc.unlocks.bartenderUnlockAmount)
				{
					this.gc.unlocks.DoUnlock("Bartender", "Agent");
				}
			}
			break;
		case "Blindenizer":
			if (!this.gc.serverPlayer)
			{
				agent.objectMult.CallCmdClientUseItem(item.itemNetID, item.invItemName);
			}
			else
			{
				for (int i = 0; i < this.gc.agentList.Count; i++)
				{
					Agent agent2 = this.gc.agentList[i];
					if (agent2.isPlayer == 0)
					{
						agent2.statusEffects.AddStatusEffect("BadVision");
					}
				}
				this.gc.audioHandler.Play(agent, "UseBlindenizer");
			}
			if (agent.localPlayer)
			{
				item.database.SubtractFromItemCount(item, 1);
				this.gc.mainGUI.fader.GetComponent<Fader>().FadeSplit();
				this.gc.playerAgent.objectMult.SpawnScreenEffect("Blindenizer");
				this.UseItemAnim(item, agent);
			}
			break;
		case "BodyVanisher":
		{
			float num5 = 100f;
			Agent agent3 = null;
			for (int j = 0; j < this.gc.agentList.Count; j++)
			{
				Agent agent4 = this.gc.agentList[j];
				if (agent4.dead && !agent4.disappeared && !agent4.FellInHole() && !agent4.fakeDead)
				{
					float num6 = Vector2.Distance(agent.tr.position, agent4.tr.position);
					if (num6 < 0.64f && num6 < num5)
					{
						num5 = num6;
						agent3 = agent4;
					}
				}
			}
			if (agent3 != null)
			{
				if (!this.gc.serverPlayer)
				{
					agent.objectMult.CallCmdClientUseItem(item.itemNetID, item.invItemName);
				}
				else
				{
					agent3.statusEffects.Disappear();
					agent3.bodyVanished = true;
					this.gc.spawnerMain.SpawnStateIndicator(agent3, "NoAnim");
					agent3.SpawnParticleEffect("Spawn", agent3.tr.position);
					if (this.gc.multiplayerMode)
					{
						agent3.objectMult.Disappear();
					}
					this.gc.audioHandler.Play(agent, "SpawnOnClients");
				}
				if (agent.localPlayer)
				{
					item.database.SubtractFromItemCount(item, 1);
					this.UseItemAnim(item, agent);
				}
			}
			break;
		}
		case "Boombox":
		{
			Item item2 = agent.inventory.DropItemAmount(item, 1, true);
			break;
		}
		case "CardboardBox":
			if (!agent.underBox && !agent.invisible)
			{
				this.gc.audioHandler.Play(agent, "BeginCombine");
				agent.statusEffects.EnterBox();
			}
			else
			{
				this.gc.audioHandler.Play(agent, "BeginCombine");
				agent.statusEffects.ExitBox(false);
			}
			break;
		case "CigaretteLighter":
			if (!this.gc.serverPlayer)
			{
				agent.objectMult.CallCmdClientUseItem(item.itemNetID, item.invItemName);
			}
			else
			{
				bool flag = false;
				for (int k = 0; k < 2; k++)
				{
					float num7 = 0.96f;
					if (k == 1)
					{
						num7 = 0.48f;
					}
					if (agent.movement.HasLOSPosition360(new Vector3(agent.tr.position.x, agent.tr.position.y + num7, 0f)) && this.gc.tileInfo.FireSpreadOil(this.gc.tileInfo.GetTileData(new Vector3(agent.tr.position.x, agent.tr.position.y + num7, 0f)), agent))
					{
						flag = true;
					}
					if (agent.movement.HasLOSPosition360(new Vector3(agent.tr.position.x, agent.tr.position.y + num7, 0f)) && this.gc.tileInfo.FireSpreadOil(this.gc.tileInfo.GetTileData(new Vector3(agent.tr.position.x, agent.tr.position.y + num7, 0f)), agent))
					{
						flag = true;
					}
					if (agent.movement.HasLOSPosition360(new Vector3(agent.tr.position.x + num7, agent.tr.position.y, 0f)) && this.gc.tileInfo.FireSpreadOil(this.gc.tileInfo.GetTileData(new Vector3(agent.tr.position.x + num7, agent.tr.position.y, 0f)), agent))
					{
						flag = true;
					}
					if (agent.movement.HasLOSPosition360(new Vector3(agent.tr.position.x - num7, agent.tr.position.y, 0f)) && this.gc.tileInfo.FireSpreadOil(this.gc.tileInfo.GetTileData(new Vector3(agent.tr.position.x - num7, agent.tr.position.y, 0f)), agent))
					{
						flag = true;
					}
					if (agent.movement.HasLOSPosition360(new Vector3(agent.tr.position.x + num7, agent.tr.position.y + num7, 0f)) && this.gc.tileInfo.FireSpreadOil(this.gc.tileInfo.GetTileData(new Vector3(agent.tr.position.x + num7, agent.tr.position.y + num7, 0f)), agent))
					{
						flag = true;
					}
					if (agent.movement.HasLOSPosition360(new Vector3(agent.tr.position.x + num7, agent.tr.position.y - num7, 0f)) && this.gc.tileInfo.FireSpreadOil(this.gc.tileInfo.GetTileData(new Vector3(agent.tr.position.x + num7, agent.tr.position.y - num7, 0f)), agent))
					{
						flag = true;
					}
					if (agent.movement.HasLOSPosition360(new Vector3(agent.tr.position.x - num7, agent.tr.position.y + num7, 0f)) && this.gc.tileInfo.FireSpreadOil(this.gc.tileInfo.GetTileData(new Vector3(agent.tr.position.x - num7, agent.tr.position.y + num7, 0f)), agent))
					{
						flag = true;
					}
					if (agent.movement.HasLOSPosition360(new Vector3(agent.tr.position.x - num7, agent.tr.position.y - num7, 0f)) && this.gc.tileInfo.FireSpreadOil(this.gc.tileInfo.GetTileData(new Vector3(agent.tr.position.x - num7, agent.tr.position.y - num7, 0f)), agent))
					{
						flag = true;
					}
					if (flag)
					{
						this.gc.spawnerMain.SpawnNoise(agent.tr.position, 0f, null, null, agent);
						this.gc.OwnCheckPosition(agent, agent.tr.position, 0);
						this.gc.audioHandler.Play(agent, "UseCigaretteLighter");
						break;
					}
				}
				if (!flag)
				{
					agent.SayDialogue("CantUseCigaretteLighter");
					this.gc.audioHandler.Play(agent, "CantDo");
				}
			}
			break;
		case "Cigarettes":
			if (item.database.HasItem("CigaretteLighter") || item.database.HasItem("Blowtorch"))
			{
				item.database.SubtractFromItemCount(item, 1);
				agent.statusEffects.AddStatusEffectSpecial(item.statusEffect, agent, agent, false);
				this.gc.audioHandler.Play(agent, "UseCigarettes");
				agent.SayDialogue("CigaretteSmoked");
				this.UseItemAnim(item, agent);
			}
			else
			{
				agent.SayDialogue("CigaretteNeedLighter");
				this.gc.audioHandler.Play(agent, "CantDo");
			}
			break;
		case "Cocaine":
			item.database.SubtractFromItemCount(item, 1);
			agent.statusEffects.AddStatusEffect(item.statusEffect);
			this.gc.audioHandler.Play(agent, "UseCocaine");
			this.UseItemAnim(item, agent);
			break;
		case "Cocktail":
			if (item.contents.Count > 0)
			{
				agent.statusEffects.StartCoroutine(agent.statusEffects.AddStatusEffectDelayed(item.contents[0], agent));
				item.database.SubtractFromItemCount(item, 1);
				this.gc.audioHandler.Play(agent, "UseDrink");
				agent.SayDialogue("DrankDrink");
				this.UseItemAnim(item, agent);
			}
			break;
		case "Cologne":
			item.database.SubtractFromItemCount(item, 1);
			agent.statusEffects.AddStatusEffect(item.statusEffect);
			this.gc.audioHandler.Play(agent, "UseCologne");
			this.UseItemAnim(item, agent);
			break;
		case "CritterUpper":
			item.database.SubtractFromItemCount(item, 1);
			agent.statusEffects.AddStatusEffect(item.statusEffect);
			this.gc.audioHandler.Play(agent, "UseFood");
			this.UseItemAnim(item, agent);
			break;
		case "CyanidePill":
			agent.SayDialogue("WontEatCyanide");
			if (agent.isPlayer != 0 && agent.localPlayer)
			{
				this.gc.audioHandler.Play(agent, "CantDo");
			}
			break;
		case "Depossessor":
			if (!agent.possessing)
			{
				agent.statusEffects.PressedSpecialAbility();
			}
			else if (!agent.statusEffects.recentlyPossessed)
			{
				if (this.gc.serverPlayer)
				{
					agent.statusEffects.DepossessStart(item, false);
					agent.objectMult.SpecialAbility("Depossess", null);
				}
				else
				{
					agent.objectMult.SpecialAbility("DepossessStart", null);
				}
			}
			break;
		case "ElectroPill":
			item.database.SubtractFromItemCount(item, 1);
			agent.statusEffects.AddStatusEffect(item.statusEffect);
			this.gc.audioHandler.Play(agent, "UseFood");
			this.UseItemAnim(item, agent);
			break;
		case "FirstAidKit":
			if (agent.statusEffects.hasTrait("BloodRestoresHealth"))
			{
				agent.SayDialogue("OnlyBloodGivesHealth2");
				this.gc.audioHandler.Play(agent, "CantDo");
			}
			else if (agent.health == agent.healthMax)
			{
				agent.SayDialogue("HealthFullCantUseItem");
				this.gc.audioHandler.Play(agent, "CantDo");
			}
			else
			{
				int num8 = this.DetermineHealthChange(item, agent);
				agent.statusEffects.ChangeHealth((float)num8);
				if (agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth") || agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth2"))
				{
					this.GiveFollowersHealth(agent, num8);
				}
				item.database.SubtractFromItemCount(item, 1);
				this.gc.audioHandler.Play(agent, "Heal");
				this.UseItemAnim(item, agent);
			}
			break;
		case "Flask":
			if (item.contents.Count > 0)
			{
				item.addStatusEffectFromContents(agent);
				item.contents.Clear();
				this.gc.audioHandler.Play(agent, "UseDrink");
				this.UseItemAnim(item, agent);
			}
			break;
		case "FriendPhone":
			if (agent.CanHaveMoreFollowers(true))
			{
				item.database.SubtractFromItemCount(item, 1);
				for (int l = 0; l < 2; l++)
				{
					Agent agent5 = this.gc.spawnerMain.SpawnAgent(this.gc.tileInfo.FindLocationNearLocation(agent.tr.position, agent, 0.32f, 0.96f, true, false), agent, agent.agentName, "FriendPhone", agent);
				}
				this.UseItemAnim(item, agent);
			}
			break;
		case "Fud":
			if (agent.statusEffects.hasTrait("BloodRestoresHealth"))
			{
				agent.SayDialogue("OnlyBloodGivesHealth");
				this.gc.audioHandler.Play(agent, "CantDo");
			}
			else if (agent.statusEffects.hasTrait("CannibalizeRestoresHealth"))
			{
				agent.SayDialogue("OnlyCannibalizeGivesHealth");
				this.gc.audioHandler.Play(agent, "CantDo");
			}
			else if (agent.health == agent.healthMax)
			{
				agent.SayDialogue("HealthFullCantUseItem");
				this.gc.audioHandler.Play(agent, "CantDo");
			}
			else
			{
				int num9 = this.DetermineHealthChange(item, agent);
				agent.statusEffects.ChangeHealth((float)num9);
				if (agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth") || agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth2"))
				{
					this.GiveFollowersHealth(agent, num9);
				}
				item.database.SubtractFromItemCount(item, 1);
				this.gc.audioHandler.Play(agent, "UseFood");
				this.UseItemAnim(item, agent);
			}
			break;
		case "HotFud":
			if (agent.statusEffects.hasTrait("BloodRestoresHealth"))
			{
				agent.SayDialogue("OnlyBloodGivesHealth");
				this.gc.audioHandler.Play(agent, "CantDo");
			}
			else if (agent.statusEffects.hasTrait("CannibalizeRestoresHealth"))
			{
				agent.SayDialogue("OnlyCannibalizeGivesHealth");
				this.gc.audioHandler.Play(agent, "CantDo");
			}
			else if (agent.health == agent.healthMax)
			{
				agent.SayDialogue("HealthFullCantUseItem");
				this.gc.audioHandler.Play(agent, "CantDo");
			}
			else
			{
				int num10 = this.DetermineHealthChange(item, agent);
				agent.statusEffects.ChangeHealth((float)num10);
				if (agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth") || agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth2"))
				{
					this.GiveFollowersHealth(agent, num10);
				}
				item.database.SubtractFromItemCount(item, 1);
				this.gc.audioHandler.Play(agent, "UseFood");
				this.UseItemAnim(item, agent);
			}
			break;
		case "OilContainer":
			if (!this.gc.serverPlayer)
			{
				agent.objectMult.CallCmdClientUseItem(item.itemNetID, item.invItemName);
			}
			else if (this.gc.tileInfo.SpillLiquid(agent.tr.position, "Oil", false))
			{
				if (this.gc.serverPlayer)
				{
					this.gc.spawnerMain.SpawnNoise(agent.tr.position, 0f, null, null, agent);
					this.gc.OwnCheckPosition(agent, agent.tr.position, 0);
					for (int m = 0; m < this.gc.firesList.Count; m++)
					{
						this.gc.firesList[m].hasSpreadOil = false;
					}
				}
				if (agent.localPlayer)
				{
					if (!this.gc.challenges.Contains("InfiniteAmmo"))
					{
						agent.gun.SubtractBullets(1, item);
					}
					this.gc.mainGUI.invInterface.DirtySlots();
					this.gc.audioHandler.Play(agent, "PourOil");
					if (item.invItemCount <= 0)
					{
						if (!this.gc.serverPlayer && agent.isPlayer > 0)
						{
							agent.objectMultPlayfield.SpawnStatusText("OutOfAmmo", item.invItemName, "Item", agent.objectNetID, string.Empty, string.Empty);
						}
						agent.inventory.EquipWeapon(agent.inventory.fist);
					}
				}
				if (this.gc.multiplayerMode && this.gc.serverPlayer)
				{
					agent.objectMult.CallRpcAgentSpillOil(agent.tr.position);
				}
			}
			break;
		case "Giantizer":
			item.database.SubtractFromItemCount(item, 1);
			agent.statusEffects.AddStatusEffect(item.statusEffect);
			this.gc.audioHandler.Play(agent, "UseFood");
			this.UseItemAnim(item, agent);
			break;
		case "HackingTool":
			if (agent.statusEffects.hasTrait("NoTechSkill"))
			{
				agent.SayDialogue("CantUseTech");
				this.gc.audioHandler.Play(agent, "CantDo");
			}
			else
			{
				item.invInterface.ShowOrHideTarget(item);
			}
			break;
		case "HamSandwich":
			if (agent.statusEffects.hasTrait("BloodRestoresHealth"))
			{
				agent.SayDialogue("OnlyBloodGivesHealth");
				this.gc.audioHandler.Play(agent, "CantDo");
			}
			else if (agent.statusEffects.hasTrait("CannibalizeRestoresHealth"))
			{
				agent.SayDialogue("OnlyCannibalizeGivesHealth");
				this.gc.audioHandler.Play(agent, "CantDo");
			}
			else if (agent.health == agent.healthMax)
			{
				agent.SayDialogue("HealthFullCantUseItem");
				this.gc.audioHandler.Play(agent, "CantDo");
			}
			else
			{
				int num11 = this.DetermineHealthChange(item, agent);
				agent.statusEffects.ChangeHealth((float)num11);
				if (agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth") || agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth2"))
				{
					this.GiveFollowersHealth(agent, num11);
				}
				item.database.SubtractFromItemCount(item, 1);
				this.gc.audioHandler.Play(agent, "UseFood");
				this.UseItemAnim(item, agent);
			}
			break;
		case "Haterator":
			item.invInterface.ShowOrHideTarget(item);
			break;
		case "HearingBlocker":
			if (!this.gc.serverPlayer)
			{
				agent.objectMult.CallCmdClientUseItem(item.itemNetID, item.invItemName);
			}
			else
			{
				for (int n = 0; n < this.gc.agentList.Count; n++)
				{
					Agent agent6 = this.gc.agentList[n];
					if (agent6.isPlayer == 0)
					{
						agent6.statusEffects.AddStatusEffect("HearingBlocked");
					}
				}
				this.gc.audioHandler.Play(agent, "UseEarwarpWhistle");
			}
			if (agent.localPlayer)
			{
				item.database.SubtractFromItemCount(item, 1);
				this.UseItemAnim(item, agent);
			}
			break;
		case "HologramItem":
		{
			Agent agent7 = this.gc.spawnerMain.SpawnAgent(agent.tr.position, agent, "Hologram", "Hologram", agent);
			item.database.SubtractFromItemCount(item, 1);
			this.UseItemAnim(item, agent);
			break;
		}
		case "Hypnotizer":
			item.invInterface.ShowOrHideTarget(item);
			break;
		case "Hypnotizer2":
			item.invInterface.ShowOrHideTarget(item);
			break;
		case "ItemTeleporter":
			if (this.gc.fourPlayerMode || this.gc.coopMode)
			{
				agent.mainGUI.ShowScrollingMenuPersonal("FreeItems", null);
			}
			else
			{
				agent.mainGUI.ShowScrollingMenu("FreeItems", null, agent);
			}
			break;
		case "KillerThrower":
			item.database.SubtractFromItemCount(item, 1);
			agent.statusEffects.AddStatusEffect(item.statusEffect);
			this.gc.audioHandler.Play(agent, "UseFood");
			this.UseItemAnim(item, agent);
			break;
		case "Laptop":
			item.invInterface.ShowTarget(item);
			break;
		case "Necronomicon":
			if (agent.CanHaveMoreFollowers(true))
			{
				ObjectReal objectReal = null;
				float num12 = 9999f;
				for (int num13 = 0; num13 < this.gc.objectRealList.Count; num13++)
				{
					ObjectReal objectReal2 = this.gc.objectRealList[num13];
					if (this.gc.objectRealList[num13].objectName == "Gravestone")
					{
						float num14 = Vector2.Distance(objectReal2.curPosition, agent.curPosition);
						if (num14 < num12)
						{
							objectReal = objectReal2;
							num12 = num14;
						}
					}
				}
				if (num12 < 6f)
				{
					item.database.SubtractFromItemCount(item, 1);
					for (int num15 = 0; num15 < 4; num15++)
					{
						Agent agent8 = this.gc.spawnerMain.SpawnAgent(this.gc.tileInfo.FindLocationNearLocation(objectReal.curPosition, agent, 1.28f, 2.56f, true, false), agent, "Zombie", "Necronomicon", agent);
					}
					this.UseItemAnim(item, agent);
					this.gc.audioHandler.Play(agent, "UseNecronomicon");
				}
				else
				{
					agent.SayDialogue("CantUseNecronomicon");
					this.gc.audioHandler.Play(agent, "CantDo");
				}
			}
			break;
		case "Newspaper":
			agent.mainGUI.ShowBigImage("Newspaper Text", "BaconCheeseburger", null, null);
			break;
		case "Note":
			agent.mainGUI.ShowBigImage("Newspaper Text", "BaconCheeseburger", null, null);
			break;
		case "QuickEscapeTeleporter":
		{
			Vector3 vector = Vector3.zero;
			int num16 = 0;
			do
			{
				vector = this.gc.tileInfo.FindRandLocation(agent, false, true);
				num16++;
			}
			while (Vector2.Distance(vector, agent.tr.position) < 20f && num16 < 10);
			if (vector == Vector3.zero)
			{
				num16 = 0;
				do
				{
					vector = this.gc.tileInfo.FindRandLocation(agent, false, true);
					num16++;
				}
				while (Vector2.Distance(vector, agent.tr.position) < 10f && num16 < 10);
				if (vector == Vector3.zero)
				{
					num16 = 0;
					do
					{
						vector = this.gc.tileInfo.FindRandLocation(agent, false, true);
						num16++;
					}
					while (num16 < 10);
				}
			}
			if (vector == Vector3.zero)
			{
				vector = agent.tr.position;
			}
			agent.Teleport(vector);
			agent.agentCamera.fastLerpTime = 1f;
			item.database.SubtractFromItemCount(item, 1);
			this.gc.audioHandler.Play(agent, "Spawn");
			this.gc.spawnerMain.SpawnStatusText(agent, "UseItem", item.invItemName, "Item");
			this.UseItemAnim(item, agent);
			break;
		}
		case "RagePoison":
			item.database.SubtractFromItemCount(item, 1);
			agent.statusEffects.AddStatusEffect(item.statusEffect);
			this.UseItemAnim(item, agent);
			break;
		case "RemoteControl":
			item.invInterface.ShowOrHideTarget(item);
			break;
		case "ResurrectionShampoo":
			item.database.SubtractFromItemCount(item, 1);
			agent.statusEffects.AddStatusEffect(item.statusEffect);
			this.gc.audioHandler.Play(agent, "UseDrink");
			this.UseItemAnim(item, agent);
			break;
		case "Shrinker":
			item.database.SubtractFromItemCount(item, 1);
			agent.statusEffects.AddStatusEffect(item.statusEffect);
			this.gc.audioHandler.Play(agent, "UseFood");
			this.UseItemAnim(item, agent);
			break;
		case "SlaveHelmetRemote":
		{
			if (item.invItemCount == 0 && agent.localPlayer)
			{
				agent.SayDialogue("NeedsRecharge");
				this.gc.audioHandler.Play(agent, "CantDo");
				return;
			}
			bool flag2 = false;
			if (!this.gc.serverPlayer)
			{
				agent.objectMult.CallCmdClientUseItem(item.itemNetID, item.invItemName);
				if ((!(agent.agentName == "Slavemaster") && !agent.statusEffects.hasSpecialAbility("Enslave")) || agent.possessing)
				{
					item.database.SubtractFromItemCount(item, 1);
				}
				return;
			}
			if (agent.localPlayer && ((!(agent.agentName == "Slavemaster") && !agent.statusEffects.hasSpecialAbility("Enslave")) || agent.possessing))
			{
				item.database.SubtractFromItemCount(item, 1);
			}
			foreach (KeyValuePair<int, Item> keyValuePair in this.gc.itemDic)
			{
				if (keyValuePair.Value.invItem.tiedToItemCode == item.tiedToItemCode && item.tiedToItemCode != 0)
				{
					if (agent.statusEffects.hasTrait("BiggerSlaveHelmetExplosions") || (agent.oma.superSpecialAbility && agent.agentName == "Slavemaster"))
					{
						this.gc.spawnerMain.SpawnExplosion(agent, keyValuePair.Value.tr.position, "Big", true, -1, false, true);
					}
					else
					{
						this.gc.spawnerMain.SpawnExplosion(agent, keyValuePair.Value.tr.position, "Normal", true, -1, false, true);
					}
					keyValuePair.Value.DestroyMe();
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				for (int num17 = 0; num17 < this.gc.agentList.Count; num17++)
				{
					InvItem invItem = this.gc.agentList[num17].inventory.FindItem("SlaveHelmet");
					if (invItem != null && this.gc.agentList[num17].slaveOwners.Contains(agent))
					{
						bool flag3 = false;
						if (this.gc.agentList[num17].inventory.equippedArmorHead != null && this.gc.agentList[num17].slaveOwners.Count > 0 && this.gc.agentList[num17].inventory.equippedArmorHead.invItemName == "SlaveHelmet")
						{
							if (this.gc.agentList[num17].statusEffects.hasStatusEffect("Resurrection"))
							{
								this.gc.agentList[num17].relationships.SetRel(agent, "Hateful");
								this.gc.agentList[num17].relationships.SetRelHate(agent, 5);
								if (this.gc.agentList[num17].agentName == "Slave")
								{
									this.gc.agentList[num17].SetDefaultGoal("WanderFar");
								}
								this.gc.agentList[num17].inventory.UnequipArmorHead();
							}
							this.gc.agentList[num17].inventory.DestroyItem(invItem);
							this.gc.agentList[num17].lastHitByAgent = agent;
							this.gc.agentList[num17].justHitByAgent2 = agent;
							this.gc.agentList[num17].deathKiller = agent.agentName;
							Debug.Log(string.Concat(new object[]
							{
								"Slave Helmet Explosion 3: ",
								agent,
								" - ",
								this.gc.agentList[num17]
							}));
							if (this.gc.serverPlayer && this.gc.agentList[num17].isPlayer != 0 && !this.gc.agentList[num17].localPlayer && this.gc.multiplayerMode)
							{
								this.gc.agentList[num17].objectMult.CallRpcChangeHealthFromServer(-200);
							}
							else
							{
								this.gc.agentList[num17].statusEffects.ChangeHealth(-200f);
							}
							flag3 = true;
							flag2 = true;
						}
						if (!flag3)
						{
							if (this.gc.agentList[num17].statusEffects.hasStatusEffect("Resurrection"))
							{
								this.gc.agentList[num17].inventory.UnequipArmorHead();
								this.gc.agentList[num17].relationships.SetRel(agent, "Hateful");
								this.gc.agentList[num17].relationships.SetRelHate(agent, 5);
							}
							this.gc.agentList[num17].lastHitByAgent = agent;
							this.gc.agentList[num17].justHitByAgent2 = agent;
							this.gc.agentList[num17].deathKiller = agent.agentName;
							this.gc.agentList[num17].inventory.DestroyItem(invItem);
							Debug.Log(string.Concat(new object[]
							{
								"Slave Helmet Explosion 4: ",
								agent,
								" - ",
								this.gc.agentList[num17]
							}));
							if (this.gc.serverPlayer && this.gc.agentList[num17].isPlayer != 0 && !this.gc.agentList[num17].localPlayer && this.gc.multiplayerMode)
							{
								this.gc.agentList[num17].objectMult.CallRpcChangeHealthFromServer(-200);
							}
							else
							{
								this.gc.agentList[num17].statusEffects.ChangeHealth(-200f);
							}
							if (agent.statusEffects.hasTrait("BiggerSlaveHelmetExplosions") || (agent.oma.superSpecialAbility && agent.agentName == "Slavemaster"))
							{
								this.gc.spawnerMain.SpawnExplosion(agent, this.gc.agentList[num17].tr.position, "Big", true, -1, false, true);
							}
							else
							{
								this.gc.spawnerMain.SpawnExplosion(agent, this.gc.agentList[num17].tr.position, "Normal", true, -1, false, true);
							}
							flag2 = true;
						}
						this.gc.agentList[num17].slaveOwners.Clear();
						this.gc.playerAgent.objectMult.ChangeSlaveOwners(this.gc.agentList[num17]);
					}
				}
			}
			if (flag2)
			{
				if ((agent.agentName == "Slavemaster" || agent.statusEffects.hasSpecialAbility("Enslave")) && !agent.possessing)
				{
					if (!agent.localPlayer)
					{
						agent.objectMult.CallRpcSubtractFromItemCount("SlaveHelmetRemote", 1);
					}
					else if (item.invItemCount == 1)
					{
						item.invItemCount = 0;
					}
					else
					{
						item.database.SubtractFromItemCount(item, 1);
					}
				}
			}
			else
			{
				this.gc.audioHandler.Play(agent, "CantDo");
			}
			break;
		}
		case "SlaveHelmetRemover":
		{
			bool flag4 = false;
			bool flag5 = false;
			if (agent.inventory.equippedArmorHead != null && agent.inventory.equippedArmorHead.invItemName == "SlaveHelmet")
			{
				flag5 = true;
				if (agent.slaveOwners.Count > 0)
				{
					flag4 = true;
					foreach (Agent agent9 in agent.slaveOwners)
					{
						agent9.relationships.SetRel(agent, "Hateful");
						agent9.relationships.SetRelHate(agent, 5);
						agent.relationships.SetRel(agent9, "Hateful");
					}
					agent.agentInteractions.FreeSlave(agent);
					foreach (InvItem invItem2 in agent.inventory.InvItemList)
					{
						if (invItem2.invItemName == "SlaveHelmet")
						{
							agent.inventory.DestroyItem(invItem2);
							break;
						}
					}
					agent.slaveOwners.Clear();
					this.gc.playerAgent.objectMult.ChangeSlaveOwners(agent);
				}
				else
				{
					agent.SayDialogue("CantRemoveSlaveHelmet2");
				}
			}
			if (!flag4 && !flag5)
			{
				agent.SayDialogue("CantRemoveSlaveHelmet");
				this.gc.audioHandler.Play(agent, "CantDo");
			}
			break;
		}
		case "Steroids":
			item.database.SubtractFromItemCount(item, 1);
			agent.statusEffects.AddStatusEffect(item.statusEffect);
			this.gc.audioHandler.Play(agent, "UseFood");
			this.UseItemAnim(item, agent);
			break;
		case "Syringe":
			if (item.contents.Count > 0)
			{
				item.database.SubtractFromItemCount(item, 1);
				item.addStatusEffectFromContents(agent);
				agent.statusEffects.IdentifySyringe(item.contents[0]);
				this.gc.audioHandler.Play(agent, "UseSyringe");
				this.UseItemAnim(item, agent);
			}
			break;
		case "Teleporter":
		{
			Vector3 vector2 = Vector3.zero;
			do
			{
				vector2 = this.gc.tileInfo.FindRandLocation(agent);
			}
			while (Vector2.Distance(vector2, agent.tr.position) < 20f);
			agent.Teleport(vector2);
			agent.agentCamera.fastLerpTime = 1f;
			item.database.SubtractFromItemCount(item, 1);
			agent.SpawnParticleEffect("Spawn", agent.tr.position, false);
			this.gc.audioHandler.Play(agent, "Spawn");
			this.UseItemAnim(item, agent);
			break;
		}
		case "TimeBomb":
		{
			Item item3 = agent.inventory.DropItemAmount(item, 1, true);
			break;
		}
		case "WallBypasser":
		{
			agent.agentHelperTr.localPosition = new Vector3(1.28f, 0f, 0f);
			Vector3 position = agent.agentHelperTr.position;
			TileData tileData = this.gc.tileInfo.GetTileData(agent.agentHelperTr.position);
			if (!this.gc.tileInfo.IsOverlapping(position, "Anything") && tileData.wallMaterial == wallMaterialType.None)
			{
				agent.SpawnParticleEffect("Spawn", agent.tr.position);
				agent.Teleport(new Vector3(position.x, position.y, agent.tr.position.z), false, true);
				agent.rb.velocity = Vector2.zero;
				bool flag6 = true;
				if (agent.statusEffects.hasTrait("ThiefToolsMayNotSubtract2"))
				{
					if (this.gc.percentChance(agent.DetermineLuck(80, "ThiefToolsMayNotSubtract", true)))
					{
						flag6 = false;
					}
				}
				else if (agent.statusEffects.hasTrait("ThiefToolsMayNotSubtract") && this.gc.percentChance(agent.DetermineLuck(40, "ThiefToolsMayNotSubtract", true)))
				{
					flag6 = false;
				}
				if (flag6)
				{
					item.database.SubtractFromItemCount(item, 1);
				}
				agent.SpawnParticleEffect("Spawn", agent.tr.position, false);
				this.gc.audioHandler.Play(agent, "Spawn");
				this.UseItemAnim(item, agent);
				if (this.gc.levelType == "Tutorial")
				{
					this.gc.tutorial.OutOfWallBypassers();
				}
			}
			break;
		}
		case "WarpZoner":
		{
			Agent playerAgent = this.gc.playerAgent;
			Agent playerAgent2 = this.gc.playerAgent2;
			Agent playerAgent3 = this.gc.playerAgent3;
			Agent playerAgent4 = this.gc.playerAgent4;
			this.gc.playerControl.SetCantPressGameplayButtons("All", 1, 0);
			this.gc.spawnerMain.SpawnParticleEffect("Spawn", playerAgent.tr.position, 0f);
			this.gc.audioHandler.Play(agent, "Spawn");
			playerAgent.statusEffects.Disappear();
			playerAgent.fakeDead = true;
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.gc.spawnerMain.SpawnParticleEffect("Spawn", playerAgent2.tr.position, 0f);
				this.gc.audioHandler.Play(agent, "Spawn");
				playerAgent2.statusEffects.Disappear();
				playerAgent2.fakeDead = true;
				if (this.gc.fourPlayerMode)
				{
					this.gc.spawnerMain.SpawnParticleEffect("Spawn", playerAgent3.tr.position, 0f);
					this.gc.audioHandler.Play(agent, "Spawn");
					playerAgent3.statusEffects.Disappear();
					playerAgent3.fakeDead = true;
					this.gc.spawnerMain.SpawnParticleEffect("Spawn", playerAgent4.tr.position, 0f);
					this.gc.audioHandler.Play(agent, "Spawn");
					playerAgent4.statusEffects.Disappear();
					playerAgent4.fakeDead = true;
				}
			}
			item.database.SubtractFromItemCount(item, 1);
			this.UseItemAnim(item, agent);
			this.gc.loadLevel.StartCoroutine(this.gc.loadLevel.NextLevelDelayed());
			break;
		}
		case "Whiskey":
			if (agent.statusEffects.hasTrait("BloodRestoresHealth"))
			{
				agent.SayDialogue("OnlyBloodGivesHealth");
				this.gc.audioHandler.Play(agent, "CantDo");
			}
			else if (agent.health == agent.healthMax)
			{
				agent.SayDialogue("HealthFullCantUseItem");
				this.gc.audioHandler.Play(agent, "CantDo");
			}
			else
			{
				int num18 = this.DetermineHealthChange(item, agent);
				agent.statusEffects.ChangeHealth((float)num18);
				if (agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth") || agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth2"))
				{
					this.GiveFollowersHealth(agent, num18);
				}
				item.database.SubtractFromItemCount(item, 1);
				this.gc.audioHandler.Play(agent, "UseDrink");
				this.UseItemAnim(item, agent);
				this.gc.sessionData.drankAlcoholicBeverages[agent.isPlayer]++;
				if (agent.localPlayer && this.gc.sessionData.drankAlcoholicBeverages[agent.isPlayer] >= this.gc.unlocks.bartenderUnlockAmount)
				{
					this.gc.unlocks.DoUnlock("Bartender", "Agent");
				}
			}
			break;
		}
		if (agent.copBotAccosting != -1)
		{
			for (int num19 = 0; num19 < this.gc.agentList.Count; num19++)
			{
				if (this.gc.agentList[num19].agentID == agent.copBotAccosting)
				{
					this.gc.agentList[num19].agentSecurityBeams.DroppedItem(item, agent);
				}
			}
		}
	}

	public int DetermineHealthChange(InvItem item, Agent agent)
	{
		this.MyStart();
		float num = (float)item.healthChange;
		string invItemName = item.invItemName;
		if (invItemName != null)
		{
			if (invItemName == "Banana")
			{
				if (agent.statusEffects.hasTrait("BananaLover2"))
				{
					num *= 4f;
				}
				else if (agent.statusEffects.hasTrait("BananaLover"))
				{
					num *= 2f;
				}
			}
		}
		if (item.Categories.Contains("Food") && agent.inventory.HasItem("MiniFridge"))
		{
			num *= 1.2f;
		}
		if (this.gc.challenges.Contains("LowHealth") && (item.Categories.Contains("Health") || item.Categories.Contains("Food") || item.Categories.Contains("Alcohol")))
		{
			num /= 2f;
		}
		if (this.gc.challenges.Contains("DoctorsMoreImportant") && (item.Categories.Contains("Health") || item.Categories.Contains("Food") || item.Categories.Contains("Alcohol")))
		{
			num /= 2.5f;
		}
		return (int)num;
	}

	public void GiveFollowersHealth(Agent agent, int healthNum)
	{
		this.gc = GameController.gameController;
		if (this.gc.serverPlayer)
		{
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent2 = this.gc.agentList[i];
				if (agent2.employer == agent && Vector2.Distance(agent2.employer.tr.position, agent2.tr.position) < 10.24f)
				{
					if (agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth2"))
					{
						agent2.statusEffects.ChangeHealth((float)healthNum);
					}
					else
					{
						agent2.statusEffects.ChangeHealth((float)(healthNum / 2));
					}
				}
			}
		}
		else
		{
			agent.objectMult.CallCmdGiveFollowersHealth(healthNum);
		}
	}

	public void UseItemAnim(InvItem item, Agent agent)
	{
		if (agent.localPlayer)
		{
			this.MyStart();
			if (item.slotNum != -1)
			{
				InvSlot invSlot = agent.mainGUI.invInterface.Slots[item.slotNum];
				if (agent.controllerType == "Keyboard")
				{
					this.gc.spawnerMain.SpawnUIAnim("UseItem", invSlot.tr.position, invSlot.itemImage.sprite, agent.mainGUI);
				}
				else
				{
					if (agent.mainGUI.openedInventory)
					{
						this.gc.spawnerMain.SpawnUIAnim("UseItem", invSlot.tr.position, invSlot.itemImage.sprite, agent.mainGUI);
					}
					if (item.slotNum >= 20 && (!(agent.controllerType != "Keyboard") || !agent.mainGUI.openedInventory))
					{
						InvSlot invSlot2 = agent.mainGUI.invInterface.Slots[item.slotNum + 5];
						this.gc.spawnerMain.SpawnUIAnim("UseItem", invSlot2.tr.position, invSlot2.itemImage.sprite, agent.mainGUI);
					}
				}
			}
		}
	}

	public void AddToWaterPistol(InvItem myItem, Agent agent, string myStatusEffect, bool identifiedContents, bool filledExternally)
	{
		myItem.contents.Add(myStatusEffect);
		myItem.identifiedContents = identifiedContents;
		myItem.itemType = "WeaponProjectile";
		myItem.isWeapon = true;
		myItem.invItemCount = 5;
		if (filledExternally)
		{
			agent.gc.spawnerMain.SpawnStatusText(agent, "ItemPickup", myStatusEffect, "WaterPistol", "ItemPickUpCocktailIdentified", string.Empty);
			agent.mainGUI.invInterface.DirtySlots();
		}
	}

	public void EquipArmor(InvItem item, Agent agent)
	{
		this.MyStart();
		string invItemName = item.invItemName;
		if (invItemName != null)
		{
			if (!(invItemName == "BalletShoes"))
			{
			}
		}
		foreach (string text in item.contents)
		{
			agent.statusEffects.AddStatusEffect(text, false);
		}
		if (item.speedMod > 0)
		{
			agent.SetSpeed(agent.speedStatMod + item.speedMod);
		}
		if (item.enduranceMod > 0)
		{
			agent.SetEndurance(agent.enduranceStatMod + item.enduranceMod);
		}
		if (item.accuracyMod > 0)
		{
			agent.SetAccuracy(agent.accuracyStatMod + item.accuracyMod);
		}
		if (item.strengthMod > 0)
		{
			agent.SetStrength(agent.strengthStatMod + item.strengthMod);
		}
	}

	public void UnequipArmor(InvItem item, Agent agent)
	{
		this.MyStart();
		string invItemName = item.invItemName;
		if (invItemName != null)
		{
			if (invItemName == "SlaveHelmet")
			{
				if (agent.slaveOwners.Count > 0 && !agent.wasPossessing)
				{
					agent.DestroySlaveHelmetRemote(item.tiedToItemCode);
					agent.inventory.DestroyItem(item);
					Agent agent2 = null;
					Agent agent3 = null;
					if (agent.slaveOwners.Count > 0)
					{
						Debug.Log(string.Concat(new object[]
						{
							"Slave Helmet Explosion 2: ",
							agent,
							" - ",
							agent.slaveOwners[0]
						}));
					}
					else
					{
						Debug.Log("Slave Helmet Explosion 2: " + agent);
					}
					if (!agent.destroySlaveHelmetNoCauser)
					{
						agent2 = agent.slaveOwners[0];
						if (!agent.dead || agent.lastHitByAgent == agent.slaveOwners[0])
						{
							agent3 = agent.slaveOwners[0];
						}
					}
					if (agent2 != null)
					{
						agent.lastHitByAgent = agent2;
						agent.justHitByAgent2 = agent2;
						agent.deathKiller = agent2.agentName;
					}
					if (!agent.dead)
					{
						agent.statusEffects.ChangeHealth(-200f);
						bool flag = false;
						if (agent2 != null && (agent2.statusEffects.hasTrait("BiggerSlaveHelmetExplosions") || (agent2.oma.superSpecialAbility && agent2.agentName == "Slavemaster")))
						{
							this.gc.spawnerMain.SpawnExplosion(agent3, agent.tr.position, "Big", true, -1, false, true);
							flag = true;
						}
						if (!flag)
						{
							this.gc.spawnerMain.SpawnExplosion(agent3, agent.tr.position, "Normal", true, -1, false, true);
						}
					}
					else if (agent2.statusEffects.hasTrait("BiggerSlaveHelmetExplosions") || (agent2.oma.superSpecialAbility && agent2.agentName == "Slavemaster"))
					{
						this.gc.spawnerMain.SpawnExplosion(agent3, agent.tr.position, "Big", true, -1, false, true);
					}
					else
					{
						this.gc.spawnerMain.SpawnExplosion(agent3, agent.tr.position, "Normal", false, -1, false, true);
					}
					if (agent.isPlayer > 0 && agent.localPlayer)
					{
						agent.mainGUI.HideInventory();
					}
					agent.slaveOwners.Clear();
					this.gc.playerAgent.objectMult.ChangeSlaveOwners(agent);
				}
			}
		}
		if (agent != null)
		{
			foreach (string text in item.contents)
			{
				bool flag2 = true;
				if (item.isArmor && agent.inventory.equippedArmorHead != null && agent.inventory.equippedArmorHead.contents.Contains(text))
				{
					flag2 = false;
				}
				if (item.isArmorHead && agent.inventory.equippedArmor != null && agent.inventory.equippedArmor.contents.Contains(text))
				{
					flag2 = false;
				}
				if (flag2)
				{
					agent.statusEffects.RemoveStatusEffect(text, false);
				}
			}
			if (item.speedMod > 0)
			{
				agent.SetSpeed(agent.speedStatMod - item.speedMod);
			}
			if (item.enduranceMod > 0)
			{
				agent.SetEndurance(agent.enduranceStatMod - item.enduranceMod);
			}
			if (item.accuracyMod > 0)
			{
				agent.SetAccuracy(agent.accuracyStatMod - item.accuracyMod);
			}
			if (item.strengthMod > 0)
			{
				agent.SetStrength(agent.strengthStatMod - item.strengthMod);
			}
		}
	}

	public bool TargetObject(InvItem item, Agent agent, PlayfieldObject otherObject, string combineType)
	{
		this.MyStart();
		float num = Vector2.Distance(agent.curPosition, otherObject.curPosition);
		if (num > 15f)
		{
			return false;
		}
		bool flag = false;
		if (otherObject.playfieldObjectType == "Agent" && (otherObject.playfieldObjectAgent.slaveOwners.Count > 0 || ((otherObject.playfieldObjectAgent.killerRobot || otherObject.playfieldObjectAgent.copBot) && otherObject.hackable)) && !otherObject.playfieldObjectAgent.dead)
		{
			flag = true;
		}
		if (item.invItemName == "Laptop" && ((otherObject.hackable && otherObject.functional && otherObject.isObjectReal) || flag) && otherObject.interactingAgent == null && otherObject.fire == null && !otherObject.someoneInteracting && otherObject.interactingAgent == null)
		{
			if (combineType == "Combine")
			{
				bool flag2 = true;
				if ((agent.agentName == "Hacker" && agent.oma.superSpecialAbility) || agent.statusEffects.hasTrait("HackImmediate"))
				{
					flag2 = false;
				}
				if (flag)
				{
					item.invInterface.HideTarget();
					otherObject.InteractFar(agent);
					otherObject.playfieldObjectAgent.agentInteractions.LaptopHack(otherObject.playfieldObjectAgent, agent);
					if (otherObject.playfieldObjectAgent.copBot && flag2)
					{
						Agent playfieldObjectAgent = otherObject.playfieldObjectAgent;
						playfieldObjectAgent.job = "Follow";
						playfieldObjectAgent.jobCode = jobType.Follow;
						playfieldObjectAgent.SetFollowing(agent);
						playfieldObjectAgent.relationships.StartCoroutine(playfieldObjectAgent.relationships.StopFollowing("Hack", agent));
						if (playfieldObjectAgent.brain.Goals[0].goalCode != goalType.Battle && playfieldObjectAgent.brain.Goals[0].goalCode != goalType.Flee)
						{
							this.gc.spawnerMain.SpawnStateIndicator(playfieldObjectAgent, "Search");
						}
						playfieldObjectAgent.SayDialogue("GettingHacked");
					}
				}
				else
				{
					item.invInterface.HideTarget();
					otherObject.InteractFar(agent);
					ObjectReal objectReal = (ObjectReal)otherObject;
					objectReal.LaptopHack(agent);
				}
			}
			return true;
		}
		if (item.invItemName == "HackingTool" && ((otherObject.hackable && otherObject.functional && otherObject.isObjectReal) || flag) && otherObject.functional && otherObject.interactingAgent == null && !otherObject.someoneInteracting)
		{
			if (combineType == "Combine")
			{
				bool flag3 = true;
				if ((agent.agentName == "Hacker" && agent.oma.superSpecialAbility) || agent.statusEffects.hasTrait("HackImmediate"))
				{
					flag3 = false;
				}
				if (flag)
				{
					item.invInterface.HideTarget();
					otherObject.InteractFar(agent);
					otherObject.playfieldObjectAgent.agentInteractions.HackingToolHack(otherObject.playfieldObjectAgent, agent);
					agent.interactingUsingItem = item;
					if (otherObject.playfieldObjectAgent.copBot && flag3)
					{
						Agent playfieldObjectAgent2 = otherObject.playfieldObjectAgent;
						playfieldObjectAgent2.job = "Follow";
						playfieldObjectAgent2.jobCode = jobType.Follow;
						playfieldObjectAgent2.SetFollowing(agent);
						playfieldObjectAgent2.relationships.StartCoroutine(playfieldObjectAgent2.relationships.StopFollowing("Hack", agent));
						if (playfieldObjectAgent2.brain.Goals[0].goalCode != goalType.Battle && playfieldObjectAgent2.brain.Goals[0].goalCode != goalType.Flee)
						{
							this.gc.spawnerMain.SpawnStateIndicator(playfieldObjectAgent2, "Search");
						}
						playfieldObjectAgent2.SayDialogue("GettingHacked");
					}
				}
				else
				{
					item.invInterface.HideTarget();
					otherObject.InteractFar(agent);
					ObjectReal objectReal2 = (ObjectReal)otherObject;
					objectReal2.HackingToolHack(agent);
					agent.interactingUsingItem = item;
				}
			}
			return true;
		}
		if (item.invItemName == "RemoteControl" && otherObject.hackable && otherObject.functional)
		{
			if (combineType == "Combine")
			{
				Debug.Log("Hacked!");
				item.invInterface.HideTarget();
				agent.worldSpaceGUI.ShowObjectNameDisplay();
				agent.worldSpaceGUI.objectNameDisplayText.text = otherObject.GetComponent<ObjectReal>().objectRealRealName;
				otherObject.GetComponent<ObjectReal>().SwitchLinkOperate(null, null, agent);
			}
			return true;
		}
		if (item.invItemName == "Hypnotizer" && otherObject.playfieldObjectType == "Agent" && !otherObject.someoneInteracting)
		{
			Agent agent2 = (Agent)otherObject;
			if (agent != agent2 && !agent2.dead)
			{
				Relationship relationship = agent2.relationships.GetRelationship(agent);
				if (agent2.isPlayer == 0 && relationship.relType != "Friendly" && relationship.relType != "Aligned" && !agent2.preventsMindControl && !agent2.invisible)
				{
					if (combineType == "Combine")
					{
						item.invInterface.HideTarget();
						item.database.SubtractFromItemCount(agent.agentInvDatabase.FindItem("Hypnotizer"), 1);
						agent2.agentInteractions.UseHypnotizer(agent2, agent);
					}
					return true;
				}
			}
		}
		if (item.invItemName == "Hypnotizer2" && otherObject.playfieldObjectType == "Agent" && !otherObject.someoneInteracting)
		{
			Agent agent3 = (Agent)otherObject;
			if (agent != agent3 && !agent3.dead)
			{
				Relationship relationship2 = agent3.relationships.GetRelationship(agent);
				if (agent3.isPlayer == 0 && relationship2.relType != "Aligned" && !agent3.preventsMindControl && !agent3.invisible)
				{
					if (combineType == "Combine")
					{
						item.invInterface.HideTarget();
						item.database.SubtractFromItemCount(agent.agentInvDatabase.FindItem("Hypnotizer2"), 1);
						agent3.agentInteractions.UseHypnotizer2(agent3, agent);
					}
					return true;
				}
			}
		}
		if (item.invItemName == "Haterator" && otherObject.playfieldObjectType == "Agent" && !otherObject.someoneInteracting)
		{
			Agent agent4 = (Agent)otherObject;
			if (agent4.isPlayer == 0 && !agent4.preventsMindControl && !agent4.invisible && !agent4.dead)
			{
				if (combineType == "Combine")
				{
					item.invInterface.HideTarget();
					item.database.SubtractFromItemCount(agent.agentInvDatabase.FindItem("Haterator"), 1);
					agent4.agentInteractions.UseHaterator(agent4, agent);
				}
				return true;
			}
		}
		if (item.invItemName == "AmmoStealer" && otherObject.playfieldObjectType == "Agent" && !otherObject.someoneInteracting)
		{
			Agent agent5 = (Agent)otherObject;
			if (agent5.inventory.equippedWeapon.itemType == "WeaponProjectile" && !agent5.invisible && !agent5.dead && agent5 != agent && agent5.isPlayer == 0)
			{
				if (combineType == "Combine")
				{
					agent5.agentInteractions.UseAmmoStealer(agent5, agent);
					InvItem equippedWeapon = agent5.inventory.equippedWeapon;
					float num2 = (float)equippedWeapon.invItemCount / (float)equippedWeapon.maxAmmo;
					agent5.inventory.SubtractFromItemCount(equippedWeapon, equippedWeapon.invItemCount);
					foreach (InvItem invItem in agent.agentInvDatabase.InvItemList)
					{
						if (invItem.itemType == "WeaponProjectile" && !invItem.noRefills && !invItem.Categories.Contains("NotRealWeapons"))
						{
							int num3 = (int)((float)invItem.maxAmmo * (num2 / 4f));
							this.gc.mainGUI.invInterface.DirtySlots();
							invItem.invItemCount += num3;
							if (invItem.invItemCount > invItem.maxAmmo)
							{
								invItem.invItemCount = invItem.maxAmmo;
							}
						}
					}
					this.gc.audioHandler.Play(otherObject, "Hack");
					agent5.SpawnParticleEffect("Spawn", otherObject.tr.position);
					item.invInterface.HideTarget();
					item.database.SubtractFromItemCount(agent.agentInvDatabase.FindItem("AmmoStealer"), 1);
				}
				return true;
			}
		}
		return false;
	}

	public bool CombineItems(InvItem item, Agent agent, InvItem otherItem, int slotNum, string combineType)
	{
		this.MyStart();
		if (item.invItemName == otherItem.invItemName && item.stackable)
		{
			if (item.invItemName == "Syringe" && item.contents[0] != otherItem.contents[0])
			{
				return false;
			}
			if (combineType == "Combine")
			{
				if (agent.controllerType != "Keyboard")
				{
					this.gc.audioHandler.Play(agent, "BeginCombine");
				}
				otherItem.agent.mainGUI.invInterface.PutDraggedItemBack();
			}
			return true;
		}
		else
		{
			if (item.invItemName == "Silencer" && otherItem.itemType == "WeaponProjectile" && !otherItem.contents.Contains("Silencer") && item.invItemName != "TranquilizerGun" && otherItem.invItemName != "TranquilizerGun" && item.invItemName != "WaterPistol" && otherItem.invItemName != "WaterPistol" && otherItem.invItemName != "OilContainer" && otherItem.invItemName != "Flamethrower" && otherItem.invItemName != "GhostGibber" && otherItem.invItemName != "LeafBlower" && otherItem.invItemName != "FireExtinguisher" && otherItem.invItemName != "ResearchGun")
			{
				if (combineType == "Combine")
				{
					otherItem.contents.Add("Silencer");
					agent.agentInvDatabase.SubtractFromItemCount(agent.agentInvDatabase.FindItem("Silencer"), 1);
					agent.mainGUI.invInterface.HideDraggedItem();
					agent.mainGUI.invInterface.HideTarget();
					this.gc.audioHandler.Play(agent, "CombineItem");
				}
				return true;
			}
			if (item.invItemName == "WaterPistol" && (otherItem.invItemName == "Syringe" || (otherItem.itemType == "Consumable" && otherItem.Categories.Contains("Drugs"))))
			{
				if (combineType == "Combine")
				{
					item.contents.Clear();
					InvItem invItem = item;
					if (agent.controllerType != "Keyboard")
					{
						invItem = agent.inventory.FindItem("WaterPistol");
					}
					if (otherItem.invItemName == "Syringe" || otherItem.invItemName == "Cocktail")
					{
						this.AddToWaterPistol(invItem, agent, otherItem.contents[0], false, false);
					}
					else if (otherItem.itemType == "Consumable" && otherItem.Categories.Contains("Drugs"))
					{
						this.AddToWaterPistol(invItem, agent, otherItem.statusEffect, true, false);
					}
					if (otherItem.isArmor || otherItem.isArmorHead || otherItem.hasCharges || (otherItem.isWeapon && otherItem.itemType != "WeaponThrown"))
					{
						agent.agentInvDatabase.DestroyItem(otherItem);
					}
					else
					{
						agent.agentInvDatabase.SubtractFromItemCount(otherItem, 1);
					}
					agent.mainGUI.invInterface.HideDraggedItem();
					agent.mainGUI.invInterface.HideTarget();
					this.gc.audioHandler.Play(agent, "CombineItem");
				}
				return true;
			}
			if (item.invItemName == "IdentifyWand" && otherItem.invItemName == "Syringe" && !agent.statusEffects.hasTrait("IdentifyScience"))
			{
				bool flag = true;
				InvItem invItem2;
				if (item.invItemName == "IdentifyWand")
				{
					invItem2 = otherItem;
				}
				else
				{
					invItem2 = item;
				}
				if (this.gc.syringesIdentified.Contains(invItem2.contents[0]))
				{
					flag = false;
				}
				if (flag)
				{
					if (combineType == "Combine")
					{
						agent.statusEffects.IdentifySyringe(invItem2.contents[0]);
						agent.agentInvDatabase.SubtractFromItemCount(agent.agentInvDatabase.FindItem("IdentifyWand"), 1);
						agent.mainGUI.invInterface.HideDraggedItem();
						agent.mainGUI.invInterface.HideTarget();
						this.gc.audioHandler.Play(agent, "CombineItem");
					}
					return true;
				}
			}
			if (item.invItemName == "IdentifyWand" && otherItem.invItemName == "Cocktail")
			{
				InvItem invItem3;
				if (item.invItemName == "IdentifyWand")
				{
					invItem3 = otherItem;
				}
				else
				{
					invItem3 = item;
				}
				if (!invItem3.identifiedContents)
				{
					if (combineType == "Combine")
					{
						invItem3.identifiedContents = true;
						agent.agentInvDatabase.SubtractFromItemCount(agent.agentInvDatabase.FindItem("IdentifyWand"), 1);
						agent.mainGUI.invInterface.HideDraggedItem();
						agent.mainGUI.invInterface.HideTarget();
						this.gc.audioHandler.Play(agent, "CombineItem");
					}
					return true;
				}
			}
			if (item.invItemName == "AccuracyMod" && otherItem.itemType == "WeaponProjectile" && !otherItem.contents.Contains("AccuracyMod") && item.invItemName != "WaterPistol" && otherItem.invItemName != "WaterPistol" && otherItem.invItemName != "OilContainer")
			{
				if (combineType == "Combine")
				{
					if (item.isWeapon)
					{
						item.contents.Add("AccuracyMod");
						agent.inventory.ReplaceItem(agent.mainGUI.invInterface.draggedInvItem, slotNum);
						agent.mainGUI.invInterface.HideDraggedItem();
					}
					else if (otherItem.isWeapon)
					{
						otherItem.contents.Add("AccuracyMod");
						agent.agentInvDatabase.SubtractFromItemCount(agent.agentInvDatabase.FindItem("AccuracyMod"), 1);
						agent.mainGUI.invInterface.HideDraggedItem();
						agent.mainGUI.invInterface.HideTarget();
						this.gc.audioHandler.Play(agent, "CombineItem");
					}
					if (this.gc.levelType == "Tutorial")
					{
						this.gc.tutorial.CombineItems();
					}
				}
				return true;
			}
			if (item.invItemName == "DrinkMixer" && (otherItem.invItemName == "Syringe" || (otherItem.itemType == "Consumable" && otherItem.Categories.Contains("Drugs"))))
			{
				if (combineType == "Combine")
				{
					if (otherItem.invItemName == "Cocktail")
					{
						this.gc.audioHandler.Play(agent, "CantDo");
					}
					else
					{
						if (agent.agentInvDatabase.equippedWeapon == otherItem)
						{
							agent.agentInvDatabase.UnequipWeapon();
						}
						else if (agent.agentInvDatabase.equippedArmor == otherItem)
						{
							agent.agentInvDatabase.UnequipArmor();
						}
						else if (agent.agentInvDatabase.equippedArmorHead == otherItem)
						{
							agent.agentInvDatabase.UnequipArmorHead();
						}
						if (otherItem.isArmor || otherItem.isArmorHead || otherItem.hasCharges || (otherItem.isWeapon && otherItem.itemType != "WeaponThrown"))
						{
							agent.agentInvDatabase.DestroyItem(otherItem);
						}
						else
						{
							agent.agentInvDatabase.SubtractFromItemCount(otherItem, 1);
						}
						InvItem invItem4 = new InvItem();
						invItem4.invItemName = "Cocktail";
						invItem4.invItemCount = 1;
						invItem4.contents.Clear();
						invItem4.SetupDetails(false);
						if (otherItem.invItemName == "Syringe")
						{
							invItem4.contents.Clear();
							invItem4.contents.Add(otherItem.contents[0]);
							if (this.gc.syringesIdentified.Contains(otherItem.contents[0]) || agent.statusEffects.hasTrait("IdentifyScience") || otherItem.identifiedContents)
							{
								invItem4.identifiedContents = true;
							}
						}
						else if (otherItem.itemType == "Consumable" && otherItem.Categories.Contains("Drugs"))
						{
							invItem4.contents.Clear();
							invItem4.contents.Add(otherItem.statusEffect);
							invItem4.identifiedContents = true;
						}
						agent.inventory.AddItemOrDrop(invItem4);
						this.gc.audioHandler.Play(agent, "CombineItem");
					}
				}
				return true;
			}
			if (item.invItemName == "FoodProcessor" && !otherItem.Categories.Contains("Food") && !otherItem.questItem && otherItem.invItemName != "Money" && otherItem.invItemName != "BananaPeel" && item != otherItem && !otherItem.CantDrop(agent) && otherItem.itemValue != 0)
			{
				if (combineType == "Combine")
				{
					InvItem invItem5 = agent.agentInvDatabase.FindItem("FoodProcessor");
					InvItem invItem6;
					if (item.invItemName == "FoodProcessor")
					{
						invItem6 = otherItem;
					}
					else
					{
						invItem6 = item;
					}
					if (agent.agentInvDatabase.equippedWeapon == invItem6)
					{
						agent.agentInvDatabase.UnequipWeapon();
					}
					else if (agent.agentInvDatabase.equippedArmor == invItem6)
					{
						agent.agentInvDatabase.UnequipArmor();
					}
					else if (agent.agentInvDatabase.equippedArmorHead == invItem6)
					{
						agent.agentInvDatabase.UnequipArmorHead();
					}
					if (invItem6.isArmor || invItem6.isArmorHead || invItem6.hasCharges || (invItem6.isWeapon && invItem6.itemType != "WeaponThrown"))
					{
						agent.agentInvDatabase.DestroyItem(invItem6);
					}
					else
					{
						agent.agentInvDatabase.SubtractFromItemCount(invItem6, 1);
					}
					if (!this.gc.challenges.Contains("NoLimits"))
					{
						agent.agentInvDatabase.SubtractFromItemCount(agent.agentInvDatabase.FindItem("FoodProcessor"), 1);
					}
					if (invItem5.invItemCount <= 0)
					{
						agent.mainGUI.invInterface.HideDraggedItem();
						agent.mainGUI.invInterface.HideTarget();
					}
					InvItem invItem7 = new InvItem();
					invItem7.invItemName = "Fud";
					invItem7.invItemCount = 1;
					invItem7.contents.Clear();
					invItem7.SetupDetails(false);
					if (otherItem.invItemName == "FoodProcessor")
					{
						agent.inventory.AddItemOrDrop(invItem7);
						agent.mainGUI.invInterface.HideDraggedItem();
					}
					else
					{
						agent.inventory.AddItemOrDrop(invItem7);
					}
					this.gc.audioHandler.Play(agent, "CombineItem");
				}
				return true;
			}
			if (item.invItemName == "AmmoProcessor" && item.itemType != "WeaponProjectile" && !otherItem.questItem && otherItem.invItemName != "Money" && item != otherItem && !otherItem.CantDrop(agent) && otherItem.itemValue != 0)
			{
				if (combineType == "Combine")
				{
					bool flag2 = false;
					foreach (InvItem invItem8 in agent.agentInvDatabase.InvItemList)
					{
						if (invItem8.itemType == "WeaponProjectile" && !invItem8.noRefills && !invItem8.Categories.Contains("NotRealWeapons"))
						{
							flag2 = true;
							break;
						}
					}
					if (flag2)
					{
						InvItem invItem9 = agent.agentInvDatabase.FindItem("AmmoProcessor");
						InvItem invItem10;
						if (item.invItemName == "AmmoProcessor")
						{
							invItem10 = otherItem;
						}
						else
						{
							invItem10 = item;
						}
						if (agent.agentInvDatabase.equippedWeapon == invItem10)
						{
							agent.agentInvDatabase.UnequipWeapon();
						}
						else if (agent.agentInvDatabase.equippedArmor == invItem10)
						{
							agent.agentInvDatabase.UnequipArmor();
						}
						else if (agent.agentInvDatabase.equippedArmorHead == invItem10)
						{
							agent.agentInvDatabase.UnequipArmorHead();
						}
						if (invItem10.isArmor || invItem10.isArmorHead || invItem10.hasCharges || (invItem10.isWeapon && invItem10.itemType != "WeaponThrown"))
						{
							agent.agentInvDatabase.DestroyItem(invItem10);
						}
						else
						{
							agent.agentInvDatabase.SubtractFromItemCount(invItem10, 1);
						}
						if (!this.gc.challenges.Contains("NoLimits"))
						{
							agent.agentInvDatabase.SubtractFromItemCount(agent.agentInvDatabase.FindItem("AmmoProcessor"), 1);
						}
						if (invItem9.invItemCount <= 0)
						{
							agent.mainGUI.invInterface.HideDraggedItem();
							agent.mainGUI.invInterface.HideTarget();
						}
						float num = Mathf.Clamp01((float)invItem10.itemValue / 150f);
						int num2 = 0;
						foreach (InvItem invItem11 in agent.agentInvDatabase.InvItemList)
						{
							if (invItem11.itemType == "WeaponProjectile" && !invItem11.noRefills && !invItem11.Categories.Contains("NotRealWeapons"))
							{
								int num3 = Mathf.Clamp((int)((float)invItem11.maxAmmo * num), 1, 1000);
								this.gc.mainGUI.invInterface.DirtySlots();
								invItem11.invItemCount += num3;
								if (invItem11.invItemCount > invItem11.maxAmmo)
								{
									invItem11.invItemCount = invItem11.maxAmmo;
								}
								agent.agentInvDatabase.StartCoroutine(agent.agentInvDatabase.EquipItemAnim(agent.agentInvDatabase.InvItemList[num2]));
							}
							num2++;
						}
						if (otherItem.invItemName == "AmmoProcessor")
						{
							agent.mainGUI.invInterface.HideDraggedItem();
						}
						this.gc.audioHandler.Play(agent, "CombineItem");
					}
					else
					{
						agent.SayDialogue("CantUseAmmoProcessor");
						this.gc.audioHandler.Play(agent, "CantDo");
						agent.mainGUI.invInterface.HideDraggedItem();
						agent.mainGUI.invInterface.HideTarget();
					}
				}
				return true;
			}
			if (item.invItemName == "PortableSellOMatic" && !otherItem.questItem && otherItem.invItemName != "Money" && otherItem.itemValue != 0 && item != otherItem && !otherItem.CantDrop(agent))
			{
				if (combineType == "Combine")
				{
					if (agent.agentInvDatabase.equippedWeapon == otherItem)
					{
						agent.agentInvDatabase.UnequipWeapon();
					}
					else if (agent.agentInvDatabase.equippedArmor == otherItem)
					{
						agent.agentInvDatabase.UnequipArmor();
					}
					else if (agent.agentInvDatabase.equippedArmorHead == otherItem)
					{
						agent.agentInvDatabase.UnequipArmorHead();
					}
					if (otherItem.invItemName == agent.oma.bigQuestTarget1)
					{
						if (this.gc.serverPlayer)
						{
							this.gc.quests.AddBigQuestPoints(agent, otherItem, "SellItem");
						}
						else
						{
							this.gc.playerAgent.objectMult.CallCmdAddBigQuestPoints("SellItem");
						}
					}
					if (otherItem.isArmor || otherItem.isArmorHead || otherItem.hasCharges || (otherItem.isWeapon && otherItem.itemType != "WeaponThrown"))
					{
						agent.agentInvDatabase.DestroyItem(otherItem);
					}
					else
					{
						agent.agentInvDatabase.SubtractFromItemCount(otherItem, 1);
					}
					InvItem invItem12 = new InvItem();
					invItem12.invItemName = "Money";
					invItem12.invItemCount = agent.determineMoneyCostSelling(otherItem, otherItem.itemValue, "PortableSellOMatic");
					invItem12.ItemSetup(true);
					agent.inventory.AddItemOrDrop(invItem12);
					this.gc.audioHandler.Play(agent, "BuyItem");
				}
				return true;
			}
			if (item.invItemName == "ArmorDurabilityDoubler" && (otherItem.isArmor || otherItem.isArmorHead) && otherItem.initCount != 1)
			{
				if (combineType == "Combine")
				{
					otherItem.invItemCount = 200;
					agent.agentInvDatabase.SubtractFromItemCount(agent.agentInvDatabase.FindItem("ArmorDurabilityDoubler"), 1);
					if (item.invItemName == "ArmorDurabilityDoubler")
					{
						agent.mainGUI.invInterface.HideDraggedItem();
						agent.mainGUI.invInterface.HideTarget();
					}
					else
					{
						agent.mainGUI.invInterface.PutDraggedItemBack();
					}
					this.gc.audioHandler.Play(agent, "CombineItem");
				}
				return true;
			}
			if (item.invItemName == "MeleeDurabilityDoubler" && otherItem.itemType == "WeaponMelee")
			{
				if (combineType == "Combine")
				{
					otherItem.invItemCount = 200;
					agent.agentInvDatabase.SubtractFromItemCount(agent.agentInvDatabase.FindItem("MeleeDurabilityDoubler"), 1);
					agent.mainGUI.invInterface.HideDraggedItem();
					agent.mainGUI.invInterface.HideTarget();
					this.gc.audioHandler.Play(agent, "CombineItem");
				}
				return true;
			}
			return false;
		}
	}
}
