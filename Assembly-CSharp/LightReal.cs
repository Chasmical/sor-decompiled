using System;
using System.Collections;
using Light2D;
using UnityEngine;

public class LightReal : MonoBehaviour
{
	public GameController gc;

	public Transform tr;

	public GameObject go;

	public Agent playerAgent;

	public Agent playerAgent2;

	public Agent playerAgent3;

	public Agent playerAgent4;

	public Light myLight;

	public MeshRenderer myMeshRenderer;

	public int lightRange;

	public int lightRealID;

	public LightSprite fancyLight;

	public GameObject fancyLightGo;

	public Sprite pointLightSpecial;

	public int startingChunk;

	public Chunk startingChunkReal;

	public Color lightReal2Color;

	public int lightSize;

	public int lightSizeMedX;

	public int lightSizeMedY;

	public Color originalColor;

	public Vector2 curPosition;

	public float curPosX;

	public float curPosY;

	public bool agentLight;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.go = base.gameObject;
		this.tr = base.transform;
		this.playerAgent = this.gc.playerAgent;
		this.playerAgent2 = this.gc.playerAgent2;
		this.playerAgent3 = this.gc.playerAgent3;
		this.playerAgent4 = this.gc.playerAgent4;
		this.myLight = base.GetComponent<Light>();
		this.myMeshRenderer = base.GetComponent<MeshRenderer>();
		this.lightRealID = this.gc.lightRealCount++;
		try
		{
			this.fancyLight = this.tr.GetComponentInChildren<LightSprite>();
			this.fancyLightGo = this.fancyLight.gameObject;
		}
		catch
		{
		}
		this.lightReal2Color = Color.black;
		this.lightSize = -1;
	}

	private void Start()
	{
		if (this.lightReal2Color != Color.black)
		{
			this.fancyLight.Color = this.lightReal2Color;
		}
		if (this.gc.lightingType == "Med")
		{
			if (this.lightSizeMedX == 0 && this.lightSizeMedY == 0)
			{
				if (this.gc.tileInfo.IsIndoors(this.tr.position))
				{
					string text = string.Empty;
					if (this.startingChunkReal != null)
					{
						text = this.startingChunkReal.description;
					}
					if (text == "Greenhouse")
					{
						if (this.lightSize == 2)
						{
							this.tr.localScale = new Vector3(9f, 9f, 1f);
						}
						else if (this.lightSize == 1)
						{
							this.tr.localScale = new Vector3(6f, 6f, 1f);
						}
						else
						{
							this.tr.localScale = new Vector3((float)(this.lightSize * 4), (float)(this.lightSize * 4), 1f);
						}
					}
					else if (this.lightSize == 2)
					{
						this.tr.localScale = new Vector3(7f, 7f, 1f);
					}
					else if (this.lightSize == 1)
					{
						this.tr.localScale = new Vector3(4f, 4f, 1f);
					}
					else
					{
						this.tr.localScale = new Vector3((float)(this.lightSize * 3), (float)(this.lightSize * 3), 1f);
					}
				}
				else if (this.lightSize != -1)
				{
					this.tr.localScale = new Vector3((float)(this.lightSize * 6), (float)(this.lightSize * 6), 1f);
				}
			}
			else
			{
				this.tr.localScale = new Vector3((float)this.lightSizeMedX, (float)this.lightSizeMedY, 1f);
			}
		}
		else if (this.lightSize != -1)
		{
			this.tr.localScale = new Vector3((float)(this.lightSize * 6), (float)(this.lightSize * 6), 1f);
		}
		if (!this.agentLight)
		{
			this.gc.lightRealsList.Add(this);
		}
	}

	private void OnDestroy()
	{
		this.gc.lightRealsList.Remove(this);
	}

	private IEnumerator LightUpWhenClose()
	{
		do
		{
			if (Vector2.Distance(this.tr.position, this.playerAgent.tr.position) > 15f)
			{
				this.myMeshRenderer.enabled = false;
			}
			else
			{
				this.myMeshRenderer.enabled = true;
			}
			yield return new WaitForSeconds(0.2f);
		}
		while (this.playerAgent != null);
		yield break;
	}
}
