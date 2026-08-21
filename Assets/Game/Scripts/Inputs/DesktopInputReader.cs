using System;
using Assets.Scripts.Tools.Base;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Game.Scripts.Inputs
{
	public class DesktopInputReader : IInputReader
	{
		private readonly InputMap _inputMap;

		private bool _isClicked;
		private Vector2 _cursorPosition;

		public DesktopInputReader(InputMap inputMap)
		{
			_inputMap = inputMap.ThrowIfNull();

			_inputMap.Player.Click.started += OnClickStarted;
			_inputMap.Player.Click.canceled += OnClickCanceled;
			_inputMap.Player.Delta.performed += OnDeltaPerformed;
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
			_inputMap.Player.Click.started -= OnClickStarted;
			_inputMap.Player.Click.canceled -= OnClickCanceled;
			_inputMap.Player.Delta.performed -= OnDeltaPerformed;

			_inputMap.Disable();
			_inputMap.Dispose();
		}

		private void OnClickStarted(InputAction.CallbackContext _)
		{
			_isClicked = true;

			if (Mouse.current != null)
			{
				_cursorPosition = Mouse.current.position.ReadValue();
			}
		}

		private void OnClickCanceled(InputAction.CallbackContext _)
		{
			_isClicked = false;
			SetCursorState(true);

			Mouse.current?.WarpCursorPosition(_cursorPosition);

			Moving?.Invoke(Vector2.zero);
		}

		private void OnDeltaPerformed(InputAction.CallbackContext context)
		{
			if (_isClicked == false)
			{
				return;
			}

			if (Cursor.lockState != CursorLockMode.Locked)
			{
				SetCursorState(false);
			}

			Vector2 delta = context.ReadValue<Vector2>();
			Moving?.Invoke(delta);
		}

		private void SetCursorState(bool isEnabled)
		{
			CursorLockMode targetMode = isEnabled ? CursorLockMode.None : CursorLockMode.Locked;

			if (Cursor.visible != isEnabled)
			{
				Cursor.visible = isEnabled;
			}

			if (Cursor.lockState != targetMode)
			{
				Cursor.lockState = targetMode;
			}
		}
	}
}
