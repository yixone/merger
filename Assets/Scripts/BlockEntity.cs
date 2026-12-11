using Unity.VisualScripting;
using UnityEngine;

public class BlockEntity: MonoBehaviour {
    private const float MIN_SCALE = 0.5f;
    private const float MAX_SCALE = 2.75f;

    private const float MIN_MASS = 5f;
    private const float MAX_MASS = 100f;

    [Header("State")]
    public int level { get; private set; } = 0;
    [SerializeField] private bool isLocked = false;
    private Vector2 prevPos;

    private GameMap map;

    [Header("Components refs")]
    [SerializeField] private GameObject collision;
    [SerializeField] private Rigidbody2D rigidbody;
    [SerializeField] private SpriteRenderer sprite;


    void InitLevel() {
        SpriteRenderer sr = this.GetComponentInChildren<SpriteRenderer>();
        sr.sprite = this.map.theme.SpriteForLvl(this.level);
        this.sprite = sr;

        float scale = MIN_SCALE + ((MAX_SCALE - MIN_SCALE) * this.lvlFactor);
        this.transform.localScale = new Vector3(scale, scale, 1);

        Rigidbody2D rb = this.GetComponent<Rigidbody2D>();
        rb.mass = MIN_MASS + ((MAX_MASS - MIN_MASS) * (float)System.Math.Pow(this.lvlFactor, 2));
        this.rigidbody = rb;
    }


    void Start() {
        if (this.level > this.map.theme.maxLevel) {
            Destroy(this.gameObject);
            return;
        }

        this.InitLevel();
    }

    private void FixedUpdate() {
        if (isLocked || this.map.player.isDefeated) return;
        if (this.transform.position.y + (this.transform.localScale.y / 2) <= this.map.upperMapBound) return;

        if (this.prevPos == null) {
            this.prevPos = this.transform.position;
            return;
        }

        if (this.prevPos == (Vector2)this.transform.position) {
            this.map.player.Defeat();

            this.sprite.color = Color.softRed;
            Instantiate(this.map.theme.defeatParticle, this.transform);

            this.map.DisableBlocksSpawn();
            this.map.DisableBlocksUpdate();
        }

        this.prevPos = this.transform.position;
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision == null || this.isLocked || !this.map.blocksLifecycleEnabled) {
            return;
        }

        this.isLocked = true;

        BlockEntity n = collision.GetComponent<BlockEntity>();
        if (n == null || n.isLocked || n.level != this.level) {
            this.isLocked = false;
            return;
        }

        n.isLocked = true;

        Vector3 meanPos = new Vector3((this.transform.position.x + n.transform.position.x) / 2, (this.transform.position.y + n.transform.position.y) / 2, 1);

        this.map.player.AddScoreForBlock(this.level + 1);
        this.map.player.IncBlocksCounter();

        //float nLvlFactor = (float)(n.level + 1) / (float)this.map.theme.maxLevel;
        //this.map.player.AddScore((int)(250f * nLvlFactor));

        GameObject particles = Instantiate(this.map.theme.mergeParticle, meanPos, Quaternion.identity, this.transform.parent) as GameObject;

        ParticleSystem ps = particles.GetComponent<ParticleSystem>();
        ParticleSystem.MainModule psM = ps.main;
        psM.startColor = this.map.theme.ColorForLvl(this.level);

        if (n.level + 1 <= this.map.theme.maxLevel) {
            //GameObject spawned = Instantiate(this.map.theme.block, meanPos, Quaternion.identity, this.transform.parent) as GameObject;

            //BlockEntity be = spawned.GetComponent<BlockEntity>();

            //be.EnableCollision();
            //be.map = this.map;
            //be.level = this.level + 1;
            //be.isLocked = false;

            this.transform.position = meanPos;
            this.transform.rotation = new Quaternion(0, 0,0, 0);
            this.level++;

            this.Unlock();
            this.InitLevel();

            Destroy(n.gameObject);

            Animator anim = this.GetComponent<Animator>();

            if (anim == null) return;
            anim.ResetControllerState();
        } else {
            n.DestroyAnimated();
            this.DestroyAnimated();
        }
    }

    private void OnTriggerStay2D(Collider2D collision) {
        this.OnTriggerEnter2D(collision);
    }

    public void SetLevel(int level) { this.level = level; }
    
    public void EnableCollision() {
        this.collision.SetActive(true);
    }

    public void DisableCollision() {
        this.collision.SetActive(false);
    }


    public void SetMap(GameMap map) { 
        this.map = map;
    }

    public void Lock() {
        this.isLocked = true;
    }

    public void Unlock() {
        this.isLocked = false;
    }

    public float lvlFactor {
        get { return (float)this.level / (float)this.map.theme.maxLevel; }
    }

    public void DestroyAnimated() {
        Animator anim = this.GetComponent<Animator>();

        if (anim == null) return;
        anim.SetTrigger("OnDestroyAnimated");

    }

    void Destroy() {
        Destroy(this.gameObject);
    }
}
