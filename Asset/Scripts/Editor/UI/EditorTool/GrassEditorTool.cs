using System;
using detox3157.ParticleGrass.Config;
using detox3157.ParticleGrass.Editor.Config;
using detox3157.ParticleGrass.Editor.UI.Components;
using detox3157.ParticleGrass.Editor.UI.EditorConfig;
using detox3157.ParticleGrass.Editor.UI.RuntimeConfig;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace detox3157.ParticleGrass.Editor.UI.EditorTool
{
	public class GrassEditorTool : EditorWindow
	{
		private const string EditorToolTitle = "Particle Grass";
		private const string TabContainerClassName = "tool-tab";
		private const string ToolbarClassName = "tool-toolbar";
		
		[SerializeField] private VisualTreeAsset xml;
		[SerializeField] private GrassEditorConfig grassEditorConfig;
		
		private GrassConfigProvider _grassConfigProvider;
		private GrassEditorToolTab _activeTab;
		private VisualElement _tabContainer;
		private Toolbar _toolbar;
		private IDisposable[] _tabs;
		
		public static void OpenWindow()
		{
			GetWindow<GrassEditorTool>(EditorToolTitle);
		}

		private void OnEnable()
		{
			InitializeRootVisualElement();

			var grassEditorConfigTab = CreateTab(new GrassEditorConfigInspector(), grassEditorConfig);
			var grassConfigTab = CreateTab(new GrassConfigInspector(), _grassConfigProvider.Config);
			
			grassEditorConfigTab.SetActive(true);
			_activeTab = grassEditorConfigTab;

			_tabs = new IDisposable[] { grassEditorConfigTab, grassConfigTab };
		}

		private void InitializeRootVisualElement()
		{
			xml.CloneTree(rootVisualElement);
			
			_grassConfigProvider = new GrassConfigProvider();
			_grassConfigProvider.Initialize();
			
			_toolbar = new Toolbar();
			_toolbar.AddToClassList(ToolbarClassName);
			rootVisualElement.Add(_toolbar);
			
			_tabContainer = new VisualElement();
			_tabContainer.AddToClassList(TabContainerClassName);
			rootVisualElement.Add(_tabContainer);
		}

		private void OnDisable()
		{
			foreach (var tab in _tabs)
			{
				tab.Dispose();
			}
			
			_grassConfigProvider.Dispose();
		}

		private GrassEditorToolTab CreateTab(IScriptableObjectInspector inspector, ScriptableObject scriptableObject)
		{
			var serializedObject = new SerializedObject(scriptableObject);
			var tab = new GrassEditorToolTab(inspector, serializedObject, OnTabSwitched);
			_toolbar.Add(tab.Button);
			_tabContainer.Add(tab.Content);
			return tab;
		}

		private void OnTabSwitched(GrassEditorToolTab tab)
		{
			_activeTab.SetActive(false);
			_activeTab = tab;
			_activeTab.SetActive(true);
		}
	}
}