using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [field: SerializeField]
    public float ElapsedTime { get; private set; }

    [SerializeField] TMP_Text text;
    private bool isRunning = true;

    public void StopTimer()
    {
        text.enabled = false;
        isRunning = false;
    }
    public void StartTimer()
    {
        ElapsedTime = 0f;
        text.enabled = true;
        isRunning = true;
    }
    

    void Update()
    {
        if (!isRunning) return;

        ElapsedTime += Time.deltaTime;

        int minutes = Mathf.FloorToInt(ElapsedTime / 60);
        int seconds = Mathf.FloorToInt(ElapsedTime % 60);

        text.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
