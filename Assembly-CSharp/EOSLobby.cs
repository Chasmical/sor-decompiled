using System;
using System.Collections.Generic;
using Epic.OnlineServices;
using Epic.OnlineServices.Lobby;
using EpicTransport;
using UnityEngine;

public class EOSLobby : MonoBehaviour
{
	private const string DefaultAttributeKey = "default";

	public const string hostAddressKey = "host_address";

	private string currentLobbyId = string.Empty;

	private bool isLobbyOwner;

	private List<LobbyDetails> foundLobbies = new List<LobbyDetails>();

	private List<Attribute> lobbyData = new List<Attribute>();

	private HashSet<ProductUserId> listOfBannedPlayers = new HashSet<ProductUserId>();

	private ulong lobbyMemberStatusNotifyId;

	private ulong lobbyAttributeUpdateNotifyId;

	public bool ConnectedToLobby { get; private set; }

	public LobbyDetails ConnectedLobbyDetails { get; private set; }

	public event EOSLobby.CreateLobbySuccess CreateLobbySucceeded;

	public event EOSLobby.CreateLobbyFailure CreateLobbyFailed;

	public event EOSLobby.JoinLobbySuccess JoinLobbySucceeded;

	public event EOSLobby.JoinLobbyFailure JoinLobbyFailed;

	public event EOSLobby.FindLobbiesSuccess FindLobbiesSucceeded;

	public event EOSLobby.FindLobbiesFailure FindLobbiesFailed;

	public event EOSLobby.LeaveLobbySuccess LeaveLobbySucceeded;

	public event EOSLobby.LeaveLobbyFailure LeaveLobbyFailed;

	public event EOSLobby.UpdateAttributeSuccess AttributeUpdateSucceeded;

	public event EOSLobby.UpdateAttributeFailure AttributeUpdateFailed;

	public event EOSLobby.LobbyMemberStatusUpdate LobbyMemberStatusUpdated;

	public event EOSLobby.LobbyAttributeUpdate LobbyAttributeUpdated;

	public virtual void Start()
	{
		AddNotifyLobbyMemberStatusReceivedOptions addNotifyLobbyMemberStatusReceivedOptions = default(AddNotifyLobbyMemberStatusReceivedOptions);
		this.lobbyMemberStatusNotifyId = EOSSDKComponent.GetLobbyInterface().AddNotifyLobbyMemberStatusReceived(ref addNotifyLobbyMemberStatusReceivedOptions, null, delegate(ref LobbyMemberStatusReceivedCallbackInfo data)
		{
			EOSLobby.LobbyMemberStatusUpdate lobbyMemberStatusUpdated = this.LobbyMemberStatusUpdated;
			if (lobbyMemberStatusUpdated != null)
			{
				lobbyMemberStatusUpdated(data);
			}
			ProductUserId targetUserId = data.TargetUserId;
			if (this.listOfBannedPlayers.Contains(targetUserId))
			{
				this.KickMember(targetUserId, false);
			}
			if (data.CurrentStatus == LobbyMemberStatus.Closed)
			{
				this.LeaveLobby();
			}
		});
		AddNotifyLobbyUpdateReceivedOptions addNotifyLobbyUpdateReceivedOptions = default(AddNotifyLobbyUpdateReceivedOptions);
		this.lobbyAttributeUpdateNotifyId = EOSSDKComponent.GetLobbyInterface().AddNotifyLobbyUpdateReceived(ref addNotifyLobbyUpdateReceivedOptions, null, delegate(ref LobbyUpdateReceivedCallbackInfo callback)
		{
			EOSLobby.LobbyAttributeUpdate lobbyAttributeUpdated = this.LobbyAttributeUpdated;
			if (lobbyAttributeUpdated == null)
			{
				return;
			}
			lobbyAttributeUpdated(callback);
		});
	}

	public virtual void CreateLobby(uint maxConnections, LobbyPermissionLevel permissionLevel, bool presenceEnabled, AttributeData[] lobbyData = null)
	{
		CreateLobbyOptions createLobbyOptions = new CreateLobbyOptions
		{
			LocalUserId = EOSSDKComponent.LocalUserProductId,
			MaxLobbyMembers = maxConnections,
			PermissionLevel = permissionLevel,
			PresenceEnabled = presenceEnabled,
			BucketId = "default"
		};
		EOSSDKComponent.GetLobbyInterface().CreateLobby(ref createLobbyOptions, null, delegate(ref CreateLobbyCallbackInfo callback)
		{
			List<Attribute> lobbyReturnData = new List<Attribute>();
			if (callback.ResultCode == Result.Success)
			{
				LobbyModification lobbyModification = new LobbyModification();
				AttributeData attributeData = new AttributeData
				{
					Key = "default",
					Value = "default"
				};
				AttributeData attributeData2 = new AttributeData
				{
					Key = "host_address",
					Value = EOSSDKComponent.LocalUserProductIdString
				};
				UpdateLobbyModificationOptions updateLobbyModificationOptions = new UpdateLobbyModificationOptions
				{
					LobbyId = callback.LobbyId,
					LocalUserId = EOSSDKComponent.LocalUserProductId
				};
				EOSSDKComponent.GetLobbyInterface().UpdateLobbyModification(ref updateLobbyModificationOptions, out lobbyModification);
				LobbyModificationAddAttributeOptions lobbyModificationAddAttributeOptions = new LobbyModificationAddAttributeOptions
				{
					Attribute = new AttributeData?(attributeData),
					Visibility = LobbyAttributeVisibility.Public
				};
				LobbyModificationAddAttributeOptions lobbyModificationAddAttributeOptions2 = new LobbyModificationAddAttributeOptions
				{
					Attribute = new AttributeData?(attributeData2),
					Visibility = LobbyAttributeVisibility.Public
				};
				lobbyModification.AddAttribute(ref lobbyModificationAddAttributeOptions);
				lobbyModification.AddAttribute(ref lobbyModificationAddAttributeOptions2);
				if (lobbyData != null)
				{
					foreach (AttributeData attributeData3 in lobbyData)
					{
						LobbyModificationAddAttributeOptions lobbyModificationAddAttributeOptions3 = default(LobbyModificationAddAttributeOptions);
						lobbyModificationAddAttributeOptions3.Attribute = new AttributeData?(attributeData3);
						lobbyModificationAddAttributeOptions3.Visibility = LobbyAttributeVisibility.Public;
						lobbyModification.AddAttribute(ref lobbyModificationAddAttributeOptions3);
						lobbyReturnData.Add(new Attribute
						{
							Data = new AttributeData?(attributeData3),
							Visibility = LobbyAttributeVisibility.Public
						});
					}
				}
				Utf8String lobbyId = callback.LobbyId;
				UpdateLobbyOptions updateLobbyOptions = new UpdateLobbyOptions
				{
					LobbyModificationHandle = lobbyModification
				};
				EOSSDKComponent.GetLobbyInterface().UpdateLobby(ref updateLobbyOptions, null, delegate(ref UpdateLobbyCallbackInfo updateCallback)
				{
					if (updateCallback.ResultCode != Result.Success)
					{
						EOSLobby.CreateLobbyFailure createLobbyFailed2 = this.CreateLobbyFailed;
						if (createLobbyFailed2 == null)
						{
							return;
						}
						createLobbyFailed2("There was an error while updating the lobby. Error: " + updateCallback.ResultCode.ToString());
						return;
					}
					else
					{
						CopyLobbyDetailsHandleOptions copyLobbyDetailsHandleOptions = new CopyLobbyDetailsHandleOptions
						{
							LobbyId = lobbyId,
							LocalUserId = EOSSDKComponent.LocalUserProductId
						};
						LobbyDetails lobbyDetails;
						EOSSDKComponent.GetLobbyInterface().CopyLobbyDetailsHandle(ref copyLobbyDetailsHandleOptions, out lobbyDetails);
						this.ConnectedLobbyDetails = lobbyDetails;
						this.isLobbyOwner = true;
						this.ConnectedToLobby = true;
						this.currentLobbyId = lobbyId;
						EOSLobby.CreateLobbySuccess createLobbySucceeded = this.CreateLobbySucceeded;
						if (createLobbySucceeded == null)
						{
							return;
						}
						createLobbySucceeded(lobbyReturnData);
						return;
					}
				});
				return;
			}
			EOSLobby.CreateLobbyFailure createLobbyFailed = this.CreateLobbyFailed;
			if (createLobbyFailed == null)
			{
				return;
			}
			createLobbyFailed("There was an error while creating a lobby. Error: " + callback.ResultCode.ToString());
		});
	}

	public virtual void FindLobbies(uint maxResults = 100U, LobbySearchSetParameterOptions[] lobbySearchSetParameterOptions = null)
	{
		LobbySearch search = new LobbySearch();
		CreateLobbySearchOptions createLobbySearchOptions = new CreateLobbySearchOptions
		{
			MaxResults = maxResults
		};
		EOSSDKComponent.GetLobbyInterface().CreateLobbySearch(ref createLobbySearchOptions, out search);
		if (lobbySearchSetParameterOptions != null)
		{
			foreach (LobbySearchSetParameterOptions lobbySearchSetParameterOptions2 in lobbySearchSetParameterOptions)
			{
				search.SetParameter(ref lobbySearchSetParameterOptions2);
			}
		}
		else
		{
			LobbySearchSetParameterOptions lobbySearchSetParameterOptions3 = default(LobbySearchSetParameterOptions);
			lobbySearchSetParameterOptions3.ComparisonOp = ComparisonOp.Equal;
			lobbySearchSetParameterOptions3.Parameter = new AttributeData?(new AttributeData
			{
				Key = "default",
				Value = "default"
			});
			search.SetParameter(ref lobbySearchSetParameterOptions3);
		}
		LobbySearchFindOptions lobbySearchFindOptions = default(LobbySearchFindOptions);
		lobbySearchFindOptions.LocalUserId = EOSSDKComponent.LocalUserProductId;
		search.Find(ref lobbySearchFindOptions, null, delegate(ref LobbySearchFindCallbackInfo callback)
		{
			if (callback.ResultCode != Result.Success)
			{
				EOSLobby.FindLobbiesFailure findLobbiesFailed = this.FindLobbiesFailed;
				if (findLobbiesFailed == null)
				{
					return;
				}
				findLobbiesFailed("There was an error while finding lobbies. Error: " + callback.ResultCode.ToString());
				return;
			}
			else
			{
				this.foundLobbies.Clear();
				LobbySearchGetSearchResultCountOptions lobbySearchGetSearchResultCountOptions = default(LobbySearchGetSearchResultCountOptions);
				int num = 0;
				while ((long)num < (long)((ulong)search.GetSearchResultCount(ref lobbySearchGetSearchResultCountOptions)))
				{
					LobbySearchCopySearchResultByIndexOptions lobbySearchCopySearchResultByIndexOptions = default(LobbySearchCopySearchResultByIndexOptions);
					lobbySearchCopySearchResultByIndexOptions.LobbyIndex = (uint)num;
					LobbyDetails lobbyDetails;
					search.CopySearchResultByIndex(ref lobbySearchCopySearchResultByIndexOptions, out lobbyDetails);
					this.foundLobbies.Add(lobbyDetails);
					num++;
				}
				EOSLobby.FindLobbiesSuccess findLobbiesSucceeded = this.FindLobbiesSucceeded;
				if (findLobbiesSucceeded == null)
				{
					return;
				}
				findLobbiesSucceeded(this.foundLobbies);
				return;
			}
		});
	}

	public virtual void JoinLobby(LobbyDetails lobbyToJoin, string[] attributeKeys = null, bool presenceEnabled = false)
	{
		JoinLobbyOptions joinLobbyOptions = new JoinLobbyOptions
		{
			LobbyDetailsHandle = lobbyToJoin,
			LocalUserId = EOSSDKComponent.LocalUserProductId,
			PresenceEnabled = presenceEnabled
		};
		EOSSDKComponent.GetLobbyInterface().JoinLobby(ref joinLobbyOptions, null, delegate(ref JoinLobbyCallbackInfo callback)
		{
			if (callback.ResultCode != Result.Success)
			{
				EOSLobby.JoinLobbyFailure joinLobbyFailed = this.JoinLobbyFailed;
				if (joinLobbyFailed == null)
				{
					return;
				}
				joinLobbyFailed("There was an error while joining a lobby. Error: " + callback.ResultCode.ToString());
				return;
			}
			else
			{
				this.lobbyData.Clear();
				Attribute? attribute = new Attribute?(default(Attribute));
				LobbyDetailsCopyAttributeByKeyOptions lobbyDetailsCopyAttributeByKeyOptions = default(LobbyDetailsCopyAttributeByKeyOptions);
				lobbyDetailsCopyAttributeByKeyOptions.AttrKey = "host_address";
				lobbyToJoin.CopyAttributeByKey(ref lobbyDetailsCopyAttributeByKeyOptions, out attribute);
				this.lobbyData.Add(attribute.Value);
				if (attributeKeys != null)
				{
					foreach (string text in attributeKeys)
					{
						Attribute? attribute2 = new Attribute?(default(Attribute));
						LobbyDetailsCopyAttributeByKeyOptions lobbyDetailsCopyAttributeByKeyOptions2 = default(LobbyDetailsCopyAttributeByKeyOptions);
						lobbyDetailsCopyAttributeByKeyOptions2.AttrKey = text;
						lobbyToJoin.CopyAttributeByKey(ref lobbyDetailsCopyAttributeByKeyOptions2, out attribute2);
						this.lobbyData.Add(attribute2.Value);
					}
				}
				CopyLobbyDetailsHandleOptions copyLobbyDetailsHandleOptions = new CopyLobbyDetailsHandleOptions
				{
					LobbyId = callback.LobbyId,
					LocalUserId = EOSSDKComponent.LocalUserProductId
				};
				LobbyDetails lobbyDetails;
				EOSSDKComponent.GetLobbyInterface().CopyLobbyDetailsHandle(ref copyLobbyDetailsHandleOptions, out lobbyDetails);
				this.ConnectedLobbyDetails = lobbyDetails;
				this.isLobbyOwner = false;
				this.ConnectedToLobby = true;
				this.currentLobbyId = callback.LobbyId;
				EOSLobby.JoinLobbySuccess joinLobbySucceeded = this.JoinLobbySucceeded;
				if (joinLobbySucceeded == null)
				{
					return;
				}
				joinLobbySucceeded(this.lobbyData);
				return;
			}
		});
	}

	public virtual void JoinLobbyByID(string lobbyID)
	{
		LobbySearch search = new LobbySearch();
		CreateLobbySearchOptions createLobbySearchOptions = new CreateLobbySearchOptions
		{
			MaxResults = 1U
		};
		EOSSDKComponent.GetLobbyInterface().CreateLobbySearch(ref createLobbySearchOptions, out search);
		LobbySearchSetLobbyIdOptions lobbySearchSetLobbyIdOptions = new LobbySearchSetLobbyIdOptions
		{
			LobbyId = lobbyID
		};
		search.SetLobbyId(ref lobbySearchSetLobbyIdOptions);
		LobbySearchFindOptions lobbySearchFindOptions = new LobbySearchFindOptions
		{
			LocalUserId = EOSSDKComponent.LocalUserProductId
		};
		search.Find(ref lobbySearchFindOptions, null, delegate(ref LobbySearchFindCallbackInfo callback)
		{
			if (callback.ResultCode == Result.Success)
			{
				this.foundLobbies.Clear();
				LobbySearchGetSearchResultCountOptions lobbySearchGetSearchResultCountOptions = default(LobbySearchGetSearchResultCountOptions);
				int num = 0;
				while ((long)num < (long)((ulong)search.GetSearchResultCount(ref lobbySearchGetSearchResultCountOptions)))
				{
					LobbySearchCopySearchResultByIndexOptions lobbySearchCopySearchResultByIndexOptions = default(LobbySearchCopySearchResultByIndexOptions);
					lobbySearchCopySearchResultByIndexOptions.LobbyIndex = (uint)num;
					LobbyDetails lobbyDetails;
					search.CopySearchResultByIndex(ref lobbySearchCopySearchResultByIndexOptions, out lobbyDetails);
					this.foundLobbies.Add(lobbyDetails);
					num++;
				}
				if (this.foundLobbies.Count > 0)
				{
					this.JoinLobby(this.foundLobbies[0], null, false);
				}
				return;
			}
			EOSLobby.FindLobbiesFailure findLobbiesFailed = this.FindLobbiesFailed;
			if (findLobbiesFailed == null)
			{
				return;
			}
			findLobbiesFailed("There was an error while finding lobbies. Error: " + callback.ResultCode.ToString());
		});
	}

	public virtual void LeaveLobby()
	{
		if (this.isLobbyOwner)
		{
			DestroyLobbyOptions destroyLobbyOptions = new DestroyLobbyOptions
			{
				LobbyId = this.currentLobbyId,
				LocalUserId = EOSSDKComponent.LocalUserProductId
			};
			EOSSDKComponent.GetLobbyInterface().DestroyLobby(ref destroyLobbyOptions, null, delegate(ref DestroyLobbyCallbackInfo callback)
			{
				if (callback.ResultCode != Result.Success)
				{
					EOSLobby.LeaveLobbyFailure leaveLobbyFailed = this.LeaveLobbyFailed;
					if (leaveLobbyFailed == null)
					{
						return;
					}
					leaveLobbyFailed("There was an error while destroying the lobby. Error: " + callback.ResultCode.ToString());
					return;
				}
				else
				{
					this.ConnectedToLobby = false;
					EOSLobby.LeaveLobbySuccess leaveLobbySucceeded = this.LeaveLobbySucceeded;
					if (leaveLobbySucceeded == null)
					{
						return;
					}
					leaveLobbySucceeded();
					return;
				}
			});
		}
		else
		{
			LeaveLobbyOptions leaveLobbyOptions = new LeaveLobbyOptions
			{
				LobbyId = this.currentLobbyId,
				LocalUserId = EOSSDKComponent.LocalUserProductId
			};
			EOSSDKComponent.GetLobbyInterface().LeaveLobby(ref leaveLobbyOptions, null, delegate(ref LeaveLobbyCallbackInfo callback)
			{
				if (callback.ResultCode != Result.Success && callback.ResultCode != Result.NotFound)
				{
					EOSLobby.LeaveLobbyFailure leaveLobbyFailed2 = this.LeaveLobbyFailed;
					if (leaveLobbyFailed2 == null)
					{
						return;
					}
					leaveLobbyFailed2("There was an error while leaving the lobby. Error: " + callback.ResultCode.ToString());
					return;
				}
				else
				{
					this.ConnectedToLobby = false;
					EOSLobby.LeaveLobbySuccess leaveLobbySucceeded2 = this.LeaveLobbySucceeded;
					if (leaveLobbySucceeded2 == null)
					{
						return;
					}
					leaveLobbySucceeded2();
					return;
				}
			});
		}
		EOSSDKComponent.GetLobbyInterface().RemoveNotifyLobbyMemberStatusReceived(this.lobbyMemberStatusNotifyId);
		EOSSDKComponent.GetLobbyInterface().RemoveNotifyLobbyUpdateReceived(this.lobbyAttributeUpdateNotifyId);
	}

	public virtual void RemoveAttribute(string key)
	{
		LobbyModification lobbyModification = new LobbyModification();
		UpdateLobbyModificationOptions updateLobbyModificationOptions = new UpdateLobbyModificationOptions
		{
			LobbyId = this.currentLobbyId,
			LocalUserId = EOSSDKComponent.LocalUserProductId
		};
		EOSSDKComponent.GetLobbyInterface().UpdateLobbyModification(ref updateLobbyModificationOptions, out lobbyModification);
		LobbyModificationRemoveAttributeOptions lobbyModificationRemoveAttributeOptions = default(LobbyModificationRemoveAttributeOptions);
		lobbyModificationRemoveAttributeOptions.Key = key;
		lobbyModification.RemoveAttribute(ref lobbyModificationRemoveAttributeOptions);
		UpdateLobbyOptions updateLobbyOptions = new UpdateLobbyOptions
		{
			LobbyModificationHandle = lobbyModification
		};
		EOSSDKComponent.GetLobbyInterface().UpdateLobby(ref updateLobbyOptions, null, delegate(ref UpdateLobbyCallbackInfo callback)
		{
			if (callback.ResultCode != Result.Success)
			{
				EOSLobby.UpdateAttributeFailure attributeUpdateFailed = this.AttributeUpdateFailed;
				if (attributeUpdateFailed == null)
				{
					return;
				}
				attributeUpdateFailed(key, "There was an error while removing attribute \"" + key + "\". Error: " + callback.ResultCode.ToString());
				return;
			}
			else
			{
				EOSLobby.UpdateAttributeSuccess attributeUpdateSucceeded = this.AttributeUpdateSucceeded;
				if (attributeUpdateSucceeded == null)
				{
					return;
				}
				attributeUpdateSucceeded(key);
				return;
			}
		});
	}

	private void UpdateAttribute(AttributeData attribute)
	{
		LobbyModification lobbyModification = new LobbyModification();
		UpdateLobbyModificationOptions updateLobbyModificationOptions = new UpdateLobbyModificationOptions
		{
			LobbyId = this.currentLobbyId,
			LocalUserId = EOSSDKComponent.LocalUserProductId
		};
		EOSSDKComponent.GetLobbyInterface().UpdateLobbyModification(ref updateLobbyModificationOptions, out lobbyModification);
		LobbyModificationAddAttributeOptions lobbyModificationAddAttributeOptions = default(LobbyModificationAddAttributeOptions);
		lobbyModificationAddAttributeOptions.Attribute = new AttributeData?(attribute);
		lobbyModificationAddAttributeOptions.Visibility = LobbyAttributeVisibility.Public;
		lobbyModification.AddAttribute(ref lobbyModificationAddAttributeOptions);
		UpdateLobbyOptions updateLobbyOptions = new UpdateLobbyOptions
		{
			LobbyModificationHandle = lobbyModification
		};
		EOSSDKComponent.GetLobbyInterface().UpdateLobby(ref updateLobbyOptions, null, delegate(ref UpdateLobbyCallbackInfo callback)
		{
			if (callback.ResultCode != Result.Success)
			{
				EOSLobby.UpdateAttributeFailure attributeUpdateFailed = this.AttributeUpdateFailed;
				if (attributeUpdateFailed == null)
				{
					return;
				}
				attributeUpdateFailed(attribute.Key, string.Format("There was an error while updating attribute \"{0}\". Error: ", attribute.Key) + callback.ResultCode.ToString());
				return;
			}
			else
			{
				EOSLobby.UpdateAttributeSuccess attributeUpdateSucceeded = this.AttributeUpdateSucceeded;
				if (attributeUpdateSucceeded == null)
				{
					return;
				}
				attributeUpdateSucceeded(attribute.Key);
				return;
			}
		});
	}

	public void UpdateLobbyAttribute(string key, bool newValue)
	{
		AttributeData attributeData = new AttributeData
		{
			Key = key,
			Value = newValue
		};
		this.UpdateAttribute(attributeData);
	}

	public void UpdateLobbyAttribute(string key, int newValue)
	{
		AttributeData attributeData = new AttributeData
		{
			Key = key,
			Value = (long)newValue
		};
		this.UpdateAttribute(attributeData);
	}

	public void UpdateLobbyAttribute(string key, double newValue)
	{
		AttributeData attributeData = new AttributeData
		{
			Key = key,
			Value = newValue
		};
		this.UpdateAttribute(attributeData);
	}

	public void UpdateLobbyAttribute(string key, string newValue)
	{
		AttributeData attributeData = new AttributeData
		{
			Key = key,
			Value = newValue
		};
		this.UpdateAttribute(attributeData);
	}

	public string GetCurrentLobbyId()
	{
		return this.currentLobbyId;
	}

	public void KickMember(ProductUserId pid, bool isBanning)
	{
		if (!this.isLobbyOwner)
		{
			return;
		}
		if (pid == EOSSDKComponent.LocalUserProductId)
		{
			return;
		}
		KickMemberOptions kickMemberOptions = new KickMemberOptions
		{
			LobbyId = this.currentLobbyId,
			LocalUserId = EOSSDKComponent.LocalUserProductId,
			TargetUserId = pid
		};
		EOSSDKComponent.GetLobbyInterface().KickMember(ref kickMemberOptions, null, delegate(ref KickMemberCallbackInfo result)
		{
			if (result.ResultCode == Result.Success)
			{
				Debug.Log("Kicked Member " + pid.ToString());
				if (isBanning)
				{
					this.listOfBannedPlayers.Add(pid);
				}
			}
		});
	}

	public delegate void CreateLobbySuccess(List<Attribute> attributes);

	public delegate void CreateLobbyFailure(string errorMessage);

	public delegate void JoinLobbySuccess(List<Attribute> attributes);

	public delegate void JoinLobbyFailure(string errorMessage);

	public delegate void FindLobbiesSuccess(List<LobbyDetails> foundLobbies);

	public delegate void FindLobbiesFailure(string errorMessage);

	public delegate void LeaveLobbySuccess();

	public delegate void LeaveLobbyFailure(string errorMessage);

	public delegate void UpdateAttributeSuccess(string key);

	public delegate void UpdateAttributeFailure(string key, string errorMessage);

	public delegate void LobbyMemberStatusUpdate(LobbyMemberStatusReceivedCallbackInfo callback);

	public delegate void LobbyAttributeUpdate(LobbyUpdateReceivedCallbackInfo callback);
}
