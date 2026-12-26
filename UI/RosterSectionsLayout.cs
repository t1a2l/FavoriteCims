using System.Collections.Generic;
using ColossalFramework.UI;
using FavoriteCims.Utils;
using FavoriteCims.Utils.Services;

namespace FavoriteCims.UI
{
    // Splits workers or students by where they are now.
    // This class owns the labels and the order of the sections only.
    public static class RosterSectionsLayout
    {
        public static void AddSections(List<OccupantListEntry> entries, string sectionKey, List<BuildingOccupant> occupants, Citizen.Location location, UITextureAtlas iconAtlas, string iconSprite, string presentLabel, string awayLabel, string unknownLabel)
        {
            if (occupants.Count == 0)
            {
                return;
            }

            var present = occupants.FindAll(occupant => occupant.IsPresent);
            var away = occupants.FindAll(occupant => !occupant.IsPresent && !occupant.IsPresenceUnknown);
            var unknown = occupants.FindAll(occupant => occupant.IsPresenceUnknown);

            AddSection(entries, sectionKey + "Present", present, location, iconAtlas, iconSprite, presentLabel);
            AddSection(entries, sectionKey + "Away", away, location, MyAtlas.FavCimsAtlas, "WorkersIcon", awayLabel);

            if (unknown.Count > 0)
            {
                AddSection(entries, sectionKey + "Unknown", unknown, location, MyAtlas.FavCimsAtlas, "WorkersIcon", unknownLabel);
            }
        }

        private static void AddSection(List<OccupantListEntry> entries, string sectionKey, List<BuildingOccupant> occupants, Citizen.Location location, UITextureAtlas iconAtlas, string iconSprite, string label)
        {
            entries.Add(OccupantListEntry.Header(sectionKey, iconAtlas, iconSprite, label + " (" + occupants.Count + ")"));

            foreach (var occupant in occupants)
            {
                entries.Add(OccupantListEntry.Occupant(sectionKey, occupant.CitizenId, location));
            }
        }
    }
}
