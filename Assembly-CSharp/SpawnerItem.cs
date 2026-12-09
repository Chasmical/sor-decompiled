using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class SpawnerItem : Spawner
{
	public int itemCount = 1;

	private void Start()
	{
		this.spawnerType = "Item";
		if (!this.gc.serverPlayer)
		{
			this.spawned = true;
			base.StartCoroutine(this.WaitToDestroy());
		}
	}

	private IEnumerator WaitToDestroy()
	{
		while (!this.gc.loadLevel.startedSetupMore)
		{
			yield return null;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
		yield break;
	}

	public override void spawn(string itemName)
	{
		Vector3 vector = new Vector3(base.transform.position.x, base.transform.position.y, -0.8f);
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
		invItem.invItemCount = this.itemCount;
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
			component.startingOwner = this.ownedByID;
		}
		component.startingChunk = this.startingChunk;
		component.startingPosition = base.transform.position;
		component.scenarioChoice = this.scenarioChoice;
		component.important = this.important;
		component.extraVar = this.extraVar;
		if (this.gc.scaledDown)
		{
			component.tr.localScale = new Vector3(0.66f, 0.66f, 1f);
		}
		if (this.gc.multiplayerMode && !this.gc.objectPools)
		{
			NetworkServer.Spawn(gameObject, gameObject.GetComponent<NetworkIdentity>().assetId);
		}
		component.FakeStart();
		this.spawned = true;
		global::UnityEngine.Object.Destroy(base.gameObject);
	}
}
