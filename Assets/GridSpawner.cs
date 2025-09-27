using UnityEngine;

public class GridSpawner : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject prefabToSpawn;
    public int rows = 3;
    public int columns = 5;
    public float spacing = 2.5f;
    public float spawnHeight = 0f;
    public bool centerGrid = true;

    private GameObject[,] spawnedGrid;


    void Start()
    {
        SpawnGrid();
    }

    void SpawnGrid()
    {
        if (prefabToSpawn == null)
        {

        }

        spawnedGrid = new GameObject[rows, columns];


        Vector3 startPos = transform.position;
        if (centerGrid)
        {
            startPos.x -= (columns - 1) * spacing * 0.5f;
            startPos.z -= (rows - 1) * spacing * 0.5f;
        }
        startPos.y = spawnHeight;

        GameObject gridContainer = null;
        gridContainer = new GameObject("Grid_" + prefabToSpawn.name);
        gridContainer.transform.parent = transform;

        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < columns; j++) {
                Vector3 spawnPos = startPos;
                spawnPos.x += (i - (rows / 2.0f)) * spacing;
                spawnPos.z += j * spacing;

                GameObject spawned = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);


                spawned.name = $"{prefabToSpawn.name}_{i}_{j}";

                spawned.transform.parent = gridContainer.transform;

                spawnedGrid[i, j] = spawned;
            }
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
