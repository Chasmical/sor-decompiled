using System;
using Epic.OnlineServices.Logging;
using UnityEngine;

namespace EpicTransport
{
	public static class Logger
	{
		public static void EpicDebugLog(LogMessage message)
		{
			if (message.Message.ToString().Contains("Failed to subclass window"))
			{
				return;
			}
			LogLevel level = message.Level;
			if (level <= LogLevel.Error)
			{
				if (level == LogLevel.Fatal)
				{
					Debug.LogException(new Exception(string.Format("Epic Manager: Category - {0} Message - {1}", message.Category, message.Message)));
					return;
				}
				if (level == LogLevel.Error)
				{
					Debug.LogError(string.Format("Epic Manager: Category - {0} Message - {1}", message.Category, message.Message));
					return;
				}
			}
			else
			{
				if (level == LogLevel.Warning)
				{
					Debug.LogWarning(string.Format("Epic Manager: Category - {0} Message - {1}", message.Category, message.Message));
					return;
				}
				if (level == LogLevel.Info)
				{
					Debug.Log(string.Format("Epic Manager: Category - {0} Message - {1}", message.Category, message.Message));
					return;
				}
			}
			Debug.Log(string.Format("Epic Manager: Unknown log processing. Category - {0} Message - {1}", message.Category, message.Message));
		}
	}
}
