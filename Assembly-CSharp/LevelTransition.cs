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
			this.gc.playerAgent.skillBar.skillBarDynamicText.text = "";
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.gc.playerAgent2.skillBar.DynamicTextQueue.Clear();
				this.gc.playerAgent2.skillBar.ColorQueue.Clear();
				this.gc.playerAgent2.skillBar.skillBarDynamicText.text = "";
			}
			if (this.gc.fourPlayerMode)
			{
				this.gc.playerAgent3.skillBar.DynamicTextQueue.Clear();
				this.gc.playerAgent4.skillBar.DynamicTextQueue.Clear();
				this.gc.playerAgent3.skillBar.skillBarDynamicText.text = "";
				this.gc.playerAgent3.skillBar.ColorQueue.Clear();
				this.gc.playerAgent4.skillBar.ColorQueue.Clear();
				this.gc.playerAgent4.skillBar.skillBarDynamicText.text = "";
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
		if (array.Length != 0)
		{
			Debug.LogError("Extra Dangers: " + array.Length.ToString());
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
		if (array2.Length != 0)
		{
			Debug.LogError("Extra Fires: " + array2.Length.ToString());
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
		if (array2.Length != 0)
		{
			Debug.LogError("Extra Fires 2: " + array2.Length.ToString());
			for (int l = 0; l < array2.Length; l++)
			{
				if (array2[l].gameObject.activeSelf)
				{
					string[] array3 = new string[19];
					int num = 0;
					Fire fire2 = array2[l];
					array3[num] = ((fire2 != null) ? fire2.ToString() : null);
					array3[1] = " - ";
					array3[2] = array2[l].UID.ToString();
					array3[3] = " - ";
					int num2 = 4;
					ObjectReal objectReal = array2[l].objectReal;
					array3[num2] = ((objectReal != null) ? objectReal.ToString() : null);
					array3[5] = " - ";
					int num3 = 6;
					Agent agent = array2[l].agent;
					array3[num3] = ((agent != null) ? agent.ToString() : null);
					array3[7] = " - ";
					int num4 = 8;
					GameObject burningObject = array2[l].burningObject;
					array3[num4] = ((burningObject != null) ? burningObject.ToString() : null);
					array3[9] = " - ";
					array3[10] = array2[l].burningObjectAgent.ToString();
					array3[11] = " - ";
					array3[12] = array2[l].burningObjectItem.ToString();
					array3[13] = " - ";
					array3[14] = array2[l].burningObjectWall.ToString();
					array3[15] = " - ";
					array3[16] = array2[l].burningObjectObjectReal.ToString();
					array3[17] = " -  - ";
					int num5 = 18;
					PlayfieldObject sourceObject = array2[l].sourceObject;
					array3[num5] = ((sourceObject != null) ? sourceObject.ToString() : null);
					Debug.LogError(string.Concat(array3));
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
				string text = "Error Removing agentSecurityBeams Particles: ";
				Agent agent2 = this.gc.agentList[m];
				Debug.LogError(text + ((agent2 != null) ? agent2.ToString() : null));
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
				string text2 = "Error Destroying Agent TalkText: ";
				Agent agent3 = this.gc.agentListWithBackups[n];
				Debug.LogError(text2 + ((agent3 != null) ? agent3.ToString() : null));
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
				string text3 = "Error Destroying Agent StateIndicator: ";
				Agent agent4 = this.gc.agentListWithBackups[n];
				Debug.LogError(text3 + ((agent4 != null) ? agent4.ToString() : null));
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
				string text4 = "Error Destroying AgentHealthBar: ";
				Agent agent5 = this.gc.agentListWithBackups[n];
				Debug.LogError(text4 + ((agent5 != null) ? agent5.ToString() : null));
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
				string text5 = "Error Destroying Agent: ";
				Agent agent6 = this.gc.agentListWithBackups[n];
				Debug.LogError(text5 + ((agent6 != null) ? agent6.ToString() : null));
			}
		}
		if (this.gc.multiplayerMode)
		{
			Agent[] array4 = global::UnityEngine.Object.FindObjectsOfType<Agent>();
			for (int num6 = 0; num6 < array4.Length; num6++)
			{
				try
				{
					if (array4[num6].name.Contains("Playerr"))
					{
						this.gc.poolsScene.ResetAgent(array4[num6]);
					}
				}
				catch
				{
					string text6 = "Error Resetting ";
					Agent agent7 = array4[num6];
					Debug.LogError(text6 + ((agent7 != null) ? agent7.ToString() : null));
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
		Agent[] array5 = global::UnityEngine.Object.FindObjectsOfType<Agent>();
		if (array5.Length != 0)
		{
			for (int num7 = 0; num7 < array5.Length; num7++)
			{
				if (array5[num7].gameObject.activeSelf && array5[num7].isPlayer == 0 && array5[num7].playerColor == 0 && !array5[num7].isDummy)
				{
					string text7 = "Removing Extra Agent 1: ";
					Agent agent8 = array5[num7];
					Debug.LogError(text7 + ((agent8 != null) ? agent8.ToString() : null));
					try
					{
						array5[num7].DestroyMe();
					}
					catch
					{
					}
				}
			}
		}
		array5 = global::UnityEngine.Object.FindObjectsOfType<Agent>();
		if (array5.Length != 0)
		{
			for (int num8 = 0; num8 < array5.Length; num8++)
			{
				if (array5[num8].gameObject.activeSelf && array5[num8].isPlayer == 0 && array5[num8].playerColor == 0 && !array5[num8].isDummy)
				{
					string text8 = "Removing Extra Agent 2: ";
					Agent agent9 = array5[num8];
					Debug.LogError(text8 + ((agent9 != null) ? agent9.ToString() : null));
					global::UnityEngine.Object.Destroy(array5[num8].gameObject);
				}
			}
		}
		AgentHealthBar[] array6 = global::UnityEngine.Object.FindObjectsOfType<AgentHealthBar>();
		if (array6.Length != 0)
		{
			Debug.Log("Extra AgentHealthBars: " + array6.Length.ToString());
			for (int num9 = 0; num9 < array6.Length; num9++)
			{
				if (array6[num9].gameObject.activeSelf)
				{
					string text9 = "Removing Extra AgentHealthBar: ";
					Agent agent10 = array6[num9].agent;
					Debug.Log(text9 + ((agent10 != null) ? agent10.ToString() : null));
					try
					{
						array6[num9].DestroyMe();
					}
					catch
					{
					}
				}
			}
		}
		array6 = global::UnityEngine.Object.FindObjectsOfType<AgentHealthBar>();
		if (array6.Length != 0)
		{
			Debug.LogError("Extra AgentHealthBars 2: " + array6.Length.ToString());
			for (int num10 = 0; num10 < array6.Length; num10++)
			{
				if (array6[num10].gameObject.activeSelf)
				{
					string text10 = "Removing Extra AgentHealthBar: ";
					Agent agent11 = array6[num10].agent;
					Debug.LogError(text10 + ((agent11 != null) ? agent11.ToString() : null));
					global::UnityEngine.Object.Destroy(array6[num10].gameObject);
				}
			}
		}
		for (int num11 = 0; num11 < this.gc.objectRealList.Count; num11++)
		{
			try
			{
				if (this.gc.objectRealList[num11].objectName == "SecurityCam")
				{
					this.gc.objectRealList[num11].GetComponent<SecurityCam>().RemoveAllParticles();
				}
			}
			catch
			{
				string text11 = "Error Removing SecurityCam Particles : ";
				ObjectReal objectReal2 = this.gc.objectRealList[num11];
				Debug.LogError(text11 + ((objectReal2 != null) ? objectReal2.ToString() : null));
			}
			try
			{
				if (this.gc.objectRealList[num11].lightTemp != null)
				{
					this.gc.objectRealList[num11].lightTemp.RecycleMe();
				}
			}
			catch
			{
				string text12 = "Error Removing LightTemp on: ";
				ObjectReal objectReal3 = this.gc.objectRealList[num11];
				Debug.LogError(text12 + ((objectReal3 != null) ? objectReal3.ToString() : null));
			}
		}
		for (int num12 = 0; num12 < this.gc.objectRealListWithDestroyed.Count; num12++)
		{
			try
			{
				ObjectReal objectReal4 = this.gc.objectRealListWithDestroyed[num12];
				try
				{
					if (objectReal4.talkText != null)
					{
						objectReal4.talkText.DestroyMe();
					}
				}
				catch
				{
					string text13 = "Error Destroying ObjectReal TalkText: ";
					ObjectReal objectReal5 = objectReal4;
					Debug.LogError(text13 + ((objectReal5 != null) ? objectReal5.ToString() : null));
				}
				try
				{
					if (objectReal4.stateIndicator != null)
					{
						objectReal4.stateIndicator.StateIndicatorOff();
					}
				}
				catch
				{
					string text14 = "Error Destroying ObjectReal StateIndicator: ";
					ObjectReal objectReal6 = objectReal4;
					Debug.LogError(text14 + ((objectReal6 != null) ? objectReal6.ToString() : null));
				}
				try
				{
					if ((!this.gc.objectPools || objectReal4.mustDestroyNotRecycle) && objectReal4 && (!objectReal4.dontRecycleOrDestroy || objectReal4.mustDestroyNotRecycle))
					{
						global::UnityEngine.Object.Destroy(this.gc.objectRealListWithDestroyed[num12].gameObject);
					}
				}
				catch
				{
					string text15 = "Error Destroying ObjectReal: ";
					ObjectReal objectReal7 = objectReal4;
					Debug.LogError(text15 + ((objectReal7 != null) ? objectReal7.ToString() : null));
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
		ObjectReal[] array7 = global::UnityEngine.Object.FindObjectsOfType<ObjectReal>();
		if (array7.Length != 0)
		{
			for (int num13 = 0; num13 < array7.Length; num13++)
			{
				if (!array7[num13].mustDestroyNotRecycle)
				{
					string text16 = "Removing Extra ObjectReal: ";
					ObjectReal objectReal8 = array7[num13];
					Debug.LogError(text16 + ((objectReal8 != null) ? objectReal8.ToString() : null));
					global::UnityEngine.Object.Destroy(array7[num13].gameObject);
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
		int num14 = 0;
		while (num14 < this.gc.wreckageList2.Count)
		{
			if (num14 < 400)
			{
				try
				{
					this.gc.wreckageList2[num14].GetComponent<tk2dSprite>().color = Color.white;
					this.gc.wreckageList2[num14].gameObject.Recycle();
					goto IL_1160;
				}
				catch
				{
					goto IL_1160;
				}
				goto IL_113E;
			}
			goto IL_113E;
			IL_1160:
			num14++;
			continue;
			IL_113E:
			try
			{
				global::UnityEngine.Object.Destroy(this.gc.wreckageList2[num14].gameObject);
			}
			catch
			{
			}
			goto IL_1160;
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
		for (int num15 = 0; num15 < this.gc.floorDecalsList.Count; num15++)
		{
			try
			{
				global::UnityEngine.Object.Destroy(this.gc.floorDecalsList[num15]);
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
		for (int num16 = 0; num16 < this.gc.objectInfoList.Count; num16++)
		{
			try
			{
				this.gc.objectInfoList[num16].Recycle<ObjectInfo>();
			}
			catch
			{
				Debug.LogError("CATCHED");
			}
		}
		for (int num17 = 0; num17 < this.gc.objectInfoListAll.Count; num17++)
		{
			try
			{
				ObjectInfo objectInfo = this.gc.objectInfoListAll[num17];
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
		for (int num18 = 0; num18 < this.gc.lightRealsList.Count; num18++)
		{
			try
			{
				if (this.gc.lightRealsList[num18].name != "LightRealAgent" && this.gc.lightRealsList[num18].name != "RogueLight")
				{
					global::UnityEngine.Object.Destroy(this.gc.lightRealsList[num18].gameObject);
				}
				else if (this.gc.lightRealsList[num18].name == "RogueLight")
				{
					this.gc.lightRealsList[num18].gameObject.SetActive(false);
				}
			}
			catch
			{
			}
		}
		this.gc.lightRealsList.Clear();
		for (int num19 = 0; num19 < this.gc.lightRealsAmbientList.Count; num19++)
		{
			try
			{
				global::UnityEngine.Object.Destroy(this.gc.lightRealsAmbientList[num19].gameObject);
			}
			catch
			{
			}
		}
		this.gc.lightRealsAmbientList.Clear();
		for (int num20 = 0; num20 < this.gc.soundHelperList.Count; num20++)
		{
			try
			{
				this.gc.soundHelperList[num20].go.Recycle();
			}
			catch
			{
			}
		}
		for (int num21 = 0; num21 < this.gc.statusTextList.Count; num21++)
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
		for (int num22 = 0; num22 < this.gc.questMarkerList.Count; num22++)
		{
			try
			{
				global::UnityEngine.Object.Destroy(this.gc.questMarkerList[num22].gameObject);
			}
			catch
			{
			}
		}
		this.gc.questMarkerList.Clear();
		for (int num23 = 0; num23 < this.gc.questMarkerSmallList.Count; num23++)
		{
			try
			{
				global::UnityEngine.Object.Destroy(this.gc.questMarkerSmallList[num23].gameObject);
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
		for (int num24 = 0; num24 < this.gc.loadLevel.levelChunks.Count; num24++)
		{
			try
			{
				global::UnityEngine.Object.Destroy(this.gc.loadLevel.levelChunks[num24].gameObject);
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
		foreach (object obj in this.gc.particleEffectsNest.transform)
		{
			Transform transform = (Transform)obj;
			try
			{
				global::UnityEngine.Object.Destroy(transform.gameObject);
			}
			catch
			{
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
		for (int num25 = 0; num25 < this.gc.playerAgentList.Count; num25++)
		{
			try
			{
				if (this.gc.playerAgentList[num25].playerIndicator != null)
				{
					global::UnityEngine.Object.Destroy(this.gc.playerAgentList[num25].playerIndicator.gameObject);
				}
			}
			catch
			{
				string text17 = "Error Destroying PlayerIndicator for: ";
				Agent agent12 = this.gc.playerAgentList[num25];
				Debug.LogError(text17 + ((agent12 != null) ? agent12.ToString() : null));
			}
			try
			{
				if (this.gc.playerAgentList[num25].operatingBar != null)
				{
					global::UnityEngine.Object.Destroy(this.gc.playerAgentList[num25].operatingBar.gameObject);
				}
			}
			catch
			{
				string text18 = "Error Destroying OperatingBar for: ";
				Agent agent13 = this.gc.playerAgentList[num25];
				Debug.LogError(text18 + ((agent13 != null) ? agent13.ToString() : null));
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
		this.gc.quests.oneQuest = "";
		this.gc.quests.bigQuestObjectList.Clear();
		this.gc.quests.determinedIfCanHaveBigQuests = false;
		this.gc.quests.canHaveBigQuestsAllPlayers = false;
		try
		{
			for (int num26 = 0; num26 < this.gc.mainGUI.questSheetScript.questSlot.Length; num26++)
			{
				this.gc.mainGUI.questSheetScript.questSlot[num26].myQuest = null;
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
		for (int num27 = 0; num27 < this.gc.loadLevel.levelSizeAxis; num27++)
		{
			for (int num28 = 0; num28 < this.gc.loadLevel.levelSizeAxis; num28++)
			{
				this.gc.loadLevel.mapChunkArray[num27, num28] = new MapChunk();
			}
		}
		this.gc.loadLevel.staticChunk = null;
		this.gc.loadLevel.levelNorth = 5;
		this.gc.loadLevel.levelSouth = 5;
		this.gc.loadLevel.levelEast = 5;
		this.gc.loadLevel.levelWest = 5;
		this.gc.loadLevel.totalAISpeedOffset = 0f;
		this.gc.loadLevel.curAIOffsetGroup = 0;
		for (int num29 = 0; num29 < 6; num29++)
		{
			try
			{
				this.gc.loadLevel.AIOffsetGroups[num29].Clear();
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
		this.gc.loadLevel.switchLevelMessage = "";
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
		for (int num30 = 0; num30 < this.gc.loadLevel.levelSizeAxis * 16; num30++)
		{
			for (int num31 = 0; num31 < this.gc.loadLevel.levelSizeAxis * 16; num31++)
			{
				this.gc.tileInfo.tileArray[num30, num31] = new TileData();
				this.gc.tileInfo.tilemapWalls.SetTile(num30, num31, 0, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(num30, num31, 0, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(num30, num31, 1, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(num30, num31, 2, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(num30, num31, 3, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(num30, num31, 4, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(num30, num31, 5, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(num30, num31, 6, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(num30, num31, 7, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(num30, num31, 8, -1);
				this.gc.tileInfo.tilemapWallTops.SetTile(num30, num31, 9, -1);
				this.gc.tileInfo.tilemapFloors.SetTile(num30, num31, 0, -1);
				this.gc.tileInfo.tilemapFloors2.SetTile(num30, num31, 0, -1);
				this.gc.tileInfo.tilemapFloors3.SetTile(num30, num31, 0, -1);
				this.gc.tileInfo.tilemapFloors4.SetTile(num30, num31, 0, -1);
				this.gc.tileInfo.tilemapLiquid.SetTile(num30, num31, 0, -1);
				this.gc.tileInfo.tilemapShadows.SetTile(num30, num31, 0, -1);
				this.gc.tileInfo.tilemapOutsideE.SetTile(num30, num31, 0, -1);
				this.gc.tileInfo.tilemapOutsideW.SetTile(num30, num31, 0, -1);
				this.gc.tileInfo.tilemapOverlays.SetTile(num30, num31, 0, -1);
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
		this.gc.clock.clockText.text = "";
		this.gc.clock.timeLeft = 0f;
		this.gc.clock.prevMinutes = "";
		this.gc.clock.prevSeconds = "";
		this.gc.clock.flashing = false;
		this.gc.clock.reachedZero = false;
		this.gc.clock.countingDown = false;
		this.gc.clock.startFindServerAgent = false;
		this.gc.clock.clockFlashing = false;
		this.gc.clock.gameObject.SetActive(true);
		this.gc.clock.StopAllCoroutines();
		this.gc.timer.timeTakenLevel = 0f;
		this.gc.timer.timeTakenLevelSeconds = 0f;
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
		for (int num32 = 0; num32 < this.gc.quests.questCoroutineList.Count; num32++)
		{
			try
			{
				base.StopCoroutine(this.gc.quests.questCoroutineList[num32]);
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
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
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
			}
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
		this.gc.cinematics.currentCinematic = "";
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
		AstarPath.active.graphs[0].GetNodes(delegate(GraphNode node)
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
		if (this.gc.debugMode && this.gc.originalLevelFeeling != "" && this.gc.originalLevelFeeling != null)
		{
			this.gc.levelFeeling = this.gc.originalLevelFeeling;
		}
		else
		{
			this.gc.levelFeeling = "";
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
				this.gc.networkManagerB.StartNewLevel();
				if (this.gc.serverPlayer)
				{
					this.gc.networkManagerB.AddPlayersNewLevel();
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
				string text = "Destroying Particle 0: ";
				ParticleEffect particleEffect = this.gc.particleEffectsList[i];
				Debug.LogError(text + ((particleEffect != null) ? particleEffect.ToString() : null));
				global::UnityEngine.Object.Destroy(this.gc.particleEffectsList[i].gameObject);
			}
			catch
			{
			}
		}
		this.gc.particleEffectsList.Clear();
		ParticleEffect[] array = global::UnityEngine.Object.FindObjectsOfType<ParticleEffect>();
		if (array.Length != 0)
		{
			Debug.LogError("Extra Particles: " + array.Length.ToString());
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j].gameObject.activeSelf)
				{
					string text2 = "Destroying Particle 1: ";
					ParticleEffect particleEffect2 = array[j];
					Debug.LogError(text2 + ((particleEffect2 != null) ? particleEffect2.ToString() : null));
					try
					{
						array[j].gameObject.Recycle();
					}
					catch
					{
					}
				}
			}
		}
		array = global::UnityEngine.Object.FindObjectsOfType<ParticleEffect>();
		if (array.Length != 0)
		{
			Debug.LogError("Extra Particles 2: " + array.Length.ToString());
			for (int k = 0; k < array.Length; k++)
			{
				string text3 = "Destroying Particle 2: ";
				ParticleEffect particleEffect3 = array[k];
				Debug.LogError(text3 + ((particleEffect3 != null) ? particleEffect3.ToString() : null));
				try
				{
					global::UnityEngine.Object.Destroy(array[k].gameObject);
				}
				catch
				{
				}
			}
		}
		foreach (object obj in this.gc.particleEffectsNest.transform)
		{
			Transform transform = (Transform)obj;
			string text4 = "Destroying Particle 2: ";
			Transform transform2 = transform;
			Debug.LogError(text4 + ((transform2 != null) ? transform2.ToString() : null));
			try
			{
				global::UnityEngine.Object.Destroy(transform.gameObject);
			}
			catch
			{
			}
		}
		yield return null;
		Fire[] array2 = global::UnityEngine.Object.FindObjectsOfType<Fire>();
		if (array2.Length != 0)
		{
			Debug.LogError("Extra Fires 3: " + array2.Length.ToString());
			for (int l = 0; l < array2.Length; l++)
			{
				if (array2[l].gameObject.activeSelf)
				{
					string[] array3 = new string[19];
					int num = 0;
					Fire fire = array2[l];
					array3[num] = ((fire != null) ? fire.ToString() : null);
					array3[1] = " - ";
					array3[2] = array2[l].UID.ToString();
					array3[3] = " - ";
					int num2 = 4;
					ObjectReal objectReal = array2[l].objectReal;
					array3[num2] = ((objectReal != null) ? objectReal.ToString() : null);
					array3[5] = " - ";
					int num3 = 6;
					Agent agent = array2[l].agent;
					array3[num3] = ((agent != null) ? agent.ToString() : null);
					array3[7] = " - ";
					int num4 = 8;
					GameObject burningObject = array2[l].burningObject;
					array3[num4] = ((burningObject != null) ? burningObject.ToString() : null);
					array3[9] = " - ";
					array3[10] = array2[l].burningObjectAgent.ToString();
					array3[11] = " - ";
					array3[12] = array2[l].burningObjectItem.ToString();
					array3[13] = " - ";
					array3[14] = array2[l].burningObjectWall.ToString();
					array3[15] = " - ";
					array3[16] = array2[l].burningObjectObjectReal.ToString();
					array3[17] = " -  - ";
					int num5 = 18;
					PlayfieldObject sourceObject = array2[l].sourceObject;
					array3[num5] = ((sourceObject != null) ? sourceObject.ToString() : null);
					Debug.LogError(string.Concat(array3));
					global::UnityEngine.Object.Destroy(array2[l].gameObject);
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
			int num = myCycles;
			myCycles = num + 1;
			yield return null;
		}
		Debug.LogError("CYCLES: " + myCycles.ToString());
		if (myAgent != null)
		{
			global::UnityEngine.Object.Destroy(myAgent.gameObject);
		}
		yield break;
	}
}
