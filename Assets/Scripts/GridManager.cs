using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[ExecuteInEditMode]
public class GridManager : MonoBehaviour
{
    [Range(1,128)]
    public int Length=8;
    [Range(1,128)]
    public int Width=8;
    [Range(0.1f,20f)]
    public float Scale=1;
    public int RandomOccupiedTiles = 16;
    public bool Centered=true;

    public bool CornerCorrection = true;
    public GameObject TileModel;
    public int[] TileMatrix;
    public Tile[] Tiles;

    public List<Actor> actors=new List<Actor>();
    [HideInInspector]
    public GameObject TilesContainer;

    void Update()
    {
        transform.localScale = Vector3.one * Scale / 2;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene("Menu");
        }
    }

    public void InitializeTiles()
    {
        if (TilesContainer)
        {
            DestroyImmediate(TilesContainer);
        }

        TilesContainer = new GameObject("Tiles");
        TilesContainer.transform.parent = transform;

        Tiles = new Tile[Length * Width];
        for (int i = 0; i < Length; ++i)
        {
            for (int j = 0; j < Width; ++j)
            {
                Tiles[i * Width + j] = InstantiateTile(j, i);
            }
        }

        for (int i = 0; i < RandomOccupiedTiles; ++i)
        {
            Tiles[Random.Range(0, Length * Width)].Obstacle = true;
        }

        for (int i = 0; i < Length; ++i)
        {
            for (int j = 0; j < Width; ++j)
            {
                Tiles[i * Width + j].Neighbors[0] = TryGetTile(j, i + 1);
                Tiles[i * Width + j].Neighbors[1] = TryGetTile(j + 1, i);
                Tiles[i * Width + j].Neighbors[2] = TryGetTile(j, i - 1);
                Tiles[i * Width + j].Neighbors[3] = TryGetTile(j - 1, i);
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
            return Tiles[i * Width + j];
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
        int posX = (int)((pos.x + (Centered ? (Width * Scale / 2.0f) : 0)) / Scale);
        int posZ = (int)((pos.z + (Centered ? (Length * Scale / 2.0f) : 0)) / Scale);
        posX = Mathf.Clamp(posX, 0, Width - 1);
        posZ = Mathf.Clamp(posZ, 0, Length - 1);
        return TryGetTile(posX, posZ);
    }

    public Tile GetRandomFreeTile()
    {
        Tile tempTile;
        do
        {
            tempTile = TryGetTile(Random.Range(0, Width - 1), Random.Range(0, Length - 1));
        } while (tempTile.Obstacle);
        return tempTile;
    }

    public void ComputeFields(Tile tile)
    {
        if (!IsWithinBounds(tile.zPos, tile.xPos) && !tile.Obstacle)
        {
            Debug.Log(tile + " is not within bounds!");
        }

        tile.DistanceField = new int[Length * Width];
        tile.VectorField = new Vector3[Length * Width];

        for (int i = 0; i < Length; ++i)
        {
            for (int j = 0; j < Width; ++j)
            {
                tile.DistanceField[i * Width + j] = -1;
                if (Tiles[i * Width + j].Obstacle)
                {
                    tile.DistanceField[i * Width + j] = int.MaxValue;
                }
            }
        }

        Brushfire(tile.xPos, tile.zPos, 0, tile);

        for (int i = 0; i < Length; ++i)
        {
            for (int j = 0; j < Width; ++j)
            {
                if (tile.DistanceField[i * Width + j] != -1 || tile.DistanceField[i * Width + j] != int.MaxValue)
                {
                    Tile currentTile = TryGetTile(j, i);

                    var HorizontalDelta = 0;
                    var VerticalDelta = 0;
                    int min = int.MaxValue - 1;
                    List<Direction> dir = new List<Direction>(2);
                    for (int k = 0; k < 4; ++k)
                    {
                        var currNeighbor = currentTile.Neighbors[k];
                        if (currNeighbor != null && !currNeighbor.Obstacle)
                        {
                            var currNeighborDistance = tile.DistanceField[currNeighbor.zPos * Width + currNeighbor.xPos];
                            if (currNeighborDistance < min)
                            {
                                min = currNeighborDistance;
                                dir.Clear();
                                dir.Add((Direction)k);
                            }
                            else if (currNeighborDistance == min)
                            {
                                dir.Add((Direction)k);
                            }
                        }
                    }

                    if (dir.Contains(Direction.Up))
                    {
                        VerticalDelta = 1;
                    }
                    else if (dir.Contains(Direction.Down))
                    {
                        VerticalDelta = -1;
                    }
                    else
                    {
                        VerticalDelta = 0;
                    }

                    if (dir.Contains(Direction.Right))
                    {
                        HorizontalDelta = 1;
                    }
                    else if (dir.Contains(Direction.Left))
                    {
                        HorizontalDelta = -1;
                    }
                    else
                    {
                        HorizontalDelta = 0;
                    }

                    if (CornerCorrection)
                    {
                        if (HorizontalDelta != 0 && VerticalDelta != 0)
                        {
                            Tile cornerCheckA = TryGetTile(j + VerticalDelta, i + HorizontalDelta);
                            Tile cornerCheckB = TryGetTile(j - VerticalDelta, i - HorizontalDelta);
                            if (cornerCheckA && cornerCheckA.Obstacle || cornerCheckB && cornerCheckB.Obstacle)
                            {
                                HorizontalDelta = 0;
                            }
                        }
                    }

                    tile.VectorField[i * Width + j] = new Vector3(HorizontalDelta, 0, VerticalDelta);
                }
                else
                {
                    tile.VectorField[i * Width + j] = Vector3.zero;
                }
            }
        }

        var array = "";
        for (int i = 0; i < Length; ++i)
        {
            for (int j = 0; j < Width; ++j)
            {
                //array += tile.DistanceField[i * Manager.Width + j] + (tile.DistanceField[i * Manager.Width + j] > 1000 ? "\t" : "\t\t\t");
                //array += tile.VectorField[i * Manager.Width + j] + "\t";
            }
            array += "\r\n";
        }
        //Debug.Log(array);
    }

    void Brushfire(int x, int z, int distance, Tile tile)
    {
        if (IsWithinBounds(z, x))
        {
            if (tile.DistanceField[z * Width + x] == -1)
            {
                tile.DistanceField[z * Width + x] = distance;
                List<Tile> borderTiles = new List<Tile>(tile.Neighbors);
                do
                {
                    distance++;
                    var newBorderTiles = new List<Tile>(borderTiles.Count * 3);
                    foreach (Tile borderTile in borderTiles)
                    {
                        if (borderTile && tile.DistanceField[borderTile.zPos * Width + borderTile.xPos] == -1)
                        {
                            tile.DistanceField[borderTile.zPos * Width + borderTile.xPos] = distance;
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
                tile.MaxDistance = distance;
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position + (Centered ? Vector3.zero : new Vector3(Width, 0, Length) * Scale / 2), new Vector3(Width, 0, Length) * Scale);
    }
}

