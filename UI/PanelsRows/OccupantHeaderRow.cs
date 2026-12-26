using System;
using ColossalFramework.UI;
using FavoriteCims.Utils;
using UnityEngine;

namespace FavoriteCims.UI.PanelsRows
{
    /// <summary>A section header in an occupant list, with a plus/minus button that hides or shows its citizens.</summary>
    public class OccupantHeaderRow : UIPanel
    {
        private UIButton icon;
        private UIButton title;
        private UIButton toggle;

        private string sectionKey;

        public event Action<string> ToggleClicked;

        public override void Awake()
        {
            base.Awake();

            name = "OccupantHeaderRow";
            width = 226f;
            height = 25f;
            autoLayout = false;
            atlas = MyAtlas.FavCimsAtlas;
            backgroundSprite = "BgRow2";

            CreateIcon();
            CreateTitle();
            CreateToggle();
        }

        public void Display(OccupantListEntry entry, bool isExpanded)
        {
            sectionKey = entry.SectionKey;

            icon.atlas = entry.IconAtlas;
            icon.normalFgSprite = entry.IconSprite;
            title.text = entry.Text;
            toggle.text = isExpanded ? "−" : "+";
            toggle.isVisible = entry.CanCollapse;
        }

        private void CreateIcon()
        {
            icon = AddUIComponent<UIButton>();
            icon.name = "Icon";
            icon.width = 17f;
            icon.height = 17f;
            icon.isInteractive = false;
            icon.playAudioEvents = false;
            icon.relativePosition = new Vector3(5f, 4f);
        }

        private void CreateTitle()
        {
            title = AddUIComponent<UIButton>();
            title.name = "Title";
            title.width = 186f;
            title.height = 25f;
            title.font = UIDynamicFont.FindByName("OpenSans-Regular");
            title.textScale = 0.8f;
            title.textHorizontalAlignment = UIHorizontalAlignment.Left;
            title.textVerticalAlignment = UIVerticalAlignment.Middle;
            title.textPadding = new RectOffset(5, 5, 0, 0);
            title.wordWrap = false;
            title.textColor = new Color32(51, 51, 51, 160);
            title.useDropShadow = true;
            title.dropShadowOffset = new Vector2(1f, -1f);
            title.dropShadowColor = new Color32(0, 0, 0, 0);
            title.isInteractive = false;
            title.playAudioEvents = false;
            title.relativePosition = new Vector3(22f, 1f);
        }

        private void CreateToggle()
        {
            toggle = AddUIComponent<UIButton>();
            toggle.name = "Toggle";
            toggle.width = 18f;
            toggle.height = 18f;
            toggle.font = title.font;
            toggle.textScale = title.textScale;
            toggle.textColor = title.textColor;
            toggle.hoveredTextColor = title.textColor;
            toggle.pressedTextColor = title.textColor;
            toggle.focusedTextColor = title.textColor;
            toggle.disabledTextColor = title.textColor;
            toggle.playAudioEvents = false;
            toggle.textVerticalAlignment = UIVerticalAlignment.Middle;
            toggle.textHorizontalAlignment = UIHorizontalAlignment.Center;
            toggle.relativePosition = new Vector3(width - 24f, 4f);

            toggle.eventClick += OnToggleClicked;
        }

        private void OnToggleClicked(UIComponent component, UIMouseEventParameter eventParam)
        {
            ToggleClicked?.Invoke(sectionKey);
        }
    }
}
