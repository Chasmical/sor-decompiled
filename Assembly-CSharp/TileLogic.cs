using System;
using UnityEngine;

public class TileLogic : MonoBehaviour
{
	private GameController gc;

	public TileInfo ti;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.ti = this.gc.GetComponent<TileInfo>();
	}

	private void Start()
	{
	}

	public void SetupWalls(int x, int y)
	{
		if (!this.ti.WallExist(x + 1, y, "SameType") && !this.ti.WallExist(x - 1, y, "SameType") && !this.ti.WallExist(x, y + 1, "SameType"))
		{
			if (!this.ti.WallExist(x, y - 1, "SameType"))
			{
				this.ti.setWall(x, y, 0);
				this.ti.setWallTop(x, y + 1, 0);
				this.ti.setWallBorderN(x, y + 1, "M");
				this.ti.setWallBorderS(x, y + 1, "M");
				this.ti.setWallBorderE(x, y + 1, "MS");
				this.ti.setWallBorderW(x, y + 1, "MS");
				this.ti.setWallOverN(x, y + 1, "None");
				this.ti.setWallOverS(x, y + 1, "M");
			}
			else
			{
				this.ti.setWall(x, y, 4);
				this.ti.setWallTop(x, y + 1, 20);
				this.ti.setWallBorderN(x, y + 1, "M");
				this.ti.setWallBorderS(x, y + 1, "None");
				this.ti.setWallBorderE(x, y + 1, "MS");
				this.ti.setWallBorderW(x, y + 1, "MS");
				this.ti.setWallOverN(x, y + 1, "None");
				this.ti.setWallOverS(x, y + 1, "M");
			}
		}
		if (this.ti.WallExist(x + 1, y, "SameType") && this.ti.WallExist(x - 1, y, "SameType") && !this.ti.WallExist(x, y + 1, "SameType"))
		{
			if (!this.ti.WallExist(x, y - 1, "SameType"))
			{
				this.ti.setWall(x, y, 1);
				this.ti.setWallTop(x, y + 1, 1);
				this.ti.setWallBorderN(x, y + 1, "All");
				this.ti.setWallBorderS(x, y + 1, "All");
				this.ti.setWallBorderE(x, y + 1, "None");
				this.ti.setWallBorderW(x, y + 1, "None");
				this.ti.setWallOverN(x, y + 1, "None");
				this.ti.setWallOverS(x, y + 1, "All");
			}
			else if (this.ti.WallExist(x + 1, y - 1, "SameType"))
			{
				this.ti.setWall(x, y, 5);
				this.ti.setWallTop(x, y + 1, 21);
				this.ti.setWallBorderN(x, y + 1, "All");
				this.ti.setWallBorderS(x, y + 1, "None");
				this.ti.setWallBorderE(x, y + 1, "None");
				this.ti.setWallBorderW(x, y + 1, "None");
				this.ti.setWallOverN(x, y + 1, "None");
				this.ti.setWallOverS(x, y + 1, "All");
			}
			else if (!this.ti.WallExist(x + 1, y - 1, "SameType") && !this.ti.WallExist(x - 1, y - 1, "SameType"))
			{
				this.ti.setWall(x, y, 1);
				this.ti.setWallTop(x, y + 1, 41);
				this.ti.setWallBorderN(x, y + 1, "All");
				this.ti.setWallBorderS(x, y + 1, "EW");
				this.ti.setWallBorderE(x, y + 1, "None");
				this.ti.setWallBorderW(x, y + 1, "None");
				this.ti.setWallOverN(x, y + 1, "None");
				this.ti.setWallOverS(x, y + 1, "All");
			}
		}
		if (this.ti.WallExist(x + 1, y, "SameType") && !this.ti.WallExist(x - 1, y, "SameType") && !this.ti.WallExist(x, y + 1, "SameType"))
		{
			if (!this.ti.WallExist(x, y - 1, "SameType"))
			{
				this.ti.setWall(x, y, 2);
				this.ti.setWallTop(x, y + 1, 2);
				this.ti.setWallBorderN(x, y + 1, "ME");
				this.ti.setWallBorderS(x, y + 1, "ME");
				this.ti.setWallBorderE(x, y + 1, "None");
				this.ti.setWallBorderW(x, y + 1, "MS");
				this.ti.setWallOverN(x, y + 1, "None");
				this.ti.setWallOverS(x, y + 1, "E");
			}
			else if (this.ti.WallExist(x + 1, y - 1, "SameType"))
			{
				this.ti.setWall(x, y, 6);
				this.ti.setWallTop(x, y + 1, 22);
				this.ti.setWallBorderN(x, y + 1, "ME");
				this.ti.setWallBorderS(x, y + 1, "None");
				this.ti.setWallBorderE(x, y + 1, "None");
				this.ti.setWallBorderW(x, y + 1, "MS");
				this.ti.setWallOverN(x, y + 1, "None");
				this.ti.setWallOverS(x, y + 1, "E");
			}
			else
			{
				this.ti.setWall(x, y, 2);
				this.ti.setWallTop(x, y + 1, 42);
				this.ti.setWallBorderN(x, y + 1, "ME");
				this.ti.setWallBorderS(x, y + 1, "E");
				this.ti.setWallBorderE(x, y + 1, "None");
				this.ti.setWallBorderW(x, y + 1, "MS");
				this.ti.setWallOverN(x, y + 1, "None");
				this.ti.setWallOverS(x, y + 1, "E");
			}
		}
		if (!this.ti.WallExist(x + 1, y, "SameType") && this.ti.WallExist(x - 1, y, "SameType") && !this.ti.WallExist(x, y + 1, "SameType"))
		{
			if (!this.ti.WallExist(x, y - 1, "SameType"))
			{
				this.ti.setWall(x, y, 3);
				this.ti.setWallTop(x, y + 1, 3);
				this.ti.setWallBorderN(x, y + 1, "MW");
				this.ti.setWallBorderS(x, y + 1, "MW");
				this.ti.setWallBorderE(x, y + 1, "MS");
				this.ti.setWallBorderW(x, y + 1, "None");
				this.ti.setWallOverN(x, y + 1, "None");
				this.ti.setWallOverS(x, y + 1, "W");
			}
			else if (this.ti.WallExist(x - 1, y - 1, "SameType"))
			{
				this.ti.setWall(x, y, 7);
				this.ti.setWallTop(x, y + 1, 23);
				this.ti.setWallBorderN(x, y + 1, "MW");
				this.ti.setWallBorderS(x, y + 1, "None");
				this.ti.setWallBorderE(x, y + 1, "MS");
				this.ti.setWallBorderW(x, y + 1, "None");
				this.ti.setWallOverN(x, y + 1, "None");
				this.ti.setWallOverS(x, y + 1, "W");
			}
			else
			{
				this.ti.setWall(x, y, 3);
				this.ti.setWallTop(x, y + 1, 43);
				this.ti.setWallBorderN(x, y + 1, "MW");
				this.ti.setWallBorderS(x, y + 1, "W");
				this.ti.setWallBorderE(x, y + 1, "MS");
				this.ti.setWallBorderW(x, y + 1, "None");
				this.ti.setWallOverN(x, y + 1, "None");
				this.ti.setWallOverS(x, y + 1, "W");
			}
		}
		if (!this.ti.WallExist(x + 1, y, "SameType") && !this.ti.WallExist(x - 1, y, "SameType") && this.ti.WallExist(x, y + 1, "SameType"))
		{
			if (!this.ti.WallExist(x, y - 1, "SameType"))
			{
				this.ti.setWall(x, y, 0);
				this.ti.setWallTop(x, y + 1, 8);
				this.ti.setWallBorderN(x, y + 1, "None");
				this.ti.setWallBorderS(x, y + 1, "M");
				this.ti.setWallBorderE(x, y + 1, "MAll");
				this.ti.setWallBorderW(x, y + 1, "MAll");
				this.ti.setWallOverN(x, y + 1, "M");
				this.ti.setWallOverS(x, y + 1, "M");
			}
			else
			{
				this.ti.setWall(x, y, 4);
				this.ti.setWallTop(x, y + 1, 28);
				this.ti.setWallBorderN(x, y + 1, "None");
				this.ti.setWallBorderS(x, y + 1, "None");
				this.ti.setWallBorderE(x, y + 1, "MAll");
				this.ti.setWallBorderW(x, y + 1, "MAll");
				this.ti.setWallOverN(x, y + 1, "M");
				this.ti.setWallOverS(x, y + 1, "M");
			}
		}
		if (this.ti.WallExist(x + 1, y, "SameType") && this.ti.WallExist(x - 1, y, "SameType") && this.ti.WallExist(x, y + 1, "SameType"))
		{
			if (!this.ti.WallExist(x, y - 1, "SameType"))
			{
				this.ti.setWall(x, y, 1);
				this.ti.setWallTop(x, y + 1, 9);
				this.ti.setWallBorderN(x, y + 1, "None");
				this.ti.setWallBorderS(x, y + 1, "All");
				this.ti.setWallBorderE(x, y + 1, "None");
				this.ti.setWallBorderW(x, y + 1, "None");
				this.ti.setWallOverN(x, y + 1, "All");
				this.ti.setWallOverS(x, y + 1, "All");
			}
			else if (this.ti.WallExist(x + 1, y - 1, "SameType"))
			{
				this.ti.setWall(x, y, 5);
				this.ti.setWallTop(x, y + 1, 29);
				this.ti.setWallBorderN(x, y + 1, "None");
				this.ti.setWallBorderS(x, y + 1, "None");
				this.ti.setWallBorderE(x, y + 1, "None");
				this.ti.setWallBorderW(x, y + 1, "None");
				this.ti.setWallOverN(x, y + 1, "All");
				this.ti.setWallOverS(x, y + 1, "All");
			}
			else if (!this.ti.WallExist(x + 1, y - 1, "SameType") && !this.ti.WallExist(x - 1, y - 1, "SameType"))
			{
				this.ti.setWall(x, y, 1);
				this.ti.setWallTop(x, y + 1, 45);
				this.ti.setWallBorderN(x, y + 1, "None");
				this.ti.setWallBorderS(x, y + 1, "EW");
				this.ti.setWallBorderE(x, y + 1, "None");
				this.ti.setWallBorderW(x, y + 1, "None");
				this.ti.setWallOverN(x, y + 1, "All");
				this.ti.setWallOverS(x, y + 1, "All");
			}
		}
		if (this.ti.WallExist(x + 1, y, "SameType") && !this.ti.WallExist(x - 1, y, "SameType") && this.ti.WallExist(x, y + 1, "SameType"))
		{
			if (!this.ti.WallExist(x, y - 1, "SameType"))
			{
				this.ti.setWall(x, y, 2);
				this.ti.setWallTop(x, y + 1, 10);
				this.ti.setWallBorderN(x, y + 1, "None");
				this.ti.setWallBorderS(x, y + 1, "ME");
				this.ti.setWallBorderE(x, y + 1, "None");
				this.ti.setWallBorderW(x, y + 1, "MAll");
				this.ti.setWallOverN(x, y + 1, "E");
				this.ti.setWallOverS(x, y + 1, "E");
			}
			else if (this.ti.WallExist(x + 1, y - 1, "SameType"))
			{
				this.ti.setWall(x, y, 6);
				this.ti.setWallTop(x, y + 1, 30);
				this.ti.setWallBorderN(x, y + 1, "None");
				this.ti.setWallBorderS(x, y + 1, "None");
				this.ti.setWallBorderE(x, y + 1, "None");
				this.ti.setWallBorderW(x, y + 1, "MAll");
				this.ti.setWallOverN(x, y + 1, "E");
				this.ti.setWallOverS(x, y + 1, "E");
			}
			else
			{
				this.ti.setWall(x, y, 2);
				this.ti.setWallTop(x, y + 1, 46);
				this.ti.setWallBorderN(x, y + 1, "None");
				this.ti.setWallBorderS(x, y + 1, "E");
				this.ti.setWallBorderE(x, y + 1, "None");
				this.ti.setWallBorderW(x, y + 1, "MAll");
				this.ti.setWallOverN(x, y + 1, "E");
				this.ti.setWallOverS(x, y + 1, "E");
			}
		}
		if (!this.ti.WallExist(x + 1, y, "SameType") && this.ti.WallExist(x - 1, y, "SameType") && this.ti.WallExist(x, y + 1, "SameType"))
		{
			if (!this.ti.WallExist(x, y - 1, "SameType"))
			{
				this.ti.setWall(x, y, 3);
				this.ti.setWallTop(x, y + 1, 11);
				this.ti.setWallBorderN(x, y + 1, "None");
				this.ti.setWallBorderS(x, y + 1, "MW");
				this.ti.setWallBorderE(x, y + 1, "MAll");
				this.ti.setWallBorderW(x, y + 1, "None");
				this.ti.setWallOverN(x, y + 1, "W");
				this.ti.setWallOverS(x, y + 1, "W");
			}
			else if (this.ti.WallExist(x - 1, y - 1, "SameType"))
			{
				this.ti.setWall(x, y, 7);
				this.ti.setWallTop(x, y + 1, 31);
				this.ti.setWallBorderN(x, y + 1, "None");
				this.ti.setWallBorderS(x, y + 1, "None");
				this.ti.setWallBorderE(x, y + 1, "MAll");
				this.ti.setWallBorderW(x, y + 1, "None");
				this.ti.setWallOverN(x, y + 1, "W");
				this.ti.setWallOverS(x, y + 1, "W");
			}
			else
			{
				this.ti.setWall(x, y, 3);
				this.ti.setWallTop(x, y + 1, 47);
				this.ti.setWallBorderN(x, y + 1, "None");
				this.ti.setWallBorderS(x, y + 1, "W");
				this.ti.setWallBorderE(x, y + 1, "MAll");
				this.ti.setWallBorderW(x, y + 1, "None");
				this.ti.setWallOverN(x, y + 1, "W");
				this.ti.setWallOverS(x, y + 1, "W");
			}
		}
		if (this.ti.WallExist(x + 1, y, "SameType") && this.ti.WallExist(x - 1, y, "SameType") && this.ti.WallExist(x, y + 1, "SameType") && !this.ti.WallExist(x + 1, y + 1, "SameType") && !this.ti.WallExist(x - 1, y + 1, "SameType"))
		{
			if (!this.ti.WallExist(x, y - 1, "SameType"))
			{
				this.ti.setWall(x, y, 1);
				this.ti.setWallTop(x, y + 1, 13);
				this.ti.setWallBorderN(x, y + 1, "EW");
				this.ti.setWallBorderS(x, y + 1, "All");
				this.ti.setWallBorderE(x, y + 1, "MN");
				this.ti.setWallBorderW(x, y + 1, "MN");
				this.ti.setWallOverN(x, y + 1, "M");
				this.ti.setWallOverS(x, y + 1, "All");
			}
			else if (this.ti.WallExist(x + 1, y - 1, "SameType"))
			{
				this.ti.setWall(x, y, 5);
				this.ti.setWallTop(x, y + 1, 33);
				this.ti.setWallBorderN(x, y + 1, "EW");
				this.ti.setWallBorderS(x, y + 1, "None");
				this.ti.setWallBorderE(x, y + 1, "MN");
				this.ti.setWallBorderW(x, y + 1, "MN");
				this.ti.setWallOverN(x, y + 1, "M");
				this.ti.setWallOverS(x, y + 1, "All");
			}
			else
			{
				this.ti.setWall(x, y, 1);
				this.ti.setWallTop(x, y + 1, 49);
				this.ti.setWallBorderN(x, y + 1, "EW");
				this.ti.setWallBorderS(x, y + 1, "EW");
				this.ti.setWallBorderE(x, y + 1, "MN");
				this.ti.setWallBorderW(x, y + 1, "MN");
				this.ti.setWallOverN(x, y + 1, "M");
				this.ti.setWallOverS(x, y + 1, "EW");
			}
		}
		if (this.ti.WallExist(x + 1, y, "SameType") && !this.ti.WallExist(x - 1, y, "SameType") && this.ti.WallExist(x, y + 1, "SameType") && !this.ti.WallExist(x + 1, y + 1, "SameType") && !this.ti.WallExist(x - 1, y + 1, "SameType"))
		{
			if (!this.ti.WallExist(x, y - 1, "SameType"))
			{
				this.ti.setWall(x, y, 2);
				this.ti.setWallTop(x, y + 1, 14);
				this.ti.setWallBorderN(x, y + 1, "E");
				this.ti.setWallBorderS(x, y + 1, "ME");
				this.ti.setWallBorderE(x, y + 1, "MN");
				this.ti.setWallBorderW(x, y + 1, "MAll");
				this.ti.setWallOverN(x, y + 1, "M");
				this.ti.setWallOverS(x, y + 1, "E");
			}
			else if (this.ti.WallExist(x + 1, y - 1, "SameType"))
			{
				this.ti.setWall(x, y, 6);
				this.ti.setWallTop(x, y + 1, 34);
				this.ti.setWallBorderN(x, y + 1, "E");
				this.ti.setWallBorderS(x, y + 1, "None");
				this.ti.setWallBorderE(x, y + 1, "MN");
				this.ti.setWallBorderW(x, y + 1, "MAll");
				this.ti.setWallOverN(x, y + 1, "M");
				this.ti.setWallOverS(x, y + 1, "E");
			}
			else
			{
				this.ti.setWall(x, y, 2);
				this.ti.setWallTop(x, y + 1, 50);
				this.ti.setWallBorderN(x, y + 1, "E");
				this.ti.setWallBorderS(x, y + 1, "E");
				this.ti.setWallBorderE(x, y + 1, "MN");
				this.ti.setWallBorderW(x, y + 1, "MAll");
				this.ti.setWallOverN(x, y + 1, "M");
				this.ti.setWallOverS(x, y + 1, "E");
			}
		}
		if (!this.ti.WallExist(x + 1, y, "SameType") && this.ti.WallExist(x - 1, y, "SameType") && this.ti.WallExist(x, y + 1, "SameType") && !this.ti.WallExist(x + 1, y + 1, "SameType") && !this.ti.WallExist(x - 1, y + 1, "SameType"))
		{
			if (!this.ti.WallExist(x, y - 1, "SameType"))
			{
				this.ti.setWall(x, y, 3);
				this.ti.setWallTop(x, y + 1, 15);
				this.ti.setWallBorderN(x, y + 1, "W");
				this.ti.setWallBorderS(x, y + 1, "MW");
				this.ti.setWallBorderE(x, y + 1, "MAll");
				this.ti.setWallBorderW(x, y + 1, "MN");
				this.ti.setWallOverN(x, y + 1, "M");
				this.ti.setWallOverS(x, y + 1, "W");
			}
			else if (this.ti.WallExist(x - 1, y - 1, "SameType"))
			{
				this.ti.setWall(x, y, 7);
				this.ti.setWallTop(x, y + 1, 35);
				this.ti.setWallBorderN(x, y + 1, "W");
				this.ti.setWallBorderS(x, y + 1, "None");
				this.ti.setWallBorderE(x, y + 1, "MAll");
				this.ti.setWallBorderW(x, y + 1, "MN");
				this.ti.setWallOverN(x, y + 1, "M");
				this.ti.setWallOverS(x, y + 1, "W");
			}
			else
			{
				this.ti.setWall(x, y, 3);
				this.ti.setWallTop(x, y + 1, 51);
				this.ti.setWallBorderN(x, y + 1, "W");
				this.ti.setWallBorderS(x, y + 1, "W");
				this.ti.setWallBorderE(x, y + 1, "MAll");
				this.ti.setWallBorderW(x, y + 1, "MN");
				this.ti.setWallOverN(x, y + 1, "M");
				this.ti.setWallOverS(x, y + 1, "W");
			}
		}
		if (this.ti.WallExist(x + 1, y, "SameType") && this.ti.WallExist(x - 1, y, "SameType") && this.ti.WallExist(x, y + 1, "SameType") && !this.ti.WallExist(x + 1, y + 1, "SameType") && this.ti.WallExist(x - 1, y + 1, "SameType"))
		{
			if (!this.ti.WallExist(x, y - 1, "SameType"))
			{
				this.ti.setWall(x, y, 1);
				this.ti.setWallTop(x, y + 1, 18);
				this.ti.setWallBorderN(x, y + 1, "E");
				this.ti.setWallBorderS(x, y + 1, "All");
				this.ti.setWallBorderE(x, y + 1, "MN");
				this.ti.setWallBorderW(x, y + 1, "None");
				this.ti.setWallOverN(x, y + 1, "W");
				this.ti.setWallOverS(x, y + 1, "All");
			}
			else if (this.ti.WallExist(x + 1, y - 1, "SameType"))
			{
				this.ti.setWall(x, y, 5);
				this.ti.setWallTop(x, y + 1, 38);
				this.ti.setWallBorderN(x, y + 1, "E");
				this.ti.setWallBorderS(x, y + 1, "None");
				this.ti.setWallBorderE(x, y + 1, "MN");
				this.ti.setWallBorderW(x, y + 1, "None");
				this.ti.setWallOverN(x, y + 1, "W");
				this.ti.setWallOverS(x, y + 1, "All");
			}
			else
			{
				this.ti.setWall(x, y, 1);
				this.ti.setWallTop(x, y + 1, 54);
				this.ti.setWallBorderN(x, y + 1, "E");
				this.ti.setWallBorderS(x, y + 1, "E");
				this.ti.setWallBorderE(x, y + 1, "MN");
				this.ti.setWallBorderW(x, y + 1, "None");
				this.ti.setWallOverN(x, y + 1, "W");
				this.ti.setWallOverS(x, y + 1, "All");
			}
		}
		if (this.ti.WallExist(x + 1, y, "SameType") && this.ti.WallExist(x - 1, y, "SameType") && this.ti.WallExist(x, y + 1, "SameType") && this.ti.WallExist(x + 1, y + 1, "SameType") && !this.ti.WallExist(x - 1, y + 1, "SameType"))
		{
			if (!this.ti.WallExist(x, y - 1, "SameType"))
			{
				this.ti.setWall(x, y, 1);
				this.ti.setWallTop(x, y + 1, 19);
				this.ti.setWallBorderN(x, y + 1, "W");
				this.ti.setWallBorderS(x, y + 1, "All");
				this.ti.setWallBorderE(x, y + 1, "None");
				this.ti.setWallBorderW(x, y + 1, "MN");
				this.ti.setWallOverN(x, y + 1, "E");
				this.ti.setWallOverS(x, y + 1, "All");
			}
			else if (this.ti.WallExist(x - 1, y - 1, "SameType"))
			{
				this.ti.setWall(x, y, 5);
				this.ti.setWallTop(x, y + 1, 39);
				this.ti.setWallBorderN(x, y + 1, "W");
				this.ti.setWallBorderS(x, y + 1, "None");
				this.ti.setWallBorderE(x, y + 1, "None");
				this.ti.setWallBorderW(x, y + 1, "MN");
				this.ti.setWallOverN(x, y + 1, "E");
				this.ti.setWallOverS(x, y + 1, "All");
			}
			else
			{
				this.ti.setWall(x, y, 1);
				this.ti.setWallTop(x, y + 1, 55);
				this.ti.setWallBorderN(x, y + 1, "W");
				this.ti.setWallBorderS(x, y + 1, "W");
				this.ti.setWallBorderE(x, y + 1, "None");
				this.ti.setWallBorderW(x, y + 1, "MN");
				this.ti.setWallOverN(x, y + 1, "E");
				this.ti.setWallOverS(x, y + 1, "All");
			}
		}
		if (this.ti.WallExist(x + 1, y, "SameType") && this.ti.WallExist(x - 1, y, "SameType") && !this.ti.WallExist(x, y + 1, "SameType") && this.ti.WallExist(x, y - 1, "SameType") && this.ti.WallExist(x - 1, y - 1, "SameType") && !this.ti.WallExist(x + 1, y - 1, "SameType"))
		{
			this.ti.setWall(x, y, 2);
			this.ti.setWallTop(x, y + 1, 56);
			this.ti.setWallBorderN(x, y + 1, "All");
			this.ti.setWallBorderS(x, y + 1, "E");
			this.ti.setWallBorderE(x, y + 1, "None");
			this.ti.setWallBorderW(x, y + 1, "None");
			this.ti.setWallOverN(x, y + 1, "None");
			this.ti.setWallOverS(x, y + 1, "All");
		}
		if (this.ti.WallExist(x + 1, y, "SameType") && this.ti.WallExist(x - 1, y, "SameType") && !this.ti.WallExist(x, y + 1, "SameType") && this.ti.WallExist(x, y - 1, "SameType") && !this.ti.WallExist(x - 1, y - 1, "SameType") && this.ti.WallExist(x + 1, y - 1, "SameType"))
		{
			this.ti.setWall(x, y, 3);
			this.ti.setWallTop(x, y + 1, 57);
			this.ti.setWallBorderN(x, y + 1, "All");
			this.ti.setWallBorderS(x, y + 1, "W");
			this.ti.setWallBorderE(x, y + 1, "None");
			this.ti.setWallBorderW(x, y + 1, "None");
			this.ti.setWallOverN(x, y + 1, "None");
			this.ti.setWallOverS(x, y + 1, "All");
		}
		if (this.ti.WallExist(x + 1, y, "SameType") && this.ti.WallExist(x - 1, y, "SameType") && this.ti.WallExist(x, y + 1, "SameType") && this.ti.WallExist(x, y - 1, "SameType") && this.ti.WallExist(x - 1, y - 1, "SameType") && !this.ti.WallExist(x + 1, y - 1, "SameType"))
		{
			this.ti.setWall(x, y, 2);
			this.ti.setWallTop(x, y + 1, 58);
			this.ti.setWallBorderN(x, y + 1, "None");
			this.ti.setWallBorderS(x, y + 1, "E");
			this.ti.setWallBorderE(x, y + 1, "None");
			this.ti.setWallBorderW(x, y + 1, "None");
			this.ti.setWallOverN(x, y + 1, "All");
			this.ti.setWallOverS(x, y + 1, "All");
		}
		if (this.ti.WallExist(x + 1, y, "SameType") && this.ti.WallExist(x - 1, y, "SameType") && this.ti.WallExist(x, y + 1, "SameType") && this.ti.WallExist(x, y - 1, "SameType") && !this.ti.WallExist(x - 1, y - 1, "SameType") && this.ti.WallExist(x + 1, y - 1, "SameType"))
		{
			this.ti.setWall(x, y, 3);
			this.ti.setWallTop(x, y + 1, 59);
			this.ti.setWallBorderN(x, y + 1, "None");
			this.ti.setWallBorderS(x, y + 1, "W");
			this.ti.setWallBorderE(x, y + 1, "None");
			this.ti.setWallBorderW(x, y + 1, "None");
			this.ti.setWallOverN(x, y + 1, "All");
			this.ti.setWallOverS(x, y + 1, "All");
		}
		if (this.ti.WallExist(x + 1, y, "SameType") && this.ti.WallExist(x - 1, y, "SameType") && this.ti.WallExist(x, y + 1, "SameType") && this.ti.WallExist(x, y - 1, "SameType") && this.ti.WallExist(x - 1, y - 1, "SameType") && !this.ti.WallExist(x + 1, y - 1, "SameType") && this.ti.WallExist(x - 1, y + 1, "SameType") && !this.ti.WallExist(x + 1, y + 1, "SameType"))
		{
			this.ti.setWall(x, y, 2);
			this.ti.setWallTop(x, y + 1, 54);
			this.ti.setWallBorderN(x, y + 1, "E");
			this.ti.setWallBorderS(x, y + 1, "E");
			this.ti.setWallBorderE(x, y + 1, "MN");
			this.ti.setWallBorderW(x, y + 1, "None");
			this.ti.setWallOverN(x, y + 1, "W");
			this.ti.setWallOverS(x, y + 1, "All");
		}
		if (this.ti.WallExist(x + 1, y, "SameType") && this.ti.WallExist(x - 1, y, "SameType") && this.ti.WallExist(x, y + 1, "SameType") && this.ti.WallExist(x, y - 1, "SameType") && !this.ti.WallExist(x - 1, y - 1, "SameType") && this.ti.WallExist(x + 1, y - 1, "SameType") && !this.ti.WallExist(x - 1, y + 1, "SameType") && this.ti.WallExist(x + 1, y + 1, "SameType"))
		{
			this.ti.setWall(x, y, 3);
			this.ti.setWallTop(x, y + 1, 55);
			this.ti.setWallBorderN(x, y + 1, "W");
			this.ti.setWallBorderS(x, y + 1, "W");
			this.ti.setWallBorderE(x, y + 1, "None");
			this.ti.setWallBorderW(x, y + 1, "MN");
			this.ti.setWallOverN(x, y + 1, "E");
			this.ti.setWallOverS(x, y + 1, "All");
		}
		if (this.ti.WallExist(x + 1, y, "SameType") && !this.ti.WallExist(x - 1, y, "SameType") && this.ti.WallExist(x, y + 1, "SameType") && !this.ti.WallExist(x, y - 1, "SameType") && !this.ti.WallExist(x - 1, y - 1, "SameType") && this.ti.WallExist(x + 1, y - 1, "SameType") && this.ti.WallExist(x - 1, y + 1, "SameType") && !this.ti.WallExist(x + 1, y + 1, "SameType"))
		{
			this.ti.setWall(x, y, 2);
			this.ti.setWallTop(x, y + 1, 14);
			this.ti.setWallBorderN(x, y + 1, "E");
			this.ti.setWallBorderS(x, y + 1, "ME");
			this.ti.setWallBorderE(x, y + 1, "MN");
			this.ti.setWallBorderW(x, y + 1, "MAll");
			this.ti.setWallOverN(x, y + 1, "M");
			this.ti.setWallOverS(x, y + 1, "E");
		}
		if (!this.ti.WallExist(x + 1, y, "SameType") && this.ti.WallExist(x - 1, y, "SameType") && this.ti.WallExist(x, y + 1, "SameType") && !this.ti.WallExist(x, y - 1, "SameType") && this.ti.WallExist(x - 1, y - 1, "SameType") && !this.ti.WallExist(x + 1, y - 1, "SameType") && !this.ti.WallExist(x - 1, y + 1, "SameType") && this.ti.WallExist(x + 1, y + 1, "SameType"))
		{
			this.ti.setWall(x, y, 3);
			this.ti.setWallTop(x, y + 1, 15);
			this.ti.setWallBorderN(x, y + 1, "W");
			this.ti.setWallBorderS(x, y + 1, "MW");
			this.ti.setWallBorderE(x, y + 1, "MAll");
			this.ti.setWallBorderW(x, y + 1, "MN");
			this.ti.setWallOverN(x, y + 1, "M");
			this.ti.setWallOverS(x, y + 1, "W");
		}
		if (this.ti.WallExist(x + 1, y, "SameType") && this.ti.WallExist(x - 1, y, "SameType") && this.ti.WallExist(x, y + 1, "SameType") && this.ti.WallExist(x, y - 1, "SameType") && !this.ti.WallExist(x - 1, y - 1, "SameType") && this.ti.WallExist(x + 1, y - 1, "SameType") && this.ti.WallExist(x - 1, y + 1, "SameType") && !this.ti.WallExist(x + 1, y + 1, "SameType"))
		{
			this.ti.setWall(x, y, 3);
			this.ti.setWallTop(x, y + 1, 36);
			this.ti.setWallBorderN(x, y + 1, "E");
			this.ti.setWallBorderS(x, y + 1, "W");
			this.ti.setWallBorderE(x, y + 1, "MN");
			this.ti.setWallBorderW(x, y + 1, "None");
			this.ti.setWallOverN(x, y + 1, "W");
			this.ti.setWallOverS(x, y + 1, "All");
		}
		if (this.ti.WallExist(x + 1, y, "SameType") && this.ti.WallExist(x - 1, y, "SameType") && this.ti.WallExist(x, y + 1, "SameType") && this.ti.WallExist(x, y - 1, "SameType") && this.ti.WallExist(x - 1, y - 1, "SameType") && !this.ti.WallExist(x + 1, y - 1, "SameType") && !this.ti.WallExist(x - 1, y + 1, "SameType") && this.ti.WallExist(x + 1, y + 1, "SameType"))
		{
			this.ti.setWall(x, y, 2);
			this.ti.setWallTop(x, y + 1, 37);
			this.ti.setWallBorderN(x, y + 1, "W");
			this.ti.setWallBorderS(x, y + 1, "E");
			this.ti.setWallBorderE(x, y + 1, "None");
			this.ti.setWallBorderW(x, y + 1, "MN");
			this.ti.setWallOverN(x, y + 1, "E");
			this.ti.setWallOverS(x, y + 1, "All");
		}
		if (this.ti.WallExist(x + 1, y, "SameType") && this.ti.WallExist(x - 1, y, "SameType") && this.ti.WallExist(x, y + 1, "SameType") && this.ti.WallExist(x, y - 1, "SameType") && this.ti.WallExist(x - 1, y - 1, "SameType") && !this.ti.WallExist(x + 1, y - 1, "SameType") && !this.ti.WallExist(x - 1, y + 1, "SameType") && !this.ti.WallExist(x + 1, y + 1, "SameType"))
		{
			this.ti.setWall(x, y, 2);
			this.ti.setWallTop(x, y + 1, 52);
			this.ti.setWallBorderN(x, y + 1, "EW");
			this.ti.setWallBorderS(x, y + 1, "E");
			this.ti.setWallBorderE(x, y + 1, "MN");
			this.ti.setWallBorderW(x, y + 1, "MN");
			this.ti.setWallOverN(x, y + 1, "M");
			this.ti.setWallOverS(x, y + 1, "All");
		}
		if (this.ti.WallExist(x + 1, y, "SameType") && this.ti.WallExist(x - 1, y, "SameType") && this.ti.WallExist(x, y + 1, "SameType") && this.ti.WallExist(x, y - 1, "SameType") && !this.ti.WallExist(x - 1, y - 1, "SameType") && this.ti.WallExist(x + 1, y - 1, "SameType") && !this.ti.WallExist(x - 1, y + 1, "SameType") && !this.ti.WallExist(x + 1, y + 1, "SameType"))
		{
			this.ti.setWall(x, y, 3);
			this.ti.setWallTop(x, y + 1, 53);
			this.ti.setWallBorderN(x, y + 1, "EW");
			this.ti.setWallBorderS(x, y + 1, "W");
			this.ti.setWallBorderE(x, y + 1, "MN");
			this.ti.setWallBorderW(x, y + 1, "MN");
			this.ti.setWallOverN(x, y + 1, "M");
			this.ti.setWallOverS(x, y + 1, "All");
		}
		if (this.ti.WallExist(x + 1, y, "SameType") && !this.ti.WallExist(x - 1, y, "SameType") && this.ti.WallExist(x, y + 1, "SameType") && !this.ti.WallExist(x, y - 1, "SameType") && !this.ti.WallExist(x - 1, y - 1, "SameType") && !this.ti.WallExist(x + 1, y - 1, "SameType") && this.ti.WallExist(x - 1, y + 1, "SameType") && !this.ti.WallExist(x + 1, y + 1, "SameType"))
		{
			this.ti.setWall(x, y, 2);
			this.ti.setWallTop(x, y + 1, 14);
			this.ti.setWallBorderN(x, y + 1, "E");
			this.ti.setWallBorderS(x, y + 1, "ME");
			this.ti.setWallBorderE(x, y + 1, "MN");
			this.ti.setWallBorderW(x, y + 1, "MAll");
			this.ti.setWallOverN(x, y + 1, "M");
			this.ti.setWallOverS(x, y + 1, "E");
		}
		if (!this.ti.WallExist(x + 1, y, "SameType") && this.ti.WallExist(x - 1, y, "SameType") && this.ti.WallExist(x, y + 1, "SameType") && !this.ti.WallExist(x, y - 1, "SameType") && !this.ti.WallExist(x - 1, y - 1, "SameType") && !this.ti.WallExist(x + 1, y - 1, "SameType") && !this.ti.WallExist(x - 1, y + 1, "SameType") && this.ti.WallExist(x + 1, y + 1, "SameType"))
		{
			this.ti.setWall(x, y, 3);
			this.ti.setWallTop(x, y + 1, 15);
			this.ti.setWallBorderN(x, y + 1, "W");
			this.ti.setWallBorderS(x, y + 1, "MW");
			this.ti.setWallBorderE(x, y + 1, "MAll");
			this.ti.setWallBorderW(x, y + 1, "MN");
			this.ti.setWallOverN(x, y + 1, "M");
			this.ti.setWallOverS(x, y + 1, "W");
		}
		if (this.ti.WallExist(x + 1, y, "SameType") && !this.ti.WallExist(x - 1, y, "SameType") && this.ti.WallExist(x, y + 1, "SameType") && this.ti.WallExist(x, y - 1, "SameType") && this.ti.WallExist(x - 1, y - 1, "SameType") && !this.ti.WallExist(x + 1, y - 1, "SameType") && this.ti.WallExist(x - 1, y + 1, "SameType") && !this.ti.WallExist(x + 1, y + 1, "SameType"))
		{
			this.ti.setWall(x, y, 6);
			this.ti.setWallTop(x, y + 1, 34);
			this.ti.setWallBorderN(x, y + 1, "E");
			this.ti.setWallBorderS(x, y + 1, "None");
			this.ti.setWallBorderE(x, y + 1, "MN");
			this.ti.setWallBorderW(x, y + 1, "MAll");
			this.ti.setWallOverN(x, y + 1, "M");
			this.ti.setWallOverS(x, y + 1, "E");
		}
		if (!this.ti.WallExist(x + 1, y, "SameType") && this.ti.WallExist(x - 1, y, "SameType") && this.ti.WallExist(x, y + 1, "SameType") && this.ti.WallExist(x, y - 1, "SameType") && !this.ti.WallExist(x - 1, y - 1, "SameType") && this.ti.WallExist(x + 1, y - 1, "SameType") && !this.ti.WallExist(x - 1, y + 1, "SameType") && this.ti.WallExist(x + 1, y + 1, "SameType"))
		{
			this.ti.setWall(x, y, 7);
			this.ti.setWallTop(x, y + 1, 35);
			this.ti.setWallBorderN(x, y + 1, "W");
			this.ti.setWallBorderS(x, y + 1, "None");
			this.ti.setWallBorderE(x, y + 1, "MAll");
			this.ti.setWallBorderW(x, y + 1, "MN");
			this.ti.setWallOverN(x, y + 1, "M");
			this.ti.setWallOverS(x, y + 1, "W");
		}
		if (this.ti.WallExist(x + 1, y, "SameType") && !this.ti.WallExist(x - 1, y, "SameType") && this.ti.WallExist(x, y + 1, "SameType") && this.ti.WallExist(x, y - 1, "SameType") && !this.ti.WallExist(x - 1, y - 1, "SameType") && this.ti.WallExist(x + 1, y - 1, "SameType") && this.ti.WallExist(x - 1, y + 1, "SameType") && !this.ti.WallExist(x + 1, y + 1, "SameType"))
		{
			this.ti.setWall(x, y, 6);
			this.ti.setWallTop(x, y + 1, 34);
			this.ti.setWallBorderN(x, y + 1, "E");
			this.ti.setWallBorderS(x, y + 1, "None");
			this.ti.setWallBorderE(x, y + 1, "MN");
			this.ti.setWallBorderW(x, y + 1, "MAll");
			this.ti.setWallOverN(x, y + 1, "M");
			this.ti.setWallOverS(x, y + 1, "E");
		}
		if (!this.ti.WallExist(x + 1, y, "SameType") && this.ti.WallExist(x - 1, y, "SameType") && this.ti.WallExist(x, y + 1, "SameType") && this.ti.WallExist(x, y - 1, "SameType") && this.ti.WallExist(x - 1, y - 1, "SameType") && !this.ti.WallExist(x + 1, y - 1, "SameType") && !this.ti.WallExist(x - 1, y + 1, "SameType") && this.ti.WallExist(x + 1, y + 1, "SameType"))
		{
			this.ti.setWall(x, y, 7);
			this.ti.setWallTop(x, y + 1, 35);
			this.ti.setWallBorderN(x, y + 1, "W");
			this.ti.setWallBorderS(x, y + 1, "None");
			this.ti.setWallBorderE(x, y + 1, "MAll");
			this.ti.setWallBorderW(x, y + 1, "MN");
			this.ti.setWallOverN(x, y + 1, "M");
			this.ti.setWallOverS(x, y + 1, "W");
		}
		if (!this.ti.WallExist(x + 1, y, "SameType") && this.ti.WallExist(x - 1, y, "SameType") && !this.ti.WallExist(x, y + 1, "SameType") && this.ti.WallExist(x, y - 1, "SameType") && this.ti.WallExist(x - 1, y - 1, "SameType") && !this.ti.WallExist(x + 1, y - 1, "SameType") && !this.ti.WallExist(x - 1, y + 1, "SameType") && this.ti.WallExist(x + 1, y + 1, "SameType"))
		{
			this.ti.setWall(x, y, 5);
			this.ti.setWallTop(x, y + 1, 38);
			this.ti.setWallBorderN(x, y + 1, "E");
			this.ti.setWallBorderS(x, y + 1, "None");
			this.ti.setWallBorderE(x, y + 1, "MN");
			this.ti.setWallBorderW(x, y + 1, "None");
			this.ti.setWallOverN(x, y + 1, "W");
			this.ti.setWallOverS(x, y + 1, "All");
		}
		if (this.ti.WallExist(x + 1, y, "SameType") && !this.ti.WallExist(x - 1, y, "SameType") && !this.ti.WallExist(x, y + 1, "SameType") && this.ti.WallExist(x, y - 1, "SameType") && !this.ti.WallExist(x - 1, y - 1, "SameType") && this.ti.WallExist(x + 1, y - 1, "SameType") && this.ti.WallExist(x - 1, y + 1, "SameType") && !this.ti.WallExist(x + 1, y + 1, "SameType"))
		{
			this.ti.setWall(x, y, 5);
			this.ti.setWallTop(x, y + 1, 39);
			this.ti.setWallBorderN(x, y + 1, "W");
			this.ti.setWallBorderS(x, y + 1, "None");
			this.ti.setWallBorderE(x, y + 1, "None");
			this.ti.setWallBorderW(x, y + 1, "MN");
			this.ti.setWallOverN(x, y + 1, "E");
			this.ti.setWallOverS(x, y + 1, "All");
		}
		if (!this.ti.WallExist(x + 1, y, "SameType") && this.ti.WallExist(x - 1, y, "SameType") && this.ti.WallExist(x, y + 1, "SameType") && this.ti.WallExist(x, y - 1, "SameType") && !this.ti.WallExist(x - 1, y - 1, "SameType") && this.ti.WallExist(x + 1, y - 1, "SameType") && !this.ti.WallExist(x - 1, y + 1, "SameType") && this.ti.WallExist(x + 1, y + 1, "SameType"))
		{
			this.ti.setWall(x, y, 3);
			this.ti.setWallTop(x, y + 1, 50);
			this.ti.setWallBorderN(x, y + 1, "W");
			this.ti.setWallBorderS(x, y + 1, "W");
			this.ti.setWallBorderE(x, y + 1, "MAll");
			this.ti.setWallBorderW(x, y + 1, "MN");
			this.ti.setWallOverN(x, y + 1, "M");
			this.ti.setWallOverS(x, y + 1, "W");
		}
		if (this.ti.WallExist(x + 1, y, "SameType") && !this.ti.WallExist(x - 1, y, "SameType") && this.ti.WallExist(x, y + 1, "SameType") && this.ti.WallExist(x, y - 1, "SameType") && this.ti.WallExist(x - 1, y - 1, "SameType") && !this.ti.WallExist(x + 1, y - 1, "SameType") && this.ti.WallExist(x - 1, y + 1, "SameType") && !this.ti.WallExist(x + 1, y + 1, "SameType"))
		{
			this.ti.setWall(x, y, 2);
			this.ti.setWallTop(x, y + 1, 51);
			this.ti.setWallBorderN(x, y + 1, "E");
			this.ti.setWallBorderS(x, y + 1, "E");
			this.ti.setWallBorderE(x, y + 1, "MN");
			this.ti.setWallBorderW(x, y + 1, "MAll");
			this.ti.setWallOverN(x, y + 1, "M");
			this.ti.setWallOverS(x, y + 1, "E");
		}
		if (this.ti.WallExist(x + 1, y, "SameType") && !this.ti.WallExist(x - 1, y, "SameType") && !this.ti.WallExist(x, y + 1, "SameType") && this.ti.WallExist(x, y - 1, "SameType") && !this.ti.WallExist(x - 1, y - 1, "SameType") && this.ti.WallExist(x + 1, y - 1, "SameType") && this.ti.WallExist(x - 1, y + 1, "SameType") && !this.ti.WallExist(x + 1, y + 1, "SameType"))
		{
			this.ti.setWall(x, y, 6);
			this.ti.setWallTop(x, y + 1, 22);
			this.ti.setWallBorderN(x, y + 1, "ME");
			this.ti.setWallBorderS(x, y + 1, "None");
			this.ti.setWallBorderE(x, y + 1, "None");
			this.ti.setWallBorderW(x, y + 1, "MS");
			this.ti.setWallOverN(x, y + 1, "None");
			this.ti.setWallOverS(x, y + 1, "E");
		}
		if (!this.ti.WallExist(x + 1, y, "SameType") && this.ti.WallExist(x - 1, y, "SameType") && !this.ti.WallExist(x, y + 1, "SameType") && this.ti.WallExist(x, y - 1, "SameType") && this.ti.WallExist(x - 1, y - 1, "SameType") && !this.ti.WallExist(x + 1, y - 1, "SameType") && !this.ti.WallExist(x - 1, y + 1, "SameType") && this.ti.WallExist(x + 1, y + 1, "SameType"))
		{
			this.ti.setWall(x, y, 7);
			this.ti.setWallTop(x, y + 1, 23);
			this.ti.setWallBorderN(x, y + 1, "MW");
			this.ti.setWallBorderS(x, y + 1, "None");
			this.ti.setWallBorderE(x, y + 1, "MS");
			this.ti.setWallBorderW(x, y + 1, "None");
			this.ti.setWallOverN(x, y + 1, "None");
			this.ti.setWallOverS(x, y + 1, "W");
		}
	}

	public void setupWallNearDoor(int x, int y, int nearDoor)
	{
		if (this.ti.WallExist(x, y))
		{
			int wallTileBeforeOffsetTop = this.ti.tileArray[x, y + 1].wallTileBeforeOffsetTop;
			if (wallTileBeforeOffsetTop == 0)
			{
				if (nearDoor == 1)
				{
					this.ti.setWall(x, y, 2);
					this.ti.setWallTop(x, y + 1, 40);
					this.ti.setWallBorderN(x, y + 1, "ME");
					this.ti.setWallBorderS(x, y + 1, "ME");
					this.ti.setWallBorderE(x, y + 1, "None");
					this.ti.setWallBorderW(x, y + 1, "MS");
					this.ti.setWallOverN(x, y + 1, "None");
					this.ti.setWallOverS(x, y + 1, "E");
					this.ti.setWallBorderSideE(x, y + 1, "S");
				}
				else
				{
					this.ti.setWall(x, y, 3);
					this.ti.setWallTop(x, y + 1, 48);
					this.ti.setWallBorderN(x, y + 1, "MW");
					this.ti.setWallBorderS(x, y + 1, "MW");
					this.ti.setWallBorderE(x, y + 1, "MS");
					this.ti.setWallBorderW(x, y + 1, "None");
					this.ti.setWallOverN(x, y + 1, "None");
					this.ti.setWallOverS(x, y + 1, "W");
					this.ti.setWallBorderSideW(x, y + 1, "S");
				}
			}
			else if (wallTileBeforeOffsetTop == 2)
			{
				this.ti.setWall(x, y, 1);
				this.ti.setWallTop(x, y + 1, 6);
				this.ti.setWallBorderN(x, y + 1, "All");
				this.ti.setWallBorderS(x, y + 1, "All");
				this.ti.setWallBorderE(x, y + 1, "None");
				this.ti.setWallBorderW(x, y + 1, "None");
				this.ti.setWallOverN(x, y + 1, "None");
				this.ti.setWallOverS(x, y + 1, "All");
				this.ti.setWallBorderSideW(x, y + 1, "S");
			}
			else if (wallTileBeforeOffsetTop == 3)
			{
				this.ti.setWall(x, y, 1);
				this.ti.setWallTop(x, y + 1, 7);
				this.ti.setWallBorderN(x, y + 1, "All");
				this.ti.setWallBorderS(x, y + 1, "All");
				this.ti.setWallBorderE(x, y + 1, "None");
				this.ti.setWallBorderW(x, y + 1, "None");
				this.ti.setWallOverN(x, y + 1, "None");
				this.ti.setWallOverS(x, y + 1, "All");
				this.ti.setWallBorderSideE(x, y + 1, "S");
			}
			else if (wallTileBeforeOffsetTop == 20)
			{
				if (nearDoor == 1)
				{
					this.ti.setWall(x, y, 2);
					this.ti.setWallTop(x, y + 1, 40);
					this.ti.setWallBorderN(x, y + 1, "ME");
					this.ti.setWallBorderS(x, y + 1, "E");
					this.ti.setWallBorderE(x, y + 1, "None");
					this.ti.setWallBorderW(x, y + 1, "MS");
					this.ti.setWallOverN(x, y + 1, "None");
					this.ti.setWallOverS(x, y + 1, "E");
					this.ti.setWallBorderSideE(x, y + 1, "S");
				}
				else
				{
					this.ti.setWall(x, y, 3);
					this.ti.setWallTop(x, y + 1, 48);
					this.ti.setWallBorderN(x, y + 1, "MW");
					this.ti.setWallBorderS(x, y + 1, "W");
					this.ti.setWallBorderE(x, y + 1, "MS");
					this.ti.setWallBorderW(x, y + 1, "None");
					this.ti.setWallOverN(x, y + 1, "None");
					this.ti.setWallOverS(x, y + 1, "W");
					this.ti.setWallBorderSideW(x, y + 1, "S");
				}
			}
			else if (wallTileBeforeOffsetTop == 22)
			{
				this.ti.setWall(x, y, 1);
				this.ti.setWallTop(x, y + 1, 26);
				this.ti.setWallBorderN(x, y + 1, "ME");
				this.ti.setWallBorderS(x, y + 1, "None");
				this.ti.setWallBorderE(x, y + 1, "None");
				this.ti.setWallBorderW(x, y + 1, "MS");
				this.ti.setWallOverN(x, y + 1, "None");
				this.ti.setWallOverS(x, y + 1, "E");
				this.ti.setWallBorderSideE(x, y + 1, "S");
			}
			else if (wallTileBeforeOffsetTop == 23)
			{
				this.ti.setWall(x, y, 1);
				this.ti.setWallTop(x, y + 1, 27);
				this.ti.setWallBorderN(x, y + 1, "MW");
				this.ti.setWallBorderS(x, y + 1, "None");
				this.ti.setWallBorderE(x, y + 1, "MS");
				this.ti.setWallBorderW(x, y + 1, "None");
				this.ti.setWallOverN(x, y + 1, "None");
				this.ti.setWallOverS(x, y + 1, "W");
				this.ti.setWallBorderSideW(x, y + 1, "S");
			}
			else if (wallTileBeforeOffsetTop == 8)
			{
				if (nearDoor == 1)
				{
					this.ti.setWall(x, y, 2);
					this.ti.setWallTop(x, y + 1, 4);
					this.ti.setWallBorderN(x, y + 1, "E");
					this.ti.setWallBorderS(x, y + 1, "ME");
					this.ti.setWallBorderE(x, y + 1, "MN");
					this.ti.setWallOverS(x, y + 1, "E");
					this.ti.setWallBorderSideE(x, y + 1, "S");
				}
				else
				{
					this.ti.setWall(x, y, 3);
					this.ti.setWallTop(x, y + 1, 12);
					this.ti.setWallBorderN(x, y + 1, "W");
					this.ti.setWallBorderS(x, y + 1, "MW");
					this.ti.setWallBorderW(x, y + 1, "MN");
					this.ti.setWallOverS(x, y + 1, "W");
					this.ti.setWallBorderSideW(x, y + 1, "S");
				}
			}
			else if (wallTileBeforeOffsetTop == 28)
			{
				if (nearDoor == 1)
				{
					this.ti.setWall(x, y, 2);
					this.ti.setWallTop(x, y + 1, 24);
					this.ti.setWallBorderN(x, y + 1, "E");
					this.ti.setWallBorderE(x, y + 1, "MN");
					this.ti.setWallOverS(x, y + 1, "E");
					this.ti.setWallBorderSideE(x, y + 1, "S");
				}
				else
				{
					this.ti.setWall(x, y, 3);
					this.ti.setWallTop(x, y + 1, 32);
					this.ti.setWallBorderN(x, y + 1, "W");
					this.ti.setWallBorderW(x, y + 1, "MN");
					this.ti.setWallOverS(x, y + 1, "W");
					this.ti.setWallBorderSideW(x, y + 1, "S");
				}
			}
			else if (wallTileBeforeOffsetTop == 14)
			{
				this.ti.setWall(x, y, 1);
				this.ti.setWallTop(x, y + 1, 17);
				this.ti.setWallBorderN(x, y + 1, "EW");
				this.ti.setWallBorderW(x, y + 1, "MN");
				this.ti.setWallOverS(x, y + 1, "All");
				this.ti.setWallBorderSideW(x, y + 1, "S");
			}
			else if (wallTileBeforeOffsetTop == 15)
			{
				this.ti.setWall(x, y, 1);
				this.ti.setWallTop(x, y + 1, 16);
				this.ti.setWallBorderN(x, y + 1, "EW");
				this.ti.setWallBorderE(x, y + 1, "MN");
				this.ti.setWallOverS(x, y + 1, "All");
				this.ti.setWallBorderSideE(x, y + 1, "S");
			}
			else if (wallTileBeforeOffsetTop == 34)
			{
				this.ti.setWall(x, y, 1);
				this.ti.setWallTop(x, y + 1, 62);
				this.ti.setWallBorderN(x, y + 1, "EW");
				this.ti.setWallBorderW(x, y + 1, "MN");
				this.ti.setWallOverS(x, y + 1, "All");
				this.ti.setWallBorderSideW(x, y + 1, "S");
			}
			else if (wallTileBeforeOffsetTop == 35)
			{
				this.ti.setWall(x, y, 1);
				this.ti.setWallTop(x, y + 1, 63);
				this.ti.setWallBorderN(x, y + 1, "EW");
				this.ti.setWallBorderE(x, y + 1, "MN");
				this.ti.setWallOverS(x, y + 1, "All");
				this.ti.setWallBorderSideE(x, y + 1, "S");
			}
			else if (wallTileBeforeOffsetTop == 50)
			{
				this.ti.setWall(x, y, 1);
				this.ti.setWallTop(x, y + 1, 61);
				this.ti.setWallBorderN(x, y + 1, "EW");
				this.ti.setWallBorderS(x, y + 1, "EW");
				this.ti.setWallBorderW(x, y + 1, "MN");
				this.ti.setWallOverS(x, y + 1, "All");
				this.ti.setWallBorderSideW(x, y + 1, "S");
			}
			else if (wallTileBeforeOffsetTop == 51)
			{
				this.ti.setWall(x, y, 1);
				this.ti.setWallTop(x, y + 1, 60);
				this.ti.setWallBorderN(x, y + 1, "EW");
				this.ti.setWallBorderS(x, y + 1, "EW");
				this.ti.setWallBorderE(x, y + 1, "MN");
				this.ti.setWallOverS(x, y + 1, "All");
				this.ti.setWallBorderSideE(x, y + 1, "S");
			}
			if (nearDoor == 3)
			{
				this.ti.setWall(x, y, 1);
				this.ti.setWallTop(x, y + 1, 40);
				this.ti.setWallBorderN(x, y + 1, "All");
				this.ti.setWallBorderS(x, y + 1, "All");
				this.ti.setWallBorderE(x, y + 1, "None");
				this.ti.setWallBorderW(x, y + 1, "None");
				this.ti.setWallOverN(x, y + 1, "None");
				this.ti.setWallOverS(x, y + 1, "All");
				this.ti.setWallBorderSideE(x, y + 1, "S");
				this.ti.setWallBorderSideW(x, y + 1, "S");
			}
		}
	}

	public void SetupShadows(int x, int y)
	{
		if (!this.ti.WallExist(x + 1, y, "Shadow") && !this.ti.WallExist(x, y - 1, "Shadow") && !this.ti.WallExist(x + 1, y - 1, "Shadow"))
		{
			this.ti.setShadow(x + 1, y, 9);
			if (this.ti.tileArray[x, y].wallTileBeforeOffset == 1 || this.ti.tileArray[x, y].wallTileBeforeOffset == 24 || this.ti.tileArray[x, y].wallTileBeforeOffset == 25 || this.ti.tileArray[x, y].wallTileBeforeOffset == 28)
			{
				this.ti.setShadow(x + 1, y, 28);
			}
		}
		if (!this.ti.WallExist(x + 1, y, "Shadow") && this.ti.WallExist(x, y - 1, "Shadow"))
		{
			this.ti.setShadow(x + 1, y, 7);
		}
		if (!this.ti.WallExist(x + 1, y + 1, "Shadow") && !this.ti.WallExist(x + 1, y, "Shadow") && !this.ti.WallExist(x, y + 1, "Shadow"))
		{
			this.ti.setShadow(x + 1, y + 1, 10);
			if (this.ti.tileArray[x, y].wallTileBeforeOffset == 1 || this.ti.tileArray[x, y].wallTileBeforeOffset == 24 || this.ti.tileArray[x, y].wallTileBeforeOffset == 25 || this.ti.tileArray[x, y].wallTileBeforeOffset == 28)
			{
				this.ti.setShadow(x + 1, y + 1, 29);
			}
		}
		if (this.ti.WallExist(x + 1, y + 1, "Shadow") && !this.ti.WallExist(x + 1, y, "Shadow"))
		{
			this.ti.setShadow(x + 1, y + 1, 10);
		}
		if (!this.ti.WallExist(x, y + 1, "Shadow") && this.ti.WallExist(x - 1, y, "Shadow"))
		{
			this.ti.setShadow(x, y + 1, 5);
		}
		if (this.ti.WallExist(x + 1, y, "Shadow") && !this.ti.WallExist(x, y + 1, "Shadow") && !this.ti.WallExist(x - 1, y, "Shadow"))
		{
			this.ti.setShadow(x, y + 1, 11);
		}
		if (!this.ti.WallExist(x - 1, y, "Shadow") && !this.ti.WallExist(x, y + 1, "Shadow"))
		{
			this.ti.setShadow(x, y + 1, 11);
		}
		if (this.ti.WallExist(x - 1, y + 1, "Shadow") && !this.ti.WallExist(x, y + 1, "Shadow"))
		{
			this.ti.setShadow(x, y + 1, 12);
		}
		if (!this.ti.WallExist(x + 1, y, "Shadow") && this.ti.WallExist(x + 1, y - 1, "Shadow"))
		{
			this.ti.setShadow(x + 1, y, 12);
		}
		if (this.ti.WallExist(x + 1, y, "Shadow") && this.ti.WallExist(x + 1, y + 1, "Shadow") && !this.ti.WallExist(x, y + 1, "Shadow"))
		{
			this.ti.setShadow(x + 1, y + 1, 30);
		}
		if (this.ti.WallExist(x + 1, y, "ShadowOtherWall") && !this.ti.WallExist(x + 1, y - 1, "ShadowOtherWall") && this.ti.WallExist(x, y - 1, "SameType"))
		{
			this.ti.setShadow(x + 1, y, 32);
		}
		else if (this.ti.WallExist(x + 1, y, "ShadowOtherWall") && !this.ti.WallExist(x, y - 1, "SameType"))
		{
			this.ti.setShadow(x + 1, y, 34);
		}
		else if (this.ti.WallExist(x + 1, y, "ShadowOtherWall"))
		{
			this.ti.setShadow(x + 1, y, 33);
		}
	}
}
