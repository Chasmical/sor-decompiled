using System;
using System.Collections.Generic;
using Rewired.Data.Mapping;
using Rewired.Platforms.Custom;

namespace Rewired.Demos.CustomPlatform
{
	public sealed class MyPlatformHardwareJoystickMapPlatformMap : HardwareJoystickMapCustomPlatformMapSO
	{
		public MyPlatformHardwareJoystickMapPlatformMap.PlatformMap platformMap;

		public override HardwareJoystickMap.Platform GetPlatformMap()
		{
			return this.platformMap;
		}

		[Serializable]
		public class PlatformMapBase : HardwareJoystickMapCustomPlatformMap<MyPlatformHardwareJoystickMapPlatformMap.MatchingCriteria>
		{
			protected override object CreateInstance()
			{
				return new MyPlatformHardwareJoystickMapPlatformMap.PlatformMapBase();
			}
		}

		[Serializable]
		public sealed class PlatformMap : MyPlatformHardwareJoystickMapPlatformMap.PlatformMapBase
		{
			public MyPlatformHardwareJoystickMapPlatformMap.PlatformMapBase[] variants;

			public override IList<HardwareJoystickMap.Platform> GetVariants()
			{
				return this.variants;
			}

			protected override object CreateInstance()
			{
				return new MyPlatformHardwareJoystickMapPlatformMap.PlatformMap();
			}
		}

		[Serializable]
		public sealed class MatchingCriteria : HardwareJoystickMapCustomPlatformMap.MatchingCriteria
		{
			public uint vendorId;

			public uint productId;

			public override bool Matches(object customIdentifier)
			{
				if (!(customIdentifier is MyPlatformControllerIdentifier))
				{
					return false;
				}
				MyPlatformControllerIdentifier myPlatformControllerIdentifier = (MyPlatformControllerIdentifier)customIdentifier;
				return (uint)myPlatformControllerIdentifier.productId == this.productId && (uint)myPlatformControllerIdentifier.vendorId == this.vendorId;
			}

			protected override object CreateInstance()
			{
				return new MyPlatformHardwareJoystickMapPlatformMap.MatchingCriteria();
			}

			protected override void DeepClone(object destination)
			{
				base.DeepClone(destination);
				MyPlatformHardwareJoystickMapPlatformMap.MatchingCriteria matchingCriteria = (MyPlatformHardwareJoystickMapPlatformMap.MatchingCriteria)destination;
				matchingCriteria.vendorId = this.vendorId;
				matchingCriteria.productId = this.productId;
			}
		}
	}
}
