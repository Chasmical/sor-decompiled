using System;
using UnityEngine;
using UnityEngine.Networking;

public class WaterPump : ObjectReal
{
	public Water lake;

	protected override void Awake()
	{
		base.Awake();
		this.shiftTowardWalls = true;
		this.destroyIfBetweenWalls = true;
		this.pickUppable = true;
		base.NetworkdamageThreshold = 30;
		this.customShadow = true;
	}

	protected override void Start()
	{
		base.Start();
		base.StartCoroutine(base.RemoveIfNextToObject());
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

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent);
		if (!this.noMoreObjectActions)
		{
			InvItem invItem = new InvItem();
			invItem.invItemName = myAction;
			if (extraString != string.Empty && extraString != null)
			{
				invItem.contents.Add(extraString);
			}
			invItem.SetupDetails(true);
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
		this.SpreadPoisonStart(this.operatingItem, false);
		this.gc.OwnCheck(this.operatingAgent, this.go, "Normal", 0);
		base.StopInteraction();
	}

	public void SpreadPoisonStart(InvItem item, bool doClean)
	{
		if (this.gc.serverPlayer)
		{
			string text = string.Empty;
			if (doClean)
			{
				TileData tileData = this.gc.tileInfo.GetTileData(this.tr.position);
				this.SpreadPoison(tileData.posX, tileData.posY, true, "Clean");
				this.gc.tileInfo.tilemapFloors4.Build();
				this.gc.playerAgent.objectMult.ChangeLakeColor(this.lake, "Clean");
				for (int i = 0; i < this.lake.waterTiles.Count; i++)
				{
					this.gc.tileInfo.changedLakeColorTiles.Remove(this.lake.waterTiles[i]);
				}
			}
			else if (item == null)
			{
				TileData tileData2 = this.gc.tileInfo.GetTileData(this.tr.position);
				this.SpreadPoison(tileData2.posX, tileData2.posY, true, text);
			}
			else
			{
				if (item.invItemName.Contains("Syringe") || item.invItemName == "Cocktail")
				{
					text = item.contents[0];
					this.lake.EffectCountdown(item.contents[0], "Syringe");
				}
				else if (item.itemType == "Consumable" && item.Categories.Contains("Drugs"))
				{
					text = item.statusEffect;
					this.lake.EffectCountdown(item.statusEffect, "Effect");
				}
				TileData tileData3 = this.gc.tileInfo.GetTileData(this.tr.position);
				this.SpreadPoison(tileData3.posX, tileData3.posY, true, text);
				this.gc.tileInfo.tilemapFloors4.Build();
				for (int j = 0; j < this.lake.waterTiles.Count; j++)
				{
					this.gc.tileInfo.tileArray[(int)this.lake.waterTiles[j].x, (int)this.lake.waterTiles[j].y].poisonWaterType.Clear();
				}
				for (int k = 0; k < this.lake.waterTiles.Count; k++)
				{
					this.gc.tileInfo.changedLakeColorTiles.Add(this.lake.waterTiles[k]);
				}
				this.gc.playerAgent.objectMult.ChangeLakeColor(this.lake, text);
			}
		}
		else
		{
			string empty = string.Empty;
			Debug.Log("SPREADPOISON");
			if (item == null)
			{
				TileData tileData4 = this.gc.tileInfo.GetTileData(this.tr.position);
				this.SpreadPoison(tileData4.posX, tileData4.posY, true, empty);
			}
			else if (item.invItemName.Contains("Syringe") || item.invItemName == "Cocktail")
			{
				this.interactingAgent.objectMult.ObjectAction(this.objectNetID, item.invItemName, item.contents[0]);
			}
			else if (item.itemType == "Consumable" && item.Categories.Contains("Drugs"))
			{
				this.interactingAgent.objectMult.ObjectAction(this.objectNetID, item.invItemName);
			}
			this.gc.tileInfo.tilemapFloors4.Build();
		}
		if (item != null)
		{
			base.PlayAnim("MachineOperate", this.interactingAgent);
		}
	}

	public void SpreadPoison(int posX, int posY, bool firstSpread, string effectType)
	{
		bool flag = false;
		int tile = this.gc.tileInfo.tilemapFloors4.GetTile(posX, posY, 0);
		if (effectType == "Clean")
		{
			if (tile >= 776 && tile <= 799 && !this.gc.tileInfo.tileArray[posX, posY].poisonWaterType.Contains(effectType))
			{
				this.gc.tileInfo.tilemapFloors4.SetTile(posX, posY, 0, this.gc.tileInfo.tilemapFloors4.GetTile(posX, posY, 0) - 88);
				flag = true;
			}
			else if (firstSpread)
			{
				flag = true;
			}
		}
		else if (effectType == string.Empty)
		{
			if (tile >= 688 && tile <= 711 && !this.gc.tileInfo.tileArray[posX, posY].poisonWaterFake)
			{
				this.gc.tileInfo.tileArray[posX, posY].poisonWaterFake = true;
				this.gc.tileInfo.tileArray[posX, posY].waterReal = this.lake;
				flag = true;
			}
			else if (firstSpread)
			{
				flag = true;
			}
		}
		else if (tile >= 688 && tile <= 711 && !this.gc.tileInfo.tileArray[posX, posY].poisonWaterType.Contains(effectType))
		{
			this.gc.tileInfo.tileArray[posX, posY].poisonWaterType.Add(effectType);
			this.gc.tileInfo.tilemapFloors4.SetTile(posX, posY, 0, this.gc.tileInfo.tilemapFloors4.GetTile(posX, posY, 0) + 88);
			flag = true;
		}
		else if (firstSpread)
		{
			flag = true;
		}
		if (flag)
		{
			Vector2 vector = new Vector2((float)posX, (float)posY);
			if (!this.lake.waterTiles.Contains(vector))
			{
				this.lake.waterTiles.Add(vector);
			}
			this.SpreadPoison(posX, posY + 1, false, effectType);
			this.SpreadPoison(posX + 1, posY + 1, false, effectType);
			this.SpreadPoison(posX + 1, posY, false, effectType);
			this.SpreadPoison(posX + 1, posY - 1, false, effectType);
			this.SpreadPoison(posX, posY - 1, false, effectType);
			this.SpreadPoison(posX - 1, posY - 1, false, effectType);
			this.SpreadPoison(posX - 1, posY, false, effectType);
			this.SpreadPoison(posX - 1, posY + 1, false, effectType);
		}
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	private void UNetVersion()
	{
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		bool flag2;
		return flag2 || flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
	}
}
