using System;
using UnityEngine;
using UnityEngine.XR;

public class SquareVisuals : MonoBehaviour
{
        private SpriteRenderer _spriteRenderer;

        private void Start()
        {      
                _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        void OnEnable()
        {
                SquareHealth.OnHealthChange += HandleHealthChanged;
                SquareHealth.DelegatesDied += HandleDied;
        }

        private void OnDisable()
        {
                SquareHealth.OnHealthChange -= HandleHealthChanged;
                SquareHealth.DelegatesDied -= HandleDied;
        }
        

        private void HandleDied()
        {
                _spriteRenderer.color = Color.gray;
        }

        private void HandleHealthChanged(int amount)
        {
                _spriteRenderer.color = Color.red;
                Invoke(nameof(ResetColor),0.15f);
                
        }

        private void ResetColor()
        {
                _spriteRenderer.color = Color.white;
        }
}
