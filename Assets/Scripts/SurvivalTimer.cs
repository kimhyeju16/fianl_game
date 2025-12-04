using UnityEngine;
using UnityEngine.UI;

public class SurvivalTimer : MonoBehaviour
{
    public Text timeText;       // 현재 생존 시간 표시
    public Text bestTimeText;   // 최고 기록 표시

    float currentTime = 0f;
    float bestTime = 0f;

    const string BestTimeKey = "BestSurvivalTime";

    void Start()
    {
        // 저장된 최고 기록 불러오기 (없으면 0)
        bestTime = PlayerPrefs.GetFloat(BestTimeKey, 0f);
        UpdateBestTimeUI();
    }

    void Update()
    {
        // 매 프레임 시간 누적
        currentTime += Time.deltaTime;
        UpdateTimeUI();

        // 이번 기록이 최고 기록보다 크면 갱신 + 저장
        if (currentTime > bestTime)
        {
            bestTime = currentTime;
            PlayerPrefs.SetFloat(BestTimeKey, bestTime);
            UpdateBestTimeUI();
        }
    }

    void UpdateTimeUI()
    {
        // mm:ss 형식 (예: 01:23)
        int seconds = Mathf.FloorToInt(currentTime);
        int min = seconds / 60;
        int sec = seconds % 60;
        timeText.text = $"Time  {min:00}:{sec:00}";
    }

    void UpdateBestTimeUI()
    {
        int seconds = Mathf.FloorToInt(bestTime);
        int min = seconds / 60;
        int sec = seconds % 60;
        bestTimeText.text = $"Best  {min:00}:{sec:00}";
    }
}
