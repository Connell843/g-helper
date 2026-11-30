namespace GHelper.UI
{
    // Free-moving trackbar. While Shift is held it moves in ShiftStep increments:
    // dragging snaps to the nearest multiple of ShiftStep, while arrow keys and the
    // mouse wheel move one step, landing on the next multiple when the value is off-grid.
    public class SnapTrackBar : RTrackBar
    {
        int _shiftStep = 200;
        bool _stepping = false;

        public int ShiftStep
        {
            get => _shiftStep;
            set => _shiftStep = Math.Max(1, value);
        }

        static bool IsShiftHeld => (ModifierKeys & Keys.Shift) == Keys.Shift;

        int Clamp(int value) => Math.Clamp(value, Minimum, Maximum);

        public int SnapNearest(int value)
        {
            return Clamp((int)Math.Round((double)value / ShiftStep, MidpointRounding.AwayFromZero) * ShiftStep);
        }

        int StepFrom(int value, int direction)
        {
            int below = (int)Math.Floor((double)value / ShiftStep) * ShiftStep;
            if (direction > 0) return Clamp(below + ShiftStep);
            return Clamp(below == value ? value - ShiftStep : below);
        }

        void StepTo(int value)
        {
            if (value == Value) return;
            _stepping = true;
            try
            {
                Value = value;
                OnScroll(EventArgs.Empty);
            }
            finally
            {
                _stepping = false;
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.Handled) return;

            if (e.Shift && !e.Alt && !e.Control && (e.KeyCode is Keys.Left or Keys.Right or Keys.Up or Keys.Down))
            {
                // Same directions as the native control: Right/Down increase a horizontal trackbar
                int direction = (e.KeyCode is Keys.Right or Keys.Down) ? 1 : -1;
                if (Orientation == Orientation.Vertical) direction = -direction;

                StepTo(StepFrom(Value, direction));
                e.Handled = true; // keeps the native control from also moving by SmallChange
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if (IsShiftHeld && e.Delta != 0)
            {
                if (e is HandledMouseEventArgs handled) handled.Handled = true;
                StepTo(StepFrom(Value, Math.Sign(e.Delta)));
                return;
            }

            base.OnMouseWheel(e);
        }

        protected override void OnScroll(EventArgs e)
        {
            // Mouse drag or channel click with Shift held
            if (!_stepping && IsShiftHeld)
            {
                int snapped = SnapNearest(Value);
                if (snapped != Value) Value = snapped;
            }

            base.OnScroll(e);
        }
    }
}
