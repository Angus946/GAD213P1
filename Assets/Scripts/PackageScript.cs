using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class PackageScript : MonoBehaviour
{
    public List<GameObject> l_Packages = new List<GameObject>();
    private int num_InitialPackages = 4;
    public GameObject pref_Package;

    private Vector3 spawnPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < num_InitialPackages; i++)
        {
            if (i == 0)
            {
                spawnPos = new Vector3(.33f, 21.8f, .66f);
            }
            else if (i == 1)
            {
                spawnPos = new Vector3(-.33f, 21.8f, .66f);
            }
            else if(i == 2)
            {
                spawnPos = new Vector3(.33f, 21.8f, 1.33f);
            }
            else if (i == 3)
            {
                spawnPos = new Vector3(-.33f, 21.8f, 1.33f);
            }
            PackageSpawn();
            
            
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void PackageSpawn()
    {
        // reset
        float posX = Random.Range(-33,33);
        posX = posX / 100;
        Debug.Log(posX + "X pos");
        float posZ = Random.Range(66, 133);
        posZ = posZ / 100;
        Debug.Log(posZ + "Z pos");
        GameObject obj_Package = Instantiate(pref_Package, spawnPos, Quaternion.identity);
        l_Packages.Add(obj_Package);
    }

    public void PackageDespawn()
    {
        Destroy(l_Packages[l_Packages.Count -1]);
        l_Packages.RemoveAt(l_Packages.Count -1);
    }

    
}
