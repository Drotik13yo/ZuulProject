using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

class Game
{
	// Private fields
	private Parser parser;
	private Player player;

	// Constructor
	public Game()
	{
		parser = new Parser();
		player = new Player();
		CreateRooms();
	}

	// Initialise the Rooms (and the Items)
	private void CreateRooms()
	{
		// Create the rooms
		Room outside = new Room("outside the main entrance of the university");
		Room theatre = new Room("in a lecture theatre");
		Room pub = new Room("in the campus pub");
		Room lab = new Room("in a computing lab");
		Room office = new Room("in the computing admin office");
		Room basement = new Room("in dark basement");
		Room attic = new Room("in dark attic");

		// Initialise room exits
		outside.AddExit("east", theatre);
		outside.AddExit("south", lab);
		outside.AddExit("west", pub);

		theatre.AddExit("west", outside);

		pub.AddExit("east", outside);

		lab.AddExit("north", outside);
		lab.AddExit("east", office);
		lab.AddExit("down", basement);

		office.AddExit("west", lab);
		office.AddExit("up", attic);

		basement.AddExit("up",lab);

		attic.AddExit("down",office);

		// Create your Items here
		Item posion = new Item(1,"amazing posion", lab);
		Item key = new Item(2, "gold key", basement);
		Item bag = new Item(3, "old bag", attic);

		// And add them to the Rooms
		lab.AddItem(posion);
		basement.AddItem(key);
		attic.AddItem(bag);
		// Start game outside
		player.CurrentRoom = outside;
	}
	private void ItemDescription() 
	//хочу чобы при 
	{
		Console.WriteLine("сюда хочу айтем любого предмета");
	}
	//  Main play routine. Loops until end of play.
	public void Play()
	{
		PrintWelcome();

		// Enter the main command loop. Here we repeatedly read commands and
		// execute them until the player wants to quit.
		bool finished = false;
		while (!finished)
		{
			Command command = parser.GetCommand();
			finished = ProcessCommand(command);
		}
		Console.WriteLine("Thank you for playing.");
		Console.WriteLine("Press [Enter] to continue.");
		Console.ReadLine();
		
	}

	// Print out the opening message for the player.
	private void PrintWelcome()
	{
		Console.WriteLine();
		Console.WriteLine("Welcome to Zuul!");
		Console.WriteLine("Zuul is a new, incredibly boring adventure game.");
		Console.WriteLine("Type 'help' if you need help.");
		Console.WriteLine();
		Console.WriteLine(player.CurrentRoom.GetLongDescription());
	}

	// Given a command, process (that is: execute) the command.
	// If this command ends the game, it returns true.
	// Otherwise false is returned.
	private bool ProcessCommand(Command command)
	{
		bool wantToQuit = false;

		if(command.IsUnknown())
		{
			Console.WriteLine("I don't know what you mean...");
        	return false;
		}

		switch (command.CommandWord)
		{
			case "help":
				PrintHelp();
				break;
			case "go":
				wantToQuit = GoRoom(command);
				break;
			case "quit":
				wantToQuit = true;
				break;
			case "look":
				Console.WriteLine(player.CurrentRoom.GetLongDescription());
				break;
			case "status":
				Console.WriteLine(player.health);
				break;
			case "items":
				var items = player.CurrentRoom.GetItems();
				if (items.Count == 0)
				{
					Console.WriteLine("Unfortunatly, this room is empty");
				}
				else
				{
					foreach (Item item in items)
					{
						Console.WriteLine("There is a" + item.Description + " (" + item.Weight + "kg)");
					}
				}
				break;

				// foreach (Item item in (player.CurrentRoom.GetItems()))
				// {
				// 	Console.WriteLine(item.Description + " (" + item.Weight + "kg)");
				// }
				// else
				// {Console.WriteLine("Where are no items in" player.CurrentRoom);}
				
				
			
		}
		return wantToQuit;
	}

	// ######################################
	// implementations of user commands:
	// ######################################
	
	// Print out some help information.
	// Here we print the mission and a list of the command words.
	private void PrintHelp()
	{
		Console.WriteLine("You are lost. You are alone.");
		Console.WriteLine("You wander around at the university.");
		Console.WriteLine();
		// let the parser print the commands
		parser.PrintValidCommands();
	}

	// Try to go to one direction. If there is an exit, enter the new
	// room, otherwise print an error message.
	private bool GoRoom(Command command)
	{
		if(!command.HasSecondWord())
		{
			// if there is no second word, we don't know where to go...
			Console.WriteLine("Go where?");
			return false;
		} 

		string direction = command.SecondWord;

		// Try to go to the next room.
		Room nextRoom = player.CurrentRoom.GetExit(direction);
		if (nextRoom == null)
		{
			Console.WriteLine("There is no door to "+direction+"!");
			return false;
		}

		player.CurrentRoom = nextRoom;
		player.Damage(10);
		Console.WriteLine(player.CurrentRoom.GetLongDescription());
		Console.WriteLine("You are hungry!!! -10 health!!!");
		if (!player.IsAlive())
		{
			Console.WriteLine("You are dead!");
			return true;
		}
		return false;

	}
		


	
		
}
