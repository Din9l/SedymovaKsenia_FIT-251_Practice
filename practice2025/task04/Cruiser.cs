namespace task04;

public class Cruiser : ISpaceship
{
    public int Speed => 50;
    public int FirePower => 100;
    public int Position { get; private set; }
    public int Angle { get; private set; }
    public int ShotsFired { get; private set; }

    public void MoveForward() => Position += Speed;

    public void Rotate(int angle) => Angle = (Angle + angle) % 360;

    public void Fire() => ShotsFired++;
}
