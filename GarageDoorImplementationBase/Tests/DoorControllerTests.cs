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

    [TestMethod]
    public void KeyStopsClosingThenReopens()
    {
        var controller = new DoorController(new Motor());
        controller.KeyPressed();

        controller.KeyPressed();
        Assert.IsInstanceOfType<ClosingStopped>(controller.CurrentDoorState);
        Assert.AreEqual(DriveState.Off, controller.AntriebsZustand);

        controller.KeyPressed();
        Assert.IsInstanceOfType<Opening>(controller.CurrentDoorState);
        Assert.AreEqual(DriveState.OnUp, controller.AntriebsZustand);
    }

    [TestMethod]
    public void KeyStopsOpeningThenCloses()
    {
        var controller = new DoorController(new Motor());
        controller.KeyPressed();
        controller.DoorIsDown();
        controller.KeyPressed();

        controller.KeyPressed();
        Assert.IsInstanceOfType<OpeningStopped>(controller.CurrentDoorState);
        Assert.AreEqual(DriveState.Off, controller.AntriebsZustand);

        controller.KeyPressed();
        Assert.IsInstanceOfType<Closing>(controller.CurrentDoorState);
        Assert.AreEqual(DriveState.OnDown, controller.AntriebsZustand);
    }

    [TestMethod]
    [DataRow(typeof(Unknown), "", 'U', DriveState.Off)]
    [DataRow(typeof(Unknown), "", 'D', DriveState.Off)]
    [DataRow(typeof(Closing), "K", 'U', DriveState.OnDown)]
    [DataRow(typeof(Closed), "KD", 'U', DriveState.Off)]
    [DataRow(typeof(Closed), "KD", 'D', DriveState.Off)]
    [DataRow(typeof(Opening), "KDK", 'D', DriveState.OnUp)]
    [DataRow(typeof(Open), "KDKU", 'U', DriveState.Off)]
    [DataRow(typeof(Open), "KDKU", 'D', DriveState.Off)]
    [DataRow(typeof(ClosingStopped), "KK", 'U', DriveState.Off)]
    [DataRow(typeof(ClosingStopped), "KK", 'D', DriveState.Off)]
    [DataRow(typeof(OpeningStopped), "KDKK", 'U', DriveState.Off)]
    [DataRow(typeof(OpeningStopped), "KDKK", 'D', DriveState.Off)]
    public void UnexpectedLimitDoesNotChangeState(Type expectedState, string setup, char limit, DriveState expectedDrive)
    {
        var controller = new DoorController(new Motor());
        foreach (char signal in setup)
        {
            SendSignal(controller, signal);
        }
        Assert.IsInstanceOfType(controller.CurrentDoorState, expectedState);

        SendSignal(controller, limit);

        Assert.IsInstanceOfType(controller.CurrentDoorState, expectedState);
        Assert.AreEqual(expectedDrive, controller.AntriebsZustand);
    }

    private static void SendSignal(DoorController controller, char signal)
    {
        switch (signal)
        {
            case 'K': controller.KeyPressed(); break;
            case 'U': controller.DoorIsUp(); break;
            case 'D': controller.DoorIsDown(); break;
        }
    }
}
