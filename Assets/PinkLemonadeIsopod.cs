using UnityEngine;

public class PinkLemonadeIsopod : Isopod
{
    private AudioSource _audioSource;
    
    protected new void Awake()
    {
        base.Awake();
        // diff
    }

    protected new void Update()
    {
        base.Update();
        // diff
    }

    void OnMouseDown()
    {
        _audioSource.Play();
    }
}