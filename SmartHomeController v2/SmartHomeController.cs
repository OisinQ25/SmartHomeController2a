using SmartHomeController;
using System.Net.NetworkInformation;

public class Program
{
    private static List<SmartDevice> devices = new List<SmartDevice>();
    public static void Main()
    {
        SmartLight kitchenLight = new SmartLight(20.5, "blue", 1, "Kitchen Light");
        SmartThermostat bathroomTheromostat = new SmartThermostat(2, "Bathroom Theromostat", 15.2, 12);
        SmartSpeaker livingRoomSpeaker = new SmartSpeaker(3, "Living Room Speaker", 20);
        SmartSecurityCamera frontDoorCamera = new SmartSecurityCamera(4, "Front Door Camera", "2k");
         
        devices.Add(kitchenLight);
        devices.Add(bathroomTheromostat);
        devices.Add(livingRoomSpeaker);
        devices.Add(frontDoorCamera);


    }

    public static void ViewAllDevices()
    {
        Console.WriteLine("View all devices:");
    }
 
}
