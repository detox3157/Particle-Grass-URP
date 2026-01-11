using detox3157.ParticleGrass.Config;

namespace detox3157.ParticleGrass.Chunks
{
	public class GrassChunkDividerFactory : IGrassChunkDividerFactory
	{
		private GrassConfig _config;
		
		public void Initialize(GrassConfig config)
		{
			_config = config;
		}
		
		public IGrassChunkDivider Create()
		{
			return new GrassChunkDivider(_config);
		}
	}
}