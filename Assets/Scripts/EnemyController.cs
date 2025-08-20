using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyController : MonoBehaviour
{
    private float speed = 3f;
    public Vector3[] positions;
    private int index;
    private SpriteRenderer sprite;

    // Start is called before the first frame update
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, positions[index], speed * Time.deltaTime);

        if (transform.position == positions[index])
        {
            if (index < positions.Length - 1)
            {
                index++;
                sprite.flipX = false;
            }
            else
            {
                index = 0;
                sprite.flipX = true;
            }
        }
    }
}
