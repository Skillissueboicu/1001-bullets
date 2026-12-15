using UnityEngine;

public class pillar : MonoBehaviour
{
    [SerializeField] private float warning = 5f;
    [SerializeField] private float timeWhenWeNextDoSomething=5f;
    [SerializeField]
    private playermovescript playermovescript;
    [SerializeField] private int Demage = 1;
    void Start()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playermovescript.PlayerHp -= Demage;
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (timeWhenWeNextDoSomething <= Time.time)
        {
            //Do something here

            timeWhenWeNextDoSomething = Time.time + timeBetweenDoingSomething;
        }




    }
}
