using UnityEngine;

namespace Lesson4
{
    public class ForLoop : MonoBehaviour
    {
        void Start()
        {
            float[] marks = { 90, 95, 99, 96, 98, 99.9f, 98, 99 };

            float sum = 0;

            for (int i = 0; i < marks.Length; i++)
            {
                // sum = sum + marks[i];
                sum += marks[i];
            }

            print(sum / marks.Length);
        }

        void Update() //! Please Do not Do this !!
        {
            // for (int i = 1; i <= 1_000_000_000; i++)
            // {
            //     print(i);
            // }
        }
    }
}
