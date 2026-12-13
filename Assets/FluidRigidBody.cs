using System.Collections.Generic;
using UnityEngine;

public class FluidRigidBody : MonoBehaviour
{
    public Rigidbody2D Rigidbody2D;

    public List<Transform> SamplePoints = new List<Transform>();
    
    void OnEnable()
    {
        Rigidbody2D = GetComponent<Rigidbody2D>();
        Main.GetInstance().SubscribeFluidRigidBody(this);

        if (SamplePoints.Count == 0)
        {
            SamplePoints.Add(this.transform);
        }
    }
}
