using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public int minX = -8;
    public int maxX = 8;
    public int minY = -4;
    public int maxY = 4;
    public float moveSpeed = 3f;
    private Vector2 targetPosition;

    // Start is called before the first frame update
    void Start()
    {
        SetNewRandomTarget();
    }
   
    // Update is called once per frame
    void Update()
    {
        if (Vector2.Distance(transform.position, targetPosition) < 0.1f)
        {
            SetNewRandomTarget();
        }
        transform.position = Vector2.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime 
        );
    }
    void SetNewRandomTarget()
    {
        float randomX = Random.Range(minX, maxX);
        float randomY = Random.Range(minY, maxY);
        targetPosition = new Vector2(randomX, randomY);
    }
}
