using UnityEngine;

namespace Lesson2
{
    public class JaggedArrays : MonoBehaviour
    {
        short[][] candyCrush2 = new short[9][];
        short[][] candyCrush1 =
        {
            new short[2], // row 0, Number of columns 2 
            new short[3], // row 1, Number of columns 3
            new short[4], // row 2, Number of columns 4
            new short[3], // row 3, Number of columns 3
            new short[2], // row 4, Number of columns 2
        };

        void Start()
        {

            candyCrush1[0][0] = 1;
            candyCrush1[0][1] = 2;

            // candyCrush[0][2] = 2; // !error

            candyCrush1[1][0] = 2;
            candyCrush1[1][1] = 3;
            candyCrush1[1][2] = 4;
            print(candyCrush1[1][0]);

            // ==============================================================
            candyCrush2[0] = new short[2];
            candyCrush2[1] = new short[3];
            candyCrush2[2] = new short[4];
            candyCrush2[3] = new short[3];
            candyCrush2[4] = new short[2];

            candyCrush2[0][0] = 1;
            candyCrush2[0][1] = 2;
            candyCrush2[1][0] = 2;
            candyCrush2[1][1] = 3;
            candyCrush2[1][2] = 4;
        }
    }
}