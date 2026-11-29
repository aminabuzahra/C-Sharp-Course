using UnityEngine;

namespace Lesson2
{
    public class MutliDimesnioalArrays : MonoBehaviour
    {
        byte[,] TicTacToe = new byte[3, 3]; // Number of rows, Number of columns --- 2 Dimensions
        Vector3[,,] ThreeDModel = new Vector3[9, 9, 9]; // Number of rows, Number of columns --- 2 Dimensions

        void Start()
        {
            // 0 = Empty
            // 1 = X
            // 2 = O

            TicTacToe[0, 0] = 2;
            TicTacToe[1, 0] = 1;
            TicTacToe[2, 0] = 1;
            TicTacToe[0, 1] = 1;
            TicTacToe[1, 1] = 2;
            TicTacToe[2, 1] = 0;
            TicTacToe[0, 2] = 1;
            TicTacToe[1, 2] = 1;
            TicTacToe[2, 2] = 2;

            print(TicTacToe[1, 1]);
            print(TicTacToe.GetLength(0)); // Number of Rows
            print(TicTacToe.GetLength(1)); // Number of Columns
            print(TicTacToe.Rank); // n Dimensional Array ==> 2 Dimensios
            print(ThreeDModel.Rank); // n Dimensional Array ==> 3 Dimensios
        }
    }
}