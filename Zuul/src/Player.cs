class Player
{
    // auto property
    public Room CurrentRoom { get; set; }
    // fields
    public int health;
    // constructor
    public Player()
    {
        CurrentRoom = null;
        health = 100;
    }

// methods
private void Damage(int amount) { health -= amount; } // speler verliest health
private void Heal(int amount) { health += amount; } // speler krijgt health
private bool IsAlive() 
{ 
    return health > 0;
 } // checkt of speler nog leeft
 
}






