using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Ui
{
	public class CustomizationWindow : UiElement
	{
		[SerializeField] private SerializedDictionary<CustomizationTab, Transform> _contentParents;
		[SerializeField] private SerializedDictionary<CustomizationTab, Transform> _contentScrolls;

		[field: SerializeField] public TMP_Text TankNameText { get; private set; }

		[field: SerializeField] public TMP_Text TankLevelText { get; private set; }

		[field: SerializeField] public Button BackButton { get; private set; }

		[field: SerializeField] public CustomizationTabsController TabsController { get; private set; }

		public IReadOnlyDictionary<CustomizationTab, Transform> ContentParents => _contentParents;

		public IReadOnlyDictionary<CustomizationTab, Transform> ContentScrolls => _contentScrolls;
	}
}
