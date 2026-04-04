namespace BookADoc.Api.Models;

public class Specialization
{
  public int Id {get; set;}
  public string Name {get; set;} = string.Empty;
}

public enum DeleteResult
{
  Success,
  NotFound, 
  HasDoctors
}