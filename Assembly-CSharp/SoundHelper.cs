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

	public float fadeOutStreaming = -1f;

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
		this.clipName = "";
		this.realClipName = "";
		this.playfieldObject = null;
		this.fadeOut = -1f;
		this.fadeOutStreaming = -1f;
		this.delayBeforeOthersCanPlay = 0f;
		this.clipLength = -1f;
		this.clipTicks = 0;
		this.currentTime = 0f;
		this.looping = false;
		this.stopOnDeath = false;
		this.audioSource.maxDistance = 25f;
		this.playOnEnd = "";
		this.playOnStop = "";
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
					float num = Vector3.Distance(this.gc.playerAgent.agentCamera.tr.position, this.tr.position);
					if (Vector3.Distance(this.gc.playerAgent2.agentCamera.tr.position, this.tr.position) < num)
					{
						float num2 = this.tr.position.x - this.gc.playerAgent2.agentCamera.tr.position.x;
						float num3 = this.tr.position.y - this.gc.playerAgent2.agentCamera.tr.position.y;
						this.tr.position = new Vector3(this.gc.playerAgent.agentCamera.tr.position.x + num2, this.gc.playerAgent.agentCamera.tr.position.y + num3, 0f);
					}
				}
				else if (this.gc.fourPlayerMode)
				{
					Agent agent = this.gc.playerAgent;
					float num4 = Vector3.Distance(this.gc.playerAgent.agentCamera.tr.position, this.tr.position);
					float num5 = num4;
					float num6 = Vector3.Distance(this.gc.playerAgent2.agentCamera.tr.position, this.tr.position);
					if (num6 < num5)
					{
						num5 = num6;
						agent = this.gc.playerAgent2;
					}
					float num7 = Vector3.Distance(this.gc.playerAgent3.agentCamera.tr.position, this.tr.position);
					if (num7 < num5)
					{
						num5 = num7;
						agent = this.gc.playerAgent3;
					}
					if (!this.gc.sessionDataBig.threePlayer)
					{
						float num8 = Vector3.Distance(this.gc.playerAgent4.agentCamera.tr.position, this.tr.position);
						if (num8 < num5)
						{
							num5 = num8;
							agent = this.gc.playerAgent4;
						}
					}
					if (num5 < num4)
					{
						float num9 = this.tr.position.x - agent.agentCamera.tr.position.x;
						float num10 = this.tr.position.y - agent.agentCamera.tr.position.y;
						this.tr.position = new Vector3(this.gc.playerAgent.agentCamera.tr.position.x + num9, this.gc.playerAgent.agentCamera.tr.position.y + num10, 0f);
					}
				}
			}
		}
		if (this.gc.streamingWorld)
		{
			if (this.gc.mainGUI.faderReal.fadingOutStreaming)
			{
				if (this.fadeOutStreaming == -1f)
				{
					this.fadeOutStreaming = 0f;
				}
			}
			else if (this.gc.mainGUI.faderReal.fadedOutStreaming)
			{
				this.audioSource.volume = 0f;
				this.fadeIn = false;
				if (this.fadeOut != -1f)
				{
					this.gc.audioHandler.Stop(this.playfieldObject, this.clipName);
				}
				this.fadeOut = -1f;
				this.fadeOutStreaming = -1f;
			}
			else if (this.audioSource.volume == 0f && this.originalVol != 0f)
			{
				this.fadeIn = true;
				this.audioSource.volume = this.originalVol;
			}
		}
		if (this.fadeOut >= 0f)
		{
			float num11 = 1f;
			if (this.gc.debugMode)
			{
				num11 *= 0.8f;
			}
			else
			{
				num11 *= this.gc.SFXVolume / 100f;
			}
			this.audioSource.volume -= num11 * Time.deltaTime * 60f * 0.1f;
			this.fadeOut += Time.deltaTime * 60f;
			if (this.fadeOut >= 10f)
			{
				this.gc.audioHandler.Stop(this.playfieldObject, this.clipName);
			}
		}
		else if (this.fadeOutStreaming >= 0f)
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
			this.fadeOutStreaming += Time.deltaTime * 60f;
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
