using JourneyToTheWest.Data;

namespace JourneyToTheWest.Systems
{
    public class InventorySystem
    {
        private readonly ResourceState resources;

        public InventorySystem(ResourceState resources)
        {
            this.resources = resources;
        }

        public string GetInteriorSummary()
        {
            return $"主粮 {ResourceVisuals.ToTierLabel(resources.Flour)} / 肉 {ResourceVisuals.ToTierLabel(resources.Meat)} / 菜 {ResourceVisuals.ToTierLabel(resources.Vegetables)} / 燃料 {ResourceVisuals.ToTierLabel(resources.Fuel)} / 工具 {resources.Tools} / 木板 {resources.Lumber} / 药物 {resources.Medicine}";
        }
    }
}
