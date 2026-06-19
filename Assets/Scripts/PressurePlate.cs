using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    public bool isActivated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PuzzleCube"))
        {
            Debug.Log("Plate Activated");

            isActivated = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("PuzzleCube"))
        {
            Debug.Log("Plate Deactivated");

            isActivated = false;
        }
    }
}