using UnityEngine;

public class PackageCheckScript : MonoBehaviour
{
    public Transform Target;
    public bool packageHeld;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void CheckPackages()
    {
        gameObject.transform.position = Target.position;
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Package"))
        {
            Debug.Log("packages held");
            packageHeld = true;
        }
    }

    public void PackageReset()
    {
        packageHeld =false;
        gameObject.transform.position = new Vector3(0, 0, 0);
    }
}
