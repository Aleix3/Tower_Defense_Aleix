using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public Transform target;
    public float speed;
    public int damage = 10;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (target == null)
            return;
        Vector3 direction = target.position - transform.position; 

        transform.position += direction.normalized * speed * Time.deltaTime;

        transform.rotation = Quaternion.LookRotation(direction);


    }

    private void OnTriggerEnter(Collider other)
    {
        if (target == null)
            return;
        if (other.gameObject.CompareTag("MainTower"))
        {
            other.gameObject.GetComponent<MainTower>().GetDamage(damage);
            Destroy(gameObject);
        }
    }

    

    
}
