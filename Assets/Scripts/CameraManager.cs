
using System;
using System.Collections;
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

    private Coroutine blinkCoroutine;

    private void Awake()
    {
        character = GameObject.FindGameObjectWithTag("Player");
        healthManager = character.GetComponent<HealthManager>();

        volume.profile.TryGet(out vignette);



        vignette.intensity.value = 0f;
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
        if (healthPercentage <= 0.5f)
        {
            if (blinkCoroutine == null)
                blinkCoroutine = StartCoroutine(BlinkVignette());
        }
        else
        {
            if (blinkCoroutine != null)
            {
                StopCoroutine(blinkCoroutine);
                blinkCoroutine = null;
            }

            vignette.intensity.value = 0f;
        }

    }

    private IEnumerator BlinkVignette()
    {
        while(healthPercentage <= 0.5f)
        {
            float damage = 1f - (healthPercentage / 0.5f);
            float currentBlinkSpeed = Mathf.Lerp(1f, 4f, damage);
            float blink = Mathf.PingPong(Time.time * currentBlinkSpeed, 1f);
            float currentMaxIntensity = Mathf.Lerp(minIntensity, maxIntensity, damage);
            vignette.intensity.value = Mathf.Lerp(minIntensity, currentMaxIntensity, blink);
            yield return null;
        }
        blinkCoroutine = null;

    }


}
