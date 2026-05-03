using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Shop : MonoBehaviour
{
    public GameObject shopPanel;
    public TextMeshProUGUI MoneyText;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        var amount = Money.money;
        string text = "";
        if (amount >= 1000000)
        {
            text = Math.Floor(amount / 1000000f * 100) / 100 + "M";
        }
        else if (amount >= 1000)
        {
            text = Math.Floor(amount / 1000f * 100) / 100 + " k";
        }
        else
        {
            text = amount.ToString();
        }
        MoneyText.text = text;
    }

    public void ToggleShop()
    {
        shopPanel.SetActive(!shopPanel.activeSelf);
    }
}
