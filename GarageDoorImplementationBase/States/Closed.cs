namespace GarageDoorImplementationBase.States
{
    public class Closed : AbstractDoorState
    {
        public Closed(DoorController controller) : base(controller)
        {
            Console.WriteLine(":Zustand Geschlossen");
            controller.MotorOff();
        }

        public override void KeyPressed()
        {
            _doorController.SetCurrentState(new Opening(_doorController));
        }

    }
}
