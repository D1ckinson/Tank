using Assets.Game.Scripts.Bullets;
using UnityEngine;

namespace Assets.Game.Scripts.Tanks
{
	[CreateAssetMenu(menuName = "Configs/Tank Config")]
	public class TankConfig : ScriptableObject
	{
		[field: SerializeField]
		public Tank Tank { get; private set; }

		[field: SerializeField]
		public Bullet Bullet { get; private set; }

		[field: SerializeField]
		public Bullet SpecialBullet { get; private set; }

		[field: SerializeField]
		public Bullet MenuBullet { get; private set; }

		[field: SerializeField]
		public Sprite Icon { get; private set; }

		[field: SerializeField]
		public string Name { get; private set; }

		[field: SerializeField]
		[field: Min(1)]
		public int ShootCount { get; private set; } = 1;

		[field: SerializeField]
		[field: Min(1)]
		public int SpecialShootCount { get; private set; } = 3;

		[field: SerializeField]
		[field: Min(1)]
		public int AmmoCount { get; private set; } = 4;

		[field: SerializeField]
		[field: Min(1)]
		public int ShootsToCharge { get; private set; } = 3;

		[field: SerializeField]
		[field: Min(1f)]
		public float ReloadTime { get; private set; } = 2f;

		private void OnEnable()
		{
			if (SpecialBullet == null)
			{
				SpecialBullet = Bullet;
			}
		}
	}
}
