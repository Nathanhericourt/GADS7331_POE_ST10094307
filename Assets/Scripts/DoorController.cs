using UnityEngine;

public class DoorController : MonoBehaviour
{
    public PressurePlate plate1;
    public PressurePlate plate2;

    private bool opened = false;

    void Update()
    {
        if (plate1.isActivated && plate2.isActivated && !opened)
        {
            Debug.Log("OPENING DOOR");
            opened = true;
            transform.position += new Vector3(0, 10, 0);
        }
    }
}
