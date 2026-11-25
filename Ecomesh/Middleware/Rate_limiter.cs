namespace Ecomesh.Middleware;

public class RateLimiter
{
    private int maxtokens;
    private int currenttokens{set;get;}
    private int regenrate{set;get;}

    public RateLimiter(int maxtokens, int currenttokens, int regenrate)
    {
        this.maxtokens = maxtokens;
        this.currenttokens = currenttokens;
        this.regenrate = regenrate;
        
    }
// call this every regenrate or so.
    public void refill()
    {
        currenttokens=Math.Min(maxtokens, currenttokens + 1);
    }

    public bool canacceptrequest()
    {
        if (currenttokens > 0)
        {
            currenttokens--;
            return true;
        }
    return false;}
  //ok the obvious ones are out of the way.  
}