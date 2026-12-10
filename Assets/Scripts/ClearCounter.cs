public class ClearCounter : BaseCounter
{
    public override void Interact(Player player)
    {
        if (!HasKitchenObject())
        {
            // Quầy trống
            if (player.HasKitchenObject())
            {
                player.GetKitchenObject().SetKitchenObjectParent(this);
            }
        }
        else
        {
            // Quầy có đồ
            if (player.HasKitchenObject())
            {
                if (player.GetKitchenObject().TryGetPlate(out PlateKitchenObject playerPlate))
                {
                    // Người chơi cầm đĩa: cho đồ trên quầy vào đĩa
                    if (playerPlate.TryAddIngredient(GetKitchenObject().GetKitchenObjectSO()))
                    {
                        GetKitchenObject().DestroySelf();
                    }
                }
                else
                {
                    // Người chơi cầm thứ khác; nếu quầy đang có đĩa thì cho đồ của người chơi vào đĩa
                    if (GetKitchenObject().TryGetPlate(out PlateKitchenObject counterPlate))
                    {
                        if (counterPlate.TryAddIngredient(player.GetKitchenObject().GetKitchenObjectSO()))
                        {
                            player.GetKitchenObject().DestroySelf();
                        }
                    }
                }
            }
            else
            {
                // Người chơi tay trống: nhặt đồ lên
                GetKitchenObject().SetKitchenObjectParent(player);
            }
        }
    }
}