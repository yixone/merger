using Unity.VisualScripting;
using UnityEngine;

public class BlockEntity : MonoBehaviour
{
    private const float MIN_SCALE = 0.5f;
    private const float MAX_SCALE = 2.75f;

    private const float MIN_MASS = 5f;
    private const float MAX_MASS = 100f;

    [Header("Global data")]
    public int level = 0;
    private bool isLocked = false;
    private PlayerController player;
    private Vector2 prevPos;

    [Header("Components refs")]
    [SerializeField] private GameObject collision;


    void Start()
    {
        if (this.level > this.player.theme.maxLevel)
        {
            Destroy(this.gameObject);
            return;
        }

        SpriteRenderer sr = this.GetComponentInChildren<SpriteRenderer>();
        sr.sprite = this.player.theme.spriteForLvl(this.level);

        float scale = MIN_SCALE + ((MAX_SCALE - MIN_SCALE) * this.lvlFactor);
        this.transform.localScale = new Vector3(scale, scale, 1);

        Rigidbody2D rb = this.GetComponent<Rigidbody2D>();
        rb.mass = MIN_MASS + ((MAX_MASS - MIN_MASS) * (float)System.Math.Pow(this.lvlFactor, 2));
    }


    private void FixedUpdate()
    {
        if (this.transform.position.y <= this.player.upperBound - (this.transform.localScale.y / 3)) return;

        if (isLocked || this.player.isDefeated) return;

        //Rigidbody2D rb = this.GetComponent<Rigidbody2D>();
        //if (rb.linearVelocityX != 0 || rb.linearVelocityY != 0) return;

        if (this.prevPos == null)
        {
            this.prevPos = this.transform.position;
            return;
        }

        if (this.prevPos == (Vector2)this.transform.position) {
            this.player.Defeat();
            SpriteRenderer sr = this.GetComponentInChildren<SpriteRenderer>();
            sr.color = Color.softRed;
            Instantiate(this.player.theme.defeatParticle, this.transform);
        }

        this.prevPos = this.transform.position;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == null || this.isLocked)
        {
            return;
        }

        this.isLocked = true;

        BlockEntity n = collision.GetComponent<BlockEntity>();
        if (n == null || n.isLocked || n.level != this.level)
        {
            this.isLocked = false;
            return;
        }

        n.isLocked = true;

        Vector3 meanPos = new Vector3((this.transform.position.x + n.transform.position.x) / 2, (this.transform.position.y + n.transform.position.y) / 2, 1);

        float nLvlFactor = (float)(n.level + 1) / (float)this.player.theme.maxLevel;
        if (n.level + 1 <= this.player.theme.maxLevel)
        {
            GameObject spawned = Instantiate(this.player.theme.block, meanPos, Quaternion.identity, this.transform.parent) as GameObject;

            BlockEntity be = spawned.GetComponent<BlockEntity>();
            be.player = this.player;
            be.level = this.level + 1;
            be.isLocked = false;

            be.EnableCollision();
        }

        this.player.AddScore((int)(250f * nLvlFactor));

        GameObject particles = Instantiate(this.player.theme.mergeParticle, meanPos, Quaternion.identity, this.transform.parent) as GameObject;

        ParticleSystem ps = particles.GetComponent<ParticleSystem>();
        ParticleSystem.MainModule psM = ps.main;
        psM.startColor = this.player.theme.colorForLvl(this.level);

        Destroy(n.gameObject);
        Destroy(this.gameObject);
    }
    
    public void EnableCollision()
    {
        this.collision.SetActive(true);
    }

    public void DisableCollision()
    {
        this.collision.SetActive(false);
    }

    public void SetPlayer(PlayerController player)
    {
        this.player = player;
    }

    public void Lock()
    {
        this.isLocked = true;
    }

    public void Unlock()
    {
        this.isLocked = false;
    }

    public float lvlFactor
    {
        get
        {
            return (float)this.level / (float)this.player.theme.maxLevel;
        }
    }
}
