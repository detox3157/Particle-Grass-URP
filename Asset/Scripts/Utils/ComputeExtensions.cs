using Unity.Mathematics;
using UnityEngine;

namespace detox3157.ParticleGrass.Utils
{
	public static class ComputeExtensions
	{
		public static void Dispatch(this ComputeShader compute, int resolution, int kernelId = 0, int groupSize = 8)
		{
			compute.Dispatch(kernelId, (resolution + groupSize - 1) / groupSize, 1, 1);
		}

		public static void Dispatch(this ComputeShader compute, int2 resolution, int kernelId = 0, int groupSize = 8)
		{
			compute.Dispatch(kernelId, (resolution.x + groupSize - 1) / groupSize, (resolution.y + groupSize - 1) / groupSize, 1);
		}
		
		public static void Dispatch(this ComputeShader compute, int3 resolution, int kernelId = 0, int groupSize = 8)
		{
			compute.Dispatch(kernelId, (resolution.x + groupSize - 1) / groupSize, (resolution.y + groupSize - 1) / groupSize, (resolution.z + groupSize - 1) / groupSize);
		}
	}
}