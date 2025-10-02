using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatePatternMachineSnake.States
{
    internal class RightState : IState
    {
        public Move NextMove(InputType input) {
            switch (input)
            {
                case InputType.forward: return new Move(0, 1);   // keep moving right
                case InputType.left: return new Move(-1, 0);  // left turn from right = up
                case InputType.right: return new Move(1, 0);   // right turn from right = down
                default: return new Move(0, 0);

            }
        }

        public IState NextState(InputType input) {
            switch (input)
            {
                case InputType.right: return new DownState();
                case InputType.forward: return this;
                case InputType.left: return new UpState();
                default: return this;
            }
        }
    }
}
