using UnityEngine;

public class Finishline : MonoBehaviour
{
    [SerializeField] private GameObject _WinUI;
    private void OnTriggerEnter(Collider other)
    {
        if(other == other.CompareTag("Player"))
        {
            Time.timeScale = 0f;
            _WinUI.SetActive(true); 
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
