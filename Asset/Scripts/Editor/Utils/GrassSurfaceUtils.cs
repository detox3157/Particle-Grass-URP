using System;
using detox3157.ParticleGrass.Core;
using detox3157.ParticleGrass.Surface;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace detox3157.ParticleGrass.Editor.Utils
{
	public static class GrassSurfaceUtils
	{
		public static void CreateTerrainGrassCommand(MenuCommand menuCommand)
		{
			CreateGrassSimulationIfNeeded();
			
			var go = CreateTerrain("TerrainWithGrass");
			go.AddComponent<TerrainGrass>();

			GameObjectUtility.SetParentAndAlign(go, menuCommand.context as GameObject);

			Undo.RegisterCreatedObjectUndo(go, "Create Terrain");

			Selection.activeObject = go;
		}
		
		private static void CreateGrassSimulationIfNeeded()
		{
			if (Object.FindFirstObjectByType<GrassSimulation>() != null)
			{
				return;
			}
			
			var go = new GameObject("GrassSimulation");
			go.AddComponent<GrassSimulation>();
		}

		private static GameObject CreateTerrain(string name)
		{
			var filePath = GetSaveFilePathFromUser();
			var terrainData = CreateDefaultTerrainData();
			
			SaveTerrainData(terrainData, filePath);
			
			return CreateTerrainObject(terrainData, name);
		}

		private static string GetSaveFilePathFromUser()
		{
			var filePath = EditorUtility.SaveFilePanel(
				"Create a new TerrainData asset (required for TerrainGrass)",
				"Assets",
				"TerrainData",
				"asset"
			);

			return string.IsNullOrEmpty(filePath) ? null : filePath;
		}

		private static void SaveTerrainData(TerrainData terrainData, string filePath)
		{
			var assetPath = filePath[filePath.IndexOf("Assets", StringComparison.Ordinal)..];
			
			AssetDatabase.CreateAsset(terrainData, assetPath);
			AssetDatabase.SaveAssets();
		}

		private static TerrainData CreateDefaultTerrainData()
		{
			var terrainData = new TerrainData
			{
				heightmapResolution = 513,
				alphamapResolution = 512,
				baseMapResolution = 512,
				size = new Vector3(1000f, 600f, 1000f),
			};
			
			terrainData.SetDetailResolution(1024, 8);
			
			return terrainData;
		}

		private static GameObject CreateTerrainObject(TerrainData terrainData, string objectName)
		{
			var go = Terrain.CreateTerrainGameObject(terrainData);
			go.name = objectName;
			return go;
		}
	}
}