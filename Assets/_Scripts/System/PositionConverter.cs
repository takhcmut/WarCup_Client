using UnityEngine;

public class PositionConverter
{
    private readonly Vector3 _cornerA;
    private readonly float _cellSize;
    private readonly int _width;
    private readonly int _height;
    
    public float CellSize => _cellSize;
    
    public PositionConverter(ExportGrid exportGrid)
    {
        _cornerA = exportGrid.CornerA;
        _cellSize = exportGrid.cellsize;
        _width = exportGrid.width;
        _height = exportGrid.height;
    }
    
    public Vector3 GridIndexToWorldPosition(Vector2Int gridIndex)
    {
        // Vị trí X = vị trí góc + (số cột * kích thước ô) + nửa kích thước ô
        float xPos = _cornerA.x + (gridIndex.y * _cellSize) + (_cellSize / 2f);

        // Vị trí Y = vị trí góc - (số hàng * kích thước ô) - nửa kích thước ô
        // Dấu trừ vì hàng (row) tăng dần xuống dưới, trong khi trục Y của Unity tăng dần lên trên.
        float zPos = _cornerA.z - (gridIndex.x * _cellSize) - (_cellSize / 2f);

        return new Vector3(xPos, 0, zPos);
    }
    
    public Vector2Int WorldPositionToGridIndex(Vector3 worldPosition)
    {
        // Tính khoảng cách tương đối so với góc tham chiếu
        float relativeX = worldPosition.x - _cornerA.x;
        float relativeY = _cornerA.z - worldPosition.z;

        // Chia cho kích thước ô để tìm ra chỉ số, sau đó làm tròn xuống.
        int col = Mathf.FloorToInt(relativeX / _cellSize);
        int row = Mathf.FloorToInt(relativeY / _cellSize);

        // Kẹp giá trị để đảm bảo nó luôn nằm trong phạm vi hợp lệ của grid
        col = Mathf.Clamp(col, 0, _width - 1);
        row = Mathf.Clamp(row, 0, _height - 1);

        return new Vector2Int(row, col);
    }
}