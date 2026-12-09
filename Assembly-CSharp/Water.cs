using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class Water : PlayfieldObject
{
	public TileInfo tileInfo;

	public PlayfieldObject playfieldObject;

	public int agentsInHole;

	public BoxCollider2D noWalkZone;

	public bool holeJustOpened;

	public int lakeNTile;

	public int lakeSTile;

	public int lakeETile;

	public int lakeWTile;

	public List<string> effectContents = new List<string>();

	public List<string> syringeContents = new List<string>();

	public WaterPump waterPump;

	public List<Vector2> waterTiles = new List<Vector2>();

	public Chunk factory;

	public bool poisonedWholeLevel;

	protected override void Awake()
	{
		base.Awake();
		this.gc.watersList.Add(this);
	}

	private void Start()
	{
		this.originalLocation = this.tr.position;
		this.curPosition = this.tr.position;
		this.tileInfo = this.gc.scriptObject.GetComponent<TileInfo>();
		base.NetworkobjectName = "Water";
	}

	public void EffectCountdown(string effectName, string effectType)
	{
		base.StartCoroutine(this.EffectCountdown2(effectName, effectType));
	}

	private IEnumerator EffectCountdown2(string effectName, string effectType)
	{
		if (effectType == "Effect")
		{
			if (this.effectContents.Contains(effectName))
			{
				this.effectContents.Remove(effectName);
			}
			this.effectContents.Add(effectName);
		}
		else if (effectType == "PermEffect")
		{
			if (this.effectContents.Contains(effectName))
			{
				this.effectContents.Remove(effectName);
			}
			this.effectContents.Add(effectName);
		}
		else if (effectType == "Syringe")
		{
			if (this.syringeContents.Contains(effectName))
			{
				this.syringeContents.Remove(effectName);
			}
			this.syringeContents.Add(effectName);
		}
		if (effectType != "PermEffect")
		{
			yield return new WaitForSeconds(60f);
			if (effectType == "Effect")
			{
				this.effectContents.Remove(effectName);
			}
			else if (effectType == "Syringe")
			{
				this.syringeContents.Remove(effectName);
			}
			if ((this.syringeContents.Count == 0 && this.effectContents.Count == 0) || (this.syringeContents.Count + this.effectContents.Count == 1 && this.gc.watersList[0].poisonedWholeLevel))
			{
				this.SpreadPoisonStart(null, true);
			}
			if (this.danger != null)
			{
				this.danger.DestroyLate();
			}
		}
		yield break;
	}

	public void SpreadPoisonWait(string statusEffect)
	{
		base.StartCoroutine(this.SpreadPoisonWait2(statusEffect));
	}

	private IEnumerator SpreadPoisonWait2(string statusEffect)
	{
		while (!this.gc.loadCompleteEarly)
		{
			yield return null;
		}
		this.SpreadPoisonStart(statusEffect);
		yield break;
	}

	public void SpreadPoisonStart(string statusEffect)
	{
		InvItem invItem = new InvItem();
		invItem.itemType = "Consumable";
		invItem.invItemName = "Temp";
		invItem.Categories.Add("Temp");
		invItem.statusEffect = statusEffect;
		this.SpreadPoisonStart(null, false);
		this.SpreadPoisonStart(invItem, false);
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
				this.gc.playerAgent.objectMult.ChangeLakeColor(this, "Clean");
				for (int i = 0; i < this.waterTiles.Count; i++)
				{
					for (int j = 0; j < this.gc.tileInfo.changedLakeColorTiles.Count; j++)
					{
						if (this.waterTiles[i] == this.gc.tileInfo.changedLakeColorTiles[j])
						{
							this.gc.tileInfo.changedLakeColor.RemoveAt(j);
						}
					}
					this.gc.tileInfo.changedLakeColorTiles.Remove(this.waterTiles[i]);
					this.gc.tileInfo.tileArray[(int)this.waterTiles[i].x, (int)this.waterTiles[i].y].poisonWaterType.Clear();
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
					this.EffectCountdown(item.contents[0], "Syringe");
				}
				else if (item.itemType == "Consumable" && item.Categories.Contains("Drugs"))
				{
					text = item.statusEffect;
					this.EffectCountdown(item.statusEffect, "Effect");
				}
				else if (item.itemType == "Consumable" && item.Categories.Contains("Temp"))
				{
					text = item.statusEffect;
					this.EffectCountdown(item.statusEffect, "PermEffect");
				}
				TileData tileData3 = this.gc.tileInfo.GetTileData(this.tr.position);
				this.SpreadPoison(tileData3.posX, tileData3.posY, true, text);
				this.gc.tileInfo.tilemapFloors4.Build();
				for (int k = 0; k < this.waterTiles.Count; k++)
				{
					this.gc.tileInfo.tileArray[(int)this.waterTiles[k].x, (int)this.waterTiles[k].y].poisonWaterType.Clear();
				}
				for (int l = 0; l < this.waterTiles.Count; l++)
				{
					int tile = this.gc.tileInfo.tilemapFloors4.GetTile((int)this.waterTiles[l].x, (int)this.waterTiles[l].y, 0);
					byte b = 0;
					if ((tile >= 688 && tile <= 711) || (tile >= 1024 && tile <= 1043))
					{
						b = 0;
					}
					else if ((tile >= 776 && tile <= 799) || (tile >= 1284 && tile <= 1303))
					{
						b = 1;
					}
					else if (tile >= 800 && tile <= 823)
					{
						b = 2;
					}
					bool flag = false;
					for (int m = 0; m < this.gc.tileInfo.changedLakeColorTiles.Count; m++)
					{
						if (this.gc.tileInfo.changedLakeColorTiles[m].x == this.waterTiles[l].x && this.gc.tileInfo.changedLakeColorTiles[m].y == this.waterTiles[l].y)
						{
							this.gc.tileInfo.changedLakeColor[m] = b;
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						this.gc.tileInfo.changedLakeColorTiles.Add(new Vector2(this.waterTiles[l].x, this.waterTiles[l].y));
						this.gc.tileInfo.changedLakeColor.Add(b);
					}
				}
				this.gc.playerAgent.objectMult.ChangeLakeColor(this, text);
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
	}

	public void SpreadPoison(int posX, int posY, bool firstSpread, string effectType)
	{
		bool flag = false;
		try
		{
			int tile = this.gc.tileInfo.tilemapFloors4.GetTile(posX, posY, 0);
			if (effectType == "Clean")
			{
				if (((tile >= 776 && tile <= 799) || (tile >= 1284 && tile <= 1303)) && !this.gc.tileInfo.tileArray[posX, posY].poisonWaterType.Contains(effectType))
				{
					this.gc.tileInfo.tileArray[posX, posY].poisonWaterType.Add(effectType);
					if (tile >= 1284 && tile <= 1303)
					{
						this.gc.tileInfo.tilemapFloors4.SetTile(posX, posY, 0, this.gc.tileInfo.tilemapFloors4.GetTile(posX, posY, 0) - 260);
					}
					else if (!this.gc.watersList[0].poisonedWholeLevel)
					{
						this.gc.tileInfo.tilemapFloors4.SetTile(posX, posY, 0, this.gc.tileInfo.tilemapFloors4.GetTile(posX, posY, 0) - 88);
					}
					else
					{
						this.gc.tileInfo.tilemapFloors4.SetTile(posX, posY, 0, this.gc.tileInfo.tilemapFloors4.GetTile(posX, posY, 0) + 24);
					}
					flag = true;
				}
				else if (tile >= 800 && tile <= 823 && !this.gc.tileInfo.tileArray[posX, posY].poisonWaterType.Contains(effectType))
				{
					this.gc.tileInfo.tileArray[posX, posY].poisonWaterType.Add(effectType);
					this.gc.tileInfo.tilemapFloors4.SetTile(posX, posY, 0, this.gc.tileInfo.tilemapFloors4.GetTile(posX, posY, 0) - 24);
					flag = true;
				}
				else if (firstSpread)
				{
					flag = true;
				}
			}
			else if (effectType == string.Empty)
			{
				if (((tile >= 688 && tile <= 711) || (tile >= 1024 && tile <= 1043)) && !this.gc.tileInfo.tileArray[posX, posY].poisonWaterFake)
				{
					this.gc.tileInfo.tileArray[posX, posY].poisonWaterFake = true;
					this.gc.tileInfo.tileArray[posX, posY].waterReal = this;
					this.gc.tileInfo.tileArray[posX, posY].waterRealID = this.UID;
					flag = true;
				}
				else if (firstSpread)
				{
					flag = true;
				}
			}
			else if (((tile >= 688 && tile <= 711) || (tile >= 1024 && tile <= 1043)) && !this.gc.tileInfo.tileArray[posX, posY].poisonWaterType.Contains(effectType))
			{
				this.gc.tileInfo.tileArray[posX, posY].poisonWaterType.Add(effectType);
				if (tile >= 1024 && tile <= 1043)
				{
					this.gc.tileInfo.tilemapFloors4.SetTile(posX, posY, 0, this.gc.tileInfo.tilemapFloors4.GetTile(posX, posY, 0) + 260);
				}
				else
				{
					this.gc.tileInfo.tilemapFloors4.SetTile(posX, posY, 0, this.gc.tileInfo.tilemapFloors4.GetTile(posX, posY, 0) + 88);
				}
				this.gc.tileInfo.tileArray[posX, posY].waterReal = this;
				this.gc.tileInfo.tileArray[posX, posY].waterRealID = this.UID;
				flag = true;
			}
			else if (tile >= 800 && tile <= 823 && !this.gc.tileInfo.tileArray[posX, posY].poisonWaterType.Contains(effectType))
			{
				this.gc.tileInfo.tileArray[posX, posY].poisonWaterType.Add(effectType);
				this.gc.tileInfo.tilemapFloors4.SetTile(posX, posY, 0, this.gc.tileInfo.tilemapFloors4.GetTile(posX, posY, 0) - 24);
				this.gc.tileInfo.tileArray[posX, posY].waterReal = this;
				this.gc.tileInfo.tileArray[posX, posY].waterRealID = this.UID;
				flag = true;
			}
			else if (firstSpread)
			{
				flag = true;
			}
			if (flag)
			{
				Vector2 vector = new Vector2((float)posX, (float)posY);
				if (!this.waterTiles.Contains(vector))
				{
					this.waterTiles.Add(vector);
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
		catch
		{
			Debug.LogError(string.Concat(new object[] { "Error spreading poison to ", posX, ", ", posY }));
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
