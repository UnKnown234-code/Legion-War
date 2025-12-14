using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Enemy_Health : MonoBehaviour
{
    float _currentHealth;
    float _maxHealth;
    float _baseMaxHealth;
    

    [SerializeField] private Image healthbar;

    [SerializeField] private int Reward;


    GameObject en_spaw;
    Enemy_spawner En_spawner;
    public bool _died;
    Animator _anim;

    private void Start()
    {
        _baseMaxHealth = 80;
        _maxHealth = _baseMaxHealth+(SceneManager.GetActiveScene().buildIndex*20);  // Enemy Health Increase with Lvl
        _currentHealth = _maxHealth;
        healthbar.fillAmount = _currentHealth / _maxHealth;
        _died = false;

        _anim = GetComponent<Animator>();


        en_spaw = GameObject.FindGameObjectWithTag("Enemy_Spawn_pos");
        if (en_spaw != null)
        {
            En_spawner = en_spaw.GetComponent<Enemy_spawner>();
        }
        else
        {
            Debug.LogWarning("Enemy_Spawn_pos not found in scene!");
        }

    }
   

    public void Damage(float _damage)
    {
        _currentHealth -= _damage;
        if (_currentHealth <= 0)
        {
            healthbar.fillAmount = _currentHealth / _maxHealth;

            _anim.SetTrigger("Die");      // Death
            _died = true;
            Currency.instance.Add_amount(Reward);  // Adding Reward
            Destroy(gameObject, 1f);

            
            // Enemy Counter
            if (En_spawner != null)
            {
                En_spawner.enemiesAlive--;
            }
            else
            {
                Debug.LogWarning("En_spawner is null when trying to decrement enemiesAlive.");
            }

        }
        else
        {
            healthbar.fillAmount = _currentHealth / _maxHealth;
        }
       
    }
}
