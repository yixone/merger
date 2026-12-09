using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCursor : MonoBehaviour {
    private const float cooldown = 0.25f;

    [SerializeField] private GameMap map;
    [SerializeField] private Transform nextBlockPreviewRoot;
    private int nextBlockLevel = 0;

    private GameObject currentBlock;
    private float limiterShift;

    private float nextUse;

    [SerializeField] private Transform cursorLimiterL;
    [SerializeField] private Transform cursorLimiterR;

    void PrepareNextBlock() {
        this.nextBlockLevel = this.map.theme.RandomLvl();

        BlockEntity activeDisplay = this.nextBlockPreviewRoot.GetComponentInChildren<BlockEntity>();

        if (activeDisplay != null) {
            if (activeDisplay.level == this.nextBlockLevel) { return; }

            activeDisplay.DestroyAnimated();
        }

        GameObject spawned = Instantiate(this.map.theme.block,this.nextBlockPreviewRoot);

        BlockEntity be = spawned.GetComponent<BlockEntity>();
        be.SetMap(this.map);
        be.SetLevel(this.nextBlockLevel);

        be.Lock();
        be.DisableCollision();

        Rigidbody2D rb = spawned.GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;
    }

    void Start() {
        Camera.main.backgroundColor = this.map.theme.bgColor;

        this.SpawnNextBlock();
    }

    void Update() {
        if (!this.map.blocksSpawnEnabled) {
            if (this.currentBlock != null) Destroy(this.currentBlock);
            return;
        }

        this.HandleMouseMove();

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

    void HandleMouseMove() {
        Vector2 mousePos = (Vector2)Camera.main.ScreenToWorldPoint(Mouse.current.position.value);

        if (this.currentBlock != null)
        {
            this.limiterShift = Mathf.Lerp(this.limiterShift, this.currentBlock.transform.localScale.x / 2, Time.deltaTime * 25f);
        }

        float xPos = System.Math.Clamp(mousePos.x, this.cursorLimiterL.position.x + this.limiterShift, this.cursorLimiterR.position.x - this.limiterShift);

        this.transform.position = new Vector3(xPos, this.transform.position.y, this.transform.position.z);
    }

    void SpawnNextBlock() {
        int level = this.nextBlockLevel;
        this.PrepareNextBlock();

        GameObject spawned = Instantiate(this.map.theme.block, this.transform.position, Quaternion.identity, this.transform);

        BlockEntity be = spawned.GetComponent<BlockEntity>();
        be.SetMap(this.map);
        be.SetLevel(level);

        be.Lock();
        be.DisableCollision();

        Rigidbody2D rb = spawned.GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;

        this.currentBlock = spawned;
    }

    void DropCurrentBlock() { 
        if (this.currentBlock == null) { return; }

        this.currentBlock.transform.parent = this.map.blocksParent;

        BlockEntity be = this.currentBlock.GetComponent<BlockEntity>();

        Rigidbody2D rb = this.currentBlock.GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;

        be.EnableCollision();
        be.Unlock();

        this.map.player.AddScore((int)(100f * ((float)(be.level + 1) / (float)(this.map.theme.maxLevel + 1))));

        this.currentBlock = null;
    }
}
