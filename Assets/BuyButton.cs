using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuyButton : MonoBehaviour
{
    public Isopod isopod;

    public IsopodManagerScript managerScript;
    public int cost;
    public void Buy()
    {
        cost = isopod.price;
        if((int)Money.money >= cost)
        {
            managerScript.CreateIsopods(isopod);
            Money.SpendMoney(cost);
        }    
    }
     

    
}
