using UnityEngine;

public class LensController : MonoBehaviour
{
    [Header("Lens Setting")]
    public Transform lensHole;
    public float maxFatigue = 100f;
    public float fatigueRate = 15f;
    public float rechargeRate = 10f;

    [Header("State")]
    public bool isLensActive = false;
    public float currentFatigue = 0f;
    public bool isOverheated = false;
    
    void Start()
    {
        if(lensHole != null) lensHole.gameObject.SetActive(false);
    }

    void Update()
    {
        FollowMouse();
        HandleInput();
        HandleFatigue();
    }

    void FollowMouse()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f;

        if (lensHole != null)
        {
            lensHole.position = mousePos;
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

            if (currentFatigue >= maxFatigue)
            {
                currentFatigue = maxFatigue;
                isOverheated = true;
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
}
