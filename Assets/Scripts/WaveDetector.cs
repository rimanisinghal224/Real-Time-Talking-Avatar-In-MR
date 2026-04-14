using UnityEngine;

public class WaveDetector : MonoBehaviour
{
    public Transform rightHand;
    public Animator animator;

    float lastX;

    void Update()
    {
        float currentX = rightHand.position.x;
        float movement = Mathf.Abs(currentX - lastX);

        Debug.Log("Movement: " + movement);

        if (movement > 0.05f)
        {
            Debug.Log("WAVE TRIGGERED");
            animator.SetTrigger("Wave");
        }

        lastX = currentX;
    }
}