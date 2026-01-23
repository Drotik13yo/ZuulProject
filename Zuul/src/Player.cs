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
public void Damage(int amount) { health -= amount; } // speler verliest health
public void Heal(int amount) { health += amount; } // speler krijgt health
public bool IsAlive() 
{ 
    return health > 0;
 } // checkt of speler nog leeft
 
}






