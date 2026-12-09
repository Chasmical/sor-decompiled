using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking;
using UnityEngine.UI;

[NetworkSettings(channel = 0, sendInterval = 0.1f)]
public class Chatlog : NetworkBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public GameController gc;

	public GameObject go;

	public GameObject scrollView;

	public Text chatlogText;

	public GameObject scrollBarGo;

	public Scrollbar scrollBar;

	public GameObject inputFieldGo;

	public InputField inputField;

	public bool inputFieldWasFocused;

	public float timeUntilHide;

	public float standardTimeUntilHide;

	public bool chatting;

	public int numLines;

	public bool overChatlog;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.go = base.gameObject;
		this.scrollView = base.transform.Find("ChatlogScrollView").gameObject;
		this.chatlogText = base.transform.Find("ChatlogScrollView").transform.Find("ChatlogContent").transform.Find("ChatlogText").GetComponent<Text>();
		this.scrollBarGo = base.transform.Find("ChatlogScrollbar").gameObject;
		this.scrollBar = base.transform.Find("ChatlogScrollbar").GetComponent<Scrollbar>();
		this.inputFieldGo = base.transform.Find("ChatlogInput").gameObject;
		this.inputField = base.transform.Find("ChatlogInput").GetComponent<InputField>();
		this.standardTimeUntilHide = 12f;
		this.timeUntilHide = this.standardTimeUntilHide;
		if (this.gc.consoleVersion)
		{
			if (this.gc.ps4Version)
			{
				base.transform.localPosition = new Vector3(base.transform.localPosition.x, 30f, base.transform.localPosition.z);
			}
			else
			{
				base.transform.localPosition = new Vector3(base.transform.localPosition.x, -40f, base.transform.localPosition.z);
			}
			this.scrollBar.transform.Find("PanelEdges").gameObject.SetActive(false);
			this.scrollBar.transform.Find("Sliding Area").gameObject.SetActive(false);
		}
	}

	public void OnPointerEnter(PointerEventData data)
	{
		this.overChatlog = true;
	}

	public void OnPointerExit(PointerEventData data)
	{
		this.overChatlog = false;
	}

	public void SelectInput()
	{
		this.inputField.Select();
		this.scrollView.SetActive(true);
		this.scrollBar.gameObject.SetActive(true);
		base.StartCoroutine(this.ScrollToBottom());
		this.gc.playerAgent.gun.dontAttackOneFrame = true;
	}

	public void OpenedChatNoInput()
	{
		this.scrollView.SetActive(true);
		this.scrollBar.gameObject.SetActive(true);
		base.StartCoroutine(this.ScrollToBottom());
		this.timeUntilHide = this.standardTimeUntilHide;
	}

	public void PlayerEntersInput()
	{
		if (this.inputField.text != "")
		{
			this.gc.playerAgent.objectMult.SendChatMessage(this.inputField.text);
			this.inputField.text = "";
		}
		EventSystem.current.SetSelectedGameObject(null);
	}

	public void AddChatlogText(string newText, bool scrollToBottom)
	{
		this.chatlogText.text = this.chatlogText.text + "\n" + newText;
		this.numLines = this.chatlogText.cachedTextGenerator.lines.Count;
		if (this.numLines > 50)
		{
			int num = this.numLines - 50;
			for (int i = 0; i < num; i++)
			{
				string text = this.chatlogText.text.Substring(this.chatlogText.text.IndexOf("\n") + 1);
				this.chatlogText.text = text;
				this.numLines--;
			}
		}
		this.scrollView.SetActive(true);
		this.scrollBar.gameObject.SetActive(true);
		if (scrollToBottom)
		{
			base.StartCoroutine(this.ScrollToBottom());
		}
		this.timeUntilHide = this.standardTimeUntilHide;
	}

	public void ResetChatlog()
	{
		try
		{
			this.chatlogText.text = "";
			this.chatting = false;
			this.numLines = 0;
			this.timeUntilHide = 0f;
			this.scrollView.SetActive(false);
			this.scrollBar.gameObject.SetActive(false);
			this.inputField.gameObject.SetActive(false);
		}
		catch
		{
		}
	}

	public IEnumerator ScrollToBottom()
	{
		this.scrollBar.value = 1f;
		this.scrollBar.value = 0f;
		int num;
		for (int i = 0; i < 10; i = num + 1)
		{
			yield return null;
			this.scrollBar.value = 0f;
			num = i;
		}
		yield break;
	}

	public IEnumerator RetainCurrentVal()
	{
		float myVal = this.scrollBar.value;
		int num;
		for (int i = 0; i < 10; i = num + 1)
		{
			yield return null;
			this.scrollBar.value = myVal;
			num = i;
		}
		yield break;
	}

	public void TextChanged()
	{
		if (this.gc.linuxVersion)
		{
			this.inputField.text = this.gc.linuxFixString(this.inputField.text);
		}
	}

	private void Update()
	{
		if (EventSystem.current.currentSelectedGameObject == this.inputFieldGo)
		{
			this.chatting = true;
		}
		else
		{
			this.chatting = false;
		}
		if (this.inputField.isFocused)
		{
			if (!this.inputFieldWasFocused)
			{
				this.SelectInput();
			}
			this.inputFieldWasFocused = true;
			this.gc.playerControl.SetCantPressGameplayButtons("Chatlog", 1, 0);
			this.timeUntilHide = this.standardTimeUntilHide;
			return;
		}
		if (this.inputFieldWasFocused)
		{
			this.inputFieldWasFocused = false;
			if (!this.gc.cinematic)
			{
				this.gc.playerControl.SetCantPressGameplayButtons("Chatlog", 0, 0);
			}
		}
		if (this.scrollBar.value > 0f && this.scrollBarGo.activeSelf)
		{
			this.timeUntilHide = this.standardTimeUntilHide;
		}
		if (this.inputField.text != "" && this.inputField.text != null)
		{
			this.timeUntilHide = this.standardTimeUntilHide;
		}
		if (this.timeUntilHide > 0f)
		{
			if (!this.gc.mainGUI.openedCharacterSelect || this.gc.mainGUI.openedCharacterCreation)
			{
				this.timeUntilHide -= Time.deltaTime;
			}
			if (this.timeUntilHide <= 0f)
			{
				this.scrollView.SetActive(false);
				this.scrollBar.gameObject.SetActive(false);
				this.inputField.gameObject.SetActive(false);
			}
		}
	}

	private void UNetVersion()
	{
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag;
		return flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
	}

	public override void PreStartClient()
	{
	}
}
