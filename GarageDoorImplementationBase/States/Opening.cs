namespace GarageDoorImplementationBase.States
{
    public class Opening : AbstractDoorState
    {
        public Opening(DoorController controller) : base(controller)
        {
            controller.MotorOnUp();
        }

        public override void DoorIsUp()
        {
            _doorController.SetCurrentState(new Open(_doorController));
        }

        public override void KeyPressed()
        {
            _doorController.SetCurrentState(new OpeningStopped(_doorController));
        }

    }
}
