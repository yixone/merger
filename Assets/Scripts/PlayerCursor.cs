using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCursor : MonoBehaviour
{
    [SerializeField]
    private Object blockPrefab;

    private GameObject currentBlock;

    private float nextUse;

    void Start()
    {
        this.SpawnNextBlock();
    }

    void Update() 
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (Time.time < nextUse) { return; }

            this.nextUse = Time.time + 0.15f;

            this.DropCurrentBlock();
            this.SpawnNextBlock();
        }

        Vector2 nPos = (Vector2)Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
        this.transform.position = new Vector3(nPos.x, this.transform.position.y, this.transform.position.z);
    }

    void SpawnNextBlock()
    {
        Object obj = this.blockPrefab;

        BlockEntity be = obj.GetComponent<BlockEntity>();
        be.isLocked = true;
        be.level = Random.Range(1, be.maxLevel / 3);

        Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;

        be.DisableCollision();

        GameObject spawned = Instantiate(obj, this.transform.position, Quaternion.identity, this.transform) as GameObject;
        this.currentBlock = spawned;
    }

    void DropCurrentBlock()
    { 
        if (this.currentBlock == null) { return; }

        this.currentBlock.transform.parent = this.transform.parent;

        BlockEntity be = this.currentBlock.GetComponent<BlockEntity>();
        if (be == null) { return; }

        be.EnableCollision();

        Rigidbody2D rb = this.currentBlock.GetComponent<Rigidbody2D>();
        if (rb == null) { return; }

        rb.bodyType = RigidbodyType2D.Dynamic;
        be.isLocked = false;

        
        this.currentBlock = null;
    }
}
