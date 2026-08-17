using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Ui
{
	public class HudWindow : UiElement
	{
		[field: SerializeField] public Transform KillCountView { get; private set; }
		
		[field: SerializeField] public TMP_Text KillCountText { get; private set; }
		
		[field: SerializeField] public TMP_Text EnemiesCountText { get; private set; }
		
		[field: SerializeField] public Slider HealthBar { get; private set; }
		
		[field: SerializeField] public Transform DroneIconGroup { get; private set; }
		
		[field: SerializeField] public AimButton AimButton { get; private set; }
		
		[field: SerializeField] public Transform ReloadView { get; private set; }
		
		[field: SerializeField] public SlicedFilledImage ReloadFilling { get; private set; }
	}
}
