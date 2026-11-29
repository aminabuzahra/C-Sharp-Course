using UnityEngine;

namespace Lesson2
{
    public class ArrayLengthFromUser : MonoBehaviour
    {
        [SerializeField] int[] arr;
        int LengthOfArray;
        void Awake()
        {
            LengthOfArray = 10;
        }
        void Start()
        {
            arr = new int[LengthOfArray];
        }
    }
}

