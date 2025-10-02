using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatePatternMachineSnake.States
{
    /// <summary>
    /// 1.Defines the varius operations the snake can perform. Like Moving and transition to other states
    /// </summary>
    internal interface IState
    {
        Move NextMove(InputType input);
        IState NextState(InputType input); // needed for state transitions

    }
}
