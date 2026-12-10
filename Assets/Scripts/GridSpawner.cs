using UnityEngine;
using System.Collections.Generic;
using UnityEditor.ShaderGraph.Internal;

public class GridSpawner : MonoBehaviour
{
     public GameObject TileFab;
    [Header("Grid Size Input")]
    public int width = 10;
    public int length = 10;
    [Header("Perlin Parameters")]
    public float perlinLandScale = 10.0f;
    public float perlinTempScale = 10.0f;
    public float perlinMoistScale = 10.0f;
    public float perlinOffset = 0.0f;
    public float MountainCutoff = 0.5f;
    public float SeaCutoff = 0.4f;
    public float hotCutoff = 0.5f;
    public float coldCutoff = 0.4f;

    public float arcticCutoff = .25f;
    public float subarcticCutoff = .5f;
    public float temperateCutoff = .75f;

    public float forestCutoff = .33f;
    public float grasslandCutoff = .67f;

    private float highest =0;
    private float lowest =1;
    private float temp;
    public AnimationCurve MountainCurve;
    public AnimationCurve landCurve;

    public List<GameObject> tileList;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Generate();

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            foreach(GameObject tile in tileList)
            {
                Destroy(tile);
            }
            tileList.Clear();
            Generate();

            
        }

        if (Input.GetKeyDown(KeyCode.A)) Analyize();
    }

    public void Generate()
    {
        for (int i = 0; i < length; i++)
        {
            for (int j = 0; j < width; j++)
            {
                //Instantiate(TileFab, new Vector3(j, 0, i), Quaternion.identity);
                GameObject newtile = Instantiate(TileFab, new Vector3(j, 0, i), Quaternion.identity);
                tileList.Add(newtile);
                newtile.GetComponent<PerlinGenerator>().perlinseed = perlinOffset;
                newtile.GetComponent<PerlinGenerator>().perlinLandScale = perlinLandScale;
                newtile.GetComponent<PerlinGenerator>().perlinTempScale = perlinTempScale;
                newtile.GetComponent<PerlinGenerator>().MountainCutoff = MountainCutoff;
                newtile.GetComponent<PerlinGenerator>().SeaCutoff = SeaCutoff;
                newtile.GetComponent<PerlinGenerator>().hotCutoff = hotCutoff;
                newtile.GetComponent<PerlinGenerator>().coldCutoff = coldCutoff;
                newtile.GetComponent<PerlinGenerator>().MountainCurve = MountainCurve;
                newtile.GetComponent<PerlinGenerator>().landCurve = landCurve;
                newtile.GetComponent<PerlinGenerator>().arcticCutoff = arcticCutoff;
                newtile.GetComponent<PerlinGenerator>().subarcticCutoff = subarcticCutoff;
                newtile.GetComponent<PerlinGenerator>().temperateCutoff = temperateCutoff;
                newtile.GetComponent<PerlinGenerator>().forestCutoff = forestCutoff;
                newtile.GetComponent<PerlinGenerator>().grasslandCutoff = grasslandCutoff;
                newtile.GetComponent<PerlinGenerator>().perlinMoistScale = perlinMoistScale;


            }
        }
    }

    public void Analyize()
    {
        foreach (GameObject tile in tileList)
        {
            temp = tile.GetComponent<PerlinGenerator>().heightP; 

            if (temp > highest)
            {
                highest = temp;
            }

            if (temp < lowest)
            {
                lowest = temp;
            }
        }

        Debug.Log("Highest: " + highest + ", Lowest: " + lowest);
    }
}
