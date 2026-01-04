using System;
using detox3157.ParticleGrass.Chunks;
using UnityEngine;
using UnityEngine.Rendering;

namespace detox3157.ParticleGrass.Core
{
	public abstract class GrassSurface : MonoBehaviour, IGrassSurface
	{
		public static event Action<GrassSurface> OnSurfaceEnabled;
		
		public static event Action<GrassSurface> OnSurfaceDisabled;
		
		private IGrassChunkDivider _grassChunkDivider;
		private Transform _transform;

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
		
		public virtual void Initialize(IGrassChunkDivider grassChunkDivider)
		{
			_grassChunkDivider = grassChunkDivider;
		}

		public virtual void Deinitialize()
		{
			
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