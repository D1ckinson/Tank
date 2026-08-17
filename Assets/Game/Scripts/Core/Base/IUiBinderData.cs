using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Core.SaveLogic;
using Assets.Game.Scripts.Inputs;
using Assets.Game.Scripts.Ui;

namespace Assets.Game.Scripts.Core.Bootstraps
{
	public interface IUiBinderData
	{
		IUiService UiService { get; }

		ISaveService SaveService { get; }

		IInputReader InputReader { get; }

		IAudioService AudioService { get; }
	}
}
