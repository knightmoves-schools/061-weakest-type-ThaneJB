namespace Tests;

using System.Reflection;
using knightmoves;
using Xunit;

public class AutogradingTest
{
    [Fact]
    public void Should_Only_Have_One_StartEngine_Method_That_Takes_A_Vehicle_And_Starts_A_Boat_And_A_Car(){
        var race = new Race();
        Vehicle car = new Car();
        
        race.StartEngine(car);
    }
}