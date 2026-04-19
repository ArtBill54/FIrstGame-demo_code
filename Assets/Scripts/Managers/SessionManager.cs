using NUnit.Framework;
using UnityEngine;

public class SessionManager : MonoBehaviour
{
   public static SessionManager Instance;

   public bool isPlayerAlive = true;

    public void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this);
        }
    }

    public void OnPlayerDie()
    {
        isPlayerAlive = false;
    }
}
