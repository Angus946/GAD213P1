using UnityEngine;

public class JumpBoostScript :  BoostBaseScript
{
    public float boostForce = 20f;

    protected override void Start()
    {
        base.Start();
        BoostTime = -1;
        Debug.Log("jump boost ready");
    }
    protected override void BoostFunc()
    {
        base.BoostFunc();
        JumpBoostIconImage.color = Color.black;
        Debug.Log("Speed boost Activated");
        base.rb.AddForce(Vector3.up * boostForce, ForceMode.Impulse);
    }
    protected override void StopBoost()
    {
        JumpBoostIcon.SetActive(false);
        jumpBoostScript.enabled = false;
        base.StopBoost();
    }

}
