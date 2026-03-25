using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileManager : MonoBehaviour
{
    public Tilemap interactableMap;
    public Tile hiddenInteractableTile;
    public Tile plowedTile;

<<<<<<< HEAD
=======
    [Header("Crop Tiles")]
    public Tile seededTile; // Thêm hình ảnh đất có gieo hạt
    public Tile grownTile;  // Thêm hình ảnh cây đã lớn

    // Cuốn sổ ghi chép trạng thái của từng ô đất: "plowed" (đã cuốc), "seeded" (đã gieo), "grown" (đã lớn)
    public Dictionary<Vector3Int, string> tileStates = new Dictionary<Vector3Int, string>();

>>>>>>> 42fc16769c9a5646dd9b834ef42c8599935690d5
    void Start()
    {
        foreach (var position in interactableMap.cellBounds.allPositionsWithin)
        {
            TileBase tile = interactableMap.GetTile(position);

            if (tile != null && tile.name == "interactable_visible")
            {
                interactableMap.SetTile(position, hiddenInteractableTile);
            }
        }
    }

<<<<<<< HEAD
    public void SetInteracted(Vector3Int position)
    {
        interactableMap.SetTile(position, plowedTile);
    }

=======
>>>>>>> 42fc16769c9a5646dd9b834ef42c8599935690d5
    public string GetTileName(Vector3Int position)
    {
        if (interactableMap != null)
        {
            TileBase tile = interactableMap.GetTile(position);
<<<<<<< HEAD

            if (tile != null)
            {
                return tile.name;
            }
        }

        return "";
    }
}
=======
            if (tile != null) return tile.name;
        }
        return "";
    }

    // Lấy trạng thái hiện tại của ô đất
    public string GetTileState(Vector3Int position)
    {
        if (tileStates.ContainsKey(position)) return tileStates[position];
        return "";
    }

    // 1. Hành động Cuốc đất
    public void PlowTile(Vector3Int position)
    {
        interactableMap.SetTile(position, plowedTile);
        tileStates[position] = "plowed";
    }

    // 2. Hành động Trồng cây
    public void PlantSeed(Vector3Int position)
    {
        interactableMap.SetTile(position, seededTile);
        tileStates[position] = "seeded";

        // Gọi phép thuật cho cây tự lớn sau 5 giây (Ông có thể đổi số 5 thành bao nhiêu tuỳ ý)
        StartCoroutine(GrowCrop(position));
    }

    private IEnumerator GrowCrop(Vector3Int position)
    {
        yield return new WaitForSeconds(5f);
        // Sau 5s, nếu đất vẫn đang có hạt giống thì biến thành cây lớn
        if (tileStates.ContainsKey(position) && tileStates[position] == "seeded")
        {
            interactableMap.SetTile(position, grownTile);
            tileStates[position] = "grown";
        }
    }

    // 3. Hành động Thu hoạch
    public void Harvest(Vector3Int position)
    {
        // Thu hoạch xong thì trả lại ô đất đã cuốc để trồng tiếp
        interactableMap.SetTile(position, plowedTile);
        tileStates[position] = "plowed";
    }
}
>>>>>>> 42fc16769c9a5646dd9b834ef42c8599935690d5
