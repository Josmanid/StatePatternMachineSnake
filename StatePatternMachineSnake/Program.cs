using StatePatternMachineSnake;

//2. An instance of the StateMachine
//This object holds the current state of the snake and knows how to calculate the next move
SnakeStateMachine1 snakeStateMachine1 = new SnakeStateMachine1();


//This object stores the snake head position and can check borders and print the grid.
SnakePlayGround playGround = new SnakePlayGround();
try
{
    while (true)//Make a game loop 
    {
        Move move = snakeStateMachine1.NextMove(ReadKey());//read next input, use the state-machine to get next movement
        playGround.Move(move);//perform movement in the playground
        playGround.Print();// print the playground
    }
}
catch
{
    Console.WriteLine("ubs hitted the border!!!");
}



//1. A method the read a key (a, d, w, (s is not appropriated here)) as the next input
//should return an InputType (not a Move), because the state machine takes InputType as input and produces a Move.
static InputType ReadKey() {
    ConsoleKeyInfo key = Console.ReadKey(true);
    if (key.Key == ConsoleKey.W) return InputType.forward;
    if (key.Key == ConsoleKey.A) return InputType.left;
    if (key.Key == ConsoleKey.D) return InputType.right;
    return InputType.forward; // default
}




//Just write a small Main that changes state and prints the move vector:

//// Starts position
//int row = 10;
//int col = 10;

//// First move = forward
//Move move = snakeStateMachine1.NextMove(InputType.forward);
//row += move.row;
//col += move.col;
//Console.WriteLine($"Move: {move.row}, {move.col}");

//// Second move = down 
//move = snakeStateMachine1.NextMove(InputType.right);
//row += move.row;
//col += move.col;

//Console.WriteLine($"Move: {move.row}, {move.col}");