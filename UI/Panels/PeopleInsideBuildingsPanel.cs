using System;
using System.Collections.Generic;
using ColossalFramework;
using ColossalFramework.UI;
using FavoriteCims.UI.PanelsRows;
using FavoriteCims.Utils;
using FavoriteCims.Utils.Services;
using UnityEngine;

namespace FavoriteCims.UI.Panels
{
    public partial class PeopleInsideBuildingsPanel : UIPanel
    {
        private const float RefreshInterval = 0.5f;

        private float refreshTimer = RefreshInterval;

        private bool hasActiveBuilding;

        public bool Wait
        {
            get => rowContext.IsUpdating;
            set => rowContext.IsUpdating = value;
        }

        public InstanceID BuildingID;

        public UIPanel RefPanel;

        public Dictionary<uint, uint> CimsOnBuilding => rowContext.Citizens;

        public int WorkersCount;
        public int StudentsCount;
        public int VisitorsCount;
        public int HotelGuestsCount;

        private readonly BuildingManager buildingManager = Singleton<BuildingManager>.instance;

        private UIPanel title;
        private UITextureSprite titleBackground;
        private UIButton titleBuildingName;

        private UIPanel body;
        private UITextureSprite bodyBackground;
        private UIScrollablePanel bodyRows;

        private UIPanel footer;
        private UITextureSprite footerBackground;

        private UIScrollablePanel scrollPanel;
        private UIScrollbar scrollbar;
        private UISlicedSprite scrollbarTrack;
        private UISlicedSprite scrollbarThumb;

        private UIComponent escButton;
        private MouseEventHandler escClickHandler;

        private readonly CompactCitizenRowContext rowContext = new();

        private OccupantListView occupantList;

        public override void Awake()
        {
            try
            {
                base.Awake();

                width = 250f;
                height = 0f;
                name = "FavCimsPeopleInsideBuildingsPanel";
                absolutePosition = Vector3.zero;
                Hide();

                CreateTitle();
                CreateBody();
                CreateScrollbar();
                CreateFooter();

                occupantList = new OccupantListView(bodyRows, CreateRow, BindRow);

                SubscribeEscHandler();
            }
            catch (Exception ex)
            {
                Utils.Debug.Error("Building Panel Awake(): " + ex);
            }
        }

        private void CreateTitle()
        {
            title = AddUIComponent<UIPanel>();
            title.name = "PeopleInsideBuildingsPanelTitle";
            title.width = width;
            title.height = 41f;
            title.relativePosition = Vector3.zero;

            titleBackground = title.AddUIComponent<UITextureSprite>();
            titleBackground.name = "PeopleInsideBuildingsPanelTitleBG";
            titleBackground.width = title.width;
            titleBackground.height = title.height;
            titleBackground.texture = TextureDB.VehiclePanelTitleBackground;
            titleBackground.relativePosition = Vector3.zero;

            titleBuildingName = title.AddUIComponent<UIButton>();
            titleBuildingName.name = "PeopleInsideBuildingsPanelName";
            titleBuildingName.width = title.width;
            titleBuildingName.height = title.height;
            titleBuildingName.textVerticalAlignment = UIVerticalAlignment.Middle;
            titleBuildingName.textHorizontalAlignment = UIHorizontalAlignment.Center;
            titleBuildingName.playAudioEvents = false;
            titleBuildingName.font = UIDynamicFont.FindByName("OpenSans-Regular");
            titleBuildingName.font.size = 15;
            titleBuildingName.textScale = 1f;
            titleBuildingName.wordWrap = true;
            titleBuildingName.textPadding = new RectOffset(5, 5, 0, 0);
            titleBuildingName.textColor = new Color32(204, 204, 51, 40);
            titleBuildingName.useDropShadow = true;
            titleBuildingName.dropShadowOffset = new Vector2(1f, -1f);
            titleBuildingName.dropShadowColor = new Color32(0, 0, 0, 0);
            titleBuildingName.relativePosition = Vector3.zero;
        }

        private void CreateBody()
        {
            body = AddUIComponent<UIPanel>();
            body.name = "PeopleInsideBuildingsBody";
            body.width = width;
            body.height = 0f;
            body.autoLayoutDirection = LayoutDirection.Vertical;
            body.autoLayout = true;
            body.clipChildren = true;
            body.relativePosition = new Vector3(0f, title.height);

            bodyBackground = body.AddUIComponent<UITextureSprite>();
            bodyBackground.name = "PeopleInsideBuildingsDataContainer";
            bodyBackground.width = body.width;
            bodyBackground.height = body.height;
            bodyBackground.texture = TextureDB.VehiclePanelBackground;
            bodyBackground.relativePosition = Vector3.zero;

            bodyRows = bodyBackground.AddUIComponent<UIScrollablePanel>();
            bodyRows.name = "BodyRows";
            bodyRows.width = bodyBackground.width - 24f;
            bodyRows.relativePosition = new Vector3(12f, 0f);
        }

        private void CreateScrollbar()
        {
            scrollPanel = bodyBackground.AddUIComponent<UIScrollablePanel>();
            scrollPanel.name = "BodyPanelScrollBar";
            scrollPanel.width = 10f;
            scrollPanel.relativePosition = new Vector3(bodyRows.width + 12f, 0f);

            scrollbar = scrollPanel.AddUIComponent<UIScrollbar>();
            scrollbar.name = "BodyScrollBar";
            scrollbar.width = 10f;
            scrollbar.orientation = UIOrientation.Vertical;
            scrollbar.pivot = UIPivotPoint.TopRight;
            scrollbar.AlignTo(scrollbar.parent, UIAlignAnchor.TopRight);
            scrollbar.minValue = 0f;
            scrollbar.value = 0f;
            scrollbar.incrementAmount = 25f;

            scrollbarTrack = scrollbar.AddUIComponent<UISlicedSprite>();
            scrollbarTrack.name = "BodyScrollBarTrackSprite";
            scrollbarTrack.autoSize = true;
            scrollbarTrack.fillDirection = UIFillDirection.Vertical;
            scrollbarTrack.atlas = MyAtlas.FavCimsAtlas;
            scrollbarTrack.spriteName = "ScrollbarTrack";
            scrollbarTrack.relativePosition = scrollbar.relativePosition;

            scrollbar.trackObject = scrollbarTrack;

            scrollbarThumb = scrollbar.AddUIComponent<UISlicedSprite>();
            scrollbarThumb.name = "BodyScrollBarThumbSprite";
            scrollbarThumb.autoSize = true;
            scrollbarThumb.width = scrollbarThumb.parent.width;
            scrollbarThumb.fillDirection = UIFillDirection.Vertical;
            scrollbarThumb.atlas = MyAtlas.FavCimsAtlas;
            scrollbarThumb.spriteName = "ScrollbarThumb";
            scrollbarThumb.relativePosition = scrollbar.relativePosition;

            scrollbar.thumbObject = scrollbarThumb;
            bodyRows.verticalScrollbar = scrollbar;

            bodyRows.eventMouseWheel += OnBodyRowsMouseWheel;
        }

        private void CreateFooter()
        {
            footer = AddUIComponent<UIPanel>();
            footer.name = "PeopleInsideBuildingsPanelFooter";
            footer.width = width;
            footer.height = 12f;
            footer.relativePosition = new Vector3(0f, title.height + body.height);

            footerBackground = footer.AddUIComponent<UITextureSprite>();
            footerBackground.name = "PeopleInsideBuildingsPanelFooterBackground";
            footerBackground.width = footer.width;
            footerBackground.height = footer.height;
            footerBackground.texture = TextureDB.VehiclePanelFooterBackground;
            footerBackground.relativePosition = Vector3.zero;
        }

        private void SubscribeEscHandler()
        {
            escButton = UIView.Find("Esc");

            if (escButton == null)
            {
                return;
            }

            escClickHandler = OnEscClicked;
            escButton.eventClick += escClickHandler;
        }

        private void OnBodyRowsMouseWheel(UIComponent component, UIMouseEventParameter eventParam)
        {
            int direction = Math.Sign(eventParam.wheelDelta);
            bodyRows.scrollPosition += new Vector2(0f, direction * -1 * scrollbar.incrementAmount);
        }

        private void OnEscClicked(UIComponent component, UIMouseEventParameter eventParam)
        {
            Hide();
        }

        /// <summary>Shows the occupants of a building next to its info panel.</summary>
        public void Open(InstanceID building, UIPanel sourcePanel)
        {
            // The panel is shared by all building info panels, so it can still hold another building.
            ClearPanel();

            BuildingID = building;
            RefPanel = sourcePanel;
            refreshTimer = RefreshInterval;

            Show();
        }

        public override void Update()
        {
            if (FavCimsMainClass.UnLoading)
            {
                return;
            }

            if (!isVisible)
            {
                ClearPanel();
                return;
            }

            if (RefPanel == null || !RefPanel.isVisible)
            {
                ClosePanel();
                return;
            }

            if (BuildingID.IsEmpty || BuildingID.Type != InstanceType.Building || BuildingID.Building == 0)
            {
                ClosePanel();
                return;
            }

            var current = WorldInfoPanel.GetCurrentInstanceID();

            if (current.IsEmpty || current.Type != InstanceType.Building || current != BuildingID)
            {
                ClosePanel();
                return;
            }

            UpdateLayout();

            refreshTimer -= Time.deltaTime;

            if (hasActiveBuilding && refreshTimer > 0f)
            {
                return;
            }

            refreshTimer = RefreshInterval;

            if (!BuildingOccupantsService.TryRead(BuildingID, out var snapshot))
            {
                Utils.Debug.Warning("Failed to read occupants for building " + BuildingID.Building + "; closing its occupant panel.");

                ClosePanel();
                return;
            }

            hasActiveBuilding = true;

            RunWithRowsPaused(() => RefreshFromSnapshot(snapshot));

            // Measure the new headers and row arrangement immediately.
            UpdateLayout();
        }

        private void UpdateLayout()
        {
            if (RefPanel == null)
            {
                return;
            }

            if (string.IsNullOrEmpty(titleBuildingName.text))
            {
                titleBuildingName.text = FavCimsLang.Text("BuildingWorkersTitle");
            }

            absolutePosition = new Vector3(RefPanel.absolutePosition.x + RefPanel.width + 5f, RefPanel.absolutePosition.y);

            float availableHeight = Math.Max(0f, RefPanel.height - 15f - title.height - footer.height);

            float preferredHeight = Math.Max(50f, occupantList.ContentHeight);

            body.height = Mathf.Floor(Math.Min(preferredHeight, Math.Min(400f, availableHeight)));

            height = title.height + body.height + footer.height;
            bodyBackground.height = body.height;
            bodyRows.height = body.height;

            footer.relativePosition = new Vector3(0f, title.height + body.height);
            
            scrollPanel.height = body.height;
            scrollbar.height = body.height;
            scrollbarTrack.size = scrollbarTrack.parent.size;
        }

        private OccupantListEntry CreateVisitorHeader(string sectionKey)
        {
            var buildingInfo = buildingManager.m_buildings.m_buffer[BuildingID.Building].Info;

            if (buildingInfo == null || buildingInfo.m_class == null)
            {
                return OccupantListEntry.Header(sectionKey, MyAtlas.FavCimsAtlas, "GuestsIcon", FavCimsLang.Text("BuildingVisitorsTitle"));
            }

            return buildingInfo.m_class.m_service switch
            {
                ItemClass.Service.PoliceDepartment when buildingInfo.m_class.m_subService != ItemClass.SubService.PoliceDepartmentBank
                    => OccupantListEntry.Header(sectionKey, MyAtlas.FavCimsAtlas, "CitizenArrestedIcon", FavCimsLang.Text("BuildingDetaineesTitle")),

                ItemClass.Service.HealthCare when !FavCimsCore.IsCimCareBuilding(BuildingID.Building)
                    => OccupantListEntry.Header(sectionKey, UIView.GetAView().defaultAtlas, "SubBarHealthcareDefault", FavCimsLang.Text("BuildingPatientsTitle")),

                _ => OccupantListEntry.Header(sectionKey, MyAtlas.FavCimsAtlas, "GuestsIcon", FavCimsLang.Text("BuildingVisitorsTitle")),
            };
        }

        private void ClearPanel()
        {
            if (!hasActiveBuilding)
            {
                return;
            }

            Wait = true;

            try
            {
                CimsOnBuilding.Clear();
                WorkersCount = 0;
                StudentsCount = 0;
                VisitorsCount = 0;
                HotelGuestsCount = 0;

                occupantList.Clear();
            }
            catch (Exception ex)
            {
                Utils.Debug.Error("Failed to clear building occupants: " + ex);
            }
            finally
            {
                hasActiveBuilding = false;
                Wait = false;
            }
        }

        public override void OnDestroy()
        {
            if (escButton != null && escClickHandler != null)
            {
                escButton.eventClick -= escClickHandler;
            }

            escButton = null;
            escClickHandler = null;

            base.OnDestroy();
        }

        private void ClosePanel()
        {
            Hide();
            BuildingID = InstanceID.Empty;

            ClearPanel();

            refreshTimer = RefreshInterval;
        }

        private CompactCitizenPanelRow CreateRow()
        {
            var row = bodyRows.AddUIComponent<ResidentialBuildingPanelRow>();

            row.BindOwner(rowContext);

            return row;
        }

        private void BindRow(CompactCitizenPanelRow row, OccupantListEntry entry)
        {
            var buildingRow = (ResidentialBuildingPanelRow)row;

            buildingRow.OnBuilding = BuildingID.Building;
            buildingRow.LocType = entry.Location;
        }

        private void RunWithRowsPaused(Action action)
        {
            bool previouslyUpdating = Wait;

            Wait = true;

            try
            {
                action();
            }
            finally
            {
                Wait = previouslyUpdating;
            }
        }
    }
}