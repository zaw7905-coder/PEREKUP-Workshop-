using System;
using UnityEngine;

[Serializable]
public class DeviceDefinition
{
    public string id;
    public string brand;
    public string model;
    public int releaseYear;
    public int referencePriceRub;
    public int brokenBuyPriceRub;
}

public static class DeviceCatalog
{
    // Условные игровые значения, не актуальные рыночные котировки.
    public static readonly DeviceDefinition[] Devices =
    {
        new DeviceDefinition { id="iphone_11", brand="Apple", model="iPhone 11", releaseYear=2019, referencePriceRub=14000, brokenBuyPriceRub=3000 },
        new DeviceDefinition { id="iphone_13", brand="Apple", model="iPhone 13", releaseYear=2021, referencePriceRub=27000, brokenBuyPriceRub=6500 },
        new DeviceDefinition { id="galaxy_s21", brand="Samsung", model="Galaxy S21", releaseYear=2021, referencePriceRub=19000, brokenBuyPriceRub=4500 },
        new DeviceDefinition { id="redmi_note_12", brand="Xiaomi", model="Redmi Note 12", releaseYear=2023, referencePriceRub=11000, brokenBuyPriceRub=2500 },
        new DeviceDefinition { id="pixel_7", brand="Google", model="Pixel 7", releaseYear=2022, referencePriceRub=22000, brokenBuyPriceRub=5000 }
    };

    public static DeviceDefinition Find(string id)
    {
        foreach (var device in Devices) if (device.id == id) return device;
        return null;
    }
}

public enum DeviceCondition { Destroyed, Broken, Used, Refurbished, Excellent }

[Serializable]
public class DeviceInstance
{
    public string definitionId;
    public DeviceCondition condition;
    public int repairCost;
    public bool screenBroken = true;
    public bool batteryFaulty;
    public bool hasHiddenFault;
    public bool owned;
}