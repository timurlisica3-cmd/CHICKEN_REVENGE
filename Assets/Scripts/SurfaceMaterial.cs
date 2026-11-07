using UnityEngine;

// Простой список типов поверхностей
public enum SurfaceType { Concrete, Wood, Metal, Dirt }

public class SurfaceMaterial : MonoBehaviour
{
    public SurfaceType type;
}