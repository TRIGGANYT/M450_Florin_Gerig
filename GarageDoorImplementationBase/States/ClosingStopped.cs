namespace GarageDoorImplementationBase.States
{
    public class ClosingStopped : AbstractDoorState
    {
        public ClosingStopped(DoorController controller) : base(controller)
        {
            Console.WriteLine(":Zustand SchliessendGestoppt");
        }
    }
}
