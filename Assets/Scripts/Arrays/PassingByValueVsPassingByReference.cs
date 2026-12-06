using UnityEngine;

namespace Lesson3
{
    public class PassingByValueVsPassingByReference : MonoBehaviour
    {
        void Start()
        {
            int value = 5;
            AddOne(value);
            print(value); // 5

            AddOneRef(ref value);
            print(value); // 6

        }

        void AddOne(int v) // Passing by value
        {
            v++;
        }
        void AddOneRef(ref int v) // Passing by reference
        {
            v++;
        }
    }
}