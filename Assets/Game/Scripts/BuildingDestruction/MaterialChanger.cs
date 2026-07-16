using UnityEngine;

namespace Assets.Game.Scripts.BuildingDestruction
{
	public class MaterialChanger : MonoBehaviour
	{
		[System.Serializable]
		public struct MaterialSet
		{
			public int setNumber; // Номер набора (например: 1, 2, 3...)
			public Material brickMaterial;
			public Material wallMaterial;
			public Material windowsillMaterial;
		}

		[Header("Настройки пресетов")]
		[SerializeField] private MaterialSet[] materialSets;

		[Header("Текущий выбор")]
		[SerializeField] private int targetSetNumber = 1;

		[ContextMenu("Применить материалы")]
		public void ChangeMaterials()
		{
			// 1. Ищем нужный набор по номеру
			MaterialSet selectedSet = default;
			bool setFound = false;

			foreach (var set in materialSets)
			{
				if (set.setNumber == targetSetNumber)
				{
					selectedSet = set;
					setFound = true;
					break;
				}
			}

			if (!setFound)
			{
				Debug.LogError($"Набор материалов под номером {targetSetNumber} не найден!");
				return;
			}

			// 2. Находим ВСЕ MeshRenderer в этом объекте и его детях
			MeshRenderer[] renderers = GetComponentsInChildren<MeshRenderer>(true);

			if (renderers.Length == 0)
			{
				Debug.LogWarning("Внутри объекта не найдено ни одного MeshRenderer!");
				return;
			}

			int changedCount = 0;

			// 3. Проходимся по каждому рендереру
			foreach (MeshRenderer renderer in renderers)
			{
				Material[] currentMaterials = renderer.sharedMaterials;
				bool isModified = false;

				for (int i = 0; i < currentMaterials.Length; i++)
				{
					if (currentMaterials[i] == null) continue;

					string matName = currentMaterials[i].name;

					// Проверяем имя материала
					if (matName.StartsWith("Brick"))
					{
						if (selectedSet.brickMaterial != null)
						{
							currentMaterials[i] = selectedSet.brickMaterial;
							isModified = true;
						}
					}
					else if (matName.StartsWith("Wall"))
					{
						if (selectedSet.wallMaterial != null)
						{
							currentMaterials[i] = selectedSet.wallMaterial;
							isModified = true;
						}
					}
					else if (matName.StartsWith("Windowsill"))
					{
						if (selectedSet.windowsillMaterial != null)
						{
							currentMaterials[i] = selectedSet.windowsillMaterial;
							isModified = true;
						}
					}
				}

				// Применяем изменения только если этот объект содержал нужные материалы
				if (isModified)
				{
					renderer.sharedMaterials = currentMaterials;
					changedCount++;
				}
			}

			Debug.Log($"Материалы обновлены! Набор №{targetSetNumber} применен к {changedCount} объектам.");
		}
	}
}
