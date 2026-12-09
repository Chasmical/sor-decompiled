using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class StateIndicator : MonoBehaviour
{
	private GameController gc;

	public GameObject go;

	public GameResources gr;

	public PlayfieldObject playfieldObject;

	public tk2dSprite spr;

	public SpriteRenderer spriteRenderer;

	public MeshRenderer meshRenderer;

	public Image image;

	public Animator animator;

	public Animation myAnimation;

	public Transform tr;

	public Canvas canvas;

	public CanvasGroup canvasGroup;

	public Sprite startBattleSpr;

	public Sprite searchSpr;

	public Sprite fleeSpr;

	public Sprite sleepSpr;

	public Sprite musicNotesSpr;

	public Sprite highVolumeSpr;

	public Sprite werewolfAwarenessSpr;

	public string curAnim = "NoAnim";

	public string prevAnim;

	public bool setSearchToNoAnim;

	public bool setupStateIndicator;

	public GameObject dizzyStars1;

	public GameObject dizzyStars2;

	public ParticleEffect particleEffect;

	public bool useDizzyStars;

	public bool useElectrocuted;

	public bool fakeActive;

	public bool previouslyOnCamera;

	public bool hasSetParent;

	public bool rogueVision;

	private bool awoken;

	private bool doTempAwake;

	private void Awake()
	{
		if (!this.awoken)
		{
			this.RealAwake();
		}
	}

	public void RealAwake()
	{
		if (this.awoken)
		{
			return;
		}
		this.awoken = true;
		this.go = base.gameObject;
		this.SetupStateIndicator();
		this.TempAwake();
	}

	public void TempAwake()
	{
		if (!this.gc.loadComplete)
		{
			this.doTempAwake = true;
			this.go.SetActive(true);
			base.StartCoroutine(this.TempAwake2());
		}
	}

	private IEnumerator TempAwake2()
	{
		yield return null;
		this.go.SetActive(false);
		this.doTempAwake = false;
		yield break;
	}

	public void DoEnable()
	{
		this.previouslyOnCamera = false;
		this.rogueVision = false;
		if (!this.setupStateIndicator)
		{
			this.canvasGroup = base.GetComponent<CanvasGroup>();
		}
		this.canvasGroup.alpha = 1f;
		bool flag = this.doTempAwake;
	}

	private void OnDisable()
	{
	}

	public void FakeSetActive()
	{
		this.fakeActive = true;
		this.DoEnable();
	}

	public void FakeSetInactive()
	{
		this.fakeActive = false;
		this.OnDisable();
	}

	public void SetupStateIndicator()
	{
		if (!this.setupStateIndicator)
		{
			this.gc = GameController.gameController;
			this.gr = this.gc.gameResources;
			this.animator = base.GetComponent<Animator>();
			this.startBattleSpr = this.gr.stateIndicators[1];
			this.searchSpr = this.gr.stateIndicators[4];
			this.fleeSpr = this.gr.stateIndicators[5];
			this.sleepSpr = this.gr.stateIndicators[6];
			this.musicNotesSpr = this.gr.stateIndicators[8];
			this.highVolumeSpr = this.gr.stateIndicators[7];
			this.werewolfAwarenessSpr = this.gr.stateIndicators[9];
			this.tr = base.transform;
			this.image = base.transform.GetChild(0).GetComponent<Image>();
			this.canvasGroup = base.GetComponent<CanvasGroup>();
			this.image.enabled = false;
			this.setupStateIndicator = true;
		}
	}

	public void PlayAnim(string myAnim)
	{
		if (this.setSearchToNoAnim)
		{
			if (myAnim != "Search")
			{
				this.setSearchToNoAnim = false;
			}
			if (this.curAnim == "Search")
			{
				myAnim = "NoAnim";
			}
		}
		if (this.playfieldObject != null)
		{
			if (this.playfieldObject.onCamera)
			{
				this.image.enabled = true;
			}
			else
			{
				this.image.enabled = false;
			}
		}
		else
		{
			this.image.enabled = true;
		}
		this.animator.Play("NoAnim", -1, 0f);
		this.curAnim = myAnim;
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				if (myAnim != "WerewolfAwareness")
				{
					this.playfieldObject.objectMultPlayfield.SpawnStateIndicator(myAnim);
				}
			}
			else if (myAnim == "NoAnim")
			{
				this.StateIndicatorOff();
				return;
			}
		}
		if (myAnim != "NoAnim" && myAnim != "" && !base.gameObject.activeSelf)
		{
			base.gameObject.SetActive(true);
		}
		this.useDizzyStars = false;
		this.useElectrocuted = false;
		this.particleEffect = null;
		if (myAnim != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(myAnim);
			if (num <= 2054821890U)
			{
				if (num <= 799419560U)
				{
					if (num != 43094083U)
					{
						if (num != 240024604U)
						{
							if (num == 799419560U)
							{
								if (myAnim == "Sleep")
								{
									this.image.sprite = this.sleepSpr;
									this.image.color = Color.white;
									this.animator.speed = 1f;
									this.animator.Play("SleepZAnim", -1, 0f);
								}
							}
						}
						else if (myAnim == "Electrocuted")
						{
							this.useElectrocuted = true;
							Agent component = this.playfieldObject.GetComponent<Agent>();
							this.particleEffect = component.SpawnParticleEffect("Electrocution", new Vector3(component.tr.position.x, component.tr.position.y + 0.1f, component.tr.position.z)).GetComponent<ParticleEffect>();
						}
					}
					else if (myAnim == "NoAnim")
					{
						this.animator.Play("NoAnim", -1, 0f);
					}
				}
				else if (num <= 1694210425U)
				{
					if (num != 1611542561U)
					{
						if (num == 1694210425U)
						{
							if (myAnim == "WerewolfAwareness")
							{
								this.image.sprite = this.werewolfAwarenessSpr;
								this.image.color = Color.white;
								this.animator.speed = 2f;
								this.animator.Play("HighVolume", -1, 0f);
							}
						}
					}
					else if (myAnim == "Flee")
					{
						this.image.sprite = this.fleeSpr;
						this.image.color = Color.white;
						this.animator.speed = 4f;
						this.animator.Play("Flee", -1, 0f);
					}
				}
				else if (num != 2051501906U)
				{
					if (num == 2054821890U)
					{
						if (myAnim == "DizzyStars")
						{
							this.useDizzyStars = true;
							this.dizzyStars1 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.dizzyStarsPrefab, this.tr.position, Quaternion.Euler(0f, 0f, 0f), this.tr);
							this.dizzyStars1.transform.localScale = Vector3.one;
							this.dizzyStars1.transform.localPosition = new Vector3(0f, -40f, 0f);
							this.dizzyStars1.transform.GetChild(0).localPosition = new Vector3(30f, 0f, 0f);
							this.dizzyStars1.transform.GetChild(1).localPosition = new Vector3(-30f, 0f, 0f);
							this.dizzyStars1.GetComponent<Animator>().Play("DizzyStars", -1, 0f);
							this.dizzyStars2 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.dizzyStarsPrefab, this.tr.position, Quaternion.Euler(0f, 0f, 0f), this.tr);
							this.dizzyStars2.transform.localScale = Vector3.one;
							this.dizzyStars2.transform.localPosition = new Vector3(0f, -40f, 0f);
							this.dizzyStars2.GetComponent<Animator>().Play("DizzyStars", -1, 0.25f);
							this.dizzyStars2.transform.GetChild(0).localPosition = new Vector3(0f, 10f, 0f);
							this.dizzyStars2.transform.GetChild(1).localPosition = new Vector3(0f, -10f, 0f);
							this.image.enabled = true;
						}
					}
				}
				else if (myAnim == "DizzyBStarsHigh")
				{
					this.useDizzyStars = true;
					this.dizzyStars1 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.dizzyBStarsPrefab, this.tr.position, Quaternion.Euler(0f, 0f, 0f), this.tr);
					this.dizzyStars1.transform.localScale = Vector3.one;
					this.dizzyStars1.transform.localPosition = new Vector3(0f, -10f, 0f);
					this.dizzyStars1.GetComponent<Animator>().Play("DizzyStars", -1, 0f);
					this.dizzyStars1.transform.GetChild(0).localPosition = new Vector3(30f, 0f, 0f);
					this.dizzyStars1.transform.GetChild(1).localPosition = new Vector3(-30f, 0f, 0f);
					this.dizzyStars2 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.dizzyBStarsPrefab, this.tr.position, Quaternion.Euler(0f, 0f, 0f), this.tr);
					this.dizzyStars2.transform.localScale = Vector3.one;
					this.dizzyStars2.transform.localPosition = new Vector3(0f, -10f, 0f);
					this.dizzyStars2.GetComponent<Animator>().Play("DizzyStars", -1, 0.25f);
					this.dizzyStars2.transform.GetChild(0).localPosition = new Vector3(0f, 10f, 0f);
					this.dizzyStars2.transform.GetChild(1).localPosition = new Vector3(0f, -10f, 0f);
					this.image.enabled = true;
				}
			}
			else if (num <= 3326517961U)
			{
				if (num <= 2625765247U)
				{
					if (num != 2215021944U)
					{
						if (num == 2625765247U)
						{
							if (myAnim == "SearchStatic")
							{
								this.image.sprite = this.searchSpr;
								this.image.color = Color.white;
								this.animator.speed = 2f;
								this.animator.Play("SearchStatic", -1, 0f);
							}
						}
					}
					else if (myAnim == "HighVolumeRepeating")
					{
						this.image.sprite = this.highVolumeSpr;
						this.image.color = Color.white;
						this.animator.speed = 2f;
						this.animator.Play("HighVolumeRepeating", -1, 0f);
					}
				}
				else if (num != 2989652141U)
				{
					if (num == 3326517961U)
					{
						if (myAnim == "Search")
						{
							this.image.sprite = this.searchSpr;
							this.image.color = Color.white;
							this.animator.speed = 2f;
							this.animator.Play("Search", -1, 0f);
						}
					}
				}
				else if (myAnim == "StartBattle")
				{
					this.image.sprite = this.startBattleSpr;
					this.image.color = Color.white;
					this.animator.speed = 2f;
					this.animator.Play("StartBattle", -1, 0f);
				}
			}
			else if (num <= 3554834743U)
			{
				if (num != 3492573993U)
				{
					if (num == 3554834743U)
					{
						if (myAnim == "HighVolume")
						{
							this.image.sprite = this.highVolumeSpr;
							this.image.color = Color.white;
							this.animator.speed = 2f;
							this.animator.Play("HighVolume", -1, 0f);
						}
					}
				}
				else if (myAnim == "MusicNotes")
				{
					this.image.sprite = this.musicNotesSpr;
					this.image.color = Color.white;
					this.animator.speed = 2f;
					this.animator.Play("SleepZAnim", -1, 0f);
				}
			}
			else if (num != 3796119898U)
			{
				if (num == 4037205450U)
				{
					if (myAnim == "DizzyBStars")
					{
						this.useDizzyStars = true;
						this.dizzyStars1 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.dizzyBStarsPrefab, this.tr.position, Quaternion.Euler(0f, 0f, 0f), this.tr);
						this.dizzyStars1.transform.localScale = Vector3.one;
						this.dizzyStars1.transform.localPosition = new Vector3(0f, -40f, 0f);
						this.dizzyStars1.GetComponent<Animator>().Play("DizzyStars", -1, 0f);
						this.dizzyStars1.transform.GetChild(0).localPosition = new Vector3(30f, 0f, 0f);
						this.dizzyStars1.transform.GetChild(1).localPosition = new Vector3(-30f, 0f, 0f);
						this.dizzyStars2 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.dizzyBStarsPrefab, this.tr.position, Quaternion.Euler(0f, 0f, 0f), this.tr);
						this.dizzyStars2.transform.localScale = Vector3.one;
						this.dizzyStars2.transform.localPosition = new Vector3(0f, -40f, 0f);
						this.dizzyStars2.GetComponent<Animator>().Play("DizzyStars", -1, 0.25f);
						this.dizzyStars2.transform.GetChild(0).localPosition = new Vector3(0f, 10f, 0f);
						this.dizzyStars2.transform.GetChild(1).localPosition = new Vector3(0f, -10f, 0f);
						this.image.enabled = true;
					}
				}
			}
			else if (myAnim == "DizzyStarsHigh")
			{
				this.useDizzyStars = true;
				this.dizzyStars1 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.dizzyStarsPrefab, this.tr.position, Quaternion.Euler(0f, 0f, 0f), this.tr);
				this.dizzyStars1.transform.localScale = Vector3.one;
				this.dizzyStars1.transform.localPosition = new Vector3(0f, -10f, 0f);
				this.dizzyStars1.GetComponent<Animator>().Play("DizzyStars", -1, 0f);
				this.dizzyStars1.transform.GetChild(0).localPosition = new Vector3(30f, 0f, 0f);
				this.dizzyStars1.transform.GetChild(1).localPosition = new Vector3(-30f, 0f, 0f);
				this.dizzyStars2 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.dizzyStarsPrefab, this.tr.position, Quaternion.Euler(0f, 0f, 0f), this.tr);
				this.dizzyStars2.transform.localScale = Vector3.one;
				this.dizzyStars2.transform.localPosition = new Vector3(0f, -10f, 0f);
				this.dizzyStars2.GetComponent<Animator>().Play("DizzyStars", -1, 0.25f);
				this.dizzyStars2.transform.GetChild(0).localPosition = new Vector3(0f, 10f, 0f);
				this.dizzyStars2.transform.GetChild(1).localPosition = new Vector3(0f, -10f, 0f);
				this.image.enabled = true;
			}
		}
		if (this.gc.challenges.Contains("RogueVision") && this.playfieldObject != null && this.playfieldObject.playfieldObjectAgent != null && this.curAnim != "NoAnim" && this.curAnim != "" && this.curAnim != "Sleep" && this.curAnim != "StartBattle")
		{
			this.rogueVision = true;
			this.RogueVisionCheck();
		}
	}

	public void StateIndicatorDisappear()
	{
		if (this.dizzyStars1 != null)
		{
			this.dizzyStars1.GetComponent<CanvasGroup>().alpha = 0f;
		}
		if (this.dizzyStars2 != null)
		{
			this.dizzyStars2.GetComponent<CanvasGroup>().alpha = 0f;
		}
	}

	public void StateIndicatorReappear()
	{
		if (this.dizzyStars1 != null)
		{
			this.dizzyStars1.GetComponent<CanvasGroup>().alpha = 1f;
		}
		if (this.dizzyStars2 != null)
		{
			this.dizzyStars2.GetComponent<CanvasGroup>().alpha = 1f;
		}
	}

	public IEnumerator Wait1Second()
	{
		yield return new WaitForSeconds(1f);
		this.StateIndicatorOff();
		yield break;
	}

	public void StateIndicatorOff()
	{
		this.image.enabled = false;
		this.animator.Play("NoAnim", -1, 0f);
		this.playfieldObject.stateIndicator = null;
		this.prevAnim = this.curAnim;
		this.curAnim = "NoAnim";
		if (this.particleEffect != null)
		{
			this.particleEffect.GetComponent<ParticleSystem>().Stop();
			this.particleEffect = null;
		}
		if (this.dizzyStars1 != null)
		{
			global::UnityEngine.Object.Destroy(this.dizzyStars1);
			global::UnityEngine.Object.Destroy(this.dizzyStars2);
		}
		if (this.gc.multiplayerMode && this.gc.serverPlayer && this.prevAnim != "" && this.prevAnim != "NoAnim" && this.prevAnim != "StartBattle" && this.prevAnim != "Flee" && this.prevAnim != "HighVolume" && this.prevAnim != "WerewolfAwareness")
		{
			this.playfieldObject.objectMultPlayfield.StateIndicatorOff();
		}
		this.DestroyMe();
	}

	public void RogueVisionCheck()
	{
		if (this.playfieldObject.playfieldObjectAgent.rogueVisionInvisible)
		{
			if (this.canvasGroup.alpha == 1f)
			{
				this.canvasGroup.alpha = 0f;
				return;
			}
		}
		else if (this.canvasGroup.alpha == 0f)
		{
			this.canvasGroup.alpha = 1f;
		}
	}

	public void DestroyMe()
	{
		base.gameObject.Recycle();
	}

	private void LateUpdate()
	{
		if (this.playfieldObject == null)
		{
			return;
		}
		if (this.playfieldObject.onCamera || this.useDizzyStars || this.useElectrocuted)
		{
			if (!this.previouslyOnCamera)
			{
				if (!this.useElectrocuted)
				{
					this.image.enabled = true;
					this.animator.enabled = true;
				}
				this.previouslyOnCamera = true;
			}
			if (this.useElectrocuted && this.particleEffect != null)
			{
				this.particleEffect.tr.position = new Vector3(this.playfieldObject.objectSprite.tr.position.x, this.playfieldObject.tr.position.y, 0f);
			}
			this.tr.position = new Vector3(this.playfieldObject.objectSprite.tr.position.x, this.playfieldObject.tr.position.y + 0.64f * this.playfieldObject.objectSprite.tr.localScale.x, this.playfieldObject.tr.position.z);
			if (this.gc.fourPlayerMode && this.gc.splitScreen)
			{
				this.tr.localScale = new Vector3(0.8f, 0.8f, 0.8f);
			}
			else
			{
				this.tr.localScale = new Vector3(1f, 1f, 1f);
			}
		}
		else if (this.previouslyOnCamera)
		{
			this.image.enabled = false;
			this.animator.enabled = false;
			this.previouslyOnCamera = false;
		}
		if (this.rogueVision)
		{
			this.RogueVisionCheck();
		}
	}
}
