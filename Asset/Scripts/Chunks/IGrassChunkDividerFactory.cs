using detox3157.ParticleGrass.Config;

namespace detox3157.ParticleGrass.Chunks
{
	public interface IGrassChunkDividerFactory
	{
		void Initialize(GrassConfig config);
		
		IGrassChunkDivider Create();
	}
}