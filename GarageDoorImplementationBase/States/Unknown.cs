namespace GarageDoorImplementationBase.States
{
    public class Unknown : AbstractDoorState
    {
        public Unknown(DoorController controller) : base(controller)
        {
            Console.WriteLine(":Zustand Unbekannt");
        }

        public override void KeyPressed()
        {
            _doorController.SetCurrentState(new Opening(_doorController));
        }
    }
}
