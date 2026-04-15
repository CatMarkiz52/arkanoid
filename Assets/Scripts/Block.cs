using System.Collections;
using UnityEngine;

public class Block : MonoBehaviour
{
    private Rigidbody2D _rigidbody;
    private SpriteRenderer _spriteRenderer;
    private Collider2D _collider;
    private int _healthProgress = 3;

    private bool _deactivate = false;
    private bool _falling = false;
    private Vector3 _savedVelocity;

    private void OnEnable()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _collider = GetComponent<Collider2D>();

        PauseManager.OnGamePaused += DeactivateBlocks;
        PauseManager.OnGameResumed += ActivateBlocks;

        GameManager.OnPanelActivated += DeactivateBlocks;
    }

    private void ActivateBlocks()
    {
        _deactivate = false;

        if (!_falling) return;
        _rigidbody.bodyType = RigidbodyType2D.Dynamic;
        _rigidbody.velocity = _savedVelocity;
    }

    private void DeactivateBlocks()
    {
        _deactivate = true;

        if (!_falling) return;
        _savedVelocity = _rigidbody.velocity;
        _rigidbody.bodyType = RigidbodyType2D.Kinematic;
        _rigidbody.velocity = Vector3.zero;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            switch (LevelManager.ReturnBehaviourIndex())
            {
                case 0: Behaviour1(); break;
                case 1: Behaviour2(); break;
                case 2: Behaviour3(); break;
            }
        }
    }

    public void Behaviour1()
    {
        _spriteRenderer.color = new Color(Random.value, Random.value, Random.value);

        StartCoroutine(ShrinkBlock());

        IEnumerator ShrinkBlock()
        {
            Vector3 targetScale = new Vector3(0.2f, 0.2f, 0.2f);
            float shrinkSpeed = 20f;
            float elapsedTime = 0f;
            float shrinkTime = 1f;

            _collider.isTrigger = true;

            while (elapsedTime < shrinkTime)
            {
                yield return new WaitWhile(() => _deactivate);

                elapsedTime += Time.deltaTime;
                transform.localScale = 
                    Vector3.Lerp(transform.localScale, targetScale, elapsedTime);
                yield return null;
            }
            transform.localScale = targetScale;

            if(transform.localScale == targetScale) Destroy(gameObject);

            SoundManager.Instance.PlaySound(SoundType.BlockCrashType);
        }
    }

    public void Behaviour2()
    {
        _falling = true;
        _collider.isTrigger = true;
        _rigidbody.isKinematic = false;

        StartCoroutine(DestroyBlock());

        IEnumerator DestroyBlock()
        {
            float destroyBorderY = -12f;
            while (transform.position.y > destroyBorderY)
            {
                yield return null;
            }
            Destroy(gameObject);
            SoundManager.Instance.PlaySound(SoundType.BlockCrashType);
        }
    }

    public void Behaviour3()
    {
        _healthProgress--;

        Vector3 middleSize = transform.localScale / 1.5f;
        Vector3 minSize = transform.localScale / 3f;

        IEnumerator ShrinkBlock(Vector3 scale)
        {
            float shrinkSpeed = 2f;
            float elapsedTime = 0f;
            float shrinkTime = 2f;

            while (elapsedTime < shrinkTime)
            {
                yield return new WaitUntil(() => !_deactivate);

                elapsedTime += Time.deltaTime;
                transform.localScale = Vector3.Lerp(transform.localScale, scale, shrinkSpeed * Time.deltaTime);
                yield return null;
            }
        }

        if (_healthProgress == 2)
        {
            StartCoroutine(ShrinkBlock(middleSize));
        }
        if (_healthProgress == 1)
        {
            StartCoroutine(ShrinkBlock(minSize));
        }
        if (_healthProgress == 0)
        {
            StartCoroutine(DestroyBlock());

            IEnumerator DestroyBlock()
            {
                float destroyBorderY = -12f;
                while (transform.position.y > destroyBorderY)
                {
                    yield return null;
                }
                Destroy(gameObject);
                SoundManager.Instance.PlaySound(SoundType.BlockCrashType);
            }
            _falling = true;
            _rigidbody.isKinematic = false;
            _collider.isTrigger = true;
        }
    }

    private void OnDestroy()
    {
        PauseManager.OnGamePaused -= DeactivateBlocks;
        PauseManager.OnGameResumed -= ActivateBlocks;
        GameManager.OnPanelActivated -= DeactivateBlocks;
    }
}
/*
Вложенные методы - это методы, которые используются внутри методов класса. Они ведут себя как локальные переменные. То есть их использование ораничено контекстом объявления.
Они могут быть  импользованы только там, где находятся фигурные скобки внутри метода.

Корутины - это специальные методы, которые позволяют выполнять действия с задержкой во времени. То есть через определённое время.

private IEnumerator Coroutine()
{
    yield return new WaitForSeconds(время);
   действие; 
}

Вместо void пишется IEnumerator. То есть IEnumerator - это тип возвращаемого значения, которое возвращает корутина. Это нужно просто выучить и запомнить.
yield return - это конструкция, которая позволяет получить доступ ко времени и остановить его до выполнения определённого условия. 

yield return new WaitForSeconds(float time) - позволяет выполнить действие через определённое время
yield return null - позволяет заморозить корутину на определённое время при определённом условии.


Массивы - это специальные инструменты в языке программирования C#, которые позволяют хранить данные одного типа в одной переменной. Чтобы объявить массив, 
необходимо после указания типа данных поставить квадратные скобки []. Представь, что у тебя есть картонная коробка, у этой коробки есть имя, а внутри этой коробки находятся 
объекты одного типа. 
*/