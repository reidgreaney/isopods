using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Unity.Mathematics;
using UnityEngine;

public class Money : MonoBehaviour
{
    public static ulong money = 200;

    public static void AddMoney(int v)
    {
        money += (ulong)v;
    }

    public static void SpendMoney(int v)
    {
        money -= (ulong)v;
    }
}
