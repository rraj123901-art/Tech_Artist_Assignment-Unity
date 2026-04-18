using UnityEngine;

[CreateAssetMenu(fileName = "VehicleData", menuName = "Game/Vehicle")]
public class VehicleData : ScriptableObject
{
    public string vehicleName;
    public GameObject vehiclePrefab;
    public Sprite icon;
}