using UnityEngine;

public class MaskPhysics : MonoBehaviour
{
    private Collider2D myCollider;
    private SpriteRenderer myRenderer;

    [Header("Settings")]
    public bool isHiddenObj = true;
    public bool affectPhysics = true;
    void Start()
    {
        myCollider = GetComponent<Collider2D>();
        myRenderer = GetComponent<SpriteRenderer>();

        InitializeState();
    }

    void InitializeState()
    {
        if (myCollider && affectPhysics)
        {
            myCollider.isTrigger = isHiddenObj;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.name == "LensHole")
        {
            if (affectPhysics && myCollider)
            {
                if (isHiddenObj) myCollider.isTrigger = false; // เผยของซ่อน -> แข็ง
                else myCollider.isTrigger = true;              // ส่องกำแพง -> ทะลุ
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Debug.Log("สิ่งที่มาชนคือ: " + collision.name);
        if (collision.name == "LensHole")
        {
            InitializeState();
        }
    }
}
