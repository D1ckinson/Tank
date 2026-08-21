using System;
using Assets.Scripts.Tools.Base;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Game.Scripts.Inputs
{
	public class MobileInputReader : IInputReader
	{
		private readonly InputMap _inputMap;

		public MobileInputReader(InputMap inputMap)
		{
			_inputMap = inputMap.ThrowIfNull();

			_inputMap.Player.Delta.performed += OnDeltaPerformed;
			_inputMap.Player.Delta.canceled += OnDeltaPerformed;
		}

		public event Action<Vector2> Moving;

		public void Enable()
		{
			_inputMap.Enable();
		}

		public void Disable()
		{
			_inputMap.Disable();
		}

		public void Dispose()
		{
			_inputMap.Player.Delta.performed -= OnDeltaPerformed;
			_inputMap.Player.Delta.canceled -= OnDeltaPerformed;

			_inputMap.Disable();
			_inputMap.Dispose();
		}

		private void OnDeltaPerformed(InputAction.CallbackContext context)
		{
			Vector2 delta = context.ReadValue<Vector2>();
			Moving?.Invoke(delta);
		}
	}
}
