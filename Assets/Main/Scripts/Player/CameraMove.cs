using UnityEngine;

public class CameraMove : MonoBehaviour
{
    [SerializeField] private Transform _targetPoint;
    [SerializeField] private Transform _player;
    [SerializeField] private Transform _playerModel;
    public Rigidbody rb;
    public CharacterController controller;
    [SerializeField] private float _rotationSpeed;

    private void Update()
    {
        CameraMovement();
    }

    private void CameraMovement()
    {
        Vector3 viewDirection = _player.position - new Vector3(transform.position.x, _player.position.y, transform.position.z);
        _targetPoint.forward = viewDirection.normalized;

        // поворачиваем модельку игрока
        float horizontalInput = Input.GetAxis("Horizontal");
        float VerticalInput = Input.GetAxis("Vertical");
        Vector3 inputDirection = _targetPoint.forward * VerticalInput + _targetPoint.right * horizontalInput;
        if (inputDirection != Vector3.zero)
        {
            _playerModel.forward = Vector3.Slerp(_playerModel.forward, inputDirection.normalized, _rotationSpeed * Time.deltaTime);
        }
    }
}
