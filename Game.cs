/* Main class for launching the game
 */
using System.Text.Json;
class Game
{
    static World world;
    static Context context;

  static void Main(string[] args)
  {
    Console.Clear();
    Score score = new Score(0, 30, 0);
    Player player = new Player("", score);
    string name = "";
    int daysLeft = 5;
    List<string> acceptedDilemmas = new List<string>();
    List<Save> saveList = new List<Save>();

    bool gameCreation = false;
    bool choosingSave = false;
    Save? currentSave = null;
    
    try {
        string jsonSave = File.ReadAllText("jsonfiles/save.json");
        saveList = JsonSerializer.Deserialize<List<Save>>(jsonSave);

        Console.WriteLine("Start a new game or use a save?");
        Console.WriteLine("1: Start new game");
        Console.WriteLine("2: Use a save");
        
        while(!gameCreation) {
            char input = Console.ReadKey(intercept: true).KeyChar;
            if (input == '1') {
                gameCreation = true;
    
                // Welcome message
                Console.Clear();
                Console.WriteLine("Welcome to Svendborg!"); 
                Console.WriteLine("You're a up-and-coming politician, trying to establish himself in the community before the election, which is set to take place in 5 days."); 
                Console.WriteLine("Your goal is to walk around the town, and accept different dilemmas which can impact how your voters see you."); 
                Console.WriteLine("You can accept 1 dilemma each day, while accumulating a score which impacts your results.");
                Console.WriteLine("You need 60% popularity to get elected for office. Be careful that you do not reach 100% corruption.");
                Console.WriteLine();
                
                // Player Creation and world creation
                Console.WriteLine("What is your name?");
                Console.Write("\n> ");
                bool nameCreation = false;
    
                while (!nameCreation) {
                    string inputName = Console.ReadLine();
                    if (inputName == "") {
                        Console.Write("> ");
                        continue;
                    } else {
                        nameCreation = true;
                        name = inputName;
                    }
                }
    
                player = new Player(name, score);
            } else if (input == '2') {
                gameCreation = true;
                Console.Clear();
                
                foreach(Save save in saveList){
                    Console.WriteLine(save);
                }
                
                while (!choosingSave) {
                    Console.Write("\nTo select a save. Write its name: ");
                    string saveInput = Console.ReadLine();
    
                    if (saveList.Count < 1) {
                        Console.WriteLine("You have no saves.");
                        Console.WriteLine("Press a key to start new Game");
                        Console.ReadKey(intercept:true);
                        break;
                    } else {
                        foreach(Save save in saveList) {
                            if (saveInput == save.saveName) {
                                player = save.player;
                                daysLeft = save.daysLeft;
                                choosingSave = true;
                                currentSave = save;
                                acceptedDilemmas = save.acceptedDilemmas;
                            } else {
                                Console.WriteLine("That save name does not exist...");
                            }
                        }
                    }
                }
            } else {
                continue;
            }
        }

    } catch (JsonException) {
        // Welcome message
        Console.Clear();
        Console.WriteLine("Welcome to Svendborg!"); 
        Console.WriteLine("You're a up-and-coming politician, trying to establish himself in the community before the election, which is set to take place in 5 days."); 
        Console.WriteLine("Your goal is to walk around the town, and accept different dilemmas which can impact how your voters see you."); 
        Console.WriteLine("You can accept 1 dilemma each day, while accumulating a score which impacts your results.");
        Console.WriteLine("You need 60% popularity to get elected for office. Be careful that you do not reach 100% corruption.");
        Console.WriteLine();
        
        // Player Creation and world creation
        Console.WriteLine("What is your name?");
        Console.Write("\n> ");
        bool nameCreation = false;

        while (!nameCreation) {
            string inputName = Console.ReadLine();
            if (inputName == "") {
                Console.Write("> ");
                continue;
            } else {
                nameCreation = true;
                name = inputName;
            }
        }

        player = new Player(name, score);
    }

    
    
    world = new World(player, acceptedDilemmas);
    context = new Context(world.GetEntry(), daysLeft);
    
    Console.Clear();
    
    if (choosingSave) {
        Console.WriteLine("A save was chosen");
    }
    
    Console.WriteLine($"Hello {player.GetName()}. These are your stats: {player.GetScore()}");
    Console.WriteLine($"You have {daysLeft} days until the election");
    Console.WriteLine("Write help to display a help message");
    Console.Write("\nPress a button to start your campaign >");
    Console.ReadKey();
    context.GetCurrent().Welcome();

    while (context.IsDone() == false)
    { // This is the main gameplay loop
      Console.Write("> ");
      string? line = Console.ReadLine(); // Gets input from console and puts them in the line string
      if (line == null) continue;

      // parse line
      string[] elements = line.Split(" "); //Splits the lane at each Space puts the elements into an array
      string command = elements[0].ToLower(); //Takes the first index from element and puts it into command
      string[] parameters = GetParameters(elements); // The output of the function is stored in the parameters array. Scroll down for function

      switch (command)
      { //Here the command get checked in a switch
        case "exit":
        case "quit":
        case "bye":
            Console.WriteLine("Do you want to save?");
            Console.WriteLine("Press (y/n) for yes or no:");
            bool saved = false;
            while (!saved) {
                char input = Console.ReadKey(intercept: true).KeyChar;
                if (input == 'y') {
                    if (choosingSave) {
                        currentSave.player = player;
                        currentSave.daysLeft = context.GetDaysLeft();
                        currentSave.acceptedDilemmas = acceptedDilemmas;
                        currentSave.date = DateTime.Now;
                        Console.WriteLine($"You have saved {currentSave}");

                        string jsonString = JsonSerializer.Serialize(saveList);
                        File.WriteAllText("jsonfiles/save.json", jsonString);
                        
                        saved = true;
                    } else {
                        Console.WriteLine("Give your save a name:");
                        Console.Write(">");
                        
                        string SaveName = Console.ReadLine();
                        DateTime date = DateTime.Now;
                        Save save = new Save(SaveName, player, context.GetDaysLeft(), acceptedDilemmas, date);
                        saveList.Add(save);
                        
                        string jsonString = JsonSerializer.Serialize(saveList);
                        File.WriteAllText("jsonfiles/save.json", jsonString);
                        
                        Console.WriteLine("You have saved");
                        context.MakeDone();
                        saved = true;
                    }
                  
                } else if (input == 'n') {
                    context.MakeDone();
                    saved = true;
                } else {
                    continue;
                }
            } 
            
            context.MakeDone(); //This ends the while loop. See Context.cs
          break;
        case "go":
          if (parameters.Length != 1)
          { // This checks if the length of parameters is anything else but 1. That is one value.
            Console.WriteLine("I don't seem to know where that is");
            continue;
          }
          context.Transition(parameters[0]); // This passes the parameter value into context.Transition.
          break;
        case "help":
          Console.WriteLine(" - exit        Exit the program");
          Console.WriteLine(" - quit        Exit the program");
          Console.WriteLine(" - bye         Exit the program");
          Console.WriteLine(" - go          Follow an exit");
          Console.WriteLine(" - interact    Interact with a room");
          Console.WriteLine(" - map         Diaplay map and current location");
          Console.WriteLine(" - status      To see your status");
          Console.WriteLine(" - highscore  Display a list of players scores");
          Console.WriteLine(" - help        Display a help message");
          break;
        case "interact":
        try{
            Dilemma CurrentDilemma = context.GetCurrent().GetDilemma();
            if (CurrentDilemma.GetIsAccepted()) {
                Console.WriteLine("This dilemma has already been accepted!");
                break;
            }
            Console.Clear();
            Console.WriteLine("Press any key to continue:");
            Console.WriteLine();
            foreach (String message in CurrentDilemma.GetDilemmaList() ) {
                string formattedMessage = message.Replace("{playerName}", player.GetName());
                Console.WriteLine(formattedMessage);
                Console.ReadKey(intercept: true);
            }
            
            Console.WriteLine("Will you accept this deal. Press (y/n) for yes or no:");
            bool dealDone = false;
            while (!dealDone) {
                char input = Console.ReadKey(intercept: true).KeyChar;
                
                if (input == 'y') {
                    CurrentDilemma.AcceptDilemma();
                    string newAccepted = CurrentDilemma.GetAccepted();
                    Score newScore = CurrentDilemma.GetScore();
                    player.CalculateScore(newScore);
                    
                    acceptedDilemmas.Add(context.GetCurrent().GetName());
                    
                    if (!context.NewDay(world, player, newAccepted, newScore)) {
                        saveList.Remove(currentSave);
                        string jsonString = JsonSerializer.Serialize(saveList);
                        File.WriteAllText("jsonfiles/save.json", jsonString);
                    }
                    dealDone = true;
                } else if (input == 'n') {
                    context.GetCurrent().Welcome();
                    Console.WriteLine("You chose no. Go explore other options in the city");
                    dealDone = true;
                } else {
                    continue;
                }
            }
        } catch (NullReferenceException){
            Console.WriteLine("Nothing to interact with here");
        }
            break;
        case "status" :
            Console.WriteLine(player.GetScore());
            break;
        case "map" :
            Console.Clear();
            Map map = new Map(context.GetCurrent());
            Console.Write("\nPress any key to exit map:");
            Console.ReadKey(intercept: true);
            Console.Clear();
            context.GetCurrent().Welcome();
            break;
        case "highscore" :
            Console.Clear();
            Highscore.DisplayHighscores();
            Console.Write("\nPress any key to exit highscore menu:");
            Console.ReadKey(intercept: true);
            Console.Clear();
            context.GetCurrent().Welcome();
            break;
        default:
          Console.WriteLine("Woopsie, I don't understand '" + command + "'");
          break;
        case "gameover" :            // Debug code - please remove
            world.GameOver();        // Debug code - please remove
            break;                   // Debug code - please remove
      }
    }
    Console.WriteLine("");
    Console.WriteLine("Game Over!");
  }

  private static string[] GetParameters(string[] input)
  { //This function takes a string array as an input
    string[] output = new string[input.Length - 1]; //A new array is created with one length less than the input array.
    for (int i = 0; i < output.Length; i++)
    { //This for loop takes the index+1 of the input and puts it into the output.
      output[i] = input[i + 1].ToLower();
    }
    return output; //The output is then returned.
  }
} 