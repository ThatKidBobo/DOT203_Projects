using System;
using UnityEngine;
using UnityEngine.Android;

public class GameFeedBackUI : MonoBehaviour
{
    void OnEnable()
    {
        SquareHealth.OnHealthChange += UpdateHealthDisplay;
        SquareHealth.DelegatesDied += TriggerGameOverScreen;
    }

    private void OnDisable()
    {
        SquareHealth.OnHealthChange -= UpdateHealthDisplay;
        SquareHealth.DelegatesDied -= TriggerGameOverScreen;
    }

    private void TriggerGameOverScreen()
    {
        Debug.Log("GameOver");
    }

    private void UpdateHealthDisplay(int amount)
    {
        Debug.Log("Mecut Can: " + amount);
    }
}
