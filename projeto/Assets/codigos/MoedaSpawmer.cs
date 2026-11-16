using System.Collections;
using UnityEngine;

public class MoedaSpawner : MonoBehaviour
{
    public GameObject moedaPrefab;
    public float intervalo = 3f;
    public Vector2 areaSpawnXZ = new Vector2(8f, 8f);

    private void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(intervalo);
            Vector3 pos = new Vector3(
                Random.Range(-areaSpawnXZ.x, areaSpawnXZ.x),
                1f,
                Random.Range(-areaSpawnXZ.y, areaSpawnXZ.y)
            );
            Instantiate(moedaPrefab, pos, Quaternion.identity);
        }
    }
}