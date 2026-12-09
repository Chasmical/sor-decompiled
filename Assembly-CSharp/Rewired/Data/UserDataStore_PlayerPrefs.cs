using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Rewired.Utils.Attributes;
using Rewired.Utils.Libraries.TinyJson;
using UnityEngine;

namespace Rewired.Data
{
	public class UserDataStore_PlayerPrefs : UserDataStore
	{
		private const string thisScriptName = "UserDataStore_PlayerPrefs";

		private const string logPrefix = "Rewired: ";

		private const string playerPrefsKeySuffix_controllerAssignments = "ControllerAssignments";

		private const int controllerMapPPKeyVersion_original = 0;

		private const int controllerMapPPKeyVersion_includeDuplicateJoystickIndex = 1;

		private const int controllerMapPPKeyVersion_supportDisconnectedControllers = 2;

		private const int controllerMapPPKeyVersion_includeFormatVersion = 2;

		private const int controllerMapPPKeyVersion = 2;

		private const int controllerElementByRoleMapPPKeyVersion = 0;

		[SerializeField]
		[Tooltip("Should this script be used? If disabled, nothing will be saved or loaded.")]
		private bool isEnabled = true;

		[SerializeField]
		[Tooltip("Should saved data be loaded on start?")]
		private bool loadDataOnStart = true;

		[SerializeField]
		[Tooltip("Should Player Joystick assignments be saved and loaded? This is not totally reliable for all Joysticks on all platforms. Some platforms/input sources do not provide enough information to reliably save assignments from session to session and reboot to reboot.")]
		private bool loadJoystickAssignments = true;

		[SerializeField]
		[Tooltip("Should Player Keyboard assignments be saved and loaded?")]
		private bool loadKeyboardAssignments = true;

		[SerializeField]
		[Tooltip("Should Player Mouse assignments be saved and loaded?")]
		private bool loadMouseAssignments = true;

		[SerializeField]
		[Tooltip("How should Action mapping data be saved?\n\nBy Controller: Data is stored per-controller. Action mappings apply only to the specific controller for which it was saved.\n\nBy Controller Element Role: Data is stored per-element on the controller if the controller element has a known role. Action mappings are mirrored on controller elements with the same role on all other controllers for the Player. Example: When saving Action mappings for a gamepad, element on all gamepads that have the same roles will inherit the mappings. This allows you to remap once for all compatible gamepads simultaneously, for example. This can extend beyond just gamepads, however. For example: On a console platform, a racing wheel with A, B, X, Y, D-Pad etc. elements will also reflect the same Action mappings if the gamepad is remapped. Action mappings for any controller elements that do not have known roles will be saved per-controller. Warning: Do not use this mode if you need to allow a Player to save different mappings for multiple controllers of the same type such as gamepads. (This option currently works best for gamepads and only miminally for other controller types.)")]
		private UserDataStore_PlayerPrefs.ActionMappingSaveMode _actionMappingSaveMode;

		[SerializeField]
		[Tooltip("The PlayerPrefs key prefix. Change this to change how keys are stored in PlayerPrefs. Changing this will make saved data already stored with the old key no longer accessible.")]
		private string playerPrefsKeyPrefix = "RewiredSaveData";

		[NonSerialized]
		private bool allowImpreciseJoystickAssignmentMatching = true;

		[NonSerialized]
		private bool deferredJoystickAssignmentLoadPending;

		[NonSerialized]
		private bool wasJoystickEverDetected;

		[NonSerialized]
		private List<int> __allActionIds;

		[NonSerialized]
		private string __allActionIdsString;

		[NonSerialized]
		private readonly StringBuilder _sb = new StringBuilder();

		[NonSerialized]
		private Dictionary<string, UserDataStore_PlayerPrefs.ControllerElementByRoleMap> _tempElementByRoleMaps;

		[NonSerialized]
		private Dictionary<string, bool> _tempElementByRoleMapsEnabled;

		public bool IsEnabled
		{
			get
			{
				return this.isEnabled;
			}
			set
			{
				this.isEnabled = value;
			}
		}

		public bool LoadDataOnStart
		{
			get
			{
				return this.loadDataOnStart;
			}
			set
			{
				this.loadDataOnStart = value;
			}
		}

		public bool LoadJoystickAssignments
		{
			get
			{
				return this.loadJoystickAssignments;
			}
			set
			{
				this.loadJoystickAssignments = value;
			}
		}

		public bool LoadKeyboardAssignments
		{
			get
			{
				return this.loadKeyboardAssignments;
			}
			set
			{
				this.loadKeyboardAssignments = value;
			}
		}

		public bool LoadMouseAssignments
		{
			get
			{
				return this.loadMouseAssignments;
			}
			set
			{
				this.loadMouseAssignments = value;
			}
		}

		public UserDataStore_PlayerPrefs.ActionMappingSaveMode actionMappingSaveMode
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

		public string PlayerPrefsKeyPrefix
		{
			get
			{
				return this.playerPrefsKeyPrefix;
			}
			set
			{
				this.playerPrefsKeyPrefix = value;
			}
		}

		private string playerPrefsKey_controllerAssignments
		{
			get
			{
				return string.Format("{0}_{1}", this.playerPrefsKeyPrefix, "ControllerAssignments");
			}
		}

		private bool loadControllerAssignments
		{
			get
			{
				return this.loadKeyboardAssignments || this.loadMouseAssignments || this.loadJoystickAssignments;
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
			if (!this.isEnabled)
			{
				Debug.LogWarning("Rewired: UserDataStore_PlayerPrefs is disabled and will not save any data.", this);
				return;
			}
			this.SaveAll();
		}

		public override void SaveControllerData(int playerId, ControllerType controllerType, int controllerId)
		{
			if (!this.isEnabled)
			{
				Debug.LogWarning("Rewired: UserDataStore_PlayerPrefs is disabled and will not save any data.", this);
				return;
			}
			this.SaveControllerDataNow(playerId, controllerType, controllerId);
		}

		public override void SaveControllerData(ControllerType controllerType, int controllerId)
		{
			if (!this.isEnabled)
			{
				Debug.LogWarning("Rewired: UserDataStore_PlayerPrefs is disabled and will not save any data.", this);
				return;
			}
			this.SaveControllerDataNow(controllerType, controllerId);
		}

		public override void SavePlayerData(int playerId)
		{
			if (!this.isEnabled)
			{
				Debug.LogWarning("Rewired: UserDataStore_PlayerPrefs is disabled and will not save any data.", this);
				return;
			}
			this.SavePlayerDataNow(playerId);
		}

		public override void SaveInputBehavior(int playerId, int behaviorId)
		{
			if (!this.isEnabled)
			{
				Debug.LogWarning("Rewired: UserDataStore_PlayerPrefs is disabled and will not save any data.", this);
				return;
			}
			this.SaveInputBehaviorNow(playerId, behaviorId);
		}

		public override void Load()
		{
			if (!this.isEnabled)
			{
				Debug.LogWarning("Rewired: UserDataStore_PlayerPrefs is disabled and will not load any data.", this);
				return;
			}
			this.LoadAll();
		}

		public override void LoadControllerData(int playerId, ControllerType controllerType, int controllerId)
		{
			if (!this.isEnabled)
			{
				Debug.LogWarning("Rewired: UserDataStore_PlayerPrefs is disabled and will not load any data.", this);
				return;
			}
			this.LoadControllerDataNow(playerId, controllerType, controllerId);
		}

		public override void LoadControllerData(ControllerType controllerType, int controllerId)
		{
			if (!this.isEnabled)
			{
				Debug.LogWarning("Rewired: UserDataStore_PlayerPrefs is disabled and will not load any data.", this);
				return;
			}
			this.LoadControllerDataNow(controllerType, controllerId);
		}

		public override void LoadPlayerData(int playerId)
		{
			if (!this.isEnabled)
			{
				Debug.LogWarning("Rewired: UserDataStore_PlayerPrefs is disabled and will not load any data.", this);
				return;
			}
			this.LoadPlayerDataNow(playerId);
		}

		public override void LoadInputBehavior(int playerId, int behaviorId)
		{
			if (!this.isEnabled)
			{
				Debug.LogWarning("Rewired: UserDataStore_PlayerPrefs is disabled and will not load any data.", this);
				return;
			}
			this.LoadInputBehaviorNow(playerId, behaviorId);
		}

		protected override void OnInitialize()
		{
			if (this.loadDataOnStart)
			{
				this.Load();
				if (this.loadControllerAssignments && ReInput.controllers.joystickCount > 0)
				{
					this.wasJoystickEverDetected = true;
					this.SaveControllerAssignments();
				}
			}
		}

		protected override void OnControllerConnected(ControllerStatusChangedEventArgs args)
		{
			if (!this.isEnabled)
			{
				return;
			}
			if (args.controllerType == ControllerType.Joystick)
			{
				this.LoadJoystickData(args.controllerId);
				if (this.loadDataOnStart && this.loadJoystickAssignments && !this.wasJoystickEverDetected)
				{
					base.StartCoroutine(this.LoadJoystickAssignmentsDeferred());
				}
				if (this.loadJoystickAssignments && !this.deferredJoystickAssignmentLoadPending)
				{
					this.SaveControllerAssignments();
				}
				this.wasJoystickEverDetected = true;
			}
		}

		protected override void OnControllerPreDisconnect(ControllerStatusChangedEventArgs args)
		{
			if (!this.isEnabled)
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
			if (!this.isEnabled)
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
			if (!joystick.ImportCalibrationMapFromXmlString(this.GetJoystickCalibrationMapXml(joystick)))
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
						UserDataStore_PlayerPrefs.ActionMappingSaveMode actionMappingSaveMode = this._actionMappingSaveMode;
						if (actionMappingSaveMode != UserDataStore_PlayerPrefs.ActionMappingSaveMode.ByController)
						{
							if (actionMappingSaveMode != UserDataStore_PlayerPrefs.ActionMappingSaveMode.ByControllerElementRole)
							{
								throw new NotImplementedException();
							}
							Dictionary<string, UserDataStore_PlayerPrefs.ControllerElementByRoleMap> dictionary = ((this._tempElementByRoleMaps != null) ? this._tempElementByRoleMaps : (this._tempElementByRoleMaps = new Dictionary<string, UserDataStore_PlayerPrefs.ControllerElementByRoleMap>()));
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
								foreach (KeyValuePair<string, UserDataStore_PlayerPrefs.ControllerElementByRoleMap> keyValuePair in dictionary)
								{
									UserDataStore_PlayerPrefs.ControllerElementByRoleMap value = keyValuePair.Value;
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
			string controllerMapXml = this.GetControllerMapXml(player, controllerIdentifier, categoryId, layoutId);
			if (string.IsNullOrEmpty(controllerMapXml))
			{
				return null;
			}
			ControllerMap controllerMap = ControllerMap.CreateFromXml(controllerIdentifier.controllerType, controllerMapXml);
			if (controllerMap == null)
			{
				return null;
			}
			List<int> controllerMapKnownActionIds = this.GetControllerMapKnownActionIds(player, controllerIdentifier, categoryId, layoutId);
			this.AddDefaultMappingsForNewActions(controllerIdentifier, controllerMap, controllerMapKnownActionIds);
			return controllerMap;
		}

		private bool LoadControllerElementMapByRole(Player player, Controller controller, string role, int mapCategoryId, int layoutId, Dictionary<string, UserDataStore_PlayerPrefs.ControllerElementByRoleMap> elementByRoleMaps)
		{
			if (string.IsNullOrEmpty(role))
			{
				return false;
			}
			string controllerElementByRoleMapPlayerPrefsKey = this.GetControllerElementByRoleMapPlayerPrefsKey(player, role, mapCategoryId, layoutId, 0);
			bool flag;
			try
			{
				string @string;
				if (!PlayerPrefs.HasKey(controllerElementByRoleMapPlayerPrefsKey) || string.IsNullOrEmpty(@string = PlayerPrefs.GetString(controllerElementByRoleMapPlayerPrefsKey)))
				{
					flag = false;
				}
				else if (string.IsNullOrEmpty(@string))
				{
					flag = false;
				}
				else
				{
					UserDataStore_PlayerPrefs.ControllerElementByRoleMap controllerElementByRoleMap = UserDataStore_PlayerPrefs.ControllerElementByRoleMap.FromJson(role, @string);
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
			string inputBehaviorXml = this.GetInputBehaviorXml(player, inputBehavior.id);
			if (inputBehaviorXml == null || inputBehaviorXml == string.Empty)
			{
				return 0;
			}
			if (!inputBehavior.ImportXmlString(inputBehaviorXml))
			{
				return 0;
			}
			return 1;
		}

		private bool LoadControllerAssignmentsNow()
		{
			try
			{
				UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo controllerAssignmentSaveInfo = this.LoadControllerAssignmentData();
				if (controllerAssignmentSaveInfo == null)
				{
					return false;
				}
				if (this.loadKeyboardAssignments || this.loadMouseAssignments)
				{
					this.LoadKeyboardAndMouseAssignmentsNow(controllerAssignmentSaveInfo);
				}
				if (this.loadJoystickAssignments)
				{
					this.LoadJoystickAssignmentsNow(controllerAssignmentSaveInfo);
				}
			}
			catch
			{
			}
			return true;
		}

		private bool LoadKeyboardAndMouseAssignmentsNow(UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo data)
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
						UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.PlayerInfo playerInfo = data.players[data.IndexOfPlayer(player.id)];
						if (this.loadKeyboardAssignments)
						{
							player.controllers.hasKeyboard = playerInfo.hasKeyboard;
						}
						if (this.loadMouseAssignments)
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

		private bool LoadJoystickAssignmentsNow(UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo data)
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
				List<UserDataStore_PlayerPrefs.JoystickAssignmentHistoryInfo> list = (this.loadJoystickAssignments ? new List<UserDataStore_PlayerPrefs.JoystickAssignmentHistoryInfo>() : null);
				foreach (Player player2 in ReInput.players.AllPlayers)
				{
					if (data.ContainsPlayer(player2.id))
					{
						UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.PlayerInfo playerInfo = data.players[data.IndexOfPlayer(player2.id)];
						for (int i = 0; i < playerInfo.joystickCount; i++)
						{
							UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.JoystickInfo joystickInfo2 = playerInfo.joysticks[i];
							if (joystickInfo2 != null)
							{
								Joystick joystick = this.FindJoystickPrecise(joystickInfo2);
								if (joystick != null)
								{
									if (list.Find((UserDataStore_PlayerPrefs.JoystickAssignmentHistoryInfo x) => x.joystick == joystick) == null)
									{
										list.Add(new UserDataStore_PlayerPrefs.JoystickAssignmentHistoryInfo(joystick, joystickInfo2.id));
									}
									player2.controllers.AddController(joystick, false);
								}
							}
						}
					}
				}
				if (this.allowImpreciseJoystickAssignmentMatching)
				{
					foreach (Player player3 in ReInput.players.AllPlayers)
					{
						if (data.ContainsPlayer(player3.id))
						{
							UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.PlayerInfo playerInfo2 = data.players[data.IndexOfPlayer(player3.id)];
							for (int j = 0; j < playerInfo2.joystickCount; j++)
							{
								UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.JoystickInfo joystickInfo = playerInfo2.joysticks[j];
								if (joystickInfo != null)
								{
									Joystick joystick2 = null;
									int num = list.FindIndex((UserDataStore_PlayerPrefs.JoystickAssignmentHistoryInfo x) => x.oldJoystickId == joystickInfo.id);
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
												if (list.Find((UserDataStore_PlayerPrefs.JoystickAssignmentHistoryInfo x) => x.joystick == match) == null)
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
										list.Add(new UserDataStore_PlayerPrefs.JoystickAssignmentHistoryInfo(joystick2, joystickInfo.id));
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

		private UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo LoadControllerAssignmentData()
		{
			UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo controllerAssignmentSaveInfo;
			try
			{
				if (!PlayerPrefs.HasKey(this.playerPrefsKey_controllerAssignments))
				{
					controllerAssignmentSaveInfo = null;
				}
				else
				{
					string @string = PlayerPrefs.GetString(this.playerPrefsKey_controllerAssignments);
					if (string.IsNullOrEmpty(@string))
					{
						controllerAssignmentSaveInfo = null;
					}
					else
					{
						UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo controllerAssignmentSaveInfo2 = JsonParser.FromJson<UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo>(@string);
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
			}
			catch
			{
				controllerAssignmentSaveInfo = null;
			}
			return controllerAssignmentSaveInfo;
		}

		private IEnumerator LoadJoystickAssignmentsDeferred()
		{
			this.deferredJoystickAssignmentLoadPending = true;
			yield return new WaitForEndOfFrame();
			if (!ReInput.isReady)
			{
				yield break;
			}
			this.LoadJoystickAssignmentsNow(null);
			this.SaveControllerAssignments();
			this.deferredJoystickAssignmentLoadPending = false;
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
			PlayerPrefs.Save();
			for (int j = 0; j < allPlayers.Count; j++)
			{
				this.OnControllerMapsSaved(allPlayers[j]);
			}
		}

		private void SavePlayerDataNow(int playerId)
		{
			Player player = ReInput.players.GetPlayer(playerId);
			this.SavePlayerDataNow(player);
			PlayerPrefs.Save();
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
			PlayerPrefs.SetString(this.GetJoystickCalibrationMapPlayerPrefsKey(joystick), calibrationMapSaveData.map.ToXmlString());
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
			this.SaveControllerDataNow(controllerType, controllerId);
			PlayerPrefs.Save();
		}

		private void SaveControllerDataNow(ControllerType controllerType, int controllerId)
		{
			if (controllerType == ControllerType.Joystick)
			{
				this.SaveJoystickCalibrationData(controllerId);
			}
			PlayerPrefs.Save();
		}

		private void SaveControllerMaps(Player player, PlayerSaveData playerSaveData)
		{
			List<ControllerMapSaveData> list = new List<ControllerMapSaveData>(playerSaveData.AllControllerMapSaveData);
			if (this._actionMappingSaveMode == UserDataStore_PlayerPrefs.ActionMappingSaveMode.ByControllerElementRole)
			{
				list.Sort(new Comparison<ControllerMapSaveData>(UserDataStore_PlayerPrefs.SortOldestToNewest));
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
			if (this._actionMappingSaveMode == UserDataStore_PlayerPrefs.ActionMappingSaveMode.ByControllerElementRole)
			{
				List<ControllerMapSaveData> list = new List<ControllerMapSaveData>(mapSaveData);
				list.Sort(new Comparison<ControllerMapSaveData>(UserDataStore_PlayerPrefs.SortOldestToNewest));
				list.CopyTo(mapSaveData);
			}
			for (int i = 0; i < mapSaveData.Length; i++)
			{
				this.SaveControllerMap(player, mapSaveData[i].map);
			}
		}

		private void SaveControllerMap(Player player, ControllerMap controllerMap)
		{
			UserDataStore_PlayerPrefs.ActionMappingSaveMode actionMappingSaveMode = this._actionMappingSaveMode;
			if (actionMappingSaveMode == UserDataStore_PlayerPrefs.ActionMappingSaveMode.ByController)
			{
				this.SaveControllerMapByController(player, controllerMap);
				return;
			}
			if (actionMappingSaveMode != UserDataStore_PlayerPrefs.ActionMappingSaveMode.ByControllerElementRole)
			{
				throw new NotImplementedException();
			}
			this.SaveControllerMapByControllerElementRole(player, controllerMap.controller, controllerMap);
		}

		private void SaveControllerMapByController(Player player, ControllerMap controllerMap)
		{
			PlayerPrefs.SetString(this.GetControllerMapPlayerPrefsKey(player, controllerMap.controller.identifier, controllerMap.categoryId, controllerMap.layoutId, 2), controllerMap.ToXmlString());
			PlayerPrefs.SetString(this.GetControllerMapKnownActionIdsPlayerPrefsKey(player, controllerMap.controller.identifier, controllerMap.categoryId, controllerMap.layoutId, 2), this.allActionIdsString);
		}

		private void SaveControllerMapByControllerElementRole(Player player, Controller controller, ControllerMap controllerMap)
		{
			if (controller == null)
			{
				return;
			}
			this.SaveControllerMapByController(player, controllerMap);
			IList<ActionElementMap> elementMaps = controllerMap.ElementMaps;
			Dictionary<string, UserDataStore_PlayerPrefs.ControllerElementByRoleMap> dictionary = null;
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
							dictionary = new Dictionary<string, UserDataStore_PlayerPrefs.ControllerElementByRoleMap>();
						}
						dictionary.Add(role, new UserDataStore_PlayerPrefs.ControllerElementByRoleMap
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
			foreach (KeyValuePair<string, UserDataStore_PlayerPrefs.ControllerElementByRoleMap> keyValuePair in dictionary)
			{
				PlayerPrefs.SetString(this.GetControllerElementByRoleMapPlayerPrefsKey(player, keyValuePair.Value.role, controllerMap.categoryId, controllerMap.layoutId, 0), keyValuePair.Value.ToJson());
			}
		}

		private bool AddControllerElementByRoleMapEntry(Player player, Controller controller, ActionElementMap elementMap, ref Dictionary<string, UserDataStore_PlayerPrefs.ControllerElementByRoleMap> maps)
		{
			ControllerElementIdentifier elementIdentifierById = controller.GetElementIdentifierById(elementMap.elementIdentifierId);
			if (elementIdentifierById == null || string.IsNullOrEmpty(elementIdentifierById.role))
			{
				return false;
			}
			if (maps == null)
			{
				maps = new Dictionary<string, UserDataStore_PlayerPrefs.ControllerElementByRoleMap>();
			}
			UserDataStore_PlayerPrefs.ControllerElementByRoleMap controllerElementByRoleMap;
			if (!maps.TryGetValue(elementIdentifierById.role, out controllerElementByRoleMap))
			{
				controllerElementByRoleMap = new UserDataStore_PlayerPrefs.ControllerElementByRoleMap();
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
			PlayerPrefs.Save();
		}

		private void SaveInputBehaviorNow(Player player, InputBehavior inputBehavior)
		{
			if (player == null || inputBehavior == null)
			{
				return;
			}
			PlayerPrefs.SetString(this.GetInputBehaviorPlayerPrefsKey(player, inputBehavior.id), inputBehavior.ToXmlString());
		}

		private bool SaveControllerAssignments()
		{
			try
			{
				UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo controllerAssignmentSaveInfo = new UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo(ReInput.players.allPlayerCount);
				for (int i = 0; i < ReInput.players.allPlayerCount; i++)
				{
					Player player = ReInput.players.AllPlayers[i];
					UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.PlayerInfo playerInfo = new UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.PlayerInfo();
					controllerAssignmentSaveInfo.players[i] = playerInfo;
					playerInfo.id = player.id;
					playerInfo.hasKeyboard = player.controllers.hasKeyboard;
					playerInfo.hasMouse = player.controllers.hasMouse;
					UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.JoystickInfo[] array = new UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.JoystickInfo[player.controllers.joystickCount];
					playerInfo.joysticks = array;
					for (int j = 0; j < player.controllers.joystickCount; j++)
					{
						Joystick joystick = player.controllers.Joysticks[j];
						array[j] = new UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.JoystickInfo
						{
							instanceGuid = joystick.deviceInstanceGuid,
							id = joystick.id,
							hardwareIdentifier = joystick.hardwareIdentifier
						};
					}
				}
				PlayerPrefs.SetString(this.playerPrefsKey_controllerAssignments, JsonWriter.ToJson(controllerAssignmentSaveInfo));
				PlayerPrefs.Save();
			}
			catch
			{
			}
			return true;
		}

		private bool ControllerAssignmentSaveDataExists()
		{
			return PlayerPrefs.HasKey(this.playerPrefsKey_controllerAssignments) && !string.IsNullOrEmpty(PlayerPrefs.GetString(this.playerPrefsKey_controllerAssignments));
		}

		private string GetControllerMapPlayerPrefsKey(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId, int ppKeyVersion)
		{
			this._sb.Length = 0;
			UserDataStore_PlayerPrefs.AppendBaseKey(this._sb, this.playerPrefsKeyPrefix);
			UserDataStore_PlayerPrefs.AppendPlayerKey(this._sb, player);
			UserDataStore_PlayerPrefs.AppendControllerMapKey(this._sb, player, controllerIdentifier, categoryId, layoutId, ppKeyVersion);
			return this._sb.ToString();
		}

		private string GetControllerElementByRoleMapPlayerPrefsKey(Player player, string elementRole, int categoryId, int layoutId, int ppKeyVersion)
		{
			this._sb.Length = 0;
			UserDataStore_PlayerPrefs.AppendBaseKey(this._sb, this.playerPrefsKeyPrefix);
			UserDataStore_PlayerPrefs.AppendPlayerKey(this._sb, player);
			UserDataStore_PlayerPrefs.AppendControllerElementByRoleMapKey(this._sb, elementRole, categoryId, layoutId, ppKeyVersion);
			return this._sb.ToString();
		}

		private string GetJoystickCalibrationMapPlayerPrefsKey(Joystick joystick)
		{
			this._sb.Length = 0;
			UserDataStore_PlayerPrefs.AppendBaseKey(this._sb, this.playerPrefsKeyPrefix);
			UserDataStore_PlayerPrefs.AppendJoystickCalibrationMapKey(this._sb, joystick);
			return this._sb.ToString();
		}

		private string GetControllerMapKnownActionIdsPlayerPrefsKey(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId, int ppKeyVersion)
		{
			this._sb.Length = 0;
			UserDataStore_PlayerPrefs.AppendBaseKey(this._sb, this.playerPrefsKeyPrefix);
			UserDataStore_PlayerPrefs.AppendPlayerKey(this._sb, player);
			UserDataStore_PlayerPrefs.AppendControllerMapKnownActionIdsKey(this._sb, player, controllerIdentifier, categoryId, layoutId, ppKeyVersion);
			return this._sb.ToString();
		}

		private string GetInputBehaviorPlayerPrefsKey(Player player, int inputBehaviorId)
		{
			this._sb.Length = 0;
			UserDataStore_PlayerPrefs.AppendBaseKey(this._sb, this.playerPrefsKeyPrefix);
			UserDataStore_PlayerPrefs.AppendPlayerKey(this._sb, player);
			UserDataStore_PlayerPrefs.AppendInputBehaviorKey(this._sb, inputBehaviorId);
			return this._sb.ToString();
		}

		private static void AppendBaseKey(StringBuilder sb, string playerPrefsKeyPrefix)
		{
			sb.Append(playerPrefsKeyPrefix);
		}

		private static void AppendPlayerKey(StringBuilder sb, Player player)
		{
			sb.Append("|playerName=");
			sb.Append(player.name);
		}

		private static void AppendControllerMapKey(StringBuilder sb, Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId, int ppKeyVersion)
		{
			sb.Append("|dataType=ControllerMap");
			UserDataStore_PlayerPrefs.AppendControllerMapKeyCommonSuffix(sb, player, controllerIdentifier, categoryId, layoutId, ppKeyVersion);
		}

		private static void AppendControllerMapKnownActionIdsKey(StringBuilder sb, Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId, int ppKeyVersion)
		{
			sb.Append("|dataType=ControllerMap_KnownActionIds");
			UserDataStore_PlayerPrefs.AppendControllerMapKeyCommonSuffix(sb, player, controllerIdentifier, categoryId, layoutId, ppKeyVersion);
		}

		private static void AppendControllerMapKeyCommonSuffix(StringBuilder sb, Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId, int ppKeyVersion)
		{
			if (ppKeyVersion >= 2)
			{
				sb.Append("|kv=");
				sb.Append(ppKeyVersion);
			}
			sb.Append("|controllerMapType=");
			sb.Append(UserDataStore_PlayerPrefs.GetControllerMapType(controllerIdentifier.controllerType).Name);
			sb.Append("|categoryId=");
			sb.Append(categoryId);
			sb.Append("|layoutId=");
			sb.Append(layoutId);
			if (ppKeyVersion >= 2)
			{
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
					sb.Append(UserDataStore_PlayerPrefs.GetDuplicateIndex(player, controllerIdentifier));
					return;
				}
			}
			else
			{
				sb.Append("|hardwareIdentifier=");
				sb.Append(controllerIdentifier.hardwareIdentifier);
				if (controllerIdentifier.controllerType == ControllerType.Joystick)
				{
					sb.Append("|hardwareGuid=");
					sb.Append(controllerIdentifier.hardwareTypeGuid);
					if (ppKeyVersion >= 1)
					{
						sb.Append("|duplicate=");
						sb.Append(UserDataStore_PlayerPrefs.GetDuplicateIndex(player, controllerIdentifier));
					}
				}
			}
		}

		private static void AppendControllerElementByRoleMapKey(StringBuilder sb, string elementRole, int categoryId, int layoutId, int ppKeyVersion)
		{
			sb.Append("|dataType=ElementRoleMap");
			sb.Append("|kv=");
			sb.Append(ppKeyVersion);
			sb.Append("|categoryId=");
			sb.Append(categoryId);
			sb.Append("|layoutId=");
			sb.Append(layoutId);
			sb.Append("|role=");
			sb.Append(elementRole);
		}

		private static void AppendJoystickCalibrationMapKey(StringBuilder sb, Joystick joystick)
		{
			sb.Append("|dataType=CalibrationMap");
			sb.Append("|controllerType=");
			sb.Append(joystick.type.ToString());
			sb.Append("|hardwareIdentifier=");
			sb.Append(joystick.hardwareIdentifier);
			sb.Append("|hardwareGuid=");
			sb.Append(joystick.hardwareTypeGuid.ToString());
		}

		private static void AppendInputBehaviorKey(StringBuilder sb, int inputBehaviorId)
		{
			sb.Append("|dataType=InputBehavior");
			sb.Append("|id=");
			sb.Append(inputBehaviorId);
		}

		private string GetControllerMapXml(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId)
		{
			for (int i = 2; i >= 0; i--)
			{
				string controllerMapPlayerPrefsKey = this.GetControllerMapPlayerPrefsKey(player, controllerIdentifier, categoryId, layoutId, i);
				if (PlayerPrefs.HasKey(controllerMapPlayerPrefsKey))
				{
					return PlayerPrefs.GetString(controllerMapPlayerPrefsKey);
				}
			}
			return null;
		}

		private List<int> GetControllerMapKnownActionIds(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId)
		{
			List<int> list = new List<int>();
			string text = null;
			bool flag = false;
			for (int i = 2; i >= 0; i--)
			{
				text = this.GetControllerMapKnownActionIdsPlayerPrefsKey(player, controllerIdentifier, categoryId, layoutId, i);
				if (PlayerPrefs.HasKey(text))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return list;
			}
			string @string = PlayerPrefs.GetString(text);
			if (string.IsNullOrEmpty(@string))
			{
				return list;
			}
			string[] array = @string.Split(',', StringSplitOptions.None);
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

		private string GetJoystickCalibrationMapXml(Joystick joystick)
		{
			string joystickCalibrationMapPlayerPrefsKey = this.GetJoystickCalibrationMapPlayerPrefsKey(joystick);
			if (!PlayerPrefs.HasKey(joystickCalibrationMapPlayerPrefsKey))
			{
				return string.Empty;
			}
			return PlayerPrefs.GetString(joystickCalibrationMapPlayerPrefsKey);
		}

		private string GetInputBehaviorXml(Player player, int id)
		{
			string inputBehaviorPlayerPrefsKey = this.GetInputBehaviorPlayerPrefsKey(player, id);
			if (!PlayerPrefs.HasKey(inputBehaviorPlayerPrefsKey))
			{
				return string.Empty;
			}
			return PlayerPrefs.GetString(inputBehaviorPlayerPrefsKey);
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
					flag = true;
				}
			}
			if (flag)
			{
				controllerMap.isModified = false;
			}
		}

		private Joystick FindJoystickPrecise(UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.JoystickInfo joystickInfo)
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

		private bool TryFindJoysticksImprecise(UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.JoystickInfo joystickInfo, out List<Joystick> matches)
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
			if (this._actionMappingSaveMode == UserDataStore_PlayerPrefs.ActionMappingSaveMode.ByControllerElementRole)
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

		private static Type GetControllerMapType(ControllerType controllerType)
		{
			switch (controllerType)
			{
			case ControllerType.Keyboard:
				return typeof(KeyboardMap);
			case ControllerType.Mouse:
				return typeof(MouseMap);
			case ControllerType.Joystick:
				return typeof(JoystickMap);
			default:
				if (controllerType == ControllerType.Custom)
				{
					return typeof(CustomControllerMap);
				}
				Debug.LogWarning("Rewired: Unknown ControllerType " + controllerType.ToString());
				return null;
			}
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
			public UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.PlayerInfo[] players;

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
				this.players = new UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.PlayerInfo[playerCount];
				for (int i = 0; i < playerCount; i++)
				{
					this.players[i] = new UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.PlayerInfo();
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

				public UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.JoystickInfo[] joysticks;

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

		[Serializable]
		private class ControllerElementByRoleMap
		{
			[DoNotSerialize]
			public string role;

			public List<UserDataStore_PlayerPrefs.ControllerElementByRoleMap.Entry> data;

			[Preserve]
			public ControllerElementByRoleMap()
			{
				this.data = new List<UserDataStore_PlayerPrefs.ControllerElementByRoleMap.Entry>();
			}

			public void Add(ActionElementMap elementMap)
			{
				this.data.Add(new UserDataStore_PlayerPrefs.ControllerElementByRoleMap.Entry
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

			public static UserDataStore_PlayerPrefs.ControllerElementByRoleMap FromJson(string role, string json)
			{
				UserDataStore_PlayerPrefs.ControllerElementByRoleMap controllerElementByRoleMap = JsonParser.FromJson<UserDataStore_PlayerPrefs.ControllerElementByRoleMap>(json);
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
