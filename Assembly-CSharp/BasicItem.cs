using System;
using UnityEngine;
using UnityEngine.Networking;

public class BasicItem : MonoBehaviour
{
	private GameController gc;

	private GameResources gr;

	public RandomSelection rnd;

	public GameObject chunkPrefab;

	public LoadLevel loadLevel;

	public TileInfo tileInfo;

	public tk2dTileMap tilemapWalls;

	public void GetInfo()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.rnd = this.gc.scriptObject.GetComponent<RandomSelection>();
		this.loadLevel = this.gc.scriptObject.GetComponent<LoadLevel>();
		this.tileInfo = this.gc.scriptObject.GetComponent<TileInfo>();
		this.tilemapWalls = this.tileInfo.tilemapWalls;
	}

	public void Spawn(SpawnerBasic spawner, string itemName, Vector2 myPos, Vector2 myScale, Chunk startingChunkReal)
	{
		if (!this.gc.serverPlayer)
		{
			spawner.spawned = true;
			return;
		}
		if (this.gc.streamingWorld)
		{
			myPos = new Vector2(myPos.x - 0.64f, myPos.y - 0.64f);
		}
		Vector3 vector = new Vector3(myPos.x, myPos.y, -0.8f);
		GameObject gameObject;
		if (this.gc.objectPools)
		{
			gameObject = this.gc.spawnerMain.SpawnItem(vector, itemName).gameObject;
		}
		else
		{
			gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.loadLevel.itemPrefab, vector, Quaternion.Euler(0f, 0f, 0f), this.gc.itemsNest.transform);
		}
		Item component = gameObject.GetComponent<Item>();
		tk2dSprite component2 = gameObject.transform.GetChild(0).transform.GetChild(0).GetComponent<tk2dSprite>();
		gameObject.name = string.Concat(new object[] { itemName, " (", component.UID, ")" });
		InvItem invItem = new InvItem();
		invItem.invItemName = itemName;
		invItem.invItemCount = spawner.itemCount;
		if (invItem.invItemCount == 0)
		{
			invItem.invItemCount = 1;
		}
		invItem.ItemSetup(false);
		component.invItem = invItem;
		component.itemName = itemName;
		this.gc.spawnerMain.SpawnItemSprite(invItem, component2, component);
		component2.transform.localPosition = Vector3.zero;
		if (component.invItem.canHaveStartingOwner)
		{
			component.startingOwner = spawner.ownedByID;
		}
		component.startingChunk = spawner.startingChunk;
		component.startingPosition = myPos;
		component.scenarioChoice = spawner.scenarioChoice;
		component.important = spawner.important;
		component.extraVar = spawner.extraVar;
		if (this.gc.scaledDown)
		{
			component.tr.localScale = new Vector3(0.66f, 0.66f, 1f);
		}
		if (this.gc.multiplayerMode && !this.gc.objectPools)
		{
			NetworkServer.Spawn(gameObject);
		}
		component.FakeStart();
		spawner.spawned = true;
	}
}
