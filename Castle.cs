using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Castle : MonoBehaviour
{
    public static Castle Instance;
    [SerializeField] private Text LvlText;
    [SerializeField] private Text castle_lifes;
    [SerializeField] private int max_lifes;
    private int _current_lifes;

    public bool Fallen_castle;
    void Start()
    {
        if(Instance == null)
        {
            Instance = this;
        }


        Fallen_castle = false;
        _current_lifes = max_lifes;
        Update_Lifes();

       
        if (LvlText != null)  // Level Shower
        {
            LvlText.text = "LEVEL " + (SceneManager.GetActiveScene().buildIndex - 1);
        }
        else
        {
            Debug.Log("Level Text is Missing");
        }
    }



   public void Enemy_Attack()     // Enemy Attacking The CASTLE
   {
        if (_current_lifes <= 0)
        {
            Time.timeScale = 0;
            Fallen_castle = true;

        }
        else
        {
            _current_lifes--;
            Update_Lifes();

        }
    }

    void Update_Lifes()
    {
        castle_lifes.text = _current_lifes.ToString();
    }

}
