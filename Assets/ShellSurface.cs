using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShellSurface : MonoBehaviour
{
    public bool updateStats = true;

    public Mesh shellMesh;
    public Shader shellShader;

    [Range(1, 256)]
    public int shellCount = 16;
    [Range(0.0f, 1.0f)]
    public float shellHeight = 1;
    [Range(0.1f, 2.0f)]
    public float distanceAttenuation = 1.0f;
    [Range(1.0f, 1000.0f)]
    public float density = 100.0f;
    [Range(0.0f, 1.0f)]
    public float noiseMin = 0.0f;
    [Range(0.0f, 1.0f)]
    public float noiseMax = 1.0f;
    [Range(0.0f, 10.0f)]
    public float thickness = 1.0f;

    [Range(0.0f, 10.0f)]
    public float curvature = 1.0f;

    [Range(0.0f, 1.0f)]
    public float displacementStrength = 0.1f;

    public Color shellColor;

    [Range(0.0f, 5.0f)]
    public float occlusionAttenuation = 1.0f;
    
    [Range(0.0f, 1.0f)]
    public float occlusionBias = 0.0f;

    private Material shellMaterial;
    private GameObject[] shellObjects;

    private Vector3 displacementDirection = new Vector3(0, 0, 0);

    void OnEnable()
    {
        shellMaterial = new Material(shellShader);
        shellObjects = new GameObject[shellCount];
        
        for (int i = 0; i < shellCount; i++)
        {
            shellObjects[i] = new GameObject("Shell " + i.ToString());
            shellObjects[i].AddComponent<MeshFilter>();
            shellObjects[i].AddComponent<MeshRenderer>();
            shellObjects[i].transform.SetParent(this.transform, false);

            shellObjects[i].GetComponent<MeshFilter>().mesh = shellMesh;
            shellObjects[i].GetComponent<MeshRenderer>().material = shellMaterial;

            shellObjects[i].GetComponent<MeshRenderer>().material.SetInt("_ShellCount", shellCount);
            shellObjects[i].GetComponent<MeshRenderer>().material.SetInt("_ShellIndex", i);
            shellObjects[i].GetComponent<MeshRenderer>().material.SetFloat("_ShellHeight", shellHeight);
            shellObjects[i].GetComponent<MeshRenderer>().material.SetFloat("_Density", density);
            shellObjects[i].GetComponent<MeshRenderer>().material.SetFloat("_DistanceAttenuation", distanceAttenuation);
            shellObjects[i].GetComponent<MeshRenderer>().material.SetFloat("_NoiseMin", noiseMin);
            shellObjects[i].GetComponent<MeshRenderer>().material.SetFloat("_NoiseMax", noiseMax);
            shellObjects[i].GetComponent<MeshRenderer>().material.SetFloat("_Thickness", thickness);
            shellObjects[i].GetComponent<MeshRenderer>().material.SetFloat("_Curvature", curvature);
            shellObjects[i].GetComponent<MeshRenderer>().material.SetFloat("_DisplacementStrength", displacementStrength);
            shellObjects[i].GetComponent<MeshRenderer>().material.SetColor("_ShellColor", shellColor);
            shellObjects[i].GetComponent<MeshRenderer>().material.SetFloat("_OcclusionAttenuation", occlusionAttenuation);
            shellObjects[i].GetComponent<MeshRenderer>().material.SetFloat("_OcclusionBias", occlusionBias);
        }

    }

    void Update()
    {
        float velocity = 1.0f;
        
        Vector3 direction = new Vector3(0, 0, 0);
        Vector3 oppositeDirection = new Vector3(0, 0, 0);

        var kb = Keyboard.current;

        direction.x = (kb.dKey.isPressed ? 1 : 0) - (kb.aKey.isPressed ? 1 : 0);
        direction.y = (kb.wKey.isPressed ? 1 : 0) - (kb.sKey.isPressed ? 1 : 0);
        direction.z = (kb.qKey.isPressed ? 1 : 0) - (kb.eKey.isPressed ? 1 : 0);

        Vector3 currentPosition = this.transform.position;
        direction.Normalize();
        currentPosition += direction * velocity * Time.deltaTime;
        this.transform.position = currentPosition;

        displacementDirection -= direction * Time.deltaTime * 10.0f;
        if (direction == Vector3.zero)
            displacementDirection.y -= 10.0f * Time.deltaTime;

        if (displacementDirection.magnitude > 1) displacementDirection.Normalize();

        Shader.SetGlobalVector("_ShellDirection", displacementDirection);

        if (updateStats)
        {
            for (int i = 0; i < shellObjects.Length; i++)
            {
                shellObjects[i].GetComponent<MeshRenderer>().material.SetInt("_ShellCount", shellCount);
                shellObjects[i].GetComponent<MeshRenderer>().material.SetInt("_ShellIndex", i);
                shellObjects[i].GetComponent<MeshRenderer>().material.SetFloat("_ShellHeight", shellHeight);
                shellObjects[i].GetComponent<MeshRenderer>().material.SetFloat("_Density", density);
                shellObjects[i].GetComponent<MeshRenderer>().material.SetFloat("_DistanceAttenuation", distanceAttenuation);
                shellObjects[i].GetComponent<MeshRenderer>().material.SetFloat("_NoiseMin", noiseMin);
                shellObjects[i].GetComponent<MeshRenderer>().material.SetFloat("_NoiseMax", noiseMax);
                shellObjects[i].GetComponent<MeshRenderer>().material.SetFloat("_Thickness", thickness);
                shellObjects[i].GetComponent<MeshRenderer>().material.SetFloat("_Curvature", curvature);
                shellObjects[i].GetComponent<MeshRenderer>().material.SetFloat("_DisplacementStrength", displacementStrength);
                shellObjects[i].GetComponent<MeshRenderer>().material.SetColor("_ShellColor", shellColor);
                shellObjects[i].GetComponent<MeshRenderer>().material.SetFloat("_OcclusionAttenuation", occlusionAttenuation);
                shellObjects[i].GetComponent<MeshRenderer>().material.SetFloat("_OcclusionBias", occlusionBias);
            }
        }
    }

    void OnDisable()
    {
        for (int i = 0; i < shellObjects.Length; i++)
        {
            Destroy(shellObjects[i]);
        }

        shellObjects = null;
    }
}
