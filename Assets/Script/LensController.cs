using UnityEngine;
using UnityEngine.UI;

public class LensController : MonoBehaviour
{
    [Header("Lens Setting")]
    public Transform lensHole;
    public float maxFatigue = 150f;
    public float fatigueRate = 15f;
    public float rechargeRate = 10f;

    [Header("UI Setting")]
    public Slider fatigueSlider;
    public Image sliderFillImage;
    public Color normalColor = Color.cyan;
    public Color overheatedColor = Color.red;

    [Header("Movement Feel")]
    [Range(1f, 20f)] public float followSpeed = 8f;

    [Header("State")]
    public bool isLensActive = false;
    public float currentFatigue = 0f;
    public bool isOverheated = false;

    [Header("Audio")]
    public AudioClip overheatClip;
    [Range(0f, 10f)] public float overheatVolume = 1f;
    private AudioSource audioSource;

    void Start()
    {
        if(lensHole != null) lensHole.gameObject.SetActive(false);
        
        if(fatigueSlider != null)
        {
            fatigueSlider.maxValue = maxFatigue;
            fatigueSlider.value = 0f;
        }

        audioSource = GetComponent<AudioSource>();
        if(audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    void Update()
    {
        FollowMouse();
        HandleInput();
        HandleFatigue();
        UpdateUI();
    }

    void FollowMouse()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f;

        if (lensHole != null)
        {
            lensHole.position = Vector3.Lerp(lensHole.position, mousePos, followSpeed * Time.deltaTime);
        }
    }

    void HandleInput()
    {
        if (Input.GetMouseButton(1) && !isOverheated)
        {
            isLensActive = true;
        }
        else
        {
            isLensActive = false;
        }

        if (lensHole != null)
        {
            lensHole.gameObject.SetActive(isLensActive);
        }
    }

    void HandleFatigue()
    {
        if (isLensActive)
        {
            currentFatigue += fatigueRate * Time.deltaTime;

            if (currentFatigue >= maxFatigue && !isOverheated)
            {
                currentFatigue = maxFatigue;
                isOverheated = true;

                if (overheatClip) audioSource.PlayOneShot(overheatClip, overheatVolume);
                Debug.Log("Lens Overheated!");
            }
        }
        else
        {
            currentFatigue -= rechargeRate * Time.deltaTime;

            if (currentFatigue <= 0)
            {
                currentFatigue = 0;
                isOverheated = false;
            }
        }
    }

    void UpdateUI()
    {
        if(fatigueSlider != null)
        {
            fatigueSlider.value = currentFatigue;
        }
        if (sliderFillImage != null) sliderFillImage.color = isOverheated ? overheatedColor : normalColor;
    }
}
