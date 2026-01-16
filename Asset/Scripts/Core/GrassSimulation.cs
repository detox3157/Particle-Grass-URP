using System.Collections.Generic;
using detox3157.ParticleGrass.Chunks;
using detox3157.ParticleGrass.Compute;
using detox3157.ParticleGrass.Config;
using detox3157.ParticleGrass.Logs;
using detox3157.ParticleGrass.Updates;
using UnityEngine;

namespace detox3157.ParticleGrass.Core
{
	[ExecuteInEditMode]
	public class GrassSimulation : MonoBehaviour
	{
		private List<IGrassSurface> _surfaces;
		private IGrassConfigProvider _grassConfigProvider;
		private IGrassChunkDividerFactory _grassChunkDividerFactory;
		private IUpdater _updater;
		
		private void Awake()
		{
			UnityGrassLogger.Inject();
			_grassConfigProvider = new GrassConfigProvider();
			_grassChunkDividerFactory = new GrassChunkDividerFactory();
			_updater = new Updater();
		}

		private void Start()
		{
			_grassConfigProvider.Initialize();
			GrassLogs.Initialize(_grassConfigProvider.Config);
			_grassChunkDividerFactory.Initialize(_grassConfigProvider.Config);
			ComputeShaders.Initialize(_grassConfigProvider.Config);
		}

		private void OnDestroy()
		{
			_grassConfigProvider.Dispose();
		}

		private void OnEnable()
		{
			_surfaces = new List<IGrassSurface>();
			GrassSurface.OnSurfaceEnabled += Register;
			GrassSurface.OnSurfaceDisabled += Unregister;
			
#if UNITY_EDITOR
			RegisterExistingSurfaces();
#endif
		}

		private void OnDisable()
		{
			GrassSurface.OnSurfaceEnabled -= Register;
			GrassSurface.OnSurfaceDisabled -= Unregister;
		}
		
		private void Register(GrassSurface surface)
		{
			var chunkDivider = _grassChunkDividerFactory.Create();
			
			_surfaces.Add(surface);
			surface.Initialize(chunkDivider);
			_updater.Register(surface);
		}
        
		private void Unregister(GrassSurface surface)
		{
			_surfaces.Remove(surface);
			surface.Deinitialize();
			_updater.Unregister(surface);
		}

		private void Update()
		{
			_updater.ManagedUpdate();
		}
		
#if UNITY_EDITOR
		private void OnValidate()
		{
			Awake();
			Start();
		}
		
		private void RegisterExistingSurfaces()
		{
			var surfaces = FindObjectsByType<GrassSurface>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);

			foreach (var surface in surfaces)
			{
				if (!_surfaces.Contains(surface))
				{
					Register(surface);
				}
			}
		}
#endif
	}
}