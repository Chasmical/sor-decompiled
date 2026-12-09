using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartScreen_PS4 : MonoBehaviour
{
	public CanvasGroup SplashCanvas;

	public CanvasGroup TextCanvas;

	public Text loadingText;

	public Font munroFont;

	public Font russianFont;

	private void Start()
	{
		string text = "";
		if (text != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 2499415067U)
			{
				if (num <= 505713757U)
				{
					if (num != 380651494U)
					{
						if (num == 505713757U)
						{
							if (text == "brazilian")
							{
								this.loadingText.text = "Carregando…";
								goto IL_01D6;
							}
						}
					}
					else if (text == "russian")
					{
						this.loadingText.text = "Загрузка…";
						goto IL_01D6;
					}
				}
				else if (num != 599131013U)
				{
					if (num == 2499415067U)
					{
						if (text == "english")
						{
							this.loadingText.text = "Loading...";
							goto IL_01D6;
						}
					}
				}
				else if (text == "french")
				{
					this.loadingText.text = "Chargement...";
					goto IL_01D6;
				}
			}
			else if (num <= 3210859552U)
			{
				if (num != 2805355685U)
				{
					if (num == 3210859552U)
					{
						if (text == "koreana")
						{
							this.loadingText.text = "불러오는 중...";
							goto IL_01D6;
						}
					}
				}
				else if (text == "schinese")
				{
					this.loadingText.text = "正在登录中...";
					goto IL_01D6;
				}
			}
			else if (num != 3405445907U)
			{
				if (num == 3719199419U)
				{
					if (text == "spanish")
					{
						this.loadingText.text = "Cargando...";
						goto IL_01D6;
					}
				}
			}
			else if (text == "german")
			{
				this.loadingText.text = "Lädt...";
				goto IL_01D6;
			}
		}
		this.loadingText.text = "Press";
		IL_01D6:
		if (text == "russian")
		{
			this.loadingText.font = this.russianFont;
		}
		else if (text == "koreana" || text == "schinese")
		{
			this.loadingText.font = this.munroFont;
		}
		base.StartCoroutine(this.LoadMainGame());
	}

	private IEnumerator LoadMainGame()
	{
		this.SplashCanvas.alpha = 0f;
		this.TextCanvas.alpha = 0f;
		while (this.TextCanvas.alpha < 1f)
		{
			if (this.TextCanvas.alpha < 1f)
			{
				this.TextCanvas.alpha += Time.fixedDeltaTime;
			}
			yield return null;
		}
		AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("MainGame", LoadSceneMode.Single);
		asyncLoad.allowSceneActivation = false;
		while (!asyncLoad.isDone)
		{
			if (asyncLoad.progress >= 0.9f)
			{
				while (this.TextCanvas.alpha > 0f)
				{
					this.TextCanvas.alpha -= 2f * Time.unscaledDeltaTime;
					yield return null;
				}
				asyncLoad.allowSceneActivation = true;
			}
			yield return null;
		}
		yield break;
	}
}
