using UnityEngine;

public class Trap : MonoBehaviour
{
    private PlayerHealth _playerHealth;
    private void Start()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("hitSomething");
        if (other.CompareTag("Player"))
        {
            _playerHealth = other.GetComponent<PlayerHealth>();
            Debug.Log("boom");
            _playerHealth.TakeDamage(25);
            Destroy(gameObject);
        }
    }
}
