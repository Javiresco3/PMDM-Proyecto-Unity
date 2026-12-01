using TMPro;
using UnityEngine;

public class FloatingText : MonoBehaviour
{
    [Header("Componentes")]
    [SerializeField] private TMP_Text labelText;

    [Header("Animación")]
    [SerializeField] private float floatSpeed = 1.1f;
    [SerializeField] private float lifetime = 0.9f;

    private float elapsedTime = 0f;
    private Color baseColor = Color.white;

    private void Update()
    {
        elapsedTime += Time.deltaTime;
        transform.position += Vector3.up * (floatSpeed * Time.deltaTime);

        if (labelText != null && lifetime > 0f)
        {
            float normalizedTime = Mathf.Clamp01(elapsedTime / lifetime);
            Color fadedColor = baseColor;
            fadedColor.a = 1f - normalizedTime;
            labelText.color = fadedColor;
        }

        if (elapsedTime >= lifetime)
        {
            Destroy(gameObject);
        }
    }

    public void Initialize(string message, Color textColor)
    {
        baseColor = textColor;

        if (labelText != null)
        {
            labelText.text = message;
            labelText.color = baseColor;
        }
    }
}