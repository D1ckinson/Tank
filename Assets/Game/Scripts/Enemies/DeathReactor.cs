using System;
using UnityEngine;

namespace Assets.Game.Scripts.Enemies
{
	public class DeathReactor : MonoBehaviour
	{
		[SerializeField] private Rigidbody[] _rigidbodiesToActivate;
		[SerializeField] private Rigidbody[] _rigidbodiesToLaunch;
		[SerializeField] private Renderer[] _renderersToDarken;
		[SerializeField] private ParticleSystem _deathEffect;
		[SerializeField][Min(0f)] private float _launchForce = 5f;
		[SerializeField][Range(0f, 1f)] private float _darknessFactor = 0.5f;

		private Color[] _originalColors;
		private Material[] _materials;

		private void Awake()
		{
			if (_renderersToDarken == null || _renderersToDarken.Length == 0)
			{
				return;
			}

			_materials = new Material[_renderersToDarken.Length];
			_originalColors = new Color[_renderersToDarken.Length];

			for (int i = 0; i < _renderersToDarken.Length; i++)
			{
				if (_renderersToDarken[i] != null)
				{
					_materials[i] = _renderersToDarken[i].material;
					_originalColors[i] = _materials[i].color;
				}
			}
		}

		public void React()
		{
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

			if (_materials != null)
			{
				for (int i = 0; i < _materials.Length; i++)
				{
					if (_materials[i] != null)
					{
						Color darkenedColor = _originalColors[i] * (1f - _darknessFactor);
						_materials[i].color = darkenedColor;
					}
				}
			}

			if (_deathEffect != null)
			{
				_deathEffect.Play();
			}
		}
	}
}
