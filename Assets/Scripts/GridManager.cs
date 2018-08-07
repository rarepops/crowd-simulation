using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Range(1,128)]
    public int Length=8;
    [Range(1,128)]
    public int Width=8;

    [Range(0.1f,20f)]
    public float Scale=1;
    public bool Centered=true;

    public static GridManager s_Instance;
    public GameObject TileModel;
    public int[][] TileMatrix;
    public Tile[][] Tiles;

    public GameObject TilesContainer;

    void Awake()
    {
        if (s_Instance == null)
        {
            s_Instance = this;
        }
        else
        {
            Destroy(this);
        }

        InitializeTiles();

        ComputeFields(Tiles[3][4]);
    }

    void Update()
    {
        transform.localScale = Vector3.one * Scale/2;
    }

    void InitializeTiles()
    {
        if (TilesContainer)
        {
            Destroy(TilesContainer);
        }

        TilesContainer = new GameObject("Tiles");
        TilesContainer.transform.parent = transform;

        Tiles = new Tile[Length][];
        for (int i = 0; i < Length; ++i)
        {
            var tempArray = new Tile[Width];
            for (int j = 0; j < Width; ++j)
            {
                tempArray[j] = InstantiateTile(j, i);
            }
            Tiles[i] = tempArray;
        }

        for (int i = 0; i < Length; ++i)
        {
            for (int j = 0; j < Width; ++j)
            {
                Tiles[i][j].Neighbors[0] = TryGetTile(j, i + 1);
                Tiles[i][j].Neighbors[1] = TryGetTile(j + 1, i);
                Tiles[i][j].Neighbors[2] = TryGetTile(j, i - 1);
                Tiles[i][j].Neighbors[3] = TryGetTile(j - 1, i);
            }
        }
    }

    Tile InstantiateTile(int xPos, int zPos)
    {
        var tileGameObject = Instantiate(TileModel);
        tileGameObject.name = string.Format("Tile ({1}, {0})", xPos, zPos);
        tileGameObject.transform.parent = TilesContainer.transform;
        tileGameObject.transform.localPosition = GetLocalPosition(xPos, zPos);
        tileGameObject.transform.localScale = Vector3.one * Scale;

        var tile = tileGameObject.GetComponent<Tile>();
        tile.xPos = xPos;
        tile.zPos = zPos;
        tile.Manager = this;

        return tile;
    }

    public Vector3 GetLocalPosition(int xPos, int zPos)
    {
        var localPosition = new Vector3(xPos, 0, zPos);
        localPosition -= Centered ? new Vector3(Width, 0, Length) / 2.0f : Vector3.zero;
        localPosition *= Scale;
        localPosition += new Vector3(Scale, 0, Scale) / 2;
        return localPosition;
    }

    public Vector3 GetWorldPosition(int xPos, int zPos)
    {
        return GetLocalPosition(xPos, zPos) + transform.position;
    }

    bool IsWithinBounds(int i, int j)
    {
        if (j >= 0 && j < Width && i >= 0 && i < Length)
        {
            return true;
        }
        return false;
    }

    Tile TryGetTile(int j, int i)
    {
        if (IsWithinBounds(i, j))
        {
            return Tiles[i][j];
        }
        return null;
    }

    public Vector3 ClampPosition(Vector3 pos)
    {
        pos.x = (Centered ? Mathf.Clamp(pos.x, -Width * Scale / 2.0f, Width * Scale / 2.0f) : Mathf.Clamp(pos.x, 0, Width * Scale));
        pos.z = (Centered ? Mathf.Clamp(pos.z, -Length * Scale / 2.0f, Length * Scale / 2.0f) : Mathf.Clamp(pos.z, 0, Length * Scale));
        return pos;
    }

    public Tile GetTileFromLocalPosition(Vector3 pos)
    {
        int posX = (int)((pos.x + (Centered ? (int)(Width * Scale / 2.0f) : 0)) / Scale);
        int posZ = (int)((pos.z + (Centered ? (int)(Length * Scale / 2.0f) : 0)) / Scale);
        posX = Mathf.Clamp(posX, 0, Width - 1);
        posZ = Mathf.Clamp(posZ, 0, Length - 1);
        return TryGetTile(posX, posZ);
    }

    public void ComputeFields(Tile tile)
    {
        if (!IsWithinBounds(tile.zPos, tile.xPos) && !tile.Obstacle)
        {
            Debug.Log(tile + " is not within bounds!");
        }

        tile.DistanceField = new int[Length][];
        tile.VectorField = new Vector3[Length][];
        for (int i = 0; i < Length; ++i)
        {
            tile.DistanceField[i] = new int[Width];
            tile.VectorField[i] = new Vector3[Width];

        }

        for (int i = 0; i < 15; ++i)
        {
            Tiles[Random.Range(0, Length)][Random.Range(0, Width)].Obstacle = true;
        }

        for (int i = 0; i < Length; ++i)
        {
            for (int j = 0; j < Width; ++j)
            {
                tile.DistanceField[i][j] = -1;
                if (Tiles[i][j].Obstacle)
                {
                    tile.DistanceField[i][j] = int.MaxValue;
                }
            }
        }

        Brushfire(tile.xPos, tile.zPos, 0, tile);

        for (int i = 0; i < Length; ++i)
        {
            for (int j = 0; j < Width; ++j)
            {
                if (!Tiles[i][j].Obstacle)
                {
                    var UpNeighbor = Tiles[i][j].Neighbors[(int)Direction.Up];
                    var RightNeighbor = Tiles[i][j].Neighbors[(int)Direction.Right];
                    var DownNeighbor = Tiles[i][j].Neighbors[(int)Direction.Down];
                    var LeftNeighbor = Tiles[i][j].Neighbors[(int)Direction.Left];

                    int distanceUpNeighbor;
                    int distanceRightNeighbor;
                    int distanceDownNeighbor;
                    int distanceLeftNeighbor;

                    if (!UpNeighbor || UpNeighbor.Obstacle)
                        distanceUpNeighbor = tile.DistanceField[i][j];
                    else
                        distanceUpNeighbor = tile.DistanceField[UpNeighbor.zPos][UpNeighbor.xPos];

                    if (!RightNeighbor || RightNeighbor.Obstacle)
                        distanceRightNeighbor = tile.DistanceField[i][j];
                    else
                        distanceRightNeighbor = tile.DistanceField[RightNeighbor.zPos][RightNeighbor.xPos];

                    if (!DownNeighbor || DownNeighbor.Obstacle)
                        distanceDownNeighbor = tile.DistanceField[i][j];
                    else
                        distanceDownNeighbor = tile.DistanceField[DownNeighbor.zPos][DownNeighbor.xPos];

                    if (!LeftNeighbor || LeftNeighbor.Obstacle)
                        distanceLeftNeighbor = tile.DistanceField[i][j];
                    else
                        distanceLeftNeighbor = tile.DistanceField[LeftNeighbor.zPos][LeftNeighbor.xPos];

                    var HorizontalDelta = distanceLeftNeighbor - distanceRightNeighbor;
                    var VerticalDelta = -distanceUpNeighbor + distanceDownNeighbor;

                    tile.VectorField[i][j] = new Vector3(HorizontalDelta, 0, VerticalDelta);
                }
            }
        }

        var array = "";
        for (int i = 0; i < Length; ++i)
        {
            for (int j = 0; j < Width; ++j)
            {
                //array += tile.DistanceField[i][j] + (tile.DistanceField[i][j] > 1000 ? "\t" : "\t\t\t");
                //array += tile.VectorField[i][j] + "\t";
            }
            array += "\r\n";
        }
        //Debug.Log(array);

        tile.Computed = true;
    }

    void Brushfire(int x, int z, int distance, Tile tile)
    {
        if (IsWithinBounds(z, x))
        {
            if (tile.DistanceField[z][x] == -1)
            {
                tile.DistanceField[z][x] = distance;
                List<Tile> borderTiles = new List<Tile>(tile.Neighbors);
                do
                {
                    distance++;
                    var newBorderTiles = new List<Tile>(borderTiles.Count * 3);
                    foreach (Tile borderTile in borderTiles)
                    {
                        if (tile.DistanceField[borderTile.zPos][borderTile.xPos] == -1)
                        {
                            tile.DistanceField[borderTile.zPos][borderTile.xPos] = distance;
                            foreach (Tile borderNeighboringTile in borderTile.Neighbors)
                            {
                                if (borderNeighboringTile != null && !borderNeighboringTile.Obstacle)
                                {
                                    newBorderTiles.Add(borderNeighboringTile);
                                }
                            }
                        }
                    }
                    borderTiles = newBorderTiles;
                } while (borderTiles.Count != 0);
                tile.maxDistance = distance;
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position + (Centered ? Vector3.zero : new Vector3(Width, 0, Length) * Scale / 2), new Vector3(Width, 0, Length) * Scale);
    }
}

