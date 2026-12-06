namespace GarageDoorImplementationBase.States
{
    public class Open : AbstractDoorState
    {
        public Open(DoorController controller) : base(controller)
        {
            Console.WriteLine(":Zustand Offen");
            controller.MotorOff();
        }

        public override void KeyPressed()
        {
            _doorController.SetCurrentState(new Closing(_doorController));
        }

    }
}
