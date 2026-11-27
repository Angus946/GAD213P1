using rayzngames;
using UnityEngine;

public class ControlBoostScript : BoostBaseScript
{
    public BicycleVehicle Bike;


    protected override void Start()
    {
        base.Start();
        BoostTime = 6f;
        Bike.slideCoefficient = 1.1f;
        Debug.Log("Control boost ready");
    }
    //doot

    protected override void BoostFunc()
    {
        base.BoostFunc();
        ControlBoostIconImage.color = Color.black;
        Debug.Log("Control boosted");
        
        Bike.slideCoefficient = 11f;
        StartCoroutine("BoostTimer");
    }

    protected override void StopBoost()
    {
        controlBoostScript.enabled = false;
        ControlBoostIcon.gameObject.SetActive(false);
        base.StopBoost();
        Bike.slideCoefficient = 1.1f;
       
    }
}
