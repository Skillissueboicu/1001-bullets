using UnityEngine;

public class bullet : MonoBehaviour
    
{
    [SerializeField] private int Bulletdemage = 1;
    private playermovescript playermovescript;
    Rigidbody2D Rb;


    void Start()
    {

        Rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
