using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Knight_Spwaner : MonoBehaviour
{
    #region Spawning Info
    [SerializeField] private GameObject knight;
    [SerializeField] private Transform spwan_pos;
    [SerializeField] private int spawn_price;
    [SerializeField] private float recruit_time;
    bool _canSpawn;
    #endregion

    [SerializeField] private Image cooldown_image;

    [SerializeField] AudioClip spawn_clip;
 
    AudioSource spawn_source;
    

    private void Start()
    {
        spawn_source = GetComponent<AudioSource>();
        _canSpawn = true;
        cooldown_image.fillAmount = 0;
    }
    public void onclickSpawn()
    {
       
        if (_canSpawn)
        {
            
            StartCoroutine(Spawn());
           
        }
    }
    #region Spawn Function
    IEnumerator Spawn()
    {
        _canSpawn = false;
        if (Currency.instance.spawn_amount(spawn_price))
        {
            cooldown_image.fillAmount = 1;

            spawn_source.PlayOneShot(spawn_clip);
            
            Instantiate(knight, spwan_pos.position, Quaternion.identity);

            float elapsed = 0f;
            while (elapsed < recruit_time)
            {
                elapsed += Time.deltaTime;
                cooldown_image.fillAmount = 1 - (elapsed / recruit_time);
                yield return null;
            }

            cooldown_image.fillAmount = 0;
            _canSpawn = true;
        }
        else
        {

            _canSpawn = true; // Allow retry if not enough currency
          
        }
    }
    #endregion
}
