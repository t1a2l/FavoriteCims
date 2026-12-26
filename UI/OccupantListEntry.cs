using ColossalFramework.UI;

namespace FavoriteCims.UI
{
    /// <summary>One line of an occupant list: a section header, or a citizen that belongs to the header above it.</summary>
    public struct OccupantListEntry
    {
        /// <summary>Identifies the section, so it stays collapsed when the list is filled again.</summary>
        public string SectionKey;

        public bool IsHeader;
        public bool CanCollapse;
        public UITextureAtlas IconAtlas;
        public string IconSprite;
        public string Text;

        public uint CitizenId;
        public Citizen.Location Location;

        public static OccupantListEntry Header(string sectionKey, UITextureAtlas iconAtlas, string iconSprite, string text, bool canCollapse = true)
        {
            return new OccupantListEntry
            {
                SectionKey = sectionKey,
                IsHeader = true,
                CanCollapse = canCollapse,
                IconAtlas = iconAtlas,
                IconSprite = iconSprite,
                Text = text
            };
        }

        public static OccupantListEntry Occupant(string sectionKey, uint citizenId, Citizen.Location location)
        {
            return new OccupantListEntry
            {
                SectionKey = sectionKey,
                CitizenId = citizenId,
                Location = location
            };
        }
    }
}
