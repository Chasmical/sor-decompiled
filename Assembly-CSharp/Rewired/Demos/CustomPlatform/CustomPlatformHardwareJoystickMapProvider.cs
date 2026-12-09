using System;
using System.Collections.Generic;
using Rewired.Data.Mapping;
using Rewired.Platforms.Custom;

namespace Rewired.Demos.CustomPlatform
{
	[Serializable]
	public class CustomPlatformHardwareJoystickMapProvider : IHardwareJoystickMapCustomPlatformMapProvider
	{
		public List<CustomPlatformHardwareJoystickMapProvider.PlatformDataSet> platformJoystickDataSets;

		public HardwareJoystickMap.Platform GetPlatformMap(int customPlatformId, Guid hardwareTypeGuid)
		{
			CustomPlatformHardwareJoystickMapPlatformDataSet platformDataSet = this.GetPlatformDataSet(customPlatformId);
			if (platformDataSet == null)
			{
				return null;
			}
			return CustomPlatformHardwareJoystickMapProvider.GetPlatformMap(platformDataSet, hardwareTypeGuid);
		}

		private CustomPlatformHardwareJoystickMapPlatformDataSet GetPlatformDataSet(int customPlatformId)
		{
			int count = this.platformJoystickDataSets.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.platformJoystickDataSets[i] != null && this.platformJoystickDataSets[i].platformType == (CustomPlatformType)customPlatformId)
				{
					return this.platformJoystickDataSets[i].dataSet;
				}
			}
			return null;
		}

		private static HardwareJoystickMap.Platform GetPlatformMap(CustomPlatformHardwareJoystickMapPlatformDataSet platformDataSet, Guid hardwareTypeGuid)
		{
			if (platformDataSet == null || platformDataSet.platformMaps == null)
			{
				return null;
			}
			int count = platformDataSet.platformMaps.Count;
			for (int i = 0; i < count; i++)
			{
				if (platformDataSet.platformMaps[i] != null && platformDataSet.platformMaps[i].Matches(hardwareTypeGuid))
				{
					return platformDataSet.platformMaps[i].GetPlatformMap();
				}
			}
			return null;
		}

		[Serializable]
		public class PlatformDataSet
		{
			public CustomPlatformType platformType;

			public CustomPlatformHardwareJoystickMapPlatformDataSet dataSet;
		}
	}
}
