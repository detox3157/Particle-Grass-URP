using detox3157.ParticleGrass.Editor.UI.EditorTool;
using detox3157.ParticleGrass.Editor.Utils;
using UnityEditor;

namespace detox3157.ParticleGrass.Editor.Core
{
	public static class ParticleGrassMenuItems
	{
		[MenuItem("Tools/ParticleGrass")]
		public static void OpenParticleGrassTool()
		{
			GrassEditorTool.OpenWindow();
		}
		
		[MenuItem("GameObject/ParticleGrass/TerrainGrass", false, 10)]
		private static void CreateTerrain(MenuCommand menuCommand)
		{
			GrassSurfaceUtils.CreateTerrainGrassCommand(menuCommand);
		}
	}
}