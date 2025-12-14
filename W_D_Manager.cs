using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class W_D_Manager : MonoBehaviour
{
    [SerializeField] GameObject Victor_Panel;
    [SerializeField] GameObject Defeat_Panel;
    [SerializeField] GameObject Pause_Panel;
    [SerializeField] Enemy_spawner en_spw;

    [SerializeField] Castle castle;
    private void Awake()
    {
        Time.timeScale = 1;
        if (Victor_Panel != null && Defeat_Panel != null && Pause_Panel!=null)
        {
            Victor_Panel.SetActive(false);
            Defeat_Panel.SetActive(false);
            Pause_Panel.SetActive(false);
        }
        else
        {
            Debug.Log("Outcome Screens are Missing");
        }
    }
    void Start()
    {
        if(castle == null) // Getting Castle Component
        {
            castle = GetComponent<Castle>();
            if(castle == null)
            {
                Debug.Log("Castle Not Found!");
            }
        }

        

        if (en_spw == null) // Taking EnemySpawner Script
        {
            en_spw = GetComponent<Enemy_spawner>();
            if (en_spw == null)
            {
                Debug.LogError("Enemy_spawner not found on this GameObject!");
            }
        }

    }

   
    void Update()
    {

        // Victory and Defeat
        if ((en_spw.enemy_remaining<=0)&& (en_spw.enemiesAlive <= 0))
        {
            StartCoroutine(Victory());
        }

        if (castle.Fallen_castle)
        {
            Defeat_Panel.SetActive(true);
        }
        
    }

    #region Panels
    public void Pause_panel()
    {
        Pause_Panel.SetActive(true );
        Time.timeScale = 0;
    } 
    public void Continue()
    {
        Pause_Panel.SetActive(false);
        Time.timeScale = 1;
    }

    IEnumerator Victory()
    {
        yield return new WaitForSeconds(1);
        Time.timeScale = 0;
        Victor_Panel.SetActive(true);

    }
    #endregion
}
