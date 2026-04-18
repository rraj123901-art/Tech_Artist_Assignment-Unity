using UnityEngine;

public class GarageManager : MonoBehaviour
{
    public VehicleData[] vehicles;

    private int selectedIndex;

    private void Start()
    {
        selectedIndex = PlayerPrefs.GetInt("SelectedVehicle", 0);
        ShowVehicle();
    }

    public void NextVehicle()
    {
        selectedIndex++;
        if (selectedIndex >= vehicles.Length)
            selectedIndex = 0;

        ShowVehicle();
    }

    public void PrevVehicle()
    {
        selectedIndex--;
        if (selectedIndex < 0)
            selectedIndex = vehicles.Length - 1;

        ShowVehicle();
    }

    public void SelectVehicle()
    {
        PlayerPrefs.SetInt("SelectedVehicle", selectedIndex);
        PlayerPrefs.Save();

        Debug.Log("Selected: " + vehicles[selectedIndex].vehicleName);
    }

    void ShowVehicle()
    {
        Debug.Log("Preview: " + vehicles[selectedIndex].vehicleName);
    }
}