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

	private GalaxyManager.UserStatsAndAchievementsRetrieveListener achievementRetrieveListener;

	protected Callback<EncryptedAppTicketResponse_t> Callback_encryptedAppTicketResponse;

	private CallResult<EncryptedAppTicketResponse_t> OnEncryptedAppTicketResponseCallResult;

	public int signInTries;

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
		base.StartCoroutine(this.RealEnable());
	}

	private IEnumerator RealEnable()
	{
		this.Init();
		this.ListenersInit();
		this.SignIn();
		yield return null;
		yield break;
	}

	private void Update()
	{
		GalaxyInstance.ProcessData();
	}

	private void OnDisable()
	{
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
		if (this.achievementRetrieveListener == null)
		{
			this.achievementRetrieveListener = new GalaxyManager.UserStatsAndAchievementsRetrieveListener();
		}
		Debug.Log("ListenersInit");
		if (!this.gc.usingUWP && !this.gc.usingGDK)
		{
			this.OnEncryptedAppTicketResponseCallResult = CallResult<EncryptedAppTicketResponse_t>.Create(new CallResult<EncryptedAppTicketResponse_t>.APIDispatchDelegate(this.OnEncryptedAppTicketResponse));
		}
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
		if (this.achievementRetrieveListener != null)
		{
			this.achievementRetrieveListener.Dispose();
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
			string text = "Init failed for reason ";
			GalaxyInstance.Error error2 = error;
			Debug.LogWarning(text + ((error2 != null) ? error2.ToString() : null));
			this.galaxyFullyInitialized = false;
		}
	}

	private void SignIn()
	{
		Debug.Log("Signing user in...");
		try
		{
			if (!this.gc.usingGog)
			{
				if (!this.gc.usingUWP && !this.gc.usingGDK && SteamManager.Initialized)
				{
					Debug.Log("Steam Galaxy Sign In");
					SteamAPICall_t steamAPICall_t = SteamUser.RequestEncryptedAppTicket(null, 0);
					this.OnEncryptedAppTicketResponseCallResult.Set(steamAPICall_t, null);
				}
			}
			else
			{
				Debug.Log("Gog Galaxy Sign In");
				GalaxyInstance.User().SignInGalaxy();
				base.StartCoroutine(this.TestGalaxySignedIn());
			}
		}
		catch (GalaxyInstance.Error error)
		{
			string text = "SignIn failed for reason ";
			GalaxyInstance.Error error2 = error;
			Debug.LogWarning(text + ((error2 != null) ? error2.ToString() : null));
		}
	}

	private IEnumerator TestGalaxySignedIn()
	{
		Debug.Log("Initializing Galaxy SDK...");
		bool isSignedIn = false;
		int num;
		for (int i = 1; i <= 20; i = num + 1)
		{
			if (GalaxyManager.Instance.GalaxyFullyInitialized && GalaxyManager.Instance.IsSignedIn(true))
			{
				Debug.Log("Signed In: " + i.ToString());
				isSignedIn = true;
			}
			if (isSignedIn)
			{
				break;
			}
			yield return new WaitForSeconds(0.1f);
			num = i;
		}
		if (!isSignedIn)
		{
			Debug.Log("Failed to initiate Galaxy");
			yield return null;
			if (this.signInTries < 5)
			{
				this.signInTries++;
				try
				{
					GalaxyInstance.User().SignInGalaxy();
				}
				catch
				{
				}
				base.StartCoroutine(this.TestGalaxySignedIn());
			}
		}
		yield break;
	}

	private IEnumerator Testt()
	{
		yield return new WaitForSeconds(1f);
		Debug.Log("OnEncryptedAppTicketResponse 2: " + GalaxyInstance.User().IsLoggedOn().ToString());
		yield break;
	}

	private IEnumerator Testt2()
	{
		yield return new WaitForSeconds(1f);
		byte[] bytes = BitConverter.GetBytes(21572);
		SteamAPICall_t steamAPICall_t = SteamUser.RequestEncryptedAppTicket(bytes, bytes.Length);
		this.OnEncryptedAppTicketResponseCallResult.Set(steamAPICall_t, null);
		string[] array = new string[6];
		array[0] = "SteamUser.RequestEncryptedAppTicket(";
		int num = 1;
		byte[] array2 = bytes;
		array[num] = ((array2 != null) ? array2.ToString() : null);
		array[2] = ", ";
		array[3] = bytes.Length.ToString();
		array[4] = ") : ";
		int num2 = 5;
		SteamAPICall_t steamAPICall_t2 = steamAPICall_t;
		array[num2] = steamAPICall_t2.ToString();
		Debug.LogError(string.Concat(array));
		yield break;
	}

	private void OnEncryptedAppTicketResponse2(EncryptedAppTicketResponse_t pCallback, bool bIOFailure)
	{
		byte[] array = new byte[1024];
		uint num;
		bool encryptedAppTicket = SteamUser.GetEncryptedAppTicket(array, array.Length, out num);
		GalaxyInstance.User().SignInSteam(array, num, SteamFriends.GetPersonaName());
		string[] array2 = new string[12];
		array2[0] = "RESPONSE: ";
		array2[1] = GalaxyInstance.User().IsLoggedOn().ToString();
		array2[2] = " - ";
		array2[3] = encryptedAppTicket.ToString();
		array2[4] = " - ";
		int num2 = 5;
		byte[] array3 = array;
		array2[num2] = ((array3 != null) ? array3.ToString() : null);
		array2[6] = " - ";
		array2[7] = num.ToString();
		array2[8] = " - ";
		array2[9] = pCallback.m_eResult.ToString();
		array2[10] = " - ";
		array2[11] = 154.ToString();
		Debug.LogError(string.Concat(array2));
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
		Debug.Log(string.Concat(new string[]
		{
			"OnEncryptedAppTicketResponse: ",
			GalaxyInstance.User().IsLoggedOn().ToString(),
			" -  - ",
			pCallback.m_eResult.ToString(),
			" - ",
			154.ToString()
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
				Debug.Log("User SignedIn: " + flag.ToString());
			}
		}
		catch (GalaxyInstance.Error error)
		{
			if (!silent)
			{
				string text = "Could not check user signed in status for reason ";
				GalaxyInstance.Error error2 = error;
				Debug.LogWarning(text + ((error2 != null) ? error2.ToString() : null));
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
				Debug.Log("User logged on: " + flag.ToString());
			}
		}
		catch (GalaxyInstance.Error error)
		{
			if (!silent)
			{
				string text = "Could not check user logged on status for reason ";
				GalaxyInstance.Error error2 = error;
				Debug.LogWarning(text + ((error2 != null) ? error2.ToString() : null));
			}
		}
		return flag;
	}

	public bool IsDlcInstalled(ulong productID)
	{
		bool flag = false;
		Debug.Log("Checking is DLC " + productID.ToString() + " installed");
		try
		{
			flag = GalaxyInstance.Apps().IsDlcInstalled(productID);
			Debug.Log("DLC " + productID.ToString() + " installed " + flag.ToString());
		}
		catch (GalaxyInstance.Error error)
		{
			string text = "Could not check is DLC ";
			string text2 = productID.ToString();
			string text3 = " installed for reason ";
			GalaxyInstance.Error error2 = error;
			Debug.LogWarning(text + text2 + text3 + ((error2 != null) ? error2.ToString() : null));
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
			string text2 = "Could not check current game language for reason ";
			GalaxyInstance.Error error2 = error;
			Debug.Log(text2 + ((error2 != null) ? error2.ToString() : null));
		}
		return text;
	}

	public class AuthenticationListener : GlobalAuthListener
	{
		private GameController myGc = GameController.gameController;

		public override void OnAuthSuccess()
		{
			if (this.myGc.usingGog && !GameController.gameController.debugControls)
			{
				if (this.myGc.usingUWP || this.myGc.usingGDK)
				{
					Debug.LogError("Reverting to using UWP/GDK A");
					this.myGc.usingGog = false;
				}
				else if (SteamManager.Initialized)
				{
					Debug.LogError("Reverting to using Steam A");
					this.myGc.sessionDataBig.usingSteamReal = true;
					this.myGc.usingGog = false;
				}
			}
			Debug.Log("Successfully signed in");
			GalaxyManager.myGalaxyID = GalaxyInstance.User().GetGalaxyID();
		}

		public override void OnAuthFailure(IAuthListener.FailureReason failureReason)
		{
			if (this.myGc.usingGog && !this.myGc.debugControls)
			{
				if (this.myGc.usingUWP || this.myGc.usingGDK)
				{
					Debug.LogError("Reverting to using UWP/GDK B");
					this.myGc.usingGog = false;
				}
				else if (SteamManager.Initialized)
				{
					Debug.LogError("Reverting to using Steam B");
					this.myGc.sessionDataBig.usingSteamReal = true;
					this.myGc.usingGog = false;
				}
			}
			Debug.LogWarning("Failed to sign in for reason " + failureReason.ToString());
		}

		public override void OnAuthLost()
		{
			if (this.myGc.usingGog && !this.myGc.debugControls)
			{
				if (this.myGc.usingUWP || this.myGc.usingGDK)
				{
					Debug.LogError("Reverting to using UWP/GDK C");
					this.myGc.usingGog = false;
				}
				else if (SteamManager.Initialized)
				{
					Debug.LogError("Reverting to using Steam C");
					this.myGc.sessionDataBig.usingSteamReal = true;
					this.myGc.usingGog = false;
				}
			}
			Debug.LogWarning("Authorization lost");
		}
	}

	private class LobbyCreatedListener : GlobalLobbyCreatedListener
	{
		public override void OnLobbyCreated(GalaxyID lobbyID, LobbyCreateResult _result)
		{
			Debug.Log("OnLobbyCreated " + ((lobbyID != null) ? lobbyID.ToString() : null) + " - " + _result.ToString());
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
			GameController.gameController.networkManagerUWP.OnLobbyCreatedGog(lobbyID.GetRealID());
		}
	}

	private class LobbyListListener : GlobalLobbyListListener
	{
		public override void OnLobbyList(uint count, LobbyListResult result)
		{
			if (result == LobbyListResult.LOBBY_LIST_RESULT_SUCCESS)
			{
				Debug.Log("Retrieved Lobby List " + count.ToString());
			}
			else
			{
				Debug.LogWarning("OnLobbyList failure reason: " + result.ToString());
			}
			GameController.gameController.networkManagerUWP.OnGetLobbiesListGog(count);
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
			GameController.gameController.networkManagerUWP.OnLobbyEnteredGog(lobbyID.GetRealID());
		}
	}

	private class LobbyDataListener : GlobalLobbyDataListener
	{
		public override void OnLobbyDataUpdated(GalaxyID lobbyID, GalaxyID memberID)
		{
			if (memberID == new GalaxyID(0UL))
			{
				GameController.gameController.networkManagerUWP.OnGetLobbyInfoGog(lobbyID.GetRealID());
			}
		}
	}

	private class UserStatsAndAchievementsRetrieveListener : GlobalUserStatsAndAchievementsRetrieveListener
	{
		public bool retrieved;

		public override void OnUserStatsAndAchievementsRetrieveSuccess(GalaxyID userID)
		{
			this.retrieved = true;
			GameController.gameController.unlocks.retrievedUserStatsAndAchievementsGog = true;
			Debug.Log("User " + ((userID != null) ? userID.ToString() : null) + " stats and achievements retrieved");
		}

		public override void OnUserStatsAndAchievementsRetrieveFailure(GalaxyID userID, IUserStatsAndAchievementsRetrieveListener.FailureReason failureReason)
		{
			this.retrieved = false;
			Debug.LogWarning("User " + ((userID != null) ? userID.ToString() : null) + " stats and achievements could not be retrieved, for reason " + failureReason.ToString());
		}
	}
}
