using System;
using System.Collections.Generic;
using UnityEngine;

public class ChunkLoadBasic : MonoBehaviour
{
	public static ChunkLoadBasic chunkLoadBasic;

	public List<ChunkData> chunkListBasic = new List<ChunkData>();

	public List<ChunkData> chunkListBasic2 = new List<ChunkData>();

	public List<ChunkData> chunkListBasicTemp = new List<ChunkData>();

	public GameObject homeBase;

	public GameObject tutorialLevel;

	public GameObject holeChunk;

	public GameController gc;

	public void RealAwake()
	{
		this.gc = GameController.gameController;
		if (ChunkLoadBasic.chunkLoadBasic != this && ChunkLoadBasic.chunkLoadBasic != null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		ChunkLoadBasic.chunkLoadBasic = this;
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	public void SaveAllChunks()
	{
		base.GetComponent<ReadChunks>().SaveAllChunksInPrefab();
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
		for (int j = 0; j < this.chunkListBasic.Count; j++)
		{
			list2.Add(this.chunkListBasic[j].chunkName);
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
