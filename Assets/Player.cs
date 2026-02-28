using UnityEngine;

public class Player : MonoBehaviour
{
    float speed = 5;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        float moveHorizontal = Input.GetAxis("Horizontal");

        Vector3 movement = new Vector3(moveHorizontal, 0.1f);

        transform.Translate(movement * speed * Time.deltaTime);
    }
}
