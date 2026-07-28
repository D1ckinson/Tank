using System.Collections.Generic;
using Assets.Game.Scripts.Core.Interfaces;
using Assets.Game.Scripts.Core.SaveLogic;
using Assets.Game.Scripts.Tanks;
using Assets.Game.Scripts.Ui;
using Assets.Scripts.Tools.Base;
using UnityEngine;

namespace Assets.Game.Scripts.Core.Base
{
	public class CustomizationView : MonoBehaviour
	{
		private const string TextureName = "_MainTex";

		[SerializeField] private Transform _tankPoint;

		private Tank _tank;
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
		}

		public void Init(GameDataHolder.GameData gameData)
		{
			_gameData = gameData.ThrowIfNull();
			IUiConfig uiConfig = _gameData.UiConfig;
			IGameConfig gameConfig = _gameData.GameConfig;

			CustomizationWindow customizationWindow = _gameData.UiService.GetWindow<CustomizationWindow>();
			customizationWindow.TabsController.TabClicked += OnTabClick;

			CustomizationOption optionPrefab = uiConfig.Get<CustomizationOption>();
			CustomizationOption option = null;

			Transform parent = customizationWindow.ContentParents[CustomizationTab.Tank];

			TankConfig[] tankConfigs = gameConfig.TankConfigs;
			int configsCount = tankConfigs.Length;

			_tankOptions = new CustomizationOption[configsCount];

			ISaveService saveService = _gameData.SaveService;
			int tankLevel = saveService.TankLevel;

			for (int i = 0; i < configsCount; i++)
			{
				TankConfig tankConfig = tankConfigs[i];
				option = optionPrefab.Instantiate(parent);
				_tankOptions[i] = option;

				option.SetIcon(tankConfig.Icon);
				option.DisableSelection();
				option.Button.Subscribe();///////////////////////////////

				bool isLocked = i > tankLevel;
				option.LockView.SetActive(isLocked);
			}

			_tankOptions.GetCyclic(tankLevel).EnableSelection();
			////Спавн танка

			Texture[] paints = gameConfig.Paints;
			_paintOptions = new CustomizationOption[paints.Length + 1];

			parent = customizationWindow.ContentParents[CustomizationTab.Paint];

			optionPrefab = uiConfig.Get<SmallCustomizationOption>();
			_paintOptions[0] = optionPrefab.Instantiate(parent);
			option = _paintOptions[0];

			option.SetIcon(gameConfig.NoPaintIcon);
			option.DisableSelection();
			option.CanHighlight = false;

			for (int i = 0; i < paints.Length; i++)
			{
				option = optionPrefab.Instantiate(parent);
				_paintOptions[i + 1] = option;

				option.SetIcon(paints[i]);
				option.DisableSelection();

				option.LockView.SetActive(saveService.PaintLocks[i] == false);
				option.AdUnlockButton.SetActive(saveService.PaintLocks[i] == false);

				option.Button.Subscribe();///////////////////////////////
				option.AdUnlockButton.Subscribe();///////////////////////////////
			}

			int paintIndex = saveService.PaintIndex;

			if (paintIndex >= 0)
			{
				Texture paint = paints.GetCyclic(paintIndex);
				gameConfig.TankMaterials.ForEach(material => material.SetTexture(TextureName, paint));
				_paintOptions[paintIndex + 1].EnableSelection();
			}

			Sprite[] decals = gameConfig.Decals;
			_decalOptions = new CustomizationOption[decals.Length + 1];

			parent = customizationWindow.ContentParents[CustomizationTab.Decal];

			_decalOptions[0] = optionPrefab.Instantiate(parent);
			option = _decalOptions[0];

			option.SetIcon(gameConfig.NoPaintIcon);
			option.DisableSelection();
			option.CanHighlight = false;

			for (int i = 0; i < decals.Length; i++)
			{
				option = optionPrefab.Instantiate(parent);
				_decalOptions[i + 1] = option;

				option.SetIcon(decals[i]);
				option.DisableSelection();

				option.LockView.SetActive(saveService.DecalLocks[i] == false);
				option.AdUnlockButton.SetActive(saveService.DecalLocks[i] == false);

				option.Button.Subscribe();///////////////////////////////
				option.AdUnlockButton.Subscribe();///////////////////////////////
			}

			int decalIndex = saveService.PaintIndex;

			if (decalIndex >= 0)
			{
				Sprite decal = decals.GetCyclic(decalIndex);
				//gameConfig.TankMaterials.ForEach(material => material.SetTexture(TextureName, decal));
				_paintOptions[paintIndex + 1].EnableSelection();
			}

			Sprite[] skinIcons = gameConfig.SkinIcons;
			_skinOptions = new CustomizationOption[skinIcons.Length];

			parent = customizationWindow.ContentParents[CustomizationTab.Skin];
			optionPrefab = uiConfig.Get<HeroCustomizationOption>();

			for (int i = 0; i < skinIcons.Length; i++)
			{
				option = optionPrefab.Instantiate(parent);
				_skinOptions[i] = option;

				option.SetIcon(skinIcons[i]);
				option.DisableSelection();

				option.LockView.SetActive(saveService.SkinLocks[i] == false);
				option.AdUnlockButton.SetActive(saveService.SkinLocks[i] == false);

				option.Button.Subscribe();///////////////////////////////
				option.AdUnlockButton.Subscribe();///////////////////////////////
			}

			int skinIndex = saveService.SkinIndex;
			_skinOptions[skinIndex].EnableSelection();
			//спавн оператора

			IReadOnlyDictionary<CustomizationTab, Transform> contentScrolls = customizationWindow.ContentScrolls;
			contentScrolls.ForEach(pair => pair.Value.Disable());
			contentScrolls[CustomizationTab.Tank].Enable();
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
	}
}
