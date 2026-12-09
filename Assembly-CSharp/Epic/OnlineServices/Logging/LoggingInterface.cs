using System;

namespace Epic.OnlineServices.Logging
{
	public sealed class LoggingInterface
	{
		public static Result SetCallback(LogMessageFunc callback)
		{
			LogMessageFuncInternal logMessageFuncInternal = new LogMessageFuncInternal(LoggingInterface.LogMessageFuncInternalImplementation);
			Helper.AddStaticCallback("LogMessageFuncInternalImplementation", callback, logMessageFuncInternal);
			return Bindings.EOS_Logging_SetCallback(logMessageFuncInternal);
		}

		public static Result SetLogLevel(LogCategory logCategory, LogLevel logLevel)
		{
			return Bindings.EOS_Logging_SetLogLevel(logCategory, logLevel);
		}

		[MonoPInvokeCallback(typeof(LogMessageFuncInternal))]
		internal static void LogMessageFuncInternalImplementation(ref LogMessageInternal message)
		{
			LogMessageFunc logMessageFunc;
			if (Helper.TryGetStaticCallback<LogMessageFunc>("LogMessageFuncInternalImplementation", out logMessageFunc))
			{
				LogMessage logMessage;
				Helper.Get<LogMessageInternal, LogMessage>(ref message, out logMessage);
				logMessageFunc(ref logMessage);
			}
		}
	}
}
