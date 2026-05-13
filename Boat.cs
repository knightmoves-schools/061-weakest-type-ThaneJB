namespace knightmoves;

public class Boat : Vehicle
{
    public bool IsStarted {get; private set;}
    
    public void Start()
    {
        IsStarted = true;
    }
}