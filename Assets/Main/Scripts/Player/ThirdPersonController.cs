using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM 
using UnityEngine.InputSystem;
#endif
public class ThirdPersonController : MonoBehaviour
{
    [Header("Third person movement objects")]
    CharacterController controller;
    [Range(1, 20)][SerializeField] private float _SpeedWalk = 3.0f;
    [SerializeField] private float _SpeedCurrent;
    [Range(1, 30)][SerializeField] private float _SpeedRun = 7.0f;
    [Range(0, 20)][SerializeField] private float _JumpPower = 10f;
    [SerializeField] private float _gravity = -13f;
    [SerializeField] private float _velocity;
    [Range(1f, 3f)] public float SmoothSpeed = 0.3f;
    private float _MousePOS_y = 0;
    [SerializeField] private float _MouseSensivity = 3.0f;
    public bool _IsPlayerCanMove = true;
    public bool _IsCameraCanMove = true;
    public Transform TargetOrientation;
    [SerializeField] private Animator _animator;
    [Range(0f, 100f)][SerializeField] private float _animationSmoothSpeed;
    [Range(0f, 100f)][SerializeField] private float _animationRunSmoothSpeed;
    private bool _jumpTriggered = false;

    private float CurrentHInput = 0f;
    private float CurrentVInput = 0f;
    private bool _wasGrounded = true;

    private void Start()
    {
        mouseblock();
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        if (_IsPlayerCanMove)
        {
            Move();
            AnimatorController();
        }
    }

    public void CameraBlock() { _IsCameraCanMove = false; }
    public void CameraUnblock() { _IsCameraCanMove = true; }
    public void PlayerMovementBlock() { _IsPlayerCanMove = false; }
    public void PlayerMovementUnblock() { _IsPlayerCanMove = true; }
    public void mouseblock()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    public void mouseUnlock()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Move()
    {
        Vector2 MoveDirection = new Vector2(Input.GetAxis("Vertical"), Input.GetAxis("Horizontal"));

        // Гравитация 
        if (controller.isGrounded)
        {
            _velocity = 0.0f;

            // Прыжок
            if (Input.GetKeyDown(KeyCode.Space) && controller.isGrounded == true)
            {
                _velocity = _JumpPower;
                _jumpTriggered = true; // Устанавливаем флаг
            }
        }
        _velocity += _gravity * Time.deltaTime;

        // приседание
        if (Input.GetKey(KeyCode.LeftControl))
        {
            controller.height = 0.3f;
            _SpeedCurrent = 2.0f;
        }
        else controller.height = 1.8f;

        // Бег
        if (Input.GetKey(KeyCode.LeftShift) && Input.GetKey(KeyCode.LeftControl) == false)
            _SpeedCurrent = Mathf.Lerp(_SpeedCurrent, _SpeedRun, Time.deltaTime * SmoothSpeed);
        else
            _SpeedCurrent = Mathf.Lerp(_SpeedCurrent, _SpeedWalk, Time.deltaTime * SmoothSpeed);

        Vector3 POS = (TargetOrientation.forward * MoveDirection.x + TargetOrientation.right * MoveDirection.y) * _SpeedCurrent + Vector3.up * _velocity;
        controller.Move(POS * Time.deltaTime);
    }

    public void AnimatorController()
    {
        float HorizontalInput = Input.GetAxis("Horizontal");
        float VerticalInput = Input.GetAxis("Vertical");
        float currentSmoothSpeed = _animationSmoothSpeed;
        // Определяем целевые значения
        float targetV = 0f;
        float targetH = 0f;

        if (HorizontalInput != 0 || VerticalInput != 0)
        {
            if (Input.GetKey(KeyCode.LeftShift))
            {
                Debug.Log("Person is run");
                // Бег: V=1, H=-1
                targetV = 1f;
                targetH = -1f;
                currentSmoothSpeed = _animationRunSmoothSpeed;
            }
            else
            {
                Debug.Log("Person is moved");
                // Ходьба: V=1, H=1  
                targetV = 1f;
                targetH = 1f;
                
            }
        }
        else
        {
            Debug.Log("Person is stay");
            // Стоять: V=0, H=0
            targetV = 0f;
            targetH = 0f;
        }

        // Плавное изменение с Lerp и ограничением
        CurrentHInput = Mathf.Lerp(CurrentHInput, targetH, currentSmoothSpeed * Time.deltaTime);
        CurrentVInput = Mathf.Lerp(CurrentVInput, targetV, currentSmoothSpeed * Time.deltaTime);

        // Ограничиваем значения от -1 до 1
        CurrentHInput = Mathf.Clamp(CurrentHInput, -1f, 1f);
        CurrentVInput = Mathf.Clamp(CurrentVInput, 0f, 1f); // V только от 0 до 1

        // Устанавливаем значения в аниматор
        _animator.SetFloat("H", CurrentHInput);
        _animator.SetFloat("V", CurrentVInput);

        // ТРИГГЕР ПРЫЖКА по флагу
        if (_jumpTriggered)
        {
            _animator.SetTrigger("IsJump");
            _jumpTriggered = false; // Сбрасываем флаг
            Debug.Log("Person is jump");
        }
    }
}