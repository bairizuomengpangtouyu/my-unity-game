using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class 墙注册器 : MonoBehaviour
{
    public Tilemap 墙地图;

    private void Start()
    {
        占位.占位格.Clear();
        墙地图.CompressBounds(); // 压缩掉空白区域，避免遍历无用的格子
        var bounds = 墙地图.cellBounds;

        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector3Int 格子坐标 = new Vector3Int(x, y, 0);
                if (墙地图.HasTile(格子坐标)) // 这个格子有瓦片
                {
                    Vector3 世界坐标 = 墙地图.GetCellCenterWorld(格子坐标);
                    占位.占位格.Add(new Vector2Int(Mathf.RoundToInt(世界坐标.x), Mathf.RoundToInt(世界坐标.y)));
                }
            }
        }
    }
}