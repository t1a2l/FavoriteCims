using System.Collections.Generic;
using FavoriteCims.Utils;
using FavoriteCims.Utils.Services;

namespace FavoriteCims.UI.Panels
{
    public partial class FavCimsVehiclePanelPT
    {
        private void RefreshOccupants()
        {
            if (!VehicleOccupantsService.TryRead(VehicleID, out VehicleOccupantsSnapshot snapshot))
            {
                ClosePanel();
                return;
            }

            // Called inside RunWithRowsPaused; rows keep the same dictionary reference.
            CimsOnPTVeh.Clear();

            var entries = new List<OccupantListEntry>();

            if (snapshot.Occupants.Count > 0)
            {
                entries.Add(OccupantListEntry.Header("Passengers", MyAtlas.FavCimsAtlas, "PassengerIcon", FavCimsLang.Text("VehiclePassengersTitle"), canCollapse: false));
            }

            foreach (var occupant in snapshot.Occupants)
            {
                CimsOnPTVeh[occupant.CitizenId] = VehicleID.Vehicle;
                entries.Add(OccupantListEntry.Occupant("Passengers", occupant.CitizenId, Citizen.Location.Moving));
            }

            occupantList.SetEntries(entries);
        }
    }
}