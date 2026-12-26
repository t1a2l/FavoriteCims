using System;
using System.Collections.Generic;
using ColossalFramework.UI;
using FavoriteCims.UI.PanelsRows;
using UnityEngine;

namespace FavoriteCims.UI
{
    /// <summary>
    /// Shows a list of any length with only as many rows as fit in the scroll panel.
    /// The rows are reused while scrolling. Every text component listens to the font texture rebuild event,
    /// and the game closes without an error when there are too many of them, so do not create a row per citizen.
    /// </summary>
    public sealed class OccupantListView
    {
        public const float RowHeight = 25f;

        private sealed class Slot
        {
            public OccupantHeaderRow Header;
            public CompactCitizenPanelRow Row;
        }

        private readonly UIScrollablePanel bodyRows;
        private readonly UIPanel contentArea;
        private readonly Func<CompactCitizenPanelRow> createRow;
        private readonly Action<CompactCitizenPanelRow, OccupantListEntry> bindRow;

        private readonly List<Slot> slots = [];
        private readonly List<OccupantListEntry> entries = [];
        private readonly List<OccupantListEntry> visibleEntries = [];
        private readonly HashSet<string> collapsedSections = [];

        private bool isRefreshing;

        /// <summary>The height of all headers and the citizens of the expanded sections.</summary>
        public float ContentHeight => visibleEntries.Count * RowHeight;

        public OccupantListView(UIScrollablePanel bodyRows, Func<CompactCitizenPanelRow> createRow, Action<CompactCitizenPanelRow, OccupantListEntry> bindRow)
        {
            this.bodyRows = bodyRows;
            this.createRow = createRow;
            this.bindRow = bindRow;

            bodyRows.autoLayout = false;
            bodyRows.autoReset = false;

            // Gives the scroll panel the height of the whole list, the rows only cover the visible part.
            contentArea = bodyRows.AddUIComponent<UIPanel>();
            contentArea.name = "ContentArea";
            contentArea.isInteractive = false;
            contentArea.size = new Vector2(bodyRows.width, 0f);
            contentArea.relativePosition = Vector3.zero;

            bodyRows.eventScrollPositionChanged += (component, value) => Refresh();
            bodyRows.eventSizeChanged += (component, value) => Refresh();
        }

        public void SetEntries(IEnumerable<OccupantListEntry> newEntries)
        {
            entries.Clear();
            entries.AddRange(newEntries);
            UpdateVisibleEntries();
        }

        /// <summary>Empties the list, expands every section and scrolls back to the top.</summary>
        public void Clear()
        {
            entries.Clear();
            collapsedSections.Clear();
            UpdateVisibleEntries();
        }

        private void UpdateVisibleEntries()
        {
            visibleEntries.Clear();

            foreach (var entry in entries)
            {
                if (entry.IsHeader || !collapsedSections.Contains(entry.SectionKey))
                {
                    visibleEntries.Add(entry);
                }
            }

            contentArea.height = ContentHeight;

            // The list can be shorter than before, the scroll panel keeps the position inside the new height.
            bodyRows.scrollPosition = bodyRows.scrollPosition;

            Refresh();
        }

        private void OnToggleClicked(string sectionKey)
        {
            if (!collapsedSections.Remove(sectionKey))
            {
                collapsedSections.Add(sectionKey);
            }

            UpdateVisibleEntries();
        }

        private void Refresh()
        {
            if (isRefreshing)
            {
                return;
            }

            isRefreshing = true;

            try
            {
                int neededSlots = Mathf.CeilToInt(bodyRows.height / RowHeight) + 1;

                while (slots.Count < neededSlots)
                {
                    slots.Add(new Slot());
                }

                float scrollOffset = bodyRows.scrollPosition.y;
                int firstEntry = Mathf.FloorToInt(scrollOffset / RowHeight);

                // An entry keeps its slot while it is in view, so scrolling only changes the rows that come into view.
                for (int entryIndex = firstEntry; entryIndex < firstEntry + slots.Count; entryIndex++)
                {
                    ShowEntry(slots[entryIndex % slots.Count], entryIndex, entryIndex * RowHeight - scrollOffset);
                }
            }
            finally
            {
                isRefreshing = false;
            }
        }

        private void ShowEntry(Slot slot, int entryIndex, float top)
        {
            bool isUsed = entryIndex < visibleEntries.Count;
            bool isHeader = isUsed && visibleEntries[entryIndex].IsHeader;

            if (!isHeader && slot.Header != null)
            {
                slot.Header.Hide();
            }

            if ((!isUsed || isHeader) && slot.Row != null)
            {
                slot.Row.Hide();
                slot.Row.citizen = 0;
            }

            if (!isUsed)
            {
                return;
            }

            var entry = visibleEntries[entryIndex];

            if (isHeader)
            {
                if (slot.Header == null)
                {
                    slot.Header = bodyRows.AddUIComponent<OccupantHeaderRow>();
                    slot.Header.ToggleClicked += OnToggleClicked;
                }

                slot.Header.Display(entry, !collapsedSections.Contains(entry.SectionKey));
                slot.Header.relativePosition = new Vector3(0f, top);
                slot.Header.Show();
                return;
            }

            slot.Row ??= createRow();

            bool isOtherCitizen = slot.Row.citizen != entry.CitizenId;

            bindRow(slot.Row, entry);
            slot.Row.citizen = entry.CitizenId;

            if (isOtherCitizen)
            {
                slot.Row.firstRun = true;
            }

            slot.Row.relativePosition = new Vector3(0f, top);
            slot.Row.Show();
        }
    }
}
