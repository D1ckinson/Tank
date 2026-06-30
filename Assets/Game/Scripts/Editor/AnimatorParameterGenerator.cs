using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Assets.Editor
{
	public class AnimatorParameterGenerator : EditorWindow
	{
		private readonly List<AnimatorController> _controllers = new();

		private AnimatorController _selectedController;
		private string _enumName = "AnimatorParams";
		private string _outputPath = "Assets/Scripts/Generated/";
		private bool _generatePerControllerEnums = false;
		private Vector2 _scrollPos;
		private Vector2 _controllerListScrollPos;

		[MenuItem("Tools/Animator Parameter Generator")]
		public static void ShowWindow()
		{
			GetWindow<AnimatorParameterGenerator>("Animator Parameter Generator");
		}

		private void OnGUI()
		{
			_scrollPos = EditorGUILayout.BeginScrollView(_scrollPos);

			DrawHeader();
			EditorGUILayout.Space(10);
			DrawSettings();
			EditorGUILayout.Space(10);
			DrawControllerManagement();
			EditorGUILayout.Space(10);
			DrawActions();
			EditorGUILayout.Space(10);
			DrawInfo();
			EditorGUILayout.Space(10);

			if (_selectedController != null)
			{
				DrawParameterList();
			}

			EditorGUILayout.EndScrollView();
		}

		private void DrawHeader()
		{
			GUILayout.Label("Animator Parameter Generator", EditorStyles.boldLabel);
			EditorGUILayout.HelpBox(
				"Generates enums for all parameters of selected Animator Controllers.\n" +
				"Supports multiple controllers and asset search.",
				MessageType.Info);
		}

		private void DrawSettings()
		{
			GUILayout.Label("Settings", EditorStyles.boldLabel);

			_enumName = EditorGUILayout.TextField("Base Enum Name", _enumName);
			_outputPath = EditorGUILayout.TextField("Output Path", _outputPath);
			_generatePerControllerEnums = EditorGUILayout.Toggle(
				"Generate Separate Enums Per Controller",
				_generatePerControllerEnums
			);

			if (_generatePerControllerEnums)
			{
				EditorGUILayout.HelpBox(
					"Each controller will get its own enum with its specific parameters.\n" +
					"Naming: {ControllerName}Params",
					MessageType.Info);
			}
			else
			{
				EditorGUILayout.HelpBox(
					"All parameters from all controllers will be merged into a single enum.",
					MessageType.Info);
			}
		}

		private void DrawControllerManagement()
		{
			GUILayout.Label("Animator Controllers", EditorStyles.boldLabel);

			EditorGUILayout.BeginHorizontal();

			_selectedController = (AnimatorController)EditorGUILayout.ObjectField(
				"Selected Controller", _selectedController, typeof(AnimatorController), false);

			if (GUILayout.Button("Add", GUILayout.Width(50)))
			{
				AddController(_selectedController);
			}

			EditorGUILayout.EndHorizontal();
			EditorGUILayout.Space(5);
			EditorGUILayout.BeginHorizontal();

			if (GUILayout.Button("Find All Controllers in Assets", GUILayout.Height(25)))
			{
				SearchControllersInAssets();
			}

			if (GUILayout.Button("Clear All", GUILayout.Width(80)))
			{
				_controllers.Clear();
			}

			EditorGUILayout.EndHorizontal();

			if (_controllers.Count == 0)
			{
				EditorGUILayout.HelpBox(
					"No controllers selected. Add controllers manually or use search.",
					MessageType.Warning);

				return;
			}

			EditorGUILayout.Space(5);

			_controllerListScrollPos = EditorGUILayout.BeginScrollView(
				_controllerListScrollPos,
				GUILayout.Height(100));

			for (int i = 0; i < _controllers.Count; i++)
			{
				AnimatorController controller = _controllers[i];

				if (controller == null)
				{
					_controllers.RemoveAt(i);
					i--;

					continue;
				}

				EditorGUILayout.BeginHorizontal();

				EditorGUILayout.LabelField(
					controller.name,
					GUILayout.Width(150));

				AnimatorControllerParameter[] parameters = controller.parameters;
				EditorGUILayout.LabelField(
					$"{parameters.Length} params",
					GUILayout.Width(80));

				string paramTypes = string.Join(", ",
					parameters.GroupBy(p => p.type)
						.Select(g => $"{g.Key}: {g.Count()}")
						.Take(2));

				EditorGUILayout.LabelField(
					string.IsNullOrEmpty(paramTypes) ? "No params" : paramTypes,
					GUILayout.MinWidth(100));

				if (GUILayout.Button("X", GUILayout.Width(25)))
				{
					_controllers.RemoveAt(i);
					i--;
				}

				EditorGUILayout.EndHorizontal();
			}

			EditorGUILayout.EndScrollView();
			EditorGUILayout.Space(5);

			EditorGUILayout.LabelField(
				$"Total: {_controllers.Count} controllers",
				EditorStyles.miniLabel);
		}

		private void DrawActions()
		{
			GUILayout.Label("Actions", EditorStyles.boldLabel);
			EditorGUILayout.BeginHorizontal();

			GUI.enabled = _controllers.Count > 0;

			if (GUILayout.Button("Generate Enum(s)", GUILayout.Height(30)))
			{
				GenerateEnums();
			}

			if (GUILayout.Button("Preview Code", GUILayout.Height(30)))
			{
				ShowPreviewWindow();
			}

			GUI.enabled = true;
			EditorGUILayout.EndHorizontal();
		}

		private void DrawInfo()
		{
			if (_controllers.Count == 0)
			{
				return;
			}

			int totalParams = _controllers.Sum(c => c.parameters.Length);

			EditorGUILayout.HelpBox(
				$"Total Controllers: {_controllers.Count}\n" +
				$"Total Parameters: {totalParams}",
				MessageType.Info);
		}

		private void DrawParameterList()
		{
			if (_selectedController == null)
			{
				return;
			}

			GUILayout.Label($"Parameters ({_selectedController.name})", EditorStyles.boldLabel);
			AnimatorControllerParameter[] parameters = _selectedController.parameters;

			foreach (AnimatorControllerParameter param in parameters)
			{
				string typeColor = param.type switch
				{
					AnimatorControllerParameterType.Float => "#00ff00",
					AnimatorControllerParameterType.Int => "#00ffff",
					AnimatorControllerParameterType.Bool => "#ffa500",
					AnimatorControllerParameterType.Trigger => "#ff6b6b",
					_ => "white",
				};

				EditorGUILayout.LabelField(
					param.name,
					$"<color={typeColor}>{param.type}</color>",
					new GUIStyle(EditorStyles.label) { richText = true });
			}
		}

		private void AddController(AnimatorController controller)
		{
			if (controller == null)
			{
				Debug.LogWarning("Cannot add null controller.");

				return;
			}

			if (_controllers.Contains(controller))
			{
				Debug.LogWarning($"Controller {controller.name} is already in the list.");

				return;
			}

			_controllers.Add(controller);
			Debug.Log($"Added controller: {controller.name}");
		}

		private void SearchControllersInAssets()
		{
			string[] guids = AssetDatabase.FindAssets("t:AnimatorController");
			List<AnimatorController> foundControllers = new();

			foreach (string guid in guids)
			{
				string path = AssetDatabase.GUIDToAssetPath(guid);
				AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);

				if (controller == null)
				{
					continue;
				}

				if (controller.parameters.Length > 0)
				{
					foundControllers.Add(controller);
				}
			}

			foundControllers = foundControllers.Distinct().ToList();

			if (foundControllers.Count == 0)
			{
				Debug.LogWarning("No animator controllers found in assets.");

				return;
			}

			int addedCount = 0;

			foreach (AnimatorController controller in foundControllers)
			{
				if (_controllers.Contains(controller))
				{
					continue;
				}

				_controllers.Add(controller);
				addedCount++;
			}

			Debug.Log($"Found {foundControllers.Count} controllers, added {addedCount} new.");
		}

		private void GenerateEnums()
		{
			if (_controllers.Count == 0)
			{
				Debug.LogError("No controllers selected!");

				return;
			}

			if (_generatePerControllerEnums)
			{
				GenerateSeparateEnums();
			}
			else
			{
				GenerateCombinedEnum();
			}

			AssetDatabase.Refresh();
		}

		private void GenerateCombinedEnum()
		{
			Dictionary<string, AnimatorControllerParameterType> allParams = new();

			foreach (AnimatorController controller in _controllers)
			{
				if (controller == null)
				{
					continue;
				}

				foreach (AnimatorControllerParameter param in controller.parameters)
				{
					if (allParams.ContainsKey(param.name) == false)
					{
						allParams[param.name] = param.type;
					}
					else if (allParams[param.name] != param.type)
					{
						allParams[param.name] = AnimatorControllerParameterType.Trigger;
					}
				}
			}

			string enumCode = GenerateCombinedEnumCode(allParams);
			SaveFile(enumCode, $"{_enumName}.cs");

			Debug.Log($"Combined enum generated! Parameters: {allParams.Count}");
		}

		private void GenerateSeparateEnums()
		{
			int generatedCount = 0;

			foreach (AnimatorController controller in _controllers)
			{
				if (controller == null)
				{
					continue;
				}

				AnimatorControllerParameter[] parameters = controller.parameters;

				if (parameters.Length == 0)
				{
					Debug.LogWarning($"Controller {controller.name} has no parameters, skipping.");

					continue;
				}

				string controllerEnumName = $"{GetSafeClassName(controller.name)}Params";
				string enumCode = GenerateSeparateEnumCode(parameters, controllerEnumName);
				SaveFile(enumCode, $"{controllerEnumName}.cs");

				generatedCount++;
			}

			Debug.Log($"Generated {generatedCount} separate enums.");
		}

		private string GenerateCombinedEnumCode(Dictionary<string, AnimatorControllerParameterType> allParams)
		{
			StringBuilder sb = new();

			sb.AppendLine("// <auto-generated>");
			sb.AppendLine("// Generated by AnimatorParameterGenerator");
			sb.AppendLine("// Do not modify manually");
			sb.AppendLine("// </auto-generated>");
			sb.AppendLine();
			sb.AppendLine("namespace Animations");
			sb.AppendLine("{");
			sb.AppendLine($"    public enum {_enumName}");
			sb.AppendLine("    {");

			foreach (var kvp in allParams)
			{
				string safeName = GetSafeParameterName(kvp.Key);
				sb.AppendLine($"        /// <summary>{kvp.Key} ({kvp.Value})</summary>");
				sb.AppendLine($"        {safeName},");
			}

			sb.AppendLine("    }");
			sb.AppendLine("}");

			return sb.ToString();
		}

		private string GenerateSeparateEnumCode(AnimatorControllerParameter[] parameters, string enumName)
		{
			StringBuilder sb = new();

			sb.AppendLine("// <auto-generated>");
			sb.AppendLine("// Generated by AnimatorParameterGenerator");
			sb.AppendLine("// Do not modify manually");
			sb.AppendLine("// </auto-generated>");
			sb.AppendLine();
			sb.AppendLine("namespace Animations");
			sb.AppendLine("{");
			sb.AppendLine($"    public enum {enumName}");
			sb.AppendLine("    {");

			for (int i = 0; i < parameters.Length; i++)
			{
				AnimatorControllerParameter param = parameters[i];
				string safeName = GetSafeParameterName(param.name);

				sb.AppendLine($"        /// <summary>{param.name} ({param.type})</summary>");

				if (i == parameters.Length - 1)
				{
					sb.AppendLine($"        {safeName}");
				}
				else
				{
					sb.AppendLine($"        {safeName},");
				}
			}

			sb.AppendLine("    }");
			sb.AppendLine("}");

			return sb.ToString();
		}

		private void ShowPreviewWindow()
		{
			if (_controllers.Count == 0)
			{
				Debug.LogError("No controllers selected!");

				return;
			}

			string previewCode;

			if (_generatePerControllerEnums)
			{
				AnimatorController controller = _controllers.FirstOrDefault();

				if (controller == null)
				{
					return;
				}

				string controllerEnumName = $"{GetSafeClassName(controller.name)}Params";
				previewCode = GenerateSeparateEnumCode(controller.parameters, controllerEnumName);
			}
			else
			{
				Dictionary<string, AnimatorControllerParameterType> allParams = new();

				foreach (AnimatorController controller in _controllers)
				{
					if (controller == null)
					{
						continue;
					}

					foreach (AnimatorControllerParameter param in controller.parameters)
					{
						if (allParams.ContainsKey(param.name) == false)
						{
							allParams[param.name] = param.type;
						}
						else if (allParams[param.name] != param.type)
						{
							allParams[param.name] = AnimatorControllerParameterType.Trigger;
						}
					}
				}

				previewCode = GenerateCombinedEnumCode(allParams);
			}

			PreviewWindow.ShowWindow(previewCode);
		}

		private string GetSafeClassName(string name)
		{
			string clean = name.Replace(" ", "_").Replace("-", "_").Replace(".", "_");

			if (char.IsDigit(clean[0]))
			{
				clean = "_" + clean;
			}

			return clean;
		}

		private string GetSafeParameterName(string name)
		{
			string clean = name.Replace(" ", "_").Replace("-", "_").Replace(".", "_");

			if (char.IsDigit(clean[0]))
			{
				clean = "_" + clean;
			}

			return clean;
		}

		private void SaveFile(string code, string fileName)
		{
			if (Directory.Exists(_outputPath) == false)
			{
				Directory.CreateDirectory(_outputPath);
			}

			string filePath = Path.Combine(_outputPath, fileName);
			File.WriteAllText(filePath, code);

			Debug.Log($"File saved: {filePath}");
		}
	}

	public class PreviewWindow : EditorWindow
	{
		private string _code;
		private Vector2 _scrollPos;

		public static void ShowWindow(string code)
		{
			PreviewWindow window = GetWindow<PreviewWindow>("Code Preview");
			window._code = code;
			window.Show();
		}

		private void OnGUI()
		{
			if (string.IsNullOrEmpty(_code))
			{
				EditorGUILayout.HelpBox("No code to preview.", MessageType.Info);

				return;
			}

			_scrollPos = EditorGUILayout.BeginScrollView(_scrollPos);

			EditorGUILayout.TextArea(_code, GUILayout.ExpandHeight(true));
			EditorGUILayout.EndScrollView();
			EditorGUILayout.BeginHorizontal();

			if (GUILayout.Button("Copy to Clipboard"))
			{
				GUIUtility.systemCopyBuffer = _code;
				Debug.Log("Code copied to clipboard!");
			}

			if (GUILayout.Button("Close"))
			{
				Close();
			}

			EditorGUILayout.EndHorizontal();
		}
	}
}
