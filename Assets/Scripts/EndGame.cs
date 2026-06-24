using TMPro;
using UnityEngine;

public class EndGame : MonoBehaviour
{
    [SerializeField] TMP_Text finalTimeText;
    [SerializeField] CanvasGroup canvasGroup;

    public void ShowEndGame(float finalTime)
    {
        int minutes = Mathf.FloorToInt(finalTime / 60);
        int seconds = Mathf.FloorToInt(finalTime % 60);

        finalTimeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

        canvasGroup.alpha = 1;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }
}
 