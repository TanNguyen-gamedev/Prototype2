using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerX : MonoBehaviour
{
    public GameObject dogPrefab;

    private PlayerInput _playerInput;

    private InputAction _attackAction;

    void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();
        _attackAction = _playerInput.actions["Attack"];
    }

    void OnEnable()
    {
        _attackAction.performed += OnAttack;      
    }

    void OnDisable()
    {
        _attackAction.performed -= OnAttack;
    }

    // Update is called once per frame
    void Update()
    {
       
    }

    private void OnAttack(InputAction.CallbackContext callback)
    {
        if(callback.performed)
        {
            Instantiate(dogPrefab, transform.position, dogPrefab.transform.rotation);
        }
    }
}
