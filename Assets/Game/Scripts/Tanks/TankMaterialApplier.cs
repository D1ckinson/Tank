using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Game.Scripts.Tanks
{
	public class TankMaterialApplier : MonoBehaviour
	{
		private const string TextureName = "_MainTex";

		[SerializeField] private TankMaterialData[] _materialData;

		private MaterialPropertyBlock _propertyBlock;

#if UNITY_EDITOR
		private void OnValidate()
		{
			if (_materialData == null)
			{
				return;
			}

			foreach (TankMaterialData data in _materialData)
			{
				if (data.Renderer == null)
				{
					continue;
				}

				int materialCount = data.Renderer.sharedMaterials?.Length ?? 0;

				if (data.MaterialIndices == null || data.MaterialIndices.Length == 0)
				{
					data.MaterialIndices = new int[materialCount];

					for (int i = 0; i < materialCount; i++)
					{
						data.MaterialIndices[i] = i;
					}
				}
				else
				{
					List<int> validIndices = new();

					foreach (int index in data.MaterialIndices)
					{
						if (index >= 0 && index < materialCount)
						{
							validIndices.Add(index);
						}
					}

					data.MaterialIndices = validIndices.ToArray();
				}
			}
		}
#endif

		private void Awake()
		{
			_propertyBlock = new MaterialPropertyBlock();
		}

		public void ApplyPaint(Texture paintTexture)
		{
			if (_materialData == null)
			{
				return;
			}

			foreach (TankMaterialData data in _materialData)
			{
				if (data.Renderer == null || data.MaterialIndices == null || data.MaterialIndices.Length == 0)
				{
					continue;
				}

				if (paintTexture == null)
				{
					foreach (int index in data.MaterialIndices)
					{
						data.Renderer.SetPropertyBlock(null, index);
					}

					continue;
				}

				foreach (int index in data.MaterialIndices)
				{
					data.Renderer.GetPropertyBlock(_propertyBlock, index);
					_propertyBlock.SetTexture(TextureName, paintTexture);
					data.Renderer.SetPropertyBlock(_propertyBlock, index);
				}
			}
		}
	}

	[Serializable]
	public class TankMaterialData
	{
		public Renderer Renderer;
		public int[] MaterialIndices;
	}
}