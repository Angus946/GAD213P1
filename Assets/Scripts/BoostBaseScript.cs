using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class BoostBaseScript : MonoBehaviour
{
   

    protected bool boostActive = false;
    protected bool boostDisabled = false;
    protected float BoostTime;
    protected Rigidbody rb;

    public PickBoostScript boostScript;
    public SpeedBoostScript speedBoostScript;
    public JumpBoostScript jumpBoostScript;
    public ControlBoostScript controlBoostScript;
    public TMP_Text TextBox;
    public GameObject SpeedBoostIcon;
    public GameObject JumpBoostIcon;
    public GameObject ControlBoostIcon;
    public Image SpeedBoostIconImage;
    public Image JumpBoostIconImage;
    public Image ControlBoostIconImage;

    public InputActionReference Boost;
    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        rb = GetComponent<Rigidbody>();

    }

    private void OnEnable()
    {
        Boost.action.started += BoostInput;
    }
    private void OnDisable()
    {
        Boost.action.started -= BoostInput;
    }

    // Update is called once per frame
    protected virtual void Update()
    {

    }

    protected void BoostInput(InputAction.CallbackContext obj)
    {
        BoostTestFunc();
    }

    protected virtual void BoostTestFunc()
    {
        if (boostScript.boostHeld)
        {
            boostActive = true;
            Debug.Log("Boost Activated");
            BoostFunc();
            if (BoostTime > 0)
            {
                StartCoroutine("BoostTimer");
            }
            else if (BoostTime < 0)
            {
                StopBoost();
            }
            
        }
        else
        {
            Debug.Log("no Boost :(");
        }
       
    }

    protected virtual void BoostFunc()
    {
        
        
       
    }

    protected IEnumerator BoostTimer()
    {
        yield return new WaitForSeconds(BoostTime);
        StopBoost();
    }
    protected virtual void StopBoost()
    {
        boostActive = false;
        boostScript.boostHeld = false;
        Debug.Log("Boost Stopped");
        SpeedBoostIconImage.color = Color.white;
        JumpBoostIconImage.color = Color.white;
        ControlBoostIconImage.color = Color.white;
        TextBox.text = "Boost Available: none";
        
    }

}
