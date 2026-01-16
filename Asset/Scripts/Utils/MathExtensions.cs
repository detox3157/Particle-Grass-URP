using Unity.Mathematics;

namespace detox3157.ParticleGrass.Utils
{
	public static class MathExtensions
	{
		public static float4 ToVector(this float v) => new float4(v, 0f, 0f, 0f);
		
		public static float4 ToVector(this float2 v) => new float4(v.x, v.y, 0f, 0f);
		
		public static float4 ToVector(this float3 v) => new float4(v.x, v.y, v.z, 0f);
		
		public static float4 ToVector(this int v) => new float4(v, 0f, 0f, 0f);
		
		public static float4 ToVector(this int2 v) => new float4(v.x, v.y, 0f, 0f);
		
		public static float4 ToVector(this int3 v) => new float4(v.x, v.y, v.z, 0f);
		
		public static float4 ToVector(this int4 v) => new float4(v.x, v.y, v.z, v.w);
	}
}