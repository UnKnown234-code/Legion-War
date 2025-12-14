using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player_Health : MonoBehaviour
{
    // Start is called before the first frame update

    private float _currentHealth;
    private float _maxHealth;
    float _baseMaxHealth;

    public bool isDead;

    [SerializeField] private Image healthbar_fill;

    Animator _anim;
    void Start()
    {
        _baseMaxHealth = 80;
        _maxHealth = _baseMaxHealth + (SceneManager.GetActiveScene().buildIndex * 20);
        _currentHealth = _maxHealth;
        healthbar_fill.fillAmount = _currentHealth / _maxHealth;
        isDead = false;
        _anim = GetComponent<Animator>();
        
        
    }

    
   public void damage(float dmg)
    {
        _currentHealth -= dmg;
        if( _currentHealth <= 0)
        {
            healthbar_fill.fillAmount = _currentHealth / _maxHealth;
            isDead = true;

            _anim.SetTrigger("Die");
            
            Destroy(gameObject,1f);
           
        }
        else
        {
            healthbar_fill.fillAmount = _currentHealth / _maxHealth;
        }

    }
}
