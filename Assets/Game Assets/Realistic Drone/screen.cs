using UnityEngine;

public class screen : MonoBehaviour
{
    public float tic = 0.25f;
    public int supersize = 1;

    float timer = 0.25f;
    int i = 0;

    private void Start()
    {
        timer = tic;
    }

    private void Update()
    {
        if (timer <= 0)
        {
            ScreenCapture.CaptureScreenshot("C:\\Users\\Alvin\\Desktop\\droneslife\\A_Screenshot" + i++ + ".png", supersize);
            timer += tic;
        }
        else
        {
            timer -= Time.deltaTime;
        }
    }
}
