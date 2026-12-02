using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CollisionManager : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioClip explosionAudioClip;
    [SerializeField] private AudioClip landingAudioClip;
    [SerializeField] private AudioClip collisionAudioClip;

    [Header("Particle Systems")]

    [SerializeField] private ParticleSystem explosionParticleSystem;
    [SerializeField] private ParticleSystem landingParticleSystem;

    [SerializeField]
    private Image characterPortrait;

    [Header("Audio Settings")]
    [SerializeField] private AudioSource effectsAudioSource;
    [SerializeField] private AudioSource movementAudioSource;

    private HealthManager healthManager;
    private PlayerShooting playerShooting;

    
    private Renderer[] characterRenderers;




    

    bool isControlable = true;

    bool canTakeDamage = true;

    bool isVisible = true;

    private void Awake()
    {
        healthManager = GetComponent<HealthManager>();
        characterRenderers = GetComponentsInChildren<Renderer>();
        playerShooting = GetComponent<PlayerShooting>();
    }

    void Start()
    {
        movementAudioSource = GetComponent<AudioSource>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!isControlable) return;
        switch (collision.gameObject.tag)
        {
            case "LaunchPad":
                Debug.Log("LaunchPad collision");
                break;
            case "LandingPad":
                ManageCollision(landingAudioClip,landingParticleSystem);
                StartCoroutine(NextLevel());
                break;
            case "Explosion":
                if (canTakeDamage)
                    TakeDamage();
                break;
            case "Enemy":
                if (canTakeDamage)
                    TakeDamage();
                break;
            case "HealingBox":
                healthManager.GetHeal(20);
                Debug.Log("Healed!");
                Destroy(collision.gameObject);
                break;
            case "AmmoBox":
                playerShooting.AddBullets(2);
                Debug.Log("2 more bullets!");
                Destroy(collision.gameObject);
                break;
            default:
                break;
        }
    }

    private IEnumerator NextLevel()
    {
        yield return new WaitForSeconds(3f);
        char numeroNivel = SceneManager.GetActiveScene().name[SceneManager.GetActiveScene().name.Length - 1];
        string siguienteNivel = "Level" + (int.Parse(numeroNivel.ToString())+1).ToString();
        Debug.Log("Next level: " + siguienteNivel);
        if (SceneManager.GetActiveScene().name != "Level3")
        {
            PlayerPrefs.SetInt("UnlockedLevel", int.Parse(numeroNivel.ToString()) + 1);
            GameSceneManager.Instance.LoadnextLevel(siguienteNivel);
        }
        else
        {
            GameSceneManager.Instance.LoadnextLevel("Menu");
        }

    }

    /// <summary>
    /// Manages the collision of what the player collides
    /// Playing the specifies audio of what kind of things collides 
    /// </summary>
    /// <param name="audioClip"></param>
    private void ManageCollision(AudioClip audioClip,ParticleSystem particleSystem)
    {
        isControlable = false;
        movementAudioSource.Stop();
        movementAudioSource.PlayOneShot(audioClip);
        particleSystem.Play();
        GetComponent<PlayerMovement>().enabled = false;
        
    }

    public void TakeDamage() 
    {
        if(!canTakeDamage) return;
        healthManager.TakeDamage(25);
        if (healthManager.currentHealth != 0)
        {
            InvokeRepeating(nameof(ToggleVisibility), 0, 0.1f);
            ActivateInvincibility();
            effectsAudioSource.Stop();
            effectsAudioSource.PlayOneShot(collisionAudioClip);

        }
        else
        {
            ManageCollision(explosionAudioClip, explosionParticleSystem);
        }
    }

    private void ActivateInvincibility()
    {
        canTakeDamage = false;
        characterPortrait.sprite = Resources.Load<Sprite>("Art/CharacterPortraits/Surprised");
        Debug.Log("Player is now invincible for 2 seconds.");
        Debug.Log(characterPortrait.sprite.name);
        Debug.Log(characterPortrait.sprite.name);
        Invoke(nameof(DeactivateInvincibility), 2f);
    }

    private void DeactivateInvincibility()
    {
        CancelInvoke(nameof(ToggleVisibility));
        canTakeDamage = true;
        isVisible = true;
        foreach (Renderer rend in characterRenderers)
        {
            rend.enabled = isVisible;
        }
        if(healthManager.currentHealth <= 50)
            characterPortrait.sprite = Resources.Load<Sprite>("Art/CharacterPortraits/Fluster");
        else
            characterPortrait.sprite = Resources.Load<Sprite>("Art/CharacterPortraits/Happy");

    }

    private void ToggleVisibility()
    {
        
        isVisible = !isVisible;
        foreach (Renderer rend in characterRenderers)
        {
            rend.enabled = isVisible;
        }
    }
}
