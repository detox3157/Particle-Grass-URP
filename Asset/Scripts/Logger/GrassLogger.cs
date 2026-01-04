using System;

namespace detox3157.ParticleGrass.Logs
{
    public abstract class GrassLogger : IGrassLogger
    {
        public abstract void Log(string message);
        
        public abstract void LogWarning(string message);
        
        public abstract void LogError(string message);
        
        public abstract void LogException(Exception exception);
        
        public abstract void LogTopic(string message, GrassLogTopicType grassLogTopicType = GrassLogTopicType.Temp, string callerFilePath = "", string callerFileName = "");
    }
}