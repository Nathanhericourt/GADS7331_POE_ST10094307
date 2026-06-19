using UnityEngine;

public class HintTrigger : MonoBehaviour
{
    public OllamaManager ollamaManager;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasTriggered)
        {
            hasTriggered = true;

            Debug.Log("PLAYER ENTERED HINT ZONE");

            ollamaManager.AskForHint();
        }
    }
}