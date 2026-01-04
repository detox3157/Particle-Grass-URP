namespace detox3157.ParticleGrass.Config
{
	public interface IGrassConfigProvider
	{
		GrassConfig Config { get; }
		
		void Initialize();

		void Dispose();
	}
}