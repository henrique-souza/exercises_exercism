class Lasagna
{
    public int ExpectedMinutesInOven() => 40;

    public int RemainingMinutesInOven(int value) => ExpectedMinutesInOven() - value;

    public int PreparationTimeInMinutes(int value) => value * 2;

    public int ElapsedTimeInMinutes(int layers, int minutes)
    {
        return PreparationTimeInMinutes(layers) + minutes;
    }
}
