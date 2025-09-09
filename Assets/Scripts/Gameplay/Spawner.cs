using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject starPrefab;
    public GameObject meteorPrefab;

    [Header("Ritmo")]
    public float spawnInterval = 1f;
    public float spawnOffsetY = 1f;     // quanto acima do topo visível
    public float edgeMarginX = 0.5f;    // margem interna nas bordas

    [Header("Probabilidade")]
    [Range(0f, 1f)]
    public float meteorChance = 0.40f;  // 40% meteoros, 60% estrelas

    float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnOne();
        }
    }

    void SpawnOne()
    {
        Camera cam = Camera.main;
        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;

        float left = cam.transform.position.x - halfW + edgeMarginX;
        float right = cam.transform.position.x + halfW - edgeMarginX;
        float x = Random.Range(left, right);
        float y = cam.transform.position.y + halfH + spawnOffsetY; // sempre acima do topo

        bool spawnMeteor = Random.value < meteorChance;
        Instantiate(spawnMeteor ? meteorPrefab : starPrefab, new Vector3(x, y, 0f), Quaternion.identity);
    }
}