using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
public Sprite newSprite;
    private Sprite originalSprite;
    private Rigidbody2D rb;
    private float movex;
    private float movey;
    private float angle;
    private float rotSpeed = 100f;
    public int lives = 3;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (spriteRenderer != null)
        {
            originalSprite = spriteRenderer.sprite;
        }
    }

    // Update is called once per frame
    void Update()
    {
        movex = Input.GetAxis("Horizontal");
        movey = Input.GetAxis("Vertical");

        angle += movex * rotSpeed * Time.deltaTime;
        rb.rotation = -angle;

        Vector2 movement = transform.up * movey;
        rb.velocity = movement * 5f;

        if (movey != 0)
        {
            spriteRenderer.sprite = newSprite;
        }
        else
        {
            spriteRenderer.sprite = originalSprite;
        }
    }

    public void LoseLife()
    {
        lives--;
        Debug.Log("Player lost a life! Remaining lives: " + lives);
        if (lives <= 0)
        {
            Debug.Log("Game Over!");
            Destroy(gameObject);
        }
    }
}
