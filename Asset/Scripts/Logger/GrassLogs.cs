using System;
using System.Runtime.CompilerServices;
using detox3157.ParticleGrass.Config;

namespace detox3157.ParticleGrass.Logs
{
    public static class GrassLogs
    {
        private static IGrassLogger _grassLogger;
        private static GrassConfig _grassConfig;

        internal static void InjectLogger(IGrassLogger grassLogger)
        {
            _grassLogger = grassLogger;
        }

        public static void Initialize(GrassConfig grassConfig)
        {
            _grassConfig = grassConfig;
        }

        public static void Log(string message)
        {
            if(_grassConfig == null || _grassConfig.Logging) 
            {
                _grassLogger.Log(message);
            }
        }

        public static void LogWarning(string message)
        {
            if(_grassConfig == null || _grassConfig.Logging) {
                _grassLogger.LogWarning(message);
            }
        }

        public static void LogError(string message)
        {
            if (_grassConfig == null || _grassConfig.Logging)
            {
                _grassLogger.LogError(message);
            }
        }
        
        public static void LogException(Exception exception)
        {
            if (_grassConfig == null || _grassConfig.Logging)
            {
                _grassLogger.LogException(exception);
            }
        }

        public static void LogTopic(string message, GrassLogTopicType grassLogTopicType = GrassLogTopicType.Temp, [CallerFilePath] string callerFilePath = "", [CallerMemberName] string callerMemberName ="")
        {
            if (_grassConfig == null || _grassConfig.Logging)
            {
                _grassLogger.LogTopic(message, grassLogTopicType, callerFilePath, callerMemberName);
            }
        }
    }
}