using System;
using System.Collections.Generic;
using UnityEngine;

public class ChunkLoad : MonoBehaviour
{
	public static ChunkLoad chunkLoad;

	public List<GameObject> chunkList = new List<GameObject>();

	public List<ChunkData> chunkListBasic = new List<ChunkData>();

	public GameObject homeBase;

	public GameObject tutorialLevel;

	public GameObject holeChunk;

	public GameController gc;

	private void Awake()
	{
		this.gc = GameController.gameController;
		if (ChunkLoad.chunkLoad != this && ChunkLoad.chunkLoad != null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		ChunkLoad.chunkLoad = this;
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		if (this.gc.holeLevel)
		{
			this.chunkList.Add(Resources.Load<GameObject>("HoleChunk"));
			this.chunkList[this.chunkList.Count - 1].GetComponent<Chunk>().description = "Generic";
		}
	}

	private void Start()
	{
	}

	public void SaveAllChunks()
	{
		GameObject.Find("ChunkLoad").GetComponent<ReadChunks>().SaveAllChunksInPrefab();
		Debug.LogError("SAVE ALL");
	}

	public void FindDiscrepancies()
	{
		ChunkLoad component = GameObject.Find("ChunkLoad").GetComponent<ChunkLoad>();
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		for (int i = 0; i < component.chunkList.Count; i++)
		{
			if (list.Contains(component.chunkList[i].name))
			{
				Debug.LogError("Included twice: " + component.chunkList[i].name);
			}
			else
			{
				list.Add(component.chunkList[i].name);
			}
		}
		for (int j = 0; j < component.chunkListBasic.Count; j++)
		{
			list2.Add(component.chunkListBasic[j].chunkName);
		}
		for (int k = 0; k < list.Count; k++)
		{
			if (!list2.Contains(list[k]))
			{
				list3.Add(list[k]);
			}
		}
		if (list3.Count == 0)
		{
			Debug.LogError("No discrepancies!");
		}
		else
		{
			for (int l = 0; l < list3.Count; l++)
			{
				Debug.LogError(list3[l]);
			}
		}
	}
}
