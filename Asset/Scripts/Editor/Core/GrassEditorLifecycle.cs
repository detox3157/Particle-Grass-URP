using detox3157.ParticleGrass.Core;
using detox3157.ParticleGrass.Editor.Debug;
using UnityEditor;
using UnityEngine;

namespace detox3157.ParticleGrass.Editor.Core
{
	[InitializeOnLoad]
	public static class GrassEditorLifecycle
	{
		private const string DefaultGrassSimulationName = "Grass Simulation";

		public static GrassSimulation GrassSimulation { get; private set; }

		static GrassEditorLifecycle()
		{
			EditorApplication.update += EditorUpdate;

			EditorInitialize();
		}

		public static GrassSimulation GetOrCreateGrassSimulation()
		{
			if (GrassSimulation != null)
			{
				return GrassSimulation;
			}
			
			GrassSimulation = FindGrassSimulation();

			if (GrassSimulation == null)
			{
				GrassSimulation = CreateGrassSimulation();
			}

			return GrassSimulation;
		}

		private static void EditorInitialize()
		{
			GrassDebugger.Initialize();
		}

		private static void EditorUpdate()
		{
			GrassDebugger.EditorUpdate();
		}
		
		private static GrassSimulation FindGrassSimulation()
		{
			return Object.FindFirstObjectByType<GrassSimulation>();
		}

		private static GrassSimulation CreateGrassSimulation()
		{
			var go = new GameObject(DefaultGrassSimulationName);
			return go.AddComponent<GrassSimulation>();
		}
	}
}