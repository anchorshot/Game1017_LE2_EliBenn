using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float killheight = -10f;

    [SerializeField] private float velocity = 10f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

    }


    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(velocity, rb.linearVelocity.y);
        if(transform.position.y < killheight)
        {
            GameManagerSingleton.Instance.GameOver();
        }
    }
}
