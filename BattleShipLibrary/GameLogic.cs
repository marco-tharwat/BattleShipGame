using BattleShipLibrary.Models;
using System;
using System.Collections.Generic;

namespace BattleShipLibrary
{
    public static class GameLogic
    {
        public static void InitializeGrid(PlayerInfoModel model)
        {
            List<string> letters = new List<string>
            {
                "A","B","C","D","E"
            };
            List<int> numbers = new List<int>
            {
                1,2,3,4,5
            };
            foreach (var letter in letters)
            {
                foreach (var number in numbers)
                {
                    AddGridSpot(model, letter, number);
                }
            }
        }

        public static int GetShotCount(PlayerInfoModel winner)
        {
            int shotsCounter = 0;
            foreach (var item in winner.ShotsGrid)
            {
                if (item.Status == GridSpotStatus.Miss || item.Status == GridSpotStatus.Hit)
                    shotsCounter++;
            }
            return shotsCounter;
        }

        public static bool PlaceShip(PlayerInfoModel model, string location)
        {
            bool output = false;
            (string row, int column) = SplitShotIntoRowAndColumn(location);

            bool isValidLocation = ValidGridLocation(model, row, column);
            bool isSpotOpen = ValidateShipLocation(model, row, column);

            if (isValidLocation && isSpotOpen)
            {
                model.ShipsLocations.Add(new GridSpotModel
                {
                    SpotLetter = row.ToUpper(),
                    SpotNumber = column,
                    Status = GridSpotStatus.Ship
                });
                output = true;
            }
            return output;
        }

        private static bool ValidateShipLocation(PlayerInfoModel model, string row, int column)
        {
            var spot = GetSpot(model.ShipsLocations, row, column);
            return spot == null;
        }

        private static bool ValidGridLocation(PlayerInfoModel model, string row, int column)
        {
            var spot = GetSpot(model.ShotsGrid, row, column);
            return spot != null;
        }

        public static (string row, int column) SplitShotIntoRowAndColumn(string shot)
        {
            if (shot.Length != 2)
            {
                throw new ArgumentException("This was an invalid shot location", "shot");
            }
            return (shot[0].ToString(), int.Parse(shot[1].ToString()));
        }

        public static bool PlayerStillActive(PlayerInfoModel player)
        {
            bool isActive = false;
            foreach (var ship in player.ShipsLocations)
            {
                if (ship.Status != GridSpotStatus.Sunk)
                {
                    isActive = true;
                }
            }
            return isActive;
        }

        private static void AddGridSpot(PlayerInfoModel model, string letter, int number)
        {
            GridSpotModel spot = new GridSpotModel
            {
                SpotLetter = letter,
                SpotNumber = number,
                Status = GridSpotStatus.Empty
            };
            model.ShotsGrid.Add(spot);
        }

        public static bool ValidateShot(PlayerInfoModel player, string row, int column)
        {
            var spot = GetSpot(player.ShotsGrid, row, column);
            return spot.Status == GridSpotStatus.Empty;

        }

        public static bool IdentifyShotResult(PlayerInfoModel opponent, string row, int column)
        {
            var spot = GetSpot(opponent.ShipsLocations, row, column);
            if (spot != null)
            {
                spot.Status = GridSpotStatus.Sunk;
                return true;
            }
            return false;
        }

        public static void MarkShotResult(PlayerInfoModel player, string row, int column, bool isAHit)
        {
            var spot = GetSpot(player.ShotsGrid, row, column);
            if (spot != null)
            {
                if (isAHit)
                    spot.Status = GridSpotStatus.Hit;
                else
                    spot.Status = GridSpotStatus.Miss;
            }
        }

        private static GridSpotModel GetSpot(List<GridSpotModel> ships, string row, int column)
        {
            foreach (var item in ships)
            {
                if (item.SpotLetter == row.ToUpper() && item.SpotNumber == column)
                {
                    return item;
                }
            }
            return null;
        }
    }
}
