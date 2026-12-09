using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Fader : MonoBehaviour
{
	private GameController gc;

	public Image myImage;

	public bool recentlyFadedOut;

	public bool fadingInStreaming;

	public bool fadingOutStreaming;

	public bool fadedOutStreaming;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.myImage = base.GetComponent<Image>();
		if (base.name == "Fader2")
		{
			base.GetComponent<Animator>().enabled = false;
		}
	}

	public void SkipCinematic()
	{
		this.gc.cinematics.SkipCinematic();
	}

	public void FadeIn()
	{
		base.GetComponent<Animator>().enabled = true;
		base.GetComponent<Canvas>().enabled = true;
		base.GetComponent<Animator>().speed = 2.5f;
		base.GetComponent<Animator>().Play("FadeIn", -1, 0f);
		this.gc.mainGUI.curtains.GetComponent<Canvas>().enabled = true;
		this.gc.mainGUI.curtains.GetComponent<Animator>().enabled = true;
		this.gc.mainGUI.curtains.GetComponent<Animator>().Play("CurtainsOpened", 0, 0f);
	}

	public void FadeOut()
	{
		this.gc.mainGUI.invInterface.HideCursorText();
		this.AddLetterboxSides();
		this.gc.levelEnded = true;
		base.GetComponent<Animator>().enabled = true;
		base.GetComponent<Canvas>().enabled = true;
		base.GetComponent<Animator>().speed = 2.5f;
		base.GetComponent<Animator>().Play("FadeOut", 0, 0f);
	}

	public void CurtainsOpen()
	{
		base.GetComponent<Animator>().enabled = true;
		base.GetComponent<Canvas>().enabled = true;
		base.GetComponent<Animator>().speed = 2.5f;
		base.GetComponent<Animator>().Play("FadeInFake", -1, 0f);
		this.gc.mainGUI.curtains.GetComponent<Canvas>().enabled = true;
		this.gc.mainGUI.curtains.GetComponent<Animator>().enabled = true;
		this.gc.mainGUI.curtains.GetComponent<Animator>().Play("CurtainsOpen", 0, 0f);
	}

	public void CurtainsClose()
	{
		this.gc.mainGUI.invInterface.HideCursorText();
		this.AddLetterboxSides();
		this.gc.levelEnded = true;
		base.GetComponent<Animator>().enabled = true;
		base.GetComponent<Canvas>().enabled = true;
		base.GetComponent<Animator>().speed = 2.5f;
		base.GetComponent<Animator>().Play("FadeOutFake", -1, 0f);
		this.gc.mainGUI.curtains.GetComponent<Canvas>().enabled = true;
		this.gc.mainGUI.curtains.GetComponent<Animator>().enabled = true;
		this.gc.mainGUI.curtains.GetComponent<Animator>().Play("CurtainsClose", 0, 0f);
	}

	public void GiantExplosionFade()
	{
		base.GetComponent<Animator>().enabled = true;
		base.GetComponent<Canvas>().enabled = true;
		base.GetComponent<Animator>().Play("GiantExplosionFade", 0, 0f);
	}

	public void FadedIn()
	{
		this.RemoveLetterboxSides();
		this.gc.mainGUI.fader.GetComponent<Animator>().enabled = false;
		this.gc.mainGUI.fader.GetComponent<Canvas>().enabled = false;
		this.gc.mainGUI.fader.GetComponent<CanvasGroup>().blocksRaycasts = false;
	}

	public void FadedOut()
	{
		Debug.Log("FadedOut");
		if (!this.recentlyFadedOut || this.gc.loadLevel.doReturnToLevelEditor)
		{
			this.gc.loadLevel.doReturnToLevelEditor = false;
			base.StartCoroutine(this.RecentlyFadedOut());
			this.AddLetterboxSides();
			this.gc.audioHandler.StopAllSounds();
			if (!this.gc.menuGUI.titleScreen)
			{
				this.gc.mainGUI.curtains.GetComponent<Animator>().enabled = true;
				this.gc.mainGUI.curtains.GetComponent<Canvas>().enabled = true;
				this.gc.mainGUI.fader.GetComponent<Animator>().Play("FadedOut", 0, 0f);
				this.gc.mainTimeScale = 1f;
			}
			if (this.gc.loadLevel.restartingGame)
			{
				this.gc.loadLevel.RestartGame2();
				return;
			}
			if (this.gc.loadLevel.continueGame)
			{
				this.gc.StartCoroutine(this.gc.loadLevel.ContinueGame2());
				return;
			}
			if (this.gc.loadLevel.switchingLevel)
			{
				this.gc.loadLevel.LoadLevel2();
			}
		}
	}

	public IEnumerator RecentlyFadedOut()
	{
		this.recentlyFadedOut = true;
		yield return new WaitForSeconds(2f);
		this.recentlyFadedOut = false;
		Debug.Log("Set RecentlyFadedOut False");
		yield break;
	}

	public void FadeSplit()
	{
		base.GetComponent<Animator>().enabled = true;
		base.GetComponent<Canvas>().enabled = true;
		base.GetComponent<Animator>().Play("FadeSplit", 0, 0f);
	}

	public void RemoveLetterboxSides()
	{
		if (this.gc.cameraScript.GetComponent<Camera>().aspect > 1.8f && !this.gc.sessionDataBig.mustSelectCharacter && !this.gc.mainGUI.openedCharacterSelect)
		{
			this.gc.mainGUI.transform.Find("Letterbox").transform.Find("LetterboxLeft").gameObject.SetActive(false);
			this.gc.mainGUI.transform.Find("Letterbox").transform.Find("LetterboxRight").gameObject.SetActive(false);
			this.gc.mainGUI.GetComponent<Mask>().enabled = true;
			this.gc.mainGUI.GetComponent<Image>().enabled = true;
			if (this.gc.mainGUI2 != null)
			{
				this.gc.mainGUI2.GetComponent<Mask>().enabled = true;
				this.gc.mainGUI2.GetComponent<Image>().enabled = true;
			}
			if (this.gc.mainGUI3 != null)
			{
				this.gc.mainGUI3.GetComponent<Mask>().enabled = true;
				this.gc.mainGUI3.GetComponent<Image>().enabled = true;
			}
			if (this.gc.mainGUI4 != null)
			{
				this.gc.mainGUI4.GetComponent<Mask>().enabled = true;
				this.gc.mainGUI4.GetComponent<Image>().enabled = true;
			}
			this.gc.nonClickableGUI.GetComponent<Mask>().enabled = true;
			this.gc.nonClickableGUI.GetComponent<Image>().enabled = true;
			if (this.gc.nonClickableGUI2 != null)
			{
				this.gc.nonClickableGUI2.GetComponent<Mask>().enabled = true;
				this.gc.nonClickableGUI2.GetComponent<Image>().enabled = true;
			}
			if (this.gc.nonClickableGUI3 != null)
			{
				this.gc.nonClickableGUI3.GetComponent<Mask>().enabled = true;
				this.gc.nonClickableGUI3.GetComponent<Image>().enabled = true;
			}
			if (this.gc.nonClickableGUI4 != null)
			{
				this.gc.nonClickableGUI4.GetComponent<Mask>().enabled = true;
				this.gc.nonClickableGUI4.GetComponent<Image>().enabled = true;
			}
		}
	}

	public void AddLetterboxSides()
	{
		if (this.gc.cameraScript.GetComponent<Camera>().aspect > 1.8f)
		{
			this.gc.mainGUI.transform.Find("Letterbox").transform.Find("LetterboxLeft").gameObject.SetActive(true);
			this.gc.mainGUI.transform.Find("Letterbox").transform.Find("LetterboxRight").gameObject.SetActive(true);
			this.gc.mainGUI.GetComponent<Mask>().enabled = false;
			this.gc.mainGUI.GetComponent<Image>().enabled = false;
			if (this.gc.mainGUI2 != null)
			{
				this.gc.mainGUI2.GetComponent<Mask>().enabled = false;
				this.gc.mainGUI2.GetComponent<Image>().enabled = false;
			}
			if (this.gc.mainGUI3 != null)
			{
				this.gc.mainGUI3.GetComponent<Mask>().enabled = false;
				this.gc.mainGUI3.GetComponent<Image>().enabled = false;
			}
			if (this.gc.mainGUI4 != null)
			{
				this.gc.mainGUI4.GetComponent<Mask>().enabled = false;
				this.gc.mainGUI4.GetComponent<Image>().enabled = false;
			}
			this.gc.nonClickableGUI.GetComponent<Mask>().enabled = false;
			this.gc.nonClickableGUI.GetComponent<Image>().enabled = false;
			if (this.gc.nonClickableGUI2 != null)
			{
				this.gc.nonClickableGUI2.GetComponent<Mask>().enabled = false;
				this.gc.nonClickableGUI2.GetComponent<Image>().enabled = false;
			}
			if (this.gc.nonClickableGUI3 != null)
			{
				this.gc.nonClickableGUI3.GetComponent<Mask>().enabled = false;
				this.gc.nonClickableGUI3.GetComponent<Image>().enabled = false;
			}
			if (this.gc.nonClickableGUI4 != null)
			{
				this.gc.nonClickableGUI4.GetComponent<Mask>().enabled = false;
				this.gc.nonClickableGUI4.GetComponent<Image>().enabled = false;
			}
		}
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
						return;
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

	private IEnumerator StopFaderAnimLate()
	{
		yield return new WaitForSeconds(2f);
		this.gc.mainGUI.fader.GetComponent<Animator>().enabled = false;
		this.gc.mainGUI.fader.GetComponent<Canvas>().enabled = false;
		yield break;
	}

	public void StopAnim()
	{
		this.gc.mainGUI.curtains.GetComponent<Animator>().enabled = false;
		this.gc.mainGUI.curtains.GetComponent<Canvas>().enabled = false;
	}

	private IEnumerator StopCurtainsAnimLate()
	{
		yield return new WaitForSeconds(2f);
		this.gc.mainGUI.curtains.GetComponent<Animator>().enabled = false;
		this.gc.mainGUI.curtains.GetComponent<Canvas>().enabled = false;
		yield break;
	}

	public void FadeInStreaming()
	{
		this.fadingInStreaming = true;
		this.fadedOutStreaming = false;
		this.gc.mainGUI.invInterface.noCursorText = false;
		base.GetComponent<Animator>().enabled = true;
		base.GetComponent<Canvas>().enabled = true;
		base.GetComponent<Animator>().speed = 3.5f;
		base.GetComponent<Animator>().Play("FadeInStreaming", -1, 0f);
	}

	public void FadedInStreaming()
	{
		this.fadingInStreaming = false;
		this.gc.mainGUI.invInterface.noCursorText = false;
		this.gc.mainGUI.fader.GetComponent<Animator>().enabled = false;
		this.gc.mainGUI.fader.GetComponent<Canvas>().enabled = false;
		this.gc.mainGUI.fader.GetComponent<CanvasGroup>().blocksRaycasts = false;
		base.GetComponent<Animator>().Play("FadedIn", 0, 0f);
	}

	public void FadeOutStreaming()
	{
		this.fadingOutStreaming = true;
		this.gc.mainGUI.invInterface.HideCursorText();
		this.gc.mainGUI.invInterface.noCursorText = true;
		base.GetComponent<Animator>().enabled = true;
		base.GetComponent<Canvas>().enabled = true;
		base.GetComponent<Animator>().speed = 3.5f;
		base.GetComponent<Animator>().Play("FadeOutStreaming", 0, 0f);
	}

	public void FadedOutStreaming()
	{
		this.fadingOutStreaming = false;
		this.fadedOutStreaming = true;
		this.gc.mainGUI.invInterface.HideCursorText();
		this.gc.mainGUI.invInterface.noCursorText = true;
		base.GetComponent<Animator>().enabled = true;
		base.GetComponent<Canvas>().enabled = true;
		base.GetComponent<Animator>().Play("FadedOut", 0, 0f);
		base.StartCoroutine(this.FadedOutStreaming2());
	}

	private IEnumerator FadedOutStreaming2()
	{
		yield return null;
		if (this.fadedOutStreaming && !base.GetComponent<Animator>().enabled)
		{
			base.GetComponent<Animator>().enabled = true;
			base.GetComponent<Canvas>().enabled = true;
		}
		yield break;
	}
}
