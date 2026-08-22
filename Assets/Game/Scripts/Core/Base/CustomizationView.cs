using System.Collections.Generic;
using Assets.Game.Scripts.Core.Configs;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Core.SaveLogic;
using Assets.Game.Scripts.JuicyAnimation;
using Assets.Game.Scripts.Tanks;
using Assets.Game.Scripts.Ui;
using Assets.Scripts.Tools.Base;
using UnityEngine;
using UnityEngine.UI;
using YG;

namespace Assets.Game.Scripts.Core.Base
{
	public class CustomizationView : MonoBehaviour
	{
		[SerializeField] private Transform _tankPoint;
		[SerializeField] private Transform _operatorPoint;
		[SerializeField] private CustomizationViewRotator _rotator;

		private GameData _gameData;
		private TankCustomizer _tankCustomizer;
		private OperatorCustomizer _operatorCustomizer;
		private CustomizationTabController _tabController;
		private CustomizationHighlighter _customizationHighlighter;

		private CustomizationOption[] _tankOptions;
		private CustomizationOption[] _skinOptions;
		private CustomizationOption[] _paintOptions;
		private CustomizationOption[] _decalOptions;

		private void OnDestroy()
		{
			if (_gameData == null)
			{
				return;
			}

			Unsubscribe(_tankOptions);
			Unsubscribe(_skinOptions);
			Unsubscribe(_paintOptions);
			Unsubscribe(_decalOptions);

			_gameData.JuicyAnimator.Cleanup();
			_tabController.Dispose();
		}

		public void Init(GameData gameData)
		{
			_gameData = gameData.ThrowIfNull();
			IUiConfig uiConfig = _gameData.UiConfig;

			_tabController = new(_gameData, _rotator);
			_tankCustomizer = new(_gameData, _tankPoint);
			_operatorCustomizer = new(_gameData, _operatorPoint);
			_customizationHighlighter = new(_gameData.SaveService);

			_tankCustomizer.Spawn();
			_operatorCustomizer.Spawn();

			CustomizationWindow customizationWindow = _gameData.UiElementFactory.Get<CustomizationWindow>();

			FillTankOptions(
				customizationWindow.ContentParents[CustomizationTab.Tank],
				uiConfig.Get<CustomizationOption>());

			FillPaintOptions(
				customizationWindow.ContentParents[CustomizationTab.Paint],
				uiConfig.Get<SmallCustomizationOption>());

			FillDecalOptions(
				customizationWindow.ContentParents[CustomizationTab.Decal],
				uiConfig.Get<SmallCustomizationOption>());

			FillSkinOptions(
				customizationWindow.ContentParents[CustomizationTab.Skin],
				uiConfig.Get<HeroCustomizationOption>());

			IReadOnlyDictionary<CustomizationTab, Transform> contentScrolls = customizationWindow.ContentScrolls;
			contentScrolls.ForEach(pair => pair.Value.Disable());
			contentScrolls[CustomizationTab.Tank].Enable();
		}

		public void UpdateView()
		{
			if (_gameData == null)
			{
				return;
			}

			_tankCustomizer.Spawn();
			_operatorCustomizer.Spawn();
			_customizationHighlighter.HighlightTankSelection(_tankOptions);
		}

		private void FillSkinOptions(Transform parent, CustomizationOption optionPrefab)
		{
			YGSaveService saveService = _gameData.SaveService;
			Sprite[] skinIcons = _gameData.GameConfig.SkinIcons;
			_skinOptions = new CustomizationOption[skinIcons.Length];

			for (int i = 0; i < skinIcons.Length; i++)
			{
				CustomizationOption option = optionPrefab.Instantiate(parent);
				_skinOptions[i] = option;

				option.SetIcon(skinIcons[i]);
				option.DisableSelection();

				option.LockView.SetActive(saveService.SkinLocks[i] == false);
				option.AdUnlockButton.SetActive(saveService.SkinLocks[i] == false);

				int index = i;
				option.Button.Subscribe(SetSkinIndex);
				option.AdUnlockButton.Subscribe(ShowUnlockSkinAd);

				void SetSkinIndex()
				{
					saveService.SaveSkinIndex(index);

					_customizationHighlighter.HighlightSkinSelection(_skinOptions);
					_operatorCustomizer.Spawn();
					_operatorCustomizer.PlayAnimation();
				}

				void UnlockSkin()
				{
					saveService.UnlockSkin(index);
					option.LockView.Disable();
					option.AdUnlockButton.Disable();
				}

				void ShowUnlockSkinAd()
				{
					YG2.RewardedAdvShow(nameof(UnlockSkin), UnlockSkin);
				}
			}

			_customizationHighlighter.HighlightSkinSelection(_skinOptions);
		}

		private void FillDecalOptions(Transform parent, CustomizationOption optionPrefab)
		{
			GameConfig gameConfig = _gameData.GameConfig;
			YGSaveService saveService = _gameData.SaveService;

			Sprite[] decals = gameConfig.Decals;
			_decalOptions = new CustomizationOption[decals.Length + 1];

			_decalOptions[0] = optionPrefab.Instantiate(parent);
			CustomizationOption firstOption = _decalOptions[0];

			firstOption.SetIcon(gameConfig.NoPaintIcon);
			firstOption.DisableSelection();
			firstOption.CanHighlight = false;

			for (int i = 0; i < decals.Length; i++)
			{
				CustomizationOption option = optionPrefab.Instantiate(parent);
				_decalOptions[i + 1] = option;

				option.SetIcon(decals[i]);
				option.DisableSelection();

				option.LockView.SetActive(saveService.DecalLocks[i] == false);
				option.AdUnlockButton.SetActive(saveService.DecalLocks[i] == false);
			}

			for (int i = 0; i < _decalOptions.Length; i++)
			{
				CustomizationOption option = _decalOptions[i];
				int index = i - 1;

				option.Button.Subscribe(SaveDecal);
				option.AdUnlockButton.Subscribe(ShowUnlockDecalAd);

				void SaveDecal()
				{
					saveService.SaveDecalIndex(index);
					_tankCustomizer.ApplyCustomization();

					_customizationHighlighter.HighlightDecalSelection(_decalOptions);
					_gameData.JuicyAnimator.Play(_tankCustomizer.Tank.DecalParent, JuicyType.Decal);
				}

				void UnlockDecal()
				{
					saveService.UnlockDecal(index);
					option.LockView.Disable();
					option.AdUnlockButton.Disable();
				}

				void ShowUnlockDecalAd()
				{
					YG2.RewardedAdvShow(nameof(UnlockDecal), UnlockDecal);
				}
			}

			_customizationHighlighter.HighlightDecalSelection(_decalOptions);
		}

		private void FillPaintOptions(Transform parent, CustomizationOption optionPrefab)
		{
			GameConfig gameConfig = _gameData.GameConfig;
			YGSaveService saveService = _gameData.SaveService;

			Texture[] paints = gameConfig.Paints;
			_paintOptions = new CustomizationOption[paints.Length + 1];

			_paintOptions[0] = optionPrefab.Instantiate(parent);
			CustomizationOption firstOption = _paintOptions[0];

			firstOption.SetIcon(gameConfig.NoPaintIcon);
			firstOption.DisableSelection();
			firstOption.CanHighlight = false;

			for (int i = 0; i < paints.Length; i++)
			{
				CustomizationOption option = optionPrefab.Instantiate(parent);
				_paintOptions[i + 1] = option;

				option.SetIcon(paints[i]);
				option.DisableSelection();

				option.LockView.SetActive(saveService.PaintLocks[i] == false);
				option.AdUnlockButton.SetActive(saveService.PaintLocks[i] == false);
			}

			for (int i = 0; i < _paintOptions.Length; i++)
			{
				CustomizationOption option = _paintOptions[i];

				int index = i - 1;

				option.Button.Subscribe(SavePaint);
				option.AdUnlockButton.Subscribe(ShowUnlockPaintAd);

				void SavePaint()
				{
					saveService.SavePaintIndex(index);
					_tankCustomizer.ApplyCustomization();

					_customizationHighlighter.HighlightPaintSelection(_paintOptions);
					_gameData.JuicyAnimator.Play(_tankCustomizer.Tank.transform);
				}

				void UnlockPaint()
				{
					saveService.UnlockPaint(index);
					option.LockView.Disable();
					option.AdUnlockButton.Disable();
				}

				void ShowUnlockPaintAd()
				{
					YG2.RewardedAdvShow(nameof(UnlockPaint), UnlockPaint);
				}
			}

			_customizationHighlighter.HighlightPaintSelection(_paintOptions);
		}

		private void FillTankOptions(Transform parent, CustomizationOption optionPrefab)
		{
			CustomizationOption option;
			TankConfig[] tankConfigs = _gameData.GameConfig.TankConfigs;
			int configsCount = tankConfigs.Length;

			_tankOptions = new CustomizationOption[configsCount];

			int maxTankLevel = _gameData.SaveService.MaxTankLevel;

			for (int i = 0; i < configsCount; i++)
			{
				TankConfig tankConfig = tankConfigs[i];
				option = optionPrefab.Instantiate(parent);
				_tankOptions[i] = option;

				int index = i;

				option.SetIcon(tankConfig.Icon);
				option.DisableSelection();
				option.Button.Subscribe(SetTankLevel);

				bool isLocked = i > maxTankLevel;
				option.LockView.SetActive(isLocked);

				void SetTankLevel()
				{
					int tankLevel = _gameData.TankEconomyService.GetTankLevelByIndex(index);
					_gameData.SaveService.SaveTankLevel(tankLevel);

					UpdateView();
					_gameData.JuicyAnimator.Play(_tankCustomizer.Tank.transform);
				}
			}

			_customizationHighlighter.HighlightTankSelection(_tankOptions);
		}

		private void Unsubscribe(CustomizationOption[] options)
		{
			foreach (CustomizationOption option in options)
			{
				if (option == null)
				{
					continue;
				}

				Button button = option.Button;

				if (button != null)
				{
					button.UnsubscribeAll();
				}

				Button adUnlockButton = option.AdUnlockButton;

				if (adUnlockButton != null)
				{
					adUnlockButton.UnsubscribeAll();
				}
			}
		}
	}
}
