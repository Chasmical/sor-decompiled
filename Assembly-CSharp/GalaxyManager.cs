using System;
using System.Collections;
using Galaxy.Api;
using Steamworks;
using UnityEngine;

public class GalaxyManager : MonoBehaviour
{
	private readonly string clientID = "52455613884169645";

	private readonly string clientSecret = "4a453042f28b9e414fd51fa57603efd2320b687b702e78b90062a246f475b2ec";

	public static GalaxyManager Instance;

	private static GalaxyID myGalaxyID;

	private bool galaxyFullyInitialized;

	public GalaxyManager.AuthenticationListener authListener;

	private GameController gc;

	private GalaxyManager.LobbyCreatedListener lobbyCreatedListener;

	private GalaxyManager.LobbyListListener lobbyListListener;

	private GalaxyManager.LobbyEnteredListener lobbyEnteredListener;

	private GalaxyManager.LobbyDataListener lobbyDataListener;

	protected Callback<EncryptedAppTicketResponse_t> Callback_encryptedAppTicketResponse;

	private CallResult<EncryptedAppTicketResponse_t> OnEncryptedAppTicketResponseCallResult;

	public GalaxyID MyGalaxyID
	{
		get
		{
			return GalaxyManager.myGalaxyID;
		}
	}

	public bool GalaxyFullyInitialized
	{
		get
		{
			return this.galaxyFullyInitialized;
		}
	}

	private void Awake()
	{
		this.gc = GameController.gameController;
		if (GalaxyManager.Instance == null)
		{
			GalaxyManager.Instance = this;
			global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			return;
		}
		global::UnityEngine.Object.Destroy(this);
	}

	private void OnEnable()
	{
		this.Init();
		this.ListenersInit();
		this.SignIn();
	}

	private void Update()
	{
		GalaxyInstance.ProcessData();
	}

	private void OnDisable()
	{
		Debug.LogError("DISABLE GALAXYMANAGER");
		this.Callback_encryptedAppTicketResponse.Unregister();
		this.ListenersDispose();
	}

	private void OnDestroy()
	{
		GalaxyInstance.Shutdown(true);
		GalaxyManager.Instance = null;
		global::UnityEngine.Object.Destroy(this);
	}

	private void ListenersInit()
	{
		if (this.authListener == null)
		{
			this.authListener = new GalaxyManager.AuthenticationListener();
		}
		if (this.lobbyCreatedListener == null)
		{
			this.lobbyCreatedListener = new GalaxyManager.LobbyCreatedListener();
		}
		if (this.lobbyListListener == null)
		{
			this.lobbyListListener = new GalaxyManager.LobbyListListener();
		}
		if (this.lobbyEnteredListener == null)
		{
			this.lobbyEnteredListener = new GalaxyManager.LobbyEnteredListener();
		}
		if (this.lobbyDataListener == null)
		{
			this.lobbyDataListener = new GalaxyManager.LobbyDataListener();
		}
		Debug.Log("ListenersInit");
		this.OnEncryptedAppTicketResponseCallResult = CallResult<EncryptedAppTicketResponse_t>.Create(new CallResult<EncryptedAppTicketResponse_t>.APIDispatchDelegate(this.OnEncryptedAppTicketResponse));
	}

	private void ListenersDispose()
	{
		if (this.authListener != null)
		{
			this.authListener.Dispose();
		}
		if (this.lobbyCreatedListener != null)
		{
			this.lobbyCreatedListener.Dispose();
		}
		if (this.lobbyListListener != null)
		{
			this.lobbyListListener.Dispose();
		}
		if (this.lobbyEnteredListener != null)
		{
			this.lobbyEnteredListener.Dispose();
		}
		if (this.lobbyDataListener != null)
		{
			this.lobbyDataListener.Dispose();
		}
	}

	private void Init()
	{
		InitParams initParams = new InitParams(this.clientID, this.clientSecret);
		Debug.Log("Initializing GalaxyPeer instance...");
		try
		{
			GalaxyInstance.Init(initParams);
			this.galaxyFullyInitialized = true;
		}
		catch (GalaxyInstance.Error error)
		{
			Debug.LogWarning("Init failed for reason " + error);
			this.galaxyFullyInitialized = false;
		}
	}

	private void SignIn()
	{
		Debug.Log("Signing user in...");
		try
		{
			if (SteamManager.Initialized && !this.gc.usingGog)
			{
				Debug.Log("Steam Galaxy Sign In");
				SteamAPICall_t steamAPICall_t = SteamUser.RequestEncryptedAppTicket(null, 0);
				this.OnEncryptedAppTicketResponseCallResult.Set(steamAPICall_t, null);
			}
			else if (this.gc.usingGog)
			{
				Debug.Log("Gog Galaxy Sign In");
				GalaxyInstance.User().SignInGalaxy();
				base.StartCoroutine(this.TestGalaxySignedIn());
			}
		}
		catch (GalaxyInstance.Error error)
		{
			Debug.LogWarning("SignIn failed for reason " + error);
		}
	}

	private IEnumerator TestGalaxySignedIn()
	{
		Debug.Log("Initializing Galaxy SDK...");
		bool isSignedIn = false;
		for (int i = 1; i <= 50; i++)
		{
			if (GalaxyManager.Instance.GalaxyFullyInitialized)
			{
				Debug.Log("Galaxy Initialized");
				Debug.Log("Signing in...");
				if (GalaxyManager.Instance.IsSignedIn(false))
				{
					Debug.Log("Signed In");
					isSignedIn = true;
				}
			}
			if (isSignedIn)
			{
				break;
			}
			yield return new WaitForSeconds(0.1f);
		}
		if (!isSignedIn)
		{
			Debug.Log("Failed to initiate Galaxy");
		}
		yield break;
	}

	private IEnumerator Testt()
	{
		yield return new WaitForSeconds(1f);
		Debug.Log("OnEncryptedAppTicketResponse 2: " + GalaxyInstance.User().IsLoggedOn());
		yield break;
	}

	private IEnumerator Testt2()
	{
		yield return new WaitForSeconds(1f);
		byte[] k_unSecretData = BitConverter.GetBytes(21572);
		SteamAPICall_t handle = SteamUser.RequestEncryptedAppTicket(k_unSecretData, k_unSecretData.Length);
		this.OnEncryptedAppTicketResponseCallResult.Set(handle, null);
		Debug.LogError(string.Concat(new object[] { "SteamUser.RequestEncryptedAppTicket(", k_unSecretData, ", ", k_unSecretData.Length, ") : ", handle }));
		yield break;
	}

	private void OnEncryptedAppTicketResponse2(EncryptedAppTicketResponse_t pCallback, bool bIOFailure)
	{
		byte[] array = new byte[1024];
		uint num;
		bool encryptedAppTicket = SteamUser.GetEncryptedAppTicket(array, array.Length, out num);
		GalaxyInstance.User().SignInSteam(array, num, SteamFriends.GetPersonaName());
		Debug.LogError(string.Concat(new object[]
		{
			"RESPONSE: ",
			GalaxyInstance.User().IsLoggedOn(),
			" - ",
			encryptedAppTicket,
			" - ",
			array,
			" - ",
			num,
			" - ",
			pCallback.m_eResult,
			" - ",
			154
		}));
		Debug.LogError(SteamUtils.GetAppID());
	}

	private void OnEncryptedAppTicketResponse(EncryptedAppTicketResponse_t pCallback, bool bIOFailure)
	{
		string personaName = SteamFriends.GetPersonaName();
		byte[] array = new byte[1024];
		if (pCallback.m_eResult != EResult.k_EResultOK)
		{
			return;
		}
		uint num;
		if (!SteamUser.GetEncryptedAppTicket(array, array.Length, out num))
		{
			return;
		}
		GalaxyInstance.User().SignInSteam(array, num, personaName);
		Debug.Log(string.Concat(new object[]
		{
			"OnEncryptedAppTicketResponse: ",
			GalaxyInstance.User().IsLoggedOn(),
			" -  - ",
			pCallback.m_eResult,
			" - ",
			154
		}));
		base.StartCoroutine(this.TestGalaxySignedIn());
		base.StartCoroutine(this.Testt());
	}

	public bool IsSignedIn(bool silent = false)
	{
		bool flag = false;
		if (!silent)
		{
			Debug.Log("Checking SignedIn status...");
		}
		try
		{
			flag = GalaxyInstance.User().SignedIn();
			if (!silent)
			{
				Debug.Log("User SignedIn: " + flag);
			}
		}
		catch (GalaxyInstance.Error error)
		{
			if (!silent)
			{
				Debug.LogWarning("Could not check user signed in status for reason " + error);
			}
		}
		return flag;
	}

	public bool IsLoggedOn(bool silent = false)
	{
		bool flag = false;
		if (!silent)
		{
			Debug.Log("Checking LoggedOn status...");
		}
		try
		{
			flag = GalaxyInstance.User().IsLoggedOn();
			if (!silent)
			{
				Debug.Log("User logged on: " + flag);
			}
		}
		catch (GalaxyInstance.Error error)
		{
			if (!silent)
			{
				Debug.LogWarning("Could not check user logged on status for reason " + error);
			}
		}
		return flag;
	}

	public bool IsDlcInstalled(ulong productID)
	{
		bool flag = false;
		Debug.Log("Checking is DLC " + productID + " installed");
		try
		{
			flag = GalaxyInstance.Apps().IsDlcInstalled(productID);
			Debug.Log(string.Concat(new object[] { "DLC ", productID, " installed ", flag }));
		}
		catch (GalaxyInstance.Error error)
		{
			Debug.LogWarning(string.Concat(new object[] { "Could not check is DLC ", productID, " installed for reason ", error }));
		}
		return flag;
	}

	public string GetCurrentGameLanguage()
	{
		string text = null;
		Debug.Log("Checking current game language");
		try
		{
			text = GalaxyInstance.Apps().GetCurrentGameLanguage();
			Debug.Log("Current game language is " + text);
		}
		catch (GalaxyInstance.Error error)
		{
			Debug.Log("Could not check current game language for reason " + error);
		}
		return text;
	}

	public class AuthenticationListener : GlobalAuthListener
	{
		public override void OnAuthSuccess()
		{
			Debug.Log("Successfully signed in");
			GalaxyManager.myGalaxyID = GalaxyInstance.User().GetGalaxyID();
		}

		public override void OnAuthFailure(IAuthListener.FailureReason failureReason)
		{
			Debug.LogWarning("Failed to sign in for reason " + failureReason);
		}

		public override void OnAuthLost()
		{
			Debug.LogWarning("Authorization lost");
		}
	}

	private class LobbyCreatedListener : GlobalLobbyCreatedListener
	{
		public override void OnLobbyCreated(GalaxyID lobbyID, LobbyCreateResult _result)
		{
			Debug.Log(string.Concat(new object[] { "OnLobbyCreated ", lobbyID, " - ", _result }));
			if (_result != LobbyCreateResult.LOBBY_CREATE_RESULT_SUCCESS)
			{
				if (_result == LobbyCreateResult.LOBBY_CREATE_RESULT_ERROR)
				{
					Debug.Log("Lobby created -- failure ...");
				}
			}
			else
			{
				Debug.Log("Lobby created -- SUCCESS!");
			}
			GameController.gameController.networkManagerExtra.OnLobbyCreatedGog(lobbyID.GetRealID());
		}
	}

	private class LobbyListListener : GlobalLobbyListListener
	{
		public override void OnLobbyList(uint count, LobbyListResult result)
		{
			if (result == LobbyListResult.LOBBY_LIST_RESULT_SUCCESS)
			{
				Debug.Log("Retrieved Lobby List " + count);
			}
			else
			{
				Debug.LogWarning("OnLobbyList failure reason: " + result);
			}
			GameController.gameController.networkManagerExtra.OnGetLobbiesListGog(count);
		}
	}

	private class LobbyEnteredListener : GlobalLobbyEnteredListener
	{
		public override void OnLobbyEntered(GalaxyID lobbyID, LobbyEnterResult _result)
		{
			switch (_result)
			{
			case LobbyEnterResult.LOBBY_ENTER_RESULT_SUCCESS:
				Debug.Log("Entered Lobby");
				break;
			case LobbyEnterResult.LOBBY_ENTER_RESULT_LOBBY_DOES_NOT_EXIST:
				Debug.LogError("Lobby does not exist");
				break;
			case LobbyEnterResult.LOBBY_ENTER_RESULT_LOBBY_IS_FULL:
				Debug.LogError("Lobby is full");
				break;
			case LobbyEnterResult.LOBBY_ENTER_RESULT_ERROR:
				Debug.LogError("Unspecified error");
				break;
			}
			GameController.gameController.networkManagerExtra.OnLobbyEnteredGog(lobbyID.GetRealID());
		}
	}

	private class LobbyDataListener : GlobalLobbyDataListener
	{
		public override void OnLobbyDataUpdated(GalaxyID lobbyID, GalaxyID memberID)
		{
			if (memberID == new GalaxyID(0UL))
			{
				GameController.gameController.networkManagerExtra.OnGetLobbyInfoGog(lobbyID.GetRealID());
			}
		}
	}
}
