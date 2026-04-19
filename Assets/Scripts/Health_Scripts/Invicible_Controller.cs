using System.Collections;
using UnityEngine;

public class Invicible_Controller : MonoBehaviour
{
    private Health_Controller healthController;

    private void Awake()
    {
        healthController = GetComponent<Health_Controller>();
    }

    public void StartInvincibility(float invincibilityDuration)
    {
        StartCoroutine(InvincibilityCoroutine(invincibilityDuration));
    }

    private IEnumerator InvincibilityCoroutine(float invincibilityDuration)
    {
        healthController.IsInvincible = true;
        yield return new WaitForSeconds(invincibilityDuration);
        healthController.IsInvincible = false;
    }
}
