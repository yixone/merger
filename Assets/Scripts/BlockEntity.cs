using Unity.VisualScripting;
using UnityEngine;

public class BlockEntity : MonoBehaviour
{
    public int level = 1;
    public int maxLevel = 15;

    public float startSize = 0.15f;

    public float scaleFactor = 1f;
    public float maxScaleFactor = 2f;

    public float startMass = 1f;

    private bool isLocked = false;

    void Start()
    {
        if (this.level >= this.maxLevel)
        {
            Destroy(this.gameObject);
            return;
        }

        float scaleFactor = this.scaleFactor + ((this.level / this.maxLevel) * this.maxScaleFactor);

        float size = this.startSize + (this.startSize * this.level * scaleFactor);
        this.transform.localScale = new Vector3(size, size, 1);

        Rigidbody2D rb = this.GetComponent<Rigidbody2D>();
        if (rb != null) { rb.mass = this.startMass * (this.level * 1.25f); }
    }

    void Update()
    {
        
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
        Object obj = this.GetComponent<Object>();
        BlockEntity be = obj.GetComponent<BlockEntity>();
        be = this;
        be.isLocked = false;
        be.level += 1;

        Object spawned = Instantiate(obj, meanPos, Quaternion.identity, this.transform.root);

        Destroy(n.gameObject);
        Destroy(this.gameObject);
    }
}
