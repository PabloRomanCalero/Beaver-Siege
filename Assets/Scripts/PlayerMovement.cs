using UnityEngine;
using System.Collections; 
using UnityEngine.UI;


public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5f;
    private Vector2 _movement;
    private Rigidbody2D _rb;
    private Animator _animator;
    public GameObject arrowPrefab;
    private GameManager gameManager;
    public AudioSource walk;
    public AudioSource getHeart;
    public AudioSource arrowHit;
    public AudioSource takeDamage;
    

    private float _savedLastHorizontal = 0f;
    private float _savedLastVertical = 1f;
    private bool _attack_anim = false;
    private bool _attack_coold = false;

    public Image[] hearts;

    public int _maxLives = 3;
    private int _currentLives;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        _currentLives = _maxLives;
        UpdateHearts();
    }

    private void Update()
    {
        _movement.Set(InputManager.Movement.x, InputManager.Movement.y);
        _rb.velocity = _movement * _moveSpeed;

        _animator.SetFloat("Horizontal", _movement.x);
        _animator.SetFloat("Vertical", _movement.y);
        _animator.SetBool("Attack", _attack_anim);

        if (_movement != Vector2.zero)
        {
            if (Mathf.Abs(_movement.x) > Mathf.Abs(_movement.y))
            {
                _savedLastHorizontal = Mathf.Sign(_movement.x);
                _savedLastVertical = 0f;
            }
            else
            {
                _savedLastHorizontal = 0f;
                _savedLastVertical = Mathf.Sign(_movement.y);
            }

            _animator.SetFloat("LastHorizontal", _savedLastHorizontal);
            _animator.SetFloat("LastVertical", _savedLastVertical);
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                if(!_attack_coold)
                {
                    arrowHit.Play();
                    _attack_anim = true;
                    _attack_coold = true;
                    
                    StartCoroutine(Attack_anim());
                    StartCoroutine(Attack_coold());
                } 
            } 
            walk.Play();
        }
    }

    private IEnumerator Attack_anim()
    {
        yield return new WaitForSeconds(0.3f);
        ShootArrow();
        _attack_anim = false;
    }
    private IEnumerator Attack_coold()
    {
        yield return new WaitForSeconds(1f);
        _attack_coold = false;
    }

    private void ShootArrow()
    {
        Vector2 direction = new Vector2(_savedLastHorizontal, _savedLastVertical);
        Vector2 spawnPosition = transform.position;
        float angle = 0f;

        if (direction == Vector2.down)
        {
            spawnPosition = new Vector2(transform.position.x, transform.position.y - 1.3f); // Hago que aparezca mas abajo, sino golpea contra el player.
            angle = 180f;
        }
        else if (direction == Vector2.down) angle = 180f;
        else if (direction == Vector2.left) angle = 90f;
        else if (direction == Vector2.right) angle = -90f;

        GameObject arrow = Instantiate(arrowPrefab, spawnPosition, Quaternion.Euler(0, 0, angle));
        arrow.GetComponent<Rigidbody2D>().velocity = direction * 15f;
    }

    void UpdateHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].enabled = i < _currentLives;
        }
    }

    void AddLife()
    {
        if(_currentLives < 3)
        {
            _currentLives++;
            UpdateHearts();
        }
    }

    void LooseLife()
    {
        if(_currentLives > 1)
        {
            _currentLives--;
            UpdateHearts();
        }
        else
        {
            gameManager.GameOver();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Enemy"))
        {
            takeDamage.Play();
            LooseLife();
            Destroy(collision.gameObject);
        }
        else if (collision.gameObject.CompareTag("Heart"))
        {
            getHeart.Play();
            AddLife();
            Destroy(collision.gameObject);
        }
    }

}
