using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex5 : MonoBehaviour
{
    [SerializeField] int numberToFind;
    [SerializeField] int arraySize;
    [SerializeField] int numberOffset;

    void Start()
    {
        int[] arrNum = new int[arraySize];

        for (int i = 0; i < arrNum.Length; i++)
        {
            arrNum[i]= Random.Range(numberToFind-numberOffset, numberToFind+numberOffset);

            if (arrNum[i] == numberToFind)
            {
                Debug.Log("Found!");
            }
            else
            {
                Debug.Log("Not found!");
            }
        }

        Debug.Log("Iterations finished!");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
