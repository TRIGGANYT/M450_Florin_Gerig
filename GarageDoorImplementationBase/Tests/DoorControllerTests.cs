using GarageDoorImplementationBase.States;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GarageDoorImplementationBase.Tests;

[TestClass]
public class DoorControllerTests
{
    [TestMethod]
    public void StartsUnknownWithMotorOff()
    {
        var controller = new DoorController(new Motor { State = DriveState.OnUp });

        Assert.IsInstanceOfType<Unknown>(controller.CurrentDoorState);
        Assert.AreEqual(DriveState.Off, controller.AntriebsZustand);
    }

    [TestMethod]
    public void FirstKeyPressStartsClosing()
    {
        var controller = new DoorController(new Motor());

        controller.KeyPressed();

        Assert.IsInstanceOfType<Closing>(controller.CurrentDoorState);
        Assert.AreEqual(DriveState.OnDown, controller.AntriebsZustand);
    }
}
