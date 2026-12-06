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
            _doorController.MotorOff();
            _doorController.SetCurrentState(new Open(_doorController));
        }
    }
}
