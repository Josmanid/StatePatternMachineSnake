using StatePatternMachineSnake.States;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatePatternMachineSnake
{
    /// <summary>
    /// This class will hold the current state and delegate work to it:
    /// </summary>
    internal class SnakeStateMachine1 : IState
    {
        private IState _currentState;
        public SnakeStateMachine1() {
            _currentState = new UpState(); // startsretningen
        }

        // det er denne vi rent faktisk kalder vores mellem mand
        public Move NextMove(InputType input) {
            // vi spørger om den nuværende state og hvad bevægelsens vektoren skal være baseret på input(forward)
            Move move = _currentState.NextMove(input);
            //updaterer staten så vi kommer videre til de andre stater eller fortsætter: eller ændrer den ikke retning
            _currentState = _currentState.NextState(input);
            return move;
        }
        // denne kaldes for at gå videre til næste stadie uden at vi laver nogen bevægelse
        public IState NextState(InputType input) {
            _currentState = _currentState.NextState(input);
            return _currentState;
        }
    }
}
