using UnityEngine;

namespace Assets.Game.Scripts.Ui
{
	public class BattleCanvas : UiElement
	{
		[field: SerializeField] public Transform HudContainer { get; private set; }
		
		[field: SerializeField] public Transform AimContainer { get; private set; }
		
		[field: SerializeField] public Transform MenuContainer { get; private set; }
		
		[field: SerializeField] public Transform PauseContainer { get; private set; }
		
		[field: SerializeField] public Transform SettingsContainer { get; private set; }
		
		[field: SerializeField] public Transform DroneHudContainer { get; private set; }
		
		[field: SerializeField] public Transform LoseWindowContainer { get; private set; }
		
		[field: SerializeField] public Transform BattleMenuContainer { get; private set; }
		
		[field: SerializeField] public Transform RestartWindowContainer { get; private set; }
		
		[field: SerializeField] public Transform VictoryWindowContainer { get; private set; }
	}
}
