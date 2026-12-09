using System;
using System.Collections;
using UnityEngine;

public class SpawnerLight : Spawner
{
	public int lightSize;

	public int lightSizeMedX;

	public int lightSizeMedY;

	public bool onlyFull;

	public bool onlyMed;

	protected override void Awake()
	{
		base.Awake();
		this.spawnerType = "Light";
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

	public override void spawn(string lightRealName)
	{
		if ((this.gc.lightingType == "Med" && this.onlyFull) || (this.gc.lightingType == "Full" && this.onlyMed))
		{
			this.spawned = true;
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		Chunk chunk = base.transform.parent.GetComponent<Chunk>();
		if (chunk == null)
		{
			chunk = base.transform.parent.transform.parent.GetComponent<Chunk>();
		}
		Vector3 vector = new Vector3(base.transform.position.x, base.transform.position.y, -0.5f);
		if (this.gc.lightingType == "Med" && this.lightSizeMedX != 0 && this.lightSizeMedY != 0)
		{
			string text = "N";
			if (chunk.chunkDirX == "Reverse" && !this.skipRotations && text != null)
			{
				if (!(text == "N"))
				{
					if (!(text == "S"))
					{
						if (!(text == "E"))
						{
							if (text == "W")
							{
								text = "E";
							}
						}
						else
						{
							text = "W";
						}
					}
					else
					{
						text = "S";
					}
				}
				else
				{
					text = "N";
				}
			}
			if (chunk.chunkDirY == "Reverse" && !this.skipRotations && text != null)
			{
				if (!(text == "N"))
				{
					if (!(text == "S"))
					{
						if (!(text == "E"))
						{
							if (text == "W")
							{
								text = "W";
							}
						}
						else
						{
							text = "E";
						}
					}
					else
					{
						text = "N";
					}
				}
				else
				{
					text = "S";
				}
			}
			if (chunk.chunkRotate == 1 && !this.skipRotations && text != null)
			{
				if (!(text == "N"))
				{
					if (!(text == "S"))
					{
						if (!(text == "E"))
						{
							if (text == "W")
							{
								text = "S";
							}
						}
						else
						{
							text = "N";
						}
					}
					else
					{
						text = "E";
					}
				}
				else
				{
					text = "W";
				}
			}
			if (text == "E" || text == "W")
			{
				int num = this.lightSizeMedX;
				this.lightSizeMedX = this.lightSizeMedY;
				this.lightSizeMedY = num;
			}
		}
		if (false)
		{
			this.objectRealPrefab = this.gr.objectPrefabDic["LightObject"];
			GameObject gameObject = this.gc.poolsScene.SpawnObjectReal("LightObject", this.objectRealPrefab, vector);
			ObjectReal component = gameObject.GetComponent<ObjectReal>();
			gameObject.name = "LightObject (" + component.UID.ToString() + ")";
			component.objectName = "LightObject";
			component.startingChunk = this.startingChunk;
			component.startingChunkReal = chunk;
			component.GetComponent<LightObject>().lightColor = lightRealName;
			component.GetComponent<LightObject>().lightSize = this.lightSize;
			component.GetComponent<LightObject>().lightSizeMedX = this.lightSizeMedX;
			component.GetComponent<LightObject>().lightSizeMedY = this.lightSizeMedY;
		}
		else if (this.gc.lightingType == "Full" || this.gc.lightingType == "Med")
		{
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.lightReal2Prefab, vector, Quaternion.Euler(0f, 0f, 0f));
			LightReal component2 = gameObject2.GetComponent<LightReal>();
			this.gc.spawnerMain.SetLightRealDetails(component2, gameObject2, this.startingChunk, chunk, this.lightSize, this.lightSizeMedX, this.lightSizeMedY, lightRealName);
		}
		bool multiplayerMode = this.gc.multiplayerMode;
		this.spawned = true;
		global::UnityEngine.Object.Destroy(base.gameObject);
	}
}
