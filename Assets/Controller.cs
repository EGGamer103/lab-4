using UnityEngine;
using DitzelGames.FastIK;

public class Controller : MonoBehaviour
{
    Animator animator;
    [SerializeField]
    FastIKFabric ik;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            animator.SetLayerWeight(1, 1f);
            animator.SetFloat("Blend", 0f);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            animator.SetLayerWeight(1, 1f);
            animator.SetFloat("Blend", 0.5f);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            animator.SetLayerWeight(1, 1f);
            animator.SetFloat("Blend", 1f);
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            animator.SetLayerWeight(1, 1f);
        }
    }
}
