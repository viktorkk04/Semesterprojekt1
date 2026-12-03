namespace Domain;
using Presentation;
/* Context class to hold all context relevant to a session.
 */

class Context {
  Space current;
  bool done = false;
  int daysLeft;
  
  public Context (Space node, int days) {
    current = node;
    this.daysLeft = days;
  }

  public int GetDaysLeft() { return this.daysLeft; }
  
  public Space GetCurrent() { return current; }
  
  public void Transition (string direction) { // This is the transition function
    try {
        Space next = current.FollowEdge(direction);

        if (next==null) {
          Console.WriteLine("You are confused, and walk in a circle looking for '"+direction+"'. In the end you give up 😩");
        } try {
            if (next.GetDilemma().GetDilemmaList().Count() > 0) {
                current = next;
                current.Welcome();
                Console.WriteLine("\nThis room has a dilemma. Write \"interact\" to interact with the dilemma.");
            }
        } catch (NullReferenceException) {
          current = next;
          current.Welcome();
        }
    } catch (KeyNotFoundException) {
        Console.WriteLine("That direction does not exist");
    }
  }
  
  public void MakeDone () { 
      done = true; 
  }
  
  public bool IsDone () { return done; }

  public bool NewDay (World world, Player player, string accepted, Score score) {
      daysLeft--;
      if (player.GetScore().corruption == 100) {
          Console.Clear();
          world.PrisonGameOverMessage();
          MakeDone();
          return false;
      } else if (daysLeft == 0) {
          Console.Clear();
          world.GameOverMessage();
          MakeDone();
          return false;
      } else {
          Console.Clear();
          current = world.GetEntry();
          current.NewDayMessage(this.GetDaysLeft());
          Console.WriteLine(accepted);
          Console.WriteLine("This is your updated status based upon the nature of the deal:");
          Console.WriteLine($"Corruption = {player.GetScore().corruption} ({score.corruption}), Popularity = {player.GetScore().popularity} ({score.popularity}), Power = {player.GetScore().power} ({score.power})");
          Console.Write("\nPress any key to continue:");
          Console.ReadKey(intercept: true);
          Console.Clear();
          current.Welcome();
          return true;
      }
  }
}