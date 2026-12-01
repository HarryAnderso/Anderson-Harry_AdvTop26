using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

public class TerrainGenerator :  MonoBehaviour 
{

  
    
    
    public float scale = 45.0f;

    public float heightmultiplier = 1.0f;

    public List<GameObject> terraintileList;

    private Terrain terrain;
    private int width;
    private int length;
    public GameObject gridSpawner;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gridSpawner = GameObject.Find("GridSpawner");
        terrain = GetComponent<Terrain>();
        width = gridSpawner.GetComponent<GridSpawner>().width;
        length = gridSpawner.GetComponent<GridSpawner>().length;

        //GenerateTerrain();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            
            GenerateTerrain();  
        }

        if (terraintileList.Count == 0)
        {
            //Debug.Log(gridSpawner.GetComponent<GridSpawner>().tileList.Count);
            terraintileList = gridSpawner.GetComponent<GridSpawner>().tileList;
        }
    }

    void GenerateTerrain()
    {
        //Debug.Log("f");
        float[,] heights = new float[width, length];

        if(terraintileList.Count == 0)
        {
            Debug.Log("Fuck");
        }
        foreach (GameObject tile in terraintileList)
        {
            Debug.Log("f");
            //float xCoord = (tile.transform.position.x + perlinOffset) / scale;
            //float zCoord = (tile.transform.position.z + perlinOffset) / scale;
            float xCoord = tile.transform.position.x;
            float zCoord = tile.transform.position.z;
            Debug.Log(xCoord + " " + zCoord);
            //float sample = noise.snoise(new float2(xCoord, zCoord));
            float sample = Mathf.PerlinNoise(xCoord, zCoord);
            //int2 currentlocation = new int2((int)xCoord, (int)zCoord);
            heights[(int)xCoord, (int)zCoord] = sample * heightmultiplier;
        }
        

        terrain.terrainData.SetHeights(0, 0, heights);
    }
}
