using System;
using System.Collections.Generic;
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
		private const string GrassEditorConfigTabName = "Debug Settings";
		private const string GrassConfigTabTitle = "Grass Config";
		private const string GrassResourcesConfigTabTitle = "Grass Resources";
		private const string TabContainerClassName = "tool-tab";
		private const string ToolbarClassName = "tool-toolbar";
		
		[SerializeField] private VisualTreeAsset xml;
		[SerializeField] private GrassEditorConfig grassEditorConfig;
		
		private GrassConfigProvider _grassConfigProvider;
		private GrassEditorToolTab _activeTab;
		private VisualElement _tabContainer;
		private Toolbar _toolbar;
		private List<IDisposable> _tabs;
		
		public static void OpenWindow()
		{
			GetWindow<GrassEditorTool>(EditorToolTitle);
		}

		private void OnEnable()
		{
			_tabs = new List<IDisposable>();
			InitializeRootVisualElement();

			var grassEditorConfigTab = CreateTab(GrassEditorConfigTabName, new GrassEditorConfigInspector(), grassEditorConfig);
			CreateTab(GrassConfigTabTitle, new GrassConfigInspector(), _grassConfigProvider.Config);
			CreateTab(GrassResourcesConfigTabTitle, new GrassConfigResourcesInspector(), _grassConfigProvider.Config);
			
			grassEditorConfigTab.SetActive(true);
			_activeTab = grassEditorConfigTab;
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

			_tabs.Clear();
			_grassConfigProvider.Dispose();
		}

		private GrassEditorToolTab CreateTab(string tabTitle, IScriptableObjectInspector inspector, ScriptableObject scriptableObject)
		{
			var serializedObject = new SerializedObject(scriptableObject);
			var tab = new GrassEditorToolTab(tabTitle, inspector, serializedObject, OnTabSwitched);
			_toolbar.Add(tab.Button);
			_tabContainer.Add(tab.Content);
			_tabs.Add(tab);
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