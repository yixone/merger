using UnityEngine;

public class GameMap: MonoBehaviour {
    [Header("Blocks")]
    [SerializeField] private Transform blocksBound;
    [SerializeField] private Transform blocksRoot;

    [field:SerializeField]
    public bool blocksLifecycleEnabled { get; private set; } = true;

    [field:SerializeField]
    public bool blocksSpawnEnabled { get; private set; } = true;

    [Header("Theme")]
    [SerializeField] private ThemeData activeTheme;

    [Header("Player")]
    [SerializeField] private PlayerController playerController;

    [ContextMenu("Restart")]
    public void Restart() {
        this.CleanupMap();
        this.player.ResetState();

        this.EnableBlocksSpawn();
        this.EnableBlocksUpdate();
    }

    [ContextMenu("RestartWithState")]
    public void RestartWithState() {
        this.CleanupMapBound();
        this.player.RestoreDefeated();

        this.EnableBlocksSpawn();
        this.EnableBlocksUpdate();
    }

    /// <summary>
    /// Clears the map, removing all blocks from it
    /// </summary>
    [ContextMenu("CleanupMap")]
    public void CleanupMap() {
        foreach (BlockEntity block in this.innerBlocks) {
            Destroy(block.gameObject);
        }
    }

    /// <summary>
    /// Clears blocks at the map boundary and above. Used for the "second chance" system
    /// </summary>
    [ContextMenu("CleanupMapBound")]
    public void CleanupMapBound() {
        foreach (BlockEntity block in this.innerBlocks) {
            // Skips blocks below the boundary
            if (block.transform.position.y < this.upperMapBound - (block.transform.localScale.y / 2f)) {
                continue;
            }

            Destroy(block.gameObject);
        }
    }

    /// <summary>
    /// Disables blocks state updates
    /// </summary>
    [ContextMenu("DisableBlocksUpdate")]
    public void DisableBlocksUpdate() { 
        this.blocksLifecycleEnabled = false;
    }

    /// <summary>
    /// Enables blocks state updates
    /// </summary>
    [ContextMenu("EnableBlocksUpdate")]
    public void EnableBlocksUpdate() { 
        this.blocksLifecycleEnabled = true;
    }

    /// <summary>
    /// Disables new blocks spawn
    /// </summary>
    [ContextMenu("DisableBlocksSpawn")]
    public void DisableBlocksSpawn() { this.blocksSpawnEnabled = false; }

    /// <summary>
    /// Enables new blocks spawn
    /// </summary>
    [ContextMenu("EnableBlocksSpawn")]
    public void EnableBlocksSpawn() { this.blocksSpawnEnabled = true; }

    /// <summary>
    /// Returns the upper boundary of the map; crossing this boundary should result in a defeat
    /// </summary>
    public float upperMapBound {
        get { return this.blocksBound.position.y; }
    }

    /// <summary>
    /// Returns the parent object for blocks
    /// </summary>
    public Transform blocksParent { 
        get { return this.blocksRoot; } 
    }

    /// <summary>
    /// Returns the theme currently being used on the map
    /// </summary>
    public ThemeData theme { 
        get { return this.activeTheme; } 
    }

    /// <summary>
    /// Returns all blocks contained on the map
    /// </summary>
    public BlockEntity[] innerBlocks { 
        get { return this.blocksRoot.GetComponentsInChildren<BlockEntity>(); }
    }

    public PlayerController player { 
        get { return this.playerController; }
    }
}
