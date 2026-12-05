using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    float minSize = 0.5f;
    float maxSize = 2.0f;
    float minSpeed = 50f;
    float maxSpeed = 150f;

    Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Set obstacle sizing
        float randomSize = Random.Range(minSize, maxSize);
        transform.localScale = new Vector3(randomSize, randomSize, 1);

        float randomSpeed = Random.Range(minSpeed, maxSpeed);
        Vector2 randomDirection = Random.insideUnitCircle;
        rb = GetComponent<Rigidbody2D>();
        rb.AddForce(randomDirection * randomSpeed);

    }

    // Update is called once per frame
    void Update()
    {

    }
}
