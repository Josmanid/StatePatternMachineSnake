using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace StatePatternMachineSnake
{
    //3. An instance of a SnakePlayground (see below)
    /// <summary>
    /// The SnakePlayground should be a class to hold the playground for the snake e.g. 20 times 20 squares
    /// (properly some parameters) and the head of the snake somewhere. (NB! In this first version, there is
    /// no body nor tail of the snake.Neither exists any ‘food’).
    /// </summary>
    internal class SnakePlayGround
    {
        //playground for the snake e.g. 20 times 20 squares (properly some parameters )
        // so we need to store some data to save the field in and the postion of the snake
        private int _row;
        private int _col;
        private int _headRow;
        private int _headCol;

        //now we need to make en instance of the field
        public SnakePlayGround(int row = 20, int col = 20) {
            _row = row; //want the field to get the parameter value
            _col = col;
            _headRow = _row / 2;
            _headCol = _col / 2;
        }
        //. Moreover, should the class have a method
        //to move the snake(-head) and throw an exception if the border have been reached(and later also
        //check it’s not move into itself).
        public void Move(Move move) {
            // update the head’s position by the move vector.
            _headRow = _headRow + move.row;
            _headCol = _headCol + move.col;


            //  Block of code to try
            if (_headRow >= _row || _headCol >= _col || _headRow < 0 || _headCol < 0)
            {
                throw new ArgumentOutOfRangeException("Game over! you hit the wall Loser!");
            }
        }
        //And for some first-time view make a very simple printout of the playground including the snakehead.
        public void Print() {
            //grid
            Console.Clear();
            for (int r = 0; r < _row; r++)
            {
                for (int c = 0; c < _col; c++)
                {
                    if (r == _headRow && c == _headCol)
                    {
                        Console.Write("S");
                    }
                    else { Console.Write("."); }
                }
                Console.WriteLine();
            }
           
        }
    }
}
