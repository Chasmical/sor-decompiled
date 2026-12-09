using System;
using System.Collections.Generic;
using UnityEngine;

namespace Light2D.Examples
{
	public class BlockSetProfile : ScriptableObject
	{
		public float FirstNoiseScale = 0.02f;

		public float SecondNoiseScale = 0.2f;

		public float SecondNoiseMul = 0.075f;

		public List<BlockSetProfile.BlockInfo> BlockInfos = new List<BlockSetProfile.BlockInfo>();

		public enum BlockType
		{
			Empty,
			BackgroundWall,
			CollidingWall
		}

		[Serializable]
		public class BlockInfo
		{
			public string Name;

			public float MinNoise;

			public float MaxNoise;

			public BlockSetProfile.BlockType BlockType;

			public int Weight = 1;

			public Color LightEmission = new Color(0f, 0f, 0f, 0f);

			public Color LightAbsorption = new Color(0f, 0f, 0f, 0f);

			public float AditionalObjectProbability;

			public GameObject AditionalObjectPrefab;

			public Sprite[] SpriteInfo = new Sprite[0];
		}
	}
}
