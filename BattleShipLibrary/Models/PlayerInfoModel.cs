using System.Collections.Generic;

namespace BattleShipLibrary.Models
{
    public class PlayerInfoModel
    {
        public string UserName { get; set; }
        public List<GridSpotModel> ShipsLocations { get; set; } = new List<GridSpotModel>();
        public List<GridSpotModel> ShotsGrid { get; set; } = new List<GridSpotModel>();

    }
}
