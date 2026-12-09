using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;
using UnityEngine.UI;

public class LevelTransition : MonoBehaviour
{
	private GameController gc;

	private void Start()
	{
		this.gc = GameController.gameController;
	}

	public void ChangeLevel()
	{
		Debug.Log("ChangeLevel");
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.gc.playerAgent.objectMult.CallRpcLevelTransition();
		}
		this.gc.levelTransitioning = true;
		this.gc.playerControl.SetCantPressGameplayButtons("All", 1, 0);
		try
		{
			this.gc.playerAgent.skillBar.DynamicTextQueue.Clear();
			this.gc.playerAgent.skillBar.ColorQueue.Clear();
			this.gc.playerAgent.skillBar.skillBarDynamicText.text = string.Empty;
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.gc.playerAgent2.skillBar.DynamicTextQueue.Clear();
				this.gc.playerAgent2.skillBar.ColorQueue.Clear();
				this.gc.playerAgent2.skillBar.skillBarDynamicText.text = string.Empty;
			}
			if (this.gc.fourPlayerMode)
			{
				this.gc.playerAgent3.skillBar.DynamicTextQueue.Clear();
				this.gc.playerAgent4.skillBar.DynamicTextQueue.Clear();
				this.gc.playerAgent3.skillBar.skillBarDynamicText.text = string.Empty;
				this.gc.playerAgent3.skillBar.ColorQueue.Clear();
				this.gc.playerAgent4.skillBar.ColorQueue.Clear();
				this.gc.playerAgent4.skillBar.skillBarDynamicText.text = string.Empty;
			}
		}
		catch
		{
		}
		this.gc.mainGUICount = 0;
		this.gc.worldSpaceGUICount = 0;
		this.gc.nonClickableGUICount = 0;
		this.gc.playfieldObjectCount = 16;
		this.gc.agentCount = 16;
		this.gc.bulletCount = 0;
		this.gc.itemCount = 0;
		this.gc.noiseCount = 0;
		this.gc.invItemCount = 0;
		this.gc.objectRealCount = 0;
		this.gc.chestCount = 0;
		this.gc.spawnerCount = 0;
		this.gc.floorPenaltiesCount = 0;
		this.gc.lightRealCount = 0;
		if (this.gc.loadPoolsScene)
		{
			this.gc.poolsScene.ResetPool();
		}
		else
		{
			for (int i = 0; i < this.gc.wallsList.Count; i++)
			{
				global::UnityEngine.Object.Destroy(this.gc.wallsList[i].gameObject);
			}
			this.gc.wallsList.Clear();
		}
		while (this.gc.dangerList.Count > 0)
		{
			Danger danger = this.gc.dangerList[0];
			try
			{
				danger.DestroyMe(false);
			}
			catch
			{
				this.gc.dangerList.Remove(danger);
			}
			this.gc.dangerListNoCollider.Remove(danger);
		}
		Danger[] array = global::UnityEngine.Object.FindObjectsOfType<Danger>();
		if (array.Length > 0)
		{
			Debug.LogError("Extra Dangers: " + array.Length);
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j].gameObject.activeSelf)
				{
					array[j].DestroyMe(false);
				}
			}
		}
		this.gc.dangerListNoCollider.Clear();
		this.gc.dangerList.Clear();
		while (this.gc.firesList.Count > 0)
		{
			Fire fire = this.gc.firesList[0];
			try
			{
				fire.DestroyMe();
			}
			catch
			{
			}
			this.gc.firesList.Remove(fire);
		}
		Fire[] array2 = global::UnityEngine.Object.FindObjectsOfType<Fire>();
		if (array2.Length > 0)
		{
			Debug.LogError("Extra Fires: " + array2.Length);
			for (int k = 0; k < array2.Length; k++)
			{
				if (array2[k].gameObject.activeSelf)
				{
					try
					{
						array2[k].DestroyMe();
					}
					catch
					{
					}
				}
			}
		}
		array2 = global::UnityEngine.Object.FindObjectsOfType<Fire>();
		if (array2.Length > 0)
		{
			Debug.LogError("Extra Fires 2: " + array2.Length);
			for (int l = 0; l < array2.Length; l++)
			{
				if (array2[l].gameObject.activeSelf)
				{
					Debug.LogError(string.Concat(new object[]
					{
						array2[l],
						" - ",
						array2[l].UID,
						" - ",
						array2[l].objectReal,
						" - ",
						array2[l].agent,
						" - ",
						array2[l].burningObject,
						" - ",
						array2[l].burningObjectAgent,
						" - ",
						array2[l].burningObjectItem,
						" - ",
						array2[l].burningObjectWall,
						" - ",
						array2[l].burningObjectObjectReal,
						" -  - ",
						array2[l].sourceObject
					}));
					global::UnityEngine.Object.Destroy(array2[l].gameObject);
				}
			}
		}
		for (int m = 0; m < this.gc.agentList.Count; m++)
		{
			try
			{
				if (this.gc.agentList[m].agentSecurityBeams != null)
				{
					this.gc.agentList[m].agentSecurityBeams.RemoveParticles(false, false);
				}
			}
			catch
			{
				Debug.LogError("Error Removing agentSecurityBeams Particles: " + this.gc.agentList[m]);
			}
		}
		for (int n = 0; n < this.gc.agentListWithBackups.Count; n++)
		{
			try
			{
				if (this.gc.agentListWithBackups[n].talkText != null)
				{
					this.gc.agentListWithBackups[n].talkText.DestroyMe();
				}
			}
			catch
			{
				Debug.LogError("Error Destroying Agent TalkText: " + this.gc.agentListWithBackups[n]);
			}
			try
			{
				if (this.gc.agentListWithBackups[n].stateIndicator != null)
				{
					this.gc.agentListWithBackups[n].stateIndicator.StateIndicatorOff();
				}
			}
			catch
			{
				Debug.LogError("Error Destroying Agent StateIndicator: " + this.gc.agentListWithBackups[n]);
			}
			try
			{
				if (this.gc.agentListWithBackups[n].agentHealthBar != null)
				{
					this.gc.agentListWithBackups[n].agentHealthBar.DestroyMe();
				}
			}
			catch
			{
				Debug.LogError("Error Destroying AgentHealthBar: " + this.gc.agentListWithBackups[n]);
			}
			try
			{
				if (!this.gc.agentPools || this.gc.agentListWithBackups[n].isPlayer != 0)
				{
					if (this.gc.multiplayerMode)
					{
						if (this.gc.agentListWithBackups[n].isPlayer != 0)
						{
						}
					}
					else
					{
						global::UnityEngine.Object.Destroy(this.gc.agentListWithBackups[n].gameObject);
					}
				}
			}
			catch
			{
				Debug.LogError("Error Destroying Agent: " + this.gc.agentListWithBackups[n]);
			}
		}
		if (this.gc.multiplayerMode)
		{
			Agent[] array3 = global::UnityEngine.Object.FindObjectsOfType<Agent>();
			for (int num = 0; num < array3.Length; num++)
			{
				try
				{
					if (array3[num].name.Contains("Playerr"))
					{
						this.gc.poolsScene.ResetAgent(array3[num]);
					}
				}
				catch
				{
					Debug.LogError("Error Resetting " + array3[num]);
				}
			}
		}
		try
		{
			if (this.gc.agentPools)
			{
				if (this.gc.multiplayerMode)
				{
					if (this.gc.justCameFromHomeBase)
					{
						this.gc.poolsScene.ResetLocalPoolAgent();
					}
					else if (this.gc.serverPlayer)
					{
						this.gc.poolsScene.ResetPoolAgent();
					}
					else
					{
						this.gc.poolsScene.ResetPoolAgent();
					}
				}
				else
				{
					this.gc.poolsScene.ResetPoolAgent();
				}
			}
		}
		catch
		{
			Debug.LogError("Error in ResetPoolAgent");
		}
		this.gc.agentList.Clear();
		this.gc.agentListWithBackups.Clear();
		this.gc.agentDic.Clear();
		this.gc.agentDicWithBackups.Clear();
		this.gc.deadAgentList.Clear();
		this.gc.lastSawAgentList.Clear();
		this.gc.activeBrainAgentList.Clear();
		this.gc.activeBrainAgentListIDs.Clear();
		this.gc.agentFixedUpdateList.Clear();
		this.gc.butlerBotList.Clear();
		if (!this.gc.agentPools)
		{
			this.gc.backupAgent0.Clear();
		}
		if (this.gc.dummyAgent != null && !this.gc.agentPools)
		{
			global::UnityEngine.Object.Destroy(this.gc.dummyAgent.gameObject);
		}
		Agent[] array4 = global::UnityEngine.Object.FindObjectsOfType<Agent>();
		if (array4.Length > 0)
		{
			for (int num2 = 0; num2 < array4.Length; num2++)
			{
				if (array4[num2].gameObject.activeSelf && array4[num2].isPlayer == 0 && array4[num2].playerColor == 0 && !array4[num2].isDummy)
				{
					Debug.LogError("Removing Extra Agent 1: " + array4[num2]);
					try
					{
						array4[num2].DestroyMe();
					}
					catch
					{
					}
				}
			}
		}
		array4 = global::UnityEngine.Object.FindObjectsOfType<Agent>();
		if (array4.Length > 0)
		{
			for (int num3 = 0; num3 < array4.Length; num3++)
			{
				if (array4[num3].gameObject.activeSelf && array4[num3].isPlayer == 0 && array4[num3].playerColor == 0 && !array4[num3].isDummy)
				{
					Debug.LogError("Removing Extra Agent 2: " + array4[num3]);
					global::UnityEngine.Object.Destroy(array4[num3].gameObject);
				}
			}
		}
		AgentHealthBar[] array5 = global::UnityEngine.Object.FindObjectsOfType<AgentHealthBar>();
		if (array5.Length > 0)
		{
			Debug.Log("Extra AgentHealthBars: " + array5.Length);
			for (int num4 = 0; num4 < array5.Length; num4++)
			{
				if (array5[num4].gameObject.activeSelf)
				{
					Debug.Log("Removing Extra AgentHealthBar: " + array5[num4].agent);
					try
					{
						array5[num4].DestroyMe();
					}
					catch
					{
					}
				}
			}
		}
		array5 = global::UnityEngine.Object.FindObjectsOfType<AgentHealthBar>();
		if (array5.Length > 0)
		{
			Debug.LogError("Extra AgentHealthBars 2: " + array5.Length);
			for (int num5 = 0; num5 < array5.Length; num5++)
			{
				if (array5[num5].gameObject.activeSelf)
				{
					Debug.LogError("Removing Extra AgentHealthBar: " + array5[num5].agent);
					global::UnityEngine.Object.Destroy(array5[num5].gameObject);
				}
			}
		}
		for (int num6 = 0; num6 < this.gc.objectRealList.Count; num6++)
		{
			try
			{
				if (this.gc.objectRealList[num6].objectName == "SecurityCam")
				{
					this.gc.objectRealList[num6].GetComponent<SecurityCam>().RemoveAllParticles();
				}
			}
			catch
			{
				Debug.LogError("Error Removing SecurityCam Particles : " + this.gc.objectRealList[num6]);
			}
			try
			{
				if (this.gc.objectRealList[num6].lightTemp != null)
				{
					this.gc.objectRealList[num6].lightTemp.RecycleMe();
				}
			}
			catch
			{
				Debug.LogError("Error Removing LightTemp on: " + this.gc.objectRealList[num6]);
			}
		}
		for (int num7 = 0; num7 < this.gc.objectRealListWithDestroyed.Count; num7++)
		{
			try
			{
				ObjectReal objectReal = this.gc.objectRealListWithDestroyed[num7];
				try
				{
					if (objectReal.talkText != null)
					{
						objectReal.talkText.DestroyMe();
					}
				}
				catch
				{
					Debug.LogError("Error Destroying ObjectReal TalkText: " + objectReal);
				}
				try
				{
					if (objectReal.stateIndicator != null)
					{
						objectReal.stateIndicator.StateIndicatorOff();
					}
				}
				catch
				{
					Debug.LogError("Error Destroying ObjectReal StateIndicator: " + objectReal);
				}
				try
				{
					if ((!this.gc.poolsScene.CanPoolObject(objectReal.objectName) || !this.gc.objectPools || objectReal.mustDestroyNotRecycle) && objectReal && (!objectReal.dontRecycleOrDestroy || objectReal.mustDestroyNotRecycle))
					{
						global::UnityEngine.Object.Destroy(this.gc.objectRealListWithDestroyed[num7].gameObject);
					}
				}
				catch
				{
					Debug.LogError("Error Destroying ObjectReal: " + objectReal);
				}
			}
			catch
			{
			}
		}
		if (this.gc.objectPools && (this.gc.serverPlayer || this.gc.justCameFromHomeBase))
		{
			this.gc.poolsScene.ResetPoolObjectReal();
		}
		else if (this.gc.objectPools && !this.gc.serverPlayer)
		{
			this.gc.poolsScene.ResetPoolObjectRealClient();
		}
		this.gc.objectRealListWithDestroyed.Clear();
		this.gc.objectRealList.Clear();
		this.gc.objectRealListActive.Clear();
		this.gc.objectRealListAnimatedSprite.Clear();
		this.gc.objectRealListAnimator.Clear();
		this.gc.objectRealListLateUpdate.Clear();
		this.gc.objectRealListTemp.Clear();
		this.gc.objectRealListUpdate.Clear();
		this.gc.chestList.Clear();
		this.gc.chestDic.Clear();
		this.gc.windowList.Clear();
		this.gc.lockdownWallList.Clear();
		ObjectReal[] array6 = global::UnityEngine.Object.FindObjectsOfType<ObjectReal>();
		if (array6.Length > 0)
		{
			for (int num8 = 0; num8 < array6.Length; num8++)
			{
				if (!array6[num8].mustDestroyNotRecycle)
				{
					Debug.LogError("Removing Extra ObjectReal: " + array6[num8]);
					global::UnityEngine.Object.Destroy(array6[num8].gameObject);
				}
			}
		}
		while (this.gc.itemList.Count > 0)
		{
			Item item = this.gc.itemList[0];
			try
			{
				this.gc.playfieldObjectDic.Remove(item.UID);
			}
			catch
			{
			}
			try
			{
				item.DestroyMe();
			}
			catch
			{
			}
			this.gc.itemList.Remove(item);
			this.gc.moneyList.Remove(item);
			this.gc.weaponList.Remove(item);
		}
		this.gc.itemDic.Clear();
		while (this.gc.wreckageList.Count > 0)
		{
			Item item2 = this.gc.wreckageList[0];
			try
			{
				item2.DestroyMe();
			}
			catch
			{
			}
			this.gc.wreckageList.Remove(item2);
		}
		for (int num9 = 0; num9 < this.gc.wreckageList2.Count; num9++)
		{
			if (num9 < 400)
			{
				try
				{
					this.gc.wreckageList2[num9].GetComponent<tk2dSprite>().color = Color.white;
					this.gc.wreckageList2[num9].gameObject.Recycle();
				}
				catch
				{
				}
			}
			else
			{
				try
				{
					global::UnityEngine.Object.Destroy(this.gc.wreckageList2[num9].gameObject);
				}
				catch
				{
				}
			}
		}
		this.gc.wreckageList2.Clear();
		while (this.gc.factoryItemList.Count > 0)
		{
			FactoryItem factoryItem = this.gc.factoryItemList[0];
			try
			{
				this.gc.playfieldObjectDic.Remove(factoryItem.GetComponent<Item>().UID);
			}
			catch
			{
			}
			try
			{
				factoryItem.GetComponent<Item>().DestroyMe();
			}
			catch
			{
			}
			this.gc.factoryItemList.Remove(factoryItem);
		}
		for (int num10 = 0; num10 < this.gc.floorDecalsList.Count; num10++)
		{
			try
			{
				global::UnityEngine.Object.Destroy(this.gc.floorDecalsList[num10]);
			}
			catch
			{
			}
		}
		this.gc.floorDecalsList.Clear();
		this.gc.extraObjectSprites.Clear();
		while (this.gc.conveyorBeltList.Count > 0)
		{
			ConveyorBelt conveyorBelt = this.gc.conveyorBeltList[0];
			try
			{
				conveyorBelt.DestroyMe();
			}
			catch
			{
			}
			this.gc.conveyorBeltList.Remove(conveyorBelt);
		}
		while (this.gc.explosionList.Count > 0)
		{
			Explosion explosion = this.gc.explosionList[0];
			try
			{
				explosion.DestroyMe();
			}
			catch
			{
			}
			this.gc.explosionList.Remove(explosion);
		}
		base.StartCoroutine(this.DestroyStuffLate());
		while (this.gc.bulletList.Count > 0)
		{
			Bullet bullet = this.gc.bulletList[0];
			try
			{
				bullet.DestroyMe();
			}
			catch
			{
			}
			this.gc.bulletList.Remove(bullet);
		}
		this.gc.bulletDic.Clear();
		while (this.gc.gasesList.Count > 0)
		{
			Gas gas = this.gc.gasesList[0];
			try
			{
				gas.DestroyMe();
			}
			catch
			{
			}
			this.gc.gasesList.Remove(gas);
		}
		while (this.gc.bombsFallingList.Count > 0)
		{
			BombFalling bombFalling = this.gc.bombsFallingList[0];
			try
			{
				bombFalling.DestroyMe();
			}
			catch
			{
			}
			this.gc.bombsFallingList.Remove(bombFalling);
		}
		while (this.gc.watersList.Count > 0)
		{
			Water water = this.gc.watersList[0];
			try
			{
				water.DestroyMe();
			}
			catch
			{
			}
			this.gc.watersList.Remove(water);
		}
		while (this.gc.noiseList.Count > 0)
		{
			Noise noise = this.gc.noiseList[0];
			try
			{
				noise.DestroyMe();
			}
			catch
			{
			}
			this.gc.noiseList.Remove(noise);
		}
		this.gc.noiseDic.Clear();
		for (int num11 = 0; num11 < this.gc.objectInfoList.Count; num11++)
		{
			try
			{
				this.gc.objectInfoList[num11].Recycle<ObjectInfo>();
			}
			catch
			{
				Debug.LogError("CATCHED");
			}
		}
		for (int num12 = 0; num12 < this.gc.objectInfoListAll.Count; num12++)
		{
			try
			{
				ObjectInfo objectInfo = this.gc.objectInfoListAll[num12];
				if (objectInfo != null)
				{
					objectInfo.canvas.enabled = false;
					objectInfo.isActive = false;
					objectInfo.fakeActive = false;
					objectInfo.SetupForDestroy();
					this.gc.objectInfoList.Remove(objectInfo);
				}
			}
			catch
			{
				Debug.LogError("Error Removing ObjectInfo");
			}
		}
		for (int num13 = 0; num13 < this.gc.lightRealsList.Count; num13++)
		{
			try
			{
				if (this.gc.lightRealsList[num13].name != "LightRealAgent" && this.gc.lightRealsList[num13].name != "RogueLight")
				{
					global::UnityEngine.Object.Destroy(this.gc.lightRealsList[num13].gameObject);
				}
				else if (this.gc.lightRealsList[num13].name == "RogueLight")
				{
					this.gc.lightRealsList[num13].gameObject.SetActive(false);
				}
			}
			catch
			{
			}
		}
		this.gc.lightRealsList.Clear();
		for (int num14 = 0; num14 < this.gc.lightRealsAmbientList.Count; num14++)
		{
			try
			{
				global::UnityEngine.Object.Destroy(this.gc.lightRealsAmbientList[num14].gameObject);
			}
			catch
			{
			}
		}
		this.gc.lightRealsAmbientList.Clear();
		for (int num15 = 0; num15 < this.gc.soundHelperList.Count; num15++)
		{
			try
			{
				this.gc.soundHelperList[num15].go.Recycle();
			}
			catch
			{
			}
		}
		for (int num16 = 0; num16 < this.gc.statusTextList.Count; num16++)
		{
			StatusText statusText = this.gc.statusTextList[0];
			try
			{
				statusText.DestroyMe();
			}
			catch
			{
			}
		}
		for (int num17 = 0; num17 < this.gc.questMarkerList.Count; num17++)
		{
			try
			{
				global::UnityEngine.Object.Destroy(this.gc.questMarkerList[num17].gameObject);
			}
			catch
			{
			}
		}
		this.gc.questMarkerList.Clear();
		for (int num18 = 0; num18 < this.gc.questMarkerSmallList.Count; num18++)
		{
			try
			{
				global::UnityEngine.Object.Destroy(this.gc.questMarkerSmallList[num18].gameObject);
			}
			catch
			{
			}
		}
		this.gc.questMarkerSmallList.Clear();
		foreach (PatrolPoint patrolPoint in this.gc.patrolPointList)
		{
			try
			{
				global::UnityEngine.Object.Destroy(patrolPoint.gameObject);
			}
			catch
			{
			}
		}
		this.gc.patrolPointList.Clear();
		foreach (Hole hole in this.gc.holeList)
		{
			try
			{
				global::UnityEngine.Object.Destroy(hole.gameObject);
			}
			catch
			{
			}
		}
		this.gc.holeList.Clear();
		for (int num19 = 0; num19 < this.gc.loadLevel.levelChunks.Count; num19++)
		{
			try
			{
				global::UnityEngine.Object.Destroy(this.gc.loadLevel.levelChunks[num19].gameObject);
			}
			catch
			{
			}
		}
		this.gc.loadLevel.levelChunks.Clear();
		foreach (GameObject gameObject in this.gc.floorPenaltiesList)
		{
			try
			{
				global::UnityEngine.Object.Destroy(gameObject);
			}
			catch
			{
			}
		}
		this.gc.floorPenaltiesList.Clear();
		foreach (GameObject gameObject2 in this.gc.ownerPropertyList)
		{
			try
			{
				global::UnityEngine.Object.Destroy(gameObject2);
			}
			catch
			{
			}
		}
		this.gc.ownerPropertyList.Clear();
		IEnumerator enumerator5 = this.gc.particleEffectsNest.transform.GetEnumerator();
		try
		{
			while (enumerator5.MoveNext())
			{
				object obj = enumerator5.Current;
				Transform transform = (Transform)obj;
				try
				{
					global::UnityEngine.Object.Destroy(transform.gameObject);
				}
				catch
				{
				}
			}
		}
		finally
		{
			IDisposable disposable;
			if ((disposable = enumerator5 as IDisposable) != null)
			{
				disposable.Dispose();
			}
		}
		foreach (KeyValuePair<int, PlayfieldObject> keyValuePair in this.gc.playfieldObjectDic)
		{
			PlayfieldObject value = keyValuePair.Value;
			if (value != null && !value.dontDestroyOnLevelEnd && value.playfieldObjectType == "Agent" && !this.gc.agentPools)
			{
				global::UnityEngine.Object.Destroy(value);
			}
		}
		this.gc.playfieldObjectDic.Clear();
		for (int num20 = 0; num20 < this.gc.playerAgentList.Count; num20++)
		{
			try
			{
				if (this.gc.playerAgentList[num20].playerIndicator != null)
				{
					global::UnityEngine.Object.Destroy(this.gc.playerAgentList[num20].playerIndicator.gameObject);
				}
			}
			catch
			{
				Debug.LogError("Error Destroying PlayerIndicator for: " + this.gc.playerAgentList[num20]);
			}
			try
			{
				if (this.gc.playerAgentList[num20].operatingBar != null)
				{
					global::UnityEngine.Object.Destroy(this.gc.playerAgentList[num20].operatingBar.gameObject);
				}
			}
			catch
			{
				Debug.LogError("Error Destroying OperatingBar for: " + this.gc.playerAgentList[num20]);
			}
		}
		this.gc.quests.mainQuestList.Clear();
		this.gc.quests.unchangingQuestList.Clear();
		this.gc.quests.questItemsGiven.Clear();
		this.gc.quests.questRetrieveItemsGiven.Clear();
		this.gc.quests.levelQuestTypes.Clear();
		this.gc.quests.triedBigQuestChunks.Clear();
		this.gc.quests.settingUpQuests = false;
		this.gc.quests.questTriesMain = 0;
		this.gc.quests.numQuests = 0;
		this.gc.quests.floorComplete = false;
		this.gc.quests.secretWerewolfAssigned = false;
		this.gc.quests.guardTargetAssigned = false;
		this.gc.quests.numGuardSequence = 0;
		this.gc.quests.createdAssassinTargets = false;
		this.gc.quests.guardTargetCheck = false;
		this.gc.quests.questTriesTotal = 4;
		this.gc.quests.totalQuests = 4;
		this.gc.quests.oneQuest = string.Empty;
		this.gc.quests.bigQuestObjectList.Clear();
		this.gc.quests.determinedIfCanHaveBigQuests = false;
		this.gc.quests.canHaveBigQuestsAllPlayers = false;
		try
		{
			for (int num21 = 0; num21 < this.gc.mainGUI.questSheetScript.questSlot.Length; num21++)
			{
				this.gc.mainGUI.questSheetScript.questSlot[num21].myQuest = null;
			}
		}
		catch
		{
		}
		this.gc.levelFeelingsScript.startFeeling = false;
		this.gc.levelFeelingsScript.awoken = false;
		try
		{
			this.gc.levelFeelingsScript.floorCover.color = Vector4.zero;
		}
		catch
		{
		}
		this.gc.levelFeelingsScript.StopAllCoroutines();
		this.gc.levelFeelingsScript.CancelInvoke();
		this.gc.levelFeelingsScript.giantBombsExploded = false;
		if (this.gc.customLevel)
		{
			for (int num22 = 0; num22 < this.gc.loadLevel.customLevel.levelMutators.Count; num22++)
			{
				string text = this.gc.loadLevel.customLevel.levelMutators[num22];
				this.gc.challenges.Remove(text);
				this.gc.sessionDataBig.challenges.Remove(text);
				this.gc.sessionDataBig.originalChallenges.Remove(text);
			}
		}
		this.gc.spawnerDic.Clear();
		this.gc.spawnerBasicList.Clear();
		this.gc.loadLevel.spawners.Clear();
		this.gc.loadLevel.spawnersBasic.Clear();
		this.gc.loadLevel.hasSetLevelTheme = false;
		this.gc.loadLevel.levelSizeModifier = 0f;
		this.gc.loadLevel.levelSizePixels = (float)(this.gc.loadLevel.levelSizeAxis * 16) * 0.64f;
		this.gc.loadLevel.levelSize = 0;
		this.gc.loadLevel.mapSizeDetermined = false;
		this.gc.loadLevel.curMapChunk = 0;
		this.gc.loadLevel.mapChunksAdded = 0;
		this.gc.loadLevel.chunkDx = 0f;
		this.gc.loadLevel.chunkDy = 0f;
		this.gc.loadLevel.chunksInLevel.Clear();
		this.gc.loadLevel.usedChunksThisLevel.Clear();
		this.gc.loadLevel.usedChunksThisLevelBasic.Clear();
		this.gc.loadLevel.usedChunksBeforeLevelLoad.Clear();
		this.gc.loadLevel.doorsMakeHard.Clear();
		this.gc.loadLevel.mapChunkArray = new MapChunk[this.gc.loadLevel.levelSizeAxis, this.gc.loadLevel.levelSizeAxis];
		for (int num23 = 0; num23 < this.gc.loadLevel.levelSizeAxis; num23++)
		{
			for (int num24 = 0; num24 < this.gc.loadLevel.levelSizeAxis; num24++)
			{
				this.gc.loadLevel.mapChunkArray[num23, num24] = new MapChunk();
			}
		}
		this.gc.loadLevel.staticChunk = null;
		this.gc.loadLevel.levelNorth = 5;
		this.gc.loadLevel.levelSouth = 5;
		this.gc.loadLevel.levelEast = 5;
		this.gc.loadLevel.levelWest = 5;
		this.gc.loadLevel.totalAISpeedOffset = 0f;
		this.gc.loadLevel.curAIOffsetGroup = 0;
		for (int num25 = 0; num25 < 6; num25++)
		{
			try
			{
				this.gc.loadLevel.AIOffsetGroups[num25].Clear();
			}
			catch
			{
			}
		}
		if (!this.gc.serverPlayer)
		{
			this.gc.loadLevel.passedFirstLevelClient = true;
		}
		this.gc.loadLevel.spawnFromPreviousLevel = false;
		this.gc.loadLevel.creatingMultPlayerAgent = false;
		this.gc.loadLevel.recentlyStartedLevel = false;
		this.gc.loadLevel.readyForSetupMore2 = false;
		this.gc.loadLevel.startedLoadStuff2 = false;
		this.gc.loadLevel.startedSetupMore = false;
		this.gc.loadLevel.startedSetupMore3 = false;
		this.gc.loadLevel.startedSetupMore4 = false;
		this.gc.loadLevel.setupInitialWalls = false;
		this.gc.loadLevel.placedDeportationCenter = false;
		this.gc.loadLevel.placedConfiscationCenter = false;
		this.gc.loadLevel.placedMayorOffice = false;
		this.gc.loadLevel.placedMayorHouse = false;
		this.gc.loadLevel.placedPodiumPark = false;
		this.gc.loadLevel.oneOfEachList.Clear();
		this.gc.loadLevel.settingNewLightingRenderer = false;
		this.gc.loadLevel.squareMap = false;
		this.gc.loadLevel.hasLakes = false;
		this.gc.loadLevel.hasLockdownWalls = false;
		this.gc.loadLevel.hasFlameGrates = false;
		this.gc.loadLevel.hasTracks = false;
		this.gc.loadLevel.quickGame = false;
		this.gc.loadLevel.continueGame = false;
		this.gc.loadLevel.switchingLevel = false;
		this.gc.loadLevel.switchLevelMessage = string.Empty;
		this.gc.loadLevel.restartingGame = false;
		this.gc.loadLevel.didComeFromElevator = false;
		this.gc.loadLevel.replaceCopWithGangbanger = false;
		this.gc.loadLevel.allChunksFilled = false;
		this.gc.loadLevel.setSecretWerewolf = false;
		this.gc.loadLevel.setArsonist = false;
		this.gc.loadLevel.shapeshifterSpawned = false;
		this.gc.loadLevel.levelContainsMayor = false;
		this.gc.loadLevel.setLevelContainsMayor = false;
		this.gc.loadLevel.waitingForCompletedRebuildChangedObjectsOverTime = false;
		this.gc.loadLevel.mustInvalidateSave = false;
		this.gc.loadLevel.mustDepleteContinue = false;
		this.gc.loadLevel.dontUseOnlyChunkPackChunks = false;
		try
		{
			this.gc.loadLevel.StopCoroutine(this.gc.loadLevel.AIOffsetGroupsCoroutine);
		}
		catch
		{
		}
		this.gc.tileInfo.tileArray = new TileData[this.gc.loadLevel.levelSizeAxis * 16, this.gc.loadLevel.levelSizeAxis * 16];
		if (this.gc.streamingWorld)
		{
			this.gc.tileInfo.tilemapWalls = this.gc.tileInfo.tilemapWallsOriginal;
		}
		for (int num26 = 0; num26 < this.gc.loadLevel.levelSizeAxis * 16; num26++)
		{
			for (int num27 = 0; num27 < this.gc.loadLevel.levelSizeAxis * 16; num27++)
			{
				this.gc.tileInfo.tileArray[num26, num27] = new TileData();
				this.gc.tileInfo.tilemapWalls.SetTile(num26, num27, 0, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(num26, num27, 0, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(num26, num27, 1, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(num26, num27, 2, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(num26, num27, 3, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(num26, num27, 4, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(num26, num27, 5, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(num26, num27, 6, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(num26, num27, 7, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(num26, num27, 8, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(num26, num27, 9, -1);
				this.gc.tileInfo.tilemapFloors.SetTile(num26, num27, 0, -1);
				this.gc.tileInfo.tilemapFloors2.SetTile(num26, num27, 0, -1);
				this.gc.tileInfo.tilemapFloors3.SetTile(num26, num27, 0, -1);
				this.gc.tileInfo.tilemapFloors4.SetTile(num26, num27, 0, -1);
				this.gc.tileInfo.tilemapLiquid.SetTile(num26, num27, 0, -1);
				this.gc.tileInfo.tilemapShadows.SetTile(num26, num27, 0, -1);
				this.gc.tileInfo.tilemapOutsideE.SetTile(num26, num27, 0, -1);
				this.gc.tileInfo.tilemapOutsideW.SetTile(num26, num27, 0, -1);
				this.gc.tileInfo.tilemapOverlays.SetTile(num26, num27, 0, -1);
			}
		}
		this.gc.multFailSafes.StopAllCoroutines();
		this.gc.tileInfo.wallsDirtied = false;
		this.gc.tileInfo.numWallsDirtied = 0;
		this.gc.tileInfo.prisonsBroken.Clear();
		this.gc.tileInfo.destroyedWalls.Clear();
		this.gc.tileInfo.lakeTiles.Clear();
		this.gc.tileInfo.lakeLightLocations.Clear();
		this.gc.tileInfo.changedLakeColor.Clear();
		this.gc.tileInfo.changedLakeColorTiles.Clear();
		this.gc.tileInfo.oilTiles.Clear();
		this.gc.tileInfo.waterTiles.Clear();
		this.gc.tileInfo.oozeTiles.Clear();
		this.gc.tileInfo.oozeEdges.Clear();
		this.gc.tileInfo.doorPositions.Clear();
		this.gc.tileInfo.windowPositionsEW.Clear();
		this.gc.tileInfo.windowPositionsNS.Clear();
		this.gc.tileInfo.simpleObjects.Clear();
		this.gc.tileInfo.simpleObjectPositions.Clear();
		this.gc.tileInfo.doorLightObstacles.Clear();
		this.gc.tileInfo.conveyorBeltList.Clear();
		this.gc.tileInfo.minimapUpdates.Clear();
		this.gc.tileInfo.lightsOffList.Clear();
		this.gc.tileInfo.lockdownZones.Clear();
		this.gc.tileInfo.conveyorBeltPosition = 0;
		this.gc.tileInfo.justSetWallTop = false;
		this.gc.tileInfo.endOfFrameBuild = false;
		this.gc.tileInfo.endOfFrameSetupTiles.Clear();
		this.gc.tileInfo.justSettingUpWindow = false;
		this.gc.tileInfo.cantRegen = false;
		this.gc.tileInfo.lakeN = 0f;
		this.gc.tileInfo.lakeS = 0f;
		this.gc.tileInfo.lakeE = 0f;
		this.gc.tileInfo.lakeW = 0f;
		this.gc.tileInfo.lakeNTile = 0;
		this.gc.tileInfo.lakeSTile = 0;
		this.gc.tileInfo.lakeETile = 0;
		this.gc.tileInfo.lakeWTile = 0;
		this.gc.tileInfo.oozeMinimapCount = 0;
		this.gc.tileInfo.origX = 0;
		this.gc.tileInfo.origY = 0;
		this.gc.clock.clockText.text = string.Empty;
		this.gc.clock.timeLeft = 0f;
		this.gc.clock.prevMinutes = string.Empty;
		this.gc.clock.prevSeconds = string.Empty;
		this.gc.clock.flashing = false;
		this.gc.clock.reachedZero = false;
		this.gc.clock.countingDown = false;
		this.gc.clock.startFindServerAgent = false;
		this.gc.clock.clockFlashing = false;
		this.gc.clock.gameObject.SetActive(true);
		this.gc.clock.StopAllCoroutines();
		this.gc.timer.timeTakenLevel = 0f;
		this.gc.timer.reachedTimeLimit = false;
		if (this.gc.audioHandler.musicFadeCoroutine != null)
		{
			this.gc.audioHandler.StopCoroutine(this.gc.audioHandler.musicFadeCoroutine);
			this.gc.musicPlayer.Stop();
		}
		if (this.gc.audioHandler.musicFadeInCoroutine != null)
		{
			this.gc.audioHandler.StopCoroutine(this.gc.audioHandler.musicFadeInCoroutine);
			this.gc.musicPlayer.Stop();
		}
		this.gc.audioHandler.fadeOutMusic = 0f;
		this.gc.audioHandler.fadeInMusic = 0f;
		this.gc.audioHandler.soundsPlaying.Clear();
		this.gc.audioHandler.soundsPlayingRecently.Clear();
		this.gc.audioHandler.preventPlaying.Clear();
		for (int num28 = 0; num28 < this.gc.quests.questCoroutineList.Count; num28++)
		{
			try
			{
				base.StopCoroutine(this.gc.quests.questCoroutineList[num28]);
			}
			catch
			{
			}
		}
		this.gc.quests.questCoroutineList.Clear();
		if (this.gc.awakenedObjects)
		{
			this.gc.mainGUI.HideEverything();
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.gc.mainGUI2.HideEverything();
			}
			if (this.gc.fourPlayerMode)
			{
				this.gc.mainGUI3.HideEverything();
				this.gc.mainGUI4.HideEverything();
			}
			this.gc.worldSpaceGUI.HideEverything();
			this.gc.mainGUI.HideStatsScreen();
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.gc.mainGUI2.HideStatsScreen();
			}
			if (this.gc.fourPlayerMode)
			{
				this.gc.mainGUI3.HideStatsScreen();
				this.gc.mainGUI4.HideStatsScreen();
			}
			this.gc.mainGUI.overInterface = false;
			this.gc.worldSpaceGUI.overInterface = false;
			this.gc.worldSpaceGUI.didSetStartingInfoRevert = false;
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.gc.mainGUI2.overInterface = false;
				this.gc.worldSpaceGUI2.overInterface = false;
				this.gc.worldSpaceGUI2.didSetStartingInfoRevert = false;
			}
			if (this.gc.fourPlayerMode)
			{
				this.gc.mainGUI3.overInterface = false;
				this.gc.mainGUI4.overInterface = false;
				this.gc.worldSpaceGUI3.overInterface = false;
				this.gc.worldSpaceGUI4.overInterface = false;
				this.gc.worldSpaceGUI3.didSetStartingInfoRevert = false;
				this.gc.worldSpaceGUI4.didSetStartingInfoRevert = false;
			}
			if (this.gc.mainGUI.invInterface != null)
			{
				foreach (InvSlot invSlot in this.gc.mainGUI.invInterface.Slots)
				{
					invSlot.overSlot = false;
				}
			}
			if ((this.gc.coopMode || this.gc.fourPlayerMode) && this.gc.mainGUI2.invInterface != null)
			{
				foreach (InvSlot invSlot2 in this.gc.mainGUI2.invInterface.Slots)
				{
					invSlot2.overSlot = false;
				}
			}
			if (this.gc.fourPlayerMode)
			{
				if (this.gc.mainGUI3.invInterface != null)
				{
					foreach (InvSlot invSlot3 in this.gc.mainGUI3.invInterface.Slots)
					{
						invSlot3.overSlot = false;
					}
				}
				if (this.gc.mainGUI4.invInterface != null)
				{
					foreach (InvSlot invSlot4 in this.gc.mainGUI4.invInterface.Slots)
					{
						invSlot4.overSlot = false;
					}
				}
			}
			try
			{
				this.gc.playerAgent.inventory.buffDisplay.RemoveArmor("Armor");
			}
			catch
			{
			}
			try
			{
				this.gc.playerAgent.inventory.buffDisplay.RemoveArmor("ArmorHead");
			}
			catch
			{
			}
			try
			{
				this.gc.playerAgent.inventory.buffDisplay.RemoveSpecialAbility();
			}
			catch
			{
			}
			if (!this.gc.coopMode)
			{
				if (!this.gc.fourPlayerMode)
				{
					goto IL_330E;
				}
			}
			try
			{
				this.gc.playerAgent2.inventory.buffDisplay.RemoveArmor("Armor");
			}
			catch
			{
			}
			try
			{
				this.gc.playerAgent2.inventory.buffDisplay.RemoveArmor("ArmorHead");
			}
			catch
			{
			}
			try
			{
				this.gc.playerAgent2.inventory.buffDisplay.RemoveSpecialAbility();
			}
			catch
			{
			}
			IL_330E:
			if (this.gc.fourPlayerMode)
			{
				try
				{
					this.gc.playerAgent3.inventory.buffDisplay.RemoveArmor("Armor");
				}
				catch
				{
				}
				try
				{
					this.gc.playerAgent3.inventory.buffDisplay.RemoveArmor("ArmorHead");
				}
				catch
				{
				}
				try
				{
					this.gc.playerAgent3.inventory.buffDisplay.RemoveSpecialAbility();
				}
				catch
				{
				}
				try
				{
					this.gc.playerAgent4.inventory.buffDisplay.RemoveArmor("Armor");
				}
				catch
				{
				}
				try
				{
					this.gc.playerAgent4.inventory.buffDisplay.RemoveArmor("ArmorHead");
				}
				catch
				{
				}
				try
				{
					this.gc.playerAgent4.inventory.buffDisplay.RemoveSpecialAbility();
				}
				catch
				{
				}
			}
			this.gc.minimap.startingChunk.gameObject.SetActive(false);
			this.gc.minimapBig.startingChunk.gameObject.SetActive(false);
			this.gc.minimap.endingChunk.gameObject.SetActive(false);
			this.gc.minimapBig.endingChunk.gameObject.SetActive(false);
			this.gc.minimap.playerMarker.gameObject.SetActive(true);
			this.gc.minimapBig.playerMarker.gameObject.SetActive(true);
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.gc.minimap.playerMarker2.gameObject.SetActive(true);
				this.gc.minimapBig.playerMarker2.gameObject.SetActive(true);
			}
			if (this.gc.fourPlayerMode)
			{
				this.gc.minimap.playerMarker3.gameObject.SetActive(true);
				this.gc.minimapBig.playerMarker3.gameObject.SetActive(true);
				this.gc.minimap.playerMarker4.gameObject.SetActive(true);
				this.gc.minimapBig.playerMarker4.gameObject.SetActive(true);
			}
			this.gc.startingPoint = null;
			this.gc.exitPoint = null;
			this.gc.minimap.StopAllCoroutines();
			this.gc.minimapBig.StopAllCoroutines();
			this.gc.mainGUI.questNotification.messageOnScreen = false;
			this.gc.mainGUI.questNotification.showedFloorComplete = false;
			this.gc.mainGUI.questNotification.deathAnimationComplete = false;
			this.gc.mainGUI.questNotification.deathSequenceBegan = false;
			this.gc.mainGUI.questNotification.gameIsOver = false;
			this.gc.mainGUI.questNotification.continues = 0;
			this.gc.mainGUI.questNotification.showedLevelStart = false;
			this.gc.mainGUI.questNotification.showingLevelFeeling = false;
			this.gc.mainGUI.questNotification.canStopAnim = false;
			this.gc.mainGUI.questNotification.showingWinMessage = false;
			this.gc.mainGUI.questNotification.showingBigQuestCompleteMessage = false;
			this.gc.mainGUI.questNotification.showedBigQuestCompleteMessage = false;
			this.gc.mainGUI.questNotification.showingSoon = false;
			this.gc.mainGUI.questNotification.AnimationCompleted();
			this.gc.mainGUI.questNotification.StopAllCoroutines();
			this.gc.mainGUI.questNotification.transform.SetParent(GameObject.Find("QuestNotificationInFrontHolder").transform);
			this.gc.mainGUI.questNotification.setContinues = -99;
			this.gc.mainGUI.fader2.GetComponent<Animator>().enabled = false;
			this.gc.mainGUI.fader2.GetComponent<CanvasGroup>().alpha = 0f;
			this.gc.mainGUI.fader2.GetComponent<Image>().color = new Color32(0, 0, 0, byte.MaxValue);
			this.gc.mainGUI.statsScreenScript.RevertValues();
			this.gc.mainGUI.scrollingMenuScript.hasSetupLoadouts = false;
			this.gc.mainGUI.scrollingMenuScript.twitchCountdownOn = false;
			this.gc.mainGUI.scrollingMenuScript.twitchCountdownWasOn = false;
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.gc.mainGUI2.statsScreenScript.RevertValues();
				this.gc.mainGUI2.scrollingMenuScript.hasSetupLoadouts = false;
				this.gc.mainGUI2.scrollingMenuScript.twitchCountdownOn = false;
				this.gc.mainGUI2.scrollingMenuScript.twitchCountdownWasOn = false;
			}
			if (this.gc.fourPlayerMode)
			{
				this.gc.mainGUI3.statsScreenScript.RevertValues();
				this.gc.mainGUI4.statsScreenScript.RevertValues();
				this.gc.mainGUI.scrollingMenuPersonalScript.hasSetupLoadouts = false;
				this.gc.mainGUI2.scrollingMenuPersonalScript.hasSetupLoadouts = false;
				this.gc.mainGUI3.scrollingMenuPersonalScript.hasSetupLoadouts = false;
				this.gc.mainGUI4.scrollingMenuPersonalScript.hasSetupLoadouts = false;
				this.gc.mainGUI.scrollingMenuPersonalScript.twitchCountdownOn = false;
				this.gc.mainGUI2.scrollingMenuPersonalScript.twitchCountdownOn = false;
				this.gc.mainGUI3.scrollingMenuPersonalScript.twitchCountdownOn = false;
				this.gc.mainGUI4.scrollingMenuPersonalScript.twitchCountdownOn = false;
				this.gc.mainGUI.scrollingMenuPersonalScript.twitchCountdownWasOn = false;
				this.gc.mainGUI2.scrollingMenuPersonalScript.twitchCountdownWasOn = false;
				this.gc.mainGUI3.scrollingMenuPersonalScript.twitchCountdownWasOn = false;
				this.gc.mainGUI4.scrollingMenuPersonalScript.twitchCountdownWasOn = false;
			}
			if (this.gc.worldSpaceGUI.startingInfo != null)
			{
				this.gc.worldSpaceGUI.startingInfo.gameObject.SetActive(false);
				this.gc.worldSpaceGUI.startingInfo2.gameObject.SetActive(false);
			}
			this.gc.menuGUI.endedGame = false;
			this.gc.menuGUI.demoOver = false;
			this.gc.menuGUI.firstStartup = false;
			this.gc.menuGUI.startingGame = false;
			this.gc.menuGUI.canResumeSavedGame = false;
			this.gc.menuGUI.canResumeSavedMultGame = false;
			this.gc.menuGUI.onFirstUserSelect = false;
		}
		if (this.gc.cinematic)
		{
			this.gc.mainGUI.HideDialogueBox();
			this.gc.cinematics.ShowInterface();
			this.gc.cinematics.EndCinematic();
		}
		if (this.gc.tutorial.enabled)
		{
			this.gc.tutorial.StopAllCoroutines();
			this.gc.SetVersionText();
			try
			{
				this.gc.mainGUI.HideDialogueBox();
			}
			catch
			{
			}
			if (this.gc.playerAgent.controllerType == "Keyboard")
			{
				this.gc.SetCursorVisible(true);
			}
			this.gc.hideCursor = false;
		}
		if (this.gc.ending.enabled)
		{
			this.gc.ending.StopAllCoroutines();
			try
			{
				this.gc.mainGUI.HideDialogueBox();
			}
			catch
			{
			}
		}
		this.gc.cinematics.cinematicPart = 0;
		this.gc.cinematics.cinematicPlayer = null;
		this.gc.cinematics.currentCinematic = string.Empty;
		this.gc.cinematics.canSkip = false;
		this.gc.ending.enabled = false;
		this.gc.ending.endingState = 0;
		this.gc.tutorial.enabled = false;
		this.gc.ending.badEnding = false;
		if (this.gc.streamingWorld)
		{
			this.gc.streamingWorldController.RevertAllVars();
		}
		this.gc.spawnerMain.StopAllCoroutines();
		this.gc.rnd.loadedRandomness = false;
		this.gc.rnd.loadedRandomnessEarly = false;
		this.gc.rnd.setupRandomness = false;
		this.gc.rnd.randomListTable = new Dictionary<string, RandomList>();
		this.gc.rnd.randomListTableStatic = new Dictionary<string, RandomList>();
		this.gc.rnd.dontAddToStatic = false;
		if (this.gc.menuGUI.titleScreen)
		{
			this.gc.cameraScript.ChangeLayersBack();
			this.gc.cameraScript.ChangeInterfaceSizes();
		}
		this.gc.noCameraSwitch = false;
		this.gc.secondaryTimeScale = -1f;
		this.gc.playerAgent = null;
		this.gc.playerAgent2 = null;
		this.gc.playerAgent3 = null;
		this.gc.playerAgent4 = null;
		this.gc.playerAgentList.Clear();
		NavGraph navGraph = AstarPath.active.graphs[0];
		navGraph.GetNodes(delegate(GraphNode node)
		{
			node.Tag = 0U;
			node.Penalty = 0U;
			node.Walkable = true;
			return true;
		});
		this.gc.StopAllCoroutines();
		GC.Collect();
		Resources.UnloadUnusedAssets();
		Debug.Log("------- LEVEL TRANSITION -------");
		this.gc.loadComplete = false;
		this.gc.loadCompleteEarly = false;
		this.gc.loadCompleteReally = false;
		this.gc.gameEventsStarted = false;
		this.gc.levelEnded = false;
		this.gc.finishedLevel = false;
		this.gc.finishedLevelPlayer = null;
		this.gc.finishedCustomCampaign = false;
		this.gc.timeSinceLoad = 0f;
		this.gc.clientLevelChange = false;
		if (this.gc.debugMode && this.gc.originalLevelFeeling != string.Empty && this.gc.originalLevelFeeling != null)
		{
			this.gc.levelFeeling = this.gc.originalLevelFeeling;
		}
		else
		{
			this.gc.levelFeeling = string.Empty;
		}
		this.gc.waitingForHostToSelect = false;
		this.gc.justFinishedTutorial = false;
		this.gc.tutorialSeeDoctor = false;
		this.gc.clientControlling = false;
		this.gc.hideCursor = false;
		this.gc.levelHasGlassWall = false;
		this.gc.lockdown = false;
		this.gc.policeLockdown = false;
		this.gc.wanderersNeedRepath = false;
		this.gc.justEndedLockdown = false;
		this.gc.stopThreeDSounds = false;
		this.gc.didWaitForRealStart = false;
		if (this.gc.cameraContainer.activeSelf)
		{
			this.gc.cameraScript.ChangeLayers(false);
		}
		if (this.gc.cameraContainerS1.activeSelf)
		{
			this.gc.cameraScriptS1.ChangeLayers(false);
		}
		if (this.gc.cameraContainerS2.activeSelf)
		{
			this.gc.cameraScriptS2.ChangeLayers(false);
		}
		if (this.gc.cameraContainerS3.activeSelf)
		{
			this.gc.cameraScriptS3.ChangeLayers(false);
		}
		if (this.gc.cameraContainerS4.activeSelf)
		{
			this.gc.cameraScriptS4.ChangeLayers(false);
		}
		if (this.gc.menuGUI.titleScreen)
		{
			this.gc.ReturnToMainMenu();
		}
		else
		{
			this.gc.proTip.loadAmount = 1f;
			this.gc.proTip.IncreaseLoadAmount();
			this.gc.CreateMainPlayerAgent();
			base.StartCoroutine(this.gc.WaitForRealStart());
			if (this.gc.multiplayerMode)
			{
				this.gc.networkManagerExtra.StartNewLevel();
				if (this.gc.serverPlayer)
				{
					this.gc.networkManagerExtra.AddPlayersNewLevel();
				}
			}
		}
		this.gc.justCameFromHomeBase = false;
		this.gc.levelTransitioning = false;
		this.gc.levelJustTransitioned = true;
	}

	private IEnumerator DestroyStuffLate()
	{
		yield return null;
		this.gc.levelJustTransitioned = false;
		for (int i = 0; i < this.gc.particleEffectsList.Count; i++)
		{
			try
			{
				Debug.LogError("Destroying Particle 0: " + this.gc.particleEffectsList[i]);
				global::UnityEngine.Object.Destroy(this.gc.particleEffectsList[i].gameObject);
			}
			catch
			{
			}
		}
		this.gc.particleEffectsList.Clear();
		ParticleEffect[] extraParticles = global::UnityEngine.Object.FindObjectsOfType<ParticleEffect>();
		if (extraParticles.Length > 0)
		{
			Debug.LogError("Extra Particles: " + extraParticles.Length);
			for (int j = 0; j < extraParticles.Length; j++)
			{
				if (extraParticles[j].gameObject.activeSelf)
				{
					Debug.LogError("Destroying Particle 1: " + extraParticles[j]);
					try
					{
						extraParticles[j].gameObject.Recycle();
					}
					catch
					{
					}
				}
			}
		}
		extraParticles = global::UnityEngine.Object.FindObjectsOfType<ParticleEffect>();
		if (extraParticles.Length > 0)
		{
			Debug.LogError("Extra Particles 2: " + extraParticles.Length);
			for (int k = 0; k < extraParticles.Length; k++)
			{
				Debug.LogError("Destroying Particle 2: " + extraParticles[k]);
				try
				{
					global::UnityEngine.Object.Destroy(extraParticles[k].gameObject);
				}
				catch
				{
				}
			}
		}
		IEnumerator enumerator = this.gc.particleEffectsNest.transform.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				Transform transform = (Transform)obj;
				Debug.LogError("Destroying Particle 2: " + transform);
				try
				{
					global::UnityEngine.Object.Destroy(transform.gameObject);
				}
				catch
				{
				}
			}
		}
		finally
		{
			IDisposable disposable;
			if ((disposable = enumerator as IDisposable) != null)
			{
				disposable.Dispose();
			}
		}
		yield return null;
		Fire[] extraFires = global::UnityEngine.Object.FindObjectsOfType<Fire>();
		if (extraFires.Length > 0)
		{
			Debug.LogError("Extra Fires 3: " + extraFires.Length);
			for (int l = 0; l < extraFires.Length; l++)
			{
				if (extraFires[l].gameObject.activeSelf)
				{
					Debug.LogError(string.Concat(new object[]
					{
						extraFires[l],
						" - ",
						extraFires[l].UID,
						" - ",
						extraFires[l].objectReal,
						" - ",
						extraFires[l].agent,
						" - ",
						extraFires[l].burningObject,
						" - ",
						extraFires[l].burningObjectAgent,
						" - ",
						extraFires[l].burningObjectItem,
						" - ",
						extraFires[l].burningObjectWall,
						" - ",
						extraFires[l].burningObjectObjectReal,
						" -  - ",
						extraFires[l].sourceObject
					}));
					global::UnityEngine.Object.Destroy(extraFires[l].gameObject);
				}
			}
		}
		yield break;
	}

	private IEnumerator DestroyAgentLate(Agent myAgent)
	{
		yield return null;
		int myCycles = 0;
		while ((this.gc.serverPlayer && !this.gc.loadLevel.startedSetupMore) || (!this.gc.serverPlayer && !this.gc.gameEventsStarted))
		{
			myCycles++;
			yield return null;
		}
		Debug.LogError("CYCLES: " + myCycles);
		if (myAgent != null)
		{
			global::UnityEngine.Object.Destroy(myAgent.gameObject);
		}
		yield break;
	}
}
