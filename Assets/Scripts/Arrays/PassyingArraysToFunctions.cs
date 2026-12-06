using System;
using UnityEngine;

namespace Lesson3
{
    public class PassyingArraysToFunctions : MonoBehaviour
    {
        int[] marks = { 90, 95, 99, 98, 97 };
        void Start()
        {
            FixMark(marks, 2, 100);
            print(marks[2]);
        }

        void FixMark(int[] arr, int index, int newMark)
        {
            if (index >= 0 && index < arr.Length)
            {
                arr[index] = newMark;
            }
        }
    }
}
