using System;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace detox3157.ParticleGrass.Editor.UI.Components
{
	public class GrassEditorToolTabButton : ToolbarButton, IDisposable
	{
		private const string InactiveClassName = "tool-tab-button";
		private const string ActiveClassName = "tool-tab-button-selected";
		
		private readonly Action _onClicked;

		public GrassEditorToolTabButton(string tabName, Action onClicked)
		{
			base.text = tabName;
			name = $"{tabName}-TabButton";
			
			_onClicked = onClicked;
			AddToClassList(InactiveClassName);
			clicked += _onClicked;
		}

		public void Dispose()
		{
			clicked -= _onClicked;
		}

		public void SetActive(bool active)
		{
			RemoveFromClassList(active? InactiveClassName : ActiveClassName);
			AddToClassList(active? ActiveClassName : InactiveClassName);
		}
	}
}