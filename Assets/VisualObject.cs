using UnityEngine;

public class VisualObject : MonoBehaviour
{
    public GameObject VirtualObject;
    public MeshFilter VirtualQuad;
    
    public MeshFilter VisualQuad;

    // Update is called once per frame
    void Update()
    {
        var virtualPos = Main.WorldPointToGridSpace(VirtualObject.transform.position, VirtualQuad, Main.GetGridSize());
        var visualPos = Main.GridPointToWorldSpace(virtualPos, VisualQuad, Main.GetGridSize());
        this.transform.position = visualPos;
        
        this.transform.rotation = VirtualObject.transform.rotation;
    }
}
