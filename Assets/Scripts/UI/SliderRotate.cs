using UnityEngine;
using UnityEngine.UI;

public class SliderRotate : MonoBehaviour
{
    // [SerializeField] float minAngle = -15f;
    // [SerializeField] float maxAngle = 15f;
    private Slider slider;
    // private RectTransform rect;

    void Start()
    {
        slider = GetComponent<Slider>();
        // rect = GetComponent<RectTransform>();
    }

    public void UpdateSlider(float val)
    {
        slider.value = val / 100f;

        // float t = (slider.value - slider.minValue) / (slider.maxValue - slider.minValue);

        // float angle = Mathf.Lerp(minAngle, maxAngle, t);

        // rect.localRotation = Quaternion.Euler(0f, 0f, -angle);
    }
}
