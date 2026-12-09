using System;
using System.Collections.Generic;
using UnityEngine;

public class ChunkLoad : MonoBehaviour
{
	public static ChunkLoad chunkLoad;

	public List<GameObject> chunkList = new List<GameObject>();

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
}
