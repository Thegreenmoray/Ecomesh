namespace Ecomesh.Middleware;
//soon to be deprecated
//probably still find a way to sneak in those quotes though.
public class Bucket
{
    
    //This is a Bucket
    private  readonly double maxtokens;
    private double currenttokens{set;get;}
    private readonly double regenrate;
    
    private readonly Lock _balanceLock = new();
    
    private TimeSpan time{set;get;}
    //There's more.
    public Bucket(double maxtokens, double regenrate,double token)
    {
        this.maxtokens = maxtokens;
        currenttokens = token;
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