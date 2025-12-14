using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
public class Enemy_spawner : MonoBehaviour
{
    [SerializeField] private GameObject enemy;
    [SerializeField] private Transform spawn_pos;
    [SerializeField] private float starting_time;
    [SerializeField]  private float TimebtwSpawn;

    [SerializeField] public int enemy_remaining;
     public int enemiesAlive;

    [SerializeField] private Text enemy_left;

    public bool canSpawn;



    void Start()
    {

        canSpawn = true;
        enemy_remaining = (SceneManager.GetActiveScene().buildIndex+3);  // Spawning Enemies According to lvl
        enemiesAlive =0;
        enemy_left.text = enemy_remaining.ToString();

        InvokeRepeating("Spawn_Enemy", starting_time, TimebtwSpawn); // spawning 
    }
    
    void Spawn_Enemy()
    {
        if (canSpawn)
        {
            if (enemy_remaining > 0)
            {
            enemiesAlive++;
            Instantiate(enemy, spawn_pos.position, Quaternion.identity);
            enemy_remaining--;
            enemy_left.text = enemy_remaining.ToString();

            }
            else
            {
                canSpawn = false;
            }
        }
    }

}
