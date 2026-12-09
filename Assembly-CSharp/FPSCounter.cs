using System;
using UnityEngine;
using UnityEngine.UI;

public class FPSCounter : MonoBehaviour
{
	private GameController gc;

	private float frameCount;

	private float dt;

	private float fps;

	private float updateRate = 4f;

	private Text myText;

	public int myFPS;

	private void Start()
	{
		this.gc = GameController.gameController;
		this.myText = base.GetComponent<Text>();
		if (this.gc.debugMode)
		{
			this.gc.showFPS = true;
		}
		if (this.gc.version.Contains("special"))
		{
			this.gc.showFPS = false;
		}
		if (!this.gc.showFPS)
		{
			this.myText.text = string.Empty;
		}
	}

	public void UpdateFPSCounter()
	{
		this.frameCount += 1f;
		this.dt += Time.deltaTime;
		if (this.dt > 1f / this.updateRate)
		{
			this.fps = this.frameCount / this.dt;
			this.frameCount = 0f;
			this.dt -= 1f / this.updateRate;
		}
		this.myFPS = (int)this.fps;
		if (this.gc.showFPS)
		{
			this.myText.text = this.myFPS + string.Empty;
		}
	}
}
