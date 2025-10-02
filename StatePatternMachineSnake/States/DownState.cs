using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatePatternMachineSnake.States
{
    /// <summary>
    /// Implementning the concrete behaviur/logic of the snake when it is in downways moving state
    /// </summary>
    internal class DownState : IState
    {
        public Move NextMove(InputType input) {
            switch (input)
            {
                case InputType.forward:
                    return new Move(1, 0); 
                case InputType.right:
                    return new Move(0, -1);
                case InputType.left:
                    return new Move(0, 1);
                default: return new Move(0,0);
            }
        }

        public IState NextState(InputType input) {
            switch (input)
            {
                case InputType.right: return new LeftState();
                case InputType.left: return new RightState();
                case InputType.forward: return this;
                default: return this;
            }
        }

  
    }
}
