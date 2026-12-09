using System;
using System.Collections.Generic;

[Serializable]
public class SettingsSaveData
{
	public int musicVolume;

	public int SFXVolume;

	public string gameLanguage;

	public bool screenShakeDisabled;

	public bool screenShakeHalved;

	public bool freezeFramesDisabled;

	public bool damageNumbersDisabled;

	public bool objectGlowDisabled;

	public bool autoSortInventory;

	public string autoAim;

	public bool trackpadMode;

	public bool showPlayerIdentifier;

	public bool noShowNPCIdentifier;

	public bool timerOn;

	public bool profanityFilter;

	public bool pvp;

	public bool slowMotionMenus;

	public bool slowMotionCinematic;

	public bool autoEquipWeapons;

	public bool bloodEnabled;

	public bool soundWhenUnfocused;

	public bool alienFXEnabled;

	public string fontSelection;

	public bool endLevelTimer;

	public string splitScreenMode;

	public string splitScreenModeFourPlayer;

	public float cameraSpeedKeyboard;

	public float cameraSpeedG1;

	public float cameraSpeedG2;

	public float cameraSpeedG3;

	public float cameraSpeedG4;

	public int vibrationG1;

	public int vibrationG2;

	public int vibrationG3;

	public int vibrationG4;

	public string buttonImagesG1;

	public string buttonImagesG2;

	public string buttonImagesG3;

	public string buttonImagesG4;

	public bool swapMouseButtons;

	public string minimapSetting;

	public bool twitchOn;

	public string twitchName;

	public string twitchChannel;

	public string twitchOAuth;

	public int twitchVoteDuration;

	public bool twitchTraits;

	public bool twitchLevelFeelings;

	public bool twitchRewards;

	public bool fanTranslationsOn;

	public bool specialCharacterSizeFitting;

	public bool usePolishCharacters;

	public string regionSetting;

	public List<int> joystickAssignments = new List<int>();

	public List<string> earlyProTips = new List<string>();

	public List<string> proTips = new List<string>();

	public bool finishedEarlyProTips;

	public string multLANPlayerName;

	public string multLANLevelSetting;

	public string multInternetLevelSetting;

	public string multHostPort;

	public string multIPAddress;

	public string multClientPort;

	public string multGameTitle;

	public string multPassword;

	public int multPlayerLimit;

	public string multFilter;
}
