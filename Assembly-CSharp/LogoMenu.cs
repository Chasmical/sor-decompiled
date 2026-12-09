using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LogoMenu : MonoBehaviour
{
	private GameController gc;

	private Transform tr;

	private Transform logoBlockerTr;

	private Transform creditsTr;

	private Transform tinyBuildLogoTr;

	private Transform followButtonsTr;

	private Transform copyrightTr;

	private Transform versionNumberTr;

	private Transform instructionTextTr;

	private Image mainButtonsCover;

	public bool finishedAnimation;

	private void Start()
	{
		this.gc = GameController.gameController;
		this.tr = base.GetComponent<RectTransform>();
		this.logoBlockerTr = this.gc.menuGUI.transform.Find("LogoBlocker").transform;
		this.creditsTr = this.gc.menuGUI.transform.Find("Credits").transform;
		this.tinyBuildLogoTr = this.gc.menuGUI.transform.Find("tinyBuildLogo").transform;
		this.followButtonsTr = this.gc.menuGUI.transform.Find("FollowButtons").transform;
		this.copyrightTr = this.gc.menuGUI.transform.Find("CopyrightText").transform;
		this.versionNumberTr = this.gc.versionText2.transform;
		this.instructionTextTr = this.gc.menuGUI.transform.Find("InstructionText").transform;
		this.mainButtonsCover = this.gc.menuGUI.transform.Find("MainButtonsCover").GetComponent<Image>();
		if (!this.gc.sessionDataBig.startedGame && this.gc.logoAnimationOn)
		{
			this.LogoAnimation();
			return;
		}
		this.mainButtonsCover.raycastTarget = false;
		this.finishedAnimation = true;
		this.gc.SetCursorVisible(true);
		this.gc.hideCursor = false;
	}

	public void LogoAnimation()
	{
		base.StartCoroutine(this.LogoAnimation2());
	}

	private IEnumerator LogoAnimation2()
	{
		this.logoBlockerTr.gameObject.SetActive(true);
		while (!this.gc.menuGUI.onMenu || this.gc.spawnerMain.creatingPools)
		{
			yield return null;
		}
		bool flag = true;
		if (!this.gc.debugMode && !this.gc.sessionDataBig.playedLogoMenuAnimation)
		{
			this.versionNumberTr.localPosition = new Vector3(-552f, -545f, 0f);
			this.gc.sessionDataBig.playedLogoMenuAnimation = true;
		}
		else
		{
			this.logoBlockerTr.gameObject.SetActive(false);
			this.gc.proTip.ClearProTip();
			this.finishedAnimation = true;
			this.gc.SetCursorVisible(true);
			this.gc.hideCursor = false;
			this.mainButtonsCover.raycastTarget = false;
			if (!this.gc.menuGUI.noTitleMusic && !this.gc.debugMode && !this.gc.levelEditing && !this.gc.wasLevelEditing)
			{
				this.gc.musicPlayer.clip = this.gc.audioHandler.musicTrackRealList[23];
				this.gc.audioHandler.MusicPlay();
				this.gc.menuGUI.FadeIn();
			}
			flag = false;
		}
		if (flag)
		{
			this.gc.SetCursorVisible(false);
			this.gc.hideCursor = true;
			this.gc.proTip.ClearProTip();
			yield return new WaitForSeconds(0.5f);
			if (this.gc.usingGalaxy)
			{
				yield return new WaitForSeconds(1.5f);
			}
			this.finishedAnimation = false;
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "TitleScreenLogo");
			this.logoBlockerTr.gameObject.SetActive(false);
			this.tr.localScale = new Vector3(3f, 3f, 1f);
			this.tr.localPosition = new Vector3(0f, 0f, 0f);
			this.creditsTr.GetComponent<CanvasGroup>().alpha = 0f;
			this.tinyBuildLogoTr.GetComponent<CanvasGroup>().alpha = 0f;
			this.followButtonsTr.GetComponent<CanvasGroup>().alpha = 0f;
			this.copyrightTr.GetComponent<CanvasGroup>().alpha = 0f;
			this.versionNumberTr.GetComponent<CanvasGroup>().alpha = 0f;
			this.instructionTextTr.GetComponent<CanvasGroup>().alpha = 0f;
			this.creditsTr.localPosition = new Vector3(540f, -50f, 0f);
			this.instructionTextTr.localPosition = new Vector3(540f, -50f, 0f);
			this.tinyBuildLogoTr.localPosition = new Vector3(1174f, -362f, 0f);
			this.followButtonsTr.localPosition = new Vector3(-1296f, -99f, 0f);
			this.copyrightTr.localPosition = new Vector3(1270f, -523f, 0f);
			this.versionNumberTr.localPosition = new Vector3(-552f, -545f, 0f);
			this.instructionTextTr.localPosition = new Vector3(-1020f, -480f, 0f);
			this.mainButtonsCover.color = new Color32(0, 0, 0, byte.MaxValue);
			this.mainButtonsCover.raycastTarget = true;
			float scaleTime = 0.5f;
			while (scaleTime > 0f)
			{
				this.tr.localScale = new Vector3(1f + scaleTime * 4f, 1f + scaleTime * 4f, 1f);
				scaleTime -= Time.deltaTime;
				yield return null;
			}
			this.tr.localScale = new Vector3(1f, 1f, 1f);
			float shakeTime = 0.75f;
			float decreaseFactor = 1f;
			while (shakeTime > 0f)
			{
				if (Time.timeScale != 0f)
				{
					this.tr.localPosition = new Vector3(global::UnityEngine.Random.Range(0f, shakeTime * 30f), 0f + global::UnityEngine.Random.Range(0f, shakeTime * 20f), 0f);
					shakeTime -= Time.deltaTime * decreaseFactor;
				}
				yield return null;
			}
			this.tr.localPosition = new Vector3(0f, 0f, 0f);
			yield return new WaitForSeconds(0.5f);
			this.gc.musicPlayer.clip = this.gc.audioHandler.musicTrackRealList[23];
			this.gc.audioHandler.MusicPlay();
			this.FinishAnimation();
			yield return new WaitForSeconds(1f);
		}
		yield break;
	}

	private IEnumerator MoveMainMenu()
	{
		yield return null;
		yield break;
	}

	private IEnumerator MoveCredits()
	{
		while (this.creditsTr.localPosition.x > 1f)
		{
			float num = Mathf.Lerp(this.creditsTr.localPosition.x, 0f, 0.2f * Time.deltaTime * 60f);
			this.creditsTr.localPosition = new Vector3(num, -50f, 0f);
			yield return null;
		}
		this.creditsTr.localPosition = new Vector3(0f, -50f, 0f);
		yield break;
	}

	private IEnumerator MoveTinyBuildLogo()
	{
		while (this.tinyBuildLogoTr.localPosition.x > 635f)
		{
			float num = Mathf.Lerp(this.tinyBuildLogoTr.localPosition.x, 634f, 0.2f * Time.deltaTime * 60f);
			this.tinyBuildLogoTr.localPosition = new Vector3(num, -362f, 0f);
			yield return null;
		}
		this.tinyBuildLogoTr.localPosition = new Vector3(634f, -362f, 0f);
		yield break;
	}

	private IEnumerator MoveFollowButtons()
	{
		while (this.followButtonsTr.localPosition.x < -657f)
		{
			float num = Mathf.Lerp(this.followButtonsTr.localPosition.x, -656f, 0.2f * Time.deltaTime * 60f);
			this.followButtonsTr.localPosition = new Vector3(num, -99f, 0f);
			yield return null;
		}
		this.followButtonsTr.localPosition = new Vector3(-656f, -99f, 0f);
		yield break;
	}

	private IEnumerator MoveVersionNumber()
	{
		while (this.versionNumberTr.localPosition.x < -13f)
		{
			float num = Mathf.Lerp(this.versionNumberTr.localPosition.x, -26f, 0.2f * Time.deltaTime * 60f);
			this.versionNumberTr.localPosition = new Vector3(num, -552f, 0f);
			yield return null;
		}
		this.versionNumberTr.localPosition = new Vector3(-26f, -552f, 0f);
		yield break;
	}

	private IEnumerator MoveInstructionText()
	{
		while (this.instructionTextTr.localPosition.x < -631f)
		{
			float num = Mathf.Lerp(this.instructionTextTr.localPosition.x, -630f, 0.2f * Time.deltaTime * 60f);
			this.instructionTextTr.localPosition = new Vector3(num, -480f, 0f);
			yield return null;
		}
		this.instructionTextTr.localPosition = new Vector3(-630f, -480f, 0f);
		yield break;
	}

	private IEnumerator MoveCopyright()
	{
		while (this.copyrightTr.localPosition.x > 929f)
		{
			float num = Mathf.Lerp(this.copyrightTr.localPosition.x, 928f, 0.2f * Time.deltaTime * 60f);
			this.copyrightTr.localPosition = new Vector3(num, -523f, 0f);
			yield return null;
		}
		this.copyrightTr.localPosition = new Vector3(928f, -523f, 0f);
		yield break;
	}

	private IEnumerator RevealMainButtons()
	{
		float myColor = 255f;
		while (myColor > 1f)
		{
			myColor = Mathf.Lerp(myColor, 0f, 0.2f * Time.deltaTime * 60f);
			this.mainButtonsCover.color = new Color32(0, 0, 0, (byte)myColor);
			yield return null;
		}
		this.mainButtonsCover.color = new Color32(0, 0, 0, 0);
		yield break;
	}

	public IEnumerator RevealPressInteract()
	{
		CanvasGroup myCanvasGroup = this.gc.menuGUI.pressInteractConsole.GetComponent<CanvasGroup>();
		this.gc.menuGUI.pressInteractConsole.SetActive(true);
		myCanvasGroup.alpha = 0f;
		while (myCanvasGroup.alpha < 1f)
		{
			myCanvasGroup.alpha += 2f * Time.unscaledDeltaTime;
			yield return null;
		}
		myCanvasGroup.alpha = 1f;
		yield break;
	}

	public void FinishAnimationConsole()
	{
		this.gc.menuGUI.pressInteractConsole.SetActive(false);
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.FinishAnimation();
	}

	public void FinishAnimation()
	{
		base.StartCoroutine(this.FinishAnimation2());
	}

	private IEnumerator FinishAnimation2()
	{
		this.finishedAnimation = true;
		this.mainButtonsCover.raycastTarget = false;
		this.gc.SetCursorVisible(true);
		this.gc.hideCursor = false;
		this.creditsTr.GetComponent<CanvasGroup>().alpha = 1f;
		this.tinyBuildLogoTr.GetComponent<CanvasGroup>().alpha = 1f;
		this.followButtonsTr.GetComponent<CanvasGroup>().alpha = 1f;
		this.copyrightTr.GetComponent<CanvasGroup>().alpha = 1f;
		this.versionNumberTr.GetComponent<CanvasGroup>().alpha = 1f;
		this.instructionTextTr.GetComponent<CanvasGroup>().alpha = 1f;
		base.StartCoroutine(this.MoveMainMenu());
		base.StartCoroutine(this.MoveCredits());
		base.StartCoroutine(this.MoveTinyBuildLogo());
		base.StartCoroutine(this.MoveFollowButtons());
		base.StartCoroutine(this.MoveCopyright());
		base.StartCoroutine(this.MoveVersionNumber());
		base.StartCoroutine(this.MoveInstructionText());
		base.StartCoroutine(this.RevealMainButtons());
		while (this.tr.localPosition.y < 359f)
		{
			float num = Mathf.Lerp(this.tr.localPosition.y, 284f, 0.2f * Time.deltaTime * 60f);
			this.tr.localPosition = new Vector3(0f, num, 0f);
			yield return null;
		}
		this.tr.localPosition = new Vector3(0f, 284f, 0f);
		yield break;
	}
}
