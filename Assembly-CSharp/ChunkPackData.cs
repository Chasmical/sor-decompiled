using System;
using System.Collections.Generic;
using Steamworks;

[Serializable]
public class ChunkPackData
{
	public string chunkPackName;

	public string chunkPackDescription;

	public List<ChunkData> chunkList = new List<ChunkData>();

	public PublishedFileId_t publishedFileID;

	public string publishedFileName;

	public int versionNum;
}
