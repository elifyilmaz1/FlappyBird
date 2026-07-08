using UnityEngine;

public class SpawnController : MonoBehaviour
{
    public GameObject PipePrefab;
    public float minY;
    public float maxY;
    public float X;
    public float interval;
    public void Start()
    {
        InvokeRepeating("Spawn", interval, interval);
    }

    private void Spawn()
    {
        GameObject instance = Instantiate(PipePrefab);
        instance.transform.position = new Vector2(X, Random.Range(minY, maxY));
        instance.transform.SetParent(transform);
    }
}