using Assets.Game.Scripts.Core.Interfaces;
using Assets.Scripts.Tools.Base;
using UnityEngine.Audio;

namespace Assets.Game.Scripts.Core.Base
{
	public class AudioService : IAudioService
	{
		const float MaxAudio = 20f;
		const float MinAudio = -80f;

		private readonly AudioMixer _audioMixer;

		public AudioService(AudioMixer audioMixer)
		{
			_audioMixer = audioMixer.ThrowIfNull();
		}

		public void ToggleAudio(bool isOn)
		{
			float value = isOn ? MaxAudio : MinAudio;
			_audioMixer.SetFloat(GameDataHolder.GameData.VolumeId, value);
		}
	}
}
