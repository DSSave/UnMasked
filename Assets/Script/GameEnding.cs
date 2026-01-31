using UnityEngine;
using System.Collections;

public class GameEnding : MonoBehaviour
{
    [Header("References")]
    public Transform lensHole;
    public Transform player;
    public GameObject endingUI;

    [Header("Settings")]
    public float requiredZoom = 2f;
    [Range(0.1f, 5f)] public float zoomSpeed = 0.5f;

    private bool isPlayerInZone = false;
    private bool isEnding = false;
    private Camera mainCam;

    [Header("Audio")]
    public AudioClip endingClip;
    [Range(0f, 10f)] public float endingVolume = 1f;
    private AudioSource audioSource;

    void Start()
    {
        mainCam = Camera.main;
        if (endingUI) endingUI.SetActive(false);

        audioSource = gameObject.AddComponent<AudioSource>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) isPlayerInZone = true;
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) isPlayerInZone = false;
    }

    void Update()
    {
        if (isEnding) return;

        if (isPlayerInZone && lensHole.gameObject.activeInHierarchy)
        {
            if (Vector2.Distance(lensHole.position, player.position) < 1.5f)
            {
                StartCoroutine(PlayEndingSequence());
            }
        }
    }

    IEnumerator PlayEndingSequence()
    {
        isEnding = true;

        if (endingClip) audioSource.PlayOneShot(endingClip, endingVolume);

        Debug.Log("Starting Ending Sequence...");

        // 1. หยุดผู้เล่น
        if (player.GetComponent<PlayerController>())
        {
            player.GetComponent<PlayerController>().enabled = false;
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb) rb.linearVelocity = Vector2.zero;
        }

        // 2. ปิด Parallax (Script เดิมของคุณ)
        MonoBehaviour parallax = mainCam.GetComponent("ParallaxCamera") as MonoBehaviour;
        if (parallax != null) parallax.enabled = false;

        // 3. [สำคัญ] ปิด Cinemachine Brain เพื่อยึดอำนาจคืน
        // ใช้ "CinemachineBrain" เป็น String เพื่อป้องกัน Error ถ้าไม่ได้ใส่ namespace
        MonoBehaviour cineBrain = mainCam.GetComponent("CinemachineBrain") as MonoBehaviour;
        if (cineBrain != null)
        {
            cineBrain.enabled = false;
            Debug.Log("Cinemachine Disabled");
        }

        // 4. เริ่มซูม (Manual Control)
        float startSize = mainCam.orthographicSize;
        Vector3 startCamPos = mainCam.transform.position;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * zoomSpeed;

            mainCam.orthographicSize = Mathf.Lerp(startSize, requiredZoom, Mathf.SmoothStep(0f, 1f, t));

            // บังคับกล้องไปที่หน้าผู้เล่น (ปรับ Z เป็น -10 เสมอสำหรับ 2D)
            Vector3 targetCamPos = new Vector3(player.position.x, player.position.y, -10f);
            mainCam.transform.position = Vector3.Lerp(startCamPos, targetCamPos, Mathf.SmoothStep(0f, 1f, t));

            yield return null;
        }

        yield return new WaitForSeconds(0.5f);
        if (endingUI) endingUI.SetActive(true);
    }
}