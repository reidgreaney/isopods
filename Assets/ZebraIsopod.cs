using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZebraIsopod : Isopod
{
    protected override IEnumerator TouchingRoutine()
    {
        while (true)
        {
            for (int i = 0; i < 3; i++)
            {
                rb.MovePosition(rb.transform.position + rb.transform.right * munchDistance);
                yield return new WaitForSeconds(munchIntervalIn);
                rb.MovePosition(rb.transform.position + -rb.transform.right * munchDistance);
                yield return new WaitForSeconds(munchIntervalOut);
                Money.AddMoney(Amount);
                yield return null;
            }
            yield return new WaitForSeconds(1);
        }
    }
}
