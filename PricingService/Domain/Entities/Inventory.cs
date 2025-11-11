using PricingService.Domain.Rules;

namespace PricingService.Domain.Entities;

public sealed class Inventory
{
    public int Id { get; }
    public string Name { get; }
    public bool IsSpecialActive { get; private set; } 
    public List<InventoryItem> Items { get; } = new();
    public List<PricingRule> Rules { get; } = new();



    public Inventory(int id, string name, bool isSpecialActive = false)
    {
        Id = id;
        Name = name;
        IsSpecialActive = isSpecialActive;
    }




    public void ActivateSpecial()
    {
        IsSpecialActive = true;
    }



    public void DeactivateSpecial()
    {
        IsSpecialActive = false;
    }

}
