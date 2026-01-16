using detox3157.ParticleGrass.Config;
using detox3157.ParticleGrass.Utils;
using Unity.Mathematics;
using UnityEngine;

namespace detox3157.ParticleGrass.Compute
{
	public class ComputeShaders
	{
		private static readonly int HeightmapID = Shader.PropertyToID("_Heightmap");
		private static readonly int ResultID = Shader.PropertyToID("_Result");
		private static readonly int ChunkResolutionID = Shader.PropertyToID("_ChunkResolution");
		private static readonly int ChunksResolutionID = Shader.PropertyToID("_ChunksResolution");
		private static readonly int HeightmapResolutionID = Shader.PropertyToID("_HeightmapResolution");
		
		public static ComputeShaders Instance { get; private set; }
		
		private readonly ComputeShader _heightmapUtilsCompute;

		private readonly int _calculateMinMaxPerChunkKernel;
		
		public static void Initialize(GrassConfig config)
		{
			Instance = new ComputeShaders(config.HeightmapUtilsCompute);
		}
		
		public ComputeShaders(ComputeShader heightmapUtilsCompute)
		{
			_heightmapUtilsCompute = heightmapUtilsCompute;
			
			_calculateMinMaxPerChunkKernel = _heightmapUtilsCompute.FindKernel("CalculateMinMaxPerChunk");
		}

		public float2[] CalculateMinMaxPerChunk(MinMaxPerChunkKernelData data)
		{
			_heightmapUtilsCompute.SetTexture(_calculateMinMaxPerChunkKernel, HeightmapID, data.HeightmapTexture);
			_heightmapUtilsCompute.SetVector(ChunkResolutionID, data.ChunkResolution.ToVector());
			_heightmapUtilsCompute.SetVector(ChunksResolutionID, data.ChunksResolution.ToVector());
			_heightmapUtilsCompute.SetVector(HeightmapResolutionID, data.HeightmapResolution.ToVector());
			var resolution = data.ChunksResolution;
			
			var size = resolution.x * resolution.y;

			var result = new float2[size];
			var resultBuffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, size, 8);
			_heightmapUtilsCompute.SetBuffer(_calculateMinMaxPerChunkKernel, ResultID, resultBuffer);

			_heightmapUtilsCompute.Dispatch(resolution, _calculateMinMaxPerChunkKernel, 8);
			
			resultBuffer.GetData(result);
			resultBuffer.Release();
			return result;
		}
	}
}