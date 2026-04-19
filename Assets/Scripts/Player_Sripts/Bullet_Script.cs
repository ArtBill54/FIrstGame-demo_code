using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Bullet_Script : MonoBehaviour
{
    private Vector3 mousePos;
    private Camera mainCam;
    private Rigidbody2D rb;
    public float force;
    public float damage = 10f;
    
    void Start()
    {
        mainCam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
        rb = GetComponent<Rigidbody2D>();

        Vector2 mouseScreen = Mouse.current.position.ReadValue();
        mousePos = mainCam.ScreenToWorldPoint(new Vector3(mouseScreen.x, mouseScreen.y, 0));

        Vector3 direction = mousePos - transform.position;
        Vector3 rotation = transform.position - mousePos;

        rb.linearVelocity = new Vector2(direction.x, direction.y).normalized * force;
        float rot = Mathf.Atan2(rotation.y, rotation.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0, 0, rot + 90);
    }

   private void OnTriggerEnter2D(Collider2D other)
{
    Debug.Log("Bullet hit: " + other.gameObject.name);

    Enemy_Health_Controller enemyHealth = other.GetComponent<Enemy_Health_Controller>();

    if (enemyHealth != null)
    {
        Debug.Log("Dealing damage to: " + other.gameObject.name);
        enemyHealth.TakeDamage(damage);
    }
    else
    {
        Debug.Log("No Enemy_Health_Controller found on: " + other.gameObject.name);
    }

    Destroy(gameObject);
}

}
