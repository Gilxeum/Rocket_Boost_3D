
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class CameraManager : MonoBehaviour
{
    [SerializeField] private Volume volume;

    [Header("Blink Settings")]
    [SerializeField] private float minIntensity = 0.4f;
    [SerializeField] private float maxIntensity = 0.8f;
    [SerializeField] private float blinkSpeed = 1f;

    private GameObject character;
    private HealthManager healthManager;
    private Vignette vignette;

    private float healthPercentage = 1f;

    private void Awake()
    {
        character = GameObject.FindGameObjectWithTag("Player");
        healthManager = character.GetComponent<HealthManager>();

        volume.profile.TryGet(out vignette);



        vignette.intensity.value = 1f;
        vignette.color.value = Color.red;
    }

    private void OnEnable()
    {
        healthManager.OnHealthChanged += UpdateCamera;
    }

    private void OnDisable()
    {
        healthManager.OnHealthChanged -= UpdateCamera;
    }

    private void UpdateCamera(int newHealth)
    {
        healthPercentage = Mathf.Clamp01(newHealth / 100f);
    }

    private void Update()
    {
        if (healthPercentage > 0.5f)
        {
            vignette.intensity.value = 0f;
            return;
        }

        Debug.Log("Health Percentage: " + healthPercentage);

        // Cuanto menos vida, mayor intensidad mínima
        float damage = 1f - (healthPercentage / 0.5f);

        // Cuanto menos vida, más rápido parpadea
        float currentBlinkSpeed = Mathf.Lerp(1f, 4f, damage);

        // Oscilación entre 0 y 1
        float blink = Mathf.PingPong(
            Time.time * currentBlinkSpeed,
            1f
        );

        // Intensidad progresiva según la vida
        float currentMaxIntensity = Mathf.Lerp(
            minIntensity,
            maxIntensity,
            damage
        );

        vignette.intensity.value = Mathf.Lerp(
            minIntensity,
            currentMaxIntensity,
            blink
        );
    }
}
