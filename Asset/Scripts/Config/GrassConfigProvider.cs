using System.IO;
using detox3157.ParticleGrass.Logs;
using UnityEditor;
using UnityEngine;

namespace detox3157.ParticleGrass.Config
{
	public class GrassConfigProvider : IGrassConfigProvider
	{
		private const string RootDirectory = "ParticleGrass";
		private const string DefaultConfigName = "GrassConfig";

		public GrassConfig Config { get; private set; }

		public void Initialize()
		{
			var path = Path.Combine(RootDirectory, DefaultConfigName);
			Config = Resources.Load<GrassConfig>(path);

#if UNITY_EDITOR
			if (Config != null)
			{
				return;
			}
            
			CreateDefaultConfigInstance();
			Config = Resources.Load<GrassConfig>(path);
#endif
		}

		public void Dispose()
		{
			if (Config == null)
			{
				return;
			}
            
			Resources.UnloadAsset(Config);
			Config = null;
		}

#if UNITY_EDITOR
		private static void CreateDefaultConfigInstance()
		{
			GrassLogs.LogTopic("Grass Config not found, creating default config instance", GrassLogTopicType.Config);
            
			var instance = ScriptableObject.CreateInstance<GrassConfig>();
			var fullPath = Path.Combine("Assets", "Resources", RootDirectory);

			if (!Directory.Exists(fullPath))
			{
				Directory.CreateDirectory(fullPath);
			}

			AssetDatabase.CreateAsset(instance, Path.Combine(fullPath, $"{DefaultConfigName}.asset"));
			AssetDatabase.SaveAssets();
			AssetDatabase.Refresh();
		}
#endif
	}
}