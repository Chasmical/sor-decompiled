using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SelectableHelper : MonoBehaviour
{
	public GameController gc;

	public Selectable selectable;

	public MainGUI mainGUI;

	public WorldSpaceGUI worldSpaceGUI;

	public Agent agent;

	public Agent agent2;

	public Image image;

	public Text myText;

	public RectTransform myRect;

	public RectTransform myTextRect;

	public static float biggestSize;

	public static bool revertBiggestSize;

	public static float biggestSize2;

	public static bool revertBiggestSize2;

	public bool justOpened;

	private bool findingAgent;

	private void Awake()
	{
	}

	private void Start()
	{
		this.gc = GameController.gameController;
		this.selectable = base.GetComponent<Selectable>();
		this.image = base.GetComponent<Image>();
		this.myRect = base.GetComponent<RectTransform>();
		this.mainGUI = base.GetComponentInParent<MainGUI>();
		this.worldSpaceGUI = base.GetComponentInParent<WorldSpaceGUI>();
		try
		{
			this.agent = this.mainGUI.agent;
		}
		catch
		{
			this.agent = this.worldSpaceGUI.agent;
		}
		if (!this.findingAgent)
		{
			if (base.transform.parent.transform.parent.transform.parent.name == "Player1")
			{
				base.StartCoroutine(this.WaitForPlayerAgent());
				return;
			}
			if (this.gc.coopMode)
			{
				base.StartCoroutine(this.WaitForPlayerAgent2());
				return;
			}
			if (this.gc.fourPlayerMode)
			{
				if (base.transform.parent.transform.parent.transform.parent.name == "Player2")
				{
					base.StartCoroutine(this.WaitForPlayerAgent2());
					return;
				}
				if (base.transform.parent.transform.parent.transform.parent.name == "Player3")
				{
					base.StartCoroutine(this.WaitForPlayerAgent3());
					return;
				}
				if (base.transform.parent.transform.parent.transform.parent.name == "Player4")
				{
					base.StartCoroutine(this.WaitForPlayerAgent4());
				}
			}
		}
	}

	private IEnumerator WaitForPlayerAgent()
	{
		this.findingAgent = true;
		while (this.gc.playerAgent == null)
		{
			yield return null;
		}
		this.agent = this.gc.playerAgent;
		this.findingAgent = false;
		yield break;
	}

	private IEnumerator WaitForPlayerAgent2()
	{
		this.findingAgent = true;
		while (this.gc.playerAgent2 == null)
		{
			yield return null;
		}
		this.agent = this.gc.playerAgent2;
		this.findingAgent = false;
		yield break;
	}

	private IEnumerator WaitForPlayerAgent3()
	{
		this.findingAgent = true;
		while (this.gc.playerAgent3 == null)
		{
			yield return null;
		}
		this.agent = this.gc.playerAgent3;
		this.findingAgent = false;
		yield break;
	}

	private IEnumerator WaitForPlayerAgent4()
	{
		this.findingAgent = true;
		while (this.gc.playerAgent4 == null)
		{
			yield return null;
		}
		this.agent = this.gc.playerAgent4;
		this.findingAgent = false;
		yield break;
	}

	private void Update()
	{
		if (this.agent != null)
		{
			if (this.agent.controllerType != "Keyboard")
			{
				if (this.gc.playerAgent.mainGUI.curSelected != null)
				{
					if (this.gc.playerAgent.mainGUI.curSelected == this.selectable)
					{
						this.image.color = new Color32(100, 0, 0, byte.MaxValue);
					}
					else
					{
						this.image.color = new Color32(0, 20, 53, byte.MaxValue);
					}
				}
				if (this.gc.coopMode && this.gc.playerAgent2 == this.agent && this.gc.playerAgent2.mainGUI.curSelected != null)
				{
					if (this.gc.playerAgent2.mainGUI.curSelected == this.selectable)
					{
						this.image.color = new Color32(100, 0, 0, byte.MaxValue);
					}
					else
					{
						this.image.color = new Color32(0, 36, 9, byte.MaxValue);
					}
				}
				if (this.gc.fourPlayerMode)
				{
					if (this.gc.playerAgent2 == this.agent && this.gc.playerAgent2.mainGUI.curSelected != null)
					{
						if (this.gc.playerAgent2.mainGUI.curSelected == this.selectable)
						{
							this.image.color = new Color32(100, 0, 0, byte.MaxValue);
							return;
						}
						this.image.color = new Color32(0, 36, 9, byte.MaxValue);
						return;
					}
					else if (this.gc.playerAgent3 == this.agent && this.gc.playerAgent3.mainGUI.curSelected != null)
					{
						if (this.gc.playerAgent3.mainGUI.curSelected == this.selectable)
						{
							this.image.color = new Color32(100, 0, 0, byte.MaxValue);
							return;
						}
						this.image.color = new Color32(53, 0, 29, byte.MaxValue);
						return;
					}
					else if (this.gc.playerAgent4 == this.agent && this.gc.playerAgent4.mainGUI.curSelected != null)
					{
						if (this.gc.playerAgent4.mainGUI.curSelected == this.selectable)
						{
							this.image.color = new Color32(100, 0, 0, byte.MaxValue);
							return;
						}
						this.image.color = new Color32(53, 38, 0, byte.MaxValue);
						return;
					}
				}
			}
		}
		else if (!this.findingAgent)
		{
			try
			{
				this.agent = this.mainGUI.agent;
			}
			catch
			{
				this.agent = this.worldSpaceGUI.agent;
			}
			if (!this.findingAgent)
			{
				if (base.transform.parent.transform.parent.transform.parent.name == "Player1")
				{
					base.StartCoroutine(this.WaitForPlayerAgent());
					return;
				}
				if (this.gc.coopMode)
				{
					base.StartCoroutine(this.WaitForPlayerAgent2());
					return;
				}
				if (this.gc.fourPlayerMode)
				{
					if (base.transform.parent.transform.parent.transform.parent.name == "Player2")
					{
						base.StartCoroutine(this.WaitForPlayerAgent2());
						return;
					}
					if (base.transform.parent.transform.parent.transform.parent.name == "Player3")
					{
						base.StartCoroutine(this.WaitForPlayerAgent3());
						return;
					}
					if (base.transform.parent.transform.parent.transform.parent.name == "Player4")
					{
						base.StartCoroutine(this.WaitForPlayerAgent4());
					}
				}
			}
		}
	}
}
