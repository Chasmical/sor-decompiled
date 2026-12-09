using System;
using Galaxy.Api;
using Steamworks;
using UnityEngine;

public class SteamGog : MonoBehaviour
{
	public GameController gc;

	private void Awake()
	{
		this.gc = GameController.gameController;
	}

	public bool Initialized()
	{
		return this.gc.sessionDataBig.usingSteam && SteamManager.Initialized;
	}

	public string GetPersonaName()
	{
		if (this.gc.sessionDataBig.usingSteam)
		{
			return SteamFriends.GetPersonaName();
		}
		return string.Empty;
	}

	public void CreateLobby(int maxMembers)
	{
		if (this.gc.sessionDataBig.usingSteam)
		{
			SteamMatchmaking.CreateLobby(ELobbyType.k_ELobbyTypePublic, maxMembers);
		}
	}

	public void SetLobbyData(ulong id, string key, string val)
	{
		if (this.gc.sessionDataBig.usingSteam)
		{
			SteamMatchmaking.SetLobbyData((CSteamID)id, key, val);
		}
	}

	public string GetLobbyData(ulong id, string key)
	{
		if (this.gc.sessionDataBig.usingSteam)
		{
			return SteamMatchmaking.GetLobbyData((CSteamID)id, key);
		}
		return string.Empty;
	}

	public ulong GetLobbyByIndex(int indexNum)
	{
		if (this.gc.sessionDataBig.usingSteam)
		{
			return SteamMatchmaking.GetLobbyByIndex(indexNum).m_SteamID;
		}
		return 0UL;
	}

	public ulong RequestLobbyData(ulong id)
	{
		if (this.gc.sessionDataBig.usingSteam)
		{
			SteamMatchmaking.RequestLobbyData((CSteamID)id);
		}
		return 0UL;
	}

	public void LeaveLobby(ulong id)
	{
		if (this.gc.sessionDataBig.usingSteam)
		{
			SteamMatchmaking.LeaveLobby((CSteamID)id);
		}
	}

	public void RequestLobbyList()
	{
		if (this.gc.sessionDataBig.usingSteam)
		{
			SteamMatchmaking.RequestLobbyList();
		}
	}

	public string GetCurrentGameLanguage()
	{
		if (this.gc.sessionDataBig.usingSteam)
		{
			return SteamApps.GetCurrentGameLanguage();
		}
		return string.Empty;
	}

	public ulong GetID()
	{
		if (this.gc.sessionDataBig.usingSteam)
		{
			return SteamUser.GetSteamID().m_SteamID;
		}
		return 0UL;
	}

	public void SetAchievement(string achievementName)
	{
		if (this.gc.sessionDataBig.usingSteam)
		{
			SteamUserStats.SetAchievement(achievementName);
		}
	}

	public void ClearAchievement(string achievementName)
	{
		if (this.gc.sessionDataBig.usingSteam)
		{
			SteamUserStats.ClearAchievement(achievementName);
		}
	}

	public void StoreStats()
	{
		if (this.gc.sessionDataBig.usingSteam)
		{
			SteamUserStats.StoreStats();
		}
	}

	public int GetPingWith(ulong id)
	{
		int num = -1;
		try
		{
			num = GalaxyInstance.Networking().GetPingWith(GalaxyID.FromRealID(GalaxyID.IDType.ID_TYPE_LOBBY, id));
		}
		catch (GalaxyInstance.Error error)
		{
			Debug.Log(error);
		}
		return num;
	}
}
