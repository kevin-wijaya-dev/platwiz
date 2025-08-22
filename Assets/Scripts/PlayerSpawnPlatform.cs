using System.Collections;
using System.Collections.Generic;
using UnityEditor.Scripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerSpawnPlatform : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private Camera cam;
    [SerializeField] private GameObject fab;
    [SerializeField] private Tilemap groundTileMap;
    [SerializeField] private Tilemap wallTileMap;
    [SerializeField] private TileBase placedGroundTileBase;
    [SerializeField] private Grid grid;
    private GameObject platformGhost;
    private PlatformGhostScript pgScript;
    private PlayerManaScript playerManaScript;
    public bool isBuilding { get; private set; }
    public bool isDestroying { get; private set; }
    private int playerMana;
    void Start()
    {
        playerManaScript = GetComponent<PlayerManaScript>();
    }

    // Update is called once per frame
    void Update()
    {
        playerMana = playerManaScript.manaCount;
        if (Input.GetKeyDown("b") && !isBuilding && !isDestroying && playerMana > 0)
        {
            HandlePlatformGhostSpawn();
            isBuilding = true;
        }
        if (Input.GetKeyDown("v") && !isBuilding && !isDestroying)
        {
            HandlePlatformGhostSpawn();
            isDestroying = true;
        }

        if (isBuilding)
        {
            if (pgScript.mode == PlatformGhostScript.ghostMode.none) {
                pgScript.mode = PlatformGhostScript.ghostMode.build;
            }
            HandleBuilding();
        }
        if (isDestroying) {
            if (pgScript.mode == PlatformGhostScript.ghostMode.none) {
                pgScript.mode = PlatformGhostScript.ghostMode.destroy;
            }
            HandleDestroyPlacedTile();
        }
    }

    private void HandlePlatformGhostSpawn()
    {
        //spawn "spectre" at world origin
        platformGhost = GameObject.Instantiate(fab, Vector3.zero, Quaternion.identity);
        pgScript = platformGhost.GetComponent<PlatformGhostScript>();
    }

    private void HandleBuilding()
    {
        Vector3 mousePos = cam.ScreenToWorldPoint(Input.mousePosition) + new Vector3(0, 0, 9);
        platformGhost.transform.position = mousePos;
        if (Input.GetMouseButtonDown(0) && pgScript.validBuild)
        {
            Destroy(platformGhost);
            groundTileMap.SetTile(grid.WorldToCell(mousePos), placedGroundTileBase);
            isBuilding = false;
            playerManaScript.UseMana(1);
        }
        if (Input.GetMouseButtonDown(1)) {
            Destroy(platformGhost);
            isBuilding = false;
        }
    }

    private void HandleDestroyPlacedTile()
    {
        Vector3 mousePos = cam.ScreenToWorldPoint(Input.mousePosition) + new Vector3(0, 0, 9);
        platformGhost.transform.position = mousePos;
        if (Input.GetMouseButtonDown(0) && pgScript.validDestroy)
        {
            Destroy(platformGhost);
            groundTileMap.SetTile(grid.WorldToCell(mousePos), null);
            isDestroying = false;
            playerManaScript.RecoverMana(1);
        }
        if (Input.GetMouseButtonDown(1)) {
            Destroy(platformGhost);
            isDestroying = false;
        }
    }
}
