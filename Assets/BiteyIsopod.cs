using UnityEngine;

public class BiteyIsopod : Isopod
{
    static protected float deathTimer;
    static protected int isopodCount = 0;

    protected new void Awake()
    {
        base.Awake();
        isopodCount++;
        addTimeToDeathTimer(isopodCount);
    }
    
    private new void Update()
    {
        base.Update();
        deathTimer -= Time.deltaTime;
        if (deathTimer <= 0)
        {
            Destroy(gameObject);
            isopodCount--;
        }
    }

    private void addTimeToDeathTimer(int isopods)
    {
        deathTimer += Mathf.Pow(30f * (45f / 50f), isopods);
    }
    

}