namespace Ecomesh.Middleware;

//will be sealed later
public  class RateLimiter
{
    //This is a Bucket
    private int maxtokens;
    private  int currenttokens { set; get;}
    private int regenrate{get;}
    
    //private TimeSpan time{set;get;}

    public RateLimiter(int maxtokens, int regenrate)
    {
        this.maxtokens = maxtokens;
        currenttokens = maxtokens;
        this.regenrate = regenrate;
        
    }
// switch to lazy math later
    public void refill()
    {
        currenttokens=Math.Min(currenttokens+1, maxtokens);
    }

    public bool canacceptrequest()
    {
        if (currenttokens > 0)
        {
            currenttokens--;
      //      time = timeSpan;
            return true;
        }
        return false;}
    //ok the obvious ones are out of the way.
    //theres more.
}