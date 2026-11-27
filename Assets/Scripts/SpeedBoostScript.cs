using UnityEngine;

public class SpeedBoostScript : BoostBaseScript
{
    public float boostForce = 20f;

    protected override void Start()
    {
        base.Start();
        BoostTime = -1f;
        Debug.Log("Speed boost ready");
    }
    protected override void BoostFunc()
    {
        base.BoostFunc();
        SpeedBoostIconImage.color = Color.black;
        Debug.Log("Speed boost Activated");
        base.rb.AddForce(rb.transform.forward * boostForce, ForceMode.Impulse);
    }
    protected override void StopBoost()
    {
        SpeedBoostIcon.SetActive(false);
        speedBoostScript.enabled = false;
        base.StopBoost();
    }
}
