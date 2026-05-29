using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CustomAttributes;

public class TestHideIfFalseAttribute : MonoBehaviour
{
    [SerializeField] bool useStartPosition;
    [HideIfFalse("useStartPosition")]
    [SerializeField] Vector3 startPosition;
    [HideIfFalse("useStartPosition")]
    [SerializeField] bool walkPathOnAwake;

    [SerializeField] GameObject playerPrefab;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
