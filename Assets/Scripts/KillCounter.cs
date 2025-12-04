using UnityEngine;
using UnityEngine.UI;

public class KillCounter : MonoBehaviour
{
    public static KillCounter Instance { get; private set; }

    public Text killText;   // 킬 수를 표시할 UI Text

    int killCount = 0;

    private void Awake()
    {
        // 싱글톤 패턴 (어디서든 KillCounter.Instance로 접근 가능)
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        killCount = 0;
        UpdateUI();
    }

    public void AddKill()
    {
        killCount++;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (killText != null)
        {
            killText.text = $"Kill  {killCount}";
        }
    }
}
