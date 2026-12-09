using System;
using UnityEngine;
using UnityEngine.UI;

public class Fader : MonoBehaviour
{
	private GameController gc;

	public Image myImage;

	private void Start()
	{
		this.gc = GameController.gameController;
		this.myImage = base.GetComponent<Image>();
	}

	public void SkipCinematic()
	{
		this.gc.cinematics.SkipCinematic();
	}

	public void FadeIn()
	{
		base.GetComponent<Animator>().speed = 2.5f;
		base.GetComponent<Animator>().Play("FadeIn");
		this.gc.mainGUI.curtains.GetComponent<Animator>().Play("CurtainsOpened", 0, 0f);
	}

	public void FadeOut()
	{
		base.GetComponent<Animator>().speed = 2.5f;
		base.GetComponent<Animator>().Play("FadeOut", 0, 0f);
	}

	public void CurtainsOpen()
	{
		base.GetComponent<Animator>().speed = 2.5f;
		base.GetComponent<Animator>().Play("FadeInFake");
		this.gc.mainGUI.curtains.GetComponent<Animator>().Play("CurtainsOpen", 0, 0f);
	}

	public void CurtainsClose()
	{
		base.GetComponent<Animator>().speed = 2.5f;
		base.GetComponent<Animator>().Play("FadeOutFake");
		this.gc.mainGUI.curtains.GetComponent<Animator>().Play("CurtainsClose", 0, 0f);
	}

	public void GiantExplosionFade()
	{
		base.GetComponent<Animator>().Play("GiantExplosionFade", 0, 0f);
	}

	public void FadedOut()
	{
		this.gc.audioHandler.StopAllSounds();
		base.StartCoroutine(this.gc.mainGUI.proTip.SetProTipLevelEnd());
		this.gc.mainGUI.fader.GetComponent<Animator>().Play("FadedOut", 0, 0f);
		this.gc.mainTimeScale = 1f;
	}

	public void Exploded()
	{
		if (this.gc.serverPlayer)
		{
			this.gc.playerAgent.Suicide();
			if (!this.gc.mainGUI.questNotification.deathSequenceBegan)
			{
				if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					if (!this.gc.playerAgent.ghost)
					{
						this.gc.playerAgent.deathMethod = "GiantBomb";
						this.gc.playerAgent.deathKiller = "Self";
					}
				}
				else if (!this.gc.playerAgent.ghost)
				{
					this.gc.playerAgent.deathMethod = "GiantBomb";
					this.gc.playerAgent.deathKiller = "Self";
				}
			}
		}
	}
}
