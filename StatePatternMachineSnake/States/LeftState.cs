using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatePatternMachineSnake.States
{
    internal class LeftState : IState
    {
        public Move NextMove(InputType input) {
            switch (input)
            {
                case InputType.forward: return new Move(0, -1);   // keep moving 
                case InputType.left: return new Move(1, 0);  // turn left -> down
                case InputType.right: return new Move(-1, 0);   // turn up
                default: return new Move(0, 0);

            }
        }

        public IState NextState(InputType input) {
            switch (input)
            {
                case InputType.right: return new UpState();
                case InputType.forward: return this;
                case InputType.left: return new DownState();
                default: return this;
            }
        }
    }
}
