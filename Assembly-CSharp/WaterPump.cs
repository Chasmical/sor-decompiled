using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterPump : ObjectReal
{
	public Water lake;

	public List<Water> lakeList = new List<Water>();

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.destroyIfBetweenWalls = true;
		this.pickUppable = true;
		base.damageThreshold = 30;
		this.customShadow = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.lake = null;
		this.lakeList.Clear();
		base.GetComponent<Animator>().enabled = false;
		this.objectSprite.transform.Find("RealSprite").transform.localPosition = Vector3.zero;
		this.objectSprite.transform.Find("RealSprite").transform.localScale = Vector3.one;
		base.StopAllCoroutines();
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
	}

	protected override void Start()
	{
		base.Start();
		base.StartCoroutine(base.RemoveIfNextToObject());
		if (this.gc.levelTheme == 2 && this.gc.serverPlayer)
		{
			base.StartCoroutine(this.RemoveIfNearPoisonLake());
		}
		bool flag = false;
		if (this.startingChunkReal != null && this.startingChunkReal.userCreated)
		{
			flag = true;
		}
		if (this.gc.levelTheme == 4 || this.gc.levelTheme == 5 || flag)
		{
			base.StartCoroutine(this.FindPools());
		}
	}

	private IEnumerator RemoveIfNearPoisonLake()
	{
		if (this.gc.streamingWorld)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else
		{
			while (!this.gc.loadComplete)
			{
				yield return null;
			}
		}
		bool removing = false;
		if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y + 0.64f)).waterReal != null && !removing && this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y + 0.64f)).waterReal.effectContents.Count > 0)
		{
			base.RemoveMe();
			removing = true;
		}
		if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y)).waterReal != null && !removing && this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y)).waterReal.effectContents.Count > 0)
		{
			base.RemoveMe();
			removing = true;
		}
		if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y - 0.64f)).waterReal != null && !removing && this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y - 0.64f)).waterReal.effectContents.Count > 0)
		{
			base.RemoveMe();
			removing = true;
		}
		if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f)).waterReal != null && !removing && this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f)).waterReal.effectContents.Count > 0)
		{
			base.RemoveMe();
			removing = true;
		}
		if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y)).waterReal != null && !removing && this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y)).waterReal.effectContents.Count > 0)
		{
			base.RemoveMe();
			removing = true;
		}
		if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f)).waterReal != null && !removing && this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f)).waterReal.effectContents.Count > 0)
		{
			base.RemoveMe();
			removing = true;
		}
		if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y + 0.64f)).waterReal != null && !removing && this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y + 0.64f)).waterReal.effectContents.Count > 0)
		{
			base.RemoveMe();
			removing = true;
		}
		if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y)).waterReal != null && !removing && this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y)).waterReal.effectContents.Count > 0)
		{
			base.RemoveMe();
			removing = true;
		}
		if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y - 0.64f)).waterReal != null && !removing && this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y - 0.64f)).waterReal.effectContents.Count > 0)
		{
			base.RemoveMe();
			removing = true;
		}
		yield break;
	}

	private IEnumerator FindPools()
	{
		if (this.gc.streamingWorld)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else
		{
			while (!this.gc.loadComplete)
			{
				yield return null;
			}
		}
		for (int i = 0; i < this.gc.watersList.Count; i++)
		{
			if (this.gc.watersList[i].startingChunk == base.startingChunk || this.gc.wasLevelEditingChunk)
			{
				this.lakeList.Add(this.gc.watersList[i]);
				this.gc.watersList[i].waterPump = this;
			}
		}
		yield break;
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		if (!base.isBroken())
		{
			bool flag = false;
			for (int i = 0; i < this.interactingAgent.inventory.InvItemList.Count; i++)
			{
				if (this.playerHasUsableItem(this.interactingAgent.inventory.InvItemList[i]))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				base.ShowObjectButtons();
			}
			else
			{
				this.interactingAgent.SayDialogue("CantUseAirConditioner");
				base.StopInteraction();
			}
		}
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		this.buttons.Add("InsertItem");
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (buttonText == "InsertItem")
			{
				base.ShowUseOn("InsertItem");
				return;
			}
		}
		base.StopInteraction();
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions)
		{
			InvItem invItem = new InvItem();
			invItem.invItemName = myAction;
			if (extraString != string.Empty && extraString != null)
			{
				invItem.contents.Add(extraString);
			}
			invItem.SetupDetails(true);
			if (this.lake != null)
			{
				this.lake.SpreadPoisonStart(invItem, false, causerAgent);
			}
			else if (this.lakeList.Count > 0)
			{
				for (int i = 0; i < this.lakeList.Count; i++)
				{
					this.lakeList[i].SpreadPoisonStart(invItem, false, causerAgent);
				}
			}
			this.SpreadPoisonStart(invItem, false);
		}
		this.noMoreObjectActions = false;
	}

	public override bool UseItemOnObject(InvItem item, int slotNum, string combineType, string useOnType)
	{
		if (item.invItemName == "Syringe" || item.invItemName == "Cocktail" || (item.itemType == "Consumable" && item.Categories.Contains("Drugs")))
		{
			if (combineType == "Combine")
			{
				base.StartCoroutine(base.Operating(this.interactingAgent, item, 2f, true, "PollutingWater"));
			}
			return true;
		}
		return false;
	}

	public override bool playerHasUsableItem(InvItem myItem)
	{
		return myItem.invItemName == "Syringe" || myItem.invItemName == "Cocktail" || (myItem.itemType == "Consumable" && myItem.Categories.Contains("Drugs"));
	}

	public override void FinishedOperating()
	{
		this.operatingAgent.inventory.SubtractFromItemCount(this.operatingItem, 1);
		if (this.operatingItem.invItemName == "ResurrectionShampoo" && this.operatingAgent.localPlayer)
		{
			this.gc.unlocks.DoUnlockEarly("PutResurrectionInWater", "Extra");
		}
		if (this.gc.serverPlayer)
		{
			if (this.lake != null)
			{
				this.lake.SpreadPoisonStart(this.operatingItem, false, this.operatingAgent);
			}
			else if (this.lakeList.Count > 0)
			{
				for (int i = 0; i < this.lakeList.Count; i++)
				{
					this.lakeList[i].SpreadPoisonStart(this.operatingItem, false, this.operatingAgent);
				}
				Danger danger = this.gc.spawnerMain.SpawnDanger(this.lakeList[0], "Water", "ChunkSize");
				danger.tr.position = this.startingChunkReal.transform.position;
				danger.curPosition = danger.tr.position;
			}
		}
		else if (this.operatingItem.invItemName.Contains("Syringe") || this.operatingItem.invItemName == "Cocktail")
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, this.operatingItem.invItemName, this.operatingItem.contents[0]);
		}
		else if (this.operatingItem.itemType == "Consumable" && this.operatingItem.Categories.Contains("Drugs"))
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, this.operatingItem.invItemName);
		}
		this.SpreadPoisonStart(this.operatingItem, false);
		this.gc.audioHandler.Play(this, "PolluteWater");
		base.StopInteraction();
	}

	public void SpreadPoisonStart(InvItem item, bool doClean)
	{
		if (item != null)
		{
			base.PlayAnim("MachineOperate", this.interactingAgent);
		}
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}
}
