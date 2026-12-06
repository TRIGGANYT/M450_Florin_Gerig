namespace GarageDoorImplementationBase.States
{
    public class Closed : AbstractDoorState
    {
        public Closed(DoorController controller) : base(controller)
        {
            Console.WriteLine(":Zustand Geschlossen");
        }
    }
}
