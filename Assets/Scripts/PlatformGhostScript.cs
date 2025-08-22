using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PlatformGhostScript : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private Tilemap wallTileMap;
    [SerializeField] private Grid grid;
    [SerializeField] private Tilemap groundTileMap;
    [SerializeField] private TileBase placedGroundTileBase;
    public enum ghostMode { none,build,destroy };
    public bool validBuild { get; private set;}
    public bool validDestroy { get; private set;}
    public ghostMode mode { get; set;}

    void Start()
    {
        groundTileMap = GameObject.FindGameObjectWithTag("Ground").GetComponent<Tilemap>();
        wallTileMap = GameObject.FindGameObjectWithTag("Wall").GetComponent<Tilemap>();
        grid = GameObject.FindGameObjectWithTag("Grid").GetComponent<Grid>();

        mode = ghostMode.none;

        validBuild = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (mode == ghostMode.build)
        {
            HandleBuild();
        }
        if (mode == ghostMode.destroy) {
            HandleDestroy();
        }
    }
    void HandleBuild()
    {
        if (groundTileMap.HasTile(grid.WorldToCell(transform.position)))
        {
            GetComponent<SpriteRenderer>().color = Color.red;
            validBuild = false;
        }
        else
        {
            GetComponent<SpriteRenderer>().color = Color.white;
            validBuild = true;
        }
    }

    void HandleDestroy()
    {
        if (groundTileMap.HasTile(grid.WorldToCell(transform.position)) && groundTileMap.GetTile(grid.WorldToCell(transform.position)) == placedGroundTileBase)
        {
            GetComponent<SpriteRenderer>().color = Color.white;
            validDestroy = true;
        }
        else
        {
            GetComponent<SpriteRenderer>().color = Color.red;
            validDestroy = false;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        GetComponent<SpriteRenderer>().color = Color.red;
        validBuild = false;
        validDestroy = false;
    }
}
