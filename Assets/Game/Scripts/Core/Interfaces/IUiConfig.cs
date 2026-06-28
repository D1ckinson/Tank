using Assets.Game.Scripts.Ui;

namespace Assets.Game.Scripts.Core.Interfaces
{
	public interface IUiConfig
	{
		public T Get<T>()
			where T : UiElement;
	}
}
