using System.Collections.Generic;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Core.SaveLogic;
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

		private Tank _tank;
		private Transform _operator;
		private GameDataHolder.GameData _gameData;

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

			CustomizationWindow customizationWindow = _gameData.UiService.GetWindow<CustomizationWindow>();

			if (customizationWindow != null)
			{
				customizationWindow.TabsController.TabClicked -= OnTabClick;
			}

			Unsubscribe(_tankOptions);
			Unsubscribe(_skinOptions);
			Unsubscribe(_paintOptions);
			Unsubscribe(_decalOptions);
		}

		public void Init(GameDataHolder.GameData gameData)
		{
			_gameData = gameData.ThrowIfNull();
			IUiConfig uiConfig = _gameData.UiConfig;

			CustomizationWindow customizationWindow = _gameData.UiService.GetWindow<CustomizationWindow>();
			customizationWindow.TabsController.TabClicked += OnTabClick;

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

			if (_tank != null)
			{
				_tank.DestroyGameObject();
			}

			SpawnTank();
			SpawnOperator();
			ApplyTankCustomization(_tank);
			HighlightTankSelection();
		}

		public void ApplyTankCustomization(Tank tank)
		{
			tank.ThrowIfNull();

			SetDecal(tank);
			ApplyPaint(tank);
		}

		private void FillSkinOptions(Transform parent, CustomizationOption optionPrefab)
		{
			ISaveService saveService = _gameData.SaveService;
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

					SpawnOperator();
					HighlightSkinSelection();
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

			HighlightSkinSelection();
		}

		private void FillDecalOptions(Transform parent, CustomizationOption optionPrefab)
		{
			IGameConfig gameConfig = _gameData.GameConfig;
			ISaveService saveService = _gameData.SaveService;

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

					SetDecal(_tank);
					HighlightDecalSelection();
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

			HighlightDecalSelection();
		}

		private void FillPaintOptions(Transform parent, CustomizationOption optionPrefab)
		{
			IGameConfig gameConfig = _gameData.GameConfig;
			ISaveService saveService = _gameData.SaveService;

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

					ApplyPaint(_tank);
					HighlightPaintSelection();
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

			HighlightPaintSelection();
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
					int tankLevel = _gameData.GetTankLevelByIndex(index);

					_gameData.SaveService.SaveTankLevel(tankLevel);

					UpdateView();
				}
			}

			HighlightTankSelection();
		}

		private void SetDecal(Tank tank)
		{
			int decalIndex = _gameData.SaveService.DecalIndex;

			if (decalIndex >= 0)
			{
				Sprite decal = _gameData.GameConfig.Decals[decalIndex];
				tank.SetDecal(decal);
			}
			else
			{
				tank.SetDecal();
			}
		}

		private void ApplyPaint(Tank tank)
		{
			int paintIndex = _gameData.SaveService.PaintIndex;
			Texture paint = paintIndex >= 0 ? _gameData.GameConfig.Paints[paintIndex] : null;

			tank.MaterialApplier.ApplyPaint(paint);
		}

		private void SpawnOperator()
		{
			if (_operator != null)
			{
				_operator.DestroyGameObject();
			}

			int skinIndex = _gameData.SaveService.SkinIndex;
			_operator = _gameData.GameConfig.Skins[skinIndex].Instantiate(_operatorPoint);
		}

		private void SpawnTank()
		{
			if (_tank != null)
			{
				_tank.DestroyGameObject();
			}

			ISaveService saveService = _gameData.SaveService;

			int tankLevel = saveService.TankLevel;
			TankConfig tankConfig = _gameData.GameConfig.TankConfigs.GetCyclic(tankLevel);
			_tank = tankConfig.Tank.Instantiate(_tankPoint);

			CustomizationWindow customizationWindow = _gameData.UiService.GetWindow<CustomizationWindow>();
			customizationWindow.TankLevelText.SetText(tankLevel);
			customizationWindow.TankNameText.SetText(tankConfig.Name);
		}

		private void HighlightTankSelection()
		{
			for (int i = 0; i < _tankOptions.Length; i++)
			{
				CustomizationOption option = _tankOptions[i];
				option.DisableSelection();

				bool isLocked = i > _gameData.SaveService.MaxTankLevel;
				option.LockView.SetActive(isLocked);
			}

			_tankOptions.GetCyclic(_gameData.SaveService.TankLevel).EnableSelection();
		}

		private void HighlightSkinSelection()
		{
			_skinOptions.ForEach(option => option.DisableSelection());
			_skinOptions[_gameData.SaveService.SkinIndex].EnableSelection();
		}

		private void HighlightPaintSelection()
		{
			_paintOptions.ForEach(option => option.DisableSelection());
			_paintOptions[_gameData.SaveService.PaintIndex + 1].EnableSelection();
		}

		private void HighlightDecalSelection()
		{
			_decalOptions.ForEach(option => option.DisableSelection());
			_decalOptions[_gameData.SaveService.DecalIndex + 1].EnableSelection();
		}

		private void OnTabClick(CustomizationTab tab)
		{
			CustomizationWindow window = _gameData.UiService.GetWindow<CustomizationWindow>();

			foreach (KeyValuePair<CustomizationTab, Transform> pair in window.ContentScrolls)
			{
				bool isOn = pair.Key == tab;
				pair.Value.SetActive(isOn);
			}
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

				if (button != null)
				{
					adUnlockButton.UnsubscribeAll();
				}
			}
		}
	}
}
