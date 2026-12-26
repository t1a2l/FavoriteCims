using System;
using System.Collections.Generic;
using ColossalFramework.UI;
using FavoriteCims.UI.PanelsRows;
using FavoriteCims.Utils;
using UnityEngine;

namespace FavoriteCims.UI.Panels
{
    public partial class FavCimsVehiclePanelPT : UIPanel
    {
        private const float RefreshInterval = 0.5f;
        private float refreshTimer = RefreshInterval;

        private bool hasActiveVehicle;

        public bool Wait
        {
            get => rowContext.IsUpdating;
            set => rowContext.IsUpdating = value;
        }

        public InstanceID VehicleID;

        public UIPanel RefPanel;

        public Dictionary<uint, uint> CimsOnPTVeh => rowContext.Citizens;

        private UIPanel title;
        private UITextureSprite titleBackground;
        private UIButton titleVehicleName;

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
                name = "FavCimsVehiclePanelPT";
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
                Utils.Debug.Error("Passengers Panel Awake(): " + ex);
            }
        }

        private void CreateTitle()
        {
            title = AddUIComponent<UIPanel>();
            title.name = "FavCimsVehiclePanelPTTitle";
            title.width = width;
            title.height = 41f;
            title.relativePosition = Vector3.zero;

            titleBackground = title.AddUIComponent<UITextureSprite>();
            titleBackground.name = "FavCimsVehiclePanelPTTitleBG";
            titleBackground.width = title.width;
            titleBackground.height = title.height;
            titleBackground.texture = TextureDB.VehiclePanelTitleBackground;
            titleBackground.relativePosition = Vector3.zero;

            titleVehicleName = title.AddUIComponent<UIButton>();
            titleVehicleName.name = "TitleVehiclePTName";
            titleVehicleName.width = title.width;
            titleVehicleName.height = title.height;
            titleVehicleName.textVerticalAlignment = UIVerticalAlignment.Middle;
            titleVehicleName.textHorizontalAlignment = UIHorizontalAlignment.Center;
            titleVehicleName.playAudioEvents = false;
            titleVehicleName.font = UIDynamicFont.FindByName("OpenSans-Regular");
            titleVehicleName.font.size = 15;
            titleVehicleName.textScale = 1f;
            titleVehicleName.wordWrap = true;
            titleVehicleName.textPadding = new RectOffset(5, 5, 0, 0);
            titleVehicleName.textColor = new Color32(204, 204, 51, 40);
            titleVehicleName.useDropShadow = true;
            titleVehicleName.dropShadowOffset = new Vector2(1f, -1f);
            titleVehicleName.dropShadowColor = new Color32(0, 0, 0, 0);
            titleVehicleName.relativePosition = Vector3.zero;
        }

        private void CreateBody()
        {
            body = AddUIComponent<UIPanel>();
            body.name = "VehiclePanelPTBody";
            body.width = width;
            body.height = 0f;
            body.autoLayoutDirection = LayoutDirection.Vertical;
            body.autoLayout = true;
            body.clipChildren = true;
            body.relativePosition = new Vector3(0f, title.height);

            bodyBackground = body.AddUIComponent<UITextureSprite>();
            bodyBackground.name = "VehiclePanelPTDataContainer";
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
            footer.name = "VehiclePanelPTFooter";
            footer.width = width;
            footer.height = 12f;
            footer.relativePosition = new Vector3(0f, title.height + body.height);

            footerBackground = footer.AddUIComponent<UITextureSprite>();
            footerBackground.name = "VehiclePanelPTFooterBackground";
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

        /// <summary>Shows the passengers of a vehicle next to its info panel.</summary>
        public void Open(InstanceID vehicle, UIPanel sourcePanel)
        {
            // The panel is shared by two vehicle info panels, so it can still hold another vehicle.
            ClearOccupants();

            VehicleID = vehicle;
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
                ClearOccupants();
                return;
            }

            if (RefPanel == null || !RefPanel.isVisible || VehicleID.IsEmpty || VehicleID.Type != InstanceType.Vehicle || VehicleID.Vehicle == 0)
            {
                ClosePanel();
                return;
            }

            var current = WorldInfoPanel.GetCurrentInstanceID();

            if (current.IsEmpty || current.Type != InstanceType.Vehicle || current != VehicleID)
            {
                ClosePanel();
                return;
            }

            UpdateLayout();

            refreshTimer -= Time.deltaTime;

            if (refreshTimer > 0f && hasActiveVehicle)
            {
                return;
            }

            refreshTimer = RefreshInterval;
            hasActiveVehicle = true;

            RunWithRowsPaused(RefreshOccupants);
        }

        private void UpdateLayout()
        {
            titleVehicleName.text = FavCimsLang.Text("VehiclePassengersTitle");

            absolutePosition = new Vector3(RefPanel.absolutePosition.x + RefPanel.width + 5f, RefPanel.absolutePosition.y);
            height = RefPanel.height - 15f;

            float preferredHeight = 25f + CimsOnPTVeh.Count * 25f;
            float availableHeight = height - title.height - footer.height;

            body.height = preferredHeight < availableHeight ? availableHeight : Math.Min(preferredHeight, 400f);

            bodyBackground.height = body.height;
            footer.relativePosition = new Vector3(0f, title.height + body.height);
            bodyRows.height = body.height;
            scrollPanel.height = body.height;
            scrollbar.height = body.height;
            scrollbarTrack.size = scrollbarTrack.parent.size;
        }

        private void ClearOccupants()
        {
            if (!hasActiveVehicle)
            {
                return;
            }

            Wait = true;

            try
            {
                CimsOnPTVeh.Clear();

                occupantList.Clear();
            }
            catch (Exception ex)
            {
                Utils.Debug.Error("Failed to clear public-transport occupants: " + ex);
            }
            finally
            {
                hasActiveVehicle = false;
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
            VehicleID = InstanceID.Empty;

            ClearOccupants();

            refreshTimer = RefreshInterval;
        }

        private CompactCitizenPanelRow CreateRow()
        {
            var row = bodyRows.AddUIComponent<PassengersVehiclePanelRow>();

            row.BindOwner(rowContext);

            return row;
        }

        private void BindRow(CompactCitizenPanelRow row, OccupantListEntry entry)
        {
            ((PassengersVehiclePanelRow)row).OnVehicle = VehicleID.Vehicle;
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