using UnityEngine;

public class MaskPhysics : MonoBehaviour
{
    private Collider2D myCollider;
    private SpriteRenderer myRenderer;

    [Header("Type")]
    public bool isHiddenObj = true;
    void Start()
    {
        myCollider = GetComponent<Collider2D>();
        myRenderer = GetComponent<SpriteRenderer>();

        InitializeState();
    }

    void InitializeState()
    {
        if (isHiddenObj)
        {
            if(myCollider) myCollider.enabled = false;
        }
        else
        {
            if(myCollider) myCollider.enabled = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.name == "LensHole")
        {
            if(isHiddenObj)
            {
                if(myCollider) myCollider.enabled = true;
            }
            else
            {
                if(myCollider) myCollider.enabled = false;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.name == "LensHole")
        {
            InitializeState();
        }
    }
}
