using Assets.Game.Scripts.Movements;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public class DeathReactor : MonoBehaviour
	{
		[SerializeField] private Rigidbody[] _rigidbodiesToActivate;
		[SerializeField] private Rigidbody[] _rigidbodiesToLaunch;
		[SerializeField] private Renderer[] _renderersToDarken;
		[SerializeField] private ParticleSystem[] _deathEffects;
		[SerializeField] private Movement _movement;
		[SerializeField] private AudioSource _audio;

		[SerializeField][Min(0f)] private float _launchForce = 5f;
		[SerializeField][Range(0f, 1f)] private float _darknessFactor = 0.5f;

		public void React()
		{
			if (_renderersToDarken != null && _renderersToDarken.Length > 0)
			{
				Material[] materials = new Material[_renderersToDarken.Length];
				Color[] originalColors = new Color[_renderersToDarken.Length];

				for (int i = 0; i < _renderersToDarken.Length; i++)
				{
					if (_renderersToDarken[i] != null)
					{
						materials[i] = _renderersToDarken[i].material;
						originalColors[i] = materials[i].color;

						Color darkenedColor = originalColors[i] * (1f - _darknessFactor);
						materials[i].color = darkenedColor;
					}
				}
			}

			if (_rigidbodiesToActivate != null)
			{
				foreach (Rigidbody rigidbody in _rigidbodiesToActivate)
				{
					if (rigidbody != null)
					{
						rigidbody.isKinematic = false;
					}
				}
			}

			if (_rigidbodiesToLaunch != null)
			{
				foreach (Rigidbody rigidbody in _rigidbodiesToLaunch)
				{
					if (rigidbody != null)
					{
						rigidbody.isKinematic = false;
						rigidbody.AddForce(Vector3.up * _launchForce, ForceMode.Impulse);
					}
				}
			}

			if (_deathEffects != null)
			{
				foreach (ParticleSystem effect in _deathEffects)
				{
					if (effect != null)
					{
						effect.Play();
					}
				}
			}

			if (_movement != null)
			{
				_movement.StopMoving();
			}

			if (_audio != null)
			{
				_audio.Play();
			}
		}
	}
}
