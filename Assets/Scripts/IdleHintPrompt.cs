using UnityEngine;
using TMPro;

public class IdleHintPrompt : MonoBehaviour
{
    public TextMeshProUGUI nudgeText;
    public float idleTimeThreshold = 10f;

    private Vector3 lastPosition;
    private float idleTimer = 0f;
    private bool nudgeShown = false;

    void Start()
    {
        lastPosition = transform.position;
    }

    void Update()
    {
        if (nudgeShown) return;

        if (Vector3.Distance(transform.position, lastPosition) > 0.1f)
        {
            idleTimer = 0f;
            lastPosition = transform.position;
        }
        else
        {
            idleTimer += Time.deltaTime;
        }

        if (idleTimer >= idleTimeThreshold)
        {
            nudgeText.gameObject.SetActive(true);
            nudgeShown = true;
        }
    }

    public void HideNudge()
    {
        nudgeText.gameObject.SetActive(false);
    }
}