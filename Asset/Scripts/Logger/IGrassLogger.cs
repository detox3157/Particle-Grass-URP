using System;

namespace detox3157.ParticleGrass.Logs
{
    public interface IGrassLogger
    {
        void Log(string message);
        
        void LogWarning(string message);
        
        void LogError(string message);
        
        void LogException(Exception exception);
        
        void LogTopic(string message, GrassLogTopicType grassLogTopicType = GrassLogTopicType.Temp, string callerFilePath = "", string callerMemberName = "");
    }
}