using UnityEngine;

public class Player_Damaged_Invincibility : MonoBehaviour
{
    [SerializeField] private float invincibilityDuration;
    private Invicible_Controller invincibilityController;

    private void Awake()
    {
        invincibilityController = GetComponent<Invicible_Controller>();
    }

    public void StartInvincibility()
    {
        invincibilityController.StartInvincibility(invincibilityDuration);
    }
}
