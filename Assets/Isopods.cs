using System;
using System.Collections;
using System.Collections.Generic;   
using UnityEngine;
using Random = UnityEngine.Random;

public partial class Isopod : MonoBehaviour
{
    const float ALIBINO_CHANCE = 0.04f;
    const int ALBINO_SELL_MULT = 2;

    public Transform target;
    public float speed;
    public Rigidbody2D rb;
    public bool touched = false;
    public int price;
    public float munchDistance;
    public float munchIntervalIn;
    public float munchIntervalOut;
    public Texture2D isopodTexture;
    public Texture2D albinoTexture;
    public GameObject circle;
    public int bites;
    public bool albino = false;
    public int health = 5;
    private Vector3 offset;

    // Runs when first loaded
    protected void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (albinoTexture == null)
        {
            throw new System.NullReferenceException("Missing isopod texture");
        }
        if (Random.value <= ALIBINO_CHANCE)
        {
            spriteRenderer.sprite = assembleSprite(albinoTexture);
            albino = true;
        }
        else
        {
            spriteRenderer.sprite = assembleSprite(isopodTexture);
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (touched) return;
        UnityEngine.Vector3 direction = target.position - transform.position;
        rb.MovePosition(Time.deltaTime * speed * direction.normalized  + transform.position);
        float angle = MathF.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = UnityEngine.Quaternion.Euler(0, 0, angle);
        //int bites = circle.Find("bites");
    }


    protected void Update()
    {
        ReachedUpdate();
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }

    bool done = false;
    public int Amount = 1;

    protected void ReachedUpdate()
    {
        if (!touched) return;
        if (done) return;
        done = true;

        StartCoroutine(TouchingRoutine());
    }

    protected virtual IEnumerator TouchingRoutine()
    {
        while (true)
        {
            rb.MovePosition(rb.transform.position + rb.transform.right * munchDistance);
            yield return new WaitForSeconds(munchIntervalIn);
            rb.MovePosition(rb.transform.position + -rb.transform.right * munchDistance);
            yield return new WaitForSeconds(munchIntervalOut);
            Money.AddMoney(Amount);
            yield return null;
        }
    }

    protected void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform == target)
        {
            touched = true;
        }
    }

    public void TakeDamage(int damage = 1)
    {
        health -= damage;
    }

    private Sprite assembleSprite(Texture2D texture)
    {
        return Sprite.Create(
            texture,
            new Rect(0, 0, texture.width, texture.height),
            new Vector2(0.5f, 0.5f),
            100f
        );
    }

    void OnMouseDown()
    {
        offset = gameObject.transform.position - Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, transform.position.z));
    }

    void OnMouseDrag()
    {
        transform.position = new Vector3(Input.mousePosition.x, Input.mousePosition.y, transform.position.z) + offset;
    }
}

