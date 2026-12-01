using UnityEngine;
using static OVRInput;

public class MoveCube : MonoBehaviour
{
    [SerializeField] private float speed = 1.04f;
    [SerializeField] private Controller controller;
    private Renderer cubeRenderer;

    void Start()
    {
        cubeRenderer = GetComponent<Renderer>();
    }

    void Update()
    {
        Vector2 axis = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick, controller );
        transform.Translate(new Vector3(axis.x,0,axis.y) * speed * Time.deltaTime);
        
        if (OVRInput.Get(OVRInput.Button.One)) transform.Translate(Vector3.up * speed * Time.deltaTime);
        if (OVRInput.Get(OVRInput.Button.Two)) transform.Translate(Vector3.down * speed * Time.deltaTime);

        /*if (OVRInput.Get(OVRInput.Touch.One, controller))
        {
            cubeRenderer.material.color = Color.green;
        }
        else if (OVRInput.Get(OVRInput.NearTouch.Any, controller))
        {
            cubeRenderer.material.color = Color.yellow;
        }
        else
        {
            cubeRenderer.material.color = Color.white;
        }*/

        float triggerPress = OVRInput.Get(OVRInput.Axis1D.PrimaryIndexTrigger, controller);
        cubeRenderer.material.color = Color.Lerp(Color.red, Color.green, triggerPress);
    }
}
