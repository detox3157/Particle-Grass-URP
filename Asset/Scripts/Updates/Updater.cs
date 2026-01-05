using System.Collections.Generic;

namespace detox3157.ParticleGrass.Updates
{
    public class Updater : IUpdater
    {
        private readonly HashSet<IUpdatable> _updatables = new();

        public void Register(IUpdatable updatable)
        {
            _updatables.Add(updatable);
        }

        public void Unregister(IUpdatable updatable)
        {
            _updatables.Remove(updatable);
        }

        public void ManagedUpdate()
        {
            foreach (var updatable in _updatables)
            {
                updatable.ManagedUpdate();
            }
        }
    }
}