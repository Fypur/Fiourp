using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace Fiourp
{
    public class ControlPicker : OptionNode
    {
        public int MaxControls = 4;
        public bool Recording { get; private set; }

        private readonly ControlList controls;

        public override string Value
        {
            get
            {
                if (Recording)
                    return "Press a key";

                List<Control> shown = controls.Controls.FindAll((control) => IsGamePad(control) == Input.GamePadConnected);
                return shown.Count == 0 ? "None" : string.Join(", ", shown);
            }
        }

        public ControlPicker(string name, ControlList controls) : base(name)
        {
            this.controls = controls;
        }

        public override bool HandleInput()
        {
            if (Recording)
                Record();
            else if (Input.UIAction1.IsAnyDown())
                Recording = true;
            else if (Input.ButtonClear.IsAnyDown())
                controls.Controls.RemoveAll((control) => IsGamePad(control) == Input.GamePadConnected);
            else
                return false;

            return true;
        }

        public override void OnClick(Vector2 mousePos)
            => Recording = true;

        private void Record()
        {
            List<Control> pressed = Input.GetPressedControls();
            if (pressed.Count == 0)
                return;

            Recording = false;

            Control added = pressed[0];
            if (added.Key == Keys.Escape || controls.Controls.Contains(added))
                return;

            if (controls.Controls.FindAll((control) => IsGamePad(control) == IsGamePad(added)).Count >= MaxControls)
                controls.Controls.RemoveAll((control) => IsGamePad(control) == IsGamePad(added));

            controls.Add(added);
        }

        private static bool IsGamePad(Control control)
            => control.ControllerButton != null;
    }
}
