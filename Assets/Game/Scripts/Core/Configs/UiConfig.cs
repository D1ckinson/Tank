using System;
using System.Collections.Generic;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Ui;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

namespace Assets.Game.Scripts.Core.Configs
{
	[CreateAssetMenu(menuName = "Configs/Ui Config")]
	public class UiConfig : ScriptableObject, IUiConfig
	{
		[ContextMenuItem("Update Prefab List", "FindAllUiElements")]
		[SerializeField] private UiElement[] _uiElements;

		private Dictionary<Type, UiElement> _uiElementsMap;

		private void OnEnable()
		{
			InitializeMap();
		}

		public T Get<T>()
			where T : UiElement
		{
			if (_uiElementsMap == null)
			{
				InitializeMap();
			}

			if (_uiElementsMap.TryGetValue(typeof(T), out UiElement element))
			{
				return element as T;
			}

			Debug.LogError($"[UiConfig] UI element of type {typeof(T).Name} was not found in the configuration!");

			return null;
		}

		private void InitializeMap()
		{
			_uiElementsMap = new Dictionary<Type, UiElement>();

			if (_uiElements == null)
			{
				return;
			}

			foreach (UiElement element in _uiElements)
			{
				if (element == null)
				{
					continue;
				}

				Type type = element.GetType();

				if (_uiElementsMap.ContainsKey(type))
				{
					Debug.LogError($"[UiConfig] Duplicate runtime type detected: {type.Name}! Using the first found instance.");

					continue;
				}

				_uiElementsMap.Add(type, element);
			}
		}

#if UNITY_EDITOR
		[ContextMenu("Update UI Prefabs")]
		private void FindAllUiElements()
		{
			const string PrefabsFolderPath = "Assets/Game/Prefabs/UI";

			if (AssetDatabase.IsValidFolder(PrefabsFolderPath) == false)
			{
				Debug.LogError($"[UiConfig] Folder not found: {PrefabsFolderPath}");

				return;
			}

			string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { PrefabsFolderPath });
			List<UiElement> uiElements = new();
			HashSet<Type> types = new();

			foreach (string guid in guids)
			{
				string path = AssetDatabase.GUIDToAssetPath(guid);
				GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);

				if (prefab == null || prefab.TryGetComponent(out UiElement uiElement) == false)
				{
					continue;
				}

				Type type = uiElement.GetType();

				if (types.Add(type) == false)
				{
					Debug.LogWarning($"[UiConfig] Warning! Duplicate type {type.Name} detected in file: {path}.");

					continue;
				}

				uiElements.Add(uiElement);
			}

			Undo.RecordObject(this, "Update UI Elements");
			_uiElements = uiElements.ToArray();

			EditorUtility.SetDirty(this);
			AssetDatabase.SaveAssets();

			Debug.Log($"[UiConfig] Successfully updated! Unique prefabs found: {_uiElements.Length}");
		}
#endif
	}
}
