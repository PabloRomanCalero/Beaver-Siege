using UnityEngine;
using System.Collections; 

public class EnemyMovement : MonoBehaviour
{
    private float _speed = 2f;
    private Transform _player;
    private Animator _anim;
    private Rigidbody2D _rb;
    public GameObject heartPrefab;

    private void Awake()
    {
        _player = GameObject.FindGameObjectWithTag("Player")?.transform;
        _anim = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        Vector2 _direction = (_player.position - transform.position).normalized;
        _rb.velocity = _direction * _speed;

        _anim.SetFloat("Horizontal", _direction.x);
        _anim.SetFloat("Vertical", _direction.y);
        _anim.SetFloat("Speed", _rb.velocity.magnitude);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Arrow"))
        {
            _speed = 0f; //Para que pare la animacion de walk y pueda entrar en la de Death
            _anim.SetTrigger("Hit");
            StartCoroutine(SpawnHeart()); 
        }
        else if(collision.gameObject.CompareTag("Heart"))
        {
            Destroy(collision.gameObject);
        }
    }

    private IEnumerator SpawnHeart()
    {
        yield return new WaitForSeconds(1f); //Lo que dura la animación Death
        Destroy(gameObject);
        GameObject heart = Instantiate(heartPrefab, transform.position, Quaternion.identity);
        Destroy(heart, 10f);

        
    }
}
