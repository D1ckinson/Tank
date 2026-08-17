using UnityEngine.SceneManagement;

namespace Assets.Game.Scripts.Generated
{
	public static class SceneNameExtension
	{
		public static void Load(this SceneName sceneName)
		{
			SceneManager.LoadScene(sceneName.ToString());
		}
	}
}
