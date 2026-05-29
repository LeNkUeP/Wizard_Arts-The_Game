using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HideController : MonoBehaviour
{

    public GameObject controller;

    public void hideController()
    {
        MeshRenderer[] meshes = controller.GetComponentsInChildren<MeshRenderer>();
        foreach (MeshRenderer mesh in meshes)
            mesh.enabled = false;
    }

    public void showController()
    {
        MeshRenderer[] meshes = controller.GetComponentsInChildren<MeshRenderer>();
        foreach (MeshRenderer mesh in meshes)
            mesh.enabled = true;
    }
}
