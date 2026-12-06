namespace GarageDoorImplementationBase.States
{
    public class ClosingStopped : AbstractDoorState
    {
        public ClosingStopped(DoorController controller) : base(controller)
        {
            Console.WriteLine(":Zustand SchliessendGestoppt");
            controller.MotorOff();
        }

        public override void KeyPressed()
        {
            _doorController.SetCurrentState(new Opening(_doorController));
        }

    }
}
