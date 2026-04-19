using UnityEngine;

public class HealthBarUI_Script : MonoBehaviour
{
    [SerializeField] private UnityEngine.UI.Image healthBarForegroundImage;
    
    public void UpdateHealthBar(Health_Controller health_Controller)
    {
        healthBarForegroundImage.fillAmount = health_Controller.RemainHealthPercentage;
    }
}
