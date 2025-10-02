using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatePatternMachineSnake
{
    /*
     Immutable (values can’t change after creation).

      Follows the "record with constructor parameters" style that the task describes.

      Matches C# naming conventions (PascalCase).
     */
    record class Move(int row, int col);
    
}
