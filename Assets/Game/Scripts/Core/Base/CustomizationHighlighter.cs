using Assets.Game.Scripts.Core.SaveLogic;
using Assets.Game.Scripts.Ui;
using Assets.Scripts.Tools.Base;

namespace Assets.Game.Scripts.Core.Base
{
	public class CustomizationHighlighter
	{
		private readonly IReadOnlySaveService _saveService;

		public CustomizationHighlighter(IReadOnlySaveService saveService)
		{
			_saveService = saveService.ThrowIfNull();
		}

		public void HighlightTankSelection(CustomizationOption[] options)
		{
			options.ThrowIfNullOrEmpty();

			for (int i = 0; i < options.Length; i++)
			{
				CustomizationOption option = options[i];
				option.DisableSelection();

				bool isLocked = i > _saveService.MaxTankLevel;
				option.LockView.SetActive(isLocked);
			}

			options.GetCyclic(_saveService.TankLevel).EnableSelection();
		}

		public void HighlightSkinSelection(CustomizationOption[] options)
		{
			options.ThrowIfNullOrEmpty();

			options.ForEach(option => option.DisableSelection());
			options[_saveService.SkinIndex].EnableSelection();
		}

		public void HighlightPaintSelection(CustomizationOption[] options)
		{
			options.ThrowIfNullOrEmpty();

			options.ForEach(option => option.DisableSelection());
			options[_saveService.PaintIndex + 1].EnableSelection();
		}

		public void HighlightDecalSelection(CustomizationOption[] options)
		{
			options.ThrowIfNullOrEmpty();

			options.ForEach(option => option.DisableSelection());
			options[_saveService.DecalIndex + 1].EnableSelection();
		}
	}
}