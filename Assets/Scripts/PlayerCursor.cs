using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCursor : MonoBehaviour
{
    private const float cooldown = 0.25f;

    [SerializeField] private PlayerController player;

    private GameObject currentBlock;
    private float limiterShift;

    private float nextUse;

    public ThemeData theme;

    [SerializeField] private Transform cursorLimiterL;
    [SerializeField] private Transform cursorLimiterR;

    void Start()
    {
        Camera.main.backgroundColor = this.theme.bgColor;

        this.SpawnNextBlock();
    }

    void Update() 
    {
        if (this.player.isDefeated) {
            if (this.currentBlock != null) Destroy(this.currentBlock);
            return;
        }

        this.HandleMove();

        if (Time.time < nextUse) { return; }

        if (this.currentBlock == null) {
            this.SpawnNextBlock();
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            this.nextUse = Time.time + cooldown;
            this.DropCurrentBlock();
        }
    }

    void HandleMove()
    {
        Vector2 mousePos = (Vector2)Camera.main.ScreenToWorldPoint(Mouse.current.position.value);

        if (this.currentBlock != null)
        {
            this.limiterShift = Mathf.Lerp(this.limiterShift, this.currentBlock.transform.localScale.x / 2, Time.deltaTime * 25f);
        }

        float xPos = System.Math.Clamp(mousePos.x, this.cursorLimiterL.position.x + this.limiterShift, this.cursorLimiterR.position.x - this.limiterShift);

        this.transform.position = new Vector3(xPos, this.transform.position.y, this.transform.position.z);
    }

    void SpawnNextBlock()
    {    
        GameObject spawned = Instantiate(this.theme.block, this.transform.position, Quaternion.identity, this.transform) as GameObject;

        BlockEntity be = spawned.GetComponent<BlockEntity>();
        be.SetPlayer(this.player);
        be.level = Random.Range(0, this.theme.randomLvlMax);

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
