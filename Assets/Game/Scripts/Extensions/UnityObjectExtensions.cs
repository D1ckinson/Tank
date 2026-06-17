using System;
using System.Diagnostics;
using System.Reflection;
using Assets.Scripts.Tools.Base;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace Assets.Game.Scripts.Extensions
{
	public static class UnityObjectExtensions
	{
		[Conditional("UNITY_EDITOR")]
		public static void WarnIfFieldsNull(this MonoBehaviour monoBehaviour)
		{
			if (monoBehaviour == null)
			{
				return;
			}

			Type type = monoBehaviour.GetType();
			FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

			foreach (FieldInfo field in fields)
			{
				bool isSerialized = field.IsPublic || field.HasAttribute<SerializeField>();

				if (isSerialized == false || field.HasAttribute<HideInInspector>())
				{
					continue;
				}

				object value = field.GetValue(monoBehaviour);

				if (value == null)
				{
					Debug.LogWarning($"[{type.Name}] Field '{field.Name}' is not assigned!", monoBehaviour);
				}
			}
		}
	}
}
