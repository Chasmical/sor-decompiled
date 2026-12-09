using System;
using System.Collections;
using Galaxy.Api;
using Steamworks;
using UnityEngine;

public class Testing : MonoBehaviour
{
	private CallResult<EncryptedAppTicketResponse_t> OnEncryptedAppTicketResponseCallResult;

	private readonly string clientID = "52455613884169645";

	private readonly string clientSecret = "4a453042f28b9e414fd51fa57603efd2320b687b702e78b90062a246f475b2ec";

	public Testing.AuthenticationListener authListener;

	private bool galaxyFullyInitialized;

	public static Testing Instance;

	public bool GalaxyFullyInitialized
	{
		get
		{
			return this.galaxyFullyInitialized;
		}
	}

	private void Awake()
	{
		if (Testing.Instance == null)
		{
			Testing.Instance = this;
			global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			return;
		}
		global::UnityEngine.Object.Destroy(this);
	}

	private void Start()
	{
		GalaxyInstance.Init(new InitParams(this.clientID, this.clientSecret));
		this.authListener = new Testing.AuthenticationListener();
		this.OnEncryptedAppTicketResponseCallResult = CallResult<EncryptedAppTicketResponse_t>.Create(new CallResult<EncryptedAppTicketResponse_t>.APIDispatchDelegate(this.OnEncryptedAppTicketResponse));
		SteamAPICall_t steamAPICall_t = SteamUser.RequestEncryptedAppTicket(null, 0);
		this.OnEncryptedAppTicketResponseCallResult.Set(steamAPICall_t, null);
	}

	private void OnEncryptedAppTicketResponse(EncryptedAppTicketResponse_t pCallback, bool bIOFailure)
	{
		SteamFriends.GetPersonaName();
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
		GalaxyInstance.User().SignInGalaxy();
		Debug.LogError(string.Concat(new string[]
		{
			"RESPONSE: ",
			GalaxyInstance.User().IsLoggedOn().ToString(),
			" -  - ",
			pCallback.m_eResult.ToString(),
			" - ",
			154.ToString()
		}));
		base.StartCoroutine(this.TestGalaxySignedIn());
	}

	private IEnumerator TestGalaxySignedIn()
	{
		Debug.Log("Initializing Galaxy SDK...");
		bool isSignedIn = false;
		int num;
		for (int i = 1; i <= 50; i = num + 1)
		{
			if (Testing.Instance.GalaxyFullyInitialized)
			{
				Debug.Log("Galaxy Initialized");
				Debug.Log("Signing in...");
				if (Testing.Instance.IsSignedIn(false))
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
			num = i;
		}
		if (!isSignedIn)
		{
			Debug.Log("Failed to initiate Galaxy");
		}
		yield break;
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

	public class AuthenticationListener : GlobalAuthListener
	{
		public override void OnAuthSuccess()
		{
			Debug.Log("Successfully signed in");
		}

		public override void OnAuthFailure(IAuthListener.FailureReason failureReason)
		{
			Debug.LogWarning("Failed to sign in for reason " + failureReason.ToString());
		}

		public override void OnAuthLost()
		{
			Debug.LogWarning("Authorization lost");
		}
	}
}
