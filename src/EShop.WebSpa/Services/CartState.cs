namespace EShop.WebSpa.Services;

public class CartState
{
    public int ItemCount { get; private set; }
    public event Action? OnChange;

    public void SetCount(int count)
    {
        ItemCount = count;
        OnChange?.Invoke();
    }
}
