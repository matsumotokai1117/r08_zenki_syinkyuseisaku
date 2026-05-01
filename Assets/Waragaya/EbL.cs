using UnityEngine;

public class EbL : MonoBehaviour
{
    float x = -5.0f;
    float y = 6.0f;
    float speed = 10.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        x -= speed * Time.deltaTime;

        if (x < -4.0f)
        {
            x = 6.0f;
            y = Random.Range(-5.0f, 5.0f);
            speed = Random.Range(5.0f, 10.0f);
        }

        transform.localPosition = new Vector3(x, y, 0);
    }
}
