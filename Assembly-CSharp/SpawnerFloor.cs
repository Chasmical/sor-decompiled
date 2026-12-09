using System;
using UnityEngine;

public class SpawnerFloor : Spawner
{
	public int prison;

	public int floorLayer;

	protected override void Awake()
	{
		base.Awake();
		this.spawnerType = "Floor";
	}

	public override void spawn(string floorName)
	{
		float x = base.transform.gameObject.GetComponent<Renderer>().bounds.min.x;
		float x2 = base.transform.gameObject.GetComponent<Renderer>().bounds.max.x;
		float y = base.transform.gameObject.GetComponent<Renderer>().bounds.min.y;
		float y2 = base.transform.gameObject.GetComponent<Renderer>().bounds.max.y;
		for (float num = x + 0.32f; num < x2; num += 0.64f)
		{
			float num2 = y + 0.32f;
			while (num2 < y2)
			{
				int num3 = 0;
				num = Mathf.Round(num * 100f) / 100f;
				num2 = Mathf.Round(num2 * 100f) / 100f;
				int num4;
				int num5;
				this.tilemapFloors.GetTileAtPosition(new Vector2(num, num2), out num4, out num5);
				if (num4 > 159 || num5 > 159)
				{
					Debug.LogError(this + " (Floor) out of bounds in " + base.transform.parent.GetComponent<Chunk>());
					this.spawned = true;
					global::UnityEngine.Object.Destroy(base.gameObject);
					return;
				}
				switch (floorName)
				{

					num3 = 0;
					break;
				case "Normal":
					num3 = 110;
					break;
				case "MetalFloor":
					num3 = 86;
					break;
				case "GreyTile":
					num3 = 13;
					break;
				case "PurpleRug":
					num3 = 556;
					break;
				case "BlueRug":
					num3 = 252;
					break;
				case "DarkBlueRug":
					num3 = 272;
					break;
				case "GreenRug":
					num3 = 212;
					break;
				case "RedRug":
					num3 = 232;
					break;
				case "BathroomTile":
					num3 = 46;
					break;
				case "Checkerboard":
					num3 = 66;
					break;
				case "OfficeFloor":
					num3 = 456;
					break;
				case "CasinoFloor":
					num3 = 152;
					break;
				case "HideoutFloor":
					num3 = 172;
					break;
				case "BankFloor":
					num3 = 172;
					break;
				case "HospitalFloor":
					num3 = 436;
					break;
				case "ArmoryFloor":
					num3 = 172;
					break;
				case "PoliceStationFloor":
					num3 = 172;
					break;
				case "FactoryFloor":
					num3 = 476;
					break;
				case "DrugDenFloor":
					num3 = 496;
					break;
				case "PrisonFloor":
					num3 = 536;
					break;
				case "Hole":
					num3 = 192;
					this.tileInfo.tileArray[num4, num5].hole = true;
					break;
				}
				IL_042C:
				if (this.floorLayer == 0)
				{
					this.tilemapFloors.SetTile(num4, num5, 0, 1);
					this.tileInfo.tileArray[num4, num5].floorMaterialOffset = num3;
					this.SetExtraFloorParams(num4, num5, floorName);
				}
				else if (this.floorLayer == 1)
				{
					this.tilemapFloors3.SetTile(num4, num5, 0, 1);
					this.tileInfo.tileArray[num4, num5].floorMaterialOffset3 = num3;
				}
				else if (this.floorLayer == 2)
				{
					this.tilemapFloors4.SetTile(num4, num5, 0, 1);
					this.tileInfo.tileArray[num4, num5].floorMaterialOffset4 = num3;
				}
				num2 += 0.64f;
				continue;
				goto IL_042C;
			}
		}
		this.spawned = true;
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.floorPenaltyPrefab, base.transform.position, Quaternion.Euler(base.transform.eulerAngles.x, base.transform.eulerAngles.y, base.transform.eulerAngles.z));
		gameObject.transform.localScale = base.transform.localScale;
		gameObject.transform.parent = this.gc.floorPenaltiesNest.transform;
		this.gc.floorPenaltiesCount++;
		this.gc.floorPenaltiesDic.Add(this.gc.floorPenaltiesCount, gameObject);
		if (floorName == "Hole")
		{
			this.gc.spawnerMain.SpawnHole(null, base.transform.position, base.transform.localScale, base.transform.rotation, true);
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	public void SetExtraFloorParams(int xPosition, int yPosition, string floorName)
	{
		if (this.ownerID != 0 && this.ownedByID == 0)
		{
			this.ownedByID = this.ownerID;
		}
		else if (this.ownedByID == 0)
		{
			this.ownedByID = 1;
		}
		this.tileInfo.tileArray[xPosition, yPosition].owner = this.ownedByID;
		if (this.tileInfo.tileArray[xPosition, yPosition].prison == 0)
		{
			this.tileInfo.tileArray[xPosition, yPosition].prison = this.prison;
		}
		this.tileInfo.tileArray[xPosition, yPosition].floorMaterial = floorName;
	}

	private void Update()
	{
	}
}
