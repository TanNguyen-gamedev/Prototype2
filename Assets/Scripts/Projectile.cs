using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private float _lifeTime = 1f;
    [SerializeField] private int _damage = 1;

    private Rigidbody _rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        Destroy(gameObject, _lifeTime);
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 velocity = transform.forward * _speed;
        velocity.y = _rb.linearVelocity.y;
        _rb.linearVelocity = velocity;
    }

    private void OnTriggerEnter(Collider other)
    {
        other.GetComponent<Health>().TakeDamage(_damage);
        Destroy(gameObject);  
    }
}
