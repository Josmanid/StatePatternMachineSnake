using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatePatternMachineSnake.States
{
    internal class UpState : IState
    {
        public Move NextMove(InputType input) {
            switch (input)
            {
                case InputType.forward: 
                    return new Move(-1, 0); 
                case InputType.right:
                    return new Move(0,1); 
                case InputType.left:
                    return new Move(0,-1);
                default:
                    return new Move(0,0);


            }
        }

        // for transition between states
        public IState NextState(InputType input) {
            switch(input)
            {
                case InputType.forward: return this;
                case InputType.left: return new LeftState();
                case InputType.right: return new RightState();
                default: return this;
            }
        }
    }
}
