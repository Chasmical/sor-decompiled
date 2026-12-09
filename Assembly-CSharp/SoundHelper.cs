using System;
using System.Collections;
using UnityEngine;

public class SoundHelper : MonoBehaviour
{
	public GameController gc;

	public AudioSource audioSource;

	public GameObject go;

	public Transform tr;

	public bool twoDSound;

	public bool noSlowdown;

	public float originalPitch;

	public string clipName;

	public string realClipName;

	public float fadeOut = -1f;

	public bool fadeIn;

	public float delayBeforeOthersCanPlay;

	public float clipLength = -1f;

	public int clipTicks;

	public float currentTime;

	public bool looping;

	public bool stopOnDeath;

	public string playOnEnd;

	public string playOnStop;

	public PlayfieldObject playfieldObject;

	public float playOnEndTime;

	public float originalVol;

	public float preSettingsVol;

	public bool fakeActive;

	public bool musicEffect;

	public bool destroying;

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
		this.audioSource = base.GetComponent<AudioSource>();
		this.go = base.gameObject;
		this.tr = base.transform;
		this.gc = GameController.gameController;
		if (this.gc.activePooling)
		{
			this.audioSource.enabled = false;
		}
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
		if (this.doTempAwake)
		{
			return;
		}
		if (!this.gc.activePooling)
		{
			this.gc.soundHelperList.Add(this);
		}
		this.twoDSound = false;
		this.noSlowdown = false;
		this.originalPitch = 1f;
		this.clipName = string.Empty;
		this.realClipName = string.Empty;
		this.playfieldObject = null;
		this.fadeOut = -1f;
		this.delayBeforeOthersCanPlay = 0f;
		this.clipLength = -1f;
		this.clipTicks = 0;
		this.currentTime = 0f;
		this.looping = false;
		this.stopOnDeath = false;
		this.audioSource.maxDistance = 25f;
		this.playOnEnd = string.Empty;
		this.playOnStop = string.Empty;
		this.playOnEndTime = 0f;
		this.fadeIn = false;
		this.originalVol = 1f;
		this.destroying = false;
	}

	private void OnDisable()
	{
		this.destroying = true;
		this.gc.soundHelperList.Remove(this);
	}

	public void FakeSetActive()
	{
		this.fakeActive = true;
		this.gc.soundHelperList.Add(this);
		this.audioSource.enabled = true;
		this.DoEnable();
	}

	public void FakeSetInactive()
	{
		this.fakeActive = false;
		this.audioSource.enabled = false;
		this.OnDisable();
	}

	public void UpdateSoundHelper()
	{
		if (this.currentTime < 0.1f && Time.timeScale != 0f)
		{
			this.currentTime += Time.deltaTime * (1f / Time.timeScale);
			if (this.currentTime >= 0.1f)
			{
				this.gc.audioHandler.soundsPlayingRecently.Remove(this.clipName);
			}
		}
		if (this.playfieldObject != null)
		{
			this.tr.position = new Vector3(this.playfieldObject.tr.position.x, this.playfieldObject.tr.position.y, 0f);
			if (this.gc.splitScreen)
			{
				if (this.gc.coopMode)
				{
					float num = Vector3.Distance(this.gc.playerAgent.tr.position, this.tr.position);
					float num2 = Vector3.Distance(this.gc.playerAgent2.tr.position, this.tr.position);
					if (num2 < num)
					{
						float num3 = this.tr.position.x - this.gc.playerAgent2.tr.position.x;
						float num4 = this.tr.position.y - this.gc.playerAgent2.tr.position.y;
						this.tr.position = new Vector3(this.gc.playerAgent.tr.position.x + num3, this.gc.playerAgent.tr.position.y + num4, 0f);
					}
				}
				else if (this.gc.fourPlayerMode)
				{
					Agent agent = this.gc.playerAgent;
					float num5 = Vector3.Distance(this.gc.playerAgent.tr.position, this.tr.position);
					float num6 = num5;
					float num7 = Vector3.Distance(this.gc.playerAgent2.tr.position, this.tr.position);
					if (num7 < num6)
					{
						num6 = num7;
						agent = this.gc.playerAgent2;
					}
					float num8 = Vector3.Distance(this.gc.playerAgent3.tr.position, this.tr.position);
					if (num8 < num6)
					{
						num6 = num8;
						agent = this.gc.playerAgent3;
					}
					float num9 = Vector3.Distance(this.gc.playerAgent4.tr.position, this.tr.position);
					if (num9 < num6)
					{
						num6 = num9;
						agent = this.gc.playerAgent4;
					}
					if (num6 < num5)
					{
						float num10 = this.tr.position.x - agent.tr.position.x;
						float num11 = this.tr.position.y - agent.tr.position.y;
						this.tr.position = new Vector3(this.gc.playerAgent.tr.position.x + num10, this.gc.playerAgent.tr.position.y + num11, 0f);
					}
				}
			}
		}
		if (this.fadeOut >= 0f)
		{
			float num12 = 1f;
			if (this.gc.debugMode)
			{
				num12 *= 0.8f;
			}
			else
			{
				num12 *= this.gc.SFXVolume / 100f;
			}
			this.audioSource.volume -= num12 * Time.deltaTime * 60f * 0.1f;
			this.fadeOut += Time.deltaTime * 60f;
			if (this.fadeOut >= 10f)
			{
				this.gc.audioHandler.Stop(this.playfieldObject, this.clipName);
			}
		}
		else if (this.fadeIn)
		{
			float num13 = 1f;
			if (this.gc.debugMode)
			{
				num13 *= 0.8f;
			}
			else
			{
				num13 *= this.gc.SFXVolume / 100f;
			}
			this.audioSource.volume += num13 * Time.deltaTime * 60f * 0.1f;
			if (this.audioSource.volume >= this.originalVol)
			{
				this.fadeIn = false;
				this.audioSource.volume = this.originalVol;
			}
		}
		if (this.delayBeforeOthersCanPlay > 0f)
		{
			this.delayBeforeOthersCanPlay -= Time.deltaTime;
		}
		if (this.clipLength != -1f)
		{
			if (this.noSlowdown || this.twoDSound)
			{
				if (Time.timeScale != 0f)
				{
					this.clipLength -= Time.deltaTime * (1f / Time.timeScale);
				}
			}
			else
			{
				this.clipLength -= Time.deltaTime;
			}
			if (this.clipLength <= 0f)
			{
				if (this.looping)
				{
					this.clipLength = this.audioSource.clip.length;
				}
				else
				{
					this.clipLength = -1f;
					this.gc.audioHandler.soundsPlaying.Remove(this.clipName);
					if (this.currentTime < 0.1f)
					{
						this.gc.audioHandler.soundsPlayingRecently.Remove(this.clipName);
					}
					if (!this.destroying)
					{
						this.go.Recycle();
					}
				}
			}
		}
		this.clipTicks++;
		if (this.playOnEndTime > 0f)
		{
			this.playOnEndTime -= Time.deltaTime;
			if (this.playOnEndTime <= 0f && this.fadeOut < 0f && base.gameObject.activeSelf)
			{
				this.gc.audioHandler.Play(this.playfieldObject, this.playOnEnd);
			}
		}
	}
}
