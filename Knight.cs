using UnityEngine;
using System.Collections;
using UnityEditor;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Knight : MonoBehaviour
{
    Rigidbody2D _rb;
    Animator _anim;

    [SerializeField] private float moveSpeed;
    [SerializeField] private float attack_cooldown;
   
    [SerializeField] private float detection_range;
    [SerializeField] private float attack_range;

    [Header("Damage Amount")]

     float _basedamage;
    float _max_dmg;

    GameObject _target;
  

    bool _isAttacking;
    bool _isFacingRight;
    
    private void Start()
    {
        float _basedamage = 20;
         _max_dmg = _basedamage + (SceneManager.GetActiveScene().buildIndex * 10);
        _rb = GetComponent<Rigidbody2D>();
        _anim = GetComponent<Animator>();

        _isAttacking = false;
        _isFacingRight = true;
    }

    private void Update()
    {
     // MOves if nothing in Range and stops and attacks when Knight is in Attack Range and move towrds if out of Range
        if (!_isAttacking)
        {
            if (_target == null)
            {
                _rb.velocity = Vector2.right * moveSpeed;
                Collider2D[] enemy_in_Range = Physics2D.OverlapCircleAll(transform.position, detection_range, LayerMask.GetMask("Enemy"));
                if (enemy_in_Range.Length > 0)
                {
                    _target = enemy_in_Range[0].gameObject;

                } 
              
            }
            else
            {
                float distance = Vector2.Distance(transform.position, _target.transform.position);
                if (distance > attack_range)
                {
                    Vector2 direction = (_target.transform.position - transform.position).normalized;
                    _rb.velocity = direction * moveSpeed;
                    Flip(_target);
                }
                else
                {
                    _rb.velocity = Vector2.zero;
                    StartCoroutine(Attack(_target));
                }
            }
        }
        else 
        {
            _rb.velocity = Vector2.zero;
        }        
        
    }
   
    IEnumerator Attack(GameObject _enemy)
    {
        _isAttacking = true;
        _anim.SetBool("Attack", true);
        if (_target != null)
        {
            Enemy_Health enemy_Health = _enemy.GetComponent<Enemy_Health>();
            if (enemy_Health != null && enemy_Health._died )
            {
                _anim.SetBool("Attack", false);
                _isAttacking = false;
                _target = null;

                yield break;
            }
            enemy_Health.Damage(_max_dmg);
            yield return new WaitForSeconds(0.4f);
            _anim.SetBool("wait_in_idle", true);
            yield return new WaitForSeconds(attack_cooldown - 0.4f);
            _anim.SetBool("wait_in_idle", false);
            _anim.SetBool("Attack", false);
            _isAttacking = false;
        }
    }

    void Flip(GameObject _enemy) // Knight Facing direction
    {
        if((transform.position.x >_enemy.transform.position.x) && _isFacingRight)
        {
            transform.localScale = new Vector2(-transform.localScale.x, transform.localScale.y);
            _isFacingRight = false;
        }else if((transform.position.x <_enemy.transform.position.x)&& !_isFacingRight)
        {
            transform.localScale = new Vector2(-transform.localScale.x, transform.localScale.y);
            _isFacingRight = true;
        }
    }
}