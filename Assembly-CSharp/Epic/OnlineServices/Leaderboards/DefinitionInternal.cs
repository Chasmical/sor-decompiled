using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Leaderboards
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct DefinitionInternal : IGettable<Definition>, ISettable<Definition>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LeaderboardId;

		private IntPtr m_StatName;

		private LeaderboardAggregation m_Aggregation;

		private long m_StartTime;

		private long m_EndTime;

		public Utf8String LeaderboardId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_LeaderboardId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_LeaderboardId);
			}
		}

		public Utf8String StatName
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_StatName, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_StatName);
			}
		}

		public LeaderboardAggregation Aggregation
		{
			get
			{
				return this.m_Aggregation;
			}
			set
			{
				this.m_Aggregation = value;
			}
		}

		public DateTimeOffset? StartTime
		{
			get
			{
				DateTimeOffset? dateTimeOffset;
				Helper.Get(this.m_StartTime, out dateTimeOffset);
				return dateTimeOffset;
			}
			set
			{
				Helper.Set(value, ref this.m_StartTime);
			}
		}

		public DateTimeOffset? EndTime
		{
			get
			{
				DateTimeOffset? dateTimeOffset;
				Helper.Get(this.m_EndTime, out dateTimeOffset);
				return dateTimeOffset;
			}
			set
			{
				Helper.Set(value, ref this.m_EndTime);
			}
		}

		public void Set(ref Definition other)
		{
			this.m_ApiVersion = 1;
			this.LeaderboardId = other.LeaderboardId;
			this.StatName = other.StatName;
			this.Aggregation = other.Aggregation;
			this.StartTime = other.StartTime;
			this.EndTime = other.EndTime;
		}

		public void Set(ref Definition? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.LeaderboardId = other.Value.LeaderboardId;
				this.StatName = other.Value.StatName;
				this.Aggregation = other.Value.Aggregation;
				this.StartTime = other.Value.StartTime;
				this.EndTime = other.Value.EndTime;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_LeaderboardId);
			Helper.Dispose(ref this.m_StatName);
		}

		public void Get(out Definition output)
		{
			output = default(Definition);
			output.Set(ref this);
		}
	}
}
