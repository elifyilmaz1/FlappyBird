using UnityEngine;

public class PipeController : MonoBehaviour
{
    public float speed ;

    public float lifeTime;

    public void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;

            Destroy(gameObject, lifeTime);
        
    }
}