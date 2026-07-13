using System;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public class MaterialReplacer : MonoBehaviour
	{
		[SerializeField] private RendererData[] _renderersData;

#if UNITY_EDITOR
		private void OnValidate()
		{
			if (_renderersData == null)
			{
				return;
			}

			foreach (RendererData rendererData in _renderersData)
			{
				if (rendererData.Renderer == null)
				{
					continue;
				}

				int materialCount = rendererData.Renderer.sharedMaterials?.Length ?? 0;

				if (rendererData.Replacements == null || rendererData.Replacements.Length != materialCount)
				{
					rendererData.Replacements = new MaterialReplacement[materialCount];

					for (int i = 0; i < materialCount; i++)
					{
						rendererData.Replacements[i] = new MaterialReplacement
						{
							MaterialIndex = i,
							Type = MaterialType.None
						};
					}
				}
				else
				{
					for (int i = 0; i < rendererData.Replacements.Length && i < materialCount; i++)
					{
						rendererData.Replacements[i].MaterialIndex = i;
					}
				}
			}
		}
#endif

		public void ApplyMaterials(Material mainMaterial, Material additionalMaterial)
		{
			mainMaterial.ThrowIfNull();
			additionalMaterial.ThrowIfNull();

			if (_renderersData == null)
			{
				return;
			}

			foreach (RendererData rendererData in _renderersData)
			{
				if (rendererData.Renderer == null || rendererData.Replacements == null)
				{
					continue;
				}

				Material[] currentMaterials = rendererData.Renderer.materials;

				foreach (MaterialReplacement replacement in rendererData.Replacements)
				{
					if (replacement.MaterialIndex < 0 || replacement.MaterialIndex >= currentMaterials.Length)
					{
						continue;
					}

					switch (replacement.Type)
					{
						case MaterialType.Main:
							currentMaterials[replacement.MaterialIndex] = mainMaterial;
							break;

						case MaterialType.Additional:
							currentMaterials[replacement.MaterialIndex] = additionalMaterial;
							break;

						case MaterialType.None:
						default:
							break;
					}
				}

				rendererData.Renderer.materials = currentMaterials;
			}
		}

		[Serializable]
		public class RendererData
		{
			public Renderer Renderer;
			public MaterialReplacement[] Replacements;
		}

		[Serializable]
		public class MaterialReplacement
		{
			public int MaterialIndex;
			public MaterialType Type;
		}

		public enum MaterialType
		{
			None,
			Main,
			Additional,
		}
	}
}
