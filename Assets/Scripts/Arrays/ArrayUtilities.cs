using UnityEngine;
using System;

namespace Lesson3
{
    public class ArrayUtilities : MonoBehaviour
    {
        int[] marks = { 90, 95, 99, 98, 97 };
        void Start()
        {
            // Note that these utility functions work only with primitive data types (examples):
            // =================================================================================
            // int
            // float
            // double
            // short
            // byte
            // bool
            // char

            int index = 3;

            if (index >= 0 && index < marks.Length) // Always check that the index with the array bounds !!
            {
                print(marks[index]);
            }


            // print(Array.IndexOf(marks, 97)); // 4
            // // Array.Clear(marks, 0, marks.Length);
            // // print(marks[0]);
            // Array.Sort(marks);
            // // print(marks[4]);
            // Array.Reverse(marks);
            // print(marks[0]); // 99
        }
    }
}
