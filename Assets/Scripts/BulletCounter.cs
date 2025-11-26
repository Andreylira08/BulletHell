using UnityEngine;
using System;

public class BulletCounter : MonoBehaviour
{
    private static BulletCounter _instance;
    
    public static BulletCounter Instance
    {
        get
        {
            if (_instance == null)
                Debug.LogError("BulletCounter Instance missing.");
            return _instance;
        }
    }

    private int _activeBullets = 0;
    
    public static event Action<int> OnActiveBulletsChanged;
    public int ActiveBullets => _activeBullets;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        else
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public void IncrementBulletCount()
    {
        _activeBullets++;
        OnActiveBulletsChanged?.Invoke(_activeBullets);
    }

    public void DecrementBulletCount()
    {
        _activeBullets--;
        if (_activeBullets < 0)
            _activeBullets = 0;
        OnActiveBulletsChanged?.Invoke(_activeBullets);
    }

    public void ResetCounter()
    {
        _activeBullets = 0;
        OnActiveBulletsChanged?.Invoke(_activeBullets);
    }
}