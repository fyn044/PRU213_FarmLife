using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public InventoryManager inventoryManager;
    private TileManager tileManager;

    private void Start()
    {
        tileManager = GameManager.instance.tileManager;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (tileManager != null)
            {
                Vector3Int position = new Vector3Int((int)transform.position.x, (int)transform.position.y, 0);

                string tileName = tileManager.GetTileName(position);
<<<<<<< HEAD

                if (!string.IsNullOrWhiteSpace(tileName))
                {
                    if (tileName == "interactable" && inventoryManager.toolbar.selectedSlot.itemName == "Hoe")
                    {
                        tileManager.SetInteracted(position);
=======
                string tileState = tileManager.GetTileState(position);
                string selectedItem = inventoryManager.toolbar.selectedSlot.itemName;

                if (!string.IsNullOrWhiteSpace(tileName))
                {
                    // 1. CUỐC ĐẤT: Đứng trên đất cỏ + Cầm Cuốc
                    if (tileName == "interactable" && tileState == "" && selectedItem == "Hoe")
                    {
                        tileManager.PlowTile(position);
                    }
                    // 2. TRỒNG CÂY: Đứng trên đất đã cuốc + Cầm Hạt giống (Lưu ý sửa chữ "Carrot Seed" cho đúng tên Item của ông)
                    else if (tileState == "plowed" && selectedItem == "Carrot Seed")
                    {
                        tileManager.PlantSeed(position);
                        inventoryManager.toolbar.selectedSlot.RemoveItem(); // Trừ đi 1 hạt giống trên tay
                    }
                    // 3. THU HOẠCH: Đứng trên cây đã lớn (Không cần cầm gì cũng thu hoạch được)
                    else if (tileState == "grown")
                    {
                        // Tìm Item củ cà rốt trong kho dữ liệu (Lưu ý sửa chữ "Carrot" cho đúng tên Item của ông)
                        Item harvestedItem = GameManager.instance.itemManager.GetItemByName("Carrot");

                        if (harvestedItem != null)
                        {
                            // Ném thẳng vào balo
                            inventoryManager.Add("backpack", harvestedItem);
                            // Xóa cây trên đất
                            tileManager.Harvest(position);
                            Debug.Log("Đã thu hoạch thành công!");
                        }
>>>>>>> 42fc16769c9a5646dd9b834ef42c8599935690d5
                    }
                }
            }
        }
    }

<<<<<<< HEAD
=======
    // Giữ nguyên các hàm DropItem cũ của ông ở dưới này
>>>>>>> 42fc16769c9a5646dd9b834ef42c8599935690d5
    public void DropItem(Item item)
    {
        Vector2 spawnLocation = transform.position;
        Vector2 spawnOffset = Random.insideUnitCircle * 1.25f;

        Item droppedItem = Instantiate(item, spawnLocation + spawnOffset, Quaternion.identity);
        droppedItem.rb2d.AddForce(spawnOffset * .2f, ForceMode2D.Impulse);
    }

    public void DropItem(Item item, int numToDrop)
    {
        for (int i = 0; i < numToDrop; i++)
        {
            DropItem(item);
        }
    }
<<<<<<< HEAD
}
=======
}
>>>>>>> 42fc16769c9a5646dd9b834ef42c8599935690d5
