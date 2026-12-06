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
    [DataRow("T01", "U", typeof(Unknown), DriveState.Off)]
    [DataRow("T02", "D", typeof(Unknown), DriveState.Off)]
    [DataRow("T03", "KU", typeof(Closing), DriveState.OnDown)]
    [DataRow("T04", "KDU", typeof(Closed), DriveState.Off)]
    [DataRow("T05", "KDD", typeof(Closed), DriveState.Off)]
    [DataRow("T06", "KDKUK", typeof(Closing), DriveState.OnDown)]
    [DataRow("T07", "KDKUU", typeof(Open), DriveState.Off)]
    [DataRow("T08", "KDKUD", typeof(Open), DriveState.Off)]
    [DataRow("T09", "KDKD", typeof(Opening), DriveState.OnUp)]
    [DataRow("T10", "KDKKK", typeof(Closing), DriveState.OnDown)]
    [DataRow("T11", "KDKKU", typeof(OpeningStopped), DriveState.Off)]
    [DataRow("T12", "KDKKD", typeof(OpeningStopped), DriveState.Off)]
    [DataRow("T13", "KKK", typeof(Opening), DriveState.OnUp)]
    [DataRow("T14", "KKU", typeof(ClosingStopped), DriveState.Off)]
    [DataRow("T15", "KKD", typeof(ClosingStopped), DriveState.Off)]
    public void TransitionTreePathReachesExpectedState(string testCase, string signals, Type expectedState, DriveState expectedDrive)
    {
        var controller = new DoorController(new Motor());

        foreach (char signal in signals)
        {
            SendSignal(controller, signal);
        }

        Assert.IsInstanceOfType(controller.CurrentDoorState, expectedState, $"{testCase}, Folge {signals}");
        Assert.AreEqual(expectedDrive, controller.AntriebsZustand, $"{testCase}, Folge {signals}");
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
