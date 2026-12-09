using System;
using Steamworks;
using UnityEngine;

public class SteamGog : MonoBehaviour
{
	private GameController gc;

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

	public string GetLobbyData(ulong id, string key)
	{
		if (this.gc.sessionDataBig.usingSteam)
		{
			return SteamMatchmaking.GetLobbyData((CSteamID)id, "levelName");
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
}
