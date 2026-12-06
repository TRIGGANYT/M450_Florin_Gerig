namespace GarageDoorImplementationBase.States
{
    public class Closing : AbstractDoorState
    {
        public Closing(DoorController controller) : base(controller)
        {
            Console.WriteLine(":Zustand Schliessend");
            controller.MotorOnDown();
        }
    }
}
