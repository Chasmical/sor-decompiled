using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartScreen : MonoBehaviour
{
	public ConsoleFunctions consoleFunctionsPrefab;

	public XboxFunctions xboxFunctionsPrefab;

	public SwitchFunctions switchFunctionsPrefab;

	public PS4Functions PS4FunctionsPrefab;

	public GameResources gameResourcesPrefab;

	public ChunkLoad chunkLoadPrefab;

	public AudioHandler audioHandlerPrefab;

	public ConsoleFunctions consoleFunctions;

	public GameResources gameResources;

	public ChunkLoad chunkLoad;

	public AudioHandler audioHandler;

	public Text loadText;

	public float loadTextCount;

	public bool consoleInitialized;

	public bool consoleVersion;

	private float timeUntilStart;

	private bool startedGame;

	private void Start()
	{
		Debug.Log("Instantiate GameResources");
		if (GameObject.Find("GameResources") == null)
		{
			this.gameResources = global::UnityEngine.Object.Instantiate<GameResources>(this.gameResourcesPrefab);
			this.gameResources.name = "GameResources";
		}
		else
		{
			this.gameResources = GameObject.Find("GameResources").GetComponent<GameResources>();
		}
		this.gameResources.RealAwake();
		Debug.Log("Instantiate ChunkLoad");
		if (GameObject.Find("ChunkLoad") == null)
		{
			this.chunkLoad = global::UnityEngine.Object.Instantiate<ChunkLoad>(this.chunkLoadPrefab);
			this.chunkLoad.name = "ChunkLoad";
		}
		else
		{
			this.chunkLoad = GameObject.Find("ChunkLoad").GetComponent<ChunkLoad>();
		}
		this.chunkLoad.RealAwake();
		Debug.Log("Instantiate AudioHandler");
		if (GameObject.Find("AudioHandler") == null)
		{
			this.audioHandler = global::UnityEngine.Object.Instantiate<AudioHandler>(this.audioHandlerPrefab);
			this.audioHandler.name = "AudioHandler";
		}
		else
		{
			this.audioHandler = GameObject.Find("AudioHandler").GetComponent<AudioHandler>();
		}
		this.audioHandler.RealAwake();
		if (this.consoleVersion)
		{
			Debug.Log("Instantiate ConsoleFunctions (StartScreen)");
			this.consoleFunctions = global::UnityEngine.Object.Instantiate<ConsoleFunctions>(this.consoleFunctionsPrefab);
			this.consoleFunctions.name = "ConsoleFunctions";
			this.consoleFunctions.InitializeConsole();
		}
		this.loadText.text = ". ";
	}

	public void CreateXboxFunctionsObject()
	{
	}

	public void InitializeXbox()
	{
	}

	public void SetConsoleInitialized()
	{
		this.consoleInitialized = true;
		this.consoleFunctions.consoleInitialized = true;
	}

	private void Update()
	{
		if (this.consoleInitialized || !this.consoleVersion)
		{
			this.timeUntilStart += 1f;
			if (this.timeUntilStart >= 0f && !this.startedGame)
			{
				this.startedGame = true;
				Debug.Log("STARTING GAME");
				SceneManager.LoadSceneAsync("MainGame");
			}
		}
		this.loadTextCount += 1f;
		if (this.loadTextCount > 330f)
		{
			this.loadTextCount = 1f;
			this.loadText.text = string.Empty;
			Text text = this.loadText;
			text.text += ". ";
		}
		if (this.loadTextCount % 30f == 0f)
		{
			Text text2 = this.loadText;
			text2.text += ". ";
		}
	}
}
