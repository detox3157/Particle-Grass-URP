using System;
using detox3157.ParticleGrass.Chunks;
using UnityEngine;
using UnityEngine.Rendering;

namespace detox3157.ParticleGrass.Core
{
	[ExecuteInEditMode]
	public abstract class GrassSurface : MonoBehaviour, IGrassSurface
	{
		public static event Action<GrassSurface> OnSurfaceEnabled;
		
		public static event Action<GrassSurface> OnSurfaceDisabled;
		
		private IGrassChunkDivider _grassChunkDivider;
		private Transform _transform;
		private GameObject _gameObject;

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