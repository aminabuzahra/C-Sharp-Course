using UnityEngine;

namespace Lesson3
{
    public class ArraysSlicing : MonoBehaviour
    {
        int[] marks = { 90, 95, 99, 98, 97 };
        int[] threeMarks;
        void Start()
        {
            threeMarks = marks[1..3]; // Slicing {95, 99}
            print(threeMarks.Length);
            print(threeMarks[0]);
            print(threeMarks[1]);


        }
    }
}