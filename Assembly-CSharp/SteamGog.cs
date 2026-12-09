using System;
using System.IO;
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
		if (this.gc.usingGalaxy && this.gc.usingGog)
		{
			return !(GalaxyManager.Instance == null) && GalaxyManager.Instance.GalaxyFullyInitialized && GalaxyInstance.User().SignedIn();
		}
		try
		{
			return SteamManager.Initialized;
		}
		catch
		{
		}
		return false;
	}

	public bool LoggedOn()
	{
		if (this.gc.usingGalaxy && this.gc.usingGog)
		{
			return !(GalaxyManager.Instance == null) && GalaxyManager.Instance.GalaxyFullyInitialized && GalaxyInstance.User().IsLoggedOn();
		}
		try
		{
			return SteamManager.Initialized;
		}
		catch
		{
		}
		return false;
	}

	public string GetPersonaName()
	{
		if (this.gc.usingGalaxy && this.gc.usingGog)
		{
			try
			{
				return GalaxyInstance.Friends().GetPersonaName();
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogError("GetPersonaName Error: " + error);
			}
		}
		if (this.gc.sessionDataBig.usingSteam)
		{
			return SteamFriends.GetPersonaName();
		}
		return string.Empty;
	}

	public void CreateLobby(int maxMembers)
	{
		if (this.gc.usingGalaxy)
		{
			try
			{
				GalaxyInstance.Matchmaking().CreateLobby(LobbyType.LOBBY_TYPE_PUBLIC, (uint)maxMembers, true, LobbyTopologyType.LOBBY_TOPOLOGY_TYPE_STAR);
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogWarning("CreateLobby Error: " + error);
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
		if (this.gc.usingGalaxy)
		{
			if (id != 0UL)
			{
				try
				{
					GalaxyInstance.Matchmaking().SetLobbyData(GalaxyID.FromRealID(GalaxyID.IDType.ID_TYPE_LOBBY, id), key, val);
				}
				catch (GalaxyInstance.Error error)
				{
					Debug.LogError(string.Concat(new object[] { "SetLobbyData Error: ", id, " - ", key, " - ", val, " - ", error }));
				}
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
		if (this.gc.usingGalaxy)
		{
			try
			{
				return GalaxyInstance.Matchmaking().GetLobbyData(GalaxyID.FromRealID(GalaxyID.IDType.ID_TYPE_LOBBY, id), key);
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogError(string.Concat(new object[] { "GetLobbyData Error: ", id, " - ", key, " - ", error }));
			}
			return string.Empty;
		}
		if (this.gc.sessionDataBig.usingSteam)
		{
			return SteamMatchmaking.GetLobbyData((CSteamID)id, key);
		}
		return string.Empty;
	}

	public ulong GetLobbyByIndex(int indexNum)
	{
		if (this.gc.usingGalaxy)
		{
			try
			{
				return GalaxyInstance.Matchmaking().GetLobbyByIndex((uint)indexNum).GetRealID();
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogError(string.Concat(new object[] { "GetLobbyDataByIndex Error: ", indexNum, " - ", error }));
			}
			return 0UL;
		}
		if (this.gc.sessionDataBig.usingSteam)
		{
			return SteamMatchmaking.GetLobbyByIndex(indexNum).m_SteamID;
		}
		return 0UL;
	}

	public ulong RequestLobbyData(ulong id)
	{
		if (this.gc.usingGalaxy)
		{
			try
			{
				GalaxyInstance.Matchmaking().RequestLobbyData(GalaxyID.FromRealID(GalaxyID.IDType.ID_TYPE_LOBBY, id));
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogError(string.Concat(new object[] { "RequestLobbyData Error: ", id, " - ", error }));
			}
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
		if (this.gc.usingGalaxy)
		{
			try
			{
				GalaxyInstance.Matchmaking().LeaveLobby(GalaxyID.FromRealID(GalaxyID.IDType.ID_TYPE_LOBBY, id));
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogError(string.Concat(new object[] { "LeaveLobby Error: ", id, " - ", error }));
			}
			return;
		}
		if (this.gc.sessionDataBig.usingSteam)
		{
			SteamMatchmaking.LeaveLobby((CSteamID)id);
		}
	}

	public void RequestLobbyList()
	{
		if (this.gc.usingGalaxy)
		{
			try
			{
				GalaxyInstance.Matchmaking().RequestLobbyList();
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogError("RequestLobbyList Error: " + error);
			}
			return;
		}
		if (this.gc.sessionDataBig.usingSteam)
		{
			SteamMatchmaking.RequestLobbyList();
		}
	}

	public string GetCurrentGameLanguage()
	{
		if (this.gc.usingGalaxy && this.gc.usingGog)
		{
			try
			{
				return GalaxyInstance.Apps().GetCurrentGameLanguage();
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogError("GetCurrentGameLanguage Error: " + error);
			}
			return string.Empty;
		}
		if (!this.gc.consoleVersion)
		{
			return SteamApps.GetCurrentGameLanguage();
		}
		return string.Empty;
	}

	public ulong GetID()
	{
		if (this.gc.usingGalaxy && this.gc.usingGog)
		{
			try
			{
				return GalaxyInstance.User().GetGalaxyID().GetRealID();
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogError("GetID Error: " + error);
			}
			return 0UL;
		}
		if (this.gc.sessionDataBig.usingSteam)
		{
			return SteamUser.GetSteamID().m_SteamID;
		}
		return 0UL;
	}

	public void SetAchievement(string achievementName)
	{
		if (this.gc.usingGalaxy && this.gc.usingGog)
		{
			try
			{
				GalaxyInstance.Stats().SetAchievement(achievementName);
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogError(string.Concat(new object[] { "Error: Failed to set achievement - ", achievementName, " - ", error }));
			}
			return;
		}
		if (this.gc.sessionDataBig.usingSteam)
		{
			SteamUserStats.SetAchievement(achievementName);
		}
	}

	public void ClearAchievement(string achievementName)
	{
		if (this.gc.usingGalaxy && this.gc.usingGog)
		{
			try
			{
				GalaxyInstance.Stats().ClearAchievement(achievementName);
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogError(string.Concat(new object[] { "Error: Failed to clear achievement - ", achievementName, " - ", error }));
			}
			return;
		}
		if (this.gc.sessionDataBig.usingSteam)
		{
			SteamUserStats.ClearAchievement(achievementName);
		}
	}

	public void StoreStats()
	{
		if (this.gc.usingGalaxy && this.gc.usingGog)
		{
			try
			{
				GalaxyInstance.Stats().StoreStatsAndAchievements();
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogError("Error: Failed to store stats - " + error);
			}
			return;
		}
		if (this.gc.sessionDataBig.usingSteam)
		{
			SteamUserStats.StoreStats();
		}
	}

	public void RequestUserStatsAndAchievements()
	{
		if (this.gc.usingGalaxy && this.gc.usingGog)
		{
			try
			{
				GalaxyInstance.Stats().RequestUserStatsAndAchievements();
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogError("RequestUserStatsAndAchievements Error: " + error);
			}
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
			Debug.LogError("GetPingWith Error: " + error);
		}
		return num;
	}

	public void ShowOverlayInviteDialog()
	{
		try
		{
			string text = "lobby_" + this.gc.networkManagerExtra.myLobby.ToString();
			GalaxyInstance.Friends().ShowOverlayInviteDialog(text);
		}
		catch (GalaxyInstance.Error error)
		{
			Debug.LogError("ShowOverlayInviteDialog Error: " + error);
		}
	}

	public void CloudSave(string absoluteInputPath)
	{
		if (this.gc.usingGalaxy && this.gc.usingGog)
		{
			if (!File.Exists(absoluteInputPath))
			{
				Debug.Log("File " + absoluteInputPath + " does not exist");
				return;
			}
			string fileName = Path.GetFileName(absoluteInputPath);
			byte[] array = File.ReadAllBytes(absoluteInputPath);
			try
			{
				Debug.Log("Writing file " + absoluteInputPath + " to local storage.");
				GalaxyInstance.Storage().FileWrite(fileName, array, (uint)array.Length);
			}
			catch (GalaxyInstance.Error error)
			{
				Debug.LogWarning(string.Concat(new object[] { "Could not write file ", absoluteInputPath, " to local storage for reason: ", error }));
			}
		}
	}
}
