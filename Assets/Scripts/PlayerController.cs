using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    [SerializeField] private float _speed = 20;
    [SerializeField] private PlayerInput _playerInput;
	[SerializeField] private float _moveRange = 10f;

	private InputAction _moveAction;
	private Vector2 _moveInput;
	private Rigidbody _rb;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
       	if (_playerInput == null) _playerInput = GetComponent<PlayerInput>();
		_rb = GetComponent<Rigidbody>();
	   	_moveAction = _playerInput.actions["Move"];
    }

  	private void OnEnable()
  	{
		_moveAction.performed += OnMove;
		_moveAction.canceled += OnMove;
  	}

	private void OnDisable()
	{
		_moveAction.performed -= OnMove;
		_moveAction.canceled -= OnMove;	
	}
	private void OnMove(InputAction.CallbackContext callback)
	{
		_moveInput = callback.ReadValue<Vector2>();
	}

  	 private void FixedUpdate()
    {
        Vector3 moveDirection = (transform.forward * _moveInput.y + transform.right * _moveInput.x).normalized;
        _rb.linearVelocity = new Vector3(moveDirection.x * _speed
		, _rb.linearVelocity.y, 
		moveDirection.z * _speed);

		//Clamp postion so player not get out of bound
		Vector3 clampedPosition = _rb.position;
		clampedPosition.x = Mathf.Clamp(clampedPosition.x, -_moveRange, _moveRange);
		_rb.position = clampedPosition;
    }
}
