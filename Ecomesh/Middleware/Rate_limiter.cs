namespace Ecomesh.Middleware;

//will be sealed later
public sealed class RateLimiter
{
  public Bucket tokenbucket = new Bucket(500,1);
  
}