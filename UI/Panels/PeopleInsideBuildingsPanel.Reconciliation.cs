using System.Collections.Generic;
using ColossalFramework;
using ColossalFramework.UI;
using FavoriteCims.Utils;
using FavoriteCims.Utils.Services;

namespace FavoriteCims.UI.Panels
{
    public partial class PeopleInsideBuildingsPanel
    {
        private void RefreshFromSnapshot(BuildingOccupantsSnapshot snapshot)
        {
            titleBuildingName.text = snapshot.Title;

            var entries = new List<OccupantListEntry>();

            AddHouseholds(entries, snapshot);
            AddWorkers(entries, snapshot);
            AddStudents(entries, snapshot);
            AddVisitors(entries, snapshot);
            AddHotelRooms(entries, snapshot);

            CimsOnBuilding.Clear();

            foreach (var entry in entries)
            {
                if (!entry.IsHeader)
                {
                    CimsOnBuilding[entry.CitizenId] = BuildingID.Building;
                }
            }

            occupantList.SetEntries(entries);

            WorkersCount = snapshot.PresentWorkerCount;
            StudentsCount = snapshot.PresentStudentCount;
            VisitorsCount = snapshot.PresentVisitorCount;
            HotelGuestsCount = snapshot.RegisteredHotelGuestCount;
        }

        private static void AddHouseholds(List<OccupantListEntry> entries, BuildingOccupantsSnapshot snapshot)
        {
            int householdCount = 0;

            foreach (var household in snapshot.ResidentGroups)
            {
                if (household.Members.Count == 0) continue;

                string sectionKey = "Household" + householdCount;
                householdCount++;

                entries.Add(OccupantListEntry.Header(sectionKey, MyAtlas.FavCimsAtlas, "HomeIcon", FavCimsLang.Text("BuildingHouseholdTitle") + " " + householdCount));
                AddOccupants(entries, sectionKey, household.Members, Citizen.Location.Home);
            }
        }

        private static void AddWorkers(List<OccupantListEntry> entries, BuildingOccupantsSnapshot snapshot)
        {
            RosterSectionsLayout.AddSections(entries, "Workers", snapshot.Workers, Citizen.Location.Work, MyAtlas.FavCimsAtlas, "WorkersIcon",
                FavCimsLang.Text("BuildingWorkersPresentTitle"), FavCimsLang.Text("BuildingWorkersAwayTitle"), FavCimsLang.Text("BuildingWorkersUnknownTitle"));
        }

        private void AddStudents(List<OccupantListEntry> entries, BuildingOccupantsSnapshot snapshot)
        {
            bool isUniversity = FavCimsCore.IsUniversity(BuildingID.Building);

            string presentTitle = FavCimsLang.Text(isUniversity ? "BuildingUniversityStudentsPresentTitle" : "BuildingSchoolStudentsPresentTitle");
            string awayTitle = FavCimsLang.Text(isUniversity ? "BuildingUniversityStudentsAwayTitle" : "BuildingSchoolStudentsAwayTitle");

            RosterSectionsLayout.AddSections(entries, "Students", snapshot.Students, Citizen.Location.Work, UIView.GetAView().defaultAtlas, "IconPolicySchoolsOut",
                presentTitle, awayTitle, FavCimsLang.Text("BuildingStudentsUnknownTitle"));
        }

        private void AddVisitors(List<OccupantListEntry> entries, BuildingOccupantsSnapshot snapshot)
        {
            if (!snapshot.HasVisitors)
            {
                return;
            }

            entries.Add(CreateVisitorHeader("Visitors"));
            AddOccupants(entries, "Visitors", snapshot.Visitors, Citizen.Location.Visit);
        }

        private static void AddHotelRooms(List<OccupantListEntry> entries, BuildingOccupantsSnapshot snapshot)
        {
            for (int i = 0; i < snapshot.HotelGuests.Count; i++)
            {
                var guest = snapshot.HotelGuests[i];
                string sectionKey = "HotelRoom" + i;

                entries.Add(OccupantListEntry.Header(sectionKey, MyAtlas.FavCimsAtlas, "HomeIcon", FavCimsLang.Text(GetHotelRoomTitleKey(guest.UnitId)) + " " + (i + 1)));
                entries.Add(OccupantListEntry.Occupant(sectionKey, guest.CitizenId, Citizen.Location.Hotel));
            }
        }

        private static void AddOccupants(List<OccupantListEntry> entries, string sectionKey, List<BuildingOccupant> occupants, Citizen.Location location)
        {
            foreach (var occupant in occupants)
            {
                entries.Add(OccupantListEntry.Occupant(sectionKey, occupant.CitizenId, location));
            }
        }

        // CombinedAIS and Real Time keep the room type in the goods value of the hotel units, it is 0 without them.
        private static string GetHotelRoomTitleKey(uint unitId)
        {
            return Singleton<CitizenManager>.instance.m_units.m_buffer[(int)unitId].m_goods switch
            {
                1 => "BuildingHotelStandardRoomTitle",
                2 => "BuildingHotelComfortRoomTitle",
                3 => "BuildingHotelSuiteTitle",
                _ => "BuildingHotelRoomTitle",
            };
        }
    }
}