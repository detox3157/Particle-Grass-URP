using System;
using detox3157.ParticleGrass.Chunks;
using detox3157.ParticleGrass.Config;
using detox3157.ParticleGrass.Updates;
using UnityEngine;
using UnityEngine.Rendering;

namespace detox3157.ParticleGrass.Core
{
	[ExecuteInEditMode]
	public abstract class GrassSurface : MonoBehaviour, IGrassSurface, IUpdatable
	{
		public static event Action<GrassSurface> OnSurfaceEnabled;
		
		public static event Action<GrassSurface> OnSurfaceDisabled;
		
		private Transform _transform;
		private GameObject _gameObject;

		public IGrassChunkDivider GrassChunkDivider { get; private set; }
		public abstract RTHandle Heightmap { get; }
		public abstract Bounds Bounds { get; }

		public Transform Transform
		{
			get {
				if (!_transform)
				{
					_transform = transform;
				} 
                
				return _transform; 
			}
		}

		public GameObject GameObject
		{
			get {
				if (!_gameObject)
				{
					_gameObject = gameObject;
				} 
                
				return _gameObject; 
			}
		}
		
		public abstract void ManagedUpdate();

		public virtual void Initialize(IGrassChunkDivider grassChunkDivider)
		{
			GrassChunkDivider = grassChunkDivider;
			GrassChunkDivider.SetupWithBounds(Bounds);

			GrassConfig.OnConfigChunkSettingsChanged += RecalculateChunks;
		}

		public virtual void Deinitialize()
		{
			GrassConfig.OnConfigChunkSettingsChanged -= RecalculateChunks;
		}

		protected void RecalculateChunks()
		{
			GrassChunkDivider.SetupWithBounds(Bounds);
		}
		
		private void OnEnable()
		{
			OnSurfaceEnabled?.Invoke(this);
		}

		private void OnDisable()
		{
			OnSurfaceDisabled?.Invoke(this);
		}
	}
}