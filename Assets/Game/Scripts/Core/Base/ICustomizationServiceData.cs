using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Core.SaveLogic;

namespace Assets.Game.Scripts.Core.Base
{
	public interface ICustomizationServiceData
	{
		IReadOnlySaveService SaveService { get; }

		IGameConfig GameConfig { get; }
	}
}
