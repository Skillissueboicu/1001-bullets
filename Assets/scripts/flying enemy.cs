using Unity.VisualScripting;
using UnityEngine;

public class flyingenemy : MonoBehaviour
{
[SerializeField]
private playermovescript playermovescript;
Rigidbody2D Rb ;
[SerializeField] private int EnemyHp = 1;
[SerializeField] private int Demage = 1;
[SerializeField] private int direction = 1;
[SerializeField] private float Speed = 9;
    void Start()
    {
        Rb = GetComponent<Rigidbody2D>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playermovescript.PlayerHp -= Demage;
            Destroy(gameObject);
        }
    }
    // Update is called once per frame
    void Update()
    {
        Vector2 retning = new Vector2(0, 0);
        retning *= Speed;
        if (direction == 1)
        {
            retning += new Vector2(-3f, 0f);
        }
        else
        {
            retning += new Vector2(3f, 0f);
        }
        Rb.linearVelocity = retning;
    }
}
