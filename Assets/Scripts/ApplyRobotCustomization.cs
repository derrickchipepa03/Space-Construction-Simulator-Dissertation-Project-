using UnityEngine;

public class ApplyRobotCustomization : MonoBehaviour
{
    public Renderer[] robotRenderers;
    public Material redMaterial, blueMaterial, greenMaterial;

    void Start()
    {
        int colorIndex = PlayerPrefs.GetInt("RobotColor", 0);
        Material selectedMaterial = GetMaterialByIndex(colorIndex);

        foreach (Renderer rend in robotRenderers)
        {
            Material[] mats = rend.materials;
            for (int i = 0; i < mats.Length; i++)
            {
                mats[i] = selectedMaterial;
            }
            rend.materials = mats;
        }
    }

    Material GetMaterialByIndex(int index)
    {
        switch (index)
        {
            case 1: return blueMaterial;
            case 2: return greenMaterial;
            default: return redMaterial;
        }
    }
}