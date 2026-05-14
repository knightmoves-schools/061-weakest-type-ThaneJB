namespace knightmoves;

public class Race{

    public void GetReady(){
        Car car = new Car();
        Boat boat = new Boat();

        StartEngine(car);
        StartEngine(boat);
    }

    public void StartEngine(Vehicle vehicle){
        vehicle.Start();
    }

}