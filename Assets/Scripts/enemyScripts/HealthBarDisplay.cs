using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class HealthBarDispllay : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private SpriteRenderer healthFullBar;
    [SerializeField] private SpriteRenderer healthHalfBar;
    [SerializeField] private SpriteRenderer healthEmptyBar;

    [SerializeField] private float halfHealthThreashold = 0.5f;

    public void Start()
    {
        healthFullBar.enabled = false;
        healthHalfBar.enabled = false;
        healthEmptyBar.enabled = false; 
        UpdateHealthBar(1, 1);
    }
    public void UpdateHealthBar(float current, float max)
    {
        float percent = current / max;
        healthFullBar.enabled = false;
        healthHalfBar.enabled = false;
        healthEmptyBar.enabled = false;

        // Show one based on health percentage
        if (percent > halfHealthThreashold)
        {
            healthFullBar.enabled = true;
        }
        else if (percent <= halfHealthThreashold && percent > 0)
        {
            healthHalfBar.enabled = true;
        }
        else
        {
            healthEmptyBar.enabled = true;
        }
    }
}
