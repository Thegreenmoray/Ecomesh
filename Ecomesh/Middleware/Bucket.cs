namespace Ecomesh.Middleware;

public class Bucket
{
    //This is a Bucket
    private double maxtokens;
    private double currenttokens{set;get;}
    private double regenrate{set;get;}
    
    private readonly Lock _balanceLock = new();
    
    private TimeSpan time{set;get;}
    //There's more.
    public Bucket(double maxtokens, double regenrate)
    {
        this.maxtokens = maxtokens;
        currenttokens = maxtokens;
        this.regenrate = regenrate;
        
    }
// Ironically, despite being called "lazy", this makes the system more effective.
    private double refill(TimeSpan timeSpan)
    {
       double timediff = Math.Max(0, timeSpan.TotalSeconds - time.TotalSeconds);
       return Math.Min(currenttokens+(timediff*regenrate), maxtokens);
    }

    internal bool canacceptrequest(TimeSpan timeSpan)
    {
        lock (_balanceLock)
        {
            currenttokens = refill(timeSpan);
            time = timeSpan;
            if (currenttokens >= 1.0)
            {
                currenttokens-=1.0;
                
                return true;
            }

            return false;
        }
    }

}