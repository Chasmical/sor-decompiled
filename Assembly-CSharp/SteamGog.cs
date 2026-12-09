using System;
using Galaxy.Api;
using Steamworks;
using UnityEngine;

public class SteamGog : MonoBehaviour
{
	public GameController gc;

	public bool usingGalaxy;

	private void Awake()
	{
		this.gc = GameController.gameController;
	}

	public bool Initialized()
	{
		if (this.usingGalaxy)
		{
			return GalaxyManager.Instance.GalaxyFullyInitialized && GalaxyInstance.User().SignedIn();
		}
		return this.gc.sessionDataBig.usingSteam && SteamManager.Initialized;
	}

	public string GetPersonaName()
	{
		if (this.usingGalaxy)
		{
			return GalaxyInstance.Friends().GetPersonaName();
		}
		if (this.gc.sessionDataBig.usingSteam)
		{
			return SteamFriends.GetPersonaName();
		}
		return string.Empty;
	}

	public void CreateLobby(int maxMembers)
	{
		if (this.usingGalaxy)
		{
			Debug.LogError("CREATELOBBY");
			try
			{
				GalaxyInstance.Matchmaking().CreateLobby(LobbyType.LOBBY_TYPE_PUBLIC, (uint)maxMembers, true, LobbyTopologyType.LOBBY_TOPOLOGY_TYPE_STAR);
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogWarning("Could not create lobby for reason: " + error);
			}
			return;
		}
		if (this.gc.sessionDataBig.usingSteam)
		{
			SteamMatchmaking.CreateLobby(ELobbyType.k_ELobbyTypePublic, maxMembers);
		}
	}

	public void SetLobbyData(ulong id, string key, string val)
	{
		if (this.usingGalaxy)
		{
			Debug.LogError("SET: " + id);
			if (id != 0UL)
			{
				GalaxyInstance.Matchmaking().SetLobbyData(GalaxyID.FromRealID(GalaxyID.IDType.ID_TYPE_LOBBY, id), key, val);
			}
			return;
		}
		if (this.gc.sessionDataBig.usingSteam)
		{
			SteamMatchmaking.SetLobbyData((CSteamID)id, key, val);
		}
	}

	public string GetLobbyData(ulong id, string key)
	{
		if (this.usingGalaxy)
		{
			return GalaxyInstance.Matchmaking().GetLobbyData(GalaxyID.FromRealID(GalaxyID.IDType.ID_TYPE_LOBBY, id), key);
		}
		if (this.gc.sessionDataBig.usingSteam)
		{
			return SteamMatchmaking.GetLobbyData((CSteamID)id, key);
		}
		return string.Empty;
	}

	public ulong GetLobbyByIndex(int indexNum)
	{
		if (this.usingGalaxy)
		{
			return GalaxyInstance.Matchmaking().GetLobbyByIndex((uint)indexNum).GetRealID();
		}
		if (this.gc.sessionDataBig.usingSteam)
		{
			return SteamMatchmaking.GetLobbyByIndex(indexNum).m_SteamID;
		}
		return 0UL;
	}

	public ulong RequestLobbyData(ulong id)
	{
		if (this.usingGalaxy)
		{
			GalaxyInstance.Matchmaking().RequestLobbyData(GalaxyID.FromRealID(GalaxyID.IDType.ID_TYPE_LOBBY, id));
			return 0UL;
		}
		if (this.gc.sessionDataBig.usingSteam)
		{
			SteamMatchmaking.RequestLobbyData((CSteamID)id);
		}
		return 0UL;
	}

	public void LeaveLobby(ulong id)
	{
		if (this.usingGalaxy)
		{
			GalaxyInstance.Matchmaking().LeaveLobby(GalaxyID.FromRealID(GalaxyID.IDType.ID_TYPE_LOBBY, id));
			return;
		}
		if (this.gc.sessionDataBig.usingSteam)
		{
			SteamMatchmaking.LeaveLobby((CSteamID)id);
		}
	}

	public void RequestLobbyList()
	{
		if (this.usingGalaxy)
		{
			GalaxyInstance.Matchmaking().RequestLobbyList();
			return;
		}
		if (this.gc.sessionDataBig.usingSteam)
		{
			SteamMatchmaking.RequestLobbyList();
		}
	}

	public string GetCurrentGameLanguage()
	{
		if (this.usingGalaxy)
		{
			return GalaxyInstance.Apps().GetCurrentGameLanguage();
		}
		if (this.gc.sessionDataBig.usingSteam)
		{
			return SteamApps.GetCurrentGameLanguage();
		}
		return string.Empty;
	}

	public ulong GetID()
	{
		if (this.usingGalaxy)
		{
			return GalaxyInstance.User().GetGalaxyID().GetRealID();
		}
		if (this.gc.sessionDataBig.usingSteam)
		{
			return SteamUser.GetSteamID().m_SteamID;
		}
		return 0UL;
	}

	public void SetAchievement(string achievementName)
	{
		if (this.usingGalaxy)
		{
			GalaxyInstance.Stats().SetAchievement(achievementName);
			return;
		}
		if (this.gc.sessionDataBig.usingSteam)
		{
			SteamUserStats.SetAchievement(achievementName);
		}
	}

	public void ClearAchievement(string achievementName)
	{
		if (this.usingGalaxy)
		{
			GalaxyInstance.Stats().ClearAchievement(achievementName);
			return;
		}
		if (this.gc.sessionDataBig.usingSteam)
		{
			SteamUserStats.ClearAchievement(achievementName);
		}
	}

	public void StoreStats()
	{
		if (this.usingGalaxy)
		{
			GalaxyInstance.Stats().StoreStatsAndAchievements();
			return;
		}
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
