using System;
using UnityEngine;

namespace Assets.Game.Scripts.BuildingDestruction
{
	public class MaterialChanger : MonoBehaviour
	{
		[Header("Настройки пресетов")]
		[SerializeField] private MaterialSet[] _materialSets;

		[Header("Текущий выбор")]
		[SerializeField] private int _targetSetNumber = 1;

		[ContextMenu("Применить материалы")]
		public void ChangeMaterials()
		{
			MaterialSet selectedSet = default;
			bool setFound = false;

			foreach (MaterialSet set in _materialSets)
			{
				if (set.setNumber == _targetSetNumber)
				{
					selectedSet = set;
					setFound = true;

					break;
				}
			}

			if (setFound == false)
			{
				Debug.LogError($"Набор материалов под номером {_targetSetNumber} не найден!");

				return;
			}

			MeshRenderer[] renderers = GetComponentsInChildren<MeshRenderer>(true);

			if (renderers.Length == 0)
			{
				Debug.LogWarning("Внутри объекта не найдено ни одного MeshRenderer!");

				return;
			}

			int changedCount = 0;

			foreach (MeshRenderer renderer in renderers)
			{
				Material[] currentMaterials = renderer.sharedMaterials;
				bool isModified = false;

				for (int i = 0; i < currentMaterials.Length; i++)
				{
					if (currentMaterials[i] == null)
					{
						continue;
					}

					string matName = currentMaterials[i].name;

					if (matName.StartsWith("Brick"))
					{
						if (selectedSet.brickMaterial == null)
						{
							continue;
						}

						currentMaterials[i] = selectedSet.brickMaterial;
						isModified = true;
					}
					else if (matName.StartsWith("Wall"))
					{
						if (selectedSet.wallMaterial == null)
						{
							continue;
						}

						currentMaterials[i] = selectedSet.wallMaterial;
						isModified = true;
					}
					else if (matName.StartsWith("Windowsill"))
					{
						if (selectedSet.windowsillMaterial == null)
						{
							continue;
						}

						currentMaterials[i] = selectedSet.windowsillMaterial;
						isModified = true;
					}
				}

				if (isModified)
				{
					renderer.sharedMaterials = currentMaterials;
					changedCount++;
				}
			}

			Debug.Log($"Материалы обновлены! Набор №{_targetSetNumber} применен к {changedCount} объектам.");
		}

		[Serializable]
		public struct MaterialSet
		{
			public int setNumber;
			public Material brickMaterial;
			public Material wallMaterial;
			public Material windowsillMaterial;
		}
	}
}
