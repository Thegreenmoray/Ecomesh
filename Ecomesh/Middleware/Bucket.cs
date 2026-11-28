namespace Ecomesh.Middleware;

public class Bucket
{
    //This is a Bucket
    private double maxtokens;
    private double currenttokens{set;get;}
    private double regenrate{set;get;}
    
    private TimeSpan time{set;get;}

    public Bucket(double maxtokens, double regenrate)
    {
        this.maxtokens = maxtokens;
        currenttokens = maxtokens;
        this.regenrate = regenrate;
        
    }
// switch to lazy math later
    private double refill()
    {
       return Math.Min(currenttokens, maxtokens);
    }

    private bool canacceptrequest(TimeSpan timeSpan)
    {
        if (currenttokens > 0)
        {
            currenttokens--;
            time = timeSpan;
            return true;
        }
        return false;}
    //ok the obvious ones are out of the way.
    //theres more.
}