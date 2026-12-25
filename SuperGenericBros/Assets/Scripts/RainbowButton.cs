using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RainbowButton : MonoBehaviour
{
    public float Speed = 0.5f;
    private TextMeshProUGUI image;

    void Awake()
    {
        image = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        float hue = Mathf.Repeat(Time.unscaledTime * Speed, 1f);
        image.color = Color.HSVToRGB(hue, 0.8f, 1f);
    }
}