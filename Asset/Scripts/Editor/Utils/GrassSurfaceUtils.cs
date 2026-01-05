using System;
using detox3157.ParticleGrass.Editor.Core;
using detox3157.ParticleGrass.Surface;
using UnityEditor;
using UnityEngine;

namespace detox3157.ParticleGrass.Editor.Utils
{
	public static class GrassSurfaceUtils
	{
		private const string DefaultTerrainName = "Terrain With Grass";
		private const string DefaultTerrainDataName = "TerrainData";
		private const string CreateTerrainActionName = "Create Terrain with Grass";
		private const string CreateTerrainActionTitle = "Create a new TerrainData asset (required for TerrainGrass)";
		private const string CreateTerrainDirectory = "Assets";
		private const string CreateTerrainAssetExtension = "asset";

		public static void CreateTerrainGrassCommand(MenuCommand menuCommand)
		{
			GrassEditorLifecycle.GetOrCreateGrassSimulation();
			
			var go = CreateTerrain(DefaultTerrainName);
			go.AddComponent<TerrainGrass>();

			GameObjectUtility.SetParentAndAlign(go, menuCommand.context as GameObject);

			Undo.RegisterCreatedObjectUndo(go, CreateTerrainActionName);

			Selection.activeObject = go;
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
				CreateTerrainActionTitle,
				CreateTerrainDirectory,
				DefaultTerrainDataName,
				CreateTerrainAssetExtension
			);

			return string.IsNullOrEmpty(filePath) ? null : filePath;
		}

		private static void SaveTerrainData(TerrainData terrainData, string filePath)
		{
			var assetPath = filePath[filePath.IndexOf(CreateTerrainDirectory, StringComparison.Ordinal)..];
			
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