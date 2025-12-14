using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Currency : MonoBehaviour
{
    public static Currency instance;

    [SerializeField] private Text currencyText;
    [SerializeField] private int currentAmount;

    [SerializeField] private float timebtwAddition;
    [SerializeField] private float firstAddition;
    [SerializeField] private int curreny_addition;

    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
       
      
        InvokeRepeating("Add_currency", firstAddition, timebtwAddition);  // Adding Currency with Intervals


    }
  public void Add_amount(int _amount)
    {
        currentAmount += _amount;
        UpdateUI();
    }

    public bool spawn_amount(int _amount)
    {
        if(currentAmount >= _amount)
        {
            currentAmount -= _amount;
            UpdateUI() ;
            return true;
        }
        else
        {
            return false;
        }
        

    }
    void UpdateUI()
    {
        currencyText.text = currentAmount.ToString();
    }

    void Add_currency()
    {
        currentAmount += curreny_addition;
        UpdateUI ();
    }
}
