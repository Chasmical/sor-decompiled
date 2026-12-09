using System;
using UnityEngine;
using UnityEngine.UI;

public class Movie : MonoBehaviour
{
	private GameController gc;

	public MovieTexture myMovie;

	public AudioSource myAudio;

	private void Awake()
	{
		this.gc = GameController.gameController;
		base.GetComponent<RawImage>().texture = this.myMovie;
		this.myAudio = base.GetComponent<AudioSource>();
		if (this.myMovie != null)
		{
			this.myAudio.clip = this.myMovie.audioClip;
			this.myMovie.loop = true;
		}
		if (!this.gc.sessionDataBig.passedAttract)
		{
			Time.captureFramerate = 30;
			QualitySettings.vSyncCount = 0;
		}
	}

	public void PlayMovie()
	{
		if (this.myMovie != null)
		{
			this.myMovie.Play();
			this.myAudio.Play();
		}
	}

	public void PauseMovie()
	{
		if (this.myMovie != null)
		{
			this.myMovie.Pause();
			this.myAudio.Pause();
		}
	}

	private void Update()
	{
	}
}
