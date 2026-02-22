using UnityEngine;
using System;

public class SecurityCheck : MonoBehaviour
{
    [Header("Settings")]
    public string expiryDateString = "2026-02-15";

    [Header("Content References")]
    public GameObject contentActive;
    public GameObject contentExpired;

    void Awake()
    {
        CheckExpiry();
    }

    void CheckExpiry()
    {
        DateTime expiryDate = DateTime.Parse(expiryDateString);
        DateTime currentTime = DateTime.UtcNow;

        // 1. Basic Expiry Check (This works in Editor too so you can test)
        if (currentTime > expiryDate)
        {
            ShowExpired();
            return;
        }

        // 2. Anti-Tamper Check (ONLY runs on the actual Device/Build)
#if !UNITY_EDITOR
        string lastTimeStr = PlayerPrefs.GetString("Security_Token_ID", ""); 
        if (!string.IsNullOrEmpty(lastTimeStr))
        {
            if (DateTime.TryParse(lastTimeStr, out DateTime lastTime))
            {
                if (currentTime < lastTime)
                {
                    // User moved the clock back!
                    ShowExpired();
                    return;
                }
            }
        }
        // Update the 'last seen' time
        PlayerPrefs.SetString("Security_Token_ID", currentTime.ToString());
        PlayerPrefs.Save();
#endif

        ShowActive();
    }

    void ShowActive()
    {
        if (contentActive) contentActive.SetActive(true);
        if (contentExpired) contentExpired.SetActive(false);
    }

    void ShowExpired()
    {
        if (contentActive) contentActive.SetActive(false);
        if (contentExpired) contentExpired.SetActive(true);
    }
}