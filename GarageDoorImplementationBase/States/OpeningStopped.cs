namespace GarageDoorImplementationBase.States
{
    public class OpeningStopped : AbstractDoorState
    {
        public OpeningStopped(DoorController controller) : base(controller)
        {
            Console.WriteLine(":Zustand OeffnendGestoppt");
            controller.MotorOff();
        }

        public override void KeyPressed()
        {
            _doorController.SetCurrentState(new Closing(_doorController));
        }

    }
}
