namespace detox3157.ParticleGrass.Updates
{
	public interface IUpdater
	{
		void Register(IUpdatable updatable);

		void Unregister(IUpdatable updatable);

		void ManagedUpdate();
	}
}