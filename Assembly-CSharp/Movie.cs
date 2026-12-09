using System;
using UnityEngine;
using UnityEngine.Video;

public class Movie : MonoBehaviour
{
	private GameController gc;

	public VideoPlayer videoPlayer;

	public MovieTexture myMovie;

	public AudioSource myAudio;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.videoPlayer = base.GetComponent<VideoPlayer>();
	}

	private void Start()
	{
		if (this.gc.levelType != "Attract")
		{
			base.gameObject.SetActive(false);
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
