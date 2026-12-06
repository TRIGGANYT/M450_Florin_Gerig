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

    [TestMethod]
    public void LowerLimitStopsClosing()
    {
        var controller = new DoorController(new Motor());
        controller.KeyPressed();

        controller.DoorIsDown();

        Assert.IsInstanceOfType<Closed>(controller.CurrentDoorState);
        Assert.AreEqual(DriveState.Off, controller.AntriebsZustand);
    }

    [TestMethod]
    public void FullyClosedDoorCanOpenAndCloseAgain()
    {
        var controller = new DoorController(new Motor());
        controller.KeyPressed();
        controller.DoorIsDown();

        controller.KeyPressed();
        Assert.IsInstanceOfType<Opening>(controller.CurrentDoorState);
        Assert.AreEqual(DriveState.OnUp, controller.AntriebsZustand);

        controller.DoorIsUp();
        Assert.IsInstanceOfType<Open>(controller.CurrentDoorState);
        Assert.AreEqual(DriveState.Off, controller.AntriebsZustand);

        controller.KeyPressed();
        Assert.IsInstanceOfType<Closing>(controller.CurrentDoorState);
        Assert.AreEqual(DriveState.OnDown, controller.AntriebsZustand);
    }
}
