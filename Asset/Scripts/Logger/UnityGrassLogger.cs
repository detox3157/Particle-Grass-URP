using System;
using System.IO;
using UnityEngine;

namespace detox3157.ParticleGrass.Logs
{
    public class UnityGrassLogger : GrassLogger
    {
        private const string AssetNamePrefix = "Particle Grass";
        private const string DebugTopicSuffix = "::";
        private const string Dot = ".";
        private const string StampFormat = "[{0}] ";
        private const string TimeStampFormat = "HH:mm:ss:ff";

        public static void Inject()
        {
            GrassLogs.InjectLogger(new UnityGrassLogger());
        }

        public override void Log(string message)
        {
            Debug.Log(GetTimeStamp() + message);
        }

        public override void LogWarning(string message)
        {
            Debug.LogWarning(GetTimeStamp() + message);
        }

        public override void LogError(string message)
        {
            Debug.LogError(GetTimeStamp() + message);
        }

        public override void LogException(Exception exception)
        {
            Debug.LogException(exception);
        }

        public override void LogTopic(string message, GrassLogTopicType debugGrassLogTopic = GrassLogTopicType.Temp, string callerFilePath = "", string callerMemberName = "")
        {
            var callerStamp = string.Format(StampFormat, $"{GetCallerName(callerFilePath)}{Dot}{callerMemberName}");
            Debug.Log($"[{AssetNamePrefix}{DebugTopicSuffix}{debugGrassLogTopic}] {GetTimeStamp()}{callerStamp} {message}");
        }

        private static string GetTimeStamp()
        {
            var timeStamp = DateTime.Now.ToString(TimeStampFormat);
            return string.Format(StampFormat, timeStamp);
        }

        private static string GetCallerName(string callerFilePath)
        {
            return Path.GetFileNameWithoutExtension(callerFilePath);
        }
    }
}