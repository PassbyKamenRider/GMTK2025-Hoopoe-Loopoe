using UnityEngine;

public class MaskManager : MonoBehaviour
{
    [SerializeField] Animator animator;
    private bool isRed;

    public void UpdateMask(bool hasDanger)
    {
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        bool animFinished = stateInfo.normalizedTime >= 1f;

        if (hasDanger && !isRed && !stateInfo.IsName("fadein") && animFinished)
        {
            animator.Play("fadein", 0, 0f);
            isRed = true;
        }

        else if (!hasDanger && isRed && !stateInfo.IsName("fadeout") && animFinished)
        {
            animator.Play("fadeout", 0, 0f);
            isRed = false;
        }
    }
}
