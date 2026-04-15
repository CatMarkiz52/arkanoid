using UnityEngine;
using System;
using System.Collections;
using Random = UnityEngine.Random;
using UnityEngine.EventSystems;

public class Ball : MonoBehaviour, IPointerDownHandler
{
    public float JumpForce = 25;
    public Transform PlatformTransform;
    public Platform Platform;
    public static event Action OnBallFalledDestroyBorder;

    // добавить sprite renderer и получить его в awake и выключить(компонент) в тот момент когда мяч падает на респвн зону 
    private Rigidbody2D _rigidbody;
    private SpriteRenderer _renderer;
    private Collider2D _collider;
    private Vector3 _reflectedDirection;
    private bool _ballOnPlatform = true;
    private Vector3 _startBallPosition;
    private Vector3 _startPlatformPosition;
    private Vector3 _savedDirection;
    private Vector3 _savedVelocity;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _renderer = GetComponent<SpriteRenderer>();
        _collider = GetComponent<Collider2D>();

        GameManager.OnBlocksCountEnded += StopBall;
        PauseManager.OnGamePaused += PauseBall;
        PauseManager.OnGameResumed += ResumeBall;
    }

    private void OnDestroy()
    {
        PauseManager.OnGamePaused -= PauseBall;
        PauseManager.OnGameResumed -= ResumeBall;
    }

    private void Start()
    {
        _startBallPosition = transform.position;
        _startPlatformPosition = Platform.transform.position;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        SoundManager.Instance.PlaySound(SoundType.BallHitType);
        Vector3 hitPosition = collision.contacts[0].normal;
        _rigidbody.velocity = Vector3.Reflect(_reflectedDirection, hitPosition).normalized * JumpForce;
        FixBallBounce();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("DownBorder"))
        {
            OnBallFalledDestroyBorder?.Invoke();
            StartCoroutine(ReturnBallOnPlatform());
        }
    }

    private void PauseBall()
    {
        _savedDirection = _rigidbody.velocity;

        _rigidbody.velocity = Vector3.zero;
        _rigidbody.angularVelocity = 0f;
    }

    private void ResumeBall()
    {
        _rigidbody.velocity = _savedDirection;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (_ballOnPlatform && Platform.CanMove)
        {
            _rigidbody.velocity = (Vector3.up + new Vector3(Random.Range(-1, 2), 0, 0)) * JumpForce;
            _ballOnPlatform = false;
            _rigidbody.freezeRotation = false;
        }
    }

    private void Update()
    {     
        if(_ballOnPlatform)   
        {
            transform.position = new Vector2(PlatformTransform.position.x, transform.position.y);
        }
    }

    private void FixedUpdate()
    {
        EnsureMinSpeed();

       _reflectedDirection = _rigidbody.velocity.normalized * JumpForce;
    }

    private IEnumerator ReturnBallOnPlatform()
    {
        _renderer.enabled = false;
        _collider.isTrigger = true;
        _rigidbody.velocity = Vector3.zero;
        _ballOnPlatform = true;
        transform.position = _startBallPosition;
        yield return new WaitForSeconds(0.5f);
        _collider.isTrigger = false;
        _renderer.enabled = true;
        _rigidbody.constraints = RigidbodyConstraints2D.FreezeRotation;

    } 

    private void StopBall() 
    {
        if(_rigidbody == null) return;
        _rigidbody.velocity = Vector3.zero;
        _rigidbody.angularVelocity = 0f;
        transform.position = new Vector3(Platform.transform.position.x, _startBallPosition.y);
        GameManager.OnBlocksCountEnded -= StopBall;
    }

    private void FixBallBounce()
    {
        float minYvelocity = 2f;
        float minXvelocity = 2f;
        Vector3 ballVelocity = _rigidbody.velocity;
        if (Mathf.Abs(ballVelocity.y) < minYvelocity)
        {
            ballVelocity.y = ballVelocity.y > 0 ? minYvelocity : -minYvelocity;
            _rigidbody.velocity = ballVelocity.normalized * JumpForce;
        }

        if (Mathf.Abs(ballVelocity.x) < minYvelocity)
        {
            ballVelocity.x = ballVelocity.x > 0 ? minXvelocity : -minXvelocity;
            _rigidbody.velocity = ballVelocity.normalized * JumpForce;
        }
    }

    private void EnsureMinSpeed()
    {
        float minSpeed = JumpForce;
        float ballCurrentSpeed = _rigidbody.velocity.magnitude;
        if(ballCurrentSpeed < minSpeed - 0.5f)
        {
            _rigidbody.velocity = _rigidbody.velocity.normalized * minSpeed;
        }
    }
}

/*
OnCollisionEnter2D это метод который обрабатывает столкновения 2 колайдеров.Колайдер это твердая граница игрового объекта.Переменная это сундук в котором хранится сокровище.
Сокровище это данные.Сундук это ссылка в памяти на место где лежит сокровищее.velocity это скорость объекта по физике.


Триггеры - это неосязаемая зона, через которую объект с коллайдером или другой триггер может пройти насквозь. Проход сквозь неосязаемую зону в Unity обрабатывает метод
private void OnTriggerEnter2D(Collider2D collision)
{

}
collision - это переменная в которой находится вся информация об игровых объектах, которые прошли сквозь неосязаемую зону триггера. 
Коллайдер - это твёрдая граница объекта.

magnitude - это длинна вектора.

Вектор - это отрезок в пространстве, у которого есть длинна и направление.

Тэги - это система поиска и группировки объектов по общему имени.Тэги представляют собой строковые типы данных и записываются внутри двойных ковычек. При написании тэга в 
скрипте необходимо писать его название точь в точь как указано в Unity.

*/
