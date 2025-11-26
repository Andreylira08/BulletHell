using UnityEngine;
using TMPro;

public class BulletCounterUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _activeBulletsText;

    private void OnEnable()
    {
        BulletCounter.OnActiveBulletsChanged += UpdateActiveBullets;
    }

    private void OnDisable()
    {
        BulletCounter.OnActiveBulletsChanged -= UpdateActiveBullets;
    }

    private void Start()
    {
        UpdateActiveBullets(0);
    }

    private void UpdateActiveBullets(int count)
    {
        if (_activeBulletsText != null)
            _activeBulletsText.text = $"Balas activas: {count}";
    }

    public void ResetCounter()
    {
        if (BulletCounter.Instance != null)
            BulletCounter.Instance.ResetCounter();
    }
}