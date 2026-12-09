using System;
using System.Collections.Generic;
using UnityEngine;

public class BuildMode : MonoBehaviour
{
	private GameController gc;

	private List<GameObject> buildSelectionBox = new List<GameObject>();

	private List<Transform> buildSelectionBoxTr = new List<Transform>();

	private List<SpriteRenderer> buildSelectionBoxSprite = new List<SpriteRenderer>();

	public bool buildingObject;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.buildSelectionBox.Add(this.gc.worldSpaceGUI.transform.Find("BuildSelectionBox").gameObject);
		this.buildSelectionBox.Add(this.gc.worldSpaceGUI.transform.Find("BuildSelectionBox2").gameObject);
		this.buildSelectionBox.Add(this.gc.worldSpaceGUI.transform.Find("BuildSelectionBox3").gameObject);
		this.buildSelectionBox.Add(this.gc.worldSpaceGUI.transform.Find("BuildSelectionBox4").gameObject);
		this.buildSelectionBoxTr.Add(this.buildSelectionBox[0].transform);
		this.buildSelectionBoxTr.Add(this.buildSelectionBox[1].transform);
		this.buildSelectionBoxTr.Add(this.buildSelectionBox[2].transform);
		this.buildSelectionBoxTr.Add(this.buildSelectionBox[3].transform);
		this.buildSelectionBoxSprite.Add(this.buildSelectionBox[0].GetComponent<SpriteRenderer>());
		this.buildSelectionBoxSprite.Add(this.buildSelectionBox[1].GetComponent<SpriteRenderer>());
		this.buildSelectionBoxSprite.Add(this.buildSelectionBox[2].GetComponent<SpriteRenderer>());
		this.buildSelectionBoxSprite.Add(this.buildSelectionBox[3].GetComponent<SpriteRenderer>());
		this.SetSelectionBoxActive(0);
	}

	public void SetSelectionBoxActive(int spriteNum)
	{
		this.buildSelectionBox[spriteNum].SetActive(true);
	}

	public void SetSelectionBoxInactive(int spriteNum)
	{
		this.buildSelectionBox[spriteNum].SetActive(false);
	}

	public void BuildWall(Vector2 myPos, Agent myAgent)
	{
		Debug.LogError("BUILD");
		this.gc.tileInfo.BuildWallTileAtPosition(myPos.x, myPos.y, wallMaterialType.Normal);
		myAgent.objectMult.BuildWall(myPos);
	}

	public void RemoveWall(Vector2 myPos, Agent myAgent)
	{
		Debug.LogError("REMOVE");
		TileData tileData = this.gc.tileInfo.GetTileData(new Vector2(myPos.x, myPos.y));
		tileData.wallMaterialOffset = 0;
		tileData.wallMaterialOffsetTop = 0;
		tileData.wallMaterial = wallMaterialType.None;
		this.gc.tileInfo.DestroyWallTileAtPosition(myPos.x, myPos.y, Vector3.zero, true, myAgent, false, false, false, null, true);
		myAgent.objectMult.RemoveWall(myPos);
	}

	public void BuildFloor(Vector2 myPos, Agent myAgent)
	{
		Debug.LogError("BUILD");
		this.gc.tileInfo.BuildFloorTileAtPosition(myPos.x, myPos.y, floorMaterialType.Normal);
		myAgent.objectMult.BuildFloor(myPos);
	}

	public void RemoveFloor(Vector2 myPos, Agent myAgent)
	{
		Debug.LogError("REMOVE");
		this.gc.tileInfo.DestroyFloorTileAtPosition(myPos.x, myPos.y);
		myAgent.objectMult.RemoveFloor(myPos);
	}

	public void BuildObject(Vector2 myPos, string objectName, Agent myAgent)
	{
		Debug.LogError("BUILD");
		this.buildingObject = true;
		ObjectReal objectReal = this.gc.spawnerMain.spawnObjectReal(new Vector3(myPos.x + 0.64f, myPos.y + 0.64f, 0f), null, objectName);
		this.gc.saveLoadStreaming.UpdateTileObject(objectReal);
		myAgent.objectMult.BuildObject(myPos, objectName);
		this.buildingObject = false;
	}

	public void RemoveObject(ObjectReal myObject, Agent myAgent)
	{
		Debug.LogError("REMOVE");
		myObject.destroying = true;
		this.gc.saveLoadStreaming.UpdateTileObject(myObject);
		myObject.destroying = false;
		myAgent.objectMult.RemoveObject(myObject);
		ObjectRealPool objectRealPool = this.gc.poolsScene.objectRealPoolDic[myObject.prefabName];
		this.gc.poolsScene.ResetObjectReal(myObject, objectRealPool);
		this.gc.poolsScene.ResetObjectRealStreamingExtras(myObject, objectRealPool);
	}

	public GameObject FindExistingObject(Vector2 cursorPos, int spriteNum)
	{
		GameObject gameObject = this.gc.tileInfo.IsOverlappingObjectMouseBox(this.buildSelectionBoxTr[spriteNum].position);
		if (gameObject == null)
		{
			gameObject = this.gc.tileInfo.IsOverlappingObject(this.buildSelectionBoxTr[spriteNum].position, "ObjectReal", "Any");
		}
		if (gameObject == null)
		{
			gameObject = this.gc.tileInfo.IsOverlappingObjectSprite(this.buildSelectionBoxTr[spriteNum].position, "ObjectRealSprite", "Any");
			if (gameObject != null)
			{
				gameObject = gameObject.GetComponent<ObjectSprite>().objectReal.go;
			}
		}
		if (gameObject == null)
		{
			gameObject = this.gc.tileInfo.IsOverlappingObject(cursorPos, "ObjectReal", "Any");
		}
		if (gameObject == null)
		{
			gameObject = this.gc.tileInfo.IsOverlappingObjectSprite(cursorPos, "ObjectRealSprite", "Any");
			if (gameObject != null)
			{
				gameObject = gameObject.GetComponent<ObjectSprite>().objectReal.go;
			}
		}
		return gameObject;
	}

	private void Update()
	{
	}
}
