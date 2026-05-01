using UnityEngine;

public class Enemybullet : MonoBehaviour
{
    float x = 0.0f;
    float y = -6.0f;
    float speed = 10.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        y -= speed * Time.deltaTime;

        if(y < -5.0f)
        {
            x = Random.Range(-3.5f, 3.5f);
            y = 12.0f;
            speed = Random.Range(5.0f, 10.0f);
        }

        transform.localPosition = new Vector3(x, y, 0);
    }
}
