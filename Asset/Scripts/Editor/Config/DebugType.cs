using System;
using UnityEditor;

namespace detox3157.ParticleGrass.Editor.Config
{
	[Flags]
	public enum DebugType
	{
		Selected = GizmoType.Selected,
		NonSelected = GizmoType.NonSelected,
	}
}