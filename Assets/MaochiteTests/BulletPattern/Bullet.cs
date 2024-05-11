using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private bool initialised = false;
    private float speed;
    private Vector3 direction;

    public void Initialise(float speed, Vector2 direction)
    {
        this.speed = speed;
        this.direction = new Vector3(direction.x, 0, direction.y);
        initialised = true;
    }

    void Update()
    {
        if (!initialised)
        {
            return;
        }

        transform.position += direction * speed * Time.deltaTime;
    }
}
