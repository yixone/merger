using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCursor : MonoBehaviour
{
    [SerializeField] private PlayerController player;

    private GameObject currentBlock;

    private float nextUse;

    public ThemeData theme;

    void Start()
    {
        this.SpawnNextBlock();
    }

    void Update() 
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (Time.time < nextUse) { return; }

            this.nextUse = Time.time + 0.25f;

            this.DropCurrentBlock();
            this.SpawnNextBlock();
        }

        this.HandleMove();
    }

    void HandleMove()
    {
        Vector2 nPos = (Vector2)Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
        this.transform.position = new Vector3(nPos.x, this.transform.position.y, this.transform.position.z);
    }

    void SpawnNextBlock()
    {    
        GameObject spawned = Instantiate(this.theme.block, this.transform.position, Quaternion.identity, this.transform) as GameObject;

        BlockEntity be = spawned.GetComponent<BlockEntity>();

        be.SetPlayer(this.player);
        be.SetTheme(this.theme);
        be.level = Random.Range(0, this.theme.maxLevel / 3);

        be.Lock();
        be.DisableCollision();

        Rigidbody2D rb = spawned.GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;

        this.currentBlock = spawned;
    }

    void DropCurrentBlock()
    { 
        if (this.currentBlock == null) { return; }

        this.currentBlock.transform.parent = this.transform.parent;

        BlockEntity be = this.currentBlock.GetComponent<BlockEntity>();

        Rigidbody2D rb = this.currentBlock.GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;

        be.EnableCollision();
        be.Unlock();

        this.player.AddScore((int)(100f * ((float)(be.level + 1) / (float)(this.theme.maxLevel + 1))));

        this.currentBlock = null;
    }
}
