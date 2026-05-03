using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.Serialization;
using Random = System.Random;

public class Sine : MonoBehaviour
{
    public Transform target;
    public bool isActive = false;
    private int _maxHeight;
    float _sineVal = Mathf.PI / 2f;
    private float _touchTimer = 0f;
    private const float DAMAGE_COOLDOWN = 1f;
    
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(WaveRoutine());
    }

    // Update is called once per frame
    void Update()
    {
        SineRoutine();
    }

    private void SineRoutine()
    {
        if (!isActive)
        {
            _sineVal += Mathf.PI / 200f;
            transform.position = new Vector3(transform.position.x, transform.position.y + Mathf.Sin(_sineVal) * 0.1f, transform.position.z);    
        }
    }

    private IEnumerator WaveRoutine()
    {
        Random random = new Random();
        while (true)
        {
            yield return new WaitForSeconds(30);
            int repeatTimes = random.Next(400,950);
            isActive = true;
            for (int i = 0; i < repeatTimes; i++)
            {
                transform.position = new Vector3(transform.position.x, transform.position.y + 0.3f, transform.position.z);
                yield return new WaitForSeconds(0.02f);
            }
            for (int i = 0; i < 5; i++)
            {
                transform.position = new Vector3(transform.position.x, transform.position.y + 0.15f, transform.position.z);
                yield return new WaitForSeconds(0.02f);
            }
            for (int i = 0; i < repeatTimes; i++)
            {
                transform.position = new Vector3(transform.position.x, transform.position.y - 0.3f, transform.position.z);
                yield return new WaitForSeconds(0.02f);
            }
            for (int i = 0; i < 5; i++)
            {
                transform.position = new Vector3(transform.position.x, transform.position.y - 0.15f, transform.position.z);
                yield return new WaitForSeconds(0.02f);
            }
            isActive = false;
        } 
    }

    private void OnTriggerStay2D(Collider2D collider)
    {
        Isopod isopod = collider.GetComponent<Isopod>();
        if (isopod != null)
        {
            _touchTimer += Time.fixedDeltaTime;
            if (_touchTimer >= DAMAGE_COOLDOWN)
            {
                _touchTimer = 0f;
                isopod.TakeDamage();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        _touchTimer = 0f;
    }
}
