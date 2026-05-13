namespace knightmoves;

public class Car : Vehicle
{
    public bool IsStarted {get; private set;}
    
    public void Start()
    {
        IsStarted = true;
    }
}