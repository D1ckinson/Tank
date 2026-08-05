using System.Collections.Generic;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Core.SaveLogic;
using Assets.Game.Scripts.Tanks;
using Assets.Game.Scripts.Ui;
using Assets.Scripts.Tools.Base;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Core.Base
{
	public class CustomizationView : MonoBehaviour
	{
		[SerializeField] private Transform _tankPoint;
		[SerializeField] private Transform _operatorPoint;
		[SerializeField] private CustomizationViewRotator _rotator;

		[Header("Tween Settings")]
		[SerializeField] private float _stepDuration = 0.1f;
		[SerializeField] private Vector3 _squashScale = new(1.15f, 0.85f, 1.15f);
		[SerializeField] private Vector3 _stretchScale = new(0.95f, 1.15f, 0.95f);
		[SerializeField] private Vector3 _decalSquashScale = new(1f, 0.85f, 0.85f);
		[SerializeField] private Vector3 _decalStretchScale = new(1f, 1.15f, 1.15f);

		private Tank _tank;
		private Transform _operator;
		private GameDataHolder.GameData _gameData;

		private CustomizationOption[] _tankOptions;
		private CustomizationOption[] _skinOptions;
		private CustomizationOption[] _paintOptions;
		private CustomizationOption[] _decalOptions;

		private Tween _viewTween;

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

			_viewTween?.Kill();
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
			_gameData.CustomizationService.Customize(_tank);
			HighlightTankSelection();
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
					PlayJuicyJuice(_operator, _squashScale, _stretchScale);
				}

				void UnlockSkin()
				{
					saveService.UnlockSkin(index);
					option.LockView.Disable();
					option.AdUnlockButton.Disable();
				}

				void ShowUnlockSkinAd()
				{
					//YG2.RewardedAdvShow(nameof(UnlockSkin), UnlockSkin);
					UnlockSkin();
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
					_gameData.CustomizationService.Customize(_tank);

					HighlightDecalSelection();
					PlayJuicyJuice(_tank.DecalParent, _decalSquashScale, _decalStretchScale);
				}

				void UnlockDecal()
				{
					saveService.UnlockDecal(index);
					option.LockView.Disable();
					option.AdUnlockButton.Disable();
				}

				void ShowUnlockDecalAd()
				{
					//YG2.RewardedAdvShow(nameof(UnlockDecal), UnlockDecal);
					UnlockDecal();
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
					_gameData.CustomizationService.Customize(_tank);

					HighlightPaintSelection();
					PlayJuicyJuice(_tank.transform, _squashScale, _stretchScale);
				}

				void UnlockPaint()
				{
					saveService.UnlockPaint(index);
					option.LockView.Disable();
					option.AdUnlockButton.Disable();
				}

				void ShowUnlockPaintAd()
				{
					//YG2.RewardedAdvShow(nameof(UnlockPaint), UnlockPaint);
					UnlockPaint();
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
					PlayJuicyJuice(_tank.transform, _squashScale, _stretchScale);
				}
			}

			HighlightTankSelection();
		}

		private void SpawnOperator()
		{
			if (_operator != null)
			{
				_operator.DestroyGameObject();
			}

			int skinIndex = _gameData.SaveService.SkinIndex;
			_operator = _gameData.GameConfig
				.Operators[skinIndex]
				.Instantiate(_operatorPoint)
				.transform;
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

			_rotator.Rotate(tab);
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

		private void PlayJuicyJuice(Transform target, Vector3 squash, Vector3 stretch)
		{
			target.localScale = Vector3.one;

			_viewTween?.Kill();
			_viewTween = DOTween.Sequence()
				.Append(target.DOScale(squash, _stepDuration).SetEase(Ease.OutQuad))
				.Append(target.DOScale(stretch, _stepDuration).SetEase(Ease.InOutQuad))
				.Append(target.DOScale(Vector3.one, _stepDuration).SetEase(Ease.InQuad));
		}
	}
}
