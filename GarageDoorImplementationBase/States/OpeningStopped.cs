namespace GarageDoorImplementationBase.States
{
    public class OpeningStopped : AbstractDoorState
    {
        public OpeningStopped(DoorController controller) : base(controller)
        {
            Console.WriteLine(":Zustand OeffnendGestoppt");
        }
    }
}
