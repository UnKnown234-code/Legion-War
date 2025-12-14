using UnityEngine;
using System.Collections;
using UnityEditor;
using Unity.VisualScripting;
using System;
using UnityEngine.SceneManagement;
using TMPro;
public class Enemy : MonoBehaviour
{
    Rigidbody2D _rb;
    Animator _animator;
    AudioSource _as;


    [SerializeField] AudioClip Attack_sound;


    [SerializeField] private float moveSpeed;

    [SerializeField] private float detectionRange;
    [SerializeField] private float attackRange;
    [SerializeField] private float attackCooldown;

    private float _basedmg;
    [SerializeField] private float max_dmg;
    GameObject _target;

    bool _isAttacking;
    private void Start()
    {
        _basedmg = 20;
        max_dmg = _basedmg + (SceneManager.GetActiveScene().buildIndex * 10);
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _as = GetComponent<AudioSource>();
         _isAttacking = false;
    }
    private void Update()
    {
        if (!_isAttacking)
        {
            _animator.SetBool("canAttack", false);
            if (_target == null)
            {
             
                _rb.velocity = Vector2.left * moveSpeed;
                Collider2D[] kights_in_range = Physics2D.OverlapCircleAll(transform.position, detectionRange, LayerMask.GetMask("Knight"));
                if ((kights_in_range.Length > 0) && _target == null)
                {
                    _target = kights_in_range[0].gameObject;
                }
            }
            else
            {
                float _distance = Vector2.Distance(transform.position, _target.transform.position);
                if (_distance > attackRange)
                {
                    Vector2 _direction = (_target.transform.position - transform.position).normalized;
                    _rb.velocity = _direction * moveSpeed;
                }
                else
                {
                    
                        _rb.velocity = Vector2.zero;
                        StartCoroutine(attack(_target));
                    
                }
            }
        }
        else
        {
            _rb.velocity = Vector2.zero;
        }
    }
       
    IEnumerator attack(GameObject _Target) // Attacking Knights
    {
        _isAttacking = true;
        _animator.SetBool("canAttack", true);
        if (_Target != null)
        {
            Player_Health knight = _Target.GetComponent<Player_Health>();

            if (knight == null && knight.isDead)
            {
                _isAttacking = false;
                _Target = null;
                _animator.SetBool("canAttack", false);


                yield break;
            }
            knight.damage(max_dmg);
            _as.PlayOneShot(Attack_sound);
            yield return new WaitForSeconds(0.4f);
            _animator.SetBool("wait_in_idle", true);
            yield return new WaitForSeconds(attackCooldown - 0.4f);
            _animator.SetBool("wait_in_idle", false);
            _isAttacking = false;


        }
    }
    IEnumerator Attack_Castle() // Attacking Castle
    {
        _isAttacking = true;
        while (true)
        {
            _animator.SetBool("canAttack", true);
            _as.PlayOneShot(Attack_sound);
            yield return new WaitForSeconds(0.4f);
            Castle.Instance.Enemy_Attack();
            _animator.SetBool("wait_in_idle", true);
            yield return new WaitForSeconds(attackCooldown - 0.4f);
            _animator.SetBool("wait_in_idle", false);
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Castle")&&!_isAttacking)
        {
            StartCoroutine(Attack_Castle());

        }
    }

}