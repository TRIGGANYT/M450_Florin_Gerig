namespace GarageDoorImplementationBase.States
{
    public class Unknown : AbstractDoorState
    {
        public Unknown(DoorController controller) : base(controller)
        {
            Console.WriteLine(":Zustand Unbekannt");
            controller.MotorOff();
        }

        public override void KeyPressed()
        {
            _doorController.SetCurrentState(new Closing(_doorController));
        }
    }
}
