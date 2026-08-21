using Assets.Game.Scripts.Core.Configs;
using Assets.Game.Scripts.Core.SaveLogic;

namespace Assets.Game.Scripts.Core.Base
{
	public interface ICustomizationServiceData
	{
		IReadOnlySaveService SaveService { get; }

		GameConfig GameConfig { get; }
	}
}
