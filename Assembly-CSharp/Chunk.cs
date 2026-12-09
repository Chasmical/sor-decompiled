using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Chunk : MonoBehaviour
{
	public int shape;

	public string challenge = string.Empty;

	public string description = string.Empty;

	public string functionType = string.Empty;

	public int chunkID;

	public int sector;

	public int chunkX;

	public int chunkY;

	public string chunkSize = "Normal";

	public string chunkDirX = "Normal";

	public string chunkDirY = "Normal";

	public int chunkRotate;

	public List<PlayfieldObject> importantObjects = new List<PlayfieldObject>();

	public int giveQuest;

	public bool quested;

	public string specificQuest;

	public Quest finalQuest;

	public bool chestAdded;

	public bool userCreated;

	public int difficultyLevel;

	public GameObject chunkLeash1;

	public GameObject chunkLeash2;

	public GameObject chunkLeash3;

	public GameObject chunkLeash4;

	public Vector2 chunkLeash1Tr;

	public Vector2 chunkLeash2Tr;

	public Vector2 chunkLeash3Tr;

	public Vector2 chunkLeash4Tr;

	public float chunkEdgeE;

	public float chunkEdgeW;

	public float chunkEdgeN;

	public float chunkEdgeS;

	public Vector2 chunkPos;

	public Vector2 worldChunkPos;

	public List<SpawnerBasic> spawnerList;

	public List<SpawnerBasic> wallList;

	public List<SpawnerBasic> floorList;

	public List<SpawnerBasic> objectList;

	public List<SpawnerBasic> agentList;

	public List<SpawnerBasic> itemList;

	public List<SpawnerBasic> lightList;

	public List<SpawnerBasic> patrolPointList;

	public List<SaveCharacterData> customCharacterList;

	public List<GameObject> wallsListReal;

	public bool streamingLoaded;

	public bool streamingLoaded2;

	private void Start()
	{
	}

	public void SaveChunk()
	{
		GameObject.Find("ChunkLoadBasic").GetComponent<ReadChunks>().ReadChunk(this);
		Debug.LogError("SAVE");
	}
}
