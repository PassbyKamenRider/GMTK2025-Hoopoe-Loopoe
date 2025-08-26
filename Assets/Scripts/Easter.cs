using UnityEngine;

public class Easter : MonoBehaviour
{
    [Header("Timing & Chance")]
    [SerializeField] float interval = 15f;

    [Header("UFO Settings")]
    [SerializeField] Animator ufoAnimator;

    [Header("Rainbow Settings")]
    [SerializeField] Transform rainbow;
    [SerializeField] Animator rainbowAnimator;
    [SerializeField] Vector3[] rainbowPositions;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer = 0f;
            TryTriggerEasterEgg();
        }
    }

    void TryTriggerEasterEgg()
    {
        int eggType = Random.Range(0, 2);

        if (eggType == 0)
        {
            ufoAnimator.Play("ufo_in", 0, 0f);
        }
        else
        {
            Vector3 pos = rainbowPositions[Random.Range(0, rainbowPositions.Length)];
            rainbow.position = pos;
            rainbowAnimator.Play("rainbow_in", 0, 0f);
        }
    }
}
