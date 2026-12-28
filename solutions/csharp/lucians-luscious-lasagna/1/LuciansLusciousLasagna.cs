class Lasagna
{
    public int ExpectedMinutesInOven()
    {
        return 40;    
    }

    public int RemainingMinutesInOven(int value)
    {
        return ExpectedMinutesInOven() - value;
    }

    public int PreparationTimeInMinutes(int value)
    {
        return 2 * value;
    }

    public int ElapsedTimeInMinutes(int layers, int minutes)
    {
        return PreparationTimeInMinutes(layers) + minutes;
    }
}
