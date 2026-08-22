using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Core.SaveLogic;
using Assets.Game.Scripts.Inputs;
using Assets.Game.Scripts.Ui;

namespace Assets.Game.Scripts.Core.Bootstraps
{
	public interface IUiBinderData
	{
		UiElementFactory UiElementFactory { get; }

		BattleUiController BattleUiController { get; }

		YGSaveService SaveService { get; }

		IInputReader InputReader { get; }

		IAudioService AudioService { get; }
	}
}
