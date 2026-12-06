namespace GarageDoorImplementationBase.States
{
    public class Open : AbstractDoorState
    {
        public Open(DoorController controller) : base(controller)
        {
            Console.WriteLine(":Zustand Offen");
        }
    }
}
