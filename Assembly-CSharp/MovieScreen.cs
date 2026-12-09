using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovieScreen : ObjectReal
{
	public bool doAnimate;

	public int animateSpriteID;

	public int animateSpriteID2;

	public bool isFirstAnimator;

	public static float movieScreenAnimationCountdown;

	public static bool movieScreenAnimationCountedDown;

	private int animationFrame;

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.shiftAmountEW = 0.4f;
		this.shiftAmountN = 0.68f;
		this.shiftAmountS = 0.12f;
		base.interactable = false;
		base.noLight = true;
		base.damageAccumulates = false;
		base.fireProof = true;
		this.noInterest = true;
		this.attachedToWall = true;
		base.cantMakeFollowersAttack = true;
		this.mouseable = false;
		this.bulletsCanPass = true;
		this.meleeCanPass = true;
		this.noWreckage = true;
		this.objectCollider.enabled = false;
		this.noInterest = true;
		base.damageThreshold = 30;
		this.hasUpdate = true;
		this.hasLateUpdate = true;
		this.animates = true;
		this.doAnimate = true;
		this.isMovieScreen = true;
		this.powerBoxShutDown = true;
		this.ambientAudio = "MovieScreen";
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.doAnimate = false;
		this.animateSpriteID = 0;
		this.animateSpriteID2 = 0;
		this.isFirstAnimator = false;
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
	}

	protected override void Start()
	{
		base.Start();
		base.StartCoroutine(this.StartLate());
	}

	private IEnumerator StartLate()
	{
		if (this.gc.streamingWorld)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else
		{
			while (!this.gc.loadLevel.startedSetupMore)
			{
				yield return null;
			}
		}
		if (this.gc.serverPlayer)
		{
			this.SetMovieScreenSprite();
		}
		else
		{
			this.SetMovieScreenSpriteClient();
		}
		bool firstScreen = true;
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			if (this.gc.objectRealList[i].isMovieScreen && this.gc.objectRealList[i])
			{
				MovieScreen movieScreen = (MovieScreen)this.gc.objectRealList[i];
				if (movieScreen.isFirstAnimator)
				{
					firstScreen = false;
					break;
				}
			}
		}
		if (firstScreen)
		{
			this.isFirstAnimator = true;
			base.StartCoroutine(base.WaitToStartAmbientAudio());
		}
		yield break;
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (base.functional)
		{
			base.functional = false;
			this.gc.audioHandler.StopSoundsOnDeath(this);
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (agent.startingChunk == base.startingChunk && agent.defaultGoalCode == goalType.Sit)
				{
					agent.SetDefaultGoal("WanderFar");
				}
			}
		}
	}

	private IEnumerator SetMovieScreenDelay()
	{
		if (this.gc.streamingWorld)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else
		{
			while (!this.gc.loadLevel.startedSetupMore4)
			{
				yield return null;
			}
		}
		this.SetMovieScreenSprite();
		yield break;
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public void SetMovieScreenSprite()
	{
		if (this.gc.tileInfo.IsOverlappingObjectSprite(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y), "ObjectRealSprite", "MovieScreen") && this.gc.tileInfo.IsOverlappingObjectSprite(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y), "ObjectRealSprite", "MovieScreen"))
		{
			base.SetObjectSprite("MovieScreenEW");
			if (!this.gc.streamingWorld)
			{
				this.objectCollider.offset = new Vector2(0f, 0.02f);
				this.objectCollider.size = new Vector2(0.64f, 0.12f);
			}
			this.animateSpriteID = this.spr.GetSpriteIdByName("MovieScreenEW");
			this.animateSpriteID2 = this.spr.GetSpriteIdByName("MovieScreenEW2");
		}
		else if (this.gc.tileInfo.IsOverlappingObjectSprite(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "ObjectRealSprite", "MovieScreen") && this.gc.tileInfo.IsOverlappingObjectSprite(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "ObjectRealSprite", "MovieScreen"))
		{
			base.SetObjectSprite("MovieScreenNS");
			if (!this.gc.streamingWorld)
			{
				this.objectCollider.offset = new Vector2(0f, 0f);
				this.objectCollider.size = new Vector2(0.36f, 0.64f);
			}
			this.animateSpriteID = this.spr.GetSpriteIdByName("MovieScreenNS");
			this.animateSpriteID2 = this.spr.GetSpriteIdByName("MovieScreenNS2");
		}
		else if (this.gc.tileInfo.IsOverlappingObjectSprite(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y), "ObjectRealSprite", "MovieScreen"))
		{
			base.SetObjectSprite("MovieScreenEWEndW");
			if (!this.gc.streamingWorld)
			{
				this.objectCollider.offset = new Vector2(0f, 0.02f);
				this.objectCollider.size = new Vector2(0.64f, 0.12f);
			}
			this.animateSpriteID = this.spr.GetSpriteIdByName("MovieScreenEWEndW");
			this.animateSpriteID2 = this.spr.GetSpriteIdByName("MovieScreenEWEndW2");
		}
		else if (this.gc.tileInfo.IsOverlappingObjectSprite(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y), "ObjectRealSprite", "MovieScreen"))
		{
			base.SetObjectSprite("MovieScreenEWEndE");
			if (!this.gc.streamingWorld)
			{
				this.objectCollider.offset = new Vector2(0f, 0.02f);
				this.objectCollider.size = new Vector2(0.64f, 0.12f);
			}
			this.animateSpriteID = this.spr.GetSpriteIdByName("MovieScreenEWEndE");
			this.animateSpriteID2 = this.spr.GetSpriteIdByName("MovieScreenEWEndE2");
		}
		else if (this.gc.tileInfo.IsOverlappingObjectSprite(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "ObjectRealSprite", "MovieScreen"))
		{
			base.SetObjectSprite("MovieScreenNSEndS");
			if (!this.gc.streamingWorld)
			{
				this.objectCollider.offset = new Vector2(0f, 0.12f);
				this.objectCollider.size = new Vector2(0.36f, 0.32f);
			}
			this.animateSpriteID = this.spr.GetSpriteIdByName("MovieScreenNSEndS");
			this.animateSpriteID2 = this.spr.GetSpriteIdByName("MovieScreenNSEndS2");
		}
		else if (this.gc.tileInfo.IsOverlappingObjectSprite(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "ObjectRealSprite", "MovieScreen"))
		{
			base.SetObjectSprite("MovieScreenNSEndN");
			if (!this.gc.streamingWorld)
			{
				this.objectCollider.offset = new Vector2(0f, -0.1f);
				this.objectCollider.size = new Vector2(0.36f, 0.36f);
			}
			this.animateSpriteID = this.spr.GetSpriteIdByName("MovieScreenNSEndN");
			this.animateSpriteID2 = this.spr.GetSpriteIdByName("MovieScreenNSEndN2");
		}
		if (!this.gc.streamingWorld)
		{
			base.startingBoxColliderOffset = this.objectCollider.offset;
			base.startingBoxColliderSize = this.objectCollider.size;
		}
	}

	public void SetMovieScreenSpriteClient()
	{
		if (base.startingObjectSprite == "MovieScreenEW")
		{
			this.animateSpriteID = this.spr.GetSpriteIdByName("MovieScreenEW");
			this.animateSpriteID2 = this.spr.GetSpriteIdByName("MovieScreenEW2");
		}
		else if (base.startingObjectSprite == "MovieScreenNS")
		{
			this.animateSpriteID = this.spr.GetSpriteIdByName("MovieScreenNS");
			this.animateSpriteID2 = this.spr.GetSpriteIdByName("MovieScreenNS2");
		}
		else if (base.startingObjectSprite == "MovieScreenEWEndW")
		{
			this.animateSpriteID = this.spr.GetSpriteIdByName("MovieScreenEWEndW");
			this.animateSpriteID2 = this.spr.GetSpriteIdByName("MovieScreenEWEndW2");
		}
		else if (base.startingObjectSprite == "MovieScreenEWEndE")
		{
			this.animateSpriteID = this.spr.GetSpriteIdByName("MovieScreenEWEndE");
			this.animateSpriteID2 = this.spr.GetSpriteIdByName("MovieScreenEWEndE2");
		}
		else if (base.startingObjectSprite == "MovieScreenNSEndS")
		{
			this.animateSpriteID = this.spr.GetSpriteIdByName("MovieScreenNSEndS");
			this.animateSpriteID2 = this.spr.GetSpriteIdByName("MovieScreenNSEndS2");
		}
		else if (base.startingObjectSprite == "MovieScreenNSEndN")
		{
			this.animateSpriteID = this.spr.GetSpriteIdByName("MovieScreenNSEndN");
			this.animateSpriteID2 = this.spr.GetSpriteIdByName("MovieScreenNSEndN2");
		}
	}

	public override void DestroyMe3()
	{
	}

	public void AnimationSequence()
	{
		if (!this.destroying && this.activeObject && !this.notInOriginalLocation && this.spawnedShadow && this.onCamera && !MovieScreen.movieScreenAnimationCountedDown)
		{
			MovieScreen.movieScreenAnimationCountdown -= Time.deltaTime;
			MovieScreen.movieScreenAnimationCountedDown = true;
			if (MovieScreen.movieScreenAnimationCountdown <= 0f)
			{
				if (this.animationFrame == 0 && base.functional)
				{
					this.animationFrame = 1;
				}
				else
				{
					this.animationFrame = 0;
				}
				MovieScreen.movieScreenAnimationCountdown = 0.1f;
				List<ObjectReal> objectRealList = this.gc.objectRealList;
				for (int i = 0; i < objectRealList.Count; i++)
				{
					ObjectReal objectReal = objectRealList[i];
					if (objectReal.isMovieScreen && objectReal.functional)
					{
						MovieScreen movieScreen = (MovieScreen)objectReal;
						if (this.animationFrame == 1)
						{
							objectReal.ChangeSpriteByID(movieScreen.animateSpriteID);
						}
						else
						{
							objectReal.ChangeSpriteByID(movieScreen.animateSpriteID2);
						}
					}
				}
			}
		}
	}

	public override void ObjectUpdate()
	{
		if (this.doAnimate)
		{
			this.AnimationSequence();
		}
	}

	public override void ObjectLateUpdate()
	{
		base.ObjectLateUpdate();
		MovieScreen.movieScreenAnimationCountedDown = false;
	}
}
