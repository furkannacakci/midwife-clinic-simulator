using UnityEngine;
using UnityEngine.EventSystems;

namespace MidwifeClinic.Input
{
    public enum MobileAction
    {
        Interact,
        ToggleView,
        UpgradeStaff,
        UpgradeMachine,
        UpgradeRoom,
        Punch,
        Kick
    }

    public static class MobileInputBridge
    {
        private static Vector2 move;
        private static Vector2 look;
        private static bool interact;
        private static bool toggleView;
        private static bool upgradeStaff;
        private static bool upgradeMachine;
        private static bool upgradeRoom;
        private static bool punch;
        private static bool kick;

        public static Vector2 Move => move;
        public static Vector2 ConsumeLook()
        {
            Vector2 value = look;
            look = Vector2.zero;
            return value;
        }

        public static void SetMove(Vector2 value)
        {
            move = Vector2.ClampMagnitude(value, 1f);
        }

        public static void AddLook(Vector2 value)
        {
            look += value;
        }

        public static void Press(MobileAction action)
        {
            switch (action)
            {
                case MobileAction.Interact:
                    interact = true;
                    break;
                case MobileAction.ToggleView:
                    toggleView = true;
                    break;
                case MobileAction.UpgradeStaff:
                    upgradeStaff = true;
                    break;
                case MobileAction.UpgradeMachine:
                    upgradeMachine = true;
                    break;
                case MobileAction.UpgradeRoom:
                    upgradeRoom = true;
                    break;
                case MobileAction.Punch:
                    punch = true;
                    break;
                case MobileAction.Kick:
                    kick = true;
                    break;
            }
        }

        public static bool ConsumeInteract() => Consume(ref interact);
        public static bool ConsumeToggleView() => Consume(ref toggleView);
        public static bool ConsumeUpgradeStaff() => Consume(ref upgradeStaff);
        public static bool ConsumeUpgradeMachine() => Consume(ref upgradeMachine);
        public static bool ConsumeUpgradeRoom() => Consume(ref upgradeRoom);
        public static bool ConsumePunch() => Consume(ref punch);
        public static bool ConsumeKick() => Consume(ref kick);

        private static bool Consume(ref bool value)
        {
            if (!value)
            {
                return false;
            }

            value = false;
            return true;
        }
    }

    public sealed class MobileJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private float radius = 70f;
        [SerializeField] private RectTransform knob;

        private RectTransform rect;

        private void Awake()
        {
            rect = transform as RectTransform;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            UpdateMove(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            UpdateMove(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            MobileInputBridge.SetMove(Vector2.zero);
            if (knob != null)
            {
                knob.anchoredPosition = Vector2.zero;
            }
        }

        private void UpdateMove(PointerEventData eventData)
        {
            if (rect == null)
            {
                return;
            }

            RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, eventData.position, eventData.pressEventCamera, out Vector2 local);
            Vector2 clamped = Vector2.ClampMagnitude(local, radius);
            MobileInputBridge.SetMove(clamped / radius);
            if (knob != null)
            {
                knob.anchoredPosition = clamped;
            }
        }
    }

    public sealed class MobileLookPad : MonoBehaviour, IDragHandler
    {
        [SerializeField] private float sensitivity = 0.022f;

        public void OnDrag(PointerEventData eventData)
        {
            MobileInputBridge.AddLook(eventData.delta * sensitivity);
        }
    }

    public sealed class MobileActionButton : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private MobileAction action;

        public void Configure(MobileAction configuredAction)
        {
            action = configuredAction;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            MobileInputBridge.Press(action);
        }
    }
}
