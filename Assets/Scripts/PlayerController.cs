using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    [SerializeField] private float _speed = 20;
    [SerializeField] private PlayerInput _playerInput;
	[SerializeField] private float _moveRange = 10f;
	[SerializeField] private GameObject _projectile;
	[SerializeField] private Transform _firePoint;
	[SerializeField] private float _attackSpeed = 10f;
	[SerializeField] private IntEventChannelSO _takeDamageChannel;
	[SerializeField] private ObjectPooler _objectPooler;

	private InputAction _moveAction;
	private Vector2 _moveInput;
	private InputAction _attackAction;
	private Animator _animator;

	private float _attackTimer;
	private Rigidbody _rb;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
       	if (_playerInput == null) _playerInput = GetComponent<PlayerInput>();
		_rb = GetComponent<Rigidbody>();
		_animator = GetComponent<Animator>();
	   	_moveAction = _playerInput.actions["Move"];
		_attackAction = _playerInput.actions["Attack"];
    }

  	private void OnEnable()
  	{
		_moveAction.performed += OnMovePerformed;
		_moveAction.canceled += OnMoveCanceled;

		_attackAction.performed +=OnAttack;
  	}

	private void OnDisable()
	{
		_moveAction.performed -= OnMovePerformed;
		_moveAction.canceled -= OnMoveCanceled;
		_attackAction.performed -= OnAttack;

	}
	private void OnMovePerformed(InputAction.CallbackContext callback)
	{
		_moveInput = callback.ReadValue<Vector2>();
		_animator.SetBool("Static_b", false);
		_animator.SetFloat("Speed_f",0.6f);
	}

	private void OnMoveCanceled(InputAction.CallbackContext callback)
	{
		_moveInput = callback.ReadValue<Vector2>();
		_animator.SetBool("Static_b", true);
		_animator.SetFloat("Speed_f",0.2f);

	}

	private void OnAttack(InputAction.CallbackContext callback)
	{
		
		if(callback.performed && CanAttack())
		{
			GameObject projectile = _objectPooler.GetPooledObject();
			if(projectile == null)
			{
				Debug.Log("Pool out of object");
				Instantiate(_projectile, _firePoint.transform.position, _firePoint.transform.rotation);
			}
			else
			{
				Debug.Log("Attack");
				projectile.gameObject.SetActive(true);
				projectile.transform.position = _firePoint.transform.position;
				projectile.transform.rotation = _firePoint.transform.rotation;
			}
			
			_attackTimer = 0;
		}
	}

	private bool CanAttack()
	{
		return _attackTimer > 1f/_attackSpeed;
	}

  	private void FixedUpdate()
    {
		_attackTimer += Time.deltaTime;

        Vector3 moveDirection = (transform.forward * _moveInput.y +
		transform.right * _moveInput.x).normalized;
		
        _rb.linearVelocity = new Vector3(moveDirection.x * _speed
		, _rb.linearVelocity.y, 
		moveDirection.z * _speed);

		//Clamp postion so player not get out of bound
		Vector3 clampedPosition = _rb.position;
		clampedPosition.x = Mathf.Clamp(clampedPosition.x, -_moveRange, _moveRange);
		_rb.position = clampedPosition;
    }

    private void OnTriggerEnter(Collider other)
    {
		_takeDamageChannel?.RaiseEvent(1);
    }
}
