using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Rewired.Utils.Attributes;
using Rewired.Utils.Libraries.TinyJson;
using UnityEngine;

namespace Rewired.Data
{
	public abstract class UserDataStore_KeyValue : UserDataStore
	{
		private static readonly string thisScriptName = typeof(UserDataStore_KeyValue).Name;

		private const string logPrefix = "Rewired: ";

		private const string key_controllerAssignments = "ControllerAssignments";

		private const int controllerMapKeyVersion = 0;

		private const int controllerElementByRoleMapKeyVersion = 0;

		[SerializeField]
		[Tooltip("Should this script be used? If disabled, nothing will be saved or loaded.")]
		private bool _isEnabled = true;

		[SerializeField]
		[Tooltip("Should saved data be loaded on start?")]
		private bool _loadDataOnStart = true;

		[SerializeField]
		[Tooltip("Should Player Joystick assignments be saved and loaded? This is not totally reliable for all Joysticks on all platforms. Some platforms/input sources do not provide enough information to reliably save assignments from session to session and reboot to reboot.")]
		private bool _loadJoystickAssignments = true;

		[SerializeField]
		[Tooltip("Should Player Keyboard assignments be saved and loaded?")]
		private bool _loadKeyboardAssignments = true;

		[SerializeField]
		[Tooltip("Should Player Mouse assignments be saved and loaded?")]
		private bool _loadMouseAssignments = true;

		[SerializeField]
		[Tooltip("How should Action mapping data be saved?\n\nBy Controller: Data is stored per-controller. Action mappings apply only to the specific controller for which it was saved.\n\nBy Controller Element Role: Data is stored per-element on the controller if the controller element has a known role. Action mappings are mirrored on controller elements with the same role on all other controllers for the Player. Example: When saving Action mappings for a gamepad, element on all gamepads that have the same roles will inherit the mappings. This allows you to remap once for all compatible gamepads simultaneously, for example. This can extend beyond just gamepads, however. For example: On a console platform, a racing wheel with A, B, X, Y, D-Pad etc. elements will also reflect the same Action mappings if the gamepad is remapped. Action mappings for any controller elements that do not have known roles will be saved per-controller. Warning: Do not use this mode if you need to allow a Player to save different mappings for multiple controllers of the same type such as gamepads. (This option currently works best for gamepads and only miminally for other controller types.)")]
		private UserDataStore_KeyValue.ActionMappingSaveMode _actionMappingSaveMode;

		[NonSerialized]
		private bool _allowImpreciseJoystickAssignmentMatching = true;

		[NonSerialized]
		private bool _deferredJoystickAssignmentLoadPending;

		[NonSerialized]
		private bool _wasJoystickEverDetected;

		[NonSerialized]
		private List<int> __allActionIds;

		[NonSerialized]
		private string __allActionIdsString;

		[NonSerialized]
		private readonly StringBuilder _sb = new StringBuilder();

		[NonSerialized]
		private Dictionary<string, UserDataStore_KeyValue.ControllerElementByRoleMap> _tempElementByRoleMaps;

		[NonSerialized]
		private Dictionary<string, bool> _tempElementByRoleMapsEnabled;

		public bool isEnabled
		{
			get
			{
				return this._isEnabled;
			}
			set
			{
				this._isEnabled = value;
			}
		}

		public bool loadDataOnStart
		{
			get
			{
				return this._loadDataOnStart;
			}
			set
			{
				this._loadDataOnStart = value;
			}
		}

		public bool loadJoystickAssignments
		{
			get
			{
				return this._loadJoystickAssignments;
			}
			set
			{
				this._loadJoystickAssignments = value;
			}
		}

		public bool loadKeyboardAssignments
		{
			get
			{
				return this._loadKeyboardAssignments;
			}
			set
			{
				this._loadKeyboardAssignments = value;
			}
		}

		public bool loadMouseAssignments
		{
			get
			{
				return this._loadMouseAssignments;
			}
			set
			{
				this._loadMouseAssignments = value;
			}
		}

		public UserDataStore_KeyValue.ActionMappingSaveMode actionMappingSaveMode
		{
			get
			{
				return this._actionMappingSaveMode;
			}
			set
			{
				this._actionMappingSaveMode = value;
			}
		}

		protected abstract UserDataStore_KeyValue.IDataStore dataStore { get; }

		private bool loadControllerAssignments
		{
			get
			{
				return this._loadKeyboardAssignments || this._loadMouseAssignments || this._loadJoystickAssignments;
			}
		}

		private List<int> allActionIds
		{
			get
			{
				if (this.__allActionIds != null)
				{
					return this.__allActionIds;
				}
				List<int> list = new List<int>();
				IList<InputAction> actions = ReInput.mapping.Actions;
				for (int i = 0; i < actions.Count; i++)
				{
					list.Add(actions[i].id);
				}
				this.__allActionIds = list;
				return list;
			}
		}

		private string allActionIdsString
		{
			get
			{
				if (!string.IsNullOrEmpty(this.__allActionIdsString))
				{
					return this.__allActionIdsString;
				}
				StringBuilder stringBuilder = new StringBuilder();
				List<int> allActionIds = this.allActionIds;
				for (int i = 0; i < allActionIds.Count; i++)
				{
					if (i > 0)
					{
						stringBuilder.Append(",");
					}
					stringBuilder.Append(allActionIds[i]);
				}
				this.__allActionIdsString = stringBuilder.ToString();
				return this.__allActionIdsString;
			}
		}

		public override void Save()
		{
			if (!this._isEnabled)
			{
				Debug.LogWarning("Rewired: " + UserDataStore_KeyValue.thisScriptName + " is disabled and will not save any data.", this);
				return;
			}
			this.SaveAll();
		}

		public override void SaveControllerData(int playerId, ControllerType controllerType, int controllerId)
		{
			if (!this._isEnabled)
			{
				Debug.LogWarning("Rewired: " + UserDataStore_KeyValue.thisScriptName + " is disabled and will not save any data.", this);
				return;
			}
			this.SaveControllerDataNow(playerId, controllerType, controllerId);
		}

		public override void SaveControllerData(ControllerType controllerType, int controllerId)
		{
			if (!this._isEnabled)
			{
				Debug.LogWarning("Rewired: " + UserDataStore_KeyValue.thisScriptName + " is disabled and will not save any data.", this);
				return;
			}
			this.SaveControllerDataNow(controllerType, controllerId);
		}

		public override void SavePlayerData(int playerId)
		{
			if (!this._isEnabled)
			{
				Debug.LogWarning("Rewired: " + UserDataStore_KeyValue.thisScriptName + " is disabled and will not save any data.", this);
				return;
			}
			this.SavePlayerDataNow(playerId);
		}

		public override void SaveInputBehavior(int playerId, int behaviorId)
		{
			if (!this._isEnabled)
			{
				Debug.LogWarning("Rewired: " + UserDataStore_KeyValue.thisScriptName + " is disabled and will not save any data.", this);
				return;
			}
			this.SaveInputBehaviorNow(playerId, behaviorId);
		}

		public override void Load()
		{
			if (!this._isEnabled)
			{
				Debug.LogWarning("Rewired: " + UserDataStore_KeyValue.thisScriptName + " is disabled and will not load any data.", this);
				return;
			}
			this.LoadAll();
		}

		public override void LoadControllerData(int playerId, ControllerType controllerType, int controllerId)
		{
			if (!this._isEnabled)
			{
				Debug.LogWarning("Rewired: " + UserDataStore_KeyValue.thisScriptName + " is disabled and will not load any data.", this);
				return;
			}
			this.LoadControllerDataNow(playerId, controllerType, controllerId);
		}

		public override void LoadControllerData(ControllerType controllerType, int controllerId)
		{
			if (!this._isEnabled)
			{
				Debug.LogWarning("Rewired: " + UserDataStore_KeyValue.thisScriptName + " is disabled and will not load any data.", this);
				return;
			}
			this.LoadControllerDataNow(controllerType, controllerId);
		}

		public override void LoadPlayerData(int playerId)
		{
			if (!this._isEnabled)
			{
				Debug.LogWarning("Rewired: " + UserDataStore_KeyValue.thisScriptName + " is disabled and will not load any data.", this);
				return;
			}
			this.LoadPlayerDataNow(playerId);
		}

		public override void LoadInputBehavior(int playerId, int behaviorId)
		{
			if (!this._isEnabled)
			{
				Debug.LogWarning("Rewired: " + UserDataStore_KeyValue.thisScriptName + " is disabled and will not load any data.", this);
				return;
			}
			this.LoadInputBehaviorNow(playerId, behaviorId);
		}

		protected override void OnInitialize()
		{
			if (this._loadDataOnStart)
			{
				this.Load();
				if (this.loadControllerAssignments && ReInput.controllers.joystickCount > 0)
				{
					this._wasJoystickEverDetected = true;
					this.SaveControllerAssignments();
				}
			}
		}

		protected override void OnControllerConnected(ControllerStatusChangedEventArgs args)
		{
			if (!this._isEnabled)
			{
				return;
			}
			if (args.controllerType == ControllerType.Joystick)
			{
				this.LoadJoystickData(args.controllerId);
				if (this._loadDataOnStart && this._loadJoystickAssignments && !this._wasJoystickEverDetected)
				{
					base.StartCoroutine(this.LoadJoystickAssignmentsDeferred());
				}
				if (this._loadJoystickAssignments && !this._deferredJoystickAssignmentLoadPending)
				{
					this.SaveControllerAssignments();
				}
				this._wasJoystickEverDetected = true;
			}
		}

		protected override void OnControllerPreDisconnect(ControllerStatusChangedEventArgs args)
		{
			if (!this._isEnabled)
			{
				return;
			}
			if (args.controllerType == ControllerType.Joystick)
			{
				this.SaveJoystickData(args.controllerId);
			}
		}

		protected override void OnControllerDisconnected(ControllerStatusChangedEventArgs args)
		{
			if (!this._isEnabled)
			{
				return;
			}
			if (this.loadControllerAssignments)
			{
				this.SaveControllerAssignments();
			}
		}

		public override void SaveControllerMap(int playerId, ControllerMap controllerMap)
		{
			if (controllerMap == null)
			{
				return;
			}
			Player player = ReInput.players.GetPlayer(playerId);
			if (player == null)
			{
				return;
			}
			this.SaveControllerMap(player, controllerMap);
			this.dataStore.Save();
		}

		public override ControllerMap LoadControllerMap(int playerId, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId)
		{
			Player player = ReInput.players.GetPlayer(playerId);
			if (player == null)
			{
				return null;
			}
			return this.LoadControllerMap(player, controllerIdentifier, categoryId, layoutId);
		}

		public virtual void ClearSaveData()
		{
			this.dataStore.Clear();
		}

		private int LoadAll()
		{
			int num = 0;
			if (this.loadControllerAssignments && this.LoadControllerAssignmentsNow())
			{
				num++;
			}
			IList<Player> allPlayers = ReInput.players.AllPlayers;
			for (int i = 0; i < allPlayers.Count; i++)
			{
				num += this.LoadPlayerDataNow(allPlayers[i]);
			}
			return num + this.LoadAllJoystickCalibrationData();
		}

		private int LoadPlayerDataNow(int playerId)
		{
			return this.LoadPlayerDataNow(ReInput.players.GetPlayer(playerId));
		}

		private int LoadPlayerDataNow(Player player)
		{
			if (player == null)
			{
				return 0;
			}
			int num = 0;
			num += this.LoadInputBehaviors(player.id);
			num += this.LoadControllerMaps(player.id, ControllerType.Keyboard, 0);
			num += this.LoadControllerMaps(player.id, ControllerType.Mouse, 0);
			foreach (Joystick joystick in player.controllers.Joysticks)
			{
				num += this.LoadControllerMaps(player.id, ControllerType.Joystick, joystick.id);
			}
			this.RefreshLayoutManager(player.id);
			return num;
		}

		private int LoadAllJoystickCalibrationData()
		{
			int num = 0;
			IList<Joystick> joysticks = ReInput.controllers.Joysticks;
			for (int i = 0; i < joysticks.Count; i++)
			{
				num += this.LoadJoystickCalibrationData(joysticks[i]);
			}
			return num;
		}

		private int LoadJoystickCalibrationData(Joystick joystick)
		{
			if (joystick == null)
			{
				return 0;
			}
			if (!joystick.ImportCalibrationMapFromJsonString(this.GetJoystickCalibrationMapJson(joystick)))
			{
				return 0;
			}
			return 1;
		}

		private int LoadJoystickCalibrationData(int joystickId)
		{
			return this.LoadJoystickCalibrationData(ReInput.controllers.GetJoystick(joystickId));
		}

		private int LoadJoystickData(int joystickId)
		{
			int num = 0;
			IList<Player> allPlayers = ReInput.players.AllPlayers;
			for (int i = 0; i < allPlayers.Count; i++)
			{
				Player player = allPlayers[i];
				if (player.controllers.ContainsController(ControllerType.Joystick, joystickId))
				{
					num += this.LoadControllerMaps(player.id, ControllerType.Joystick, joystickId);
					this.RefreshLayoutManager(player.id);
				}
			}
			return num + this.LoadJoystickCalibrationData(joystickId);
		}

		private int LoadControllerDataNow(int playerId, ControllerType controllerType, int controllerId)
		{
			int num = 0 + this.LoadControllerMaps(playerId, controllerType, controllerId);
			this.RefreshLayoutManager(playerId);
			return num + this.LoadControllerDataNow(controllerType, controllerId);
		}

		private int LoadControllerDataNow(ControllerType controllerType, int controllerId)
		{
			int num = 0;
			if (controllerType == ControllerType.Joystick)
			{
				num += this.LoadJoystickCalibrationData(controllerId);
			}
			return num;
		}

		private int LoadControllerMaps(int playerId, ControllerType controllerType, int controllerId)
		{
			int num = 0;
			Player player = ReInput.players.GetPlayer(playerId);
			if (player == null)
			{
				return num;
			}
			Controller controller = ReInput.controllers.GetController(controllerType, controllerId);
			if (controller == null)
			{
				return num;
			}
			IList<InputMapCategory> mapCategories = ReInput.mapping.MapCategories;
			for (int i = 0; i < mapCategories.Count; i++)
			{
				InputMapCategory inputMapCategory = mapCategories[i];
				if (inputMapCategory.userAssignable)
				{
					IList<InputLayout> list = ReInput.mapping.MapLayouts(controller.type);
					for (int j = 0; j < list.Count; j++)
					{
						InputLayout inputLayout = list[j];
						UserDataStore_KeyValue.ActionMappingSaveMode actionMappingSaveMode = this._actionMappingSaveMode;
						if (actionMappingSaveMode != UserDataStore_KeyValue.ActionMappingSaveMode.ByController)
						{
							if (actionMappingSaveMode != UserDataStore_KeyValue.ActionMappingSaveMode.ByControllerElementRole)
							{
								throw new NotImplementedException();
							}
							Dictionary<string, UserDataStore_KeyValue.ControllerElementByRoleMap> dictionary = ((this._tempElementByRoleMaps != null) ? this._tempElementByRoleMaps : (this._tempElementByRoleMaps = new Dictionary<string, UserDataStore_KeyValue.ControllerElementByRoleMap>()));
							dictionary.Clear();
							bool flag = false;
							bool flag2 = false;
							for (int k = 0; k < controller.elementCount; k++)
							{
								string role = controller.Elements[k].elementIdentifier.role;
								if (!string.IsNullOrEmpty(role))
								{
									this.LoadControllerElementMapByRole(player, controller, role, inputMapCategory.id, inputLayout.id, dictionary);
								}
							}
							ControllerMap controllerMap = this.LoadControllerMap(player, controller.identifier, inputMapCategory.id, inputLayout.id);
							if (controllerMap == null)
							{
								controllerMap = player.controllers.maps.GetMap(controller.type, controller.id, inputMapCategory.id, inputLayout.id);
								if (controllerMap == null)
								{
									if (dictionary.Count == 0)
									{
										goto IL_03A5;
									}
									controllerMap = ControllerMap.Create(controller, inputMapCategory.id, inputLayout.id);
								}
							}
							else
							{
								flag = true;
							}
							if (dictionary.Count != 0)
							{
								if (this._tempElementByRoleMapsEnabled == null)
								{
									this._tempElementByRoleMapsEnabled = new Dictionary<string, bool>();
								}
								this._tempElementByRoleMapsEnabled.Clear();
								for (int l = controllerMap.elementMapCount - 1; l >= 0; l--)
								{
									ActionElementMap actionElementMap = controllerMap.ElementMaps[l];
									ControllerElementIdentifier elementIdentifierById = controller.GetElementIdentifierById(actionElementMap.elementIdentifierId);
									if (elementIdentifierById != null && dictionary.ContainsKey(elementIdentifierById.role))
									{
										this._tempElementByRoleMapsEnabled[elementIdentifierById.role] = actionElementMap.enabled;
										controllerMap.DeleteElementMap(actionElementMap.id);
										flag2 = true;
									}
								}
								foreach (KeyValuePair<string, UserDataStore_KeyValue.ControllerElementByRoleMap> keyValuePair in dictionary)
								{
									UserDataStore_KeyValue.ControllerElementByRoleMap value = keyValuePair.Value;
									for (int m = 0; m < controller.Elements.Count; m++)
									{
										Controller.Element element = controller.Elements[m];
										if (!(element.elementIdentifier.role != keyValuePair.Value.role) && value.data != null && value.data.Count != 0)
										{
											for (int n = 0; n < value.data.Count; n++)
											{
												ElementAssignment elementAssignment;
												ActionElementMap actionElementMap2;
												if (value.data[n].TryGetElementAssignment(controllerType, element, out elementAssignment) && controllerMap.CreateElementMap(elementAssignment, out actionElementMap2))
												{
													bool flag3;
													if (this._tempElementByRoleMapsEnabled.TryGetValue(keyValuePair.Value.role, out flag3))
													{
														actionElementMap2.enabled = flag3;
													}
													flag = true;
													flag2 = true;
												}
											}
										}
									}
								}
							}
							if (flag2)
							{
								controllerMap.isModified = false;
							}
							if (flag)
							{
								player.controllers.maps.AddMap(controller, controllerMap);
								num++;
							}
						}
						else
						{
							ControllerMap controllerMap2 = this.LoadControllerMap(player, controller.identifier, inputMapCategory.id, inputLayout.id);
							if (controllerMap2 != null)
							{
								player.controllers.maps.AddMap(controller, controllerMap2);
								num++;
							}
						}
						IL_03A5:;
					}
				}
			}
			return num;
		}

		private ControllerMap LoadControllerMap(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId)
		{
			if (player == null)
			{
				return null;
			}
			string controllerMapJson = this.GetControllerMapJson(player, controllerIdentifier, categoryId, layoutId);
			if (string.IsNullOrEmpty(controllerMapJson))
			{
				return null;
			}
			ControllerMap controllerMap = ControllerMap.CreateFromJson(controllerIdentifier.controllerType, controllerMapJson);
			if (controllerMap == null)
			{
				return null;
			}
			List<int> controllerMapKnownActionIds = this.GetControllerMapKnownActionIds(player, controllerIdentifier, categoryId, layoutId);
			this.AddDefaultMappingsForNewActions(controllerIdentifier, controllerMap, controllerMapKnownActionIds);
			return controllerMap;
		}

		private bool LoadControllerElementMapByRole(Player player, Controller controller, string role, int mapCategoryId, int layoutId, Dictionary<string, UserDataStore_KeyValue.ControllerElementByRoleMap> elementByRoleMaps)
		{
			if (string.IsNullOrEmpty(role))
			{
				return false;
			}
			this._sb.Length = 0;
			UserDataStore_KeyValue.AppendPlayerKey(this._sb, player);
			UserDataStore_KeyValue.AppendControllerElementByRoleMapKey(this._sb, role, mapCategoryId, layoutId, 0);
			bool flag;
			try
			{
				string text;
				if (!UserDataStore_KeyValue.TryGetString(this.dataStore, this._sb.ToString(), out text))
				{
					flag = false;
				}
				else if (string.IsNullOrEmpty(text))
				{
					flag = false;
				}
				else
				{
					UserDataStore_KeyValue.ControllerElementByRoleMap controllerElementByRoleMap = UserDataStore_KeyValue.ControllerElementByRoleMap.FromJson(role, text);
					if (controllerElementByRoleMap == null)
					{
						flag = false;
					}
					else
					{
						elementByRoleMaps[role] = controllerElementByRoleMap;
						flag = true;
					}
				}
			}
			catch
			{
				flag = false;
			}
			return flag;
		}

		private int LoadInputBehaviors(int playerId)
		{
			Player player = ReInput.players.GetPlayer(playerId);
			if (player == null)
			{
				return 0;
			}
			int num = 0;
			IList<InputBehavior> inputBehaviors = ReInput.mapping.GetInputBehaviors(player.id);
			for (int i = 0; i < inputBehaviors.Count; i++)
			{
				num += this.LoadInputBehaviorNow(player, inputBehaviors[i]);
			}
			return num;
		}

		private int LoadInputBehaviorNow(int playerId, int behaviorId)
		{
			Player player = ReInput.players.GetPlayer(playerId);
			if (player == null)
			{
				return 0;
			}
			InputBehavior inputBehavior = ReInput.mapping.GetInputBehavior(playerId, behaviorId);
			if (inputBehavior == null)
			{
				return 0;
			}
			return this.LoadInputBehaviorNow(player, inputBehavior);
		}

		private int LoadInputBehaviorNow(Player player, InputBehavior inputBehavior)
		{
			if (player == null || inputBehavior == null)
			{
				return 0;
			}
			string inputBehaviorJson = this.GetInputBehaviorJson(player, inputBehavior.id);
			if (inputBehaviorJson == null || inputBehaviorJson == string.Empty)
			{
				return 0;
			}
			if (!inputBehavior.ImportJsonString(inputBehaviorJson))
			{
				return 0;
			}
			return 1;
		}

		private bool LoadControllerAssignmentsNow()
		{
			try
			{
				UserDataStore_KeyValue.ControllerAssignmentSaveInfo controllerAssignmentSaveInfo = this.LoadControllerAssignmentData();
				if (controllerAssignmentSaveInfo == null)
				{
					return false;
				}
				if (this._loadKeyboardAssignments || this._loadMouseAssignments)
				{
					this.LoadKeyboardAndMouseAssignmentsNow(controllerAssignmentSaveInfo);
				}
				if (this._loadJoystickAssignments)
				{
					this.LoadJoystickAssignmentsNow(controllerAssignmentSaveInfo);
				}
			}
			catch
			{
			}
			return true;
		}

		private bool LoadKeyboardAndMouseAssignmentsNow(UserDataStore_KeyValue.ControllerAssignmentSaveInfo data)
		{
			try
			{
				if (data == null && (data = this.LoadControllerAssignmentData()) == null)
				{
					return false;
				}
				foreach (Player player in ReInput.players.AllPlayers)
				{
					if (data.ContainsPlayer(player.id))
					{
						UserDataStore_KeyValue.ControllerAssignmentSaveInfo.PlayerInfo playerInfo = data.players[data.IndexOfPlayer(player.id)];
						if (this._loadKeyboardAssignments)
						{
							player.controllers.hasKeyboard = playerInfo.hasKeyboard;
						}
						if (this._loadMouseAssignments)
						{
							player.controllers.hasMouse = playerInfo.hasMouse;
						}
					}
				}
			}
			catch
			{
			}
			return true;
		}

		private bool LoadJoystickAssignmentsNow(UserDataStore_KeyValue.ControllerAssignmentSaveInfo data)
		{
			try
			{
				if (ReInput.controllers.joystickCount == 0)
				{
					return false;
				}
				if (data == null && (data = this.LoadControllerAssignmentData()) == null)
				{
					return false;
				}
				foreach (Player player in ReInput.players.AllPlayers)
				{
					player.controllers.ClearControllersOfType(ControllerType.Joystick);
				}
				List<UserDataStore_KeyValue.JoystickAssignmentHistoryInfo> list = (this._loadJoystickAssignments ? new List<UserDataStore_KeyValue.JoystickAssignmentHistoryInfo>() : null);
				foreach (Player player2 in ReInput.players.AllPlayers)
				{
					if (data.ContainsPlayer(player2.id))
					{
						UserDataStore_KeyValue.ControllerAssignmentSaveInfo.PlayerInfo playerInfo = data.players[data.IndexOfPlayer(player2.id)];
						for (int i = 0; i < playerInfo.joystickCount; i++)
						{
							UserDataStore_KeyValue.ControllerAssignmentSaveInfo.JoystickInfo joystickInfo2 = playerInfo.joysticks[i];
							if (joystickInfo2 != null)
							{
								Joystick joystick = this.FindJoystickPrecise(joystickInfo2);
								if (joystick != null)
								{
									if (list.Find((UserDataStore_KeyValue.JoystickAssignmentHistoryInfo x) => x.joystick == joystick) == null)
									{
										list.Add(new UserDataStore_KeyValue.JoystickAssignmentHistoryInfo(joystick, joystickInfo2.id));
									}
									player2.controllers.AddController(joystick, false);
								}
							}
						}
					}
				}
				if (this._allowImpreciseJoystickAssignmentMatching)
				{
					foreach (Player player3 in ReInput.players.AllPlayers)
					{
						if (data.ContainsPlayer(player3.id))
						{
							UserDataStore_KeyValue.ControllerAssignmentSaveInfo.PlayerInfo playerInfo2 = data.players[data.IndexOfPlayer(player3.id)];
							for (int j = 0; j < playerInfo2.joystickCount; j++)
							{
								UserDataStore_KeyValue.ControllerAssignmentSaveInfo.JoystickInfo joystickInfo = playerInfo2.joysticks[j];
								if (joystickInfo != null)
								{
									Joystick joystick2 = null;
									int num = list.FindIndex((UserDataStore_KeyValue.JoystickAssignmentHistoryInfo x) => x.oldJoystickId == joystickInfo.id);
									if (num >= 0)
									{
										joystick2 = list[num].joystick;
									}
									else
									{
										List<Joystick> list2;
										if (!this.TryFindJoysticksImprecise(joystickInfo, out list2))
										{
											goto IL_0298;
										}
										using (List<Joystick>.Enumerator enumerator2 = list2.GetEnumerator())
										{
											while (enumerator2.MoveNext())
											{
												Joystick match = enumerator2.Current;
												if (list.Find((UserDataStore_KeyValue.JoystickAssignmentHistoryInfo x) => x.joystick == match) == null)
												{
													joystick2 = match;
													break;
												}
											}
										}
										if (joystick2 == null)
										{
											goto IL_0298;
										}
										list.Add(new UserDataStore_KeyValue.JoystickAssignmentHistoryInfo(joystick2, joystickInfo.id));
									}
									player3.controllers.AddController(joystick2, false);
								}
								IL_0298:;
							}
						}
					}
				}
			}
			catch
			{
			}
			if (ReInput.configuration.autoAssignJoysticks)
			{
				ReInput.controllers.AutoAssignJoysticks();
			}
			return true;
		}

		private UserDataStore_KeyValue.ControllerAssignmentSaveInfo LoadControllerAssignmentData()
		{
			UserDataStore_KeyValue.ControllerAssignmentSaveInfo controllerAssignmentSaveInfo;
			try
			{
				string text;
				if (!UserDataStore_KeyValue.TryGetString(this.dataStore, "ControllerAssignments", out text))
				{
					controllerAssignmentSaveInfo = null;
				}
				else if (string.IsNullOrEmpty(text))
				{
					controllerAssignmentSaveInfo = null;
				}
				else
				{
					UserDataStore_KeyValue.ControllerAssignmentSaveInfo controllerAssignmentSaveInfo2 = JsonParser.FromJson<UserDataStore_KeyValue.ControllerAssignmentSaveInfo>(text);
					if (controllerAssignmentSaveInfo2 == null || controllerAssignmentSaveInfo2.playerCount == 0)
					{
						controllerAssignmentSaveInfo = null;
					}
					else
					{
						controllerAssignmentSaveInfo = controllerAssignmentSaveInfo2;
					}
				}
			}
			catch
			{
				controllerAssignmentSaveInfo = null;
			}
			return controllerAssignmentSaveInfo;
		}

		private IEnumerator LoadJoystickAssignmentsDeferred()
		{
			this._deferredJoystickAssignmentLoadPending = true;
			yield return new WaitForEndOfFrame();
			if (!ReInput.isReady)
			{
				yield break;
			}
			this.LoadJoystickAssignmentsNow(null);
			this.SaveControllerAssignments();
			this._deferredJoystickAssignmentLoadPending = false;
			yield break;
		}

		private void SaveAll()
		{
			IList<Player> allPlayers = ReInput.players.AllPlayers;
			for (int i = 0; i < allPlayers.Count; i++)
			{
				this.SavePlayerDataNow(allPlayers[i]);
			}
			this.SaveAllJoystickCalibrationData();
			if (this.loadControllerAssignments)
			{
				this.SaveControllerAssignments();
			}
			this.dataStore.Save();
			for (int j = 0; j < allPlayers.Count; j++)
			{
				this.OnControllerMapsSaved(allPlayers[j]);
			}
		}

		private void SavePlayerDataNow(int playerId)
		{
			Player player = ReInput.players.GetPlayer(playerId);
			this.SavePlayerDataNow(player);
			this.dataStore.Save();
			this.OnControllerMapsSaved(player);
		}

		private void SavePlayerDataNow(Player player)
		{
			if (player == null)
			{
				return;
			}
			PlayerSaveData saveData = player.GetSaveData(true);
			this.SaveInputBehaviors(player, saveData);
			this.SaveControllerMaps(player, saveData);
		}

		private void SaveAllJoystickCalibrationData()
		{
			IList<Joystick> joysticks = ReInput.controllers.Joysticks;
			for (int i = 0; i < joysticks.Count; i++)
			{
				this.SaveJoystickCalibrationData(joysticks[i]);
			}
		}

		private void SaveJoystickCalibrationData(int joystickId)
		{
			this.SaveJoystickCalibrationData(ReInput.controllers.GetJoystick(joystickId));
		}

		private void SaveJoystickCalibrationData(Joystick joystick)
		{
			if (joystick == null)
			{
				return;
			}
			JoystickCalibrationMapSaveData calibrationMapSaveData = joystick.GetCalibrationMapSaveData();
			string joystickCalibrationMapKey = this.GetJoystickCalibrationMapKey(joystick);
			this.dataStore.SetValue(joystickCalibrationMapKey, calibrationMapSaveData.map.ToJsonString());
		}

		private void SaveJoystickData(int joystickId)
		{
			IList<Player> allPlayers = ReInput.players.AllPlayers;
			for (int i = 0; i < allPlayers.Count; i++)
			{
				Player player = allPlayers[i];
				if (player.controllers.ContainsController(ControllerType.Joystick, joystickId))
				{
					this.SaveControllerMaps(player.id, ControllerType.Joystick, joystickId);
				}
			}
			this.SaveJoystickCalibrationData(joystickId);
		}

		private void SaveControllerDataNow(int playerId, ControllerType controllerType, int controllerId)
		{
			this.SaveControllerMaps(playerId, controllerType, controllerId);
			this.SaveControllerData(controllerType, controllerId);
		}

		private void SaveControllerDataNow(ControllerType controllerType, int controllerId)
		{
			if (controllerType == ControllerType.Joystick)
			{
				this.SaveJoystickCalibrationData(controllerId);
			}
		}

		private void SaveControllerMaps(Player player, PlayerSaveData playerSaveData)
		{
			List<ControllerMapSaveData> list = new List<ControllerMapSaveData>(playerSaveData.AllControllerMapSaveData);
			if (this._actionMappingSaveMode == UserDataStore_KeyValue.ActionMappingSaveMode.ByControllerElementRole)
			{
				list.Sort(new Comparison<ControllerMapSaveData>(UserDataStore_KeyValue.SortOldestToNewest));
			}
			for (int i = 0; i < list.Count; i++)
			{
				this.SaveControllerMap(player, list[i].map);
			}
		}

		private void SaveControllerMaps(int playerId, ControllerType controllerType, int controllerId)
		{
			Player player = ReInput.players.GetPlayer(playerId);
			if (player == null)
			{
				return;
			}
			if (!player.controllers.ContainsController(controllerType, controllerId))
			{
				return;
			}
			ControllerMapSaveData[] mapSaveData = player.controllers.maps.GetMapSaveData(controllerType, controllerId, true);
			if (mapSaveData == null)
			{
				return;
			}
			if (this._actionMappingSaveMode == UserDataStore_KeyValue.ActionMappingSaveMode.ByControllerElementRole)
			{
				List<ControllerMapSaveData> list = new List<ControllerMapSaveData>(mapSaveData);
				list.Sort(new Comparison<ControllerMapSaveData>(UserDataStore_KeyValue.SortOldestToNewest));
				list.CopyTo(mapSaveData);
			}
			for (int i = 0; i < mapSaveData.Length; i++)
			{
				this.SaveControllerMap(player, mapSaveData[i].map);
			}
		}

		private void SaveControllerMap(Player player, ControllerMap controllerMap)
		{
			UserDataStore_KeyValue.ActionMappingSaveMode actionMappingSaveMode = this._actionMappingSaveMode;
			if (actionMappingSaveMode == UserDataStore_KeyValue.ActionMappingSaveMode.ByController)
			{
				this.SaveControllerMapByController(player, controllerMap);
				return;
			}
			if (actionMappingSaveMode != UserDataStore_KeyValue.ActionMappingSaveMode.ByControllerElementRole)
			{
				throw new NotImplementedException();
			}
			this.SaveControllerMapByControllerElementRole(player, controllerMap.controller, controllerMap);
		}

		private void SaveControllerMapByController(Player player, ControllerMap controllerMap)
		{
			string text = this.GetControllerMapKey(player, controllerMap.controller.identifier, controllerMap.categoryId, controllerMap.layoutId, 0);
			this.dataStore.SetValue(text, controllerMap.ToJsonString());
			text = this.GetControllerMapKnownActionIdsKey(player, controllerMap.controller.identifier, controllerMap.categoryId, controllerMap.layoutId, 0);
			this.dataStore.SetValue(text, this.allActionIdsString);
		}

		private void SaveControllerMapByControllerElementRole(Player player, Controller controller, ControllerMap controllerMap)
		{
			if (controller == null)
			{
				return;
			}
			this.SaveControllerMapByController(player, controllerMap);
			IList<ActionElementMap> elementMaps = controllerMap.ElementMaps;
			Dictionary<string, UserDataStore_KeyValue.ControllerElementByRoleMap> dictionary = null;
			for (int i = 0; i < controller.elementCount; i++)
			{
				string role = controller.Elements[i].elementIdentifier.role;
				if (!string.IsNullOrEmpty(role))
				{
					bool flag = false;
					for (int j = 0; j < elementMaps.Count; j++)
					{
						Controller.Element elementById = controller.GetElementById(elementMaps[j].elementIdentifierId);
						if (elementById != null && !(elementById.elementIdentifier.role != role))
						{
							flag |= this.AddControllerElementByRoleMapEntry(player, controllerMap.controller, elementMaps[j], ref dictionary);
						}
					}
					if (!flag)
					{
						if (dictionary == null)
						{
							dictionary = new Dictionary<string, UserDataStore_KeyValue.ControllerElementByRoleMap>();
						}
						dictionary.Add(role, new UserDataStore_KeyValue.ControllerElementByRoleMap
						{
							role = role
						});
					}
				}
			}
			if (dictionary == null)
			{
				return;
			}
			foreach (KeyValuePair<string, UserDataStore_KeyValue.ControllerElementByRoleMap> keyValuePair in dictionary)
			{
				this._sb.Length = 0;
				UserDataStore_KeyValue.AppendPlayerKey(this._sb, player);
				UserDataStore_KeyValue.AppendControllerElementByRoleMapKey(this._sb, keyValuePair.Value.role, controllerMap.categoryId, controllerMap.layoutId, 0);
				this.dataStore.SetValue(this._sb.ToString(), keyValuePair.Value.ToJson());
			}
		}

		private bool AddControllerElementByRoleMapEntry(Player player, Controller controller, ActionElementMap elementMap, ref Dictionary<string, UserDataStore_KeyValue.ControllerElementByRoleMap> maps)
		{
			ControllerElementIdentifier elementIdentifierById = controller.GetElementIdentifierById(elementMap.elementIdentifierId);
			if (elementIdentifierById == null || string.IsNullOrEmpty(elementIdentifierById.role))
			{
				return false;
			}
			if (maps == null)
			{
				maps = new Dictionary<string, UserDataStore_KeyValue.ControllerElementByRoleMap>();
			}
			UserDataStore_KeyValue.ControllerElementByRoleMap controllerElementByRoleMap;
			if (!maps.TryGetValue(elementIdentifierById.role, out controllerElementByRoleMap))
			{
				controllerElementByRoleMap = new UserDataStore_KeyValue.ControllerElementByRoleMap();
				controllerElementByRoleMap.role = elementIdentifierById.role;
				maps.Add(elementIdentifierById.role, controllerElementByRoleMap);
			}
			controllerElementByRoleMap.Add(elementMap);
			return true;
		}

		private void SaveInputBehaviors(Player player, PlayerSaveData playerSaveData)
		{
			if (player == null)
			{
				return;
			}
			InputBehavior[] inputBehaviors = playerSaveData.inputBehaviors;
			for (int i = 0; i < inputBehaviors.Length; i++)
			{
				this.SaveInputBehaviorNow(player, inputBehaviors[i]);
			}
		}

		private void SaveInputBehaviorNow(int playerId, int behaviorId)
		{
			Player player = ReInput.players.GetPlayer(playerId);
			if (player == null)
			{
				return;
			}
			InputBehavior inputBehavior = ReInput.mapping.GetInputBehavior(playerId, behaviorId);
			if (inputBehavior == null)
			{
				return;
			}
			this.SaveInputBehaviorNow(player, inputBehavior);
			this.dataStore.Save();
		}

		private void SaveInputBehaviorNow(Player player, InputBehavior inputBehavior)
		{
			if (player == null || inputBehavior == null)
			{
				return;
			}
			string inputBehaviorKey = this.GetInputBehaviorKey(player, inputBehavior.id);
			this.dataStore.SetValue(inputBehaviorKey, inputBehavior.ToJsonString());
		}

		private bool SaveControllerAssignments()
		{
			try
			{
				UserDataStore_KeyValue.ControllerAssignmentSaveInfo controllerAssignmentSaveInfo = new UserDataStore_KeyValue.ControllerAssignmentSaveInfo(ReInput.players.allPlayerCount);
				for (int i = 0; i < ReInput.players.allPlayerCount; i++)
				{
					Player player = ReInput.players.AllPlayers[i];
					UserDataStore_KeyValue.ControllerAssignmentSaveInfo.PlayerInfo playerInfo = new UserDataStore_KeyValue.ControllerAssignmentSaveInfo.PlayerInfo();
					controllerAssignmentSaveInfo.players[i] = playerInfo;
					playerInfo.id = player.id;
					playerInfo.hasKeyboard = player.controllers.hasKeyboard;
					playerInfo.hasMouse = player.controllers.hasMouse;
					UserDataStore_KeyValue.ControllerAssignmentSaveInfo.JoystickInfo[] array = new UserDataStore_KeyValue.ControllerAssignmentSaveInfo.JoystickInfo[player.controllers.joystickCount];
					playerInfo.joysticks = array;
					for (int j = 0; j < player.controllers.joystickCount; j++)
					{
						Joystick joystick = player.controllers.Joysticks[j];
						array[j] = new UserDataStore_KeyValue.ControllerAssignmentSaveInfo.JoystickInfo
						{
							instanceGuid = joystick.deviceInstanceGuid,
							id = joystick.id,
							hardwareIdentifier = joystick.hardwareIdentifier
						};
					}
				}
				this.dataStore.SetValue("ControllerAssignments", JsonWriter.ToJson(controllerAssignmentSaveInfo));
				this.dataStore.Save();
			}
			catch
			{
			}
			return true;
		}

		private static void AppendPlayerKey(StringBuilder sb, Player player)
		{
			sb.Append("playerId=");
			sb.Append(player.id);
		}

		private string GetControllerMapKey(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId, int ppKeyVersion)
		{
			this._sb.Length = 0;
			UserDataStore_KeyValue.AppendPlayerKey(this._sb, player);
			this._sb.Append("|dataType=ControllerMap");
			UserDataStore_KeyValue.AppendControllerMapKeyCommonSuffix(this._sb, player, controllerIdentifier, categoryId, layoutId, ppKeyVersion);
			return this._sb.ToString();
		}

		private string GetControllerMapKnownActionIdsKey(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId, int ppKeyVersion)
		{
			this._sb.Length = 0;
			UserDataStore_KeyValue.AppendPlayerKey(this._sb, player);
			this._sb.Append("|dataType=ControllerMap_KnownActionIds");
			UserDataStore_KeyValue.AppendControllerMapKeyCommonSuffix(this._sb, player, controllerIdentifier, categoryId, layoutId, ppKeyVersion);
			return this._sb.ToString();
		}

		private static void AppendControllerMapKeyCommonSuffix(StringBuilder sb, Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId, int keyVersion)
		{
			sb.Append("|kv=");
			sb.Append(keyVersion);
			sb.Append("|controllerMapType=");
			sb.Append((int)controllerIdentifier.controllerType);
			sb.Append("|categoryId=");
			sb.Append(categoryId);
			sb.Append("|");
			sb.Append("layoutId=");
			sb.Append(layoutId);
			sb.Append("|hardwareGuid=");
			sb.Append(controllerIdentifier.hardwareTypeGuid);
			if (controllerIdentifier.hardwareTypeGuid == Guid.Empty)
			{
				sb.Append("|hardwareIdentifier=");
				sb.Append(controllerIdentifier.hardwareIdentifier);
			}
			if (controllerIdentifier.controllerType == ControllerType.Joystick)
			{
				sb.Append("|duplicate=");
				sb.Append(UserDataStore_KeyValue.GetDuplicateIndex(player, controllerIdentifier).ToString());
			}
		}

		private static void AppendControllerElementByRoleMapKey(StringBuilder sb, string elementRole, int categoryId, int layoutId, int keyVersion)
		{
			sb.Append("|dataType=ElementRoleMap");
			sb.Append("|kv=");
			sb.Append(keyVersion);
			sb.Append("|categoryId=");
			sb.Append(categoryId);
			sb.Append("|layoutId=");
			sb.Append(layoutId);
			sb.Append("|role=");
			sb.Append(elementRole);
		}

		private string GetJoystickCalibrationMapKey(Joystick joystick)
		{
			this._sb.Length = 0;
			this._sb.Append("dataType=CalibrationMap");
			this._sb.Append("|controllerType=");
			this._sb.Append((int)joystick.type);
			this._sb.Append("|hardwareIdentifier=");
			this._sb.Append(joystick.hardwareIdentifier);
			this._sb.Append("|hardwareGuid=");
			this._sb.Append(joystick.hardwareTypeGuid.ToString());
			return this._sb.ToString();
		}

		private string GetInputBehaviorKey(Player player, int inputBehaviorId)
		{
			this._sb.Length = 0;
			UserDataStore_KeyValue.AppendPlayerKey(this._sb, player);
			this._sb.Append("|dataType=InputBehavior");
			this._sb.Append("|id=");
			this._sb.Append(inputBehaviorId);
			return this._sb.ToString();
		}

		private string GetControllerMapJson(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId)
		{
			for (int i = 0; i >= 0; i--)
			{
				string controllerMapKey = this.GetControllerMapKey(player, controllerIdentifier, categoryId, layoutId, i);
				string text;
				if (UserDataStore_KeyValue.TryGetString(this.dataStore, controllerMapKey, out text) && !string.IsNullOrEmpty(text))
				{
					return text;
				}
			}
			return null;
		}

		private List<int> GetControllerMapKnownActionIds(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId)
		{
			List<int> list = new List<int>();
			string text = null;
			bool flag = false;
			for (int i = 0; i >= 0; i--)
			{
				string controllerMapKnownActionIdsKey = this.GetControllerMapKnownActionIdsKey(player, controllerIdentifier, categoryId, layoutId, i);
				if (UserDataStore_KeyValue.TryGetString(this.dataStore, controllerMapKnownActionIdsKey, out text))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return list;
			}
			if (string.IsNullOrEmpty(text))
			{
				return list;
			}
			string[] array = text.Split(',', StringSplitOptions.None);
			for (int j = 0; j < array.Length; j++)
			{
				int num;
				if (!string.IsNullOrEmpty(array[j]) && int.TryParse(array[j], out num))
				{
					list.Add(num);
				}
			}
			return list;
		}

		private string GetJoystickCalibrationMapJson(Joystick joystick)
		{
			string joystickCalibrationMapKey = this.GetJoystickCalibrationMapKey(joystick);
			string text;
			UserDataStore_KeyValue.TryGetString(this.dataStore, joystickCalibrationMapKey, out text);
			return text;
		}

		private string GetInputBehaviorJson(Player player, int id)
		{
			string inputBehaviorKey = this.GetInputBehaviorKey(player, id);
			string text;
			UserDataStore_KeyValue.TryGetString(this.dataStore, inputBehaviorKey, out text);
			return text;
		}

		private void AddDefaultMappingsForNewActions(ControllerIdentifier controllerIdentifier, ControllerMap controllerMap, List<int> knownActionIds)
		{
			if (controllerMap == null || knownActionIds == null)
			{
				return;
			}
			if (knownActionIds == null || knownActionIds.Count == 0)
			{
				return;
			}
			ControllerMap controllerMapInstance = ReInput.mapping.GetControllerMapInstance(controllerIdentifier, controllerMap.categoryId, controllerMap.layoutId);
			if (controllerMapInstance == null)
			{
				return;
			}
			List<int> list = new List<int>();
			foreach (int num in this.allActionIds)
			{
				if (!knownActionIds.Contains(num))
				{
					list.Add(num);
				}
			}
			if (list.Count == 0)
			{
				return;
			}
			bool flag = false;
			foreach (ActionElementMap actionElementMap in controllerMapInstance.AllMaps)
			{
				if (list.Contains(actionElementMap.actionId) && !controllerMap.DoesElementAssignmentConflict(actionElementMap))
				{
					ElementAssignment elementAssignment = new ElementAssignment(controllerMap.controllerType, actionElementMap.elementType, actionElementMap.elementIdentifierId, actionElementMap.axisRange, actionElementMap.keyCode, actionElementMap.modifierKeyFlags, actionElementMap.actionId, actionElementMap.axisContribution, actionElementMap.invert);
					controllerMap.CreateElementMap(elementAssignment);
				}
			}
			if (flag)
			{
				controllerMap.isModified = false;
			}
		}

		private Joystick FindJoystickPrecise(UserDataStore_KeyValue.ControllerAssignmentSaveInfo.JoystickInfo joystickInfo)
		{
			if (joystickInfo == null)
			{
				return null;
			}
			if (joystickInfo.instanceGuid == Guid.Empty)
			{
				return null;
			}
			IList<Joystick> joysticks = ReInput.controllers.Joysticks;
			for (int i = 0; i < joysticks.Count; i++)
			{
				if (joysticks[i].deviceInstanceGuid == joystickInfo.instanceGuid)
				{
					return joysticks[i];
				}
			}
			return null;
		}

		private bool TryFindJoysticksImprecise(UserDataStore_KeyValue.ControllerAssignmentSaveInfo.JoystickInfo joystickInfo, out List<Joystick> matches)
		{
			matches = null;
			if (joystickInfo == null)
			{
				return false;
			}
			if (string.IsNullOrEmpty(joystickInfo.hardwareIdentifier))
			{
				return false;
			}
			IList<Joystick> joysticks = ReInput.controllers.Joysticks;
			for (int i = 0; i < joysticks.Count; i++)
			{
				if (string.Equals(joysticks[i].hardwareIdentifier, joystickInfo.hardwareIdentifier, StringComparison.OrdinalIgnoreCase))
				{
					if (matches == null)
					{
						matches = new List<Joystick>();
					}
					matches.Add(joysticks[i]);
				}
			}
			return matches != null;
		}

		private void RefreshLayoutManager(int playerId)
		{
			Player player = ReInput.players.GetPlayer(playerId);
			if (player == null)
			{
				return;
			}
			player.controllers.maps.layoutManager.Apply();
		}

		private void OnControllerMapsSaved(Player player)
		{
			if (this._actionMappingSaveMode == UserDataStore_KeyValue.ActionMappingSaveMode.ByControllerElementRole)
			{
				int joystickCount = player.controllers.joystickCount;
				if (joystickCount > 1)
				{
					for (int i = 0; i < joystickCount; i++)
					{
						this.LoadControllerMaps(player.id, ControllerType.Joystick, player.controllers.Joysticks[i].id);
					}
					this.RefreshLayoutManager(player.id);
				}
			}
		}

		private static int GetDuplicateIndex(Player player, ControllerIdentifier controllerIdentifier)
		{
			Controller controller = ReInput.controllers.GetController(controllerIdentifier);
			if (controller == null)
			{
				return 0;
			}
			int num = 0;
			foreach (Controller controller2 in player.controllers.Controllers)
			{
				if (controller2.type == controller.type)
				{
					bool flag = false;
					if (controller.type == ControllerType.Joystick)
					{
						if ((controller2 as Joystick).hardwareTypeGuid != controller.hardwareTypeGuid)
						{
							continue;
						}
						if (controller.hardwareTypeGuid != Guid.Empty)
						{
							flag = true;
						}
					}
					if (flag || !(controller2.hardwareIdentifier != controller.hardwareIdentifier))
					{
						if (controller2 == controller)
						{
							return num;
						}
						num++;
					}
				}
			}
			return num;
		}

		private static bool TryGetString(UserDataStore_KeyValue.IDataStore store, string key, out string result)
		{
			if (store == null || string.IsNullOrEmpty(key))
			{
				result = null;
				return false;
			}
			object obj;
			if (!store.TryGetValue(key, out obj))
			{
				result = null;
				return false;
			}
			result = obj as string;
			return obj is string;
		}

		private static int SortOldestToNewest(ControllerMapSaveData a, ControllerMapSaveData b)
		{
			if (a.map == null)
			{
				if (b.map == null)
				{
					return 0;
				}
				return -1;
			}
			else
			{
				if (b.map == null)
				{
					return 1;
				}
				return a.map.modifiedTime.CompareTo(b.map.modifiedTime);
			}
		}

		private class ControllerAssignmentSaveInfo
		{
			public UserDataStore_KeyValue.ControllerAssignmentSaveInfo.PlayerInfo[] players;

			public int playerCount
			{
				get
				{
					if (this.players == null)
					{
						return 0;
					}
					return this.players.Length;
				}
			}

			public ControllerAssignmentSaveInfo()
			{
			}

			public ControllerAssignmentSaveInfo(int playerCount)
			{
				this.players = new UserDataStore_KeyValue.ControllerAssignmentSaveInfo.PlayerInfo[playerCount];
				for (int i = 0; i < playerCount; i++)
				{
					this.players[i] = new UserDataStore_KeyValue.ControllerAssignmentSaveInfo.PlayerInfo();
				}
			}

			public int IndexOfPlayer(int playerId)
			{
				for (int i = 0; i < this.playerCount; i++)
				{
					if (this.players[i] != null && this.players[i].id == playerId)
					{
						return i;
					}
				}
				return -1;
			}

			public bool ContainsPlayer(int playerId)
			{
				return this.IndexOfPlayer(playerId) >= 0;
			}

			public class PlayerInfo
			{
				public int id;

				public bool hasKeyboard;

				public bool hasMouse;

				public UserDataStore_KeyValue.ControllerAssignmentSaveInfo.JoystickInfo[] joysticks;

				public int joystickCount
				{
					get
					{
						if (this.joysticks == null)
						{
							return 0;
						}
						return this.joysticks.Length;
					}
				}

				public int IndexOfJoystick(int joystickId)
				{
					for (int i = 0; i < this.joystickCount; i++)
					{
						if (this.joysticks[i] != null && this.joysticks[i].id == joystickId)
						{
							return i;
						}
					}
					return -1;
				}

				public bool ContainsJoystick(int joystickId)
				{
					return this.IndexOfJoystick(joystickId) >= 0;
				}
			}

			public class JoystickInfo
			{
				public Guid instanceGuid;

				public string hardwareIdentifier;

				public int id;
			}
		}

		private class JoystickAssignmentHistoryInfo
		{
			public readonly Joystick joystick;

			public readonly int oldJoystickId;

			public JoystickAssignmentHistoryInfo(Joystick joystick, int oldJoystickId)
			{
				if (joystick == null)
				{
					throw new ArgumentNullException("joystick");
				}
				this.joystick = joystick;
				this.oldJoystickId = oldJoystickId;
			}
		}

		protected interface IDataStore
		{
			bool Save();

			bool Load();

			bool Clear();

			bool TryGetValue(string key, out object result);

			bool SetValue(string key, object value);
		}

		[Serializable]
		protected class ControllerElementByRoleMap
		{
			[DoNotSerialize]
			public string role;

			public List<UserDataStore_KeyValue.ControllerElementByRoleMap.Entry> data;

			[Preserve]
			public ControllerElementByRoleMap()
			{
				this.data = new List<UserDataStore_KeyValue.ControllerElementByRoleMap.Entry>();
			}

			public void Add(ActionElementMap elementMap)
			{
				this.data.Add(new UserDataStore_KeyValue.ControllerElementByRoleMap.Entry
				{
					actionId = elementMap.actionId,
					elementType = elementMap.elementType,
					axisRange = elementMap.axisRange,
					invert = elementMap.invert,
					axisContribution = elementMap.axisContribution
				});
			}

			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("role: ");
				stringBuilder.Append(this.role);
				stringBuilder.Append("\nentries:");
				stringBuilder.Append((this.data != null) ? this.data.Count : 0);
				stringBuilder.Append("\n");
				if (this.data != null)
				{
					for (int i = 0; i < this.data.Count; i++)
					{
						stringBuilder.Append("Entry[");
						stringBuilder.Append(i);
						stringBuilder.Append("]:\n");
						stringBuilder.Append(this.data[i]);
					}
				}
				return stringBuilder.ToString();
			}

			public string ToJson()
			{
				return JsonWriter.ToJson(this);
			}

			public static UserDataStore_KeyValue.ControllerElementByRoleMap FromJson(string role, string json)
			{
				UserDataStore_KeyValue.ControllerElementByRoleMap controllerElementByRoleMap = JsonParser.FromJson<UserDataStore_KeyValue.ControllerElementByRoleMap>(json);
				if (controllerElementByRoleMap != null)
				{
					controllerElementByRoleMap.role = role;
				}
				return controllerElementByRoleMap;
			}

			[Serializable]
			public struct Entry
			{
				public int actionId;

				public ControllerElementType elementType;

				public AxisRange axisRange;

				public bool invert;

				public Pole axisContribution;

				public bool TryGetElementAssignment(ControllerType controllerType, Controller.Element targetElement, out ElementAssignment assignment)
				{
					if (targetElement.type == this.elementType)
					{
						assignment = ElementAssignment.CompleteAssignment(controllerType, targetElement.type, targetElement.elementIdentifier.id, this.axisRange, KeyCode.None, ModifierKeyFlags.None, this.actionId, this.axisContribution, this.invert);
						return true;
					}
					ControllerElementType controllerElementType = this.elementType;
					if (controllerElementType != ControllerElementType.Axis)
					{
						if (controllerElementType != ControllerElementType.Button)
						{
							assignment = default(ElementAssignment);
							return false;
						}
						if (targetElement.type == ControllerElementType.Axis)
						{
							assignment = ElementAssignment.CompleteAssignment(controllerType, targetElement.type, targetElement.elementIdentifier.id, AxisRange.Positive, KeyCode.None, ModifierKeyFlags.None, this.actionId, this.axisContribution, false);
							return true;
						}
						assignment = default(ElementAssignment);
						return false;
					}
					else
					{
						if (targetElement.type == ControllerElementType.Button)
						{
							Pole pole = this.axisContribution;
							if (this.axisRange == AxisRange.Full && this.invert)
							{
								pole = Pole.Negative;
							}
							assignment = ElementAssignment.CompleteAssignment(controllerType, targetElement.type, targetElement.elementIdentifier.id, AxisRange.Full, KeyCode.None, ModifierKeyFlags.None, this.actionId, pole, false);
							return true;
						}
						assignment = default(ElementAssignment);
						return false;
					}
				}

				public override string ToString()
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("actionId: ");
					stringBuilder.Append(this.actionId);
					stringBuilder.Append("\nelementType: ");
					stringBuilder.Append(this.elementType);
					stringBuilder.Append("\naxisRange: ");
					stringBuilder.Append(this.axisRange);
					stringBuilder.Append("\ninvert: ");
					stringBuilder.Append(this.invert);
					stringBuilder.Append("\naxisContribution: ");
					stringBuilder.Append(this.axisContribution);
					return stringBuilder.ToString();
				}
			}
		}

		public enum ActionMappingSaveMode
		{
			ByController,
			ByControllerElementRole
		}
	}
}
