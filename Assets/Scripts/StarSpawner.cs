using UnityEngine;

public class StarSpawner : MonoBehaviour
{
    [Header("量産する星の設定")]
    [SerializeField]
    private GameObject _starPrefab;
    [SerializeField]
    private int _starSpawnLimit = 5;

    [Header("星の出現範囲の設定")]
    [SerializeField]
    private float _spawnAreaMinX = -9f;
    [SerializeField]
    private float _spawnAreaMaxX = 9f;
    [SerializeField]
    private float _spawnAreaMinY = -5f;
    [SerializeField]
    private float _spawnAreaMaxY = 5f;
    
    //テスト用
    private void Start()
    {
        SpawnStars();
    }

    public void SpawnStars()
    {
        for (int i = 0; i < _starSpawnLimit; i++)
        {
            float randomX = Random.Range(_spawnAreaMinX, _spawnAreaMaxX);
            float randomY = Random.Range(_spawnAreaMinY, _spawnAreaMaxY);
            Vector3 spawnPosition = new Vector3(randomX, randomY, 0f);
            Instantiate(_starPrefab, spawnPosition, Quaternion.identity).transform.parent = this.transform;

        }
    }
}
