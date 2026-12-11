using System;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using Unity.Mathematics;
public class PerlinGenerator : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public enum Environment
    {
        Level_hot,
        Level_normal,
        Level_cold,
        Mountain_hot,
        Mountain_normal,
        Mountain_cold,
        Sea,

        Tundra,
        Taiga,
        Temperate_Forest,
        Temperate_Grassland,
        Temperate_Desert,
        Hot_Forest,
        Hot_Grassland,
        Hot_Desert,

        Mountain,
    }

   public  enum SubEnviorment
    {
        Arctic,
        Subarctic,
        Temperate,
        Tropical,
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Material[] materials;

    [SerializeField]
    private TMP_Text tooltip;
    
    int details = 0;
    [Header("Perlin Noise Settings")]
    [SerializeField]
    private float xPos;
    [SerializeField]
    private float zPos;
    [SerializeField]
    public float heightP;
    [SerializeField]
    private float tempP;
    [SerializeField]
    private float fertP;
    [SerializeField]
    private float moistureP;
    [SerializeField]
    public float textTimer ;
    [SerializeField]
     Boolean textActive = false;

    public float perlinseed = 0f;
    public float perlinLandScale = 10.0f;
    public float perlinTempScale = 10.0f;

    public float perlinMoistScale = 10.0f;


    [Header("Environment Paramaters")]
    [SerializeField]
    Environment localenvironment;
    SubEnviorment localsubenviorment;
    public float MountainCutoff = 0.5f;
    public float SeaCutoff = 0.4f;
    public float hotCutoff = 0.5f;
    public float coldCutoff = 0.4f;

    public float arcticCutoff = .25f;
    public float subarcticCutoff = .5f;
    public float temperateCutoff = .75f;

    public float forestCutoff = .33f;
    public float grasslandCutoff = .67f;

    public AnimationCurve MountainCurve;
    public AnimationCurve landCurve;




    void Start()
    {
        

        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas != null)
        {
            tooltip = canvas.GetComponentInChildren<TMP_Text>();
        }
        else
        {
            Debug.LogError("Canvas not found in the scene.");
        }

        
       

        Initalize();



        if (heightP < SeaCutoff)
        {

            details = 0;
            localenvironment = Environment.Sea;

        }
        else if (heightP < MountainCutoff)
        {
            details = 10;

            //Vector3 scaleChange = new Vector3(1, (3f*heightP), 1);
            float heightlerp = Mathf.Lerp(0f, 1f, heightP);
            //heightCurve.Evaluate(heightlerp);
            float newlerp = landCurve.Evaluate(heightlerp);
            Vector3 scaleChange = new Vector3(1, newlerp, 1);
            transform.localScale = scaleChange;
            transform.position = new Vector3(transform.position.x, transform.position.y + .25f + (heightP * 0.5f), transform.position.z);
 
           
            SetEnvironment();

            SetSubEnviorment();
            SetEnviorment2();
        }
        else
        {
            details = 20;
            float heightlerp = Mathf.Lerp(0f, 1f, heightP);
            
            float newlerp = MountainCurve.Evaluate(heightlerp);
            //Debug.Log(heightlerp + " " + newlerp);
            Vector3 scaleChange = new Vector3(1, newlerp, 1);

            transform.localScale = scaleChange;
            transform.position = new Vector3(transform.position.x, transform.position.y +.5f + (heightP * 0.5f), transform.position.z);

           
            SetEnvironment();

            localenvironment = Environment.Mountain;
        }


        switch(localenvironment)
        {
            //case Environment.Sea:
            //    GetComponent<MeshRenderer>().material = materials[0]; break;
            //case Environment.Level_cold:
            //    GetComponent<MeshRenderer>().material = materials[2]; break;
            //case Environment.Level_normal:
            //    GetComponent<MeshRenderer>().material = materials[1]; break;
            //case Environment.Level_hot:
            //    GetComponent<MeshRenderer>().material = materials[3]; break;
            //case Environment.Mountain_cold:
            //    GetComponent<MeshRenderer>().material = materials[6]; break;
            //case Environment.Mountain:
            //    GetComponent<MeshRenderer>().material = materials[4]; break;
            //case Environment.Mountain_hot:
            //    GetComponent<MeshRenderer>().material = materials[5]; break;
            case Environment.Mountain:
                GetComponent<MeshRenderer>().material = materials[0]; break;
            case Environment.Tundra:
                GetComponent<MeshRenderer>().material = materials[2]; break;
            case Environment.Taiga:
                GetComponent<MeshRenderer>().material = materials[3]; break;
            case Environment.Temperate_Desert:
                GetComponent<MeshRenderer>().material = materials[6]; break;
            case Environment.Temperate_Forest:
                GetComponent<MeshRenderer>().material = materials[4]; break;
            case Environment.Temperate_Grassland:
                GetComponent<MeshRenderer>().material = materials[5]; break;
            case Environment.Hot_Desert:
                GetComponent<MeshRenderer>().material = materials[9]; break;
            case Environment.Hot_Forest:
                GetComponent<MeshRenderer>().material = materials[7]; break;
            case Environment.Hot_Grassland:
                GetComponent<MeshRenderer>().material = materials[8]; break;
            case Environment.Sea:
                GetComponent<MeshRenderer>().material = materials[1]; break;





        }



    }

    public void Update()
    {
        if (textActive) {textTimer += Time.deltaTime; }

        if (textTimer >= .5f)
        {
            textActive = false;
            //tooltip.text = "";
            textTimer = 0f;
            ToolTipTextChange();
        }
    }
   

    

    

    public void SetEnvironment()
    {
        if(tempP<coldCutoff)
        {
            if(heightP < MountainCutoff)
            {
                localenvironment = Environment.Level_cold;
                details += 1;
            }
            else if (heightP > MountainCutoff)
            {
                localenvironment = Environment.Mountain_cold;
                details += 2;
            }
        }
        else if (tempP < hotCutoff)
        {
            if (heightP < MountainCutoff)
            {
                localenvironment = Environment.Level_normal;
                details += 1;
            }
            else if (heightP > MountainCutoff)
            {
                localenvironment = Environment.Mountain_normal;
                details += 2;
            }
        }
        else
        {
            if (heightP < MountainCutoff)
            {
                localenvironment = Environment.Level_hot;
                details += 1;
            }
            else if (heightP > MountainCutoff)
            {
                localenvironment = Environment.Mountain_hot;
                details += 2;
            }
        }
    }


    public void OnPointerEnter(PointerEventData pointerEventData)
    {
       
        textActive = true;
    }

    public void OnPointerExit(PointerEventData pointerEventData)
    {
        tooltip.text = "";
    }

    public void ToolTipTextChange()
    {
        tooltip.text = "Height: " + transform.localScale.y.ToString("F2") + "(" + heightP.ToString("F2") + ")" + "\n" + "Temperature: " + tempP.ToString("F2") + "\n" + "Fertility: " + fertP.ToString("F2") + "\n" + "Moisture: " + moistureP.ToString("F2");
    }

    public void Initalize()
    {
        xPos = transform.position.x + .1f;
        zPos = transform.position.z + .1f;

        //heightP = Mathf.PerlinNoise((xPos + perlinseed) / perlinScale, (zPos + perlinseed)/ perlinScale);
        //tempP = Mathf.PerlinNoise((xPos + 1000f + perlinseed)/ perlinScale, (zPos + 1000f + perlinseed)/ perlinScale );
        //fertP = Mathf.PerlinNoise((xPos + 500f + perlinseed)/perlinScale, (zPos + 500f + perlinseed)/perlinScale);
        //moistureP = Mathf.PerlinNoise((xPos + 2000f + perlinseed)/perlinScale, (zPos + 2000f + perlinseed)/perlinScale);

        heightP = SimplexEQ(0f, perlinLandScale);
        tempP = SimplexEQ(1000f, perlinTempScale);
        fertP = SimplexEQ(500f, 1);
        moistureP = SimplexEQ(2000f, perlinMoistScale);


    }

    public float SimplexEQ(float offset, float scale)
    {
        float2 pos = new float2((xPos + perlinseed+ offset) / scale, (zPos + perlinseed + offset) / scale);
        float tempsimplex = noise.snoise(pos);
        tempsimplex = (tempsimplex + 1) / 2;
        return tempsimplex;
    }


     void SetSubEnviorment()
     {
            if(tempP < arcticCutoff)
            {
                localsubenviorment = SubEnviorment.Arctic;
            }
            else if (tempP < subarcticCutoff)
            {
                localsubenviorment = SubEnviorment.Subarctic;
            }
            else if (tempP < temperateCutoff)
            {
                localsubenviorment = SubEnviorment.Temperate;
            }
            else
            {
                localsubenviorment = SubEnviorment.Tropical;
            }
     }

    void SetEnviorment2()
    {
        switch(localsubenviorment)
        {
            case SubEnviorment.Arctic:
                localenvironment = Environment.Tundra; break;
            case SubEnviorment.Subarctic:
                localenvironment = Environment.Taiga; break;
            case SubEnviorment.Temperate:
                if (moistureP > forestCutoff) localenvironment = Environment.Temperate_Forest;
                else if (moistureP > grasslandCutoff) localenvironment = Environment.Temperate_Grassland;
                else localenvironment = Environment.Temperate_Desert; break;
            case SubEnviorment.Tropical:
                if (moistureP > forestCutoff) localenvironment = Environment.Hot_Forest;
                else if (moistureP > grasslandCutoff) localenvironment = Environment.Hot_Grassland;
                else localenvironment = Environment.Hot_Desert; break;

        }
    }

}
