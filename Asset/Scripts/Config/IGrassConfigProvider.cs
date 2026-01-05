using System;

namespace detox3157.ParticleGrass.Config
{
	public interface IGrassConfigProvider : IDisposable
	{
		GrassConfig Config { get; }
		
		void Initialize();

		void Dispose();
	}
}