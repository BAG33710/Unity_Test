using UnityEngine;
using TMPro;
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int _health;
    [SerializeField] private int _currentHealth;
    public TMP_Text healthBarText;
    public GameObject playerDeathUI;

    private void Start()
    {
        _health = _currentHealth;   
    }
    private void Update()
    {
        Debug.Log(Time.timeScale);
        healthBarText.text = _currentHealth.ToString();
        OnDeath();
    }
    public void TakeDamage(int Damage)
    {
        Debug.Log("Игроку нанесли - "+ Damage + " Урона");
        _currentHealth -= Damage;  
    }
    public void TakeDamage(int Damage, int Armor)
    {
        Debug.Log("Игроку нанесли - "+ Damage + " Урона");
        _currentHealth -= Damage - Armor;
    }

    private void OnDeath()
    {
        if (_currentHealth <= 0)
        { 
            Time.timeScale = 0;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            playerDeathUI.SetActive(true);
        }
    }
}
